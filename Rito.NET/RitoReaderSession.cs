using Rito.Bindings;
using Rito.NET.Protocol;
using Rito.NET.Render;
using SkiaSharp;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace Rito.NET;

/// <summary>单个 pinned 字体描述。同一会话内每个字体的 SHA-256 与 (GenericRole, Language) 组合都必须唯一。</summary>
public sealed record RitoPinnedFontInput(byte[] FontBytes, uint GenericRole = 0, string Language = "zh-CN");

/// <summary>
/// 面向宿主应用（MAUI / Avalonia / Console）的高层封装：打开 EPUB、读取目录、翻页/跳页、查页表与定位、渲染到 SkiaSharp。
/// </summary>
public sealed unsafe class RitoReaderSession : IDisposable
{
    private readonly List<SKTypeface> _typefaces;
    private readonly Dictionary<string, SKImage> _imageCache = new(StringComparer.Ordinal);
    private ulong _nextRequestId = 2;
    private bool _disposed;

    public RitoArtifact CurrentArtifact { get; private set; }

    private RitoReaderSession(RitoArtifact artifact, List<SKTypeface> typefaces)
    {
        CurrentArtifact = artifact;
        _typefaces = typefaces;
    }

    public static RitoReaderSession Open(
        byte[] epubBytes,
        byte[] fontBytes,
        string language = "zh-CN",
        double width = 800,
        double height = 600,
        double margin = 40,
        double rootFontSize = 16,
        double renderRatio = 1.0,
        string href = "",
        string? anchorId = null)
        => Open(
            epubBytes,
            [new RitoPinnedFontInput(fontBytes, GenericRole: 0, Language: language)],
            width, height, margin, rootFontSize, renderRatio, href, anchorId);

    public static RitoReaderSession Open(
        byte[] epubBytes,
        IReadOnlyList<RitoPinnedFontInput> fonts,
        double width = 800,
        double height = 600,
        double margin = 40,
        double rootFontSize = 16,
        double renderRatio = 1.0,
        string href = "",
        string? anchorId = null)
    {
        if (fonts.Count == 0)
            throw new ArgumentException("至少需要提供 1 个 pinned 字体。", nameof(fonts));

        byte[] reqBytes = RitoRequestEncoder.EncodeOpenRequest(
            sessionId: 1, requestId: 1,
            viewportWidth: width, viewportHeight: height,
            margin: margin, rootFontSize: rootFontSize, renderRatio: renderRatio,
            href: href, anchorId: anchorId);

        var handles = new List<GCHandle>(fonts.Count * 2);
        var faceStructs = new rito_pinned_font_face[fonts.Count];

        rito_owned_buffer artBuf = default;
        rito_owned_buffer errBuf = default;
        try
        {
            for (int i = 0; i < fonts.Count; i++)
            {
                var font = fonts[i];
                byte[] sha256Ascii = Encoding.ASCII.GetBytes(Convert.ToHexString(SHA256.HashData(font.FontBytes)).ToLowerInvariant());
                byte[] langAscii = Encoding.ASCII.GetBytes(font.Language);

                var fontHandle = GCHandle.Alloc(font.FontBytes, GCHandleType.Pinned);
                var langHandle = GCHandle.Alloc(langAscii, GCHandleType.Pinned);
                handles.Add(fontHandle);
                handles.Add(langHandle);

                faceStructs[i].bytes_data = (byte*)fontHandle.AddrOfPinnedObject();
                faceStructs[i].bytes_len = (ulong)font.FontBytes.Length;
                faceStructs[i].generic_role = font.GenericRole;
                faceStructs[i].language_data = (byte*)langHandle.AddrOfPinnedObject();
                faceStructs[i].language_len = (ulong)langAscii.Length;
                for (int h = 0; h < 64; h++)
                    faceStructs[i].sha256_hex[h] = sha256Ascii[h];
            }

            uint status;
            fixed (byte* pEpub = epubBytes)
            fixed (byte* pReq = reqBytes)
            fixed (rito_pinned_font_face* pFaces = faceStructs)
            {
                status = RitoFfi.rito_open_with_pinned_fonts(
                    pEpub, (ulong)epubBytes.Length,
                    pReq, (ulong)reqBytes.Length,
                    pFaces, (uint)faceStructs.Length,
                    &artBuf, &errBuf);
            }
            ThrowIfError(status, errBuf, "rito_open_with_pinned_fonts");

            var artifact = RitoArtifactDecoder.Decode(artBuf.ToManagedArray());
            AdoptCandidate(artifact.SessionId, expectedVisibleArtifactId: null, candidateArtifactId: artifact.ArtifactId, isSpreadPeek: false);

            var typefaces = new List<SKTypeface>(fonts.Count);
            foreach (var f in fonts)
            {
                var tf = SKTypeface.FromData(SKData.CreateCopy(f.FontBytes));
                if (tf is not null) typefaces.Add(tf);
            }
            if (typefaces.Count == 0)
                typefaces.Add(SKTypeface.Default);

            return new RitoReaderSession(artifact, typefaces);
        }
        finally
        {
            foreach (var h in handles)
                if (h.IsAllocated) h.Free();
            RitoFfi.rito_buffer_free(&artBuf);
            RitoFfi.rito_buffer_free(&errBuf);
        }
    }

