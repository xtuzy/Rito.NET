using System.Buffers.Binary;
using SkiaSharp;

namespace Rito.NET.Protocol;

/// <summary>
/// 严格解码 RITODL1 format version 4（含 opcodes 1–14 及对齐的 cluster / text / paint 表）。
/// </summary>
public static class RitoPrimitiveListDecoder
{
    public const uint FormatVersion = 4;

    private sealed record TextRef(
        int Index, bool IsRuby, int UnitStart, int UnitLen,
        RitoDisplayRect Rect, uint PaintIndex, uint ClusterStart, uint ClusterCount);

    public static RitoPrimitiveList Decode(byte[] bytes)
    {
        var r = new RitoBinaryReader(bytes);
        r.ExpectMagic("RITODL1", "primitive list magic");
        uint version = r.ReadUInt32("primitive list version");
        if (version != FormatVersion)
            throw new FormatException($"不支持的 RITODL1 版本: {version}（期望 {FormatVersion}）");

        double ratio = r.ReadFloat64("primitive list ratio");
        if (ratio <= 0)
            throw new FormatException("RITODL1 ratio 必须为正数");

        uint count = r.Count("primitive count");
        var commands = new RitoPrimitive[count];
        var textRefs = new List<TextRef>();

        for (int i = 0; i < count; i++)
        {
            ushort opcode = r.ReadUInt16("primitive opcode");
            switch (opcode)
            {
                case 1: commands[i] = new RitoPrimitivePushState(); break;
                case 2: commands[i] = new RitoPrimitivePopState(); break;
                case 3: commands[i] = new RitoPrimitiveTranslate(r.ReadFloat64("dx"), r.ReadFloat64("dy")); break;
                case 4: commands[i] = new RitoPrimitiveOpacity(r.ReadFloat64("opacity")); break;
                case 5: commands[i] = ReadTransform(r); break;
                case 6: commands[i] = new RitoPrimitiveClipPath(ReadPath(r)); break;
                case 7:
                {
                    var rect = ReadRect(r);
                    var color = ReadColor(r);
                    var (ground, groundRect) = ReadGround(r);
                    commands[i] = new RitoPrimitiveFillRect(rect, color, ground, groundRect);
                    break;
                }
                case 8:
                {
                    var path = ReadPath(r);
                    var rule = r.ReadUInt8("fill rule") == 2 ? RitoFillRule.EvenOdd : RitoFillRule.NonZero;
                    var color = ReadColor(r);
                    var (ground, groundRect) = ReadGround(r);
                    commands[i] = new RitoPrimitiveFillPath(path, rule, color, ground, groundRect);
                    break;
                }
                case 9:
                {
                    var path = ReadPath(r);
                    var width = r.ReadFloat64("stroke width");
                    var color = ReadColor(r);
                    var cap = r.ReadUInt8("stroke cap") == 2 ? RitoStrokeCap.Round : RitoStrokeCap.Butt;
                    RitoDashPattern? dash = r.ReadOptionValue("stroke dash", () => new RitoDashPattern(r.ReadFloat64("dash on"), r.ReadFloat64("dash off")));
                    commands[i] = new RitoPrimitiveStrokePath(path, width, color, cap, dash);
                    break;
                }
                case 10:
                {
                    var shape = ReadPath(r);
                    var sigma = r.ReadFloat64("shadow sigma");
                    var offset = ReadPoint(r);
                    var color = ReadColor(r);
                    var clipOut = r.ReadOption("shadow clipOut", () => ReadPath(r));
                    commands[i] = new RitoPrimitiveShadow(shape, sigma, offset, color, clipOut);
                    break;
                }
                case 11:
                {
                    var src = r.ReadString("image src");
                    var dest = ReadRect(r);
                    var srcRect = r.ReadOptionValue("image srcRect", () => ReadRect(r));
                    var tiles = r.ReadOptionValue("image tiles", () => new RitoTilePlan(
                        ReadPoint(r), r.ReadFloat64("stepX"), r.ReadFloat64("stepY"), r.ReadUInt32("cols"), r.ReadUInt32("rows")));
                    commands[i] = new RitoPrimitiveDrawImage(src, dest, srcRect, tiles);
                    break;
                }
                case 12:
                case 13:
                {
                    r.ReadUInt32("byteStart");
                    r.ReadUInt32("byteLen");
                    uint unitStart = r.ReadUInt32("unitStart");
                    uint unitLen = r.ReadUInt32("unitLen");
                    var rect = ReadRect(r);
                    uint paintIdx = r.ReadUInt32("paintIndex");
                    r.ReadOptionValue("lineHeightPx", () => r.ReadFloat64("lineHeightPx"));
                    r.ReadOption("href", () => r.ReadString("href"));
                    r.ReadOption("sourceText", () => r.ReadString("sourceText"));
                    r.ReadOptionValue("sourceTextOffset", () => r.ReadUInt64("sourceTextOffset"));
                    uint clusterStart = r.ReadUInt32("clusterStart");
                    uint clusterCount = r.ReadUInt32("clusterCount");
                    textRefs.Add(new TextRef(i, opcode == 13, (int)unitStart, (int)unitLen, rect, paintIdx, clusterStart, clusterCount));
                    commands[i] = new RitoPrimitivePushState(); // placeholder
                    break;
                }
                case 14:
                {
                    var src = r.ReadString("fallback src");
                    var state = r.ReadUInt8("fallback state") == 2 ? RitoImageFallbackState.Broken : RitoImageFallbackState.Loading;
                    var block = ReadRect(r);
                    var blockInk = r.ReadFloat64("blockInk");
                    var iconInk = r.ReadFloat64("iconInk");
                    uint pieceCount = r.Count("pieceCount");
                    var pieces = new List<RitoIconPiece>((int)pieceCount);
                    for (uint p = 0; p < pieceCount; p++)
                    {
                        var offset = ReadPoint(r);
                        var clip = r.ReadOption("piece clip", () => ReadPath(r));
                        var path = ReadPath(r);
                        pieces.Add(new RitoIconPiece(offset, clip, path));
                    }
                    commands[i] = new RitoPrimitiveImageFallback(src, state, block, blockInk, iconInk, pieces);
                    break;
                }
                default:
                    throw new FormatException($"未知 RITODL1 opcode: {opcode}");
            }
        }

        // cluster table (padded to 4-byte boundary)
        uint totalClusters = r.Count("cluster table count");
        while (r.Offset % 4 != 0)
            if (r.ReadUInt8("cluster padding") != 0)
                throw new FormatException("cluster table padding must be zero");

        ReadOnlySpan<byte> table = r.Take((int)totalClusters * 13, "cluster table");
        string textTable = r.ReadString("text table");

        uint paintCount = r.Count("paint count");
        var paints = new RitoRunPaint[paintCount];
        for (int i = 0; i < paintCount; i++)
        {
            string family = r.ReadString("font family");
            double sizePx = r.ReadFloat64("font size");
            double weight = r.ReadFloat64("font weight");
            bool italic = r.ReadUInt8("font style") == 2;
            SKColor color = ReadColor(r);
            uint shadowCount = r.Count("text shadow count");
            for (uint s = 0; s < shadowCount; s++)
            {
                r.ReadFloat64("shadow ox");
                r.ReadFloat64("shadow oy");
                r.ReadFloat64("shadow blur");
                ReadColor(r);
            }
            paints[i] = new RitoRunPaint(family, sizePx, weight, italic, color);
        }

        foreach (var tr in textRefs)
        {
            var clusters = new RitoTextCluster[tr.ClusterCount];
            for (int k = 0; k < tr.ClusterCount; k++)
            {
                int idx = (int)tr.ClusterStart + k;
                uint byteOff = BinaryPrimitives.ReadUInt32LittleEndian(table.Slice(idx * 4, 4));
                float ox = BinaryPrimitives.ReadSingleLittleEndian(table.Slice((int)totalClusters * 4 + idx * 8, 4));
                float oy = BinaryPrimitives.ReadSingleLittleEndian(table.Slice((int)totalClusters * 4 + idx * 8 + 4, 4));
                bool joins = table[(int)totalClusters * 12 + idx] == 1;
                clusters[k] = new RitoTextCluster(byteOff, ox, oy, joins);
            }
            string runText = textTable.Substring(tr.UnitStart, tr.UnitLen);
            commands[tr.Index] = new RitoPrimitiveText(runText, tr.Rect, paints[tr.PaintIndex], clusters, tr.IsRuby);
        }

        r.Finish("primitive list");
        return new RitoPrimitiveList(version, ratio, commands);
    }

