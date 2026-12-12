# Editor test results — 2026-12-12

Connected project: `D:/Projects/SheruKiAseiTesi`; Unity 6000.6.12f1, PID 7572, Built-in/Gamma, Radeon RX 570 / Direct3D11, Android import target, Fantastic quality, shadow distance 60 / four cascades. Original material instancing edits were retained. No APK or device run was made.

Each route passed fresh-state/start, actual configured keyboard lane/jump/slide input, actual pause/resume buttons with distance held, a native shield pickup, multiple recycled chunks, native restart and scene reload. Final texture presentation rechecks ran for 420–421 advancing frames / 7.00–7.02 game seconds per route without controlled shielding. Final instantiated environment materials referenced Snow only.

| Route | Recycle events | Advancing smoke-test frames | Game seconds through recycling | Unchanged native goal | Required checks |
|---|---:|---:|---:|---:|---|
| GameSceneinfintyRunner | 6 | 1870 | 32.67 | 0 | PASS |
| GameSceneNoEnemy | 6 | 1927 | 33.68 | 0 | PASS |
| GamePlayCurvedVariant1 | 7 | 1871 | 32.64 | 516 | PASS |
| GamePlayCurvedVariant2 | 6 | 1968 | 33.63 | 1116 | PASS |
| GamePlayCurvedVariant3 | 7 | 1872 | 32.64 | 1716 | PASS |

Variant2 and Variant3 were tested separately with their unchanged seeded production targets 1116 and 1716. This was a short art smoke test, not a claim that those full goals or the prior animation/endurance suite were rerun. NoEnemy and Variant2 had natural input-driver collisions; their real revive buttons restored play, with actual source speed remaining 7. The diagnostic life budget was temporary and all original progress was restored afterward.

The initial shield fixture waited for IsHoverboard although the configured shield sets IsImmortality; it timed out on five routes despite the actual pickup succeeding. The corrected predicate was verified in the rerun. One infinity restart key pulse arrived before the native StopPlayer Ready gate set by WaitStart/UpdateAction. Waiting for that actual gate resolved the test race; two real infinity restarts and a reload then passed. No game code, timing, speed, score or counters were changed to hide a test result. Raw first attempts remain in `SHORT_EDITOR_CHECKS_Initial_Fixture_Probe.json` and `SHORT_EDITOR_CHECKS_AllRoutes_Run.json`; the definitive missing-check rerun is `INFINITY_RESTART_RECHECK.json`.

Restoration checks passed: 495 slots original → Snow → repeated Snow; zero duplicate materials; deliberate later-edit conflict refused before any prefab write. All 24 mapped prefabs passed 50,572 non-material serialized-property comparisons with the fresh archive. Their scene/object references were normalized; only material arrays and prefab linkage metadata were excluded. Original geometry, component fields, colliders, layers and configuration remained equal.

Every original file was checked against the fresh durable archive. Only 21 authorized prefab assignment files differ. All original materials/metas, textures/metas, FBXs/metas, scenes/metas, code, Packages and ProjectSettings match. All 164 original native material states retain their flags; exactly 104 remain instanced. The dirty user-scene safety copies are byte-identical. Twenty-nine raw save values/types/bytes and Unity's typed cache match; original diagnostics and 13 UserSettings files were restored.

Console: original history cursor 438 / session `56a414cfddeb4046863c30322ce31981` was retained; the Console was not manually cleared. One new historical error, seq 439 at 12:24:02 UTC, reads `Multiple managers are loaded of type: TimeManager`. It was recorded during pre-play audit/preparation, before the first Play command at 2026-12-12T12:26:55.6741718Z; no stack trace proves the exact internal caller. No errors were recorded after the first Play command. Final native Console error count is 0, compilationFailed/compiling are false. Do not interpret the historical total of 9 as nine new game errors, or claim that the task produced zero historical errors. See `Evidence/CONSOLE_CLASSIFICATION.json`.

Unity's final scene-copy operation also re-encoded TimeManager from its starting YAML bytes to binary under the unchanged Mixed serialization mode. Native fixed timestep, maximum timestep, time scale and particle timestep still matched. `RestoreTimeSerialization.cs` guarded those values and the recovery hash, then used Unity FileUtil to restore the complete fresh original file. Final source integrity is clean apart from the intended assignments. This recovery changed no game settings.

Native 720x1280 and 1080x2400 before/after pairs, actual roof/facade/road/fence close-ups, original restore controls and all five final-route captures are under `Evidence/Screenshots`. No image evidence was AI-repainted or color-corrected. Detail views used temporary existing-camera poses and disabled canvases only for inspection, restoring both afterward. Ordinary gameplay captures use the existing production camera and HUD.

Limitations: retained route-specific colored lighting/skies, hard-shadow bands and original flat snow-edge silhouettes; existing actual obstacle art remains. No core texture, UV, restore or runtime blocker remains. Phone frame rate, thermal behavior, APK residency and full goal completion remain unverified.
