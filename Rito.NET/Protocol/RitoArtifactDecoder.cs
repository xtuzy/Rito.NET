namespace Rito.NET.Protocol;

public sealed record RitoArtifact(
    ulong SessionId,
    ulong ArtifactId,
    uint LocalPageIndex,
    uint LocalSpreadIndex,
    IReadOnlyList<uint> LocalPageIndexes,
    double Width,
    double Height,
    uint? BookPageIndex,
    uint? BookPageCount,
    RitoPrimitiveList DisplayList,
    IReadOnlyList<string> Resources,
    IReadOnlyList<string> Fonts);

public sealed record RitoSpreadPages(uint LeftPageIndex, uint? RightPageIndex);
public sealed record RitoChapterPages(uint SpineIndex, uint StartPage, uint EndPage, double? Extent);
public sealed record RitoTocTargetPage(uint TocId, uint PageIndex);

public sealed record RitoRevisionLayout(
    uint PageCount,
    IReadOnlyList<RitoSpreadPages> Spreads,
    IReadOnlyList<RitoChapterPages> Chapters,
    IReadOnlyList<RitoTocTargetPage> TocTargets,
    IReadOnlyList<uint?> ActiveTocEntryByPage,
    bool Complete);

public enum RitoLocationStatus { Found, NotLaidOut, Unavailable }
public sealed record RitoLocationResult(RitoLocationStatus Status, uint? PageIndex = null, bool Drawn = false, byte MatchedBy = 0, double? BlockOffset = null);

public sealed record RitoPublicationMetadata(string Title, string Language, string Identifier, string? Creator);
public sealed record RitoPublicationSpineItem(uint SpineIndex, uint? LinearIndex, string Idref, string Href);

public enum RitoTocTargetKind { Locator, External, Unresolved }
public sealed record RitoPublicationTocEntry(
    uint TocId,
    string Label,
    RitoTocTargetKind TargetKind,
    uint? SpineIndex,
    string Href,
    string? AnchorId,
    IReadOnlyList<RitoPublicationTocEntry> Children);

public sealed record RitoPublication(
    uint ProtocolVersion,
    ulong SessionId,
    RitoPublicationMetadata Metadata,
    IReadOnlyList<RitoPublicationSpineItem> Spine,
    IReadOnlyList<RitoPublicationTocEntry> Toc);

public sealed record RitoResourcePayload(
    ulong ArtifactId,
    uint Kind,
    string Href,
    string MediaType,
    byte[] Bytes,
    uint? Width,
    uint? Height);

/// <summary>
/// ?????? RITOART1 (protocol version 10)???RITOPUB1???RITONVR1???RITOPGR1 ??? RITORES1???
/// </summary>
public static class RitoArtifactDecoder
{
    public const uint WireVersion = 1;
    public const uint ProtocolVersion = 10;

    public static RitoArtifact Decode(byte[] bytes)
    {
        var r = new RitoBinaryReader(bytes);
        r.ExpectMagic("RITOART1", "artifact magic");
        if (r.ReadUInt32("wire version") != WireVersion)
            throw new FormatException("???????????? RITOART1 wire version");
        if (r.ReadUInt64("total length") != (ulong)bytes.Length)
            throw new FormatException("RITOART1 ?????????????????????????????????");

        uint proto = r.ReadUInt32("protocol version");
        if (proto != ProtocolVersion)
            throw new FormatException($"???????????? protocol version: {proto}????????? {ProtocolVersion}???");
        r.ReadUInt32("capability profile");

        ulong sessionId = r.ReadUInt64("sessionId");
        r.ReadUInt64("requestId");
        r.ReadUInt64("revisionId");
        r.ReadUInt32("revisionVersion");
        ulong artifactId = r.ReadUInt64("artifactId");

        r.SkipRecord("locator");
        r.ReadUInt32("matchedBy");
        uint localPageIndex = r.ReadUInt32("localPageIndex");
        uint localSpreadIndex = r.ReadUInt32("localSpreadIndex");

        uint lpCount = r.Count("localPageIndexes");
        var localPageIndexes = new uint[lpCount];
        for (int i = 0; i < lpCount; i++) localPageIndexes[i] = r.ReadUInt32("localPageIndex");

        double width = r.ReadFloat64("width");
        double height = r.ReadFloat64("height");
        uint? bookPageIndex = r.ReadOptionValue("bookPageIndex", () => r.ReadUInt32("bookPageIndex"));
        uint? bookPageCount = r.ReadOptionValue("bookPageCount", () => r.ReadUInt32("bookPageCount"));
        r.ReadOptionValue("targetBlockOffset", () => r.ReadFloat64("targetBlockOffset"));

        r.ReadUInt32("nav prev");
        r.ReadUInt32("nav next");
        r.ReadUInt32("textProfile");

        var dlRec = r.ReadRecord("displayList");
        uint dlVer = dlRec.ReadUInt32("dl version");
        uint dlCount = dlRec.ReadUInt32("dl count");
        ulong dlBytesLen = dlRec.ReadUInt64("dl bytes len");
        byte[] dlBytes = dlRec.Take((int)dlBytesLen, "dl bytes").ToArray();
        dlRec.Finish("displayList");

        var displayList = RitoPrimitiveListDecoder.Decode(dlBytes);
        if (displayList.FormatVersion != dlVer || displayList.Commands.Count != dlCount)
            throw new FormatException("displayList ???????????? RITODL1 ?????????");

        uint resCount = r.Count("resources");
        var resources = new List<string>((int)resCount);
        for (uint i = 0; i < resCount; i++)
        {
            var rec = r.ReadRecord("resource");
            rec.ReadUInt32("kind");
            resources.Add(rec.ReadString("href"));
            rec.Finish("resource");
        }

        uint fontCount = r.Count("fonts");
        var fonts = new List<string>((int)fontCount);
        for (uint i = 0; i < fontCount; i++)
        {
            var rec = r.ReadRecord("font");
            fonts.Add(rec.ReadString("family"));
            rec.ReadString("href");
            rec.ReadString("style");
            rec.ReadUInt16("weight");
            rec.ReadString("shapeFingerprint");
            rec.ReadUInt64("byteLength");
            uint fc = rec.Count("fontFeatures");
            for (uint f = 0; f < fc; f++)
            {
                rec.ReadString("tag");
                rec.ReadUInt32("value");
            }
            rec.Finish("font");
        }

        return new RitoArtifact(
            sessionId, artifactId,
            localPageIndex, localSpreadIndex, localPageIndexes,
            width, height, bookPageIndex, bookPageCount,
            displayList, resources, fonts);
    }

