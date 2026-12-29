#if BROWSER
using System;
using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Rito.Bindings;

public unsafe partial struct rito_owned_buffer
{
    [NativeTypeName("uint8_t *")]
    public byte* data;

    [NativeTypeName("uint64_t")]
    public ulong len;

    [NativeTypeName("uint64_t")]
    public ulong capacity;

    public readonly byte[] ToManagedArray()
    {
        if (data == null || len == 0) return [];
        var result = new byte[(int)len];
        Marshal.Copy((IntPtr)data, result, 0, (int)len);
        return result;
    }
}

public unsafe partial struct rito_pinned_font_face
{
    [NativeTypeName("const uint8_t *")]
    public byte* bytes_data;

    [NativeTypeName("uint64_t")]
    public ulong bytes_len;

    [NativeTypeName("uint8_t[64]")]
    public fixed byte sha256_hex[64];

    [NativeTypeName("uint32_t")]
    public uint generic_role;

    [NativeTypeName("const uint8_t *")]
    public byte* language_data;

    [NativeTypeName("uint64_t")]
    public ulong language_len;
}

/// <summary>
/// Browser (WebAssembly) implementation of <see cref="RitoFfi"/>.
/// Exposes the EXACT same public API and pointer-based signatures as the
/// ClangSharpPInvokeGenerator-generated RitoFfi.g.cs so Rito.NET calls the
/// same Rito.Bindings API on Desktop, Android, iOS, and Web without #if branches.
/// </summary>
[SupportedOSPlatform("browser")]
public static unsafe partial class RitoFfi
{
    private const string ModuleName = "rito";
    private static bool _loaded;

    /// <summary>
    /// Must be awaited once on browser startup before calling any rito_* function.
    /// </summary>
    public static async Task InitializeBrowserAsync(string moduleUrl = "../rito/rito_interop.js")
    {
        if (_loaded) return;
        await JSHost.ImportAsync(ModuleName, moduleUrl);
        await JsEnsureInit();
        _loaded = true;
    }

    // -------------------------------------------------------------------------
    // Memory / Buffer lifecycle
    // -------------------------------------------------------------------------

    public static void rito_buffer_free(rito_owned_buffer* buffer)
    {
        if (buffer == null) return;
        if (buffer->data != null)
            Marshal.FreeHGlobal((IntPtr)buffer->data);
        buffer->data = null;
        buffer->len = 0;
        buffer->capacity = 0;
    }

    // -------------------------------------------------------------------------
    // Session open / shards / dispose
    // -------------------------------------------------------------------------

    public static uint rito_open(
        byte* publication_data, ulong publication_len,
        byte* request_data, ulong request_len,
        rito_owned_buffer* artifact_out, rito_owned_buffer* error_out)
    {
        try
        {
            var pub = CopyIn(publication_data, publication_len);
            var req = CopyIn(request_data, request_len);
            var sessionId = ReadSessionIdFromRequest(req).ToString();
            var result = JsOpen(pub, sessionId, req);
            WriteBuffer(result, artifact_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, artifact_out, error_out); }
    }

    public static uint rito_open_with_pinned_fonts(
        byte* publication_data, ulong publication_len,
        byte* request_data, ulong request_len,
        rito_pinned_font_face* faces, uint face_count,
        rito_owned_buffer* artifact_out, rito_owned_buffer* error_out)
    {
        try
        {
            var pub = CopyIn(publication_data, publication_len);
            var req = CopyIn(request_data, request_len);
            var sessionId = ReadSessionIdFromRequest(req).ToString();
            PackFaces(faces, face_count, out var metaJson, out var packedBytes, out var faceLengths);
            var result = JsOpenWithPinnedFonts(pub, sessionId, req, metaJson, packedBytes, faceLengths);
            WriteBuffer(result, artifact_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, artifact_out, error_out); }
    }

