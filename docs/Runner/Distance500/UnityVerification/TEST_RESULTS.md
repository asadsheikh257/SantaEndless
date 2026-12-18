# Editor verification

Native Unity 6000.6.12f1. The reviewed revision is 9c8cac07e2aaf665820ad1dd927b0fa475aab35e. Test profiles, input devices, controlled distance fields and staged pooled items were restricted to the Editor's isolated Play Mode.

## Home, levels and progression

| Check | Result | Evidence |
| --- | --- | --- |
| Existing MainScene authoring, Mode inactive and Gift Street retained | Passed | [Native scene readback](NativeHome.json), [Home](Screens/Home-Final.png) |
| 25 pages, 500 targets at 360×640, 720×1280, 768×1024 and 1080×2400 | Passed all 2,000 rendered tile checks | [Layout measurements](Levels/Layout.csv), [native navigation traces](Traces/Menus.json) |
| Rendered TMP glyph bounds, line count, overflow, active touch targets, safe area, single foreground panel and recycled tile instance IDs | Passed for the 20 current controls on every page | [Layout](Levels/Layout.csv), [720 first page](Screens/Levels-720x1280-first.png), [360 final page](Screens/Levels-360x640-last.png), [1080 final page](Screens/Levels-1080x2400-last.png) |
| Actual forward/back page taps, disabled locked tile and boundary paging, Back and reopening | Passed | [Menus](Traces/Menus.json) |
| Every exact target from 300.00 through 25,350.00, preceding 0.01 lower boundary, repeated engine tick | Passed all 500 | [Boundary rows](Levels/Boundaries.csv), [actual engine trace](Traces/Boundaries.json) |
| Progression during an ordinary live run, wallet and life counters unchanged at the milestone, original world and player continue | Passed for levels 1, 2 and 3 | [Live results](Levels/LiveResults.json), [native trace](Traces/LiveLevels.json) |
| Same-level Retry after revive, previously passed replay, Home Play next unfinished target, completed 500 still ordinary Endless | Passed | [Live levels](Traces/LiveLevels.json), [boundaries](Traces/Boundaries.json) |
| Destination registers a new world and fails in its Refresh, exact source player, world, camera, enemy, item, building, pattern and EventSystem restored | Passed controlled genuine rollback, real dismiss, resume and obstacle collision | [Rollback](Traces/RollbackAndDeath.json) |
| Actual death at exact target through production result handler | Passed using only a controlled boundary-distance input during the genuine death | [Rollback and death](Traces/RollbackAndDeath.json) |

All level tiles were native runtime controls with editable TMP labels, using the existing atlas. The tile tests performed real Input System pointer events and checked clickable centres. The game-world milestone tests use the existing Infinity resource throughout normal selection.

### Uninterrupted natural selected runs

These used the production starting speed and ramp, real input, chaser and collisions. No distance was injected in these runs.

| Level | Target | Distance at genuine failure | Seconds continuing after milestone | Coins at milestone → failure |
| --- | ---: | ---: | ---: | --- |
| 1 | 300 | 357.48 | 7.60 | 55 → 60 |
| 2 | 450 | 519.19 | 9.20 | 74 → 85 |
| 3 | 500 | 562.49 | 8.30 | 83 → 101 |

Each final run reached its target on the first attempt and continued through four additional action inputs. The existing board was used once on level 2 for protection. The result handler performed normal settlement only after genuine failure. Level 1 also has a continuous 51.2-second native 30 FPS recording, including the actual failure, and a full decode proof.

- [Level 1 video](Videos/Natural_Level1.mp4)
- [Level 1 frame and input timeline](Levels/Natural_Level1.csv)
- [Level 2 timeline](Levels/Natural_Level2.csv)
- [Level 3 timeline](Levels/Natural_Level3.csv)

## Character, equipment and freeze checks

