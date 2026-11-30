# Release closure — Linux subscription showcase

User requested only work necessary for release, release update/showcase and push to GitHub. The existing verified gallery is packaged as [showcase-2026-11-29](https://github.com/Jbudone/siphon/releases/tag/showcase-2026-11-29), separate from assault gameplay. [Release briefing](../briefings/2026-11-29-release.md) · [Packaging evidence](../assets/showcase-2026-11-29-release.json) · [Independent review](../reviews/local-2026-11-29-release.md).

No new paid jobs, game integration or engine rebuild. Packaging rechecks all 341 source/config inputs and 283 player files against [build provenance](../assets/showcase-2026-11-29-build.json). Archive contains player, launch notes, provenance and player-file checksums; external SHA256SUMS identifies download. Prior fresh validator/build/rendered smoke/audio evidence remains attached to these exact bytes.

Exact next command `git status --short`, then `gh release view showcase-2026-11-29`. Confirm release assets before resuming any later feature. Tag resolves to `7112701`; GitHub asset digests match and public unauthenticated download passed `sha256sum -c`. No further implementation is needed for this release. ROADMAP owns future priorities; C01/S01 integration and M01 expansion remain unfinished. Preserve accepted movement and weapon tuning. No human retest request.

Startup Unity auth passed. AI uses `env -u UNITY_NO_AUTH_BROKER`; Meshy uses `direnv exec .`. No jobs in flight. User-modified `.envrc` and untracked `.vscode/` remain untouched; never stage them. Release outputs are under ignored `artifacts/releases/showcase-2026-11-29/`.