    public static uint rito_open_shards_with_pinned_fonts(
        byte* skeleton_data, ulong skeleton_len,
        byte* key_data, ulong key_len,
        byte* request_data, ulong request_len,
        rito_pinned_font_face* faces, uint face_count,
        rito_owned_buffer* artifact_out, rito_owned_buffer* error_out)
    {
        try
        {
            var skel = CopyIn(skeleton_data, skeleton_len);
            var key = key_data != null && key_len > 0 ? CopyIn(key_data, key_len) : null;
            var req = CopyIn(request_data, request_len);
            var sessionId = ReadSessionIdFromRequest(req).ToString();
            PackFaces(faces, face_count, out var metaJson, out var packedBytes, out var faceLengths);
            var result = JsOpenShardsWithPinnedFonts(skel, key, sessionId, req, metaJson, packedBytes, faceLengths);
            WriteBuffer(result, artifact_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, artifact_out, error_out); }
    }

    public static uint rito_supply_shard(
        ulong session_id, byte* shard_data, ulong shard_len,
        byte* key_data, ulong key_len,
        uint* shard_id_out, rito_owned_buffer* error_out)
    {
        try
        {
            var shard = CopyIn(shard_data, shard_len);
            var key = key_data != null && key_len > 0 ? CopyIn(key_data, key_len) : null;
            var id = (uint)JsSupplyShard(session_id.ToString(), shard, key);
            if (shard_id_out != null) *shard_id_out = id;
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { WriteError(ex, error_out); return RITO_STATUS_ENGINE_ERROR; }
    }

    public static uint rito_content_shards_near(
        ulong session_id, byte* href_data, ulong href_len,
        rito_owned_buffer* shards_out, rito_owned_buffer* error_out)
    {
        try
        {
            var href = CopyUtf8(href_data, href_len);
            var ids = JsContentShardsNear(session_id.ToString(), href);
            var bytes = new byte[ids.Length * 4];
            Buffer.BlockCopy(ids, 0, bytes, 0, bytes.Length);
            WriteBuffer(bytes, shards_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, shards_out, error_out); }
    }

    public static uint rito_dispose(ulong session_id, rito_owned_buffer* error_out)
    {
        try
        {
            JsDispose(session_id.ToString());
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { WriteError(ex, error_out); return RITO_STATUS_ENGINE_ERROR; }
    }

    // -------------------------------------------------------------------------
    // Publication / Navigation / Artifacts / Background
    // -------------------------------------------------------------------------

    public static uint rito_read_publication(
        ulong session_id, rito_owned_buffer* publication_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsPublication(session_id.ToString()), publication_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, publication_out, error_out); }
    }

