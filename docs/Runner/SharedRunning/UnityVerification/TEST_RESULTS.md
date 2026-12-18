# Native verification report

Unity 6000.6.12f1, connected Windows Editor, production GameScene and existing character catalog. All mutable test-game progress is isolated from the owner's profile. The ordinary footage uses the saved gameplay camera; close diagnostic measurements use temporary inspection cameras.

## Motion and contact

| Player catalog index | Minimum sampled sole across 7, 12.5 and 18 (mm) | Inverted foot frames | First visible turn yaw | End yaw |
| --- | ---: | ---: | ---: | ---: |
| 0 Santa | 5.00 | 0 | −99.70° | −4.96° |
| 1 | 4.29 | 0 | −99.73° | −3.67° |
| 2 | 3.99 | 0 | −99.73° | −3.67° |
| 3 | 4.87 | 0 | −99.91° | −4.34° |
| 4 | 4.25 | 0 | −99.73° | −3.67° |
| 5 | 3.20 | 0 | −99.89° | −4.41° |
| 6 | 4.32 | 0 | −99.73° | −3.67° |
| 7 | 5.00 | 0 | −99.91° | −4.34° |

24 native speed samples, 120 gameplay frames per player and speed at the fixed 120 Hz inspection clock, with both shoes sampled against the physical road surface. The source-only matched Santa comparison and final comparison use the same actual Unity camera offsets and physical speeds. The short mesh-sampling runs deliberately suspend pickup/obstacle triggers and ageless checks for pose diagnosis. Real collision/interaction tests and the continuous gameplay recordings exercise those production paths separately.

Santa's source-only matched speed 18 readings showed 35 left and 26 right inverted shoe frames and the right sole reaching −60.6 mm. Final readings are zero inversions and +5.0 mm on both. The median broad near-road heel movement decreased from 14.59 / 11.36 units/s to 2.80 / 2.01 units/s at speed 18. Adjacent near-level sole pairs (sole within 12 mm and anatomical up-dot above 0.90) have final medians of 0.97 / 1.16 units/s. Heel strike, toe-off and the short stylized high-speed stance retain measurable residual motion.

- [Actual matched before/after](BeforeAfter/)
- [Full per-frame native skin and stride measurements](Gait/)
- [All eight rendered entry poses](VisualReview/Roster-Entry.jpg)
- [All eight at speed 18 from the side](VisualReview/Roster-18-Side.jpg) and [front](VisualReview/Roster-18-Front.jpg)
- [Normal jump and full-flip clips on every player](Jumps/)

The initial ready-pose inspection measured a forward-facing bind-pose frame because Unity culled the hidden Animator evaluation. The later user review identified ordinary strides during the end of the turn while the ground remained static. The final 1–30 frame turn segment passes all eight native entry tests in 1.017 game seconds. Both shoes initially clear the actual surface by approximately 4.6–5.0 mm. Measured heel displacement during the anchored sideways hold was at most 3.1 mm. The last stationary pose faces within five degrees of the road, and the first physical forward movement occurred on the next Unity frame for all eight players (0.116667 units at speed 7). Player position and score remained fixed during the turn. The chaser and run receipt began at actual Running. Attempted start/jump/lane input during intro did not move the controller. [Final launch trace](Traces/IntroOnlyRoster.json).

Across the 24 final native normal/flip/normal sequences (three per player), physical peak height was 1.566668 units. Every flip included an inverted torso pose and reached Rum after actual grounding. The corrected complete traces include the grounded blend that the earlier airborne-only measurement missed. The smallest measured whole-character surface clearance was 2.24 mm airborne and 1.97 mm during the grounded transitions. All first-touchdown surfaces were within 9.43 mm of the physical ground. [Touchdown and recovered frames](Jumps/) and [the reproduced earlier penetration](Diagnostics/LandingBefore/).

The source avatar and equipment/controller ownership were checked natively against the protected previous prefab bytes. All eight contain the same number of compared serialized properties after adding the calibration exclusion. The normalized semantic differences are zero. Internal pointer IDs in the separate temporary comparison imports are expected to differ. [Native prefab preservation](PrefabPreservation.json).

## Native functional tests

The detailed traces record the input, state, actual collisions, authority and completed render frames. For a few Editor-focus failures the previously visible Button's installed callback was invoked after synthetic touch and mouse delivered no callback; the harness logs that distinction. Real touch entry and selection were observed across the roster, and actual gameplay key input, collision triggers and state changes were verified.

- [Initial suite and diagnosed failures](Diagnostics/InitialSuiteResults.json)
- [Final retests](FinalRetestResults.json)
- [Actual power and gear checks](Traces/)

### Functional regression results

