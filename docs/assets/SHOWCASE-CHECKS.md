# Subscription showcase checks — 2026-11-29

Opt-in scene `Assets/Siphon/Scenes/SubscriptionShowcase.unity`; isolated player destination `Builds/SubscriptionShowcase/Siphon.x86_64`. Default scenes, accepted rifle/movement, combat sources, save paths and EditorBuildSettings are unchanged. This scene has no gameplay controller, war director, collision or persistence components.

Four static Meshy candidates (generator, locker, heavy, scout), three Unity AI PBR studies (basalt, snow, industrial deck), and six Unity AI sound buttons. Press 1–7 or use exhibit buttons to focus, A/D to orbit, O for overview, Escape to quit. Sound buttons play one sample at a time at source volume 0.2; Stop interrupts playback. No automatic playback on ordinary launch. The jet audition is one-shot; no seamless-loop claim. No normalized-mix claim: raw sample loudness varies. Root QA flagged grapple lead-in ~0.076s and jet trailing silence ~0.019s.

## Reproduction

Run Unity operations sequentially with the editor closed. Both builder/validator reject any `Application.dataPath` except this repository's `Assets`; engine commands use the explicit project path. No MCP mutation.

```sh
/home/jbud/Unity/Hub/Editor/6000.6.0f1/Editor/Unity -batchmode -nographics -projectPath /home/jbud/jdrive/jstuff/work/personal/siphon -executeMethod Siphon.Editor.SubscriptionShowcaseValidation.Run -logFile /tmp/siphon-showcase-validation.log
/home/jbud/Unity/Hub/Editor/6000.6.0f1/Editor/Unity -batchmode -nographics -projectPath /home/jbud/jdrive/jstuff/work/personal/siphon -executeMethod Siphon.Editor.SubscriptionShowcaseBuilder.BuildLinux -quit -logFile /tmp/siphon-showcase-build.log
```

The validator rebuilds only this scene/prefabs/materials and checks against `artifacts/showcase/baseline.sha256`, the 194-file SHA-256 manifest captured before additions from all existing `Assets/Siphon` and `ProjectSettings` files. Preserve that ignored evidence for this run. For a later run, snapshot the existing baseline before regeneration, excluding showcase-owned files; this checks regeneration isolation rather than proving historical baseline identity by itself.

## Verification

- Startup Unity auth/Cloud check passed. Explicit engine project identity passed.
- Validator exit 0: seven serialized exhibits, six nonempty readable PCM clips, finite signal, source volume/listener, persistent prefab references, no visual colliders, URP material/map references and shader errors, linear data maps and normal-map import types, packed alpha retained, all 194 baseline file bytes unchanged.
- All seven packed textures checked pixel-for-pixel: red equals source metallic. Alpha equals `255 - roughness` for Meshy; alpha equals supplied smoothness for Unity AI. Base color imports sRGB; other PNGs linear. Normal maps use Unity's normal-map importer. Height maps are retained but not assigned to parallax/displacement.
- Model bounds in metres: generator (3.00, 1.83, 1.80); locker (1.92, 2.00, 1.19); heavy (0.79, 1.90, 0.62); scout (0.72, 1.80, 0.58). These are presentation fits, not collider or gameplay dimensions.
- LFS attributes cover showcase FBX/PNG/WAV and staged motion-trial GLB files. Unity generated matching metadata.

An initial compile failed on the removed Unity 6.6 `AudioImporter.preloadAudioData` property; moved to per-platform sample settings. The corrected validator passed. Actual-build review then caught rear-facing characters/locker, oversized labels and harsh lighting; presentation-only corrections were rebuilt and rechecked. Focused views now hide world labels. Final source is frozen for independent review.

## Limits

No team-color masks, humanoid rig, animation, LODs, collision budget, gameplay replacement, network behavior or performance acceptance. Root's external rig/motion trials are staged separately and are not used by this static gallery. Actual views show generator/locker triangulation and dents, strong snow highlights and provisional material tiling. These remain cleanup limits; the gallery does not accept them as finished art. Generated markings and small surface artifacts also need artistic review. Provider geometry previews alone did not meet the disc-launcher silhouette; rejected launchers are not imported here. See [Meshy production evidence](MESHY-2026-11-29.md) for prompts, paid IDs, costs and hashes; root owns Unity AI generation provenance.

## Final player and evidence

Final validator **exit 0**, isolated Linux build **exit 0**, rendered smoke **exit 0** in 23.31 seconds with `SHOWCASE SMOKE PASS`. Engine 6000.6.0f1, Xvfb 1440×900 and llvmpipe (LLVM 23.1.3). All seven focus views and overview were captured from the player and inspected; no pink or missing materials. Six source auditions reported nonzero clip samples and `isPlaying`. This software-rendered smoke is not a performance benchmark. It exercises the presentation methods; physical keyboard/button input was not separately automated.

The first OS monitor attempt captured silence despite source playback. FMOD's ALSA stream did not follow the `PULSE_SINK` hint. In the final run, only the player process's stream was moved with `pactl move-sink-input` to a temporary `siphon_showcase` null sink; captured monitor output had peak **0.1215515** and RMS **0.00521227**. This proves an output signal during the six-clip audition sequence, not a subjective listening judgment or normalized mix. The temporary sink was unloaded and default audio devices were untouched. Capture: ignored `artifacts/showcase/player-audio.wav`.

Exact command inside the capture wrapper (no batchmode, nographics or noaudio player flags):

```sh
LIBGL_ALWAYS_SOFTWARE=1 xvfb-run -a -s '-screen 0 1440x900x24' Builds/SubscriptionShowcase/Siphon.x86_64 -force-glcore -screen-width 1440 -screen-height 900 -screen-fullscreen 0 --showcase-smoke --showcase-capture /home/jbud/jdrive/jstuff/work/personal/siphon/docs/briefings/images/2026-11-29-showcase/player -logFile /tmp/siphon-showcase-smoke.log
```

[Full build/source/log/screenshot provenance](showcase-2026-11-29-build.json) identifies base `10b73c19b9db3a6bc1da589a5bbb64ea1cb443c7` plus the exact uncommitted source/asset bytes. All 335 source/asset/package/settings inputs matched the captured manifest after building. All 194 original baseline files still matched their pre-addition hashes. No baseline movement/playtest was rerun because there was no source or asset change there.

- Source manifest SHA-256: `08ae69b7c5e3490025458435900ceca5c4675ebe031ed1aabf78c6bd234f3f7c`.
- Complete player-tree manifest SHA-256: `1ecd3efbaf18933a4a591e2317fe16cabf6ecefbb4ebe6920fb5b182a9a81fbc` (283 files, 478633144 bytes).
- Executable SHA-256: `de3009bc2c3a8a7c25f347c0c0a098a1c49dbbb6ee6ec100562e61fb50cae261`. This Unity executable alone does not identify managed code/data; use the complete tree manifest.
- Exact logs copied to ignored `artifacts/showcase/{validation,build,smoke}.log`; hashes are in build provenance. `git diff --check` passed.

[Overview](../briefings/images/2026-11-29-showcase/player-overview.png) · [Generator](../briefings/images/2026-11-29-showcase/player-1.png) · [Locker](../briefings/images/2026-11-29-showcase/player-2.png) · [Heavy](../briefings/images/2026-11-29-showcase/player-3.png) · [Scout](../briefings/images/2026-11-29-showcase/player-4.png) · [Basalt](../briefings/images/2026-11-29-showcase/player-5.png) · [Snow](../briefings/images/2026-11-29-showcase/player-6.png) · [Deck](../briefings/images/2026-11-29-showcase/player-7.png).

The integration made no paid requests; production jobs are in the Meshy and root-owned Unity AI records. Next action: separate fresh source/evidence review, then integration/commit by the orchestrator. No human playtest is requested for accepted baseline movement.