    public static uint rito_request_artifact(
        ulong session_id, byte* request_data, ulong request_len,
        rito_owned_buffer* artifact_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsRequestArtifact(session_id.ToString(), CopyIn(request_data, request_len)), artifact_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, artifact_out, error_out); }
    }

    public static uint rito_request_adjacent(
        ulong session_id, byte* request_data, ulong request_len,
        rito_owned_buffer* artifact_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsRequestAdjacent(session_id.ToString(), CopyIn(request_data, request_len)), artifact_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, artifact_out, error_out); }
    }

    public static uint rito_peek_adjacent(
        ulong session_id, byte* request_data, ulong request_len,
        rito_owned_buffer* artifact_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsPeekAdjacent(session_id.ToString(), CopyIn(request_data, request_len)), artifact_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, artifact_out, error_out); }
    }

    public static uint rito_peek_spread(
        ulong session_id, byte* request_data, ulong request_len,
        rito_owned_buffer* artifact_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsPeekSpread(session_id.ToString(), CopyIn(request_data, request_len)), artifact_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, artifact_out, error_out); }
    }

    public static uint rito_adopt_foreground_candidate(
        ulong session_id, byte* request_data, ulong request_len,
        rito_owned_buffer* ack_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsAdoptForegroundCandidate(session_id.ToString(), CopyIn(request_data, request_len)), ack_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, ack_out, error_out); }
    }

    public static uint rito_commit_peeked_artifact(
        ulong session_id, byte* request_data, ulong request_len,
        rito_owned_buffer* ack_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsCommitPeekedArtifact(session_id.ToString(), CopyIn(request_data, request_len)), ack_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, ack_out, error_out); }
    }

    public static uint rito_advance_background(
        ulong session_id, byte* request_data, ulong request_len,
        rito_owned_buffer* advance_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsAdvanceBackgroundOnce(session_id.ToString(), CopyIn(request_data, request_len)), advance_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, advance_out, error_out); }
    }

    public static uint rito_adopt_background_candidate(
        ulong session_id, byte* request_data, ulong request_len,
        rito_owned_buffer* ack_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsAdoptBackgroundCandidate(session_id.ToString(), CopyIn(request_data, request_len)), ack_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, ack_out, error_out); }
    }

    public static uint rito_release_artifact(
        ulong session_id, ulong artifact_id, rito_owned_buffer* error_out)
    {
        try
        {
            JsReleaseArtifact(session_id.ToString(), artifact_id.ToString());
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { WriteError(ex, error_out); return RITO_STATUS_ENGINE_ERROR; }
    }

    // -------------------------------------------------------------------------
    // Resources / Pages / Footnotes / Queries
    // -------------------------------------------------------------------------

    public static uint rito_read_resource(
        ulong session_id, ulong artifact_id, uint kind_u32,
        byte* href_data, ulong href_len,
        rito_owned_buffer* resource_out, rito_owned_buffer* error_out)
    {
        try
        {
            var href = CopyUtf8(href_data, href_len);
            WriteBuffer(JsReadResource(session_id.ToString(), artifact_id.ToString(), (int)kind_u32, href), resource_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, resource_out, error_out); }
    }

    public static uint rito_read_page(
        ulong session_id, ulong artifact_id, uint page_index,
        rito_owned_buffer* page_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsReadPage(session_id.ToString(), artifact_id.ToString(), (int)page_index), page_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, page_out, error_out); }
    }

    public static uint rito_read_footnote(
        ulong session_id, ulong artifact_id,
        byte* key_data, ulong key_len,
        rito_owned_buffer* footnote_out, rito_owned_buffer* error_out)
    {
        try
        {
            var key = CopyUtf8(key_data, key_len);
            WriteBuffer(JsReadFootnote(session_id.ToString(), artifact_id.ToString(), key), footnote_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, footnote_out, error_out); }
    }

    public static uint rito_search(
        ulong session_id, byte* request_data, ulong request_len,
        rito_owned_buffer* response_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsSearch(session_id.ToString(), CopyIn(request_data, request_len)), response_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, response_out, error_out); }
    }

    public static uint rito_get_text_range_geometry(
        ulong session_id, byte* request_data, ulong request_len,
        rito_owned_buffer* geometry_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsTextRangeGeometry(session_id.ToString(), CopyIn(request_data, request_len)), geometry_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, geometry_out, error_out); }
    }

    public static uint rito_resolve_exact_source_range(
        ulong session_id, byte* request_data, ulong request_len,
        rito_owned_buffer* resolution_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsExactSourceRange(session_id.ToString(), CopyIn(request_data, request_len)), resolution_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, resolution_out, error_out); }
    }

    public static uint rito_resolve_text_interaction(
        ulong session_id, byte* request_data, ulong request_len,
        rito_owned_buffer* response_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsTextInteraction(session_id.ToString(), CopyIn(request_data, request_len)), response_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, response_out, error_out); }
    }

    public static uint rito_resolve_annotation(
        ulong session_id, byte* request_data, ulong request_len,
        rito_owned_buffer* response_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsAnnotation(session_id.ToString(), CopyIn(request_data, request_len)), response_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, response_out, error_out); }
    }

    public static uint rito_resolve_navigation(
        ulong session_id, byte* request_data, ulong request_len,
        rito_owned_buffer* response_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsNavigation(session_id.ToString(), CopyIn(request_data, request_len)), response_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, response_out, error_out); }
    }

    // -------------------------------------------------------------------------
    // Fonts
    // -------------------------------------------------------------------------

    public static uint rito_font_catalog(
        ulong session_id, rito_owned_buffer* catalog_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsFontCatalog(session_id.ToString()), catalog_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, catalog_out, error_out); }
    }

    public static uint rito_unresolved_font_families(
        ulong session_id, byte* list_data, ulong list_len,
        rito_owned_buffer* names_out, rito_owned_buffer* error_out)
    {
        try
        {
            WriteBuffer(JsUnresolvedFontFamilies(session_id.ToString(), CopyUtf8(list_data, list_len)), names_out);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { return Fail(ex, names_out, error_out); }
    }

    public static uint rito_add_host_font_faces(
        ulong session_id, rito_pinned_font_face* faces, uint face_count,
        rito_owned_buffer* error_out)
    {
        try
        {
            PackFaces(faces, face_count, out var metaJson, out var packedBytes, out var faceLengths);
            JsAddHostFontFaces(session_id.ToString(), metaJson, packedBytes, faceLengths);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { WriteError(ex, error_out); return RITO_STATUS_ENGINE_ERROR; }
    }

    public static uint rito_remove_host_font_faces(
        ulong session_id, byte* sha256_hex, uint count,
        rito_owned_buffer* error_out)
    {
        try
        {
            var hashes = new string[count];
            for (int i = 0; i < count; i++)
                hashes[i] = Encoding.ASCII.GetString(new ReadOnlySpan<byte>(sha256_hex + i * 64, 64));
            JsRemoveHostFontFaces(session_id.ToString(), hashes);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { WriteError(ex, error_out); return RITO_STATUS_ENGINE_ERROR; }
    }

    public static uint rito_mark_font_family_unavailable(
        ulong session_id, byte* family_data, ulong family_len,
        rito_owned_buffer* error_out)
    {
        try
        {
            JsMarkFontFamiliesUnavailable(session_id.ToString(), [CopyUtf8(family_data, family_len)]);
            return RITO_STATUS_OK;
        }
        catch (Exception ex) { WriteError(ex, error_out); return RITO_STATUS_ENGINE_ERROR; }
    }

    // -------------------------------------------------------------------------
    // Internal marshalling helpers (flat arrays — zero JSObject hacks)
    // -------------------------------------------------------------------------

    private static void PackFaces(
        rito_pinned_font_face* faces, uint faceCount,
        out string metaJson, out byte[] packedBytes, out int[] faceLengths)
    {
        faceLengths = new int[faceCount];
        int total = 0;
        for (int i = 0; i < faceCount; i++)
        {
            int len = checked((int)faces[i].bytes_len);
            faceLengths[i] = len;
            total += len;
        }

        packedBytes = new byte[total];
        int offset = 0;

        using var ms = new System.IO.MemoryStream();
        using (var writer = new Utf8JsonWriter(ms))
        {
            writer.WriteStartObject();
            writer.WriteNumber("schemaVersion", 1);
            writer.WriteStartArray("faces");

            for (int i = 0; i < faceCount; i++)
            {
                var f = faces[i];
                int len = faceLengths[i];
                if (len > 0 && f.bytes_data != null)
                    Marshal.Copy((IntPtr)f.bytes_data, packedBytes, offset, len);
                offset += len;

                var sha = Encoding.ASCII.GetString(new ReadOnlySpan<byte>(f.sha256_hex, 64));
                var lang = f.language_data != null && f.language_len > 0
                    ? Encoding.ASCII.GetString(new ReadOnlySpan<byte>(f.language_data, checked((int)f.language_len)))
                    : null;

                writer.WriteStartObject();
                writer.WriteString("expectedSha256", sha);
                var roleName = f.generic_role switch
                {
                    RITO_PINNED_FONT_ROLE_SERIF => "serif",
                    RITO_PINNED_FONT_ROLE_SANS_SERIF => "sansSerif",
                    RITO_PINNED_FONT_ROLE_MONOSPACE => "monospace",
                    _ => throw new ArgumentOutOfRangeException(nameof(faces), $"Unsupported generic_role: {f.generic_role}")
                };
                writer.WriteString("genericRole", roleName);
                if (lang is not null)
                    writer.WriteString("language", lang);
                writer.WriteEndObject();
            }

            writer.WriteEndArray();
            writer.WriteEndObject();
        }

        metaJson = Encoding.UTF8.GetString(ms.ToArray());
    }

    private static byte[] CopyIn(byte* ptr, ulong len)
    {
        if (ptr == null || len == 0) return [];
        var buf = new byte[checked((int)len)];
        Marshal.Copy((IntPtr)ptr, buf, 0, buf.Length);
        return buf;
    }

    private static string CopyUtf8(byte* ptr, ulong len)
        => ptr == null || len == 0 ? string.Empty : Encoding.UTF8.GetString(new ReadOnlySpan<byte>(ptr, checked((int)len)));

    private static void WriteBuffer(byte[] data, rito_owned_buffer* target)
    {
        if (target == null) return;
        if (data == null || data.Length == 0)
        {
            target->data = null;
            target->len = 0;
            target->capacity = 0;
            return;
        }
        var ptr = (byte*)Marshal.AllocHGlobal(data.Length);
        Marshal.Copy(data, 0, (IntPtr)ptr, data.Length);
        target->data = ptr;
        target->len = (ulong)data.Length;
        target->capacity = (ulong)data.Length;
    }

    private static void WriteError(Exception ex, rito_owned_buffer* error_out)
        => WriteBuffer(Encoding.UTF8.GetBytes(ex.Message), error_out);

    private static uint Fail(Exception ex, rito_owned_buffer* mainOut, rito_owned_buffer* errorOut)
    {
        if (mainOut != null) { mainOut->data = null; mainOut->len = 0; mainOut->capacity = 0; }
        WriteError(ex, errorOut);
        return ex.Message.Contains("does not exist", StringComparison.OrdinalIgnoreCase)
            ? RITO_STATUS_NOT_FOUND
            : RITO_STATUS_ENGINE_ERROR;
    }

    private static ulong ReadSessionIdFromRequest(byte[] req)
    {
        // RITOREQ1:
        // 8-byte magic
        // 4-byte wireVersion
        // 8-byte totalLength
        // 8-byte sessionId
        // 8-byte requestId

        const int SessionIdOffset = 20;

        if (req == null || req.Length < SessionIdOffset + 8)
            throw new ArgumentException("Invalid RITOREQ1 request.");

        return BinaryPrimitives.ReadUInt64LittleEndian(
            req.AsSpan(SessionIdOffset, 8));
    }

    // -------------------------------------------------------------------------
    // [JSImport] declarations mapped to rito_interop.js
    // -------------------------------------------------------------------------

    [JSImport("ensureInit", ModuleName)]
    private static partial Task JsEnsureInit();

    [JSImport("open", ModuleName)]
    private static partial byte[] JsOpen(byte[] pubBytes, string sessionId, byte[] reqBytes);

    [JSImport("openWithPinnedFonts", ModuleName)]
    private static partial byte[] JsOpenWithPinnedFonts(
        byte[] pubBytes, string sessionId, byte[] reqBytes,
        string metaJson, byte[] packedFaceBytes, int[] faceLengths);

    [JSImport("openShardsWithPinnedFonts", ModuleName)]
    private static partial byte[] JsOpenShardsWithPinnedFonts(
        byte[] skelBytes, byte[]? keyBytes, string sessionId, byte[] reqBytes,
        string metaJson, byte[] packedFaceBytes, int[] faceLengths);

    [JSImport("supplyShard", ModuleName)]
    private static partial int JsSupplyShard(string sessionId, byte[] shardBytes, byte[]? keyBytes);

    [JSImport("contentShardsNear", ModuleName)]
    private static partial int[] JsContentShardsNear(string sessionId, string href);

    [JSImport("disposeSession", ModuleName)]
    private static partial bool JsDispose(string sessionId);

    [JSImport("publication", ModuleName)]
    private static partial byte[] JsPublication(string sessionId);

    [JSImport("requestArtifact", ModuleName)]
    private static partial byte[] JsRequestArtifact(string sessionId, byte[] reqBytes);

    [JSImport("requestAdjacent", ModuleName)]
    private static partial byte[] JsRequestAdjacent(string sessionId, byte[] reqBytes);

    [JSImport("peekAdjacent", ModuleName)]
    private static partial byte[] JsPeekAdjacent(string sessionId, byte[] reqBytes);

    [JSImport("peekSpread", ModuleName)]
    private static partial byte[] JsPeekSpread(string sessionId, byte[] reqBytes);

    [JSImport("adoptForegroundCandidate", ModuleName)]
    private static partial byte[] JsAdoptForegroundCandidate(string sessionId, byte[] reqBytes);

    [JSImport("commitPeekedArtifact", ModuleName)]
    private static partial byte[] JsCommitPeekedArtifact(string sessionId, byte[] reqBytes);

    [JSImport("advanceBackgroundOnce", ModuleName)]
    private static partial byte[] JsAdvanceBackgroundOnce(string sessionId, byte[] reqBytes);

    [JSImport("adoptBackgroundCandidate", ModuleName)]
    private static partial byte[] JsAdoptBackgroundCandidate(string sessionId, byte[] reqBytes);

    [JSImport("releaseArtifact", ModuleName)]
    private static partial bool JsReleaseArtifact(string sessionId, string artifactId);

    [JSImport("readResource", ModuleName)]
    private static partial byte[] JsReadResource(string sessionId, string artifactId, int kind, string href);

    [JSImport("readPage", ModuleName)]
    private static partial byte[] JsReadPage(string sessionId, string artifactId, int pageIndex);

    [JSImport("readFootnote", ModuleName)]
    private static partial byte[] JsReadFootnote(string sessionId, string artifactId, string key);

    [JSImport("search", ModuleName)]
    private static partial byte[] JsSearch(string sessionId, byte[] reqBytes);

    [JSImport("textRangeGeometry", ModuleName)]
    private static partial byte[] JsTextRangeGeometry(string sessionId, byte[] reqBytes);

    [JSImport("exactSourceRange", ModuleName)]
    private static partial byte[] JsExactSourceRange(string sessionId, byte[] reqBytes);

    [JSImport("textInteraction", ModuleName)]
    private static partial byte[] JsTextInteraction(string sessionId, byte[] reqBytes);

    [JSImport("annotation", ModuleName)]
    private static partial byte[] JsAnnotation(string sessionId, byte[] reqBytes);

    [JSImport("navigation", ModuleName)]
    private static partial byte[] JsNavigation(string sessionId, byte[] reqBytes);

    [JSImport("fontCatalog", ModuleName)]
    private static partial byte[] JsFontCatalog(string sessionId);

    [JSImport("unresolvedFontFamilies", ModuleName)]
    private static partial byte[] JsUnresolvedFontFamilies(string sessionId, string familyList);

    [JSImport("addHostFontFaces", ModuleName)]
    private static partial void JsAddHostFontFaces(
        string sessionId, string metaJson, byte[] packedFaceBytes, int[] faceLengths);

    [JSImport("removeHostFontFaces", ModuleName)]
    private static partial void JsRemoveHostFontFaces(string sessionId, string[] sha256s);

    [JSImport("markFontFamiliesUnavailable", ModuleName)]
    private static partial void JsMarkFontFamiliesUnavailable(string sessionId, string[] families);
}
#endif