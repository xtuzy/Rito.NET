using System.Buffers.Binary;
using System.Text;

namespace Rito.NET.Protocol;

/// <summary>
/// 编码 RITOREQ1 / RITONAV1 / RITOSPQ1 / RITOFGH1 / RITONVQ1 消息。
/// </summary>
public static class RitoRequestEncoder
{
    public static byte[] EncodeOpenRequest(
        ulong sessionId,
        ulong requestId,
        double viewportWidth,
        double viewportHeight,
        double margin = 40,
        double rootFontSize = 16,
        double renderRatio = 1.0,
        uint spreadMode = 0,
        string href = "",
        string? anchorId = null,
        uint[]? nodePath = null,
        ulong? textOffset = null,
        double? progression = null)
    {
        using var ms = new MemoryStream();
        using var bw = new BinaryWriter(ms);

        WriteHeader(bw, "RITOREQ1");
        bw.Write(sessionId);
        bw.Write(requestId);

        WriteRecord(bw, w =>
        {
            w.Write(viewportWidth);
            w.Write(viewportHeight);
            w.Write(margin);
            w.Write(margin);
            w.Write(margin);
            w.Write(margin);
            w.Write(spreadMode); // 0=single, 1=double, 2=scrolled
            w.Write((byte)0);    // firstPageAlone
            w.Write(0.0);        // spreadGap
            w.Write(rootFontSize);
            w.Write((byte)0);    // lineHeightOverride = None
            w.Write((byte)0);    // fontFamilyOverride = None
            w.Write(renderRatio);
            w.Write((byte)0);    // lineHeightForce
            w.Write((byte)0);    // fontFamilyForce
        });

        WriteRecord(bw, w => WriteLocator(w, href, anchorId, nodePath, textOffset, progression));
        bw.Write(0u); // textProfile = platformStringRuns
        return FinishMessage(ms);
    }

    /// <summary>RITONAV1 (48 bytes): 上一页 (previous=0) / 下一页 (next=1)。</summary>
    public static byte[] EncodeAdjacent(ulong sessionId, ulong requestId, ulong fromArtifactId, bool next)
    {
        using var ms = new MemoryStream();
        using var bw = new BinaryWriter(ms);
        WriteHeader(bw, "RITONAV1");
        bw.Write(sessionId);
        bw.Write(requestId);
        bw.Write(fromArtifactId);
        bw.Write(next ? 1u : 0u);
        return FinishMessage(ms);
    }

    /// <summary>RITOSPQ1 (48 bytes): 按页表中的 spreadIndex 直接跳转。</summary>
    public static byte[] EncodeSpread(ulong sessionId, ulong requestId, ulong fromArtifactId, uint spreadIndex)
    {
        using var ms = new MemoryStream();
        using var bw = new BinaryWriter(ms);
        WriteHeader(bw, "RITOSPQ1");
        bw.Write(sessionId);
        bw.Write(requestId);
        bw.Write(fromArtifactId);
        bw.Write(spreadIndex);
        return FinishMessage(ms);
    }

    /// <summary>RITOFGH1 (48 bytes): 采纳/提交前景候选工件。</summary>
    public static byte[] EncodeForegroundHandoff(ulong sessionId, ulong? expectedVisibleArtifactId, ulong candidateArtifactId)
    {
        using var ms = new MemoryStream();
        using var bw = new BinaryWriter(ms);
        WriteHeader(bw, "RITOFGH1");
        bw.Write(sessionId);
        bw.Write(expectedVisibleArtifactId.HasValue ? 1u : 0u);
        bw.Write(expectedVisibleArtifactId ?? 0UL);
        bw.Write(candidateArtifactId);
        return FinishMessage(ms);
    }

    /// <summary>RITONVQ1 (tag 2): 查询指定段落/锚点落在哪一页。</summary>
    public static byte[] EncodeLocateQuery(
        ulong sessionId,
        ulong artifactId,
        string href,
        string? anchorId = null,
        uint[]? nodePath = null,
        ulong? textOffset = null,
        double? progression = null)
    {
        using var ms = new MemoryStream();
        using var bw = new BinaryWriter(ms);
        WriteHeader(bw, "RITONVQ1");
        bw.Write(sessionId);
        bw.Write((byte)2); // RitoLocateQuery
        bw.Write(artifactId);
        WriteRecord(bw, w => WriteLocator(w, href, anchorId, nodePath, textOffset, progression));
        return FinishMessage(ms);
    }

    /// <summary>RITONVQ1 (tag 4): 查询当前 revision 的完整页表（spreads/chapters/tocTargets）。</summary>
    public static byte[] EncodeLayoutQuery(ulong sessionId, ulong artifactId, bool whole = true)
    {
        using var ms = new MemoryStream();
        using var bw = new BinaryWriter(ms);
        WriteHeader(bw, "RITONVQ1");
        bw.Write(sessionId);
        bw.Write((byte)4); // RitoLayoutQuery
        bw.Write(artifactId);
        bw.Write((byte)(whole ? 1 : 0));
        return FinishMessage(ms);
    }

    private static void WriteHeader(BinaryWriter bw, string magic)
    {
        bw.Write(Encoding.ASCII.GetBytes(magic));
        bw.Write(1u);  // wire version
        bw.Write(0UL); // total length placeholder
    }

    private static byte[] FinishMessage(MemoryStream ms)
    {
        byte[] result = ms.ToArray();
        BinaryPrimitives.WriteUInt64LittleEndian(result.AsSpan(12, 8), (ulong)result.Length);
        return result;
    }

    private static void WriteLocator(
        BinaryWriter w, string href, string? anchorId, uint[]? nodePath, ulong? textOffset, double? progression)
    {
        WriteString(w, href);
        if (anchorId is not null) { w.Write((byte)1); WriteString(w, anchorId); }
        else w.Write((byte)0);

        if (nodePath is not null && textOffset.HasValue)
        {
            w.Write((byte)1);
            WriteRecord(w, sp =>
            {
                sp.Write((uint)nodePath.Length);
                foreach (uint part in nodePath) sp.Write(part);
                sp.Write(textOffset.Value);
            });
        }
        else w.Write((byte)0);

        w.Write((byte)0); // sourceRange = None

        if (progression.HasValue) { w.Write((byte)1); w.Write(progression.Value); }
        else w.Write((byte)0);
    }

    private static void WriteString(BinaryWriter w, string value)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(value);
        w.Write((uint)bytes.Length);
        w.Write(bytes);
    }

    private static void WriteRecord(BinaryWriter bw, Action<BinaryWriter> writeBody)
    {
        using var inner = new MemoryStream();
        using var iw = new BinaryWriter(inner);
        writeBody(iw);
        byte[] data = inner.ToArray();
        bw.Write((ulong)data.Length);
        bw.Write(data);
    }
}