| Area | Observed final result | Evidence |
| --- | --- | --- |
| Actual Home Play entry, existing catalog | All eight selected and launched through the production route. Sideways hold, forward turn and movement onset verified. | [Roster entry](VisualReview/Roster-Entry.jpg), [entry test](Traces/IntroOnlyRoster.json) |
| Paused intro, Settings, actual failed destination, restored source owners | Passed. Source player, attributes, game, pattern, item, building, camera, officer and input owner restored by identity. Collision gate stayed closed, then real feedback dismissal and Resume started one receipt and the chaser. Home cancellation and fresh Play were also checked. | [Reproduction](Diagnostics/IntroCollisionGate-Before.json), [final retest](Traces/IntroRecovery.json), [final outcome](IntroRecoveryRetest.json) |
| All five route configurations | Actual intro gate and subsequent movement, score, receipt and expected officer behavior passed on Infinity, NoEnemy and Levels1/2/3. These are route entry and movement smokes. | [Routes](Routes/IntroSmokes.json), [final route retest](RoutesFinalRetest.json) |
| 500 distance targets | Every exact boundary and the preceding 0.01-unit value tested. Repeated ticks did not duplicate a level. All completed still enabled ordinary Endless; final tile replay remained available. | [500 boundary rows](Levels/Boundaries.csv), [trace](Traces/Boundaries.json) |
| Actual Level 1 traversal | At fixed speed 12.5 and 18 the four final videos passed 300 m naturally, continued to approximately 375/540 m and displayed LEVEL 1 PASSED in the real HUD while the same world remained active. | [Primary recordings](VIDEO_INDEX.md) |
| Ordinary jump, flip, normal jump | All eight, three complete motion sequences per character, grounded landing and return to Rum. | [Final jump suite](Traces/FinalJumps.json), [actual decoded flip frames](VideoReview/) |
| Flip pause/resume, quick-ground into slide, lanes, double-jump interrupt, magnet during flip and eligibility after expiry | Passed through actual keyboard events and real pooled pickup triggers; unrelated obstacle protection was used for isolated edge cases. A real obstacle then caused failure and an actual revive retained the same player/run receipt. | [Final action edges](Traces/ActionEdges.json) |
| Magnet, shield, multiplier, double jump and slide, board consumption | Actual pickup collision, independent timers, real board debit and impact exit. | [Buffs](Traces/Buffs.json), [full recorded sequence](Videos/Power_Buffs_Board_60.mp4) |
| Rocket and special/jetpack entry, flight and dismount | Actual mount pauses, full timers and ground recovery tested; compatible magnet and normal speed restoration checked. | [Rocket](Traces/Rocket.json), [special](Traces/Special.json), [recordings](VIDEO_INDEX.md) |
| Every playable character's gear | All eight exercised slide, magnet entry/expiry, inventory board activation/impact, actual rocket mount and return to grounded Rum, special mount and return to Rum, and native pose captures. For the per-avatar timing sweep only, pickup timers were advanced to their final 0.35 seconds after actual activation; full Santa timer sequences are separate. | [Roster power results](Roster/Results.json), [138-entry trace](Traces/Roster.json), [magnet](VisualReview/Roster-Magnet.jpg), [board](VisualReview/Roster-Board.jpg), [rocket](VisualReview/Roster-Rocket.jpg), [special](VisualReview/Roster-Special.jpg) |
| Actual UI preview return | Native idle advanced after returning from Settings, Shop and Upgrades. | [Idle return](Traces/IdleReturn.json) |
| Gift economy | Actual GiftBook odd/even/carry accounting across all five routes, duplicate receipts rejected, all 20 gifts funded and delivered in isolated accounting. Post-funding 11 coins credited completely to balance. Two actual local neighborhood dispatches each confirmed one already-paid house exactly once with no extra charge. | [Accounting](Gift/Accounting.json), [native deliveries](Traces/GiftRegression.json) |

The first source-route smoke reproduced serialized AutoRun true in NoEnemy while the intro gate was held. The final native run starts all five configurations through the intro. The first rollback probe captured the source's initial owners too early; the corrected immediate-pre-action probe showed the actual defect, a pool fade re-enabled collision during a held intro. This was fixed. The first retest restored all owners and collision correctly but tried the feedback Button in the same frame as transition-loader destruction; the final retest waits for the completed render before the real dismissal. Both final retests passed.

### Recorded gameplay

Each of six final 720×1280 portrait recordings has 30 seconds of steady actual gameplay after the revised turn, with 931 native/decoded frames at 30 FPS or 1,861 at 60 FPS. All six completed on their first final attempt, with contiguous native frames and zero dropped capture frames. Full decode returned the same count of unique video frames. The source speed and root movement were recorded per native frame. Colour comparison uses the captured native frame and a decoded BT.709 frame at the same index. The 7/30 take records first forward distance at 1.033 seconds, with the corrected turn before it.

The primary recordings preserve the approved camera and actual world, collision, coins, obstacle encounters and chaser. Side and rear shoe footage is a labeled, temporary inspection view. The first special-return video was functionally successful but the existing large track object obstructed the gameplay camera in its final seconds. A second actual take used a different deterministic pattern seed and late native lane input to inspect recovery through a visibly clear route. The original camera and track asset bytes remain in place.

