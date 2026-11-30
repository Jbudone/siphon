# Restart state

Updated 2026-11-29. Read this first, then [current task](CURRENT-TASK.md). ROADMAP owns priorities; CONTEXT owns terminology and design constraints.

## Verified slice; final hosted review pending

User-directed subscription study: Meshy used **220 credits**, from monthly 980→760 (22.45% of observed expiring balance; allocation quota unknown), permanent 1270 untouched. Reset 2026-12-25. Nine preview/four refine jobs all succeeded/downloaded; four static candidates imported, five previews rejected. [Exact Meshy record](../assets/MESHY-2026-11-29.md).

Unity AI used **226/1000 credits (22.6%)**, final 774 available. Three five-map PBR sets, six WAVs, heavy 52-bone rig and three 4s motions. All 25 output hashes verified; four GLBs retained in Git LFS. No paid jobs in flight on either provider. PATINA CLI summaries count a 16-credit material set five times; balance debit is 16/set. Preserve both observations, use account balance difference for quota. [Unity trial/provenance/balance](../assets/UNITY-AI-2026-11-29.md).

Opt-in `SubscriptionShowcase.unity` and local `Builds/SubscriptionShowcase/Siphon.x86_64`: four model plinths, three material studies, six audition buttons, focus/orbit controls. Fresh final import/scene validator, isolated Linux build and rendered smoke exit 0. Eight actual-build screenshots inspected by worker/root, nonzero OS audio capture; all 194 existing source/assets/settings files unchanged. [Exact checks](../assets/SHOWCASE-CHECKS.md), [source/build/log/image hashes](../assets/showcase-2026-11-29-build.json), [briefing](../briefings/2026-11-29-subscriptions.md).

341 source/config inputs recorded, source digest `21bf6f9ae36f2b167b2a6382dc5f9e39094395ffece70af155d083c5ac8da92c`; 283-file/478633153-byte player tree digest `1b4733d18605f84ac33838e830e891883095c79fd56f5107e3aacfb29a266d78`. Base `d9032b3` plus recorded portability fix/scene bytes. No movement/gameplay regression claim from a gallery; baseline bytes preserved, full war validators not rerun. Xvfb/llvmpipe is not performance evidence.

Static gallery soldiers are separate from external rig/motions. Visible model dents/triangulation, snow highlights and texture tiling remain candidate limitations. Grapple 76ms lead-in, jet 19ms trailing silence, varying loudness need editing/mix. Idle endpoint drift and run root travel/foot slide need cleanup; no accepted character controller or spatial combat audio. Three generated launcher silhouettes failed; do not blindly repeat them.

## Integration and next action

Branch `assets/subscription-showcase-2026-11-29`, initial slice commit `d9032b3`, [PR #4](https://github.com/Jbudone/siphon/pull/4). All 52 new LFS objects uploaded (156 MB); public overview and representative heavy-rig GLB downloaded and hash-matched. Fresh initial local reviewer found no actionable issues, but hosted reviews caught two portability failures: personal absolute-path identity guard and ignored baseline dependency. Initial hosted runs both succeeded, OCR 4/4 selected complete/193 excluded; PR-Agent returned full 9382-token diff. [Trial 004/dispositions](../reviews/trial-004.md).

Fresh fix worker finished portable project/asset GUID identity checks and committed original 194-file fixture with pre-mutation format/path/bytes checks. Wrong identity, missing/empty/malformed/unsafe fixtures and blank-line handling passed through engine harness (removed before final build). Fresh final validator/build/smoke exit 0, all 194 baseline files unchanged; actual 21.8718s smoke audio peak 0.1215515 / RMS 0.00533814. [New separate fresh review](../reviews/local-2026-11-29-portability.md) found no actionable issues and independently matched all source/build/log/image/fixture/audio evidence; scene graph 105 records unchanged after ID normalization. No separate clone launched. Final source manifest includes six top-level Unity inputs missing from initial 335 scope.

Next exact command: `git diff --cached --check -- '*.cs' '*.md' '*.json' '*.sha256' .gitattributes`, commit/push verified fixes, then `gh pr checks 4`. Retain both hosted reviews on corrected source before merge, archive final reports, update main handoff. No more engine runs unless concrete findings require source changes. Unity-generated YAML/meta whitespace is intentionally retained.

Following slice: choose one candidate for actual game integration, with explicit acceptance targets from the asset records, or resume M01 terrain expansion under a new layout/save identity. M01 remains an isolated 600m clone; no 2km geometry/reachability/performance acceptance. Preserve accepted movement/rifle/lab. No more paid requests required to inspect this batch.

## Access and local state

Startup `python3 tools/unity_auth.py` passed Cloud login. AI initially failed because inherited `UNITY_NO_AUTH_BROKER=1` suppressed broker startup. `env -u UNITY_NO_AUTH_BROKER unity ai ...` works; no login needed. CLI 1.0.0 / AI 0.1.0-beta.1 used; updates advertised but not applied. Org/payer `josh-none` (`1375988431442`). Meshy credentials only via `direnv exec .`. No purchases/overages enabled. No MCP Editor mutations; explicit Siphon batch path checked `Application.dataPath` before mutations. Temporary audio sink removed; default devices unchanged.

User-modified `.envrc` and pre-existing untracked `.vscode/` remain untouched/uncommitted. Slice owns new art/source/meta/requests/provenance/screenshots and root docs. Never stage user files. Ignored artifacts/meshy and artifacts/unity-ai retain downloads/journals; never resubmit completed jobs. Preserve source asset/meta pairs and Git LFS binaries. Public repo https://github.com/Jbudone/siphon; no downloadable showcase release.
