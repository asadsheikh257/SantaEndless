# Native Editor motion review

All footage is native 720×1280 Unity output. The six required rear takes are 22 seconds each. Recording uses a fixed capture clock and offline native mixer: it is visual evidence, not achieved hardware FPS. Each output has a distinct contiguous Unity frame ID; identical pixels during static UI do not imply manufactured frames. No interpolation or sequence splicing was used. Actual capture wall duration is reported below.

| Take | Seconds / output FPS | Frames / unique decoded pixels | Capture wall seconds | Review |
|---|---|---|---|---|
| [Run_7_30](Videos/Run_7_30.mp4) | 22.000 / 30 | 660 / 660 | 44.65 | passed within stated sample scope |
| [Run_7_60](Videos/Run_7_60.mp4) | 22.000 / 60 | 1320 / 1320 | 81.91 | passed within stated sample scope |
| [Run_12p5_30](Videos/Run_12p5_30.mp4) | 22.000 / 30 | 660 / 660 | 41.56 | passed within stated sample scope |
| [Run_12p5_60](Videos/Run_12p5_60.mp4) | 22.000 / 60 | 1320 / 1320 | 82.50 | passed within stated sample scope |
| [Run_18_30](Videos/Run_18_30.mp4) | 22.000 / 30 | 660 / 660 | 41.62 | passed within stated sample scope |
| [Run_18_60](Videos/Run_18_60.mp4) | 22.000 / 60 | 1320 / 1320 | 83.89 | passed within stated sample scope |
| [Natural_Acceleration_Chase_60](Videos/Natural_Acceleration_Chase_60.mp4) | 150.000 / 60 | 9000 / 9000 | 635.95 | passed within stated sample scope |
| [After_BootSide_7_60](Videos/After_BootSide_7_60.mp4) | 2.000 / 60 | 120 / 120 | 7.59 | passed within stated sample scope |
| [After_BootSide_12p5_60](Videos/After_BootSide_12p5_60.mp4) | 2.000 / 60 | 120 / 120 | 7.52 | passed within stated sample scope |
| [After_BootSide_18_60](Videos/After_BootSide_18_60.mp4) | 2.000 / 60 | 120 / 120 | 9.29 | passed within stated sample scope |
| [Before_BootSide_18_60](Videos/Before_BootSide_18_60.mp4) | 2.000 / 60 | 120 / 120 | 8.00 | passed within stated sample scope |
| [House7_Contact_60](Videos/House7_Contact_60.mp4) | 91.883 / 60 | 5513 / 5359 | 360.01 | passed within stated sample scope |
| [GiftStreet_1x](Videos/GiftStreet_1x.mp4) | 208.867 / 30 | 6266 / 6160 | 429.27 | passed within stated sample scope |
| [GiftStreet_2x](Videos/GiftStreet_2x.mp4) | 111.133 / 30 | 3334 / 3226 | 244.44 | passed within stated sample scope |
| [LanternLane_1x](Videos/LanternLane_1x.mp4) | 218.267 / 30 | 6548 / 6502 | 449.33 | passed within stated sample scope |
| [LanternLane_2x](Videos/LanternLane_2x.mp4) | 114.333 / 30 | 3430 / 3384 | 251.58 | passed within stated sample scope |
| [Automatic_Funding_Manual_Send_30](Videos/Automatic_Funding_Manual_Send_30.mp4) | 63.800 / 30 | 1914 / 1702 | 131.11 | passed within stated sample scope |

Every file above decodes through its end; exact SHA-256, native/decoded counts, audio signal peak/RMS and native-frame-30 versus decoded-frame-30 colour differences are retained in the adjacent `-encoded.json` and `-review.json`. Lossy YUV420 differences are measured rather than editing Unity colours. The final byte-bound observations are below.

## Run_7_30

Decoded native overview inspected at 0,4,8,12,16,20 seconds. Santa, approved snowy route and HUD render normally; no observed body transparency or duplicate Santa. Per-frame control/state trace and full decoder verification accompany sampled visual review.

Sampled whole-take overview; not a claim that every encoded frame was visually inspected.

Production camera and original obstacle crossings preserved.

## Run_7_60

