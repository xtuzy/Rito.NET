using System.Runtime.InteropServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Rito.Bindings;

/// <summary>
/// Buffer allocated by Rito. `len` and `capacity` are always uint64_t at the
/// ABI even on 32-bit hosts. Every non-empty output must be released exactly
/// through rito_buffer_free; that function also zeroes the descriptor so a
/// repeated call with the same descriptor is harmless.
/// </summary>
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

/// <summary>
/// One pinned measurement-fallback face crossing the open ABI.
///
/// sha256_hex carries the face digest as 64 lowercase hexadecimal bytes and is
/// not NUL-terminated. generic_role is one of the RITO_PINNED_FONT_ROLE_*
/// constants. language_data/language_len are optional (NULL/0 for the `und`
/// default) and name an ASCII BCP47-style tag. Every pointer stays
/// caller-owned: the bytes are copied before rito_open_with_pinned_fonts
/// returns.
/// </summary>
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

public static unsafe partial class RitoFfi
{
    /// <summary>
    /// Opens an owned EPUB and synchronously returns its first RITOART1 artifact.
    /// `request_data` must contain one complete core-owned RITOREQ1 message.
    /// Input bytes are copied before this function returns. Session state remains
    /// on one dedicated Rito actor thread; no engine pointer crosses this ABI.
    ///
    /// On success, artifact_out owns an encoded foreground candidate and error_out
    /// is empty. The candidate is not visible until it is committed through
    /// rito_adopt_foreground_candidate with an expected visible artifact of
    /// none for the initial frame.
    ///
    /// Cost model: the target chapter is parsed, styled, and paginated whole in
    /// this one call — there are no page-cap windows to pump and no pending
    /// continuations to retry.
    /// Chapter-local pagination shapes with pinned faces only: an open without
    /// a pinned font policy fails closed. An open locator is treated as
    /// persisted host data — a source point or anchor that no longer resolves
    /// degrades to the locator's progression, then to the chapter itself, and
    /// an href that names no chapter of the book opens it at its start; the
    /// artifact's matchedBy reports what actually resolved (5, book start, for
    /// that last case: nothing did). RITO_STATUS_TARGET_NOT_PUBLISHED is
    /// terminal and does not retain a session when returned by open.
    ///
    /// On every other failure, artifact_out is empty, error_out owns a UTF-8
    /// diagnostic, and no session is registered. Both output descriptors must be
    /// zero-initialized (or previously freed) before each call.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_open([NativeTypeName("const uint8_t *")] byte* publication_data, [NativeTypeName("uint64_t")] ulong publication_len, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, rito_owned_buffer* artifact_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Opens a reader with a pinned measurement-font policy and requests its exact
    /// initial artifact. This is the entry point a host should use: chapter-local
    /// pagination shapes with pinned faces only, so it is what makes page N the
    /// same page on every platform.
    ///
    /// The policy also switches on the required-font-face catalog — every artifact
    /// then declares the embedded publication faces its layout used, so the host
    /// can register them before paint. faces points at face_count descriptors;
    /// their bytes are copied before this call returns. Pending and terminal
    /// semantics match rito_open.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_open_with_pinned_fonts([NativeTypeName("const uint8_t *")] byte* publication_data, [NativeTypeName("uint64_t")] ulong publication_len, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, [NativeTypeName("const rito_pinned_font_face *")] rito_pinned_font_face* faces, [NativeTypeName("uint32_t")] uint face_count, rito_owned_buffer* artifact_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Opens a reader from a publication's skeleton shard (see @ritojs/pack) with a
    /// pinned measurement-font policy and requests its initial artifact. key_len is
    /// 0 for plain shards or 32 for the skeleton's key; all bytes are copied before
    /// this call returns. The skeleton carries everything layout reads, so opening,
    /// seeking and turning never wait on a content shard; only resource reads do.
    /// Pending and terminal semantics match rito_open.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_open_shards_with_pinned_fonts([NativeTypeName("const uint8_t *")] byte* skeleton_data, [NativeTypeName("uint64_t")] ulong skeleton_len, [NativeTypeName("const uint8_t *")] byte* key_data, [NativeTypeName("uint64_t")] ulong key_len, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, [NativeTypeName("const rito_pinned_font_face *")] rito_pinned_font_face* faces, [NativeTypeName("uint32_t")] uint face_count, rito_owned_buffer* artifact_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Hands an open reader one content shard and writes its id to shard_id_out.
    /// key_len is 0 for plain shards or 32 for the shard's key. A shard of another
    /// publication, one that fails authentication or one the skeleton does not
    /// declare returns INVALID_ARGUMENT; supplying a shard twice is harmless.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_supply_shard([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* shard_data, [NativeTypeName("uint64_t")] ulong shard_len, [NativeTypeName("const uint8_t *")] byte* key_data, [NativeTypeName("uint64_t")] ulong key_len, [NativeTypeName("uint32_t *")] uint* shard_id_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Writes every content shard id of a reader opened from shards to shards_out
    /// as little-endian uint32 values, ordered for fetching ahead of need from the
    /// chapter at href_data: the shards that chapter draws, then those of the
    /// chapters around it by reading distance. A reader opened from an archive
    /// writes an empty buffer.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_content_shards_near([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* href_data, [NativeTypeName("uint64_t")] ulong href_len, rito_owned_buffer* shards_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Reads the session's immutable publication snapshot as one complete
    /// RITOPUB1 message. The output is capped at
    /// RITO_PUBLICATION_WIRE_BYTES_MAX and contains only fixed-width numeric
    /// fields plus length-framed UTF-8 data; no engine pointer or borrowed memory
    /// crosses the ABI. Repeated reads are deterministic and do not create an
    /// artifact or change its lifetime.
    ///
    /// On success, publication_out owns the encoded bytes and must be released by
    /// rito_buffer_free. A missing/disposed session returns NOT_FOUND, invalid
    /// IDs return INVALID_ARGUMENT, and an admission-cap overflow returns BUSY.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_read_publication([NativeTypeName("uint64_t")] ulong session_id, rito_owned_buffer* publication_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Requests another owned RITOART1 artifact from an existing session. The
    /// complete RITOREQ1 message may describe a seek or reflow; adjacent turns use
    /// rito_request_adjacent. Its session_id must equal the explicit session_id
    /// argument. This is the latest-wins foreground operation described above.
    /// A seek builds its target chapter whole in this one call, exactly like
    /// open. RITO_STATUS_TARGET_NOT_PUBLISHED is terminal for the requested
    /// target.
    /// A successful result is an owned candidate and does not become visible until
    /// rito_adopt_foreground_candidate accepts its compare-and-swap request.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_request_artifact([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, rito_owned_buffer* artifact_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Requests the previous or next RITOART1 artifact relative to a live artifact.
    /// request_data must contain one complete 48-byte core-owned RITONAV1 message.
    /// Its session_id must equal the explicit session_id argument. Core never
    /// exposes a cursor or platform-sized integer through this ABI. A successful
    /// result remains an invisible candidate until
    /// rito_adopt_foreground_candidate accepts it.
    /// A turn that crosses a chapter boundary paginates the whole neighbor
    /// chapter in this one call (a previous turn lands directly on the tail
    /// page; there is no paginate-then-seek retry loop).
    /// RITO_STATUS_ADJACENT_PENDING means Core retains resumable adjacent
    /// work; retry the same source artifact and direction with a strictly newer
    /// request ID. TARGET_NOT_PUBLISHED without that status is terminal.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_request_adjacent([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, rito_owned_buffer* artifact_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Publishes the adjacent spread as a read-only artifact with no foreground
    /// side effect: the visible artifact and every pending navigation stay
    /// untouched. request_data is the same 48-byte RITONAV1 message
    /// rito_request_adjacent takes.
    ///
    /// A neighbor in another chapter is paginated on demand. The publication's
    /// terminal boundary returns RITO_STATUS_TARGET_NOT_PUBLISHED — surface that as
    /// "not peekable" — and never retains a continuation. The peeked artifact
    /// occupies one live slot and must be released by the caller, whether or not it
    /// is later committed.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_peek_adjacent([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, rito_owned_buffer* artifact_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Publishes one spread of the revision behind an artifact as a read-only
    /// artifact, addressed by its position in that revision's layout.
    /// request_data must contain exactly one 48-byte RITOSPQ1 message (session id,
    /// request id, the artifact whose revision is meant, the spread's index) whose
    /// session_id equals the explicit argument. The RITONVQ1 layout query lists the
    /// revision's spreads.
    ///
    /// The revision is already laid out, so this does no layout work and, like
    /// rito_peek_adjacent, has no foreground side effect. A position outside the
    /// layout returns RITO_STATUS_INVALID_ARGUMENT. The artifact occupies one live
    /// slot and must be released by the caller, whether or not it is later
    /// committed.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_peek_spread([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, rito_owned_buffer* artifact_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Atomically makes one foreground candidate visible if the current visible
    /// artifact still matches the optional compare-and-swap expectation.
    /// request_data must contain exactly one 48-byte RITOFGH1 message whose
    /// session_id equals the explicit argument. On success, ack_out owns one fixed
    /// 48-byte RITOFGA1 acknowledgement. A stale or malformed handoff leaves the
    /// session and its existing visible artifact unchanged. Adoption does not
    /// release the replaced artifact; its lifetime remains host-owned so page-turn
    /// animation may continue painting it.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_adopt_foreground_candidate([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, rito_owned_buffer* ack_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Commits a previously peeked artifact as the visible foreground with the same
    /// visible-artifact compare-and-swap and zero layout work. request_data is the
    /// same 48-byte RITOFGH1 message rito_adopt_foreground_candidate takes.
    ///
    /// Only artifacts produced by rito_peek_adjacent or rito_peek_spread qualify. A successful commit
    /// supersedes any in-flight foreground intent exactly as a fresh navigation
    /// would, and does not release the replaced artifact.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_commit_peeked_artifact([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, rito_owned_buffer* ack_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Runs exactly one host-scheduled publication-layout quantum. request_data
    /// must contain one complete 40-byte RITOBGQ1 message whose session_id equals
    /// the explicit argument. On success, advance_out owns one RITOBGA1 response;
    /// its fixed prefix identifies the visible intent and artifact it may replace,
    /// followed by an optional length-framed complete RITOART1 candidate.
    ///
    /// This command is FIFO with resource, adjacent, handoff, and release commands.
    /// It is not a foreground-navigation replacement slot and creates no Core
    /// thread or repeated background loop.
    /// The initial foreground candidate must be adopted before this API has a
    /// visible artifact against which to compare.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_advance_background([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, rito_owned_buffer* advance_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Atomically adopts a publication candidate only if the visible artifact is
    /// still the expected one. request_data must contain one complete 44-byte
    /// RITOHOF1 message whose session_id equals the explicit argument. On success,
    /// ack_out owns one fixed 44-byte RITOHOA1 acknowledgement. Adoption does not
    /// release the replaced artifact; its lifetime remains host-owned.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_adopt_background_candidate([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, rito_owned_buffer* ack_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Reads one resource referenced by a live RITOART1 artifact and returns a
    /// complete RITORES1 message. kind_u32 must be one of the
    /// RITO_RESOURCE_KIND_* constants. href_data is copied before this function
    /// returns.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_read_resource([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("uint64_t")] ulong artifact_id, [NativeTypeName("uint32_t")] uint kind_u32, [NativeTypeName("const uint8_t *")] byte* href_data, [NativeTypeName("uint64_t")] ulong href_len, rito_owned_buffer* resource_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Searches the revision behind a live artifact and returns a complete RITOSRS1
    /// message. request_data is a RITOSRQ1 message and is copied before this
    /// function returns. Scope follows the artifact's revision: a chapter-local
    /// artifact searches that chapter's pages, a publication artifact searches
    /// the whole book.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_search([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, rito_owned_buffer* response_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Resolves where a text range sits on one of a live artifact's pages and
    /// returns a complete RITOTRG1 message. request_data is a RITOTRQ1 message and
    /// is copied before this function returns. The returned rects are in the
    /// artifact's display-list space — the same space its hit bounds use — so a
    /// host paints them directly onto the surface it drew the page on.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_get_text_range_geometry([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, rito_owned_buffer* geometry_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Projects a durable source range onto the pages one of a live artifact's
    /// spreads draws and returns a complete RITOESR1 message. request_data is a
    /// RITOESQ1 message and is copied before this function returns.
    ///
    /// This is the op for painting a stored annotation. A run's mapping back to its
    /// source node is piecewise — collapsed whitespace leaves gaps, and a run split
    /// at a space shares its seam offset with the next run — so the projection
    /// cannot be rebuilt from an artifact's hits. The engine also checks the text it
    /// landed on against the range's own source text, so a stale anchor reports
    /// unavailable instead of painting over unrelated words.
    ///
    /// Rects are in the artifact's display-list space, like
    /// rito_get_text_range_geometry, and cover only the pages this artifact draws. A
    /// range that resolved onto another page comes back resolved with no rects and
    /// firstPageIndex set, which is the page to navigate to. A request whose
    /// every-page flag is set gets the rects of every page the range covers
    /// instead, each in the display-list space of the spread that draws its page;
    /// keep the pages a surface shows before painting them onto it.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_resolve_exact_source_range([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, rito_owned_buffer* resolution_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Resolves one text selection query against a live artifact and returns a
    /// complete RITOTIR1 message. request_data is a RITOTIQ1 message (a caret at a
    /// point, the range between two carets, a kept caret extended to a point, the
    /// range two points span widened to words or paragraphs, or a caret movement)
    /// and is copied before this function returns.
    ///
    /// These are the resolvers a browser reader runs, against the revision behind
    /// the artifact, so a selection behaves identically on every host. Points and
    /// geometry are in the artifact's display-list space: a point must lie on a page
    /// the artifact draws, and rects and caret geometry cover only those pages. A
    /// request whose every-page flag is set reaches any page of the artifact's
    /// revision instead, each in the display-list space of the spread that draws it.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_resolve_text_interaction([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, rito_owned_buffer* response_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Builds an annotation target for a source range, or locates a stored one, and
    /// returns a complete RITOANR1 message. request_data is a RITOANQ1 message and is
    /// copied before this function returns. The target crosses as the engine's
    /// canonical JSON, which is what a host persists.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_resolve_annotation([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, rito_owned_buffer* response_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Answers a reading-position question and returns a complete RITONVR1 message.
    /// request_data is a RITONVQ1 message (the TOC entry a page or a source position
    /// reads under, where a stored locator lands in an artifact's revision, the
    /// reading order of two source positions, or the page table of an artifact's
    /// revision: its spreads, the pages of each chapter it lays out and where its
    /// TOC entries land) and is copied before this function returns. The engine
    /// answers each the way it answers a browser reader.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_resolve_navigation([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* request_data, [NativeTypeName("uint64_t")] ulong request_len, rito_owned_buffer* response_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Reads what page page_index of a live RITOART1 artifact holds for a host —
    /// its interaction targets, semantic outline, text and text runs — and returns
    /// a complete RITOPGR1 message. An artifact carries only its pages' index and
    /// size; their records are built when a host first asks.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_read_page([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("uint64_t")] ulong artifact_id, [NativeTypeName("uint32_t")] uint page_index, rito_owned_buffer* page_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Reads a footnote definition referenced by a live RITOART1 artifact and
    /// returns a complete RITOFTN1 message. key_data is the hit's footnoteKey
    /// verbatim — it is already canonical, so hosts must not normalize the link
    /// href themselves — and is copied before this function returns. A definition
    /// the publication footnote index has not reached yet returns
    /// RITO_STATUS_TARGET_NOT_PUBLISHED and succeeds on a later retry.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_read_footnote([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("uint64_t")] ulong artifact_id, [NativeTypeName("const uint8_t *")] byte* key_data, [NativeTypeName("uint64_t")] ulong key_len, rito_owned_buffer* footnote_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Writes the session's font catalog to catalog_out as one complete RITOFNT1
    /// message: every family a font-family list can name, host families first.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_font_catalog([NativeTypeName("uint64_t")] ulong session_id, rito_owned_buffer* catalog_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Writes to names_out, as one complete RITOFNN1 message, the names in the
    /// UTF-8 CSS font-family list at list_data that no family in the catalog
    /// answers to. Layout skips them; a host checks a user's choice with this
    /// before applying it.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_unresolved_font_families([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* list_data, [NativeTypeName("uint64_t")] ulong list_len, rito_owned_buffer* names_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Adds host faces after the open's (descriptors as for
    /// rito_open_with_pinned_fonts; a face may share its role and language with
    /// another). Bytes are copied before this returns. Artifacts already
    /// published keep their layout; the next request lays out with the new
    /// faces nameable. Faces whose bytes are already present are refused with
    /// RITO_STATUS_INVALID_ARGUMENT.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_add_host_font_faces([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const rito_pinned_font_face *")] rito_pinned_font_face* faces, [NativeTypeName("uint32_t")] uint face_count, rito_owned_buffer* error_out);

