# Santa Endless Runner — implementation and validation

Starting revision: `dfb1b8765e03f6db60fa0bb20df47d0eac6aca78`, existing `main` of https://github.com/asadsheikh257/SantaEndless. Changes were tested only in the connected Unity 6000.6.12f1 Editor. No Android build or phone profiling.

## Retained changes

| Changed path | Cause and resulting behavior |
|---|---|
| `Assets/3D Runner Engine/Scripts/Gameplay/D3Item.cs` | `MovingItem` boxed integer zero on every active coroutine yield. Yielding null retains next-frame movement/pause timing and removes the measured 1,960 bytes/frame in the reference scene. |
| `Assets/3D Runner Engine/Scripts/Gameplay/D3GUIManager.cs` | Repeated formatting of unchanged numbers allocated strings each frame. Cache displayed values/target/prefix and invalidate on loading/restart; preserve score counters, exact strings, thresholds, native timers and UI layout. |
| `Assets/3D Runner Engine/Scripts/Ads/D3ADSManager.cs` | Every game frame searched for an absent title controller and allocated an empty array. Use the already-owned scene singleton references; preserve SDK initialization, callbacks, flags, rewards and transitions. |
| `Assets/Runner/Scripts/SantaPreviewCamera.cs` | The dedicated 512×512 preview camera rendered when all consuming RawImages were inactive. Cache consumers once; render when a panel uses the target, retain existing fit logic and restore original camera enable state when the component is disabled. No gameplay camera, actor scale, rig, animation, target resolution or shader change. |
| `ProjectSettings/QualitySettings.asset` | Approved shadow distance 150 → 60 only, verified through the native disk logical comparison and a one-line Git diff. Five stable route A/A controls match exactly; moving readability and functional checks pass. |
| `Assets/3D Runner Engine/Audio/bgm - Bounce_It.wav.meta` | Approved streaming trial retained after native memory/output/loop/restart checks. Logical import change is Decompress On Load → Streaming; current-Unity metadata serialization upgrades are expected. Source WAV, codec/quality/sample rate and identity are preserved. |

The twenty approved material flags were tested and **reverted to original binary bytes**. Broad and low-poly subsets lowered draws but did not show a reliable overall timing win. Experimental 166/178-draw figures are not reported as delivered results. The owner-approved shadow-distance 150 → 60 trial is retained after five-route checks; resolution, cascades, lights and original material flags stay unchanged. [Approval decisions](APPROVAL_REQUIRED.md).

## Measured results

- Identical frozen camera A/B: 6 fewer draws, 5 fewer SetPass, 37,874 fewer submitted triangles and 22,922 fewer submitted vertices; **zero differing pixels**. The target stays allocated for preview reuse.
- Reference ordinary-run median total GC allocation: **3,970 → 496 bytes/frame**. This includes Editor overhead; the game is not claimed allocation-free. Native script-marker attribution and p95/max/capture conditions are in [PROFILING_REPORT.md](PROFILING_REPORT.md) and [BEFORE_AFTER.csv](BEFORE_AFTER.csv).
- Native loaded BGM bytes: **33,201,857 → 205,133**, saving 32,996,724 bytes (31.47 MiB). Native signal/progression and looping/restarts pass; original Editor master mute is restored. No phone latency/IO/thermal claim.
- Baseline and final retained-configuration runs each completed 300 active seconds with native paid revives, plus five corrected menu/game/running-restart memory cycles at shadow 60. The earlier `after_final` endurance still had experimental material flags and is only an intermediate memory observation. Object/material/mesh/target counts settled. This is bounded evidence, not a universal no-leak claim or Android app RAM figure.

## Actual Editor regressions

