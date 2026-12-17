# Editor results

Tests ran in the real connected Unity 6000.6.12f1 Editor with the existing URP 17.6.0 project and private native bindings. [VALIDATION.json](VALIDATION.json) records the effective pipeline GUID, renderer data, three enabled scenes, valid Humanoid rigs and native binding checks. This pass does not claim mobile validation.

| Check | Actual result | Evidence |
|---|---|---|
| Rendering baseline reproduction | Pink Home Santa and NoEnemy reproduced from the real scene flow | Matching before PNGs and TSVs |
| Rendering after correction | Home, Santa/second preview and all five route smokes render without error pink | Final PNGs, draw events, `RENDER_CAPTURE_REGISTER.csv` |
| Display output and listener | One screen camera and listener through Home, loading, delivery, cancellation, error return and runner. Home also has its intended RT preview camera | Render-state TSVs, `Checks.jsonl`, `COLD_RECOVERY.json` |
| Native delivery assets | Fitted mode true, 10 doors, 8 residents, 6 parcels, all valid Humanoid Avatars, uniform rig scales, zero missing scripts, one stage camera/listener | `VALIDATION.json` |
| Normal full route | 5,873 consecutive 30 FPS capture frames, all ten homes and finale, Home return | `TenHomes.mp4`, JSON, CSV and 5,707 complete skin samples |
| 2× full route | 2,941 consecutive 30 FPS capture frames, all ten homes and finale, Home return | `TenHomes2x.mp4`, JSON, CSV and 2,858 complete skin samples |
| 60 FPS capture | Complete first visit with all hand regions sampled | `Visit60.mp4`, 1,030 complete skin samples |
| Speed transitions | Actual button switches before/during/after transfer, at elapsed 5.30468, 6.30468, 6.85469 and 7.22136 s | `Switches60.mp4`, JSON and 989 complete skin samples |
| Ledger and conservation | 553 supplied accounting/recovery/timing assertions pass | `VALIDATION.json` |
| Grip clock | 29,680 assertions over eight 30/60 FPS, 1×/2×/switch timelines pass | `VALIDATION.json`, `Tools/GripClockChecks.cs` |
| Live flow checks | All 54 recorded check rows are true. Includes two 13-check control passes, with the last after final fist/wave corrections | `Checks.jsonl` |
| Gameplay regression | Real start, pause/resume, natural fail, revive, organic pickups and jetpack, later natural fail, Retry, fresh zero-distance start and Home return | `Gameplay.mp4`, `Gameplay.json`, frame CSV |
| No new shader or runtime errors | Final native Console has zero errors and one unrelated existing Unity AI Account API warning | `FINAL_EDITOR_STATE.json`, final CLI status and shader import report |
| Public character shaders | Rendered without private include, four opaque passes / one transparent pass, zero pink and errors | `PUBLIC_SHADER_VALIDATION.json` |
| Owner restoration | 33 original game preferences match raw values and registry kinds. No unexpected game key remains | `SAVE_RESTORE.json` |
| Temporary native assets | RHStreet and RHOriginal deleted through AssetDatabase. No RHGeneric shader or matching `.meta` remains | `TEMP_ASSET_CLEANUP.json` |

The live controls cover empty queue, loading Skip twice, mute, rapid rate taps, speed switching during knock, interruption before contact and after confirmation, re-entry, Skip during handoff, finale resume, no-lives Run and Run on departure. Ledger outcomes show no duplicated confirmation, gift or payment. One output listener remains active.

The results/accounting pass covers settings, Shop, another roster preview, an isolated upgrade, pause/resume, abandonment, duplicate fail/result delivery, revive increments, rapid Retry and quarter-credit carry. Finite Levels 1–3 loss/win results use their existing callbacks under controlled fixture conditions. These are accounting/flow checks, not full natural goal completions.

Missing-resource failure was intentionally injected in the harness. It produced the expected retained-paid-deliveries error and kept the pending queue. A new domain session recovered one delivery exactly once, left the bank unchanged and returned to Home with one scene/output/listener. `COLD_RECOVERY.json` explicitly has `observedPlayback=false` because the CLI attached after that visit completed. Do not cite this as visually observed cold playback.

An early Frame Debugger harness trial called `Camera.Render` against the active main output and generated attachment/render-pass diagnostics. The harness was corrected to use the actual Frame Debugger window's enable/limit APIs with normal render completion. Invalid stale PausePanel exports were excluded. Those tool errors and the intentional resource fault are not hidden as production passes. The final fresh native Console has zero errors. No owner Console clear was requested.

After testing, the original owner preferences, mute, viewport preset, layout, frame cap, time scale and capture state were restored. The Editor is stopped in the original clean LoadingScene. The intake session was already Playing Home. Stopping that run was authorized. No run was resumed against the owner's restored progress.
