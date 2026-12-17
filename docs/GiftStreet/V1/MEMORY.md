# Editor memory and rendering

Measurements used Unity 6000.6.12f1, Radeon RX 570, Direct3D 11, Gamma, the owner's Fantastic URP override, 720×1280, vSync 1 and a 60 FPS target after the first gameplay entry. These are Editor-wide Profiler and UnityStats figures. No device result is inferred.

The within-process comparison uses the same sample method, seed 12345, route, character, viewport and quality. It changes only the runtime permit and GiftHome component state, with an empty delivery queue. No native assets or original gameplay code are swapped.

| Window | Mean ms | p95 ms | Draws | Triangles | GC bytes/frame | Allocated MiB | Reserved MiB |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DisabledHome | 16.693 | 18.351 | 11.00 | 19,303 | 63,809 | 1036.89 | 2359.98 |
| DisabledRun | 16.666 | 18.370 | 629.14 | 530,418 | 46,158 | 1106.07 | 2359.98 |
| EnabledHome | 16.666 | 18.214 | 11.00 | 19,303 | 65,853 | 1025.99 | 2359.98 |
| EnabledRun | 16.676 | 18.105 | 629.53 | 530,448 | 46,078 | 1106.06 | 2359.98 |

Home remained at 11 draws and 19,303 triangles. The runner differed by less than one draw and about thirty submitted triangles across the sampled windows, which ended a fraction of a metre apart. Both windows retained one active camera, one listener, one scene and zero street instances. Both comparisons used the same loaded assembly count. There is no measured evidence here of a material runner cost from the inactive feature.

The lower allocated Home memory on the second window is consistent with cache cleanup. It is not presented as a feature optimization. The run's texture and RenderTexture totals are identical between disabled and enabled windows. Both windows remain close to the configured 16.67 ms cap. This does not establish uncapped CPU/GPU headroom.

The five round trips sampled 60 frames per street/return window after 32 settling frames. Home and gameplay use 90 samples. No video encoder, pixel readback or screenshots ran during these resource samples.

| Window | Mean ms | p95 ms | Draws | Triangles | GC bytes/frame | Allocated MiB | Reserved MiB |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Home | 16.679 | 18.209 | 11.00 | 19,303 | 65,772 | 1074.91 | 2352.98 |
| Street1 | 16.678 | 18.191 | 31.27 | 27,704 | 59,269 | 1106.07 | 2352.98 |
| Return1 | 16.695 | 18.285 | 11.00 | 19,303 | 64,083 | 1025.66 | 2352.98 |
| Street2 | 16.672 | 18.657 | 37.82 | 33,172 | 58,596 | 1057.63 | 2352.98 |
| Return2 | 16.667 | 18.163 | 11.00 | 19,303 | 64,939 | 1025.64 | 2352.98 |
| Street3 | 16.649 | 18.348 | 30.10 | 27,704 | 59,632 | 1057.24 | 2352.98 |
| Return3 | 16.679 | 18.077 | 11.00 | 19,303 | 64,937 | 1025.84 | 2352.98 |
| Street4 | 16.660 | 18.467 | 37.82 | 33,172 | 56,812 | 1057.35 | 2352.98 |
| Return4 | 16.680 | 18.587 | 11.00 | 19,303 | 63,573 | 1025.82 | 2352.98 |
| Street5 | 16.679 | 18.405 | 31.27 | 27,704 | 60,053 | 1056.96 | 2352.98 |
| Return5 | 16.670 | 18.505 | 11.00 | 19,303 | 64,426 | 1025.61 | 2352.98 |
| Run | 16.671 | 18.366 | 624.21 | 531,127 | 49,883 | 1116.17 | 2359.98 |

Across Return1 through Return5, allocated memory ranged from 1025.61 to 1025.84 MiB. Every return had zero monitored street materials, textures, sound clips, active shots and stage instances, with one camera/listener remaining. Texture and RenderTexture totals were stable on all five returns. The first cleanup also released prior authoring/capture cache data.

Street5 added 31.35 MiB over Return5. Its texture increase was 8.56 MiB and its RenderTexture increase was 22.22 MiB. The active street used four skinned renderers for Santa and the current resident. The other seven residents and inactive shots stayed disabled. There is one output camera and one listener. Fifty-one virtual camera objects are bound in the prefab, with only the current shot active.

The first Before/After JSON files are preserved as intake evidence. Authoring, reimports, script assemblies, RenderTexture creation and Editor caches changed between those windows. Their allocated-memory difference cannot be attributed to Gift Street. Reserved memory is the Editor allocator's retained capacity and is not a live-resource leak by itself.

GC measurements include the Editor, original UI/gameplay, the Pipeline command host and the sampling harness. They are not allocation call-stack attribution for GiftHome. The expensive frame capture loop is used only for evidence and lives outside Assets. It is absent from runtime game code. The early and final GC totals differ across Editor sessions, so no cross-session runtime allocation improvement is claimed.

The street uses one city crop and shared facade/holiday materials. Original instancing, shadow distance, audio import settings, texture GUIDs and pipeline settings remain unchanged. Automatic cleanup releases the stage and its references after Skip, Run, completion and loading failure. No speculative quality reduction was applied.
