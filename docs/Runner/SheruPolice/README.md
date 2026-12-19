# Sheru Police pursuit implementation

Sheru Police replaces the original pursuing officer on the existing Santa Endless Runner chaser prefab. The pursuit now repeatedly opens and closes its separation during ordinary running. A clean run creates a period out of sight, Sheru accelerates and returns, and genuine mistakes intensify the pursuit. Only the existing staged mistake/contact rules permit arrest.

The protected local baseline was `0bd74301640b28ba7d8ebc66746be0c15710f903` on `codex/santa-ui-scroll-redesign`. Unity 6000.6.12f1 and Blender 5.3.0 were used.

## Cause and pursuit behavior

The old controller selected a 6.5 m escape target after 3.25 seconds of clean play. Once the renderer was hidden, normal play never selected another approach target. An actual baseline Infinity run at 7 m/s reproduced a 2.35 m opening, 6.36 m separation at 6 seconds, and 6.5 m separation with the officer hidden at 12 seconds. [Old run trace](Evidence/BeforePursuit.json), [old opening](Evidence/Before-12.png).

The replacement uses the existing player movement and lane history. Its independent pursuit phases are Opening, FallingBack, Regrouping, Closing, Near, Pressure, Suspended and Caught. At each moving frame, the controller uses measured player displacement, a smoothly changing relative gap velocity and the existing recorded lane positions. It chooses a modest lateral offset to keep the larger officer off Santa's silhouette, reducing the offset for real arrest contact. The existing camera follow and its opening/mistake cue are used.

| Behavior | Final defaults |
| --- | --- |
| Opening gap | 1.85 m |
| Recurring near gap | 1.70 m |
| Escape gap | 7.00 m |
| Time near Santa | 2 seconds |
| Time regrouping | 4 seconds at 7 m/s, increasing to 6 seconds at 18 m/s |
| Relative retreat rate | 1.6 to 2.25 m/s across the normal speed range |
| Relative approach rate | 3.2 to 3.85 m/s across the normal speed range |
| Mistake approach cap | 4.6 m/s |
| Renderer release/re-entry hysteresis | Hide beyond 5.7 m, enable below 5.1 m, while behind the camera |
| Mistake targets | 1.50 m, 0.95 m, then 0.60 m armed contact |
| Existing mistake forgiveness/cooldown | 3.25 s / 0.35 s |

The new chase timing and relative rates are editable in the existing Enemy Inspector. The officer accelerates relative to the runner's actual speed. A clean approach stops at its safe near target. Board loss and blocked-lane/surviving-damage feedback can advance the existing mistake stages; the final arrest retains the existing protection, grounded, collision, distance and combined-radius checks.

Pause freezes pursuit movement, phase timing and the Animator. Bike and rocket rides suspend the officer. Recovery reseeds the hidden officer behind the player, then performs a normal approach. Revive reseeds the original instance; restart creates one new instance. The final stationary correction settles Sheru into Idle when actual forward motion ceases, and blends him back into Run when movement resumes.

## Supplied model and animation

The GLB contained one static textured lion police mesh, 42,344 source triangles, an embedded 1024 × 1024 albedo and no armature or usable skeletal animation. It was inspected from the front, side, back and top of both gloves in a separate local Blender process. [Source inspection](Evidence/ModelInspection.json), [front](Evidence/SourceFront.png), [side](Evidence/SourceSide.png), [topology](Evidence/Topology.json). Attribution is retained in [ATTRIBUTION.md](ATTRIBUTION.md).

The fitted 52-bone Humanoid includes the spine, limbs, toes and individual fingers. The nearly manifold source was welded, scaled to 1.76 m, skinned and normalized to at most four influences. All vertices have valid weights. The single degenerate face removed during processing accounts for the one-triangle difference; the detailed mane, vest, insignia, gloves, boots, UVs and supplied albedo remain. The final shoulder refinement keeps sleeve badges from being pulled toward the moving mane during the arrest turn. [Final rig measurements](Evidence/RigReport.json).

The installed prefab retains its original GUID `eb86a202b67b2fd428fd20f9808f2dad`, root Animator, trigger capsule (radius 0.50 m, height 1.50 m, centre Y 0.70 m), Rigidbody, tag, audio, life decrement and all route references. The Humanoid model GUID is `abb728e867703f8499b50e88c5285bd6`. Its one skinned renderer uses the existing `Runner/Curved Character` shader with the supplied albedo and a restrained material smoothness of 0.48.

The chaser has its own Animator controller with all seven existing state names. Run uses the existing shared in-place motion with a Sheru-only relaxed glove grip. Its state speed responds to measured chaser movement. Jump and Sliding use the approved Humanoid action clips adapted to the officer's action durations. The arrest clip's demonstrated body travel was reduced from approximately 1.734 m to 0.066 m maximum horizontal hip drift. Sheru's root controls the physical approach. His run uses the same existing dressed-boot contact solver as the playable characters, calibrated from his own mesh bind matrices. His action poses receive a bounded floor correction.