| Evidence | Recorded assertions | Result |
|---|---:|---|
| [Regression_Bike.json](Evidence/Regression_Bike.json) | 3 | All recorded checks pass |
| [Regression_Board0.json](Evidence/Regression_Board0.json) | 8 | All recorded checks pass |
| [Regression_Board1.json](Evidence/Regression_Board1.json) | 8 | All recorded checks pass |
| [Regression_Board2.json](Evidence/Regression_Board2.json) | 8 | All recorded checks pass |
| [Regression_Board3.json](Evidence/Regression_Board3.json) | 8 | All recorded checks pass |
| [Regression_Board4.json](Evidence/Regression_Board4.json) | 8 | All recorded checks pass |
| [Regression_Board5.json](Evidence/Regression_Board5.json) | 8 | All recorded checks pass |
| [Regression_Board6.json](Evidence/Regression_Board6.json) | 8 | All recorded checks pass |
| [Regression_Board7.json](Evidence/Regression_Board7.json) | 8 | All recorded checks pass |
| [Regression_Board8.json](Evidence/Regression_Board8.json) | 8 | All recorded checks pass |
| [Regression_Board9.json](Evidence/Regression_Board9.json) | 8 | All recorded checks pass |
| [Regression_GamePlayCurvedVariant2.json](Evidence/Regression_GamePlayCurvedVariant2.json) | 18 | All recorded checks pass |
| [Regression_GamePlayCurvedVariant2_Production.json](Evidence/Regression_GamePlayCurvedVariant2_Production.json) | 10 | All recorded checks pass |
| [Regression_GamePlayCurvedVariant3.json](Evidence/Regression_GamePlayCurvedVariant3.json) | 18 | All recorded checks pass |
| [Regression_GamePlayCurvedVariant3_Production.json](Evidence/Regression_GamePlayCurvedVariant3_Production.json) | 7 | All recorded checks pass |
| [Regression_GameSceneinfintyRunner.json](Evidence/Regression_GameSceneinfintyRunner.json) | 21 | All recorded checks pass |
| [Regression_Jetpack.json](Evidence/Regression_Jetpack.json) | 3 | All recorded checks pass |
| [Regression_Magnet.json](Evidence/Regression_Magnet.json) | 8 | All recorded checks pass |
| [Regression_Shield.json](Evidence/Regression_Shield.json) | 8 | All recorded checks pass |

Gameplay checks cover normal movement, both lane directions, jump, double jump, slide/recovery, Ready at zero, prompt synchronization, pause/resume progress, native failure, paid-revive cost/progress and two complete restarts in endless and each required variant. Boards 0–9 each use real selection/activation, exactly one selected mount, controls and exit. Board 0 additionally uses a native obstacle collision; the other nine exits call the unchanged native exit handler. Shield/magnet/bike/jetpack use original pickups and unchanged expiry, with actual ground return. These scopes are explicit rather than claiming every board had a separate collision test.

| Separate production route | Unchanged native goal | Distance at native Win | Paid revives | Win and navigation |
|---|---:|---:|---:|---|
| GamePlayCurvedVariant2 | 1116 | 1118.93848 | 4 | PASS |
| GamePlayCurvedVariant3 | 1716 | 1789.93188 | 1 | PASS |

Native goals, speed progression, generated obstacles/pickups, collisions and timers remained enabled. No assignment to distance, goal, position or invulnerability. The ordinary native one-star Win path is tested; the separate automatic four-times-goal/three-star threshold is not run. Variant 2 uses earned NEW LEVEL into actual variant 3. Variant 3 uses the real Main Menu exit. Its first driver attempt requested the wrong `sumExit` callback after Win; inspection found the unchanged `exit` handler and the follow-up completes navigation without rerunning/inventing the goal.

Current fresh consumed inventory: **38**. Reviewed full-range 38-clip coverage is reused because gameplay animation/rig/skinning implementation and source bytes are unchanged. Fresh dedicated-preview validation: **52/52 complete motion cases recorded, expected 52**, at 720×1280 and 1080×2400 across three title routes and five game scenes, with heading/control/top reservation bounds, native preview rendering, shop selections and entry/exit. These 52 range checks and production completions used original shadow 150; the lighting-only 60 trial has separate moving/functional follow-ups, not invented repeated clip/production coverage. Additional preview fixture rows are distinct from production wins. See [preview range journal](Evidence/PREVIEW_REGRESSION.json) and [validation summary](Evidence/VALIDATION_SUMMARY.json).

## Preservation, restoration and limits

Fresh recovery point: `%TEMP%\SantaMobilePerformance_20261212\PrivateRecovery`; verified 1,892-file ZIP SHA-256 `89800fddb0da874b1cbda5699922cb34a07710d0e509cdf5b948ab979a78d1c1`. Original 28 typed/native and raw registry values remain private. Unintended native serialization conversions were restored byte-for-byte using current-hash guards and the fresh initial manifest. Final byte comparison covers approved FBX/five PNGs, Avatar/root/controller, clips/cadence, movement/collision/chunks/curved shaders, save/migration, packages, settings except approved shadow distance, and original untracked recovery files. Generated SDK files removed by Play exit are restored from this fresh backup.

Final restoration evidence is generated only after stopping Play: original Menu, input/background policy, Game-view size/index/Stats/vSync/layout, quality/cap/time scale/random state, Profiler modules/history/target and temporary ticking. The original user layout modification and untracked recovery scene/meta remain excluded from staging. [Preservation](Evidence/PRESERVATION_FILES.json), [native source/clip inventory](Evidence/NATIVE_PRESERVATION_AND_CLIPS.json), [raw save verification](Evidence/SAVE_RESTORATION_AFTER_RELOAD.json), [final environment](Evidence/FINAL_ENVIRONMENT.json), [diagnostic restoration](Evidence/DIAGNOSTIC_RESTORATION.json).

Console history was never manually cleared. **Eight diagnostic-only errors are retained:** one incorrect command spelling, five rejected native persistent-object serializer attempts and two existing Reset callbacks invoked by the first empty-component Editor fixture. The configured-scene replacement passes; the two setup exceptions remain visible in the native Console. No gameplay/project compilation errors were found; the final query after cursor 412 returned zero additional errors. [Exact classification](Evidence/FINAL_CONSOLE_CLASSIFICATION.json), [final query](Evidence/Final_Console_After_Corrections.json). [Final saved-cursor error check](Evidence/FINAL_CONSOLE_ERRORS.json) distinguishes new runtime errors, helper attempts and existing warnings. Rejected header-only/partial-attribution recordings, an early Best Score driver stop, premature post-restart Start input and the wrong navigation callback are retained/classified and not counted as successful final checks. No unrelated legacy issue was silently fixed. The existing above-maximum revive branch assigning `speedAddEveryDistance` remains an unchanged source-level concern; it was not reproduced by these native paid revives.

Rendering still has substantial repeated geometry and shadow work; read the measured attribution and concrete approval option rather than assuming a 60 FPS phone result from Editor numbers. No build/device, shader/pipeline/package migration, texture/detail reduction, physics/gameplay change or environment/UI-layout redesign was performed.

## Final configuration and evidence

- [Final functional batch at shadow 60](Evidence/FINAL60_FUNCTIONAL_BATCH.json): three real gameplay routes and five moving readability fixtures pass. Equipment/board controls and 52 complete preview ranges were verified after the script changes at original shadow 150; all ten board/power contexts were reprofiled at 60. Full variant completions remain separately labeled at 150. No unrun full-route/clip test is claimed at 60.
- [Actual reload proof](Evidence/RESTORATION_RELOAD_VERIFIED.json), [native preferences/SDK](Evidence/FINAL_NATIVE_PREFERENCES_AND_SDK.json), [persisted final settings](Evidence/Final_Delivered_Settings_Readback.json), [compile status](Evidence/FINAL_COMPILE.json). Only the six intended production paths differ from the fresh backup; all packages and other project settings are byte-preserved. Temporary ticking is disabled and its original SessionState values remain false / -1.
- [Selected capture archives](Evidence/CAPTURE_ARCHIVES.json): five genuine native Profiler files with verified decompression/source SHA-256. [Compaction manifest](Evidence/COMPACT_EVIDENCE_MANIFEST.json): 48 full-resolution native PNGs retained; repetitive/rejected working artifacts remain under local Temp with hashes. No source asset is removed.
- Driver/tool failures remain disclosed: early Best Score handling, early Start after restart, wrong post-Win navigation callback, one helper local-variable compile error, native serializer rejections and Stats-on/settling attempts. Corrected passing runs are separate. The first combined final memory command completed endurance but failed its cycle phase; the later settled-Ready five-cycle command passes. No product code was changed to hide those driver failures.

No authorized work remains blocked. Phone FPS/RAM/thermal, Android audio streaming latency/IO and native device render-driver behavior remain unverified by scope.

Original live layout loaded successfully; its file bytes were then restored exactly to the fresh user-modified snapshot. Task-induced recent-scene ordering was restored to the initially clean starting settings file with a current-hash guard. [Layout bytes](Evidence/LAYOUT_FILE_BYTE_RESTORATION.json), [recent-scene restoration](Evidence/RECENT_SCENE_SETTINGS_RESTORATION.json). Raw failed-tool text transcripts retain all messages/stack frames; trailing whitespace normalization for Git checks is recorded with original hashes in [the normalization manifest](Evidence/TEXT_TRANSCRIPT_NORMALIZATION.json).

Final review added an independent board-text initialization flag so a player appearing after the other HUD fields still initializes a zero board count. [Configured-scene Editor check](Evidence/HUD_DEFERRED_PLAYER_CHECK.json) verifies deferral, zero initialization and changed values; the final source recompilation completes with zero errors/warnings. The full gameplay/preview/performance runs precede this initialization-only guard; its steady-state formatting path is unchanged. No full matrix or production run is claimed repeated after that guard.
