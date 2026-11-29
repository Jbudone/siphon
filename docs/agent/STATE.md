# Restart state

Updated 2026-11-29. Read this first, then [current task](CURRENT-TASK.md). ROADMAP owns priorities; CONTEXT owns terminology and design constraints.

## Completed work, integration pending

User-directed subscription study: Meshy used **220 credits**, from monthly 980→760 (22.45% of observed expiring balance; allocation quota unknown), permanent 1270 untouched. Reset 2026-12-25. Nine preview/four refine jobs all succeeded/downloaded; four static candidates imported, five previews rejected. [Exact Meshy record](../assets/MESHY-2026-11-29.md).

Unity AI used **226/1000 credits (22.6%)**, final 774 available. Three five-map PBR sets, six WAVs, heavy 52-bone rig and three 4s motions. All 25 output hashes verified; four GLBs retained in Git LFS. No paid jobs in flight on either provider. PATINA CLI summaries count a 16-credit material set five times; balance debit is 16/set. Preserve both observations, use account balance difference for quota. [Unity trial/provenance/balance](../assets/UNITY-AI-2026-11-29.md).

Opt-in `SubscriptionShowcase.unity` and local `Builds/SubscriptionShowcase/Siphon.x86_64`: four model plinths, three material studies, six audition buttons, focus/orbit controls. Fresh final import/scene validator, isolated Linux build and rendered smoke exit 0. Eight actual-build screenshots inspected by worker/root, nonzero OS audio capture; all 194 existing source/assets/settings files unchanged. [Exact checks](../assets/SHOWCASE-CHECKS.md), [source/build/log/image hashes](../assets/showcase-2026-11-29-build.json), [briefing](../briefings/2026-11-29-subscriptions.md).

335 build-input files recorded, source digest `08ae69b7c5e3490025458435900ceca5c4675ebe031ed1aabf78c6bd234f3f7c`; 283-file/478633144-byte player tree digest `1ecd3efbaf18933a4a591e2317fe16cabf6ecefbb4ebe6920fb5b182a9a81fbc`. Base `10b73c19b9db3a6bc1da589a5bbb64ea1cb443c7` plus recorded new files. No movement/gameplay regression claim from a gallery; baseline bytes preserved, full war validators not rerun. Xvfb/llvmpipe is not performance evidence.

Static gallery soldiers are separate from external rig/motions. Visible model dents/triangulation, snow highlights and texture tiling remain candidate limitations. Grapple 76ms lead-in, jet 19ms trailing silence, varying loudness need editing/mix. Idle endpoint drift and run root travel/foot slide need cleanup; no accepted character controller or spatial combat audio. Three generated launcher silhouettes failed; do not blindly repeat them.

## Integration and next action

Branch `assets/subscription-showcase-2026-11-29`; staged slice, no commit yet. Fresh standard worker finished; [separate independent review](../reviews/local-2026-11-29.md) returned no actionable findings and independently verified source/build/asset/audio evidence. Next exact command now: `git diff --cached --check -- '*.cs' '*.md' '*.json' .gitattributes`, then retain local review, commit, push internal PR, run PR-Agent and OpenCodeReview, retain their evidence in docs/reviews, address concrete findings and integrate. Briefing/root links prepared; replace pending-review notes before final handoff. Unity-generated YAML/meta whitespace retained to preserve exact build inputs.

Following slice: choose one candidate for actual game integration, with explicit acceptance targets from the asset records, or resume M01 terrain expansion under a new layout/save identity. M01 remains an isolated 600m clone; no 2km geometry/reachability/performance acceptance. Preserve accepted movement/rifle/lab. No more paid requests required to inspect this batch.

## Access and local state

Startup `python3 tools/unity_auth.py` passed Cloud login. AI initially failed because inherited `UNITY_NO_AUTH_BROKER=1` suppressed broker startup. `env -u UNITY_NO_AUTH_BROKER unity ai ...` works; no login needed. CLI 1.0.0 / AI 0.1.0-beta.1 used; updates advertised but not applied. Org/payer `josh-none` (`1375988431442`). Meshy credentials only via `direnv exec .`. No purchases/overages enabled. No MCP Editor mutations; explicit Siphon batch path checked `Application.dataPath` before mutations. Temporary audio sink removed; default devices unchanged.

User-modified `.envrc` and pre-existing untracked `.vscode/` remain untouched/uncommitted. Slice owns new art/source/meta/requests/provenance/screenshots and root docs. Never stage user files. Ignored artifacts/meshy and artifacts/unity-ai retain downloads/journals; never resubmit completed jobs. Preserve source asset/meta pairs and Git LFS binaries. Public repo https://github.com/Jbudone/siphon; no downloadable showcase release.
