# Santa Endless Runner — Editor profiling

2026-12-12, Asia/Karachi. Reviewed/start revision `dfb1b8765e03f6db60fa0bb20df47d0eac6aca78`, existing `main`, [repository](https://github.com/asadsheikh257/SantaEndless). No reset or history rewrite.

Retained: four measured script fixes, approved BGM streaming and approved shadow distance 60. All twenty instancing flags were reverted to their exact original material bytes after inconsistent timing results. No Android build or device measurement.

## Capture conditions

Unity 6000.6.12f1; installed CLI/Pipeline 1.0.1; Built-in/Gamma; Fantastic tier 0; Android active target; Direct3D11 Editor on Radeon RX 570. Pixel lights 4, HardOnly/VeryHigh shadows, cascades 4, MSAA 4, LOD bias 2 unchanged. Shadow distance alone changes 150 → 60. Main camera FOV 60/far 90 and curved rendering unchanged. The dedicated 512×512 4×MSAA preview target remains allocated.

720×1280 reference; 1080×2400 is a separate portrait/aspect scenario, not an isolated fill-rate comparison. Game scenes retain native `D3SetFPS` target 60; quality vSync 1 and Game-view vSync false. Capture contexts and native condition readbacks record settings. Deep Profiling and profileEditor are off. Stats overlay is off on both accepted sides; a Play-layout-restored Stats-on attempt is rejected, not included as final evidence. Menu/frame-pacing differences are not treated as throughput gains.

Actual native Profiler raw CPU hierarchy/timeline samples, Rendering, Memory, GC, Physics, Animation and Audio, plus supported D3D11 GPU samples and genuine Frame Debugger events. Native frame count and game time advance. Seed 12345 before load where supported; warmed native scenes, ordinary speed 7 and matching early route windows. Effects use original pickup copies or the real selected-board control and native durations. Cached input has its own `MobilePerformance.InputDriver` marker. No heavy inventory, image encoding or Frame Debugger runs inside steady timing windows. No speed, score, health, goal or position override is used in performance captures or production completions.

Three baseline ordinary runs and alternating bounded material A/Bs check variance. Short matrix windows provide roughly 145–146 analyzed frames each; exact counts and windows are in the CSV. Startup is a separate first-120-frame scene-entry capture, not cold Editor/process startup. Empty/header-only and partial first-frame captures are excluded. Counter export uses actual category-specific numeric reads; an early zero-vertices extraction was corrected by re-reading original raw files.

Inclusive marker times overlap and are not summed as independent CPU cost. `PlayerLoop` is separated from EditorLoop, cap/vSync waits and render-thread waits. Desktop Editor/GPU values vary substantially between captures; neither these timings nor Editor process/reserved memory establish phone FPS, app RAM, power or thermal behavior.

## Exact rendering causes

The selected native baseline frame has **1,459 draw events / 736,635 triangles / 959,959 vertices**: 795 shadow draws (389,333 triangles), 597 main ForwardBase draws (295,335), 42 additional-light draws (32,835), plus preview/UI/sky. Sixteen attributed source meshes contain only 20,670 unique triangles. Repeated instances and passes create the submission multiplier. Forty-one skinned/UI/sky events (101,885 triangles) lack native object references; their shader/pass/counts remain explicit rather than inventing object attribution.

| Source / material | Pass | Native components | Draws | Submitted triangles |
|---|---|---:|---:|---:|
| `polySurface1` / `Material_modelFloor1-1.mat` | SHADOWCASTER | 365 | 365 | 26,280 |
| `polySurface1` / `Material_modelFloor1-1.mat` | FORWARDBASE | 266 | 266 | 19,152 |
| `modelFence002` / `Tx_modelFence1-1.mat` | SHADOWCASTER | 173 | 173 | 21,798 |
| `modelFence002` / `Tx_modelFence1-1.mat` | FORWARDBASE | 147 | 147 | 18,522 |
| `modelB001` / `Tx_modelB001 2.mat` | SHADOWCASTER | 32 | 32 | 9,600 |
| `modelB001` / `Tx_modelC1-1.mat` | SHADOWCASTER | 29 | 29 | 84,332 |
| `Gravestone01` / `Gravestone02_Tex 1.mat` | SHADOWCASTER | 27 | 27 | 28,404 |
| `Coin` / `Coin-Coin.mat` | SHADOWCASTER | 25 | 25 | 1,100 |
| `modelB001` / `Tx_modelC1-1.mat` | FORWARDBASE | 25 | 25 | 72,700 |
| `Coin` / `Coin-Coin.mat` | FORWARDBASE | 22 | 22 | 968 |

[Full ranked contributor CSV](RENDER_CONTRIBUTORS.csv), [native event attribution](Evidence/RENDER_ATTRIBUTION.json), [actual selected Frame Debugger](Evidence/FrameDebug_ordinary_objects_before.json). These include scene, hierarchy/native component IDs, source asset/material/shader, source/submesh counts, event indices, cause and proposal. Generated track objects lack PrefabUtility links; their real source mesh/material paths are resolved. Recycled siblings can share a hierarchy path, so instance counts use native component IDs. Behind/distant objects still cast shadows; this alone does not authorize removing them. Four configured cascades do not imply four draws for every mesh; a bounded single-cascade diagnostic made no difference in this frame.

Real batch-break reasons included 1,272 instancing-disabled events, 47 material changes, 42 multiple-forward-light events and 26 differing lights. Broad instancing gave 1,459 → 178 draws with identical triangles and zero pixel difference, but repeated CPU/GPU measurements failed to establish a reliable overall benefit; all twenty original binaries were restored. Experimental 166/178-draw figures are not delivery results. [Decision](Evidence/FINAL_INSTANCING_DECISION.json).

The hidden preview camera accounted for exactly **6 draws, 5 SetPass, 37,874 triangles and 22,922 vertices** in a frozen isolation with **zero changed pixels**. Its new visibility gate retains the target, actor, fit and existing culling behavior. Loaded Animator totals include inactive/no-controller components; active controlled Animators and visible skins are separately listed in memory samples. Santa remains 11,461 vertices / three submeshes / 77 bones. No gameplay animation or skinning implementation change.

Shield/magnet transparency is checked with native event-tail captures and bounded renderer isolation, separately from timing. Low triangle count and pixel coverage alone do not establish low overdraw/GPU cost. No effect visibility, density, sorting or lighting change is retained.

## Approved shadow tradeoff

Only shadow distance changes. Identical paused world, camera and pose are verified with zero-pixel A/A controls; Animator/camera-follow freezing is diagnostic-only and restored in finally. These are render-count/pixel comparisons, not steady timing results.

| Route | Draws 150 → 60 | Triangles 150 → 60 | Different pixels A/A / A/B |
|---|---:|---:|---:|
| GameSceneinfintyRunner | 1446 → 1140 | 704,908 → 565,111 | 0 / 3877 |
| GameSceneNoEnemy | 1394 → 1097 | 628,115 → 499,781 | 0 / 2503 |
| GamePlayCurvedVariant1 | 1427 → 1121 | 677,985 → 523,630 | 0 / 2937 |
| GamePlayCurvedVariant2 | 961 → 640 | 213,104 → 149,838 | 0 / 11921 |
| GamePlayCurvedVariant3 | 1415 → 1111 | 649,422 → 500,830 | 0 / 3101 |

[Native five-route trial](Evidence/SHADOW_STABLE_TRIAL_ROUTES.json), [pixel comparison](Evidence/SHADOW_STABLE_PIXEL_COMPARISON.json), [moving checks](Evidence/QUALITY60_MOTION_CHECKS.json). Near Santa/road/hazards remain readable; distant shadow fade/precision changes are the approved visible tradeoff. SetPass increases in some cases; it is not hidden. Moving normal and existing-maximum-speed readability is a separate three-second stress fixture that restores current speed, not a production progression test. Native timing captures keep original gameplay speed.

## CPU and allocation

| Actual main-thread marker | Median self ms before → final | Direct allocated B / analyzed frame before → final |
|---|---:|---:|
| `D3Item.MovingItem() [Coroutine: MoveNext]` | 0.167 → 0.13 | 1,960 → 0 |
| `D3GUIManager.Update()` | 0.084 → 0.025 | 1,390 → 8.384 |
| `D3ADSManager.Update()` | 0.31 → 0.002 | 64 → 0 |

`D3Item.MovingItem` boxed an integer every resumed frame; `yield return null` keeps next-frame behavior without that boxing. `D3GUIManager.Update` repeatedly formatted unchanged displayed values; cache invalidation covers load/restart and never resets authoritative scoring. `D3ADSManager.Update` searched the scene every frame for an absent title controller; existing scene-owned singletons remove those arrays/searches. SDK callbacks/rewards are untouched.

Native hierarchy exports retain self/inclusive time, calls, direct GC, main/render top markers and worst-frame spikes, including instantiation/chunk activity, coroutines, UI, physics and animation. Startup and scenario p95/max remain visible; remaining transient allocations and Editor/Profiler overhead are not claimed eliminated.

## Before / final scenarios

Medians below; full n/min/median/p95/max/mean, SetPass/vertices, GPU, CPU main/render, physics/memory and exact frame/time/distance/speed windows are in [BEFORE_AFTER.csv](BEFORE_AFTER.csv). Route/spawn/timing variance remains; the frozen A/Bs isolate causal render changes.

| Scenario / width | Frames before/after | Draws | Submitted triangles | PlayerLoop ms | Total GC B/frame |
|---|---:|---:|---:|---:|---:|
| Menu 720 | 145/146 | 8 → 8 | 590 → 590 | 0.876 → 1.022 | 496 → 368 |
| Hero 720 | 145/146 | 63 → 62 | 19,957 → 19,965 | 1.9 → 1.717 | 432 → 368 |
| Ordinary 720 | 145/146 | 1,456 → 1,147 | 745,595 → 566,576 | 5.858 → 5.055 | 3,970 → 496 |
| Ordinary 1080 | 145/146 | 1,355 → 1,055 | 705,069 → 529,782 | 6.143 → 5 | 2,626 → 500 |
| Chaser 720 | 145/145 | 1,459 → 1,152 | 745,186 → 566,966 | 6.159 → 5.078 | 3,970 → 466 |
| Crowded 720 | 145/145 | 1,429 → 1,121 | 796,991 → 611,760 | 6.072 → 5.198 | 1,524 → 504 |
| Shield 720 | 145/145 | 1,464 → 1,157 | 747,269 → 568,578 | 6.135 → 5.313 | 4,020 → 550 |
| Magnet 720 | 145/145 | 1,463 → 1,156 | 746,069 → 567,192 | 6.226 → 5.531 | 4,044 → 570 |
| Board0 720 | 145/146 | 1,467 → 1,155 | 743,582 → 567,648 | 6.42 → 5.238 | 3,970 → 1,844 |
| Board1 720 | 145/146 | 1,466 → 1,155 | 744,094 → 567,754 | 6.362 → 5.35 | 3,970 → 1,844 |
| Board2 720 | 146/145 | 1,468 → 1,156 | 745,108 → 568,743 | 6.418 → 5.196 | 3,970 → 1,844 |
| Board3 720 | 146/146 | 1,467 → 1,156 | 748,820 → 572,652 | 6.345 → 5.543 | 3,970 → 1,844 |
| Board4 720 | 145/146 | 1,468 → 1,156 | 743,901 → 567,860 | 6.491 → 5.324 | 3,970 → 1,844 |
| Board5 720 | 145/145 | 1,467 → 1,155 | 744,306 → 568,107 | 6.349 → 5.33 | 3,970 → 1,844 |
| Board6 720 | 145/145 | 1,466 → 1,155 | 743,239 → 566,806 | 6.4 → 5.613 | 3,970 → 1,844 |
| Board7 720 | 145/145 | 1,467 → 1,156 | 743,774 → 567,736 | 6.31 → 5.348 | 3,970 → 1,844 |
| Board8 720 | 145/146 | 1,467 → 1,155 | 743,995 → 568,086 | 6.331 → 5.435 | 4,044 → 1,844 |
| Board9 720 | 145/146 | 1,467 → 1,155 | 744,136 → 568,128 | 6.423 → 5.34 | 3,970 → 1,802 |
| Bike 720 | 145/145 | 1,522 → 1,198 | 740,493 → 575,377 | 6.775 → 5.721 | 5,582 → 3,380 |
| Jetpack 720 | 146/146 | 449 → 351 | 204,928 → 137,900 | 4.548 → 3.686 | 2,114 → 1,876 |
| Variant2 720 | 146/146 | 975 → 651 | 252,136 → 158,946 | 5.161 → 4.229 | 2,034 → 524 |
| Variant3 720 | 145/146 | 1,426 → 1,120 | 701,374 → 514,455 | 5.372 → 4.344 | 2,034 → 524 |
| Startup 720 | 118/118 | 12 → 12 | 36 → 36 | 5.066 → 4.235 | 3,526 → 3,492 |

`retained60_*` is final; `delivered_*` is intermediate code/music with shadow 150; `after_*` and paired material captures are rejected/diagnostic instancing. No FPS-cap change, fewer spawned obstacles or lower resolution is counted as an optimization.

## Memory and audio

Approved BGM Streaming reduces native loaded `bgm - Bounce_It.wav` size **33,201,857 → 205,133 bytes**, saving 32,996,724 bytes (31.47 MiB). Source WAV/identity, Vorbis/quality/sample rate/mono settings are unchanged. Actual output RMS/progression, start/restart and native 172.92-second loop checks pass; original Editor master mute restored. Phone decode/IO/latency remains unverified.

| Largest loaded object before | Type | Native MiB | Asset / ownership |
|---|---|---:|---|
| `TempBuffer 1791 720x1280` | RenderTexture | 45.70 | `native transient / Editor resource` |
| `Shadowmap` | RenderTexture | 32.00 | `native transient / Editor resource` |
| `bgm - Bounce_It` | AudioClip | 31.66 | `Assets/3D Runner Engine/Audio/bgm - Bounce_It.wav` |
| `GizmoIconAtlas_pix32` | Texture2D | 21.33 | `native transient / Editor resource` |
| `Portrait` | Texture2D | 12.82 | `Packages/com.unity.ads/Editor/Assets/Portrait.png` |
| `Landscape` | Texture2D | 12.82 | `Packages/com.unity.ads/Editor/Assets/Landscape.png` |
| `GUIViewHDRRT` | RenderTexture | 12.74 | `native transient / Editor resource` |
| `GameView RT` | RenderTexture | 10.55 | `native transient / Editor resource` |
| `Shadowmap` | RenderTexture | 8.00 | `native transient / Editor resource` |
| `PlayerView` | RenderTexture | 7.00 | `Assets/3D Runner Engine/Resources/UIManagerBackup/PlayerView.renderTexture` |
| `D3LOGO3Dengine` | Texture2D | 5.60 | `Assets/3D Runner Engine/Resources/Img/D3LOGO3Dengine.png` |
| `BG2` | Texture2D | 5.41 | `Assets/3D Runner Engine/Demo Assets/New Gui/BG2.png` |

Editor gizmo/ads-editor imagery, Game-view/UI targets and game-owned objects are distinguished in full native loaded-asset/type inventories; these are not all Android app assets. Importer Read/Write, render targets, transient material instances, audio, active Animators and skins are recorded. No texture/detail reduction, new material cloning or forced GC/unloading is retained.

| Phase / point | All loaded Editor objects | Material/mesh/RT counts | Managed used MiB | Native used/reserved MiB |
|---|---:|---:|---:|---:|
| before/warmed | 63,308 | 163/68/18 | 149.3 | 1314.7/3371.0 |
| before/endurance_60 | 63,572 | 163/68/18 | 156.3 | 1352.0/3371.0 |
| before/endurance_120 | 63,568 | 163/68/18 | 159.1 | 1352.3/3371.0 |
| before/endurance_180 | 63,577 | 163/68/18 | 158.2 | 1352.6/3371.0 |
| before/endurance_240 | 63,568 | 163/68/18 | 161.4 | 1351.6/3371.0 |
| before/endurance_300 | 63,568 | 163/68/18 | 158.6 | 1349.8/3371.0 |
| before/endurance_final | 63,568 | 163/68/18 | 160.7 | 1349.8/3371.0 |
| retained60_final/warmed | 63,349 | 164/68/17 | 127.9 | 1400.9/3383.1 |
| retained60_final/endurance_60 | 63,625 | 164/68/17 | 137.4 | 1439.2/3383.1 |
| retained60_final/endurance_120 | 63,621 | 164/68/17 | 141.4 | 1439.2/3383.1 |
| retained60_final/endurance_180 | 63,621 | 164/68/17 | 142.6 | 1439.6/3383.1 |
| retained60_final/endurance_240 | 63,621 | 164/68/17 | 140.6 | 1446.1/3383.1 |
| retained60_final/endurance_300 | 63,621 | 164/68/17 | 144.6 | 1445.0/3383.1 |
| retained60_final/endurance_final | 63,621 | 164/68/17 | 146.9 | 1445.0/3383.1 |

Baseline and final retained runs each accrue at least 300 living, unpaused active seconds; native result/revive gaps are separate. Final five menu/game/restart cycles wait for actual new player/loading/fade and positive running distance. Earlier cycle attempts sampled Ready after an early Start and are not running-cycle proof. Earlier `after_final` endurance still had experimental material flags and is only an intermediate memory observation. No monotonic growth claim is inferred from one reserved-memory figure; object/pool/type histories and bounded duration are explicit.

Native Process access returned zero and is treated as unsupported. External actual Editor PID 7572 snapshots include complete Editor/Profiler overhead. Diagnostic inventories/JSON and dynamically loaded helper assemblies themselves allocate; these are outside steady samples and not phone app RAM.

## Preservation and limits

All six intended production paths are listed in the implementation report. Approved FBX/five PNGs, root/Avatar/controller/38 clips/cadence, physics, cameras, scenes/chunks/obstacles, curved shaders, lighting except approved shadow distance, saves/economy/SDK/analytics and packages are preserved. Native save serialization side effects were restored from the fresh verified backup with current-hash guards; final byte verification is linked in the implementation report. No newer/unrelated work is staged.

No Android build, phone FPS/RAM/thermal/IO claim, pipeline migration, package update or model/rig/detail change. A 60 FPS mobile target remains unverified. Remaining render geometry/shadow work and transient spikes are measured evidence for a later decision, not an automatic authorization to reduce content or quality.

## Final event reconciliation and full-thread data

The separate final native frame has **1,130 draws / 552,512 submitted triangles**, including **481 shadow draws / 230,520 shadow triangles**. Its exact [final contributor CSV](RENDER_CONTRIBUTORS_retained60.csv) and [event attribution](Evidence/RENDER_ATTRIBUTION_retained60.json) account for 32 events / 52,895 triangles with unavailable object references. This frame and the baseline attribution are separate native frames with route/pose variance; their difference is not substituted for the identical-world frozen A/B.

[All-thread self-time CSV](CPU_THREADS.csv) and native [before](Evidence/before_Ordinary_720_AllThreads.json) / [final](Evidence/retained60_Ordinary_720_AllThreads.json) cover **123 / 108 available threads**, including actual worker samples and sample start/duration/depth intervals in each worst PlayerLoop frame. Idle/semaphore time dominates many background threads and is explicitly classified. Parallel worker durations are not summed as frame duration. Large EditorLoop/RenderLoop self buckets include uninstrumented/pacing time; they are not claimed as active game CPU savings. Native render-thread shadow-job mean self time is approximately 0.917 → 0.602 ms, while Profiler parsing/counter/query work remains diagnostic overhead. Animation/physics jobs are retained in the raw data; no rig, skinning or physics optimization is inferred from component counts.

Three final ordinary samples have PlayerLoop medians **5.055 / 5.238 / 5.219 ms** and total GC medians **496 / 500 / 500 B/frame**, versus the reference baseline **5.858 ms / 3,970 B/frame**. Baseline repeat summaries also show substantial Editor frame-pacing variance; these are relative Editor observations, not a desktop-to-phone FPS forecast.

Control-checked effect renderer omission removes **2 / 2 / 3 / 4 draws** and **1,536 / 376 / 4,330 / 4,192 submitted triangles** for shield/magnet/bike/jetpack in their respective frozen contexts. [Stable isolation](Evidence/STABLE_EFFECT_ISOLATION.json), [pixel controls](Evidence/STABLE_EFFECT_PIXEL_COMPARISON.json), and actual native effect-event tails are retained. Initial unfrozen on/off totals changed with settling and are not used as causal costs. These totals do not measure fragment overdraw or establish a cheap GPU effect; no production effect change is retained.

Final endurance completed **300.01650 active / 307.052 wall seconds**, with **2 native paid revives**. Corrected five running-restart snapshots each contain positive distance and identical loaded-object/material/mesh/target counts (63,335 / 162 / 68 / 17). This bounded observation does not prove every leak absent. [Endurance](Evidence/retained60_final_Five_Minute_Endless.json), [cycles](Evidence/retained60_final_Repeated_Cycles.json).

Capture-version limit: the final review added only the deferred-player board-text initialization guard after the timing captures. It is separately compiled and tested on actual configured Editor components; steady-state cached formatting is unchanged. Startup/other profile rows are measured before that guard and are labeled accordingly, not invented exact-code recaptures.
