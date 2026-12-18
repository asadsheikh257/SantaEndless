# Editor memory investigation

## Reported 319 MiB growth

The prior native comparison recorded warm Home allocated memory of 3,310.97 MiB at the Distance500 checkpoint and 3,629.77 MiB after shared running (+318.80 MiB). These were different stages of a long-running owner Editor session. The earlier report retained total memory, graphics and selected asset counters, so a label-by-label reconciliation of that historical 318.80 MiB difference is unavailable.

This pass captured a real native allocation-area snapshot from the same long-lived owner Editor after the owner's existing run had finished. The raw snapshot remains private. [Aggregate native allocation areas](OwnerLongSession/Performance/NativeMemoryAreas.json).

The main Editor's ProfilerDriver was disabled, with its sampled frame-index difference equal to one. It retained 895.03 MiB in the native Profiling area, including 761.43 MiB attributed to ProfilerSession. The native Managers area's Mono VM entry was 2,130.19 MiB. The fresh published-version Editor snapshot, after its matched route and retry workload, reported 5.54 MiB in Profiling and 500.24 MiB in Mono VM. Native Objects roots were 256.50 MiB in the original finished-run scene and 252.41 MiB in the fresh Home scene. The owner and fresh snapshots represent different live scenes and show the dominant Editor-session consumers and the magnitude of long-process retention.

## Fresh-process methodology

A disposable local copy of the existing project was prepared from the actual owner Assets, Packages and ProjectSettings. Its distinct Editor product/company save namespace was configured through the native PlayerSettings API, verified before Play and reset between phases. The owner's local renderer edits and real scene assets were part of the copy. The public historical Distance500 checkpoint `6cd7cc8` was reconstructed only in the disposable copy from exact Git blobs. The published shared-run checkpoint was `f558976c3b35c7a418f19a53549b71d45b688cd1`. The final version uses the actual verified production changes. No owner files were reverted.

Each timed phase uses a fresh actual Unity 6000.6.12f1 Editor process after the assets for that revision have finished importing. The profile starts from saved LoadingScene and the same clean isolated progress, Santa, 720×1280 Game view, VSync 1 and target 60 FPS, D3D11/Radeon RX 570 and the existing Fantastic pipeline/quality with shadow distance 60. The three actual 30-second ordinary gameplay windows are each seeded with 12345 and hold physical speeds 7, 12.5 and 18. The short runtime fixture holds the normal speed ramp, temporarily excludes player/Item impacts and pickups, and protects the player from unrelated death. The position-driven world floor spawner, visible pooled world and chaser remain active. Actual pickups, impacts, coins, gear, lane changes, gift run-receipt ownership and UI paths are exercised separately by the normal owner-project checks.

Counters are sampled without fixed-clock recording, mesh baking, forced collection or native CPU recording in the timing windows. Each phase then performs five actual Retry/Home cycles, records the loaded resource and live/static owner checkpoints, captures a native root-area snapshot, and records separate native allocation samples where applicable. The native Unity totals, graphics driver counters, runtime-object byte estimates and native roots describe overlapping memory views.

In the matching fresh warm-Home samples, historical native Distance500 allocated 1,019.35 MiB and the published shared-running version allocated 1,015.57 MiB, a difference of **-3.79 MiB**. The graphics allocation was 248.61/248.64 MiB, with the same 37 scene renderers, 15 referenced meshes and 25 referenced materials. The reported +318.80 MiB increase did not reproduce in the fresh matched project comparison.

The measured native root differences and fresh-process control establish that long-lived Editor VM and profiler-session retention are substantial contributors to the high historical totals. The exact older 318.80 MiB increment cannot be assigned to individual native roots because paired historical native snapshots were never captured. These are Editor memory measurements. Physical phone behavior remains unverified.

## Final matched measurements

Unity's allocated-memory counter, in MiB (1 MiB = 1,048,576 bytes).

| Comparable phase | Historical native | Published shared motion | Corrected |
| --- | ---: | ---: | ---: |
| Initial warm Home | 1,019.35 | 1,015.57 | 1,028.87 |
| Mean actual ordinary running at 7 | 1,139.59 | 1,139.60 | 1,139.19 |
| Mean actual ordinary running at 12.5 | 1,144.89 | 1,144.21 | 1,144.19 |
| Mean actual ordinary running at 18 | 1,146.22 | 1,147.03 | 1,146.85 |
| Home after five actual Retry/Home cycles | 1,135.33 | 1,124.34 | 1,123.08 |
| Home immediately before the native allocation-area snapshot | 1,125.37 | 1,125.20 | 1,123.86 |

The corrected initial warm-Home checkpoint is 13.30 MiB higher than the published-version initial checkpoint. Its managed-used counter differs by 0.93 MiB and its graphics-driver counter by about 0.02 MiB. Both have 1,038 loaded Texture2D objects, the same scene-referenced mesh/material/clip counts and byte totals, and 428 loaded assemblies. The initial total reservation is about 1 MiB lower. The initial allocated difference disappears on the first matched gameplay round trip. Subsequent Home checkpoints are 0.64–1.33 MiB lower. The post-fifth-retry snapshot is 1.34 MiB lower. Owner-scene static wrappers and live gameplay owners return to the expected stable Home state. The sampled retention evidence supports stable runtime resource ownership across these five cycles.

