/* @ts-self-types="./rito_wasm.d.ts" */

export class RitoPaperTurn {
    __destroy_into_raw() {
        const ptr = this.__wbg_ptr;
        this.__wbg_ptr = 0;
        RitoPaperTurnFinalization.unregister(this);
        return ptr;
    }
    free() {
        const ptr = this.__destroy_into_raw();
        wasm.__wbg_ritopaperturn_free(ptr, 0);
    }
    /**
     * Whether a leaf left to come down still counts at `now` (ms).
     * @param {number} now
     * @returns {boolean}
     */
    aloft(now) {
        const ret = wasm.ritopaperturn_aloft(this.__wbg_ptr, now);
        return ret !== 0;
    }
    /**
     * Whether what was remembered was of another moment, and is forgotten.
     * @returns {boolean}
     */
    get anew() {
        const ret = wasm.ritopaperturn_anew(this.__wbg_ptr);
        return ret !== 0;
    }
    /**
     * Reads a frame (`rito_turn::pack::FrameInput`). Answers 0 when no leaf
     * turns, the page shown being drawn where the turn has it, and 1 for a
     * leaf's turn; `spread`, `anew` and the leaves forgotten tell the rest.
     * @param {Float64Array} input
     * @returns {number}
     */
    begin(input) {
        const ptr0 = passArrayF64ToWasm0(input, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritopaperturn_begin(this.__wbg_ptr, ptr0, len0);
        return ret;
    }
    /**
     * Where a turn that cuts into another begins, and how fast: into `out`.
     * @param {number} dx
     * @param {number} velocity
     * @param {boolean} same_spreads
     * @param {Float64Array} out
     */
    begins(dx, velocity, same_spreads, out) {
        var ptr0 = passArrayF64ToWasm0(out, wasm.__wbindgen_malloc);
        var len0 = WASM_VECTOR_LEN;
        wasm.ritopaperturn_begins(this.__wbg_ptr, dx, velocity, same_spreads, ptr0, len0, out);
    }
    /**
     * @returns {number}
     */
    get columns() {
        const ret = wasm.ritopaperturn_columns(this.__wbg_ptr);
        return ret >>> 0;
    }
    /**
     * The numbers the model's turns move by from now on
     * (`rito_turn::pack::read_paper_motion`).
     * @param {Float64Array} motion
     */
    configure(motion) {
        const ptr0 = passArrayF64ToWasm0(motion, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        wasm.ritopaperturn_configure(this.__wbg_ptr, ptr0, len0);
    }
    /**
     * Writes the numbers paper turns with by default into `out`.
     * @param {Float64Array} out
     */
    static defaultMotion(out) {
        var ptr0 = passArrayF64ToWasm0(out, wasm.__wbindgen_malloc);
        var len0 = WASM_VECTOR_LEN;
        wasm.ritopaperturn_defaultMotion(ptr0, len0, out);
    }
    /**
     * How high the eye is over a frame of this size.
     * @param {number} width
     * @param {number} height
     * @returns {number}
     */
    static eyeHeight(width, height) {
        const ret = wasm.ritopaperturn_eyeHeight(width, height);
        return ret;
    }
    /**
     * Nothing is in the air any more; the leaves forgotten tell whose pages to let go.
     * @param {number} epoch
     */
    forget(epoch) {
        wasm.ritopaperturn_forget(this.__wbg_ptr, epoch);
    }
    /**
     * The leaves the last `begin` or `forget` forgot.
     * @returns {Uint32Array}
     */
    forgottenLeaves() {
        const ret = wasm.ritopaperturn_forgottenLeaves(this.__wbg_ptr);
        var v1 = getArrayU32FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 4, 4);
        return v1;
    }
    /**
     * Whether their pages are let go: not when they were taken in a GPU context since lost.
     * @returns {boolean}
     */
    forgottenRelease() {
        const ret = wasm.ritopaperturn_forgottenRelease(this.__wbg_ptr);
        return ret !== 0;
    }
    /**
     * Whether the page the turn is of has left the frame for good.
     * @returns {boolean}
     */
    get gone() {
        const ret = wasm.ritopaperturn_gone(this.__wbg_ptr);
        return ret !== 0;
    }
    /**
     * Whether a turn let go turns the page (`rito_turn::pack::read_release`),
     * by the model's numbers.
     * @param {Float64Array} release
     * @returns {boolean}
     */
    lands(release) {
        const ptr0 = passArrayF64ToWasm0(release, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritopaperturn_lands(this.__wbg_ptr, ptr0, len0);
        return ret !== 0;
    }
    /**
     * Moves the leaves of the frame `begin` read on and lays them out. False when no frame waits.
     * @param {number} epoch
     * @returns {boolean}
     */
    lay(epoch) {
        const ret = wasm.ritopaperturn_lay(this.__wbg_ptr, epoch);
        return ret !== 0;
    }
    /**
     * How many numbers each layout is: frame, sheet, release, settle, motion.
     * @returns {Uint32Array}
     */
    static layouts() {
        const ret = wasm.ritopaperturn_layouts();
        var v1 = getArrayU32FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 4, 4);
        return v1;
    }
    /**
     * The leaf the frame laid out is of.
     * @returns {number}
     */
    get led() {
        const ret = wasm.ritopaperturn_led(this.__wbg_ptr);
        return ret >>> 0;
    }
    /**
     * The pages the led leaf shows this frame: front then after, each present, spread, buffer.
     * @param {Float64Array} out
     */
    ledPages(out) {
        var ptr0 = passArrayF64ToWasm0(out, wasm.__wbindgen_malloc);
        var len0 = WASM_VECTOR_LEN;
        wasm.ritopaperturn_ledPages(this.__wbg_ptr, ptr0, len0, out);
    }
    /**
     * The leaves that left the book this frame: their pages are let go.
     * @returns {Uint32Array}
     */
    leftBook() {
        const ret = wasm.ritopaperturn_leftBook(this.__wbg_ptr);
        var v1 = getArrayU32FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 4, 4);
        return v1;
    }
    constructor() {
        const ret = wasm.ritopaperturn_new();
        this.__wbg_ptr = ret;
        RitoPaperTurnFinalization.register(this, this.__wbg_ptr, this);
        return this;
    }
    /**
     * How many frames have been painted.
     * @returns {number}
     */
    get painted() {
        const ret = wasm.ritopaperturn_painted(this.__wbg_ptr);
        return ret;
    }
    /**
     * A sheet's points, x, y, z, row by row from the spine outward, and
     * the direction it faces at each, copied straight into the host's arrays.
     * @param {number} index
     * @param {Float32Array} positions
     * @param {Float32Array} normals
     */
    points(index, positions, normals) {
        wasm.ritopaperturn_points(this.__wbg_ptr, index, positions, normals);
    }
    /**
     * @returns {number}
     */
    get rows() {
        const ret = wasm.ritopaperturn_rows(this.__wbg_ptr);
        return ret >>> 0;
    }
    /**
     * How a turn nothing holds comes to rest, as the numbers the host holds.
     * @param {number} from
     * @param {number} velocity
     * @param {number} to
     * @param {Float64Array} out
     */
    settle(from, velocity, to, out) {
        var ptr0 = passArrayF64ToWasm0(out, wasm.__wbindgen_malloc);
        var len0 = WASM_VECTOR_LEN;
        wasm.ritopaperturn_settle(this.__wbg_ptr, from, velocity, to, ptr0, len0, out);
    }
    /**
     * Steps a settle the host holds to `seconds` after it began, at `now`
     * (ms): once a frame. Writes x, velocity and done (1 or 0) into `out`.
     * @param {Float64Array} state
     * @param {number} seconds
     * @param {number} now
     * @param {Float64Array} out
     */
    settleStep(state, seconds, now, out) {
        var ptr0 = passArrayF64ToWasm0(state, wasm.__wbindgen_malloc);
        var len0 = WASM_VECTOR_LEN;
        var ptr1 = passArrayF64ToWasm0(out, wasm.__wbindgen_malloc);
        var len1 = WASM_VECTOR_LEN;
        wasm.ritopaperturn_settleStep(this.__wbg_ptr, ptr0, len0, state, seconds, now, ptr1, len1, out);
    }
    /**
     * A sheet's description (`rito_turn::pack::write_sheet`).
     * @param {number} index
     * @param {Float64Array} out
     */
    sheet(index, out) {
        var ptr0 = passArrayF64ToWasm0(out, wasm.__wbindgen_malloc);
        var len0 = WASM_VECTOR_LEN;
        wasm.ritopaperturn_sheet(this.__wbg_ptr, index, ptr0, len0, out);
    }
    /**
     * How many sheets the frame laid out has.
     * @returns {number}
     */
    sheetCount() {
        const ret = wasm.ritopaperturn_sheetCount(this.__wbg_ptr);
        return ret >>> 0;
    }
    /**
     * The spread printed on the front of the leaf the frame turns.
     * @returns {number}
     */
    get spread() {
        const ret = wasm.ritopaperturn_spread(this.__wbg_ptr);
        return ret;
    }
    /**
     * Whether the page the turn is of is where its turn takes it.
     * @returns {boolean}
     */
    get there() {
        const ret = wasm.ritopaperturn_there(this.__wbg_ptr);
        return ret !== 0;
    }
    /**
     * How far a finger has carried a turn: origin x, y and position x, y in `touch`.
     * @param {Float64Array} touch
     * @param {number} width
     * @param {number} spine
     * @returns {number}
     */
    static travel(touch, width, spine) {
        const ptr0 = passArrayF64ToWasm0(touch, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritopaperturn_travel(ptr0, len0, width, spine);
        return ret;
    }
}
if (Symbol.dispose) RitoPaperTurn.prototype[Symbol.dispose] = RitoPaperTurn.prototype.free;

export class RitoReaderSession {
    static __wrap(ptr) {
        const obj = Object.create(RitoReaderSession.prototype);
        obj.__wbg_ptr = ptr;
        RitoReaderSessionFinalization.register(obj, obj.__wbg_ptr, obj);
        return obj;
    }
    __destroy_into_raw() {
        const ptr = this.__wbg_ptr;
        this.__wbg_ptr = 0;
        RitoReaderSessionFinalization.unregister(this);
        return ptr;
    }
    free() {
        const ptr = this.__destroy_into_raw();
        wasm.__wbg_ritoreadersession_free(ptr, 0);
    }
    /**
     * Adds host faces (`metadata_json` and `face_bytes` as for
     * `openWithPinnedFontPolicy`; a face may share its role and language
     * with another). The next request lays out with the new faces
     * nameable.
     * @param {string} metadata_json
     * @param {any} face_bytes
     */
    addHostFontFaces(metadata_json, face_bytes) {
        const ptr0 = passStringToWasm0(metadata_json, wasm.__wbindgen_malloc, wasm.__wbindgen_realloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_addHostFontFaces(this.__wbg_ptr, ptr0, len0, face_bytes);
        if (ret[1]) {
            throw takeFromExternrefTable0(ret[0]);
        }
    }
    /**
     * Consumes a `RITOHOF1` compare-and-swap handoff and returns the
     * `RITOHOA1` acknowledgement. Artifact identities stay in the binary
     * message and never cross a JavaScript `number` boundary.
     * @param {Uint8Array} request_wire
     * @returns {Uint8Array}
     */
    adoptBackgroundCandidate(request_wire) {
        const ptr0 = passArray8ToWasm0(request_wire, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_adoptBackgroundCandidate(this.__wbg_ptr, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
    /**
     * Atomically adopts one prepared foreground candidate. `None` in the
     * fixed-width `RITOFGH1` request is valid only for the first visible
     * artifact; replacements compare-and-swap against the current visible
     * artifact. The returned acknowledgement is one owned `RITOFGA1` wire.
     * @param {Uint8Array} request_wire
     * @returns {Uint8Array}
     */
    adoptForegroundCandidate(request_wire) {
        const ptr0 = passArray8ToWasm0(request_wire, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_adoptForegroundCandidate(this.__wbg_ptr, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
    /**
     * Consumes one `RITOBGQ1` request, executes exactly one host-scheduled
     * publication quantum, and returns Core's owned `RITOBGA1` result.
     * @param {Uint8Array} request_wire
     * @returns {Uint8Array}
     */
    advanceBackgroundOnce(request_wire) {
        const ptr0 = passArray8ToWasm0(request_wire, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_advanceBackgroundOnce(this.__wbg_ptr, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
    /**
     * `RITOANQ1` in, `RITOANR1` out.
     * @param {Uint8Array} request_wire
     * @returns {Uint8Array}
     */
    annotation(request_wire) {
        const ptr0 = passArray8ToWasm0(request_wire, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_annotation(this.__wbg_ptr, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
    /**
     * Consumes a `RITOFGH1` handoff naming a peeked artifact and returns
     * the `RITOFGA1` acknowledgement.
     * @param {Uint8Array} request_wire
     * @returns {Uint8Array}
     */
    commitPeekedArtifact(request_wire) {
        const ptr0 = passArray8ToWasm0(request_wire, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_commitPeekedArtifact(this.__wbg_ptr, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
    /**
     * Every content shard, those the chapter at `href` draws first, then
     * those of the chapters around it by reading distance.
     * @param {string} href
     * @returns {Uint32Array}
     */
    contentShardsNear(href) {
        const ptr0 = passStringToWasm0(href, wasm.__wbindgen_malloc, wasm.__wbindgen_realloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_contentShardsNear(this.__wbg_ptr, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU32FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 4, 4);
        return v2;
    }
    /**
     * Disposes the session. Repeated disposal is a successful no-op and
     * returns `false`.
     * @returns {boolean}
     */
    dispose() {
        const ret = wasm.ritoreadersession_dispose(this.__wbg_ptr);
        if (ret[2]) {
            throw takeFromExternrefTable0(ret[1]);
        }
        return ret[0] !== 0;
    }
    /**
     * `RITOESQ1` in, `RITOESR1` out.
     * @param {Uint8Array} request_wire
     * @returns {Uint8Array}
     */
    exactSourceRange(request_wire) {
        const ptr0 = passArray8ToWasm0(request_wire, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_exactSourceRange(this.__wbg_ptr, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
    /**
     * Every family a `font-family` list can name, as one `RITOFNT1`
     * message (host families first).
     * @returns {Uint8Array}
     */
    fontCatalog() {
        const ret = wasm.ritoreadersession_fontCatalog(this.__wbg_ptr);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v1 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v1;
    }
    /**
     * Reports whether Core retained cooperative work for the previous
     * adjacent request. Hosts must pair this typed query with
     * `TargetNotPublished`; terminal boundaries never retry by message text.
     * @returns {boolean}
     */
    hasPendingAdjacent() {
        const ret = wasm.ritoreadersession_hasPendingAdjacent(this.__wbg_ptr);
        return ret !== 0;
    }
    /**
     * Marks publication faces the page could not load, by the family an
     * artifact lists them under. The next request lays out without them.
     * @param {string[]} families
     */
    markFontFamiliesUnavailable(families) {
        const ptr0 = passArrayJsValueToWasm0(families, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_markFontFamiliesUnavailable(this.__wbg_ptr, ptr0, len0);
        if (ret[1]) {
            throw takeFromExternrefTable0(ret[0]);
        }
    }
    /**
     * `RITONVQ1` in, `RITONVR1` out.
     * @param {Uint8Array} request_wire
     * @returns {Uint8Array}
     */
    navigation(request_wire) {
        const ptr0 = passArray8ToWasm0(request_wire, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_navigation(this.__wbg_ptr, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
    /**
     * Opens an owned EPUB reader session. `session_id` is a JavaScript
     * `bigint` at the generated binding boundary.
     * @param {Uint8Array} publication_bytes
     * @param {bigint} session_id
     */
    constructor(publication_bytes, session_id) {
        const ptr0 = passArray8ToWasm0(publication_bytes, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_new(ptr0, len0, session_id);
        if (ret[2]) {
            throw takeFromExternrefTable0(ret[1]);
        }
        this.__wbg_ptr = ret[0];
        RitoReaderSessionFinalization.register(this, this.__wbg_ptr, this);
        return this;
    }
    /**
     * Opens a session from a publication's skeleton shard (see
     * `@ritojs/pack`). `key` is the skeleton's 32-byte key when the shards
     * are encrypted. Images, audio and video arrive through
     * `supplyShard`; an operation that needs a shard not yet supplied
     * fails with code `resource-pending` and a `pendingShards` array.
     * @param {Uint8Array} skeleton
     * @param {Uint8Array | null | undefined} key
     * @param {bigint} session_id
     * @param {string} metadata_json
     * @param {any} face_bytes
     * @returns {RitoReaderSession}
     */
    static openShardsWithPinnedFontPolicy(skeleton, key, session_id, metadata_json, face_bytes) {
        const ptr0 = passArray8ToWasm0(skeleton, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        var ptr1 = isLikeNone(key) ? 0 : passArray8ToWasm0(key, wasm.__wbindgen_malloc);
        var len1 = WASM_VECTOR_LEN;
        const ptr2 = passStringToWasm0(metadata_json, wasm.__wbindgen_malloc, wasm.__wbindgen_realloc);
        const len2 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_openShardsWithPinnedFontPolicy(ptr0, len0, ptr1, len1, session_id, ptr2, len2, face_bytes);
        if (ret[2]) {
            throw takeFromExternrefTable0(ret[1]);
        }
        return RitoReaderSession.__wrap(ret[0]);
    }
    /**
     * Opens a session with pinned fallback faces — the form chapter-local
     * pagination requires (the fragment engine shapes with pinned faces
     * only, so a bare open fails closed at layout time).
     * `metadata_json` is `{schemaVersion: 1, faces: [{expectedSha256,
     * genericRole, language?}]}` and `face_bytes` an array of one
     * `Uint8Array` per face, in the same order.
     * @param {Uint8Array} publication_bytes
     * @param {bigint} session_id
     * @param {string} metadata_json
     * @param {any} face_bytes
     * @returns {RitoReaderSession}
     */
    static openWithPinnedFontPolicy(publication_bytes, session_id, metadata_json, face_bytes) {
        const ptr0 = passArray8ToWasm0(publication_bytes, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ptr1 = passStringToWasm0(metadata_json, wasm.__wbindgen_malloc, wasm.__wbindgen_realloc);
        const len1 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_openWithPinnedFontPolicy(ptr0, len0, session_id, ptr1, len1, face_bytes);
        if (ret[2]) {
            throw takeFromExternrefTable0(ret[1]);
        }
        return RitoReaderSession.__wrap(ret[0]);
    }
    /**
     * Consumes a `RITONAV1` request and returns the adjacent `RITOART1`
     * artifact as a peek: it stays outside the foreground lane until
     * `commitPeekedArtifact` adopts it.
     * @param {Uint8Array} request_wire
     * @returns {Uint8Array}
     */
    peekAdjacent(request_wire) {
        const ptr0 = passArray8ToWasm0(request_wire, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_peekAdjacent(this.__wbg_ptr, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
    /**
     * Consumes a `RITOSPQ1` request and returns the `RITOART1` artifact of
     * the spread at that position in the source artifact's layout. Like
     * `peekAdjacent` it stays outside the foreground lane until
     * `commitPeekedArtifact` adopts it.
     * @param {Uint8Array} request_wire
     * @returns {Uint8Array}
     */
    peekSpread(request_wire) {
        const ptr0 = passArray8ToWasm0(request_wire, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_peekSpread(this.__wbg_ptr, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
    /**
     * Returns the immutable session publication snapshot as one owned
     * `RITOPUB1` message. No JSON or engine pointer crosses the boundary.
     * @returns {Uint8Array}
     */
    publication() {
        const ret = wasm.ritoreadersession_publication(this.__wbg_ptr);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v1 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v1;
    }
    /**
     * Reads a footnote a live artifact references, as a `RITOFTN1` message.
     * @param {bigint} artifact_id
     * @param {string} key
     * @returns {Uint8Array}
     */
    readFootnote(artifact_id, key) {
        const ptr0 = passStringToWasm0(key, wasm.__wbindgen_malloc, wasm.__wbindgen_realloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_readFootnote(this.__wbg_ptr, artifact_id, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
    /**
     * Reads what page `page_index` of a live artifact holds for a host —
     * its interaction targets, semantic outline, text and text runs — as a
     * `RITOPGR1` message.
     * @param {bigint} artifact_id
     * @param {number} page_index
     * @returns {Uint8Array}
     */
    readPage(artifact_id, page_index) {
        const ret = wasm.ritoreadersession_readPage(this.__wbg_ptr, artifact_id, page_index);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v1 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v1;
    }
    /**
     * Reads a resource referenced by a live artifact and returns a complete
     * `RITORES1` message. Kinds are `0` image, `1` font, `2` stylesheet.
     * @param {bigint} artifact_id
     * @param {number} kind
     * @param {string} href
     * @returns {Uint8Array}
     */
    readResource(artifact_id, kind, href) {
        const ptr0 = passStringToWasm0(href, wasm.__wbindgen_malloc, wasm.__wbindgen_realloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_readResource(this.__wbg_ptr, artifact_id, kind, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
    /**
     * Releases an artifact. Releasing an already released artifact is a
     * successful no-op and returns `false`.
     * @param {bigint} artifact_id
     * @returns {boolean}
     */
    releaseArtifact(artifact_id) {
        const ret = wasm.ritoreadersession_releaseArtifact(this.__wbg_ptr, artifact_id);
        if (ret[2]) {
            throw takeFromExternrefTable0(ret[1]);
        }
        return ret[0] !== 0;
    }
    /**
     * Removes host faces by their SHA-256 digests; at least one face must
     * remain.
     * @param {string[]} sha256s
     */
    removeHostFontFaces(sha256s) {
        const ptr0 = passArrayJsValueToWasm0(sha256s, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_removeHostFontFaces(this.__wbg_ptr, ptr0, len0);
        if (ret[1]) {
            throw takeFromExternrefTable0(ret[0]);
        }
    }
    /**
     * Consumes a `RITONAV1` request and returns the previous or next
     * `RITOART1` artifact. All identities remain fixed-width integers in the
     * binary message; direct `u64` binding arguments use JavaScript `bigint`.
     * @param {Uint8Array} request_wire
     * @returns {Uint8Array}
     */
    requestAdjacent(request_wire) {
        const ptr0 = passArray8ToWasm0(request_wire, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_requestAdjacent(this.__wbg_ptr, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
    /**
     * Consumes a `RITOREQ1` request and returns the matching `RITOART1`
     * artifact without a JSON or JavaScript-number identity hop.
     * @param {Uint8Array} request_wire
     * @returns {Uint8Array}
     */
    requestArtifact(request_wire) {
        const ptr0 = passArray8ToWasm0(request_wire, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_requestArtifact(this.__wbg_ptr, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
    /**
     * `RITOSRQ1` in, `RITOSRS1` out.
     * @param {Uint8Array} request_wire
     * @returns {Uint8Array}
     */
    search(request_wire) {
        const ptr0 = passArray8ToWasm0(request_wire, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_search(this.__wbg_ptr, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
    /**
     * Hands the session one content shard and returns its id. A shard of
     * another publication, one that fails authentication, or one that
     * does not match the skeleton is refused with `invalid-request`.
     * @param {Uint8Array} shard
     * @param {Uint8Array | null} [key]
     * @returns {number}
     */
    supplyShard(shard, key) {
        const ptr0 = passArray8ToWasm0(shard, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        var ptr1 = isLikeNone(key) ? 0 : passArray8ToWasm0(key, wasm.__wbindgen_malloc);
        var len1 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_supplyShard(this.__wbg_ptr, ptr0, len0, ptr1, len1);
        if (ret[2]) {
            throw takeFromExternrefTable0(ret[1]);
        }
        return ret[0] >>> 0;
    }
    /**
     * `RITOTIQ1` in, `RITOTIR1` out.
     * @param {Uint8Array} request_wire
     * @returns {Uint8Array}
     */
    textInteraction(request_wire) {
        const ptr0 = passArray8ToWasm0(request_wire, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_textInteraction(this.__wbg_ptr, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
    /**
     * `RITOTRQ1` in, `RITOTRG1` out.
     * @param {Uint8Array} request_wire
     * @returns {Uint8Array}
     */
    textRangeGeometry(request_wire) {
        const ptr0 = passArray8ToWasm0(request_wire, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_textRangeGeometry(this.__wbg_ptr, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
    /**
     * The names in a CSS `font-family` list no family answers to, as one
     * `RITOFNN1` message.
     * @param {string} family_list
     * @returns {Uint8Array}
     */
    unresolvedFontFamilies(family_list) {
        const ptr0 = passStringToWasm0(family_list, wasm.__wbindgen_malloc, wasm.__wbindgen_realloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoreadersession_unresolvedFontFamilies(this.__wbg_ptr, ptr0, len0);
        if (ret[3]) {
            throw takeFromExternrefTable0(ret[2]);
        }
        var v2 = getArrayU8FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 1, 1);
        return v2;
    }
}
if (Symbol.dispose) RitoReaderSession.prototype[Symbol.dispose] = RitoReaderSession.prototype.free;

export class RitoTurnController {
    __destroy_into_raw() {
        const ptr = this.__wbg_ptr;
        this.__wbg_ptr = 0;
        RitoTurnControllerFinalization.unregister(this);
        return ptr;
    }
    free() {
        const ptr = this.__destroy_into_raw();
        wasm.__wbg_ritoturncontroller_free(ptr, 0);
    }
    /**
     * `begin`: offset, velocity; empty for the built-in rule.
     * @param {Float64Array} begin
     */
    answerBegin(begin) {
        const ptr0 = passArrayF64ToWasm0(begin, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        wasm.ritoturncontroller_answerBegin(this.__wbg_ptr, ptr0, len0);
    }
    /**
     * `lands`: 1 or 0, -1 for the built-in rule.
     * @param {number} lands
     */
    answerLands(lands) {
        wasm.ritoturncontroller_answerLands(this.__wbg_ptr, lands);
    }
    /**
     * Turns to the neighbour `direction` (0 next, 1 previous); whether it was taken.
     * @param {Float64Array} pages
     * @param {number} direction
     * @returns {boolean}
     */
    command(pages, direction) {
        const ptr0 = passArrayF64ToWasm0(pages, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoturncontroller_command(this.__wbg_ptr, ptr0, len0, direction);
        return ret !== 0;
    }
    /**
     * The built-in rules' numbers, the page width a turn travels, and
     * whether turns land at once.
     * @param {Float64Array} physics
     * @param {number} width
     * @param {boolean} instant
     */
    configure(physics, width, instant) {
        const ptr0 = passArrayF64ToWasm0(physics, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        wasm.ritoturncontroller_configure(this.__wbg_ptr, ptr0, len0, width, instant);
    }
    /**
     * @param {Float64Array} pages
     */
    fingerCancel(pages) {
        const ptr0 = passArrayF64ToWasm0(pages, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        wasm.ritoturncontroller_fingerCancel(this.__wbg_ptr, ptr0, len0);
    }
    /**
     * @param {Float64Array} pages
     * @param {number} x
     * @param {number} y
     * @param {number} at
     */
    fingerDown(pages, x, y, at) {
        const ptr0 = passArrayF64ToWasm0(pages, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        wasm.ritoturncontroller_fingerDown(this.__wbg_ptr, ptr0, len0, x, y, at);
    }
    /**
     * `resisted`: the host's physics' stretch of `travel`, NaN for the built-in.
     * @param {Float64Array} pages
     * @param {number} x
     * @param {number} y
     * @param {number} travel
     * @param {number} resisted
     * @param {number} at
     */
    fingerMove(pages, x, y, travel, resisted, at) {
        const ptr0 = passArrayF64ToWasm0(pages, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        wasm.ritoturncontroller_fingerMove(this.__wbg_ptr, ptr0, len0, x, y, travel, resisted, at);
    }
    /**
     * @param {Float64Array} pages
     * @param {number} x
     * @param {number} y
     * @param {number} travel
     * @param {number} at
     */
    fingerUp(pages, x, y, travel, at) {
        const ptr0 = passArrayF64ToWasm0(pages, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        wasm.ritoturncontroller_fingerUp(this.__wbg_ptr, ptr0, len0, x, y, travel, at);
    }
    interrupt() {
        wasm.ritoturncontroller_interrupt(this.__wbg_ptr);
    }
    /**
     * @param {Float64Array} pages
     * @param {boolean} ok
     */
    landed(pages, ok) {
        const ptr0 = passArrayF64ToWasm0(pages, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        wasm.ritoturncontroller_landed(this.__wbg_ptr, ptr0, len0, ok);
    }
    /**
     * How many numbers each layout is: pages, action, state.
     * @returns {Uint32Array}
     */
    static layouts() {
        const ret = wasm.ritoturncontroller_layouts();
        var v1 = getArrayU32FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 4, 4);
        return v1;
    }
    /**
     * Page turns going by `physics` (`TURN_PHYSICS_NUMBERS` numbers).
     * @param {Float64Array} physics
     */
    constructor(physics) {
        const ptr0 = passArrayF64ToWasm0(physics, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoturncontroller_new(ptr0, len0);
        this.__wbg_ptr = ret;
        RitoTurnControllerFinalization.register(this, this.__wbg_ptr, this);
        return this;
    }
    /**
     * @param {Float64Array} pages
     */
    overdue(pages) {
        const ptr0 = passArrayF64ToWasm0(pages, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        wasm.ritoturncontroller_overdue(this.__wbg_ptr, ptr0, len0);
    }
    /**
     * @param {Float64Array} pages
     */
    pages(pages) {
        const ptr0 = passArrayF64ToWasm0(pages, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        wasm.ritoturncontroller_pages(this.__wbg_ptr, ptr0, len0);
    }
    /**
     * @param {Float64Array} pages
     * @param {number} direction
     */
    playJump(pages, direction) {
        const ptr0 = passArrayF64ToWasm0(pages, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        wasm.ritoturncontroller_playJump(this.__wbg_ptr, ptr0, len0, direction);
    }
    /**
     * Something asked of the reader directly ends what is on screen at once.
     */
    settleNow() {
        wasm.ritoturncontroller_settleNow(this.__wbg_ptr);
    }
    /**
     * Writes the controller's state into `out`.
     * @param {Float64Array} out
     */
    state(out) {
        var ptr0 = passArrayF64ToWasm0(out, wasm.__wbindgen_malloc);
        var len0 = WASM_VECTOR_LEN;
        wasm.ritoturncontroller_state(this.__wbg_ptr, ptr0, len0, out);
    }
    /**
     * `host_at`: x, velocity, done while the host's physics carry the motion; else empty.
     * @param {Float64Array} pages
     * @param {number} seconds
     * @param {Float64Array} host_at
     */
    step(pages, seconds, host_at) {
        const ptr0 = passArrayF64ToWasm0(pages, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ptr1 = passArrayF64ToWasm0(host_at, wasm.__wbindgen_malloc);
        const len1 = WASM_VECTOR_LEN;
        wasm.ritoturncontroller_step(this.__wbg_ptr, ptr0, len0, seconds, ptr1, len1);
    }
    /**
     * Writes the next action into `out` (kind 0: none).
     * @param {Float64Array} out
     */
    takeAction(out) {
        var ptr0 = passArrayF64ToWasm0(out, wasm.__wbindgen_malloc);
        var len0 = WASM_VECTOR_LEN;
        wasm.ritoturncontroller_takeAction(this.__wbg_ptr, ptr0, len0, out);
    }
}
if (Symbol.dispose) RitoTurnController.prototype[Symbol.dispose] = RitoTurnController.prototype.free;

export class RitoTurnMotion {
    __destroy_into_raw() {
        const ptr = this.__wbg_ptr;
        this.__wbg_ptr = 0;
        RitoTurnMotionFinalization.unregister(this);
        return ptr;
    }
    free() {
        const ptr = this.__destroy_into_raw();
        wasm.__wbg_ritoturnmotion_free(ptr, 0);
    }
    /**
     * @returns {boolean}
     */
    cancel() {
        const ret = wasm.ritoturnmotion_cancel(this.__wbg_ptr);
        return ret !== 0;
    }
    /**
     * @param {boolean} committed
     */
    carryOn(committed) {
        wasm.ritoturnmotion_carryOn(this.__wbg_ptr, committed);
    }
    /**
     * The built-in rules' numbers and the page width a turn travels.
     * @param {Float64Array} physics
     * @param {number} width
     */
    configure(physics, width) {
        const ptr0 = passArrayF64ToWasm0(physics, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        wasm.ritoturnmotion_configure(this.__wbg_ptr, ptr0, len0, width);
    }
    /**
     * Follows the finger: `travel` px since it took the turn, or, with
     * `carried`, the turn the host's physics made of that travel.
     * @param {number} travel
     * @param {number} at
     * @param {boolean} carried
     */
    drag(travel, at, carried) {
        wasm.ritoturnmotion_drag(this.__wbg_ptr, travel, at, carried);
    }
    finish() {
        wasm.ritoturnmotion_finish(this.__wbg_ptr);
    }
    /**
     * @param {number} at
     * @returns {boolean}
     */
    interrupt(at) {
        const ret = wasm.ritoturnmotion_interrupt(this.__wbg_ptr, at);
        return ret !== 0;
    }
    /**
     * How many numbers each layout is: physics, state, a place.
     * @returns {Uint32Array}
     */
    static layouts() {
        const ret = wasm.ritoturnmotion_layouts();
        var v1 = getArrayU32FromWasm0(ret[0], ret[1]).slice();
        wasm.__wbindgen_free(ret[0], ret[1] * 4, 4);
        return v1;
    }
    /**
     * A motion going by `physics` (`TURN_PHYSICS_NUMBERS` numbers).
     * @param {Float64Array} physics
     */
    constructor(physics) {
        const ptr0 = passArrayF64ToWasm0(physics, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoturnmotion_new(ptr0, len0);
        this.__wbg_ptr = ret;
        RitoTurnMotionFinalization.register(this, this.__wbg_ptr, this);
        return this;
    }
    /**
     * Lets go; `lands` 1 or 0 is the host's physics' answer, -1 the
     * built-in rule's. True when the page turns.
     * @param {number} lands
     * @returns {boolean}
     */
    release(lands) {
        const ret = wasm.ritoturnmotion_release(this.__wbg_ptr, lands);
        return ret !== 0;
    }
    reset() {
        wasm.ritoturnmotion_reset(this.__wbg_ptr);
    }
    /**
     * A finger takes the turn at `at` ms.
     * @param {boolean} forward
     * @param {boolean} has_incoming
     * @param {number} at
     * @param {Float64Array} begin_at
     */
    startDrag(forward, has_incoming, at, begin_at) {
        const ptr0 = passArrayF64ToWasm0(begin_at, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        wasm.ritoturnmotion_startDrag(this.__wbg_ptr, forward, has_incoming, at, ptr0, len0);
    }
    /**
     * Writes the motion's state into `out` (`TURN_STATE_NUMBERS` numbers).
     * @param {Float64Array} out
     */
    state(out) {
        var ptr0 = passArrayF64ToWasm0(out, wasm.__wbindgen_malloc);
        var len0 = WASM_VECTOR_LEN;
        wasm.ritoturnmotion_state(this.__wbg_ptr, ptr0, len0, out);
    }
    /**
     * Moves the turn on by `seconds`; `host_at` is where the host's motion
     * is then while it carries one with physics of its own (x, velocity,
     * done), from its first step; empty leaves it to the spring. Says what
     * the step did (`rito_turn::turn_pack::turn_step_code`).
     * @param {number} seconds
     * @param {Float64Array} host_at
     * @param {boolean} instant
     * @returns {number}
     */
    step(seconds, host_at, instant) {
        const ptr0 = passArrayF64ToWasm0(host_at, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.ritoturnmotion_step(this.__wbg_ptr, seconds, ptr0, len0, instant);
        return ret >>> 0;
    }
    /**
     * @param {boolean} forward
     * @param {Float64Array} begin_at
     */
    turn(forward, begin_at) {
        const ptr0 = passArrayF64ToWasm0(begin_at, wasm.__wbindgen_malloc);
        const len0 = WASM_VECTOR_LEN;
        wasm.ritoturnmotion_turn(this.__wbg_ptr, forward, ptr0, len0);
    }
}
if (Symbol.dispose) RitoTurnMotion.prototype[Symbol.dispose] = RitoTurnMotion.prototype.free;

/**
 * On wasm a panic aborts as a bare `unreachable` trap with no message —
 * a real Rust panic and a compiler-emitted unreachable are then
 * indistinguishable from JS. This start hook reports the panic payload
 * and location to the console before the trap surfaces.
 */
export function install_panic_report() {
    wasm.install_panic_report();
}
function __wbg_get_imports() {
    const import0 = {
        __proto__: null,
        __wbg___wbindgen_copy_to_typed_array_126bf2bedf877cd8: function(arg0, arg1, arg2) {
            new Uint8Array(arg2.buffer, arg2.byteOffset, arg2.byteLength).set(getArrayU8FromWasm0(arg0, arg1));
        },
        __wbg___wbindgen_string_get_965592073e5d848c: function(arg0, arg1) {
            const obj = arg1;
            const ret = typeof(obj) === 'string' ? obj : undefined;
            var ptr1 = isLikeNone(ret) ? 0 : passStringToWasm0(ret, wasm.__wbindgen_malloc, wasm.__wbindgen_realloc);
            var len1 = WASM_VECTOR_LEN;
            getDataViewMemory0().setInt32(arg0 + 4 * 1, len1, true);
            getDataViewMemory0().setInt32(arg0 + 4 * 0, ptr1, true);
        },
        __wbg___wbindgen_throw_9c75d47bf9e7731e: function(arg0, arg1) {
            throw new Error(getStringFromWasm0(arg0, arg1));
        },
        __wbg_error_155e3676860a61d7: function(arg0, arg1) {
            console.error(getStringFromWasm0(arg0, arg1));
        },
        __wbg_from_ff141b1e4c69b979: function(arg0) {
            const ret = Array.from(arg0);
            return ret;
        },
        __wbg_get_unchecked_be562b1421656321: function(arg0, arg1) {
            const ret = arg0[arg1 >>> 0];
            return ret;
        },
        __wbg_instanceof_Uint8Array_57d77acd50e4c44d: function(arg0) {
            let result;
            try {
                result = arg0 instanceof Uint8Array;
            } catch (_) {
                result = false;
            }
            const ret = result;
            return ret;
        },
        __wbg_isArray_c6c6ef8308995bcf: function(arg0) {
            const ret = Array.isArray(arg0);
            return ret;
        },
        __wbg_length_0a6ce016dc1460b0: function(arg0) {
            const ret = arg0.length;
            return ret;
        },
        __wbg_length_5693120f2a64a00d: function(arg0) {
            const ret = arg0.length;
            return ret;
        },
        __wbg_length_ba3c032602efe310: function(arg0) {
            const ret = arg0.length;
            return ret;
        },
        __wbg_new_3baa8d9866155c79: function() {
            const ret = new Array();
            return ret;
        },
        __wbg_new_8454eee672b2ba6e: function(arg0) {
            const ret = new Uint8Array(arg0);
            return ret;
        },
        __wbg_new_c9ea13ea803a692e: function(arg0, arg1) {
            const ret = new Error(getStringFromWasm0(arg0, arg1));
            return ret;
        },
        __wbg_prototypesetcall_fd4050e806e1d519: function(arg0, arg1, arg2) {
            Uint8Array.prototype.set.call(getArrayU8FromWasm0(arg0, arg1), arg2);
        },
        __wbg_push_60a5366c0bb22a7d: function(arg0, arg1) {
            const ret = arg0.push(arg1);
            return ret;
        },
        __wbg_set_15b3678c712ded6b: function(arg0, arg1, arg2) {
            arg0.set(getArrayF32FromWasm0(arg1, arg2));
        },
        __wbg_set_5337f8ac82364a3f: function() { return handleError(function (arg0, arg1, arg2) {
            const ret = Reflect.set(arg0, arg1, arg2);
            return ret;
        }, arguments); },
        __wbg_subarray_2a79e7a5db50bc18: function(arg0, arg1, arg2) {
            const ret = arg0.subarray(arg1 >>> 0, arg2 >>> 0);
            return ret;
        },
        __wbindgen_cast_0000000000000001: function(arg0) {
            // Cast intrinsic for `F64 -> Externref`.
            const ret = arg0;
            return ret;
        },
        __wbindgen_cast_0000000000000002: function(arg0, arg1) {
            // Cast intrinsic for `Ref(String) -> Externref`.
            const ret = getStringFromWasm0(arg0, arg1);
            return ret;
        },
        __wbindgen_init_externref_table: function() {
            const table = wasm.__wbindgen_externrefs;
            const offset = table.grow(4);
            table.set(0, undefined);
            table.set(offset + 0, undefined);
            table.set(offset + 1, null);
            table.set(offset + 2, true);
            table.set(offset + 3, false);
        },
    };
    return {
        __proto__: null,
        "./rito_wasm_bg.js": import0,
    };
}

const RitoPaperTurnFinalization = (typeof FinalizationRegistry === 'undefined')
    ? { register: () => {}, unregister: () => {} }
    : new FinalizationRegistry(ptr => wasm.__wbg_ritopaperturn_free(ptr, 1));
const RitoReaderSessionFinalization = (typeof FinalizationRegistry === 'undefined')
    ? { register: () => {}, unregister: () => {} }
    : new FinalizationRegistry(ptr => wasm.__wbg_ritoreadersession_free(ptr, 1));
const RitoTurnControllerFinalization = (typeof FinalizationRegistry === 'undefined')
    ? { register: () => {}, unregister: () => {} }
    : new FinalizationRegistry(ptr => wasm.__wbg_ritoturncontroller_free(ptr, 1));
const RitoTurnMotionFinalization = (typeof FinalizationRegistry === 'undefined')
    ? { register: () => {}, unregister: () => {} }
    : new FinalizationRegistry(ptr => wasm.__wbg_ritoturnmotion_free(ptr, 1));

function addToExternrefTable0(obj) {
    const idx = wasm.__externref_table_alloc();
    wasm.__wbindgen_externrefs.set(idx, obj);
    return idx;
}

function getArrayF32FromWasm0(ptr, len) {
    ptr = ptr >>> 0;
    return getFloat32ArrayMemory0().subarray(ptr / 4, ptr / 4 + len);
}

function getArrayU32FromWasm0(ptr, len) {
    ptr = ptr >>> 0;
    return getUint32ArrayMemory0().subarray(ptr / 4, ptr / 4 + len);
}

function getArrayU8FromWasm0(ptr, len) {
    ptr = ptr >>> 0;
    return getUint8ArrayMemory0().subarray(ptr / 1, ptr / 1 + len);
}

let cachedDataViewMemory0 = null;
function getDataViewMemory0() {
    if (cachedDataViewMemory0 === null || cachedDataViewMemory0.buffer.detached === true || (cachedDataViewMemory0.buffer.detached === undefined && cachedDataViewMemory0.buffer !== wasm.memory.buffer)) {
        cachedDataViewMemory0 = new DataView(wasm.memory.buffer);
    }
    return cachedDataViewMemory0;
}

let cachedFloat32ArrayMemory0 = null;
function getFloat32ArrayMemory0() {
    if (cachedFloat32ArrayMemory0 === null || cachedFloat32ArrayMemory0.byteLength === 0) {
        cachedFloat32ArrayMemory0 = new Float32Array(wasm.memory.buffer);
    }
    return cachedFloat32ArrayMemory0;
}

let cachedFloat64ArrayMemory0 = null;
function getFloat64ArrayMemory0() {
    if (cachedFloat64ArrayMemory0 === null || cachedFloat64ArrayMemory0.byteLength === 0) {
        cachedFloat64ArrayMemory0 = new Float64Array(wasm.memory.buffer);
    }
    return cachedFloat64ArrayMemory0;
}

function getStringFromWasm0(ptr, len) {
    return decodeText(ptr >>> 0, len);
}

let cachedUint32ArrayMemory0 = null;
function getUint32ArrayMemory0() {
    if (cachedUint32ArrayMemory0 === null || cachedUint32ArrayMemory0.byteLength === 0) {
        cachedUint32ArrayMemory0 = new Uint32Array(wasm.memory.buffer);
    }
    return cachedUint32ArrayMemory0;
}

let cachedUint8ArrayMemory0 = null;
function getUint8ArrayMemory0() {
    if (cachedUint8ArrayMemory0 === null || cachedUint8ArrayMemory0.byteLength === 0) {
        cachedUint8ArrayMemory0 = new Uint8Array(wasm.memory.buffer);
    }
    return cachedUint8ArrayMemory0;
}

function handleError(f, args) {
    try {
        return f.apply(this, args);
    } catch (e) {
        const idx = addToExternrefTable0(e);
        wasm.__wbindgen_exn_store(idx);
    }
}

function isLikeNone(x) {
    return x === undefined || x === null;
}

function passArray8ToWasm0(arg, malloc) {
    const ptr = malloc(arg.length * 1, 1) >>> 0;
    getUint8ArrayMemory0().set(arg, ptr / 1);
    WASM_VECTOR_LEN = arg.length;
    return ptr;
}

function passArrayF64ToWasm0(arg, malloc) {
    const ptr = malloc(arg.length * 8, 8) >>> 0;
    getFloat64ArrayMemory0().set(arg, ptr / 8);
    WASM_VECTOR_LEN = arg.length;
    return ptr;
}

function passArrayJsValueToWasm0(array, malloc) {
    const ptr = malloc(array.length * 4, 4) >>> 0;
    for (let i = 0; i < array.length; i++) {
        const add = addToExternrefTable0(array[i]);
        getDataViewMemory0().setUint32(ptr + 4 * i, add, true);
    }
    WASM_VECTOR_LEN = array.length;
    return ptr;
}

function passStringToWasm0(arg, malloc, realloc) {
    if (realloc === undefined) {
        const buf = cachedTextEncoder.encode(arg);
        const ptr = malloc(buf.length, 1) >>> 0;
        getUint8ArrayMemory0().subarray(ptr, ptr + buf.length).set(buf);
        WASM_VECTOR_LEN = buf.length;
        return ptr;
    }

    let len = arg.length;
    let ptr = malloc(len, 1) >>> 0;

    const mem = getUint8ArrayMemory0();

    let offset = 0;

    for (; offset < len; offset++) {
        const code = arg.charCodeAt(offset);
        if (code > 0x7F) break;
        mem[ptr + offset] = code;
    }
    if (offset !== len) {
        if (offset !== 0) {
            arg = arg.slice(offset);
        }
        ptr = realloc(ptr, len, len = offset + arg.length * 3, 1) >>> 0;
        const view = getUint8ArrayMemory0().subarray(ptr + offset, ptr + len);
        const ret = cachedTextEncoder.encodeInto(arg, view);

        offset += ret.written;
        ptr = realloc(ptr, len, offset, 1) >>> 0;
    }

    WASM_VECTOR_LEN = offset;
    return ptr;
}

function takeFromExternrefTable0(idx) {
    const value = wasm.__wbindgen_externrefs.get(idx);
    wasm.__externref_table_dealloc(idx);
    return value;
}

let cachedTextDecoder = new TextDecoder('utf-8', { ignoreBOM: true, fatal: true });
cachedTextDecoder.decode();
const MAX_SAFARI_DECODE_BYTES = 2146435072;
let numBytesDecoded = 0;
function decodeText(ptr, len) {
    numBytesDecoded += len;
    if (numBytesDecoded >= MAX_SAFARI_DECODE_BYTES) {
        cachedTextDecoder = new TextDecoder('utf-8', { ignoreBOM: true, fatal: true });
        cachedTextDecoder.decode();
        numBytesDecoded = len;
    }
    return cachedTextDecoder.decode(getUint8ArrayMemory0().subarray(ptr, ptr + len));
}

const cachedTextEncoder = new TextEncoder();

if (!('encodeInto' in cachedTextEncoder)) {
    cachedTextEncoder.encodeInto = function (arg, view) {
        const buf = cachedTextEncoder.encode(arg);
        view.set(buf);
        return {
            read: arg.length,
            written: buf.length
        };
    };
}

let WASM_VECTOR_LEN = 0;

let wasmModule, wasmInstance, wasm;
function __wbg_finalize_init(instance, module) {
    wasmInstance = instance;
    wasm = instance.exports;
    wasmModule = module;
    cachedDataViewMemory0 = null;
    cachedFloat32ArrayMemory0 = null;
    cachedFloat64ArrayMemory0 = null;
    cachedUint32ArrayMemory0 = null;
    cachedUint8ArrayMemory0 = null;
    wasm.__wbindgen_start();
    return wasm;
}

async function __wbg_load(module, imports) {
    if (typeof Response === 'function' && module instanceof Response) {
        if (typeof WebAssembly.instantiateStreaming === 'function') {
            try {
                return await WebAssembly.instantiateStreaming(module, imports);
            } catch (e) {
                const validResponse = module.ok && expectedResponseType(module.type);

                if (validResponse && module.headers.get('Content-Type') !== 'application/wasm') {
                    console.warn("`WebAssembly.instantiateStreaming` failed because your server does not serve Wasm with `application/wasm` MIME type. Falling back to `WebAssembly.instantiate` which is slower. Original error:\n", e);

                } else { throw e; }
            }
        }

        const bytes = await module.arrayBuffer();
        return await WebAssembly.instantiate(bytes, imports);
    } else {
        const instance = await WebAssembly.instantiate(module, imports);

        if (instance instanceof WebAssembly.Instance) {
            return { instance, module };
        } else {
            return instance;
        }
    }

    function expectedResponseType(type) {
        switch (type) {
            case 'basic': case 'cors': case 'default': return true;
        }
        return false;
    }
}

function initSync(module) {
    if (wasm !== undefined) return wasm;


    if (module !== undefined) {
        if (Object.getPrototypeOf(module) === Object.prototype) {
            ({module} = module)
        } else {
            console.warn('using deprecated parameters for `initSync()`; pass a single object instead')
        }
    }

    const imports = __wbg_get_imports();
    if (!(module instanceof WebAssembly.Module)) {
        module = new WebAssembly.Module(module);
    }
    const instance = new WebAssembly.Instance(module, imports);
    return __wbg_finalize_init(instance, module);
}

async function __wbg_init(module_or_path) {
    if (wasm !== undefined) return wasm;


    if (module_or_path !== undefined) {
        if (Object.getPrototypeOf(module_or_path) === Object.prototype) {
            ({module_or_path} = module_or_path)
        } else {
            console.warn('using deprecated parameters for the initialization function; pass a single object instead')
        }
    }

    if (module_or_path === undefined) {
        module_or_path = new URL('rito_wasm_bg.wasm', import.meta.url);
    }
    const imports = __wbg_get_imports();

    if (typeof module_or_path === 'string' || (typeof Request === 'function' && module_or_path instanceof Request) || (typeof URL === 'function' && module_or_path instanceof URL)) {
        module_or_path = fetch(module_or_path);
    }

    const { instance, module } = await __wbg_load(await module_or_path, imports);

    return __wbg_finalize_init(instance, module);
}

export { initSync, __wbg_init as default };