    /// <summary>
    /// Removes the host faces named by count SHA-256 digests, each 64 hex bytes,
    /// laid end to end at sha256_hex. At least one face must remain.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_remove_host_font_faces([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* sha256_hex, [NativeTypeName("uint32_t")] uint count, rito_owned_buffer* error_out);

    /// <summary>
    /// Marks a publication face this host cannot paint - its font decoder refused
    /// it - by the UTF-8 family an artifact lists it under, or the family it
    /// declares. A run is measured with the face it is shaped with, so a face that
    /// will be painted with another must not shape: the next request lays out
    /// without it. Artifacts already published keep their layout, and the mark
    /// lasts for the session.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_mark_font_family_unavailable([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("const uint8_t *")] byte* family_data, [NativeTypeName("uint64_t")] ulong family_len, rito_owned_buffer* error_out);

    /// <summary>
    /// Idempotent for an artifact already released from this session. BUSY means
    /// the release was not queued and the artifact remains live; retry it or dispose
    /// the owning session.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_release_artifact([NativeTypeName("uint64_t")] ulong session_id, [NativeTypeName("uint64_t")] ulong artifact_id, rito_owned_buffer* error_out);

    /// <summary>
    /// Idempotent: disposing an absent or already-disposed session succeeds.
    /// Dispose closes admission, drains commands that were already queued, then
    /// releases Core state and joins the actor. It does not cancel Core work that
    /// is already executing.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_dispose([NativeTypeName("uint64_t")] ulong session_id, rito_owned_buffer* error_out);

