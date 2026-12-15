# Editor profiling — 15 December 2026

The safe allocation fixes are measured, small changes. These recordings do **not** establish faster phone performance or a general memory reduction. No build/device run or quality reduction was performed.

Unity 6000.6.12f1, Built-in/Gamma/DX11, Radeon RX 570, existing Fantastic quality, shadow distance 60, 720×1280 Game view, vSync 0, target 60, normal 1× clock. Santa/Infinity, seed 12345; 0.75 s Ready warm-up. Home/Ready/paused windows saved 180 frames (179 analyzed); actual running saved 120 (119 analyzed). Running used the same cached native-key avoidance driver, original collisions/health/speed and approximately 10–47 m checkpoints before and after. It did not modify distance, immunity or goals. Driver activity is harness cost, not shipped code. End checkpoints confirm Running/alive, and paused distance unchanged. Commands/checkpoints accompany every capture.

| State | Phase | CPU median ms | CPU p95 ms | Whole-Editor GC median B/frame | Editor texture counter MiB |
|---|---|---:|---:|---:|---:|
| Home | before | 17.112 | 18.47 | 62105 | 184.86 |
| Home | after | 17.108 | 17.704 | 62393 | 163.86 |
| Ready | before | 16.684 | 18.594 | 43680 | 360.99 |
| Ready | after | 16.62 | 18.982 | 35385 | 339.99 |
| Running | before | 16.629 | 19.118 | 35349 | 364.0 |
| Running | after | 16.62 | 18.741 | 35184 | 341.58 |
| Paused Settings | before | 16.65 | 18.953 | 35349 | 364.26 |
| Paused Settings | after | 16.538 | 18.646 | 35401 | 342.6 |

[Full counters/conditions](PROFILING_BEFORE_AFTER.csv) include maxima, actual collection markers, Game-view checkpoint draws and separate whole-Editor rendering counters. Do not mix those two draw/SetPass scopes: e.g. Home has 9 Game-view draws while recorded Editor counters include hundreds of Editor UI draws. GPU sample trust is **unavailable**, despite a numerical GPU Frame Time counter; it is not used for conclusions.

## Actual allocation attribution

| Source | Evidence | Correction/recheck |
|---|---|---|
| `SantaGameUI.Refresh → TMP_Text.SetText → InternalTextBackingArrayToString` | [Exact raw child stacks](Evidence/Profiler/before_Ready_Stacks.raw_stacks.json): a refresh performs 12 allocations totaling 480 B; Ready marker mean about 51 B/frame. Installed TMP source guards this backing-string synchronization with `UNITY_EDITOR`. | Cache last authoritative displayed values, goal and rounded effect time. Ready GUI marker allocation is 0 across the final 179-frame sample; [24-frame direct raw recheck](Evidence/Profiler/after_Ready_Stacks.raw_stacks.json) found zero GC children under GUI Update and controller UpdateAction. This is primarily an Editor allocation saving; player benefit is avoiding redundant TMP/layout updates, not a proven 480 B mobile saving. |
| `D3Controller.UpdateAction` boxed `yield return 0` | Native baseline marker and exact GC child stacks show 20 B each frame. | `yield return null`, same next-frame coroutine behavior. Final Ready marker is 0 B, with actual route/movement/collision/revive checks retained. |
| `OnGUI → UnityEditor.DockArea/IMGUI` | Separate GCAlloc recordings/exported stacks; e.g. Home about 53–54 KB per analyzed frame under OnGUI. | Dominant remaining Editor activity. No production rewrite or unsupported runtime attribution. |
| Other kit coroutines | Baseline/post markers show unchanged boxing in `D3GameController.UpdatePerDistance` / `D3PatternSystem.WaitCheckFloor`. | Left unchanged; tiny relative to Editor costs. No unrelated gameplay/pattern fix. |

Allocation stacks were recorded separately (24 frames) from representative timing windows. The CLI hierarchy sample-ID stack export sometimes selected an Editor node for a script marker. The direct public `RawFrameDataView.GetSampleCallstack` export uses the exact `GC.Alloc` child index and supplies the reliable attribution; both raw outputs are retained. No forced collection was added.

## Transition costs and limits

Actual post-change Home→Game and Game→Home handoffs took 3.400 s / 0.838 s in the instrumented probe. Native 300-frame recordings show CPU maxima 1448.238 ms / 467.700 ms. The largest command-dispatch/JIT frames include about 443–445 ms in Pipeline's work queue; these are harness overhead. Home→Game also recorded a 1343.1 ms presentation wait and texture uploads. Do not describe all of these as UI script cost or infer phone stall duration.

[Direct all-thread native marker export](Evidence/Profiler/TRANSITION_RAW_MARKERS.json) records `GarbageCollectAssetsProfile` once per direction: **220.784 ms / 207.939 ms**. This is the existing post-handoff asset reclamation lifecycle, which remains unchanged. Removing it could retain unloaded menu/loader art; no safe replacement/release behavior was demonstrated, so it was retained. Native managed `GC.Collect` markers occurred 4 / 2 times in those windows, totaling 24.229 / 15.449 ms; no new forced GC call was added. UI rebuild/Canvas marker exports and the three largest spike breakdowns are retained separately. Transition recordings include test-command overhead and have no matched before-transition capture; no transition-speed improvement is claimed.

Whole-Editor memory totals differ with accumulated scripts, imports, inspectors and cached assets. [Three-cycle retaining-reference study](MEMORY_RETENTION.md) separates these from stable runtime ownership. The entire managed heap, native/GPU residency and the unexplained portion of Editor cache totals were not fully attributed. No leak-free or GPU-release claim follows from object counts alone.

The only production change after these timing captures was EventSystem selection ordering on the **failure** path. It is not executed in the four normal sampled states. All affected failure paths and the final ordinary smoke were rerun on that correction; the normal profiling code/quality/assets did not change.

## Raw files and disqualified attempts

[15 verified native capture archives](Evidence/Profiler/RAW_CAPTURE_ARCHIVES.json) preserve the original `.data` bytes with SHA-256. Unzip each archive into this Profiler folder before using the analysis tools or opening it in Unity. Raw copies also remain in the private durable backup. Supported JSON exports remain directly readable here.

`before_Running` was actually Ready; `before_Running_Valid` failed before its end checkpoint. Both are **disqualified**, retained for transparency, and excluded from the table. Only `before_Running_Driven` and `after_Running_Driven` are compared. Historical handoff measurements are not this baseline. Short windows, Editor repaints, sampling and harness overhead limit statistical significance; running median 16.629→16.620 ms is effectively unchanged.