    /// <summary>?????? RITORES1??????????????????????????????????????????/??????/????????????????????????</summary>
    public static RitoResourcePayload DecodeResource(byte[] bytes)
    {
        var r = new RitoBinaryReader(bytes);
        r.ExpectMagic("RITORES1", "resource magic");
        if (r.ReadUInt32("wire version") != WireVersion)
            throw new FormatException("???????????? RITORES1 wire version");
        if (r.ReadUInt64("total length") != (ulong)bytes.Length)
            throw new FormatException("RITORES1 ???????????????");

        ulong artifactId = r.ReadUInt64("artifactId");
        uint kind = r.ReadUInt32("resource kind");
        string href = r.ReadString("href");
        string mediaType = r.ReadString("mediaType");
        ulong rawLen = r.ReadUInt64("resource bytes length");
        byte[] rawBytes = r.Take((int)rawLen, "resource bytes").ToArray();
        uint? width = r.ReadOptionValue("width", () => r.ReadUInt32("width"));
        uint? height = r.ReadOptionValue("height", () => r.ReadUInt32("height"));
        r.Finish("resource");

        return new RitoResourcePayload(artifactId, kind, href, mediaType, rawBytes, width, height);
    }

    public static RitoPublication DecodePublication(byte[] bytes)
    {
        var r = new RitoBinaryReader(bytes);
        r.ExpectMagic("RITOPUB1", "publication magic");
        if (r.ReadUInt32("wire version") != WireVersion)
            throw new FormatException("???????????? RITOPUB1 wire version");
        if (r.ReadUInt64("total length") != (ulong)bytes.Length)
            throw new FormatException("RITOPUB1 ???????????????");

        uint proto = r.ReadUInt32("protocol version");
        if (proto != ProtocolVersion)
            throw new FormatException($"???????????? publication protocol version: {proto}????????? {ProtocolVersion}???");

        ulong sessionId = r.ReadUInt64("sessionId");

        var metaRec = r.ReadRecord("metadata");
        var metadata = new RitoPublicationMetadata(
            metaRec.ReadString("title"),
            metaRec.ReadString("language"),
            metaRec.ReadString("identifier"),
            metaRec.ReadOption("creator", () => metaRec.ReadString("creator")));
        metaRec.Finish("metadata");

        uint spineCount = r.Count("spine");
        var spine = new RitoPublicationSpineItem[spineCount];
        for (int i = 0; i < spineCount; i++)
        {
            var sr = r.ReadRecord("spine item");
            spine[i] = new RitoPublicationSpineItem(
                sr.ReadUInt32("spineIndex"),
                sr.ReadOptionValue("linearIndex", () => sr.ReadUInt32("linearIndex")),
                sr.ReadString("idref"),
                sr.ReadString("href"));
            sr.Finish("spine item");
        }

        var toc = ReadTocEntries(r);
        r.Finish("publication");
        return new RitoPublication(proto, sessionId, metadata, spine, toc);
    }