| Actual native allocation root/category (MiB) | Historical fresh | Published fresh | Corrected fresh | Long-running owner finished run |
| --- | ---: | ---: | ---: | ---: |
| Mono VM | 500.81 | 500.24 | 500.58 | 2,130.19 |
| Profiling area | 5.63 | 5.54 | 5.04 | 895.03 |
| ProfilerSession | <0.01 | <0.01 | <0.01 | 761.43 |
| Objects area | 254.14 | 252.41 | 252.45 | 256.50 |

Exact root reports [historical](HistoricalNative/Performance/NativeMemoryAreas.json), [published](Before/Performance/NativeMemoryAreas.json), [corrected](After/Performance/NativeMemoryAreas.json), and [owner long-session](OwnerLongSession/Performance/NativeMemoryAreas.json). Raw snapshots and checksum records are retained privately. The source history for the two optimized item scripts is identical between the historical and published Git revisions.

## Real-time Editor counters

| Speed | Mean frame ms before / corrected | P95 ms before / corrected | Draws before / corrected | GC bytes/frame before / corrected |
| ---: | ---: | ---: | ---: | ---: |
| 7 | 17.48 / 16.69 | 21.93 / 21.52 | 160.7 / 159.4 | 37,387 / 41,427 |
| 12.5 | 16.72 / 16.67 | 21.87 / 21.88 | 153.9 / 153.9 | 41,571 / 44,312 |
| 18 | 16.67 / 16.68 | 21.78 / 21.88 | 154.6 / 154.6 | 43,377 / 43,291 |

The real-time 18-unit/s window has essentially the same frame time, draw count and total allocated memory. Aggregate Editor GC bytes/frame are higher in two speed windows, with a small reduction at 18. These samples include Editor and harness work, and the generated world inputs can vary slightly. The native allocation-marker control analyzes the actual corrected callbacks separately. The raw frame counters and overlapping five-metre bin comparison are available in [MatchedPerformance.json](MatchedPerformance.json).

All 14 recorded capture-condition fields match between the published and corrected fresh profiles, and between the historical and published fresh profiles. At speed 18, the 109 overlapping five-metre distance bins show 154.596/154.591 draws and 569,554/569,581 submitted triangles. Allocated-memory means in those matched bins were 1,202,754,540/1,202,585,751 bytes, and mean frame times 16.668/16.679 ms.

## Verified allocation savings

The historical checkpoint and published shared-motion revision have byte-identical Git blobs for D3Item.cs (`ad9f52f7743ff8550313ce8c50da63b21df38bb5`) and D3CoinRotation.cs (`173b58c648f514a3df169c74faed101ddd9460cb`). The historical version and corrected version both executed the same warmed native marked control against a real one-child pooled coin and nonmoving Obstacle collider.

| Native marked control (1,024 repetitions) | Original bytes / events | Corrected bytes / events |
| --- | ---: | ---: |
| HideMesh and ShowMesh pair | 65,536 / 2,048 | 0 / 0 |
| Installed coin/moving-obstacle sensor callback | 30,720 / 1,024 | 0 / 0 |

The before stack resolves the 32-byte Transform.GetEnumerator allocation and the 30-byte Component.get_tag marshalled string allocation respectively. The after control contains exactly one native sample for each marker and zero nested GC.Alloc events. Every original and corrected visibility pair ended with the real item's child visible. The recorded marker durations were 22.08/8.50 ms for the entire visibility loop and 8.59/0.75 ms for the tag loop, including profiler instrumentation. These are batched diagnostic calls, so the savings above are per 1,024 operations.

The separate ordinary-running native allocation captures contain 102 and 103 valid frames respectively. Direct D3Item.Update allocation fell from 1,472 bytes to zero and D3Item.OnTriggerEnter from 320 bytes to zero. Coin/obstacle sensor direct allocations excluding JIT fell from 804 bytes from tag strings to 160 bytes from first-use Unity GameObject wrapper lookups. The two captures each recorded 214 JIT bytes for that callback. D3Item.Start, genuine pattern generation, framework and harness allocations remain in the samples. The whole captured player-loop direct totals were 20,090 and 18,534 bytes.

Mean D3AnimationManager.LateUpdate CPU sample duration fell from 0.04818 to 0.04201 ms (102/103 samples). The native capture reported no allocation directly under the animation-manager LateUpdate in either version. Root and cadence comparisons and visual evidence establish the contact correction independently of those CPU timings.

- [Original marked control and actual resolved stack symbols](HistoricalNative/Performance/ItemAllocationControl.json)
- [Corrected marked control](After/Performance/ItemAllocationControl.json)
- [Before native running allocation trace](Before/Performance/NativeAllocations.json)
- [After native running allocation trace](After/Performance/NativeAllocations.json)
- [Actual controls and native profiles combined](MatchedPerformance.json)

The initial diagnostic using the runtime's per-thread allocation counter reported zero even on the original code. [Diagnostic](Diagnostics/HistoricalThreadAllocationCounter.json). The accepted proof uses the native ProfilerDriver raw GC.Alloc event metadata instead. The operating-system process memory property returned zero through this Unity runtime, so the report uses Unity's native allocated/graphics/root counters for comparison. No device claim is made.