    public RitoPublication ReadPublication()
    {
        rito_owned_buffer pubBuf = default;
        rito_owned_buffer errBuf = default;
        try
        {
            uint status = RitoFfi.rito_read_publication(CurrentArtifact.SessionId, &pubBuf, &errBuf);
            ThrowIfError(status, errBuf, "rito_read_publication");
            return RitoArtifactDecoder.DecodePublication(pubBuf.ToManagedArray());
        }
        finally
        {
            RitoFfi.rito_buffer_free(&pubBuf);
            RitoFfi.rito_buffer_free(&errBuf);
        }
    }

    public RitoArtifact TurnPage(bool next)
    {
        var req = RitoRequestEncoder.EncodeAdjacent(CurrentArtifact.SessionId, _nextRequestId++, CurrentArtifact.ArtifactId, next);
        return RequestAndCommit(req, isSpreadPeek: false);
    }

    public RitoArtifact JumpToSpread(uint spreadIndex)
    {
        var req = RitoRequestEncoder.EncodeSpread(CurrentArtifact.SessionId, _nextRequestId++, CurrentArtifact.ArtifactId, spreadIndex);
        return RequestAndCommit(req, isSpreadPeek: true);
    }

    public RitoRevisionLayout GetRevisionLayout(bool whole = true)
    {
        byte[] req = RitoRequestEncoder.EncodeLayoutQuery(CurrentArtifact.SessionId, CurrentArtifact.ArtifactId, whole);
        return RitoArtifactDecoder.DecodeLayoutResponse(CallResolveNavigation(req));
    }

    public RitoLocationResult Locate(string href, string? anchorId = null, uint[]? nodePath = null, ulong? textOffset = null, double? progression = null)
    {
        byte[] req = RitoRequestEncoder.EncodeLocateQuery(CurrentArtifact.SessionId, CurrentArtifact.ArtifactId, href, anchorId, nodePath, textOffset, progression);
        return RitoArtifactDecoder.DecodeLocationResponse(CallResolveNavigation(req));
    }

    public string ReadCurrentPageText(uint? pageIndex = null)
    {
        rito_owned_buffer pageBuf = default;
        rito_owned_buffer errBuf = default;
        try
        {
            uint status = RitoFfi.rito_read_page(
                CurrentArtifact.SessionId, CurrentArtifact.ArtifactId,
                pageIndex ?? CurrentArtifact.LocalPageIndex,
                &pageBuf, &errBuf);
            ThrowIfError(status, errBuf, "rito_read_page");
            return RitoArtifactDecoder.DecodePageText(pageBuf.ToManagedArray());
        }
        finally
        {
            RitoFfi.rito_buffer_free(&pageBuf);
            RitoFfi.rito_buffer_free(&errBuf);
        }
    }

    public SKImage? GetOrLoadImage(string href)
    {
        if (_imageCache.TryGetValue(href, out var cached)) return cached;

        byte[] hrefBytes = Encoding.UTF8.GetBytes(href);
        rito_owned_buffer resBuf = default;
        rito_owned_buffer errBuf = default;
        try
        {
            fixed (byte* pHref = hrefBytes)
            {
                if (RitoFfi.rito_read_resource(
                    CurrentArtifact.SessionId, CurrentArtifact.ArtifactId,
                    Bindings.RitoFfi.RITO_RESOURCE_KIND_IMAGE,
                    pHref, (ulong)hrefBytes.Length,
                    &resBuf, &errBuf) != Bindings.RitoFfi.RITO_STATUS_OK)
                    return null;
            }

            // 关键：rito_read_resource 返回的是 RITORES1 协议封装，必须先解包再交给 SKImage 解码
            var payload = RitoArtifactDecoder.DecodeResource(resBuf.ToManagedArray());
            var img = SKImage.FromEncodedData(payload.Bytes);
            if (img != null) _imageCache[href] = img;
            return img;
        }
        finally
        {
            RitoFfi.rito_buffer_free(&resBuf);
            RitoFfi.rito_buffer_free(&errBuf);
        }
    }

    public void Render(SKCanvas canvas, SKColor? background = null, SKColor? textColor = null)
    {
        canvas.Clear(background ?? SKColors.White);
        var target = new RitoSkiaPrimitiveTarget(canvas, _typefaces, GetOrLoadImage, background, textColor);
        target.Replay(CurrentArtifact.DisplayList);
    }

    public void RenderToPng(string outputPath)
    {
        double ratio = CurrentArtifact.DisplayList.Ratio;
        int w = Math.Max(1, (int)Math.Ceiling(CurrentArtifact.Width * ratio));
        int h = Math.Max(1, (int)Math.Ceiling(CurrentArtifact.Height * ratio));
        using var surface = SKSurface.Create(new SKImageInfo(w, h, SKColorType.Rgba8888, SKAlphaType.Premul));
        Render(surface.Canvas);
        using var snapshot = surface.Snapshot();
        using var data = snapshot.Encode(SKEncodedImageFormat.Png, 100);
        using var fs = File.OpenWrite(outputPath);
        data.SaveTo(fs);
    }