| Check | Result | Evidence |
| --- | --- | --- |
| Original Humanoid map, ankle/toe axes, real skin weights, source and generated channels | Inspected | [Rig before](Gait/RigBefore.json), [source muscle and arm samples](Gait/NativeArmAndSourceSamples.csv) |
| 7, 12.5 and 18 actual native steady gait, both boot soles, foot inversion and step cadence | Passed sampled support/inversion criteria; quantitative residual contact motion reported | [Final gait](Traces/FinalSkinGait.json), [measurements](Gait/GaitSummary.csv) |
| Actual frozen rendered pose | Passed after correction. Initial measured limb change 202.7 mm and 28.34 degrees. Final 0 mm and 0 degrees | [Reproduced failure](Diagnostics/FrozenPose-Before.json), [retest](Traces/FrozenPose.json) |
| Jump, actual double jump transition, slide action and menu pause | Passed | [Buffs](Traces/Buffs.json) |
| Real magnet activation, refresh, expiry, unchanged absorb target and sphere radius, renderer envelope closes | Passed | [Buffs](Traces/Buffs.json), [magnet hold](Powers/Magnet-Active-side.jpg) |
| Actual airborne magnet activation, refresh during roll, genuine death/revive with no lingering prop | Passed | [Pickups during actions](Traces/PickupsDuringActions.json) |
| Shield, multiplier, coin collection, compatible timers independently expire | Passed | [Buffs](Traces/Buffs.json) |
| Board UI charge exactly one use, lane/jump pose, actual obstacle consumes board without reducing health | Passed | [Buffs](Traces/Buffs.json), [hold](Powers/Board-Hold-side.jpg) |
| Rocket actual pickup, mount pause/resume, compatible magnet, controlled speed-milestone edge, hold, lane movement, pause near expiry, airborne Floating and landing | Passed | [Rocket](Traces/Rocket.json), [mount](Powers/Rocket-Mount-side.jpg), [hold](Powers/Rocket-Hold-side.jpg), [landing](Powers/Rocket-Landing-side.jpg) |
| Special actual pickup, mount pause/resume, hold, compatible magnet, normal speed-step edge, expiry pause with Escape and natural recovery | Passed | [Special](Traces/Special.json) |
| Real death during special ride clears equipment and revives at normal capped speed | Passed after correction | [Before failure](Diagnostics/SpecialDeathRevive-Before.json), [retest](Traces/SpecialDeathRevive.json) |
| Controlled above-cap revive count through a real collision and revive button | Passed | [Revive cap](Traces/ReviveCap.json) |
| Home idle advances after real Settings, Shop and Upgrades navigation | Passed | [Native idle trace](Traces/IdleReturn.json), [idle captures](Screens/) |
| Eight existing playable characters, live Humanoid rig, shared controller or Santa controller, 7 and 18 speed probes, jump, slide, magnet, complete rocket timer and physical landing | Passed all eight | [Roster results](Roster/Results.json), [actual interaction trace](Traces/Roster.json), [motion frames](Roster/) |

## Gift Street regression

The actual native GiftBook, GiftRun and GiftVisit classes processed the odd/even coin fixture on all five route IDs. Five coins reserved two, six reserved three, and the carried half combined with the next odd coin to reserve one. Each duplicate receipt was refused. The complete two-neighborhood accounting fixture purchased and confirmed all 20 houses. A subsequent 11 coins went entirely to the balance, and the repeated receipt was refused.

A real Home pointer opened Gift Street and a real Send Santa pointer dispatched one already-paid house in each local neighborhood. Both native stages loaded, performed the handover and confirmed exactly one delivery with the bank unchanged. Shared-hold and receiver-reaction captures show the existing characters with the original Santa FBX. All 344 original Gift Street package files match the protected intake.

