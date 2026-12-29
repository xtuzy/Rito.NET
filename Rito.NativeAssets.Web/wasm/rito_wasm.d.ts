/* tslint:disable */
/* eslint-disable */

export class RitoPaperTurn {
    free(): void;
    [Symbol.dispose](): void;
    /**
     * Whether a leaf left to come down still counts at `now` (ms).
     */
    aloft(now: number): boolean;
    /**
     * Reads a frame (`rito_turn::pack::FrameInput`). Answers 0 when no leaf
     * turns, the page shown being drawn where the turn has it, and 1 for a
     * leaf's turn; `spread`, `anew` and the leaves forgotten tell the rest.
     */
    begin(input: Float64Array): number;
    /**
     * Where a turn that cuts into another begins, and how fast: into `out`.
     */
    begins(dx: number, velocity: number, same_spreads: boolean, out: Float64Array): void;
    /**
     * The numbers the model's turns move by from now on
     * (`rito_turn::pack::read_paper_motion`).
     */
    configure(motion: Float64Array): void;
    /**
     * Writes the numbers paper turns with by default into `out`.
     */
    static defaultMotion(out: Float64Array): void;
    /**
     * How high the eye is over a frame of this size.
     */
    static eyeHeight(width: number, height: number): number;
    /**
     * Nothing is in the air any more; the leaves forgotten tell whose pages to let go.
     */
    forget(epoch: number): void;
    /**
     * The leaves the last `begin` or `forget` forgot.
     */
    forgottenLeaves(): Uint32Array;
    /**
     * Whether their pages are let go: not when they were taken in a GPU context since lost.
     */
    forgottenRelease(): boolean;
    /**
     * Whether a turn let go turns the page (`rito_turn::pack::read_release`),
     * by the model's numbers.
     */
    lands(release: Float64Array): boolean;
    /**
     * Moves the leaves of the frame `begin` read on and lays them out. False when no frame waits.
     */
    lay(epoch: number): boolean;
    /**
     * How many numbers each layout is: frame, sheet, release, settle, motion.
     */
    static layouts(): Uint32Array;
    /**
     * The pages the led leaf shows this frame: front then after, each present, spread, buffer.
     */
    ledPages(out: Float64Array): void;
    /**
     * The leaves that left the book this frame: their pages are let go.
     */
    leftBook(): Uint32Array;
    constructor();
    /**
     * A sheet's points, x, y, z, row by row from the spine outward, and
     * the direction it faces at each, copied straight into the host's arrays.
     */
    points(index: number, positions: Float32Array, normals: Float32Array): void;
    /**
     * How a turn nothing holds comes to rest, as the numbers the host holds.
     */
    settle(from: number, velocity: number, to: number, out: Float64Array): void;
    /**
     * Steps a settle the host holds to `seconds` after it began, at `now`
     * (ms): once a frame. Writes x, velocity and done (1 or 0) into `out`.
     */
    settleStep(state: Float64Array, seconds: number, now: number, out: Float64Array): void;
    /**
     * A sheet's description (`rito_turn::pack::write_sheet`).
     */
    sheet(index: number, out: Float64Array): void;
    /**
     * How many sheets the frame laid out has.
     */
    sheetCount(): number;
    /**
     * How far a finger has carried a turn: origin x, y and position x, y in `touch`.
     */
    static travel(touch: Float64Array, width: number, spine: number): number;
    /**
     * Whether what was remembered was of another moment, and is forgotten.
     */
    readonly anew: boolean;
    readonly columns: number;
    /**
     * Whether the page the turn is of has left the frame for good.
     */
    readonly gone: boolean;
    /**
     * The leaf the frame laid out is of.
     */
    readonly led: number;
    /**
     * How many frames have been painted.
     */
    readonly painted: number;
    readonly rows: number;
    /**
     * The spread printed on the front of the leaf the frame turns.
     */
    readonly spread: number;
    /**
     * Whether the page the turn is of is where its turn takes it.
     */
    readonly there: boolean;
}