    private static RitoPrimitiveTransform ReadTransform(RitoBinaryReader r)
    {
        var origin = ReadPoint(r);
        uint count = r.Count("transform count");
        var list = new List<RitoDeviceTransform>((int)count);
        for (uint i = 0; i < count; i++)
        {
            byte tag = r.ReadUInt8("transform tag");
            list.Add(tag switch
            {
                1 => new RitoDeviceRotate(r.ReadFloat64("radians")),
                2 => new RitoDeviceScale(r.ReadFloat64("sx"), r.ReadFloat64("sy")),
                3 => new RitoDeviceTranslate(r.ReadFloat64("dx"), r.ReadFloat64("dy")),
                _ => throw new FormatException($"未知 transform tag: {tag}")
            });
        }
        return new RitoPrimitiveTransform(origin, list);
    }

    private static RitoDevicePath ReadPath(RitoBinaryReader r)
    {
        uint count = r.Count("path op count");
        var ops = new List<RitoPathOp>((int)count);
        for (uint i = 0; i < count; i++)
        {
            byte tag = r.ReadUInt8("path op tag");
            ops.Add(tag switch
            {
                1 => new RitoPathMoveTo(r.ReadFloat64("x"), r.ReadFloat64("y")),
                2 => new RitoPathLineTo(r.ReadFloat64("x"), r.ReadFloat64("y")),
                3 => new RitoPathArc(r.ReadFloat64("cx"), r.ReadFloat64("cy"), r.ReadFloat64("rx"), r.ReadFloat64("ry"), r.ReadFloat64("start"), r.ReadFloat64("sweep")),
                4 => new RitoPathEllipse(r.ReadFloat64("cx"), r.ReadFloat64("cy"), r.ReadFloat64("rx"), r.ReadFloat64("ry")),
                5 => new RitoPathRect(ReadRect(r)),
                6 => new RitoPathClose(),
                _ => throw new FormatException($"未知 path op tag: {tag}")
            });
        }
        return new RitoDevicePath(ops);
    }

