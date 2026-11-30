# Subscription showcase checks — 2026-11-29

Opt-in scene `Assets/Siphon/Scenes/SubscriptionShowcase.unity`; isolated player destination `Builds/SubscriptionShowcase/Siphon.x86_64`. Default scenes, accepted rifle/movement, combat sources, save paths and EditorBuildSettings are unchanged. This scene has no gameplay controller, war director, collision or persistence components.

Four static Meshy candidates (generator, locker, heavy, scout), three Unity AI PBR studies (basalt, snow, industrial deck), and six Unity AI sound buttons. Press 1–7 or use exhibit buttons to focus, A/D to orbit, O for overview, Escape to quit. Sound buttons play one sample at a time at source volume 0.2; Stop interrupts playback. No automatic playback on ordinary launch. The jet audition is one-shot; no seamless-loop claim. No normalized-mix claim: raw sample loudness varies. Root QA flagged grapple lead-in ~0.076s and jet trailing silence ~0.019s.

## Reproduction

Run Unity operations sequentially with the editor closed. Builder/validator log the actual project path and require Siphon's pinned product GUID (Editor API `af630b67-3870-f4ad-9ac7-c4a52eefa7cc`; serialized `76b036fa0783da4fa97c4c5ae2fe7acc`) plus the accepted MovementPlayground scene and PulseRifle prefab GUIDs before mutation. This permits clones at other paths while rejecting unrelated projects; engine commands still use the explicit project path. No MCP mutation.

```sh
/home/jbud/Unity/Hub/Editor/6000.6.0f1/Editor/Unity -batchmode -nographics -projectPath /home/jbud/jdrive/jstuff/work/personal/siphon -executeMethod Siphon.Editor.SubscriptionShowcaseValidation.Run -logFile /tmp/siphon-showcase-validation.log
/home/jbud/Unity/Hub/Editor/6000.6.0f1/Editor/Unity -batchmode -nographics -projectPath /home/jbud/jdrive/jstuff/work/personal/siphon -executeMethod Siphon.Editor.SubscriptionShowcaseBuilder.BuildLinux -quit -logFile /tmp/siphon-showcase-build.log
```

The validator uses the committed [historical baseline fixture](showcase-baseline-2026-11-29.sha256), copied byte-for-byte from the original pre-addition 194-file manifest (SHA-256 `82e14d117acab283a615858a5831b1a002750e8fc8e8211bc7730dc535a4b5f7`). It checks all baseline bytes before rebuilding, then rebuilds only showcase scene/prefabs/materials and checks again. It no longer requires ignored artifacts on a fresh checkout. Blank lines are ignored; missing, empty, malformed, duplicate, unsafe-path and non-194-entry fixtures fail before regeneration with explicit errors.

Keep this dated fixture immutable as historical evidence. If an intentional accepted-baseline change occurs, add a separately dated fixture and explicitly review/update the validator's fixture/count and documentation; do not regenerate this fixture from the current tree to hide a mismatch. The current commands run from the repository root. Substitute the clone's absolute path for `-projectPath` when reproducing elsewhere.

## Verification

Hosted review portability fixes were followed by fresh sequential engine preflight, production-source validation, Linux build and rendered smoke (all exit 0). The temporary preflight harness accepted the actual identity and blank-line fixture, rejected wrong product/asset GUIDs and empty/malformed/traversal/missing fixtures, and verified all 194 baseline hashes. Its source/log hashes and exact commands are recorded in the provenance JSON; it was removed before the final validator/build. No separate clone was launched. The source manifest now covers all 341 files under Assets/Packages/ProjectSettings, including six top-level Assets inputs omitted from the prior 335-file manifest. Regeneration changed showcase scene object IDs; accepted baseline hashes remained unchanged. Eight fresh player screenshots were inspected together; known candidate visual limits persist.

- Startup Unity auth/Cloud check passed. Explicit engine project identity passed.
- Validator exit 0: seven serialized exhibits, six nonempty readable PCM clips, finite signal, source volume/listener, persistent prefab references, no visual colliders, URP material/map references and shader errors, linear data maps and normal-map import types, packed alpha retained, all 194 baseline file bytes unchanged.
- All seven packed textures checked pixel-for-pixel: red equals source metallic. Alpha equals `255 - roughness` for Meshy; alpha equals supplied smoothness for Unity AI. Base color imports sRGB; other PNGs linear. Normal maps use Unity's normal-map importer. Height maps are retained but not assigned to parallax/displacement.
- Model bounds in metres: generator (3.00, 1.83, 1.80); locker (1.92, 2.00, 1.19); heavy (0.79, 1.90, 0.62); scout (0.72, 1.80, 0.58). These are presentation fits, not collider or gameplay dimensions.
- LFS attributes cover showcase FBX/PNG/WAV and staged motion-trial GLB files. Unity generated matching metadata.

An initial compile failed on the removed Unity 6.6 `AudioImporter.preloadAudioData` property; moved to per-platform sample settings. The corrected validator passed. Actual-build review then caught rear-facing characters/locker, oversized labels and harsh lighting; presentation-only corrections were rebuilt and rechecked. Focused views now hide world labels. Final source is frozen for independent review.

## Limits

No team-color masks, humanoid rig, animation, LODs, collision budget, gameplay replacement, network behavior or performance acceptance. Root's external rig/motion trials are staged separately and are not used by this static gallery. Actual views show generator/locker triangulation and dents, strong snow highlights and provisional material tiling. These remain cleanup limits; the gallery does not accept them as finished art. Generated markings and small surface artifacts also need artistic review. Provider geometry previews alone did not meet the disc-launcher silhouette; rejected launchers are not imported here. See [Meshy production evidence](MESHY-2026-11-29.md) for prompts, paid IDs, costs and hashes; root owns Unity AI generation provenance.

## Final player and evidence

Final validator **exit 0**, isolated Linux build **exit 0**, rendered smoke **exit 0** in 21.87 seconds with `SHOWCASE SMOKE PASS`. Engine 6000.6.0f1, Xvfb 1440×900 and llvmpipe (LLVM 23.1.3). All seven focus views and overview were captured from the player and inspected; no pink or missing materials. Six source auditions reported nonzero clip samples and `isPlaying`. This software-rendered smoke is not a performance benchmark. It exercises the presentation methods; physical keyboard/button input was not separately automated.

The first OS monitor attempt captured silence despite source playback. FMOD's ALSA stream did not follow the `PULSE_SINK` hint. In the final run, only the player process's stream was moved with `pactl move-sink-input` to a temporary `siphon_showcase` null sink; captured monitor output had peak **0.1215515** and RMS **0.00533814**. This proves an output signal during the six-clip audition sequence, not a subjective listening judgment or normalized mix. The temporary sink was unloaded and default audio devices were untouched. Capture: ignored `artifacts/showcase/player-audio.wav`.

Exact command inside the capture wrapper (no batchmode, nographics or noaudio player flags):

```sh
LIBGL_ALWAYS_SOFTWARE=1 xvfb-run -a -s '-screen 0 1440x900x24' Builds/SubscriptionShowcase/Siphon.x86_64 -force-glcore -screen-width 1440 -screen-height 900 -screen-fullscreen 0 --showcase-smoke --showcase-capture /home/jbud/jdrive/jstuff/work/personal/siphon/docs/briefings/images/2026-11-29-showcase/player -logFile /tmp/siphon-showcase-smoke.log
```

[Full build/source/log/screenshot provenance](showcase-2026-11-29-build.json) identifies base `d9032b31e53201336ea85e9d87e2c18b97c4cfdb` plus the exact uncommitted portability source/scene bytes. All 341 source/asset/package/settings inputs matched the captured manifest after building. All 194 original baseline files still matched their pre-addition hashes. No baseline movement/playtest was rerun because there was no source or asset change there.

- Source manifest SHA-256: `21bf6f9ae36f2b167b2a6382dc5f9e39094395ffece70af155d083c5ac8da92c`.
- Complete player-tree manifest SHA-256: `1b4733d18605f84ac33838e830e891883095c79fd56f5107e3aacfb29a266d78` (283 files, 478633153 bytes).
- Executable SHA-256: `de3009bc2c3a8a7c25f347c0c0a098a1c49dbbb6ee6ec100562e61fb50cae261`. This Unity executable alone does not identify managed code/data; use the complete tree manifest.
- Exact logs copied to ignored `artifacts/showcase/{validation,build,smoke}.log`; hashes are in build provenance. `git diff --cached --check -- '*.cs' '*.md' '*.json' '*.sha256' .gitattributes` passed. Full checks report Unity-generated YAML/meta trailing spaces; those bytes are retained, including scene `m_Name`, to preserve exact build inputs.

[Overview](../briefings/images/2026-11-29-showcase/player-overview.png) · [Generator](../briefings/images/2026-11-29-showcase/player-1.png) · [Locker](../briefings/images/2026-11-29-showcase/player-2.png) · [Heavy](../briefings/images/2026-11-29-showcase/player-3.png) · [Scout](../briefings/images/2026-11-29-showcase/player-4.png) · [Basalt](../briefings/images/2026-11-29-showcase/player-5.png) · [Snow](../briefings/images/2026-11-29-showcase/player-6.png) · [Deck](../briefings/images/2026-11-29-showcase/player-7.png).

The integration made no paid requests; production jobs are in the Meshy and root-owned Unity AI records. Next action: separate fresh source/evidence review, then integration/commit by the orchestrator. No human playtest is requested for accepted baseline movement.