export class RitoReaderSession {
    free(): void;
    [Symbol.dispose](): void;
    /**
     * Adds host faces (`metadata_json` and `face_bytes` as for
     * `openWithPinnedFontPolicy`; a face may share its role and language
     * with another). The next request lays out with the new faces
     * nameable.
     */
    addHostFontFaces(metadata_json: string, face_bytes: any): void;
    /**
     * Consumes a `RITOHOF1` compare-and-swap handoff and returns the
     * `RITOHOA1` acknowledgement. Artifact identities stay in the binary
     * message and never cross a JavaScript `number` boundary.
     */
    adoptBackgroundCandidate(request_wire: Uint8Array): Uint8Array;
    /**
     * Atomically adopts one prepared foreground candidate. `None` in the
     * fixed-width `RITOFGH1` request is valid only for the first visible
     * artifact; replacements compare-and-swap against the current visible
     * artifact. The returned acknowledgement is one owned `RITOFGA1` wire.
     */
    adoptForegroundCandidate(request_wire: Uint8Array): Uint8Array;
    /**
     * Consumes one `RITOBGQ1` request, executes exactly one host-scheduled
     * publication quantum, and returns Core's owned `RITOBGA1` result.
     */
    advanceBackgroundOnce(request_wire: Uint8Array): Uint8Array;
    /**
     * `RITOANQ1` in, `RITOANR1` out.
     */
    annotation(request_wire: Uint8Array): Uint8Array;
    /**
     * Consumes a `RITOFGH1` handoff naming a peeked artifact and returns
     * the `RITOFGA1` acknowledgement.
     */
    commitPeekedArtifact(request_wire: Uint8Array): Uint8Array;
    /**
     * Every content shard, those the chapter at `href` draws first, then
     * those of the chapters around it by reading distance.
     */
    contentShardsNear(href: string): Uint32Array;
    /**
     * Disposes the session. Repeated disposal is a successful no-op and
     * returns `false`.
     */
    dispose(): boolean;
    /**
     * `RITOESQ1` in, `RITOESR1` out.
     */
    exactSourceRange(request_wire: Uint8Array): Uint8Array;
    /**
     * Every family a `font-family` list can name, as one `RITOFNT1`
     * message (host families first).
     */
    fontCatalog(): Uint8Array;
    /**
     * Reports whether Core retained cooperative work for the previous
     * adjacent request. Hosts must pair this typed query with
     * `TargetNotPublished`; terminal boundaries never retry by message text.
     */
    hasPendingAdjacent(): boolean;
    /**
     * Marks publication faces the page could not load, by the family an
     * artifact lists them under. The next request lays out without them.
     */
    markFontFamiliesUnavailable(families: string[]): void;
    /**
     * `RITONVQ1` in, `RITONVR1` out.
     */
    navigation(request_wire: Uint8Array): Uint8Array;
    /**
     * Opens an owned EPUB reader session. `session_id` is a JavaScript
     * `bigint` at the generated binding boundary.
     */
    constructor(publication_bytes: Uint8Array, session_id: bigint);
    /**
     * Opens a session from a publication's skeleton shard (see
     * `@ritojs/pack`). `key` is the skeleton's 32-byte key when the shards
     * are encrypted. Images, audio and video arrive through
     * `supplyShard`; an operation that needs a shard not yet supplied
     * fails with code `resource-pending` and a `pendingShards` array.
     */
    static openShardsWithPinnedFontPolicy(skeleton: Uint8Array, key: Uint8Array | null | undefined, session_id: bigint, metadata_json: string, face_bytes: any): RitoReaderSession;
    /**
     * Opens a session with pinned fallback faces — the form chapter-local
     * pagination requires (the fragment engine shapes with pinned faces
     * only, so a bare open fails closed at layout time).
     * `metadata_json` is `{schemaVersion: 1, faces: [{expectedSha256,
     * genericRole, language?}]}` and `face_bytes` an array of one
     * `Uint8Array` per face, in the same order.
     */
    static openWithPinnedFontPolicy(publication_bytes: Uint8Array, session_id: bigint, metadata_json: string, face_bytes: any): RitoReaderSession;
    /**
     * Consumes a `RITONAV1` request and returns the adjacent `RITOART1`
     * artifact as a peek: it stays outside the foreground lane until
     * `commitPeekedArtifact` adopts it.
     */
    peekAdjacent(request_wire: Uint8Array): Uint8Array;
    /**
     * Consumes a `RITOSPQ1` request and returns the `RITOART1` artifact of
     * the spread at that position in the source artifact's layout. Like
     * `peekAdjacent` it stays outside the foreground lane until
     * `commitPeekedArtifact` adopts it.
     */
    peekSpread(request_wire: Uint8Array): Uint8Array;
    /**
     * Returns the immutable session publication snapshot as one owned
     * `RITOPUB1` message. No JSON or engine pointer crosses the boundary.
     */
    publication(): Uint8Array;
    /**
     * Reads a footnote a live artifact references, as a `RITOFTN1` message.
     */
    readFootnote(artifact_id: bigint, key: string): Uint8Array;
    /**
     * Reads what page `page_index` of a live artifact holds for a host —
     * its interaction targets, semantic outline, text and text runs — as a
     * `RITOPGR1` message.
     */
    readPage(artifact_id: bigint, page_index: number): Uint8Array;
    /**
     * Reads a resource referenced by a live artifact and returns a complete
     * `RITORES1` message. Kinds are `0` image, `1` font, `2` stylesheet.
     */
    readResource(artifact_id: bigint, kind: number, href: string): Uint8Array;
    /**
     * Releases an artifact. Releasing an already released artifact is a
     * successful no-op and returns `false`.
     */
    releaseArtifact(artifact_id: bigint): boolean;
    /**
     * Removes host faces by their SHA-256 digests; at least one face must
     * remain.
     */
    removeHostFontFaces(sha256s: string[]): void;
    /**
     * Consumes a `RITONAV1` request and returns the previous or next
     * `RITOART1` artifact. All identities remain fixed-width integers in the
     * binary message; direct `u64` binding arguments use JavaScript `bigint`.
     */
    requestAdjacent(request_wire: Uint8Array): Uint8Array;
    /**
     * Consumes a `RITOREQ1` request and returns the matching `RITOART1`
     * artifact without a JSON or JavaScript-number identity hop.
     */
    requestArtifact(request_wire: Uint8Array): Uint8Array;
    /**
     * `RITOSRQ1` in, `RITOSRS1` out.
     */
    search(request_wire: Uint8Array): Uint8Array;
    /**
     * Hands the session one content shard and returns its id. A shard of
     * another publication, one that fails authentication, or one that
     * does not match the skeleton is refused with `invalid-request`.
     */
    supplyShard(shard: Uint8Array, key?: Uint8Array | null): number;
    /**
     * `RITOTIQ1` in, `RITOTIR1` out.
     */
    textInteraction(request_wire: Uint8Array): Uint8Array;
    /**
     * `RITOTRQ1` in, `RITOTRG1` out.
     */
    textRangeGeometry(request_wire: Uint8Array): Uint8Array;
    /**
     * The names in a CSS `font-family` list no family answers to, as one
     * `RITOFNN1` message.
     */
    unresolvedFontFamilies(family_list: string): Uint8Array;
}

