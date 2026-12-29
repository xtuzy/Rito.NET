// Thin ES module bridge between Rito.Bindings (RitoFfi.Browser.cs) and rito_wasm.js.
// Place alongside rito_wasm.js and rito_wasm_bg.wasm in Rito.NativeAssets.Web/wasm/.

import init, { RitoReaderSession, install_panic_report } from './rito_wasm.js';

let initialized = false;
const sessions = new Map();

function sliceFaces(packedBytes, faceLengths) {
    const arr = [];
    let offset = 0;
    for (let i = 0; i < faceLengths.length; i++) {
        const len = faceLengths[i];
        // Copy out of shared view so wasm-bindgen receives standalone Uint8Array instances
        arr.push(packedBytes.slice(offset, offset + len));
        offset += len;
    }
    return arr;
}

function getSession(sessionIdStr) {
    const s = sessions.get(sessionIdStr);
    if (!s) {
        throw new Error(`reader session does not exist: ${sessionIdStr}`);
    }
    return s;
}

export async function ensureInit() {
    if (initialized) return;
    await init();
    install_panic_report();
    initialized = true;
}

export function open(pubBytes, sessionIdStr, reqBytes) {
    const session = new RitoReaderSession(pubBytes, BigInt(sessionIdStr));
    sessions.set(sessionIdStr, session);
    return session.requestArtifact(reqBytes);
}

export function openWithPinnedFonts(pubBytes, sessionIdStr, reqBytes, metaJson, packedFaceBytes, faceLengths) {
    const faces = sliceFaces(packedFaceBytes, faceLengths);
    const session = RitoReaderSession.openWithPinnedFontPolicy(
        pubBytes,
        BigInt(sessionIdStr),
        metaJson,
        faces
    );
    sessions.set(sessionIdStr, session);
    return session.requestArtifact(reqBytes);
}

export function openShardsWithPinnedFonts(skelBytes, keyBytes, sessionIdStr, reqBytes, metaJson, packedFaceBytes, faceLengths) {
    const faces = sliceFaces(packedFaceBytes, faceLengths);
    const session = RitoReaderSession.openShardsWithPinnedFontPolicy(
        skelBytes,
        keyBytes ?? null,
        BigInt(sessionIdStr),
        metaJson,
        faces
    );
    sessions.set(sessionIdStr, session);
    return session.requestArtifact(reqBytes);
}

export function supplyShard(sessionIdStr, shardBytes, keyBytes) {
    return getSession(sessionIdStr).supplyShard(shardBytes, keyBytes ?? null);
}

export function contentShardsNear(sessionIdStr, href) {
    return Array.from(getSession(sessionIdStr).contentShardsNear(href));
}

export function disposeSession(sessionIdStr) {
    const s = sessions.get(sessionIdStr);
    if (!s) return false;
    const ok = s.dispose();
    sessions.delete(sessionIdStr);
    return ok;
}

export function publication(sessionIdStr) {
    return getSession(sessionIdStr).publication();
}

export function requestArtifact(sessionIdStr, reqBytes) {
    return getSession(sessionIdStr).requestArtifact(reqBytes);
}

export function requestAdjacent(sessionIdStr, reqBytes) {
    return getSession(sessionIdStr).requestAdjacent(reqBytes);
}

export function peekAdjacent(sessionIdStr, reqBytes) {
    return getSession(sessionIdStr).peekAdjacent(reqBytes);
}

export function peekSpread(sessionIdStr, reqBytes) {
    return getSession(sessionIdStr).peekSpread(reqBytes);
}

export function adoptForegroundCandidate(sessionIdStr, reqBytes) {
    return getSession(sessionIdStr).adoptForegroundCandidate(reqBytes);
}

export function commitPeekedArtifact(sessionIdStr, reqBytes) {
    return getSession(sessionIdStr).commitPeekedArtifact(reqBytes);
}

export function advanceBackgroundOnce(sessionIdStr, reqBytes) {
    return getSession(sessionIdStr).advanceBackgroundOnce(reqBytes);
}

export function adoptBackgroundCandidate(sessionIdStr, reqBytes) {
    return getSession(sessionIdStr).adoptBackgroundCandidate(reqBytes);
}

export function releaseArtifact(sessionIdStr, artifactIdStr) {
    return getSession(sessionIdStr).releaseArtifact(BigInt(artifactIdStr));
}

export function readResource(sessionIdStr, artifactIdStr, kind, href) {
    return getSession(sessionIdStr).readResource(BigInt(artifactIdStr), kind, href);
}

export function readPage(sessionIdStr, artifactIdStr, pageIndex) {
    return getSession(sessionIdStr).readPage(BigInt(artifactIdStr), pageIndex);
}

export function readFootnote(sessionIdStr, artifactIdStr, key) {
    return getSession(sessionIdStr).readFootnote(BigInt(artifactIdStr), key);
}

export function search(sessionIdStr, reqBytes) {
    return getSession(sessionIdStr).search(reqBytes);
}

export function textRangeGeometry(sessionIdStr, reqBytes) {
    return getSession(sessionIdStr).textRangeGeometry(reqBytes);
}

export function exactSourceRange(sessionIdStr, reqBytes) {
    return getSession(sessionIdStr).exactSourceRange(reqBytes);
}

export function textInteraction(sessionIdStr, reqBytes) {
    return getSession(sessionIdStr).textInteraction(reqBytes);
}

export function annotation(sessionIdStr, reqBytes) {
    return getSession(sessionIdStr).annotation(reqBytes);
}

export function navigation(sessionIdStr, reqBytes) {
    return getSession(sessionIdStr).navigation(reqBytes);
}

export function fontCatalog(sessionIdStr) {
    return getSession(sessionIdStr).fontCatalog();
}

export function unresolvedFontFamilies(sessionIdStr, familyList) {
    return getSession(sessionIdStr).unresolvedFontFamilies(familyList);
}

export function addHostFontFaces(sessionIdStr, metaJson, packedFaceBytes, faceLengths) {
    const faces = sliceFaces(packedFaceBytes, faceLengths);
    getSession(sessionIdStr).addHostFontFaces(metaJson, faces);
}

export function removeHostFontFaces(sessionIdStr, sha256s) {
    getSession(sessionIdStr).removeHostFontFaces(sha256s);
}

export function markFontFamiliesUnavailable(sessionIdStr, families) {
    getSession(sessionIdStr).markFontFamiliesUnavailable(families);
}