| State | Consumed motion |
| --- | --- |
| Run | SheruRun, adapted from Shared_Run |
| Idle | Police-Idle |
| Left / Right | MaxFree-Left / MaxFree-Right |
| Jump | SheruJump, adapted from Santa_Running_Jump |
| Sliding | SheruSlide, adapted from Santa_Running_Slide |
| IsCatch | SheruArrest, adapted from Police-Arrest |

All seven motions were sampled in the native Unity Avatar through their full time ranges, using 61 samples for Run and 31 for each other clip. The native front/side pose captures include the final shoulder refinement. The raw clip minima in the sampling JSON precede the runtime boot corrections. [Motion sampling](Evidence/Motion/MotionSampling.json), [native front/side contact sheet](Evidence/Motion/ContactSheet.jpg), [final native bindings](Evidence/FinalNativeAssets.json).

## Editor tests and evidence

The long gap measurement fixture runs the actual Infinity player and chase code with generated obstacle/power-up interactions isolated in the cloned runtime route. The speed measurements pin the intended running-speed band for the test. The actual gameplay recording retains the route's obstacles and uses real Input System actions.

| Santa speed | Highest measured Sheru forward speed | Minimum / maximum normal gap | Observed hide / return | Moving boot low point |
| ---: | ---: | --- | --- | ---: |
| 7.0 m/s | 10.00 m/s | 1.70 / 7.00 m | 3 / 2 | approximately +4 mm |
| 12.5 m/s | 15.81 m/s | 1.70 / 7.00 m | 2 / 1 | approximately +4 mm |
| 18.0 m/s | 21.61 m/s | 1.70 / 7.00 m | 1 / 1 | approximately +4 mm |

The first high-speed fixture revealed a real distinction between requested speed and physical displacement. At Z = 308.0634 in the longer controlled 12.5 and 18 m/s runs, the player stopped moving while the existing distance counter continued. Sheru previously continued animating against the stationary road. The revised officer now settles to Idle and the stationary-run assertion passed. The controlled route uses isolated hazard interactions, so the source of the runner's later physical blockage in ordinary play remains unverified. The runner's existing movement and scoring are independent of this correction.

[Speed summary](Evidence/CycleSummary.json), [7 m/s trace and boot samples](Evidence/Cycles-7.json), [12.5 m/s](Evidence/Cycles-12p5.json), [18 m/s](Evidence/Cycles-18.json). Pause/resume is explicitly checked at 7 m/s.

Additional Editor checks:

- Real pooled obstacle detection selected Jump and Sliding, and both returned to Run. Shielded mistake feedback was rejected. Both sprint-bike and special-rocket suspension paths hid Sheru and returned him through the normal pursuit. [Actions and power results](Evidence/ActionsAndPower.json).
- A real board collision selected the first Pressure stage. Two subsequent explicitly invoked production mistake feedback events selected the second and third stages. The existing actual contact check initiated arrest, health reached zero, the existing FailPanel appeared, revive reused the same officer with the existing one-life cost, and restart created one new chaser. [Mistakes and recovery](Evidence/MistakesRecovery.json).
- A separate real fatal obstacle contact triggered Santa's existing falling-back death. Sheru stepped 1.6 m sideways, leaving the fall presentation visible, and the normal failure screen arrived. [Fatal obstacle result](Evidence/FatalObstacle.json), [clear fall view](Evidence/FatalObstacle-Fall.png).
- All five existing route configurations and all eight roster members passed brief native startup/run checks. Infinity and Levels1/2 spawn one Sheru; NoEnemy and Levels3 retain their disabled follower flag. The other tested playables are Sofia, Maria, Brad, Ross, Mark, Karen and Peter. [Routes and roster](Evidence/RoutesAndRoster.json).
- The first model-fit test showed an overly cropped officer and an initial Editor shader compilation placeholder. The subsequent tighter near/flank placement and completed shader evaluation produced recognisable texture, anatomy and unobstructed forward play. [Initial fit](Evidence/InitialFit), [final native opening](Evidence/After-Opening-12.png), [final return](Evidence/After-Returned.png).

## Native gameplay videos

Both videos are continuous Unity GameView captures at 1080 × 1920 and 30 FPS, encoded by Unity's native MediaEncoder. The native VideoPlayer decoded every recorded frame. The native frame 30 / decoded frame 30 mean absolute RGB differences are about 5.26 and 4.84 on a 0–255 scale. Direct frame error is substantially lower than vertically flipped frame error, and sampled decoded images were visually reviewed.

Windows Media Foundation flagged unspecified color primaries for the two native encoded files and used its decoder fallback. The measured same-frame comparison and decoded contact sheets record the actual output, including its small compression/color bias. The 1,095 decoded frame callbacks were consecutive across their respective clips. [Video review results](Evidence/VideoReview.json), [decoder warnings](Evidence/ConsoleWarnings.json).

- [Fast approach and escape](Evidence/Sheru_Approach_And_Escape.mp4), 14.5 seconds, 435 consecutive frames at Santa's 18 m/s speed. The isolated clean-course fixture demonstrates the complete near/escape/regroup/return sequence. [Frame trace](Evidence/Sheru_Approach_And_Escape.json), [decoded contact sheet](Evidence/Sheru_Approach_And_Escape-ContactSheet.jpg), [native decode result](Evidence/Sheru_Approach_And_Escape-Decoded.json).
- [Ordinary gameplay](Evidence/Sheru_Real_Gameplay.mp4), 22 seconds, 660 consecutive frames at 7 m/s. Real obstacle route, lane input, pickups, recurring pursuit, one health throughout. [Frame trace](Evidence/Sheru_Real_Gameplay.json), [decoded contact sheet](Evidence/Sheru_Real_Gameplay-ContactSheet.jpg), [native decode result](Evidence/Sheru_Real_Gameplay-Decoded.json).

The captures use fixed simulation recording steps for consistent motion evidence. They establish Editor behavior and the encoded file contents; device rendering speed remains unmeasured.

## Scope and resource use

The detailed model uses one material, one skinned renderer, 40,928 imported vertices, 42,343 triangles and 52 bones. The old police mesh had 5,058 vertices and 5,301 triangles. The final importer disables retained CPU-readable mesh data; the texture has mipmaps and uses the project's compression defaults. The offscreen visual and animation culling are used during every escape interval. The measured in-Editor runtime mesh and base texture sizes are approximately 6.74 MiB and 1.33 MiB respectively. This is an intentional increase in character mesh detail; whole-project GPU/frame-time and phone performance are unverified.

The implementation changes are limited to the original chaser prefab, `D3EnemyController.cs`, its Inspector, the new `Assets/Runner/Characters/SheruPolice` FBX/texture/material/controller/animation assets and their .meta files. The task tools and evidence are under this report folder. No UPM dependency was added. Existing route prefab GUIDs, camera settings, player physics, gameplay UI, saves, gift catalog/economy and environment assets use their original paths and settings.

The saved prefab and native motion assets were re-inspected after the shoulder-only refinements. The speed, action, route, roster, arrest and fatal-obstacle checks were repeated with the final skin. Compilation completed with zero errors and zero compiler warnings. [Recompile](Evidence/RecompileLogic.json). The final post-test Console reported zero errors and two video playback metadata warnings; these were retained before clearing completed test history. [Post-test Console](Evidence/ConsoleAfterTests.json), [final Console](Evidence/ConsoleFinal.json).

## Owner-state restoration

The local private backup under `SourceArt/SheruPolice_20261219` contains the supplied original, both fitted Blender versions, the owner's starting dirty-file hashes and the typed test-profile backup. The final runtime FBX SHA-256 is `2194b80b08d12480467e5bfad1c2c82e8798b1a8422e69019cc7b72046868b79`. The supplied albedo SHA-256 is `ba98a94cce4eb28aa8c155acdc5d1ccc33f164b81ca610405a8b5a872a265381`.

All 40 initial preference values were restored with zero raw key/type/value differences, including removal of 73 inspected test-only roster/equipment keys in the final restoration. All 132 protected non-task files matched the initial hashes. The owner's existing uncommitted rendering, imported assets, settings and gameplay edits remain local. The Unity tests and recordings include the current local project state. [Save restoration](Evidence/OwnerRestoration.json), [protected file hashes](Evidence/ProtectedFiles.json).

The original saved LoadingScene blob is identical to the tracked scene, and the open Editor is stopped on that scene with the initial auto-tick value restored. Unity marked the open scene dirty during the temporary native previews. A read-only comparison against the saved scene found the same 64 objects and 17 serialized layout/Canvas/TMP differences. Automatic approval review rejected reopening the dirty scene because that could discard unsaved changes. The open scene is retained, and its saved file was preserved. [Saved scene identity](Evidence/SavedSceneHash.json), [scene comparison](Evidence/OwnerSceneComparison.json), [final Editor state](Evidence/EditorFinal.json).

Editor-only verification was requested in the project instructions. The task did not involve an APK or phone test. The original licensed GLB, editable `RigShoulderFix/SheruPolice_Rig.blend`, and private raw save backup remain available locally; the tracked delivery contains the derivative runtime assets and actual evidence.