Decoded native overview inspected at 0,4,8,12,16,20 seconds. Santa, approved snowy route and HUD render normally; no observed body transparency or duplicate Santa. Per-frame control/state trace and full decoder verification accompany sampled visual review.

Sampled whole-take overview; not a claim that every encoded frame was visually inspected.

Production camera and original obstacle crossings preserved.

## Run_12p5_30

Decoded native overview inspected at 0,4,8,12,16,20 seconds. Santa, approved snowy route and HUD render normally; no observed body transparency or duplicate Santa. Per-frame control/state trace and full decoder verification accompany sampled visual review.

Sampled whole-take overview; not a claim that every encoded frame was visually inspected.

The original rear camera can briefly be occluded by close obstacle geometry during traversal (around 8 seconds). Camera and obstacle geometry were preserved as requested.

## Run_12p5_60

Decoded native overview inspected at 0,4,8,12,16,20 seconds. Santa, approved snowy route and HUD render normally; no observed body transparency or duplicate Santa. Per-frame control/state trace and full decoder verification accompany sampled visual review.

Sampled whole-take overview; not a claim that every encoded frame was visually inspected.

The original rear camera can briefly be occluded by close obstacle geometry during traversal (around 8 seconds). Camera and obstacle geometry were preserved as requested.

## Run_18_30

Decoded native overview inspected at 0,4,8,12,16,20 seconds. Santa, approved snowy route and HUD render normally; no observed body transparency or duplicate Santa. Per-frame control/state trace and full decoder verification accompany sampled visual review.

Sampled whole-take overview; not a claim that every encoded frame was visually inspected.

Production camera and original obstacle crossings preserved.

## Run_18_60

Decoded native overview inspected at 0,4,8,12,16,20 seconds. Santa, approved snowy route and HUD render normally; no observed body transparency or duplicate Santa. Per-frame control/state trace and full decoder verification accompany sampled visual review. Denser jump/landing/slide sequence inspected at 2.6–4.6 seconds (4 samples/second), including recovery.

Sampled whole-take overview; not a claim that every encoded frame was visually inspected.

Production camera and original obstacle crossings preserved.

## Natural_Acceleration_Chase_60

Decoded native views at 0,25,50,75,100,125 seconds show ongoing ordinary running, magnet/shield/multiplier contexts, pickups and police reappearance after mistakes. Full 150-second native/decoded frame counts and actual trace confirm uninterrupted run and natural speed increasing to 8.5.

Sparse full-range overview plus native trace; not a 15-minute video or a forced-cap test.

## After_BootSide_7_60

Close actual-road side views reviewed across the two-second take. Full body and both boots remain in frame; arm opposition, swing recovery and distinct run effort are visible. No world geometry was hidden. Supporting-leg drift is quantified separately, including worse outliers.

Temporary diagnostic camera only; not the production gameplay camera or hardware FPS evidence.

## After_BootSide_12p5_60

Close actual-road side views reviewed across the two-second take. Full body and both boots remain in frame; arm opposition, swing recovery and distinct run effort are visible. No world geometry was hidden. Supporting-leg drift is quantified separately, including worse outliers.

Temporary diagnostic camera only; not the production gameplay camera or hardware FPS evidence.

## After_BootSide_18_60

Close actual-road side views reviewed across the two-second take. Full body and both boots remain in frame; arm opposition, swing recovery and distinct run effort are visible. No world geometry was hidden. Supporting-leg drift is quantified separately, including worse outliers.

Temporary diagnostic camera only; not the production gameplay camera or hardware FPS evidence.

## Before_BootSide_18_60

Close actual-road side views reviewed across the two-second take. Full body and both boots remain in frame; arm opposition, swing recovery and distinct run effort are visible. No world geometry was hidden. Supporting-leg drift is quantified separately, including worse outliers.

Temporary diagnostic camera only; not the production gameplay camera or hardware FPS evidence.

## House7_Contact_60

Replacement after the wider smooth withdrawal arc: 91.883-second take viewed across 0–87.5 seconds at 12.5-second intervals and all six returned 5-Hz samples at 19.6–20.8 seconds around the prior failure. The palms, sleeve release and receiver hold remain clear in the reviewed images; production 1x/2x switches and later-home/finale return are visible. All 520 region rows across 52 native focus poses have zero counted intersections. The superseded eight-triangle fold remains documented as a failed take.

