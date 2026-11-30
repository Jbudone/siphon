# Paired review trial 004 — subscription showcase

[PR #4](https://github.com/Jbudone/siphon/pull/4), base `10b73c19b9db3a6bc1da589a5bbb64ea1cb443c7`. First reviewed head `d9032b31e53201336ea85e9d87e2c18b97c4cfdb`.

| Tool | Initial output | Coverage and usage evidence |
| --- | --- | --- |
| PR-Agent | [Run](https://github.com/Jbudone/siphon/actions/runs/46325627178) succeeded; absolute-path and missing-baseline findings | Log estimates 9382 context tokens, below 16000 limit, full diff returned; no per-file completion manifest or billed usage. |
| OpenCodeReview | [Run](https://github.com/Jbudone/siphon/actions/runs/46325627181) succeeded; absolute-path, baseline parsing and speculative font findings | Manifest complete 4/4 selected items (three C# files plus .gitattributes), 193 excluded, zero failures/reuse/waivers. Reported 243468 aggregate tokens (235107 input, 8361 output), 1m12s internal. |

[Preserved initial reports/comments/coverage](trial-004-initial-results.json). Both use configured/requested `anthropic/claude-sonnet-5.5`; action pins/guards unchanged from trial 003. OCR manifest records that model alias. No exact attributable dollar cost established.

## Dispositions

1. **Fixed checkout path — confirmed.** Personal absolute path guard blocks any other checkout, despite portable build/validator instructions. Replace with pinned project identity and stable asset GUIDs, log actual path, reject wrong identity before mutation. Both tools independently identified this; initial local review missed it.
2. **Ignored baseline/format — confirmed.** Fresh clone lacks `artifacts/showcase/baseline.sha256`; validation could mutate scene before failing on missing/invalid evidence. Retain original 194-file manifest as a committed fixture, validate its format/paths and expected bytes before rebuild, then verify preservation afterward. Parser robustness is part of this same fix. Initial local review verified the local file and did not test a clean checkout.
3. **TextMesh font/material — unsupported on pinned Unity 6000.6.0f1.** The reviewer explicitly had not run the editor. Actual validator checks every renderer's non-null material; serialized scene and actual-player overview show all seven labels. No missing-label repro supported, so no speculative source edit. Engine/screenshots are the evidence, not an assertion that defaults work on every Unity version.

Portability fix completed. [New fresh local review](local-2026-11-29-portability.md) found no actionable issues; wrong identity and missing/blank/malformed/unsafe fixture tests, production validator, new build and rendered smoke all passed. Committed fixture matches all 194 original files. New 341-input provenance includes six previously omitted top-level Unity files. No separate clone was launched. Final hosted reports on corrected head `11be2146e3e8a9c6ccdd57e44b54dcfd54edb7b4` both passed; merged as `7186d56284abde07bf8f942bb76d44c495f926a5`. Initial green jobs were not treated as final-head acceptance.

Both hosted tools added useful concrete findings this time. One sample does not establish a tool winner or compare billed cost; their context selection and usage measurements differ. The separate local review remains required.

Raw logs/reports are retained under ignored `artifacts/reviews/trial-004-initial/`; OCR Actions artifact retention 90 days. Public report contains no credentials or provider headers. Initial build provenance remains at reviewed Git revision; root preserved its original validation/build/smoke logs locally before replacements.

## Final corrected head

| Tool | Output | Coverage and usage evidence |
| --- | --- | --- |
| PR-Agent | [No major issues; two findings marked resolved](https://github.com/Jbudone/siphon/pull/4#issuecomment-7264803641), [run](https://github.com/Jbudone/siphon/actions/runs/46326661717) success | Estimated 10788 context tokens, under 16000 cap; full diff returned, no pruning. No per-file completion or billed-token manifest. Job 55s including setup. |
| OpenCodeReview | [Zero findings](https://github.com/Jbudone/siphon/pull/4#issuecomment-7264807130), [run](https://github.com/Jbudone/siphon/actions/runs/46326661713) success | Manifest complete 4/4 selected items, 197 excluded, zero failed/reused/waived; coverage guard passed. Reported 147809 aggregate tokens (139881 input, 7928 output), 1m8s internal; job 85s including setup. |

[Preserved final report/comments/run metadata](trial-004-results.json). OCR v1.13.10 and PR-Agent action pin `a76cb9111b6a944094e874b3d467c4e546946e7b`; observed rolling image `pragent/pr-agent:github_action@sha256:548e894a88071180832b2f4233f734d0acd0db1a879e2fcbaa70bac8b8372ebe`. Both configured with model alias `anthropic/claude-sonnet-5.5`; OCR manifest records that execution alias. No exact dollar cost attributed.

Root rehashed 341 source/config inputs, 283 player files, four logs and eight images after merging: all match final build provenance. The 52 new LFS objects uploaded (approximately 156 MB); public corrected-head overview and representative original-head heavy-rig GLB downloaded and hash-matched. Exact sampled revisions and hashes are retained in final JSON. This does not claim every LFS asset was independently redownloaded.

Full diff availability for PR-Agent is better evidenced than in trials 002/003, but it does not supply OCR's per-file completion manifest. Both found a real portability problem on initial head; final zero findings does not establish overall recall or a tool preference. Raw final logs/artifacts are under ignored `artifacts/reviews/trial-004-final/`.