    /// <summary>
    /// Frees and zeroes a descriptor returned by any Rito FFI function.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern void rito_buffer_free(rito_owned_buffer* buffer);

    /// <summary>
    /// Writes the eight layout lengths above, in their order, into layouts_out.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_paper_turn_layouts([NativeTypeName("uint32_t *")] uint* layouts_out, rito_owned_buffer* error_out);

    /// <summary>
    /// motion: RITO_PAPER_TURN_MOTION_NUMBERS numbers, or null for the defaults.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_paper_turn_new([NativeTypeName("const double *")] double* motion, [NativeTypeName("uint64_t *")] ulong* turn_out, rito_owned_buffer* error_out);

    /// <summary>
    /// The numbers the model's turns move by from now on; null for the defaults.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_paper_turn_configure([NativeTypeName("uint64_t")] ulong turn, [NativeTypeName("const double *")] double* motion, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_paper_turn_default_motion(double* motion_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Idempotent: freeing an absent model succeeds.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_paper_turn_free([NativeTypeName("uint64_t")] ulong turn, rito_owned_buffer* error_out);

    /// <summary>
    /// Reads a frame. The leaves forgotten are written to leaves_out (at most
    /// leaves_capacity) and their count to leaf_count_out.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_paper_turn_begin([NativeTypeName("uint64_t")] ulong turn, [NativeTypeName("const double *")] double* frame, double* begun_out, [NativeTypeName("uint32_t *")] uint* leaves_out, [NativeTypeName("uint32_t")] uint leaves_capacity, [NativeTypeName("uint32_t *")] uint* leaf_count_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Moves the leaves of the frame begin read on and lays them out; laid_out
    /// starts with 0 when no frame waits. The leaves that left the book are
    /// written to leaves_out.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_paper_turn_lay([NativeTypeName("uint64_t")] ulong turn, [NativeTypeName("uint64_t")] ulong epoch, double* laid_out, [NativeTypeName("uint32_t *")] uint* leaves_out, [NativeTypeName("uint32_t")] uint leaves_capacity, [NativeTypeName("uint32_t *")] uint* leaf_count_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Writes sheet `index` of the frame last laid out, and its points into
    /// positions_out and normals_out (points_capacity floats each); both null
    /// leave the points, as for a sheet lying still whose points the host has.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_paper_turn_sheet([NativeTypeName("uint64_t")] ulong turn, [NativeTypeName("uint32_t")] uint index, double* sheet_out, float* positions_out, float* normals_out, [NativeTypeName("uint64_t")] ulong points_capacity, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_paper_turn_forget([NativeTypeName("uint64_t")] ulong turn, [NativeTypeName("uint64_t")] ulong epoch, [NativeTypeName("uint32_t *")] uint* release_out, [NativeTypeName("uint32_t *")] uint* leaves_out, [NativeTypeName("uint32_t")] uint leaves_capacity, [NativeTypeName("uint32_t *")] uint* leaf_count_out, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_paper_turn_state([NativeTypeName("uint64_t")] ulong turn, double now, double* state_out, rito_owned_buffer* error_out);

    /// <summary>
    /// begins_out: where a turn that cuts into another begins, and how fast.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_paper_turn_begins([NativeTypeName("uint64_t")] ulong turn, double dx, double velocity, [NativeTypeName("uint32_t")] uint same_spreads, double* begins_out, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_paper_turn_settle([NativeTypeName("uint64_t")] ulong turn, double from, double velocity, double to, double* settle_out, rito_owned_buffer* error_out);

    /// <summary>
    /// Steps the settle in place; at_out: x, velocity, done (1/0).
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_paper_turn_settle_step([NativeTypeName("uint64_t")] ulong turn, double* settle, double seconds, double now, double* at_out, rito_owned_buffer* error_out);

    /// <summary>
    /// touch: origin x, y, position x, y.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_paper_turn_travel([NativeTypeName("const double *")] double* touch, double width, double spine, double* travel_out, rito_owned_buffer* error_out);

    /// <summary>
    /// By the model's numbers.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_paper_turn_lands([NativeTypeName("uint64_t")] ulong turn, [NativeTypeName("const double *")] double* release, [NativeTypeName("uint32_t *")] uint* lands_out, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_paper_turn_eye_height(double width, double height, double* eye_out, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_motion_layouts([NativeTypeName("uint32_t *")] uint* layouts_out, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_motion_new([NativeTypeName("const double *")] double* physics, [NativeTypeName("uint64_t *")] ulong* motion_out, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_motion_free([NativeTypeName("uint64_t")] ulong motion, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_motion_configure([NativeTypeName("uint64_t")] ulong motion, [NativeTypeName("const double *")] double* physics, double width, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_motion_start_drag([NativeTypeName("uint64_t")] ulong motion, [NativeTypeName("uint32_t")] uint forward, [NativeTypeName("uint32_t")] uint has_incoming, double at, [NativeTypeName("const double *")] double* begin, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_motion_drag([NativeTypeName("uint64_t")] ulong motion, double travel, double at, [NativeTypeName("uint32_t")] uint carried, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_motion_release([NativeTypeName("uint64_t")] ulong motion, [NativeTypeName("int32_t")] int lands, [NativeTypeName("uint32_t *")] uint* lands_out, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_motion_cancel([NativeTypeName("uint64_t")] ulong motion, [NativeTypeName("uint32_t *")] uint* cancelled_out, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_motion_turn([NativeTypeName("uint64_t")] ulong motion, [NativeTypeName("uint32_t")] uint forward, [NativeTypeName("const double *")] double* begin, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_motion_interrupt([NativeTypeName("uint64_t")] ulong motion, double at, [NativeTypeName("uint32_t *")] uint* interrupted_out, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_motion_carry_on([NativeTypeName("uint64_t")] ulong motion, [NativeTypeName("uint32_t")] uint committed, rito_owned_buffer* error_out);