export class RitoTurnController {
    free(): void;
    [Symbol.dispose](): void;
    /**
     * `begin`: offset, velocity; empty for the built-in rule.
     */
    answerBegin(begin: Float64Array): void;
    /**
     * `lands`: 1 or 0, -1 for the built-in rule.
     */
    answerLands(lands: number): void;
    /**
     * Turns to the neighbour `direction` (0 next, 1 previous); whether it was taken.
     */
    command(pages: Float64Array, direction: number): boolean;
    /**
     * The built-in rules' numbers, the page width a turn travels, and
     * whether turns land at once.
     */
    configure(physics: Float64Array, width: number, instant: boolean): void;
    fingerCancel(pages: Float64Array): void;
    fingerDown(pages: Float64Array, x: number, y: number, at: number): void;
    /**
     * `resisted`: the host's physics' stretch of `travel`, NaN for the built-in.
     */
    fingerMove(pages: Float64Array, x: number, y: number, travel: number, resisted: number, at: number): void;
    fingerUp(pages: Float64Array, x: number, y: number, travel: number, at: number): void;
    interrupt(): void;
    landed(pages: Float64Array, ok: boolean): void;
    /**
     * How many numbers each layout is: pages, action, state.
     */
    static layouts(): Uint32Array;
    /**
     * Page turns going by `physics` (`TURN_PHYSICS_NUMBERS` numbers).
     */
    constructor(physics: Float64Array);
    overdue(pages: Float64Array): void;
    pages(pages: Float64Array): void;
    playJump(pages: Float64Array, direction: number): void;
    /**
     * Something asked of the reader directly ends what is on screen at once.
     */
    settleNow(): void;
    /**
     * Writes the controller's state into `out`.
     */
    state(out: Float64Array): void;
    /**
     * `host_at`: x, velocity, done while the host's physics carry the motion; else empty.
     */
    step(pages: Float64Array, seconds: number, host_at: Float64Array): void;
    /**
     * Writes the next action into `out` (kind 0: none).
     */
    takeAction(out: Float64Array): void;
}