    private static List<RitoPublicationTocEntry> ReadTocEntries(RitoBinaryReader reader)
    {
        uint count = reader.Count("toc count");
        var list = new List<RitoPublicationTocEntry>((int)count);
        for (uint i = 0; i < count; i++)
        {
            var rec = reader.ReadRecord("toc entry");
            uint tocId = rec.ReadUInt32("tocId");
            string label = rec.ReadString("label");
            byte tag = rec.ReadUInt8("target tag");

            RitoTocTargetKind kind;
            uint? spineIndex = null;
            string href = "";
            string? anchorId = null;

            switch (tag)
            {
                case 0:
                    kind = RitoTocTargetKind.Locator;
                    spineIndex = rec.ReadUInt32("spineIndex");
                    var loc = rec.ReadRecord("locator");
                    href = loc.ReadString("href");
                    anchorId = loc.ReadOption("anchorId", () => loc.ReadString("anchorId"));
                    loc.ReadOption("sourcePoint", () => { loc.SkipRecord("sourcePoint"); return ""; });
                    loc.ReadOption("sourceRange", () => { loc.SkipRecord("sourceRange"); return ""; });
                    loc.ReadOptionValue("progression", () => loc.ReadFloat64("progression"));
                    loc.Finish("locator");
                    break;
                case 1:
                    kind = RitoTocTargetKind.External;
                    href = rec.ReadString("external href");
                    break;
                case 2:
                    kind = RitoTocTargetKind.Unresolved;
                    href = rec.ReadString("unresolved href");
                    break;
                default:
                    throw new FormatException($"?????? TOC target tag: {tag}");
            }

            var children = ReadTocEntries(rec);
            rec.Finish("toc entry");
            list.Add(new RitoPublicationTocEntry(tocId, label, kind, spineIndex, href, anchorId, children));
        }
        return list;
    }

    public static RitoLocationResult DecodeLocationResponse(byte[] bytes)
    {
        var r = OpenNavHeader(bytes, expectedTag: 1);
        byte locTag = r.ReadUInt8("location tag");
        return locTag switch
        {
            0 => new RitoLocationResult(
                RitoLocationStatus.Found,
                PageIndex: r.ReadUInt32("located page"),
                Drawn: r.ReadUInt8("drawn") == 1,
                MatchedBy: r.ReadUInt8("matchedBy"),
                BlockOffset: r.ReadOptionValue("blockOffset", () => r.ReadFloat64("blockOffset"))),
            1 => new RitoLocationResult(RitoLocationStatus.NotLaidOut),
            2 => new RitoLocationResult(RitoLocationStatus.Unavailable),
            _ => throw new FormatException($"?????? location tag: {locTag}")
        };
    }

    public static RitoRevisionLayout DecodeLayoutResponse(byte[] bytes)
    {
        var r = OpenNavHeader(bytes, expectedTag: 3);
        uint pageCount = r.ReadUInt32("layout page count");

        uint spreadCount = r.Count("spreads");
        var spreads = new RitoSpreadPages[spreadCount];
        for (int i = 0; i < spreadCount; i++)
            spreads[i] = new RitoSpreadPages(r.ReadUInt32("left"), r.ReadOptionValue("right", () => r.ReadUInt32("right")));

        uint chapCount = r.Count("chapters");
        var chapters = new RitoChapterPages[chapCount];
        for (int i = 0; i < chapCount; i++)
            chapters[i] = new RitoChapterPages(
                r.ReadUInt32("spineIndex"), r.ReadUInt32("startPage"), r.ReadUInt32("endPage"),
                r.ReadOptionValue("extent", () => r.ReadFloat64("extent")));

        uint tocCount = r.Count("tocTargets");
        var tocs = new RitoTocTargetPage[tocCount];
        for (int i = 0; i < tocCount; i++)
            tocs[i] = new RitoTocTargetPage(r.ReadUInt32("tocId"), r.ReadUInt32("pageIndex"));

        uint activeCount = r.Count("activeTocEntryByPage");
        var active = new uint?[activeCount];
        for (int i = 0; i < activeCount; i++)
            active[i] = r.ReadOptionValue("tocId", () => r.ReadUInt32("tocId"));

        bool complete = r.ReadUInt8("complete") == 1;
        return new RitoRevisionLayout(pageCount, spreads, chapters, tocs, active, complete);
    }

    public static string DecodePageText(byte[] bytes)
    {
        var r = new RitoBinaryReader(bytes);
        r.ExpectMagic("RITOPGR1", "page records magic");
        if (r.ReadUInt32("wire version") != WireVersion)
            throw new FormatException("???????????? RITOPGR1 wire version");
        if (r.ReadUInt64("total length") != (ulong)bytes.Length)
            throw new FormatException("RITOPGR1 ???????????????");
        r.ReadUInt64("artifactId");
        r.ReadUInt32("pageIndex");

        uint hitCount = r.Count("hits");
        for (uint i = 0; i < hitCount; i++) r.SkipRecord("hit");
        uint semCount = r.Count("semantics");
        for (uint i = 0; i < semCount; i++) r.SkipRecord("semantic node");

        return r.ReadString("page text");
    }

    private static RitoBinaryReader OpenNavHeader(byte[] bytes, byte expectedTag)
    {
        var r = new RitoBinaryReader(bytes);
        r.ExpectMagic("RITONVR1", "navigation magic");
        if (r.ReadUInt32("wire version") != WireVersion)
            throw new FormatException("???????????? RITONVR1 wire version");
        if (r.ReadUInt64("total length") != (ulong)bytes.Length)
            throw new FormatException("RITONVR1 ???????????????");
        byte tag = r.ReadUInt8("result tag");
        if (tag != expectedTag)
            throw new FormatException($"RITONVR1 result tag ?????????: {tag}????????? {expectedTag}???");
        return r;
    }
}