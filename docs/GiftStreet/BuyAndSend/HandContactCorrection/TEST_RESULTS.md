# Unity verification

[Implementation](IMPLEMENTATION_REPORT.md) · [Playback](Videos/README.md) · [Matched views](BEFORE_AFTER/README.md) · [Measurements](Tools/README.md) · [Checksums](SHA256SUMS.txt)

## Rendered tests

Unity 6000.6.12f1 on Windows, connected local Editor, production private stages and real Input System touch events on the existing Home and street controls. Each full run lit the ten houses in order, played the finale and returned to Home. Both speeds covered eight resident models and all six gifts including the bicycle at both final doors. The 60 FPS tests repeat the three critical visits.

| Live case | Visits | Visit frames | Required hand samples | Four palms during shared interval | Evidence |
|---|---:|---:|---:|---:|---|
| Gift Street 1× | 10 | 5,707 | 10,366 | 150/150 | [Trace](Traces/First.json) · [Film](Videos/GiftStreet30.mp4) |
| Gift Street 2× | 10 | 2,854 | 5,191 | 78/78 | [Trace](Traces/Other.json) · [Clock](Checks/G2-30-visit.csv) |
| Lantern Lane 1× | 10 | 6,079 | 11,109 | 150/150 | [Trace](Traces/Other.json) · [Clock](Checks/L1-30-visit.csv) |
| Lantern Lane 2× | 10 | 3,040 | 5,565 | 78/78 | [Trace](Traces/Second.json) · [Film](Videos/LanternLane30.mp4) |
| Chens, Riveras and House 7 · 60 FPS | 3 | 3,276 | 5,903 | 80/80 | [Trace](Traces/Focus.json) · [3–4](Videos/Chens-Riveras60.mp4) · [7](Videos/House7-switch60.mp4) |
| **Total** | **43** | **20,956** | **38,134** | **536/536** | [Per visit](DOOR_SUMMARY.csv) |

[HAND_CONTACT.csv](HAND_CONTACT.csv) contains all 83,824 hand observations including free hands. [FRAME_ANALYSIS.csv](FRAME_ANALYSIS.csv) groups them by frame. The film counts include finale frames during which the characters and parcel are inactive. The totals here count frames with a delivery in progress.

* **Continuous support** — no sampled unsupported frame and no missed required hand. Both receiving hands qualified by 6.05 s in all captures, slightly ahead of the 6.12 s deadline. Both donor palms had left the support band between 6.69 and 6.75 s. The calibrated holding interval therefore overlaps.
* **Contact** — across required samples the closest non-thumb underside distance was 1.148–1.356 mm. The palm-only reading was 1.248–1.759 mm. At least six qualifying skin vertices per hand were in the contact band. The maximum projected finger distance for the nearest non-thumb finger was 1.710 mm. Maximum consecutive grip drift was 0.013 mm. Loaded reach stayed below 0.876 of available length.
* **Penetration** — zero flagged frames across the seven recorded crossing tests, including hand or forearm vs parcel, own central torso, opposite hand/forearm, other actor, sack and torso vs gift. No visible recurrence of the suspended box, forearm poke-through or hanging wrist was found in the reviewed production and diagnostic views.
* **Elbows and wrists** — the separate [exact-time probe](Checks/ExactTimeProbe.csv) at 5.45 s found 64.32–83.89° receiver bends. At 6.854 s Santa's elbows remained bent 52.84–58.26° and his forearm-to-middle-knuckle direction was at most 41.60°. The 60 strike observations at 0.68, 0.89 and 1.12 s were within 0.05 mm of the existing knock marker. This measures strike calibration, not contact pressure against the door.
* **Outliers** — the largest local wrist rotation step was 28.17° in a 30 FPS, 2× frame at Lantern Lane 6, t = −0.106215. The largest nearby release step there was 23.21°. They occur in the swift free-hand turn and withdrawal. Reviewed the decoded sequence around 55.60 and 59.13 s. The hand rotates through intermediate poses while the other hand or the receiver carries the weight. No parcel jump or loss of support was visible. Double speed has coarser pose spacing.

## Critical visits and visual review

* **The Chens** — the resident in blue approaches the toy car from the far edge, both palms arrive together, and Santa retracts without the fingertips intersecting. [Front/side/under](Videos/Chens-Riveras60-3-hands.mp4) · [Comparison](BEFORE_AFTER/House3.jpg)
* **The Riveras** — at 7.408034 s the receiving palm gaps were 1.569 mm on each side. Santa's hands were clear with 36.58° and 39.41° elbow bends, replacing the raised free elbow seen in the original clip. The revised wave stays beside the face in the reviewed shot. [Slow inspection](Videos/Chens-Riveras60-4-hands-half.mp4) · [Comparison](BEFORE_AFTER/House4.jpg)
* **House 7** — the live speed tap took effect at 6.304138 s under shared load. The receiver's hands stayed on the teddy through release and retreat. Checked the frame sequence bracketing 6.854 s as well as the exact stepped sample. The festive state advanced on the first post-7.98 s sample at 8.004137 s. [Timeline](Checks/G1-60-7-visit.csv) · [Slow inspection](Videos/House7-switch60-7-hands-half.mp4) · [Comparison](BEFORE_AFTER/House7.jpg)
* **All doors** — inspected the decoded production sheets and specific full-rate and half-speed windows, with continuous per-frame mesh scans. The normal camera can hide the far glove and a high parcel can occlude a resident's chin. The three paired angles are especially useful there. The retained 30 FPS films cover the two ten-door tours listed above. The other two speed/route combinations have frame tables, event traces and selected stills. No claim of manual visual inspection of every video frame.

## Progress, isolation and scope

[Native touch regression](Traces/Guards.json) exercised no automatic departure, a confirmed Buy & Send purchase using 30 saved coins plus 70 balance coins, a 130 → 60 balance, exactly one delivery update from 1 to 2, no early reward, a separate free dispatch from a prepaid queue and Skip finishing only the funded gifts with the 500 balance unchanged. [Edit Mode checks](Checks/EditMode.json) passed 553 accounting, recovery, conservation and timing assertions plus 206 two-street migration, crash-boundary, protection, lease and receipt assertions. Both stage bindings passed. The economy, 50/50 implementation, runner and chaser paths were untouched. No new runner gameplay or service tests are claimed.

[Console](Checks/Console.json) records the resolved draft compiler messages. Both final Editor samples had zero console errors, no compilation failure and one warning. Unity logged an Account API accessibility timeout. All final pipeline test entries returned without diagnostics.

[Preservation](Preservation.json) verifies a 1,119-file private backup and a comparison of 2,791 original file hashes. The three GDK temporary paths are removed automatically when leaving Play. The test used isolated progress. [All 39 original game keys](ProgressRestoration.json) were restored with no raw key, type or value differences. The initial idle Home Play session ended. The underlying saved LoadingScene was left clean in Edit Mode with the original Game view, audio mute and auto-tick off. No owner profile data, source packs or character geometry were staged.

No build or device measurement. The capture clock is deterministic and readback costs affect wall time. None of the 30/60 FPS labels promise real-time performance. The practical limits of the geometry checks and the original House 4 evidence are recorded in the [method](Tools/README.md) and [comparison notes](BEFORE_AFTER/README.md).