export class RitoTurnMotion {
    free(): void;
    [Symbol.dispose](): void;
    cancel(): boolean;
    carryOn(committed: boolean): void;
    /**
     * The built-in rules' numbers and the page width a turn travels.
     */
    configure(physics: Float64Array, width: number): void;
    /**
     * Follows the finger: `travel` px since it took the turn, or, with
     * `carried`, the turn the host's physics made of that travel.
     */
    drag(travel: number, at: number, carried: boolean): void;
    finish(): void;
    interrupt(at: number): boolean;
    /**
     * How many numbers each layout is: physics, state, a place.
     */
    static layouts(): Uint32Array;
    /**
     * A motion going by `physics` (`TURN_PHYSICS_NUMBERS` numbers).
     */
    constructor(physics: Float64Array);
    /**
     * Lets go; `lands` 1 or 0 is the host's physics' answer, -1 the
     * built-in rule's. True when the page turns.
     */
    release(lands: number): boolean;
    reset(): void;
    /**
     * A finger takes the turn at `at` ms.
     */
    startDrag(forward: boolean, has_incoming: boolean, at: number, begin_at: Float64Array): void;
    /**
     * Writes the motion's state into `out` (`TURN_STATE_NUMBERS` numbers).
     */
    state(out: Float64Array): void;
    /**
     * Moves the turn on by `seconds`; `host_at` is where the host's motion
     * is then while it carries one with physics of its own (x, velocity,
     * done), from its first step; empty leaves it to the spring. Says what
     * the step did (`rito_turn::turn_pack::turn_step_code`).
     */
    step(seconds: number, host_at: Float64Array, instant: boolean): number;
    turn(forward: boolean, begin_at: Float64Array): void;
}

/**
 * On wasm a panic aborts as a bare `unreachable` trap with no message —
 * a real Rust panic and a compiler-emitted unreachable are then
 * indistinguishable from JS. This start hook reports the panic payload
 * and location to the console before the trap surfaces.
 */
export function install_panic_report(): void;

export type InitInput = RequestInfo | URL | Response | BufferSource | WebAssembly.Module;