The trace also records old marker-to-pad distances of 83–95 mm. The existing GiftReach solver uses separately calibrated support goals, so these nominal-marker distances do not establish a physical palm-to-box gap. The current regression checks include visible contact at the two sampled doors and the unchanged delivery implementation. The previous [full surface-contact handoff](../../../GiftStreet/BuyAndSend/HandContactCorrection/) used actual mesh triangles across all 20 houses.

- [Accounting outputs](Gift/Accounting.json)
- [Actual dispatch, handover and no-charge trace](Traces/GiftRegression.json)
- [First shared hold](Gift/Street-0-Shared.png), [first receiver reaction](Gift/Street-0-Receiver.png)
- [Second shared hold](Gift/Street-1-Shared.png), [second receiver reaction](Gift/Street-1-Receiver.png)

## Recovered test interruptions

The initial natural level harness reached the target and continued to actual failure, but the diagnostic loop missed a collision that occurred between capture continuations. The corrected test reads the actual engine life state and captures the failure sequence.

During a later long Editor session the physical keyboard and mouse were disabled by the Input System's Editor focus handling. The UI module and real raycast hit remained valid. The input probe demonstrated that actual touch events were ignored until test-only focus handling was active. A first attempt to replace a temporary InputSettings object encountered Unity's disposal of that old runtime object. The isolated Play session was restarted, and the final harness uses and restores the previous temporary settings values, retaining real dynamic keyboard and pointer input. The final natural-level, rollback, buff, roster and gift checks used this setup. The project InputSettings asset and actual gameplay control bindings were preserved.

The special expiry pause initially missed a synthetic touch after a long hold. The actual Escape binding was used for the expiry-window retest, while the actual mount pause and resume retained the real UI pointer. Both tested paths passed.

- [Initial harness diagnostic](Diagnostics/LiveHarnessFirstAttempt.json)
- [Actual focus probe before](Diagnostics/EditorFocus-Before.json)
- [Actual touch retest](Traces/DiagnoseInput.json)
- [Special expiry pointer attempt](Diagnostics/SpecialExpiryTouchAttempt.json)

## Real-time Editor observations before SharedRunning

Three matched 85-second samples used 720×1280, D3D11, the owner's Fantastic quality, 60 Hz target and no capture or forced garbage collection. These are native Editor counters, including the test driver's overhead.

| Speed | Mean frame (ms) | P95 (ms) | Draw calls | Submitted triangles | GC bytes/frame |
| --- | ---: | ---: | ---: | ---: | ---: |
| 7 | 16.83 | 21.40 | 176 | 618,160 | 29,088 |
| 12.5 | 16.68 | 20.79 | 183 | 614,552 | 29,065 |
| 18 | 16.68 | 20.60 | 181 | 609,732 | 30,663 |

Normal, magnet and board frame counts differed across the three runs; these describe those actual runs. A render-thread timing counter was unavailable. The warm Home total allocated memory was 3,311.0 MiB. After the three runs it was 3,323.2 MiB. Five subsequent Retry/Home cycles retained a final 3,386.9 MiB at Home; the last three Home observations were 3,386.7, 3,386.8 and 3,386.9 MiB. Reserved memory stayed at 5,945.6 MiB. The retained mesh, texture and animation totals settled at the same values after the first retry. This is a short Editor cache/retention observation and does not establish phone performance.

[Raw samples and checkpoints](Performance/)

## Checkpoint scope

The owner subsequently supplied SharedRunning commit 9f82e1082953882acea8a717b1766affb8e1c4bd, replacing the ordinary running-motion objective. This checkpoint preserves the prior native level, equipment, pause, revival and character work before that integration. Final shared-motion retests and owner preference restoration are tracked in the next handoff. The six earlier 120-second recordings were captured before the final coat seam and exact freeze correction; they are historical continuous motion evidence. The later dedicated power recordings and final gait frames include those corrections. The close 12.5-speed boot attempt ended on a real collision, so its partial diagnostic does not establish full coverage.

[Historical recordings and decoded frame metadata](Videos/) · [Frame review](VideoReview/)