    public byte[] RenderToPng()
    {
        double ratio = CurrentArtifact.DisplayList.Ratio;
        int w = Math.Max(1, (int)Math.Ceiling(CurrentArtifact.Width * ratio));
        int h = Math.Max(1, (int)Math.Ceiling(CurrentArtifact.Height * ratio));
        using var surface = SKSurface.Create(new SKImageInfo(w, h, SKColorType.Rgba8888, SKAlphaType.Premul));
        Render(surface.Canvas);
        using var snapshot = surface.Snapshot();
        using var data = snapshot.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }

    private RitoArtifact RequestAndCommit(byte[] reqBytes, bool isSpreadPeek)
    {
        rito_owned_buffer artBuf = default;
        rito_owned_buffer errBuf = default;
        try
        {
            uint status;
            fixed (byte* pReq = reqBytes)
            {
                status = isSpreadPeek
                    ? RitoFfi.rito_peek_spread(CurrentArtifact.SessionId, pReq, (ulong)reqBytes.Length, &artBuf, &errBuf)
                    : RitoFfi.rito_request_adjacent(CurrentArtifact.SessionId, pReq, (ulong)reqBytes.Length, &artBuf, &errBuf);
            }
            ThrowIfError(status, errBuf, isSpreadPeek ? "rito_peek_spread" : "rito_request_adjacent");

            var candidate = RitoArtifactDecoder.Decode(artBuf.ToManagedArray());
            AdoptCandidate(CurrentArtifact.SessionId, CurrentArtifact.ArtifactId, candidate.ArtifactId, isSpreadPeek);

            ulong oldId = CurrentArtifact.ArtifactId;
            CurrentArtifact = candidate;

            rito_owned_buffer relErr = default;
            RitoFfi.rito_release_artifact(CurrentArtifact.SessionId, oldId, &relErr);
            RitoFfi.rito_buffer_free(&relErr);
            return candidate;
        }
        finally
        {
            RitoFfi.rito_buffer_free(&artBuf);
            RitoFfi.rito_buffer_free(&errBuf);
        }
    }

    private static void AdoptCandidate(ulong sessionId, ulong? expectedVisibleArtifactId, ulong candidateArtifactId, bool isSpreadPeek)
    {
        byte[] handoff = RitoRequestEncoder.EncodeForegroundHandoff(sessionId, expectedVisibleArtifactId, candidateArtifactId);
        rito_owned_buffer ackBuf = default;
        rito_owned_buffer errBuf = default;
        try
        {
            uint status;
            fixed (byte* pHandoff = handoff)
            {
                status = isSpreadPeek
                    ? RitoFfi.rito_commit_peeked_artifact(sessionId, pHandoff, (ulong)handoff.Length, &ackBuf, &errBuf)
                    : RitoFfi.rito_adopt_foreground_candidate(sessionId, pHandoff, (ulong)handoff.Length, &ackBuf, &errBuf);
            }
            ThrowIfError(status, errBuf, isSpreadPeek ? "rito_commit_peeked_artifact" : "rito_adopt_foreground_candidate");
        }
        finally
        {
            RitoFfi.rito_buffer_free(&ackBuf);
            RitoFfi.rito_buffer_free(&errBuf);
        }
    }

    private byte[] CallResolveNavigation(byte[] reqBytes)
    {
        rito_owned_buffer resBuf = default;
        rito_owned_buffer errBuf = default;
        try
        {
            uint status;
            fixed (byte* pReq = reqBytes)
            {
                status = RitoFfi.rito_resolve_navigation(CurrentArtifact.SessionId, pReq, (ulong)reqBytes.Length, &resBuf, &errBuf);
            }
            ThrowIfError(status, errBuf, "rito_resolve_navigation");
            return resBuf.ToManagedArray();
        }
        finally
        {
            RitoFfi.rito_buffer_free(&resBuf);
            RitoFfi.rito_buffer_free(&errBuf);
        }
    }

    private static void ThrowIfError(uint status, rito_owned_buffer errBuf, string op)
    {
        if (status == Bindings.RitoFfi.RITO_STATUS_OK) return;
        string msg = errBuf.data != null && errBuf.len > 0
            ? Encoding.UTF8.GetString(errBuf.ToManagedArray())
            : "(无详细错误)";
        throw new InvalidOperationException($"{op} 失败 (status={status}): {msg}");
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        foreach (var img in _imageCache.Values) img.Dispose();
        _imageCache.Clear();
        foreach (var tf in _typefaces) tf.Dispose();
        _typefaces.Clear();

        rito_owned_buffer err = default;
        RitoFfi.rito_release_artifact(CurrentArtifact.SessionId, CurrentArtifact.ArtifactId, &err);
        RitoFfi.rito_buffer_free(&err);
        RitoFfi.rito_dispose(CurrentArtifact.SessionId, &err);
        RitoFfi.rito_buffer_free(&err);
    }
}