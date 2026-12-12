# Chaser enabled: directional light on versus off

2026-12-12, Asia/Karachi. Reviewed HEAD `6153b15c476fb27d96cb9b77f8f46e42f2a611f6`, existing `main` at https://github.com/asadsheikh257/SantaEndless, plus the owner's current material edits and unsaved scene. **No production asset/code change is delivered. The light is restored on.**

The fixed-frame comparison removes **33 draws, 16 SetPass, 271,572 submitted triangles and 370,307 vertices** when the directional light is disabled. This includes removing its shadow/lighting passes; geometry, material flags, ambient setup and curved rendering remain unchanged.

| Same frozen 720×1280 gameplay frame | Directional on | Directional off |
|---|---:|---:|
| Draw calls | 186 | 153 |
| SetPass | 156 | 140 |
| Submitted triangles | 615,809 | 344,237 |
| Submitted vertices | 836,486 | 466,179 |

The active chaser is visible in both images. Same native world, player/chaser pose and camera matrix; the light-enabled A/A control has **0 different pixels**, and on/off changes 41,786/921,600 pixels. No resize, color correction or image postprocessing. Actor/camera/particle freezes are diagnostic only and restored. [On](Evidence/Screenshots/LightOn.png), [off](Evidence/Screenshots/LightOff.png), [native state/counts](Evidence/FROZEN_COMPARISON.json), [pixel control](Evidence/PIXEL_COMPARISON.json).

## Actual running captures

| Capture | Analyzed frames | Median draws | Median SetPass | Median triangles | Editor frame median/p95 ms | Derived Editor FPS | GPU median ms |
|---|---:|---:|---:|---:|---:|---:|---:|
| Run0_LightOn | 55 | 241 | 213 | 639,601 | 22.215/25.073 | 45.0 | 6.429 |
| Run1_LightOff | 55 | 222 | 209 | 379,855 | 20.375/23.409 | 49.1 | 6.076 |
| Run2_LightOn | 55 | 248 | 218 | 628,200 | 22.718/28.701 | 44.0 | 6.352 |
| Run3_LightOff | 55 | 153 | 140 | 339,915 | 19.252/21.871 | 51.9 | 3.068 |

These are ON/OFF/ON/OFF native Profiler windows with advancing game frames and time, original running speed 7, living player and visible chaser throughout each accepted sample. Deep Profiling off; CPU/GPU/Rendering/Memory modules; Stats overlay off equally. Both sides use temporary **cap -1 / vSync 0** to expose relative Editor throughput, then restore the original settings. GPU counter aligned +4 frames; partial first frame excluded. Main/render/GC/memory/vertices and min/median/p95/max/mean remain in [STATS.csv](STATS.csv) and native JSON. [Verified raw captures](Evidence/CAPTURES.json).

**Live Editor measurements are variable.** Sequential samples occupy slightly different route sections, Editor views/profiling add work, and light-off GPU medians span 3.068–6.076 ms. Do not interpret the 44.0–45.0 versus 49.1–51.9 derived FPS ranges as a guaranteed gain or phone FPS. The frozen pair supplies the controlled render-count comparison; it has no meaningful running FPS. These new values use the owner's instancing edits and are not comparable to the previous non-instanced baseline.

The directional light is `3DRunnerGameScene/Directional Light`: realtime, intensity 0.85, Hard shadows. Built-in/Gamma, Fantastic, shadow distance 60, Unity 6000.6.12f1, Direct3D11 Editor / Radeon RX 570. Current user scene is tested directly; it is not reset to the committed scene. Initial snapshot contained **98 instancing-enabled materials**. Six further owner cloud flags were saved at 16:30:27, before the accepted 16:31:34–16:31:40 repeat; final inventory is **104/164**. No material flag is changed by this test.

The existing chaser normally hides after its short presentation. For the requested chaser-on comparison, its presentation timer is temporarily extended equally on both sides; pursuit, movement and collisions continue. Normal running camera distance is used. Original runtime values are restored in finally. No source timer, camera, physics, gameplay speed or asset is edited.

## Validation and preservation

- Four accepted windows, 55 native analyzed frames each, normal equipment state and active/visible chaser. An earlier longer pass reached a native jetpack pickup in its last window; that sample is excluded and the pass is retained under `Evidence/Attempt1` as exploratory evidence.
- Original unsaved scene remains dirty at the same path. Private native before/after scene copies are **byte-identical**. All source bytes except the six additional owner cloud instancing edits match the fresh 1,889-file snapshot. A serialization-only TimeManager rewrite had identical native logical settings and was restored with a current-hash guard. [Final preservation](Evidence/PRESERVATION_FINAL.json).
- Original **29 save values** restored with raw types/bytes verified; original input, resolution, overlay, cap/vSync, time/random, Profiler and user settings/layout files restored. No private saves are committed. Original light is on at 0.85/Hard; Play stopped. [State restoration](Evidence/RESTORATION.json), [raw saves](Evidence/SAVE_RESTORATION_AFTER_RELOAD.json), [light/scene check](Evidence/Final_Scene_Verification.json).
- Console cursor 432 → 436: **zero new errors**, history never cleared. A Play-reload transport retry, the excluded equipment sample and a corrected restoration-helper reflection lookup are recorded; no gameplay/compilation error is counted as passed. [Console](Evidence/Final_Console.json).

Disabling this light visibly changes road/character illumination and removes directional shadows. It is a diagnostic comparison only; no permanent lighting recommendation or change is applied. No Android build/device testing; phone performance remains unverified. No unresolved blocker.

Diagnostic source is under `Tools`, outside release Assets. Native recordings use the existing connected Unity CLI/plugin. Fresh private restore point: `%TEMP%/SantaChaserLightAB_20261212_1617/PrivateRecovery`, ZIP SHA-256 `1613a4e6c8c0ad9f3b3d12a1e2ccbbdb2908a3702b1a0b52bc2f478d8a298df3`.