    /// <summary>
    /// host_at: x, velocity, done while the host carries the motion (from its
    /// first step), else null.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_motion_step([NativeTypeName("uint64_t")] ulong motion, double seconds, [NativeTypeName("const double *")] double* host_at, [NativeTypeName("uint32_t")] uint instant, [NativeTypeName("uint32_t *")] uint* step_out, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_motion_finish([NativeTypeName("uint64_t")] ulong motion, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_motion_reset([NativeTypeName("uint64_t")] ulong motion, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_motion_state([NativeTypeName("uint64_t")] ulong motion, double* state_out, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_layouts([NativeTypeName("uint32_t *")] uint* layouts_out, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_new([NativeTypeName("const double *")] double* physics, [NativeTypeName("uint64_t *")] ulong* controller_out, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_free([NativeTypeName("uint64_t")] ulong controller, rito_owned_buffer* error_out);

    /// <summary>
    /// instant: turns land at once (an effect that does not animate).
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_configure([NativeTypeName("uint64_t")] ulong controller, [NativeTypeName("const double *")] double* physics, double width, [NativeTypeName("uint32_t")] uint instant, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_finger_down([NativeTypeName("uint64_t")] ulong controller, [NativeTypeName("const double *")] double* pages_now, double x, double y, double at, rito_owned_buffer* error_out);

    /// <summary>
    /// resisted: the host's physics' stretch of travel, NaN for the built-in.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_finger_move([NativeTypeName("uint64_t")] ulong controller, [NativeTypeName("const double *")] double* pages_now, double x, double y, double travel, double resisted, double at, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_finger_up([NativeTypeName("uint64_t")] ulong controller, [NativeTypeName("const double *")] double* pages_now, double x, double y, double travel, double at, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_finger_cancel([NativeTypeName("uint64_t")] ulong controller, [NativeTypeName("const double *")] double* pages_now, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_command([NativeTypeName("uint64_t")] ulong controller, [NativeTypeName("const double *")] double* pages_now, [NativeTypeName("uint32_t")] uint direction, [NativeTypeName("uint32_t *")] uint* taken_out, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_play_jump([NativeTypeName("uint64_t")] ulong controller, [NativeTypeName("const double *")] double* pages_now, [NativeTypeName("uint32_t")] uint direction, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_landed([NativeTypeName("uint64_t")] ulong controller, [NativeTypeName("const double *")] double* pages_now, [NativeTypeName("uint32_t")] uint ok, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_pages([NativeTypeName("uint64_t")] ulong controller, [NativeTypeName("const double *")] double* pages_now, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_overdue([NativeTypeName("uint64_t")] ulong controller, [NativeTypeName("const double *")] double* pages_now, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_interrupt([NativeTypeName("uint64_t")] ulong controller, rito_owned_buffer* error_out);

    /// <summary>
    /// A selection or a position asked of the reader: what is on screen ends at
    /// once where its turn was going, and nothing carries on.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_settle_now([NativeTypeName("uint64_t")] ulong controller, rito_owned_buffer* error_out);

    /// <summary>
    /// host_at: x, velocity, done while the host's physics carry the motion.
    /// </summary>
    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_step([NativeTypeName("uint64_t")] ulong controller, [NativeTypeName("const double *")] double* pages_now, double seconds, [NativeTypeName("const double *")] double* host_at, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_answer_begin([NativeTypeName("uint64_t")] ulong controller, [NativeTypeName("const double *")] double* begin, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_answer_lands([NativeTypeName("uint64_t")] ulong controller, [NativeTypeName("int32_t")] int lands, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_take_action([NativeTypeName("uint64_t")] ulong controller, double* action_out, rito_owned_buffer* error_out);

    [DllImport("rito_ffi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("uint32_t")]
    public static extern uint rito_turn_controller_state([NativeTypeName("uint64_t")] ulong controller, double* state_out, rito_owned_buffer* error_out);
}
