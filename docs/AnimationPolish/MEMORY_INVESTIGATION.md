# Memory investigation

## What was measured

Unity 6000.6.12f1, Built-in, Gamma, RX 570, D3D11, Fantastic index 0, shadow distance 60, Game view 720×1280, vSync 0 and target 60. Three Home and three Santa Infinity runs per condition. Same cold entry via LoadingScene and Home → Characters → Settings → Home preparation, seed 12345 before route/retry, 7 units/s, about 10 metres at the pre-record checkpoint, same avoidance driver and CPU, rendering, memory, UI and GCAlloc capture request. Each recording saved 90 frames. Analysis omits the first partial frame. Percentiles use the sorted sample at floor((N-1) × p). Reported summaries use the median of three per-run values. Separate film runs use fixed simulation steps and are excluded.

The CLI starts recording after the checkpoint, so distance can advance slightly. Restarting Play reproduces the game load sequence but does not cold restart the Editor. The later session has additional Editor inspector, imported object, dynamic script and profiler history. Check [object bytes](PROFILING_BEFORE_AFTER.csv), GC used versus reserved and Profiler memory separately. Total Used Memory includes managed, native and Editor resources. It cannot be treated as isolated native player memory. No validated GPU timings, overdraw counter or trustworthy nonzero batch counter was available. UnityStats checkpoints are separate from whole-Editor profiler render counters. Neither measures an Android device.

## Allocation evidence

[Register](ALLOCATION_CALLSTACK_REGISTER.csv) records direct bytes attributed to the immediate parent of GC.Alloc, marker ancestry, native sample index and address count. The linked NativeAnalysis JSON includes the sampled addresses. ZIPs contain original profiler frames for symbol inspection in Unity. Totals cover the observed main and render threads. The harness records a representative stack per parent and sums direct allocation bytes independently across frames. It does not treat a parent inclusive allocation as another allocation.

OnGUI, IMGUI, profiler recording and Pipeline dispatch are prominent. Existing D3GameController.UpdatePerDistance and D3PatternSystem.WaitCheckFloor yield boxed values. Other existing events include GUI updates, pickup and coin triggers. Those systems are outside this correction. No forced GC or extra scene-unload call was added. Pipeline polling, shader import history and Editor work must not be charged to a mobile gameplay frame.

## Retention and ownership

[Ten cycles](MEMORY_RETENTION_TESTS.csv) cover all eight characters and then repeat Santa and Sofia. Each post-game Home sample follows 48 frames of settling. The scene retained two Animators with one active. Each checkpoint had one scene and no live game controller. One roster member has two skinned parts. No material named (Instance) or override controller accumulated. Loaded material counts went from 111 to 123 across the first roster sweep, then stayed at 123 on returns 9 and 10. The ten post-game endpoints held 47 clips and 22 render textures each. Total allocated memory was 1,478,089,502 bytes after cycle 1 and 1,478,238,845 after cycle 10. Individual intermediate totals fluctuated. The logging harness retains its own samples and repeatedly serializes them. The managed series is therefore not a leak-isolated metric. These observations bound the test to ten cycles.

[Scene ownership inventory](Evidence/RuntimeTests/Ownership.json) shows many building Animators with no assigned controller, including inactive pooled copies. Raw Animator counts overstate active character animation. SantaFlow unloads the old scene asynchronously and destroys the temporary transition owner. TransitionLog retains at most 200 strings. The initial loader has an existing UnloadUnusedAssets path. The player, game and enemy singletons point into scene objects. A destroyed Unity object can compare equal to null while a managed wrapper remains. The owner checks cover live objects, not every dead wrapper or native allocator. The follow changes add no static subscriptions or delayed callback. Test input delegates are unregistered or discarded at Play exit. No Unity Memory Profiler package was added and no comprehensive managed heap reference graph was collected.

## Rendering

At the eight-metre checkpoint, camera frustum bounds admitted 354 building renderers with 233,915 mesh triangles, 209 road renderers with 17,648, 20 item renderers with 10,415, one player mesh with 18,937 and two enemy renderers with 5,345. These are bounds and index counts, not shaded pixels or submitted passes. The capture lists lights, shadow casters, shared materials, instancing flags and CanvasRenderers. There was no isolated per-effect GPU timer. Additional shadow passes and UI submissions contribute to measured totals. Of 188 native materials, 121 already had instancing enabled. Flags permit batching and do not establish savings on their own. No global batching or instancing setting was changed.

The largest geometry opportunity is distant building and shadow submissions. A future separate A/B could measure building LOD and shadow caster distance against matched silhouettes. Changing those assets, reducing world detail or redesigning lighting requires separate approval. Neither the 100k triangle target nor the 100 draw target was met consistently. Phone 60/30 FPS and sustained thermals remain pending.

## Measured deltas

| Editor sample | Before | Corrected |
|---|---:|---:|
| Home median / P95 / P99 ms | 17.582 / 19.354 / 20.124 | 16.142 / 19.572 / 20.757 |
| Running median / P95 / P99 ms | 17.263 / 21.577 / 22.509 | 17.525 / 21.584 / 22.579 |
| Running mean ms | 16.655 | 16.640 |
| Main / render active ms | 16.846 / 6.263 | 17.170 / 6.288 |
| Animator update ms | 0.2669 | 0.2696 |
| Running GC mean B/frame | 24,806 | 24,606 |
| Running GC median B/frame | 26,475 | 26,583 |
| Running clip memory bytes | 7,104,324 | 7,104,708 |
| Running total used bytes | 1,853,188,806 | 2,005,406,508 |
| Running managed used bytes | 157,753,344 | 142,761,984 |
| Running managed reserved bytes | 209,702,912 | 307,728,384 |
| Game checkpoint draws / triangles | 113 / 526,678 | 119 / 527,055 |

The running median rose by 0.262 ms. D3CameraFollow.LateUpdate fell from 0.0092 to 0.0053 ms and its 0.003 ms FixedUpdate went away. The additional camera obstruction test costs about 0.0649 ms before culling and 0.0024 ms after rendering. D3AnimationManager.Update went from 0.0091 to 0.0071 ms and post-animation contact costs 0.0044 ms. The direct allocation register contains no GC.Alloc attributed to those components or the enemy controller in the corrected samples. That is a scoped observation. No broad speedup or memory reduction is established.

Total used grew by roughly 145 MiB despite only 384 bytes more on the clip counter. Managed reservation grew by about 93.5 MiB even as managed usage fell. Texture checkpoints increased about 10.4 MiB and profiler used memory increased about 3.5 MiB. These overlapping counters are not a reconciliation of all allocated pages. The remainder cannot be attributed to a specific runtime owner from these captures. The history difference prevents treating that growth as proven leakage or dismissing it as wholly Editor noise. Matched game workloads in a warm shared Editor are the extent of this comparison.