Four-home focus starting with six already delivered. Sampled video review, exact geometry samples and separate multi-angle historical captures; no claim of visual inspection of every encoded frame.

## GiftStreet_1x

Final post-withdrawal-fit 208.867-second continuous replacement reviewed again at six trace-indexed poses for every one of ten houses, plus native finale and unlocked-Lantern-Lane panel captures. Palm/cuff/forearm separation, recipient holds, release, reactions and wide departure remain clear at the sampled phases. All 1,300 numerical tour-region rows pass independently.

All ten homes visually sampled after the 0.22 m smooth withdrawal fit; final encoded-byte identity checked separately. Not every encoded frame visually inspected.

## GiftStreet_2x

Final 111.133-second post-withdrawal-fit replacement reviewed at six trace-indexed frames for every one of ten houses and the actual finale image. Teddy, train and bicycle-wrapped handoffs, fingers/cuffs, receiver reactions and departure stay clear in the sampled views. All five production shot roles and all ten lit homes/finale complete in the native trace; all 1,300 sampled numerical region rows have zero intersections.

All ten homes visually sampled at actual production 2x rate; encoded playback remains normal. Not a visual inspection of every encoded frame.

## LanternLane_1x

Final post-withdrawal/road/finale correction replacement reviewed again at six trace-indexed native poses for each of ten houses, and across 211–216 seconds at 1 Hz through the moving finale. Houses 5/6, parcel transfers, fingers/cuffs, release, reactions and departure remain clear at sampled views. Both trees and gift bases remain framed with no new-road atlas gutters. All 1,300 numerical region rows have zero counted intersections.

Continuous 218.267-second final take; all ten homes and the finale motion range visually sampled. No claim of visual review of every encoded frame.

## LanternLane_2x

Final post-withdrawal fit 114.333-second take reviewed at six trace-indexed poses for every house and at 2 Hz over 109.5–113.2 seconds covering final departure, whole tree-pair dolly and actual Home return. Previously obstructed corner visits stay clear. No black atlas gutters or cropped main tree remain in the reviewed Lane finale. All 1,300 numerical tour-region rows have zero counted intersections.

All ten homes sampled at actual production 2x; movie plays at normal encoded speed. Geometry probes and native frame timestamps remain separate; no every-frame visual claim.

## Automatic_Funding_Manual_Send_30

Final 63.8-second post-withdrawal-fit replacement viewed at 0,12.5,25,37.5,50,62.5 seconds. Native gameplay collects eight coins; normal settlement credits six and purchases the second ready gift. Home remains idle with two ready, explicit Send begins the visit, and two deliveries return to the correct snowy Home with zero ready/two lit. The first chocolates reaction and backdrop remain visible.

Continuous near-goal isolated profile; sampled video review. Failure is deliberately requested after 22 seconds; no result coin injection or every-frame visual claim.

## Contact and audio limits

All twenty houses at both rates are inspected using six trace-indexed native frames per house in [ReviewSheets](ReviewSheets/), with full-resolution native handoff captures in [After/Contacts](After/Contacts/). The 44 historical problem poses additionally have four native diagnostic views each. Exact numerical posed-mesh probes are recorded separately in [HANDOFF](HANDOFF.csv); absence of intersections at sampled poses does not prove every unsampled animation frame.

[Audio contact measurements](AUDIO_VERIFICATION.json) correlate the complete source three-knock clip against native mixer PCM, then compare its three measured source onset offsets with the actual visual/contact trace. This is quantitative timing evidence, not an independently heard or independently peak-detected listening pass. Subjective listening remains unverified because audio input was unsupported by the review tool. No claim of listening follows from a nonzero waveform.

The longer optional side-view takes encounter real foreground geometry and remain diagnostic. The extra close two-second BootSide takes give clear full-body support/flight views; no world mesh was hidden. The six rear and gait takes predate the final preview teardown guard and Lane-only finale/UV fit; normal running curves, solver, production camera, physics and instancing are unchanged by those later corrections. Both full Lane tours are replaced after the finale correction.