- [Video index and exact capture proof](VIDEO_INDEX.md)
- [Final start synchronization comparison](BeforeAfter/Intro-GroundSynchronization.jpg)
- [Decoded actual flip sequences and power transition frames](VideoReview/)

The diagnostics retain the earlier compilation, state-hash, unprepared pose, harness input and camera-obstruction observations and their subsequent retests. The close-foot diagnostic view omits the Item layer and briefly encounters a legacy vehicle occlusion. The matched stills and the other frames expose the corrected shoes clearly.

## Real-time Editor profiling

The final isolated profile completed three real-time, 30-second gameplay windows, one per speed, followed by five actual Retry/Home cycles. There were 46 trace entries and all profile checks passed. Capture resolution 720×1280, VSync 1, target 60 FPS, Radeon RX 570, D3D11, Fantastic quality and pipeline match the earlier Distance500 native profile. Both measurements disable fixed-frame capture, diagnostic cameras, skin baking and forced GC in the sampled windows.

These figures filter the first 30 elapsed seconds of each run to ordinary frames without board or magnet. Actual procedural geometry, pickups and input histories can diverge. The counters include the Editor and verification driver.

| Speed | Ordinary frames before / after | Mean ms before / after | P95 ms before / after | Draws before / after | GC bytes/frame before / after | Allocated MiB before / after |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 7 | 1758 / 1799 | 17.07 / 16.68 | 22.05 / 20.23 | 148.2 / 149.1 | 28760 / 30495 | 3399.4 / 3717.8 |
| 12.5 | 1200 / 1200 | 16.68 / 16.67 | 20.43 / 19.76 | 147.6 / 150.9 | 29479 / 33379 | 3395.9 / 3720.7 |
| 18 | 600 / 596 | 16.68 / 16.68 | 20.70 / 20.39 | 138.1 / 157.8 | 30795 / 30184 | 3402.9 / 3718.1 |

The measured frame-time distributions remain close to the 60 FPS frame budget and P95 falls in all three windows. Draw counts are higher in these sampled windows, especially at 18. The submitted triangle counts at 18 also differ (569,555 / 594,152). These naturally generated gameplay samples establish the observed difference and cannot isolate the cost of the new animation from world and harness differences.

Warm Home allocated Editor memory rose from 3311.0 to 3629.8 MiB (+318.8 MiB). The managed heap reservation rose 36.75 MiB. The final warm Home has 48 meshes, 1,023 textures, 167 materials and 46 clips, compared with 48, 1,035, 179 and 47 before. Measured animation bytes decreased by 1.84 MiB and the measured runner boot mesh increased by 1,848 bytes. Between Home checkpoints after retries 1 and 5, final allocated memory changed by +0.90 MiB and managed-used memory increased by 22.25 MiB. Loaded mesh, texture, material and animation counts and their measured bytes remained identical at equivalent checkpoints. Each final stable scene had one AudioListener, one loaded scene and the expected camera count (one in gameplay, two in Home).

The sampled stable resource counts and total-memory measurements do not establish the cause of the higher Editor allocation. A fresh-process retention/allocation attribution and physical-phone performance remain unverified. No quality changes or performance claims beyond these measurements were made.

- [Matched baseline and final window comparison, including memory checkpoints](Performance/MatchedComparison.json)
- [Native profile trace](Traces/Profile.json)
- [Raw per-frame counters and conditions](Performance/)
- [Earlier real-time baseline](../../Distance500/UnityVerification/Performance/)

## Final state and preservation

The final native CLI console readback reports compilationFailed=false, consoleErrors=0, consoleWarnings=1. The accumulated bridge log retains four earlier errors from the importer/API and controller-layer discovery, all before the successful final installer. The final run and retests added no errors. [Final console and Editor readback](FinalEditorState.json).

The protected profile was restored in Edit Mode. All 39 original preferences (12 floats, five strings, 22 integers) were verified by raw registry key, type and value with zero differences. Exactly 74 identified test-created keys were removed. The original LoadingScene, Game View selection, rate, audio settings and recent-scene history were restored; Play Mode is stopped, the scene remains dirty as at intake, and bridge auto-tick is restored to false. The original private backup and preference values remain local. [Restoration proof](ProgressRestoration.json).

The protected 2,793-file intake inventory has 2,767 byte-identical entries. The original Santa model/texture/material source (9/9), original animation imports (12/12), UI artwork atlases and fonts (135/135), snow assets (66/66), Gift Street (344/344), private RequiredAssets (165/165), selected camera/chaser/loading/game files (5/5), and local graphics and renderer edits are identical. All supplied FBXs match their published SHA-256 and GUID. The changed intake paths include the earlier authorized native Distance500 checkpoint and the new shared-motion work. The owner's existing uncommitted SantaSurface/shader/settings edits remain local and were present in the connected Editor evidence. [Protected byte comparison](AssetIntegrity.json).

All checks were performed in the Unity Editor. Full device profiling, Android builds and a guarantee of zero residual heel movement were outside the verified evidence. The five route checks are entry/movement smokes, while the current 500 distance boundary logic and actual level-one traversals are separately tested above.
