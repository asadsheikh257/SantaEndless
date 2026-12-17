# Santa running and motion evidence

The new native assets are `Santa_EasyRun_7.anim`, `Santa_CruiseRun_12p5.anim`, `Santa_FastRun_18.anim` and `SantaAthletic.controller` under `Assets/Runner/Characters/Santa/Athletic`. Native Editor authoring preserves the original Avatar/model and creates original symmetric muscle/body/foot trajectories from the permitted local Running source. Shared FBXs and the shared character controller remain byte-preserved.

Only the ordinary `Rum` / non-magnet child is replaced by the continuous `SantaRunSpeed` blend. State names and other branches remain. Intended settled cadence is approximately 2.5 / 3.4 / 4.2 cycles per second, with stronger lean, arm drive, heel recovery and counter-rotation at higher effort. Actual motion data is retained rather than inferring foot drift from extracted FBX travel.

`SantaAthleticRun` anchors only the short supporting interval in world space, bounds the leg to its reachable arc and releases to free swing. It never translates the gameplay root or stretches a bone. Fitted small sole envelopes use actual dressed boot points. Support clears on pause, disable, action/state exits, equipment and magnet. The existing action timers, jump impulse, gravity, collider dimensions and slide window are unchanged.

## Actual dressed-boot measurements

[Raw gait files and native rear/front/side views](Gait/) use fixed source heel/toe vertex IDs across speeds and versions. [Bake validation](Gait/BakeValidation/) compares against Unity's own skinned silhouette; the transform/scale convention was checked rather than applying an assumed second scale.

[Support metrics](Gait/SUPPORT_METRICS.json) use consecutive 240-Hz diagnostic frames with actual root velocity near the requested speed, grounded ordinary Rum, no transition, root Y 0.03. This is not hardware throughput. The protected solver's full-support centres are .40/.90; the new runs use .33/.83. Both use the same ±.035 inner window and dressed-sole height threshold. Treating the new phase as the old contact phase would incorrectly discard baseline samples.

| Speed 18 inner support | Baseline pairs / median mm/s | New pairs / median mm/s |
|---|---:|---:|
| Left heel | 27 / 711.10 | 22 / 254.19 |
| Left toe | 27 / 449.80 | 22 / 0.00 |
| Right heel | 26 / 251.09 | 16 / 233.84 |
| Right toe | 26 / 394.50 | 16 / 2.41 |

The complete register retains p95 and worst values, including worse outliers: right-toe p95 is 455.59 → 646.08 mm/s and worst 455.83 → 653.87. The broader near-road window also includes touchdown and recovering swing; its high velocities are retained and are not presented as fully planted drift. No blanket “zero skating” claim follows from a stationary toe sample. Final acceptance also depends on the actual video review.

## Required rear-camera takes

| Actual held speed | 30 FPS | 60 FPS |
|---:|---|---|
| 7 | [Run_7_30](Videos/Run_7_30.mp4) | [Run_7_60](Videos/Run_7_60.mp4) |
| 12.5 | [Run_12p5_30](Videos/Run_12p5_30.mp4) | [Run_12p5_60](Videos/Run_12p5_60.mp4) |
| 18 | [Run_18_30](Videos/Run_18_30.mp4) | [Run_18_60](Videos/Run_18_60.mp4) |

Each requested take is 22 uninterrupted seconds at native 720×1280, with both swipes, rapid opposites, jump/landing and slide/recovery. Holding speed is isolated test instrumentation. The accompanying `.csv`, `.json` and `-encoded.json` files record actual speed, Unity frame IDs, raw hashes, native frame counts, elapsed capture throughput, decoded frame counts, audio samples, BT.709 encoding and source/decoded frame comparisons. No frame interpolation or frame multiplication is used.

[Protected 18/60 comparison](Videos/Before_Run_18_60.mp4) is the fresh pre-change recording. [Natural acceleration/chase](Videos/Natural_Acceleration_Chase_60.mp4) is separate from held-speed tests. [Side 7](Videos/After_Side_7_60.mp4), [side 12.5](Videos/After_Side_12p5_60.mp4), [side 18](Videos/After_Side_18_60.mp4) and [protected-controller side 18](Videos/Before_Side_18_60.mp4) use temporary diagnostic cameras and restore the production camera afterward. The diagnostic framing was corrected to follow the player's X so lane changes do not crop the boots. These views do not replace the required approved rear-camera takes.

The longer side inspections still encounter real outer-lane geometry that obscures parts of their view. Additional close [7](Videos/After_BootSide_7_60.mp4), [12.5](Videos/After_BootSide_12p5_60.mp4), [18](Videos/After_BootSide_18_60.mp4) and [protected-controller 18](Videos/Before_BootSide_18_60.mp4) takes show unobstructed straight support/flight cycles on the real road. They move only the temporary inspection camera; no world renderer is hidden. Actual per-frame boot measurements and native front/side/rear stills remain available in Gait.

The six rear takes and close gait comparisons were captured before the final preview-only dependency annotation/Awake guard correction. Normal running curves, cadence, support solver, player dimensions, camera and instancing behavior did not change in that correction. Final regression and the short real-time follow-up use the corrected preview lifecycle. This distinction is retained instead of labelling earlier file bytes as newly recorded after that change.

Final take hashes and explicitly sampled review verdicts are in [the evidence register](EVIDENCE.csv) and [media review](MEDIA_REVIEW.md). Later Gift Street withdrawal, finale and road-UV corrections do not alter the runner subset used by these gait captures/profiles.