    private static (RitoFillGround, RitoDisplayRect?) ReadGround(RitoBinaryReader r)
    {
        byte tag = r.ReadUInt8("fill ground");
        return tag switch
        {
            1 => (RitoFillGround.None, null),
            2 => (RitoFillGround.Page, null),
            3 => (RitoFillGround.Block, ReadRect(r)),
            _ => throw new FormatException($"未知 fill ground tag: {tag}")
        };
    }

    private static RitoDisplayPoint ReadPoint(RitoBinaryReader r) => new(r.ReadFloat64("x"), r.ReadFloat64("y"));
    private static RitoDisplayRect ReadRect(RitoBinaryReader r) => new(r.ReadFloat64("x"), r.ReadFloat64("y"), r.ReadFloat64("w"), r.ReadFloat64("h"));

    private static SKColor ReadColor(RitoBinaryReader r)
    {
        byte space = r.ReadUInt8("color space");
        float c0 = r.ReadFloat32("c0"), c1 = r.ReadFloat32("c1"), c2 = r.ReadFloat32("c2"), a = r.ReadFloat32("alpha");
        r.ReadUInt8("color none flags");
        byte alpha = (byte)Math.Round(Math.Clamp(a, 0f, 1f) * 255f);
        if (space == 1 /* sRGB */)
        {
            return new SKColor(
                (byte)Math.Round(Math.Clamp(c0, 0f, 1f) * 255f),
                (byte)Math.Round(Math.Clamp(c1, 0f, 1f) * 255f),
                (byte)Math.Round(Math.Clamp(c2, 0f, 1f) * 255f),
                alpha);
        }
        return new SKColor(0, 0, 0, alpha);
    }
}
