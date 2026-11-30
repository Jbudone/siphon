# Subscription asset study — 2026-11-29

A separate Linux showcase now presents four Meshy models, three Unity AI materials and six sound auditions. Heavy-soldier rig and idle/run/jet trials are preserved separately. This slice prioritizes the user's subscription evaluation request; the larger-map experiment remains unfinished.

![Actual Linux showcase overview](images/2026-11-29-showcase/player-overview.png)

Run local `Builds/SubscriptionShowcase/Siphon.x86_64`. Keys 1–7 focus an exhibit, A/D orbit, O overview, Escape quits. Sound buttons play one clip at a time at 20% source volume. The assault scenes, accepted movement, weapon balance and saves are unchanged. The verified gallery is now available as a [Linux prerelease](2026-11-29-release.md).

## Credits and results

| Provider | Confirmed spend | Useful output and limits |
| --- | --- | --- |
| Meshy 7.1 | 220 credits; 22.45% of the 980 expiring credits observed at start. Total pool 2250→2030, monthly 760 / permanent 1270 remain. Full allocation quota is not exposed. | Nine geometry previews, four texture refinements. Generator, locker, heavy and scout imported as static candidates. Three launchers missed disc identity; barrier and relay rejected. |
| Unity AI | 226/1000 credits (22.6%); 774 remain. | Three five-map PBR sets, six WAVs, 52-bone heavy rig, three 4s motions. All downloaded and inspected. No paid jobs in flight. |

PATINA's CLI summaries multiply each material's 16-credit cost across its five maps and report 80; account balances debit 16 per set. The ledger preserves both observations. Final quota usage uses account balance change. [Meshy jobs/prompts/hashes](../assets/MESHY-2026-11-29.md) · [Unity production, balance and motion checks](../assets/UNITY-AI-2026-11-29.md). No purchases or overages enabled.

## What the study shows

The subscriptions produced inspectable geometry, materials, sound and skinned motion, but these are candidates. Model closeups expose dents/triangulation and inconsistent surface quality; snow highlights and repeating patterns need artistic review. Soldiers need team masks, LODs and gameplay integration. No launcher candidate met the requested silhouette.

![Heavy soldier in the actual showcase build; static gallery model](images/2026-11-29-showcase/player-3.png)

Sounds have no measured clipping or format mismatch. Grapple onset is 76ms late; the jet sample has 19ms trailing silence. Loudness varies; the study is not a finished spatial weapon mix. Separate motion previews show a promising rig and jet pose, while idle endpoint drift and run foot slide/root travel require cleanup. The motion originals are not driving this static gallery.

## Verification

[Exact fresh commands, results and limitations](../assets/SHOWCASE-CHECKS.md) · [Actual-build provenance](../assets/showcase-2026-11-29-build.json).

The final provenance records 341 source/config files, including six top-level Unity inputs omitted from the first manifest. Import/scene validation checks seven exhibits, six readable PCM clips, persistent references, URP shaders, linear data maps and packed metallic/smoothness. Rendered smoke captures all eight views and exercises auditions. 194 existing source/assets/settings files remained byte-identical. Xvfb/llvmpipe verifies rendering, not target-hardware performance. Screenshots above are actual standalone-build captures; linked motion pose sheets are generator previews and labeled accordingly.

[Fresh independent source review](../reviews/local-2026-11-29.md) found no actionable issues and independently verified hashes, packing, accounting and audio. [Hosted reviews](../reviews/trial-004.md) caught two fresh-checkout failures: a personal absolute-path guard and an ignored baseline dependency. A fresh worker replaced those with project/asset identity checks and a committed baseline fixture, then passed wrong-identity/malformed-input checks and a new validator/build/rendered smoke. [A separate fresh review of the fix](../reviews/local-2026-11-29-portability.md) found no actionable issues. Both final hosted reviews passed: PR-Agent marked its findings resolved, OCR completed 4/4 selected items with zero findings. [PR #4](https://github.com/Jbudone/siphon/pull/4) merged as `7186d56`; verified source `11be214`. Root rehashed all 341 source/config inputs, 283 build files, four logs and eight screenshots after integration; all match provenance. No required human retest of accepted movement.

Next: choose one structure or character candidate for a game integration slice, correcting its concrete defects; retain M01 terrain work as the next map task. No more generation is needed to inspect this batch.