export interface InitOutput {
    readonly memory: WebAssembly.Memory;
    readonly __wbg_ritoreadersession_free: (a: number, b: number) => void;
    readonly ritoreadersession_addHostFontFaces: (a: number, b: number, c: number, d: any) => [number, number];
    readonly ritoreadersession_adoptBackgroundCandidate: (a: number, b: number, c: number) => [number, number, number, number];
    readonly ritoreadersession_adoptForegroundCandidate: (a: number, b: number, c: number) => [number, number, number, number];
    readonly ritoreadersession_advanceBackgroundOnce: (a: number, b: number, c: number) => [number, number, number, number];
    readonly ritoreadersession_contentShardsNear: (a: number, b: number, c: number) => [number, number, number, number];
    readonly ritoreadersession_dispose: (a: number) => [number, number, number];
    readonly ritoreadersession_fontCatalog: (a: number) => [number, number, number, number];
    readonly ritoreadersession_hasPendingAdjacent: (a: number) => number;
    readonly ritoreadersession_markFontFamiliesUnavailable: (a: number, b: number, c: number) => [number, number];
    readonly ritoreadersession_new: (a: number, b: number, c: bigint) => [number, number, number];
    readonly ritoreadersession_openShardsWithPinnedFontPolicy: (a: number, b: number, c: number, d: number, e: bigint, f: number, g: number, h: any) => [number, number, number];
    readonly ritoreadersession_openWithPinnedFontPolicy: (a: number, b: number, c: bigint, d: number, e: number, f: any) => [number, number, number];
    readonly ritoreadersession_publication: (a: number) => [number, number, number, number];
    readonly ritoreadersession_readResource: (a: number, b: bigint, c: number, d: number, e: number) => [number, number, number, number];
    readonly ritoreadersession_releaseArtifact: (a: number, b: bigint) => [number, number, number];
    readonly ritoreadersession_removeHostFontFaces: (a: number, b: number, c: number) => [number, number];
    readonly ritoreadersession_requestAdjacent: (a: number, b: number, c: number) => [number, number, number, number];
    readonly ritoreadersession_requestArtifact: (a: number, b: number, c: number) => [number, number, number, number];
    readonly ritoreadersession_supplyShard: (a: number, b: number, c: number, d: number, e: number) => [number, number, number];
    readonly ritoreadersession_unresolvedFontFamilies: (a: number, b: number, c: number) => [number, number, number, number];
    readonly __wbg_ritoturncontroller_free: (a: number, b: number) => void;
    readonly ritoturncontroller_answerBegin: (a: number, b: number, c: number) => void;
    readonly ritoturncontroller_answerLands: (a: number, b: number) => void;
    readonly ritoturncontroller_command: (a: number, b: number, c: number, d: number) => number;
    readonly ritoturncontroller_configure: (a: number, b: number, c: number, d: number, e: number) => void;
    readonly ritoturncontroller_fingerCancel: (a: number, b: number, c: number) => void;
    readonly ritoturncontroller_fingerDown: (a: number, b: number, c: number, d: number, e: number, f: number) => void;
    readonly ritoturncontroller_fingerMove: (a: number, b: number, c: number, d: number, e: number, f: number, g: number, h: number) => void;
    readonly ritoturncontroller_fingerUp: (a: number, b: number, c: number, d: number, e: number, f: number, g: number) => void;
    readonly ritoturncontroller_interrupt: (a: number) => void;
    readonly ritoturncontroller_landed: (a: number, b: number, c: number, d: number) => void;
    readonly ritoturncontroller_layouts: () => [number, number];
    readonly ritoturncontroller_new: (a: number, b: number) => number;
    readonly ritoturncontroller_overdue: (a: number, b: number, c: number) => void;
    readonly ritoturncontroller_pages: (a: number, b: number, c: number) => void;
    readonly ritoturncontroller_playJump: (a: number, b: number, c: number, d: number) => void;
    readonly ritoturncontroller_settleNow: (a: number) => void;
    readonly ritoturncontroller_state: (a: number, b: number, c: number, d: any) => void;
    readonly ritoturncontroller_step: (a: number, b: number, c: number, d: number, e: number, f: number) => void;
    readonly ritoturncontroller_takeAction: (a: number, b: number, c: number, d: any) => void;
    readonly __wbg_ritopaperturn_free: (a: number, b: number) => void;
    readonly ritopaperturn_aloft: (a: number, b: number) => number;
    readonly ritopaperturn_anew: (a: number) => number;
    readonly ritopaperturn_begin: (a: number, b: number, c: number) => number;
    readonly ritopaperturn_begins: (a: number, b: number, c: number, d: number, e: number, f: number, g: any) => void;
    readonly ritopaperturn_columns: (a: number) => number;
    readonly ritopaperturn_configure: (a: number, b: number, c: number) => void;
    readonly ritopaperturn_defaultMotion: (a: number, b: number, c: any) => void;
    readonly ritopaperturn_eyeHeight: (a: number, b: number) => number;
    readonly ritopaperturn_forget: (a: number, b: number) => void;
    readonly ritopaperturn_forgottenLeaves: (a: number) => [number, number];
    readonly ritopaperturn_forgottenRelease: (a: number) => number;
    readonly ritopaperturn_gone: (a: number) => number;
    readonly ritopaperturn_lands: (a: number, b: number, c: number) => number;
    readonly ritopaperturn_lay: (a: number, b: number) => number;
    readonly ritopaperturn_layouts: () => [number, number];
    readonly ritopaperturn_led: (a: number) => number;
    readonly ritopaperturn_ledPages: (a: number, b: number, c: number, d: any) => void;
    readonly ritopaperturn_leftBook: (a: number) => [number, number];
    readonly ritopaperturn_new: () => number;
    readonly ritopaperturn_painted: (a: number) => number;
    readonly ritopaperturn_points: (a: number, b: number, c: any, d: any) => void;
    readonly ritopaperturn_rows: (a: number) => number;
    readonly ritopaperturn_settle: (a: number, b: number, c: number, d: number, e: number, f: number, g: any) => void;
    readonly ritopaperturn_settleStep: (a: number, b: number, c: number, d: any, e: number, f: number, g: number, h: number, i: any) => void;
    readonly ritopaperturn_sheet: (a: number, b: number, c: number, d: number, e: any) => void;
    readonly ritopaperturn_sheetCount: (a: number) => number;
    readonly ritopaperturn_spread: (a: number) => number;
    readonly ritopaperturn_there: (a: number) => number;
    readonly ritopaperturn_travel: (a: number, b: number, c: number, d: number) => number;
    readonly ritoreadersession_annotation: (a: number, b: number, c: number) => [number, number, number, number];
    readonly ritoreadersession_commitPeekedArtifact: (a: number, b: number, c: number) => [number, number, number, number];
    readonly ritoreadersession_exactSourceRange: (a: number, b: number, c: number) => [number, number, number, number];
    readonly ritoreadersession_navigation: (a: number, b: number, c: number) => [number, number, number, number];
    readonly ritoreadersession_peekAdjacent: (a: number, b: number, c: number) => [number, number, number, number];
    readonly ritoreadersession_peekSpread: (a: number, b: number, c: number) => [number, number, number, number];
    readonly ritoreadersession_readFootnote: (a: number, b: bigint, c: number, d: number) => [number, number, number, number];
    readonly ritoreadersession_readPage: (a: number, b: bigint, c: number) => [number, number, number, number];
    readonly ritoreadersession_search: (a: number, b: number, c: number) => [number, number, number, number];
    readonly ritoreadersession_textInteraction: (a: number, b: number, c: number) => [number, number, number, number];
    readonly ritoreadersession_textRangeGeometry: (a: number, b: number, c: number) => [number, number, number, number];
    readonly __wbg_ritoturnmotion_free: (a: number, b: number) => void;
    readonly ritoturnmotion_cancel: (a: number) => number;
    readonly ritoturnmotion_carryOn: (a: number, b: number) => void;
    readonly ritoturnmotion_configure: (a: number, b: number, c: number, d: number) => void;
    readonly ritoturnmotion_drag: (a: number, b: number, c: number, d: number) => void;
    readonly ritoturnmotion_finish: (a: number) => void;
    readonly ritoturnmotion_interrupt: (a: number, b: number) => number;
    readonly ritoturnmotion_layouts: () => [number, number];
    readonly ritoturnmotion_new: (a: number, b: number) => number;
    readonly ritoturnmotion_release: (a: number, b: number) => number;
    readonly ritoturnmotion_reset: (a: number) => void;
    readonly ritoturnmotion_startDrag: (a: number, b: number, c: number, d: number, e: number, f: number) => void;
    readonly ritoturnmotion_state: (a: number, b: number, c: number, d: any) => void;
    readonly ritoturnmotion_step: (a: number, b: number, c: number, d: number, e: number) => number;
    readonly ritoturnmotion_turn: (a: number, b: number, c: number, d: number) => void;
    readonly install_panic_report: () => void;
    readonly __wbindgen_malloc: (a: number, b: number) => number;
    readonly __wbindgen_realloc: (a: number, b: number, c: number, d: number) => number;
    readonly __wbindgen_exn_store: (a: number) => void;
    readonly __externref_table_alloc: () => number;
    readonly __wbindgen_externrefs: WebAssembly.Table;
    readonly __wbindgen_free: (a: number, b: number, c: number) => void;
    readonly __externref_table_dealloc: (a: number) => void;
    readonly __wbindgen_start: () => void;
}

export type SyncInitInput = BufferSource | WebAssembly.Module;

/**
 * Instantiates the given `module`, which can either be bytes or
 * a precompiled `WebAssembly.Module`.
 *
 * @param {{ module: SyncInitInput }} module - Passing `SyncInitInput` directly is deprecated.
 *
 * @returns {InitOutput}
 */
export function initSync(module: { module: SyncInitInput } | SyncInitInput): InitOutput;

/**
 * If `module_or_path` is {RequestInfo} or {URL}, makes a request and
 * for everything else, calls `WebAssembly.instantiate` directly.
 *
 * @param {{ module_or_path: InitInput | Promise<InitInput> }} module_or_path - Passing `InitInput` directly is deprecated.
 *
 * @returns {Promise<InitOutput>}
 */
export default function __wbg_init (module_or_path?: { module_or_path: InitInput | Promise<InitInput> } | InitInput | Promise<InitInput>): Promise<InitOutput>;
