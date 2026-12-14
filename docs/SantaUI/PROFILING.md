# Editor profiling

Connected Unity 6000.6.12f1, Built-in/Gamma, DX11. Native 720×1280 Game view; same 150-frame recorder harness and seeded Infinity Ready state. Legacy captures use the preserved source scenes with modern bridges null. No Android build/device measurement.

| State | Draw median | SetPass median | GC median B/frame | Texture counter MiB | Canvas.BuildBatch median |
|---|---:|---:|---:|---:|---:|
| before_title_home | 17 | 4 | 8745 | 295.87 | 0 |
| after_title_home | 9 | 8 | 61325 | 349.09 | 0 |
| before_ready | 101 | 77 | 43325 | 426.85 | 0 |
| after_ready | 92 | 78 | 51665 | 449.16 | 0 |

Home and Ready draw calls fell while SetPass increased. GC allocation and loaded-texture counters increased in this repeated sample. The earlier comparable samples, retained with `_First_Comparable_Sample` names, varied in the other direction for Home; scene order, Editor caching and harness activity affect these totals. No overall GC/memory or device-speed improvement is established. Zero median batch-build time describes the sampled steady state, not all navigation frames.

Native Frame Debugger captures (event-reported draw counts; these need not equal the whole-frame Profiler counter):

- [before_title_home](Evidence/FRAME_before_title_home.json): 22 native events, 22 with actual details; draw attribution by real shader: Hidden/BlitCopy: 5; UI/Default: 15.
  UI/TMP batch-break classifications: Unknown reason.: 15 events.

- [after_title_home](Evidence/FRAME_after_title_home.json): 11 native events, 11 with actual details; draw attribution by real shader: Runner/Curved Character: 2; Runner/Curved Character Transparent: 2; UI/Default: 5; TextMeshPro/Mobile/Distance Field: 1.
  UI/TMP batch-break classifications: Unknown reason.: 6 events.

- [before_ready](Evidence/FRAME_before_ready.json): 105 native events, 105 with actual details; draw attribution by real shader: Runner/Curved Character: 4; Standard: 1; DenvzlaEstudio/Curved/CurvedSurface: 75; Skybox/6 Sided: 6; Runner/Curved Character Transparent: 2; Hidden/BlitCopy: 2; UI/Default: 13; TextMeshPro/Mobile/Distance Field: 1.
  UI/TMP batch-break classifications: Unknown reason.: 14 events.

- [after_ready](Evidence/FRAME_after_ready.json): 96 native events, 96 with actual details; draw attribution by real shader: Runner/Curved Character: 4; Standard: 1; DenvzlaEstudio/Curved/CurvedSurface: 75; Skybox/6 Sided: 6; Runner/Curved Character Transparent: 2; Hidden/BlitCopy: 2; TextMeshPro/Mobile/Distance Field: 2; UI/Default: 3.
  UI/TMP batch-break classifications: Unknown reason.: 5 events.

UI and TMP shader events are distinct from the existing curved-world/shadow events. Material changes, stencil/clip state and font passes can split batches; one atlas does not imply one draw. Source curved materials, instancing flags, shadow distance 60 and rendering pipeline were preserved.

Resource release: `FINAL_GAME_RESOURCE_RELEASE.json` reports no hidden preview camera rigs and cleared menu-owner statics. Background/cutout resources are absent in that gameplay inventory. `UI_RESOURCE_OWNER_DIAGNOSIS.json` finds no roster/board/catalog dependencies from the loaded runtime scene and no loaded authoring catalog. The Editor nevertheless retains roster/board atlas and portrait caches after both normal runtime and Editor sweeps (`EDITOR_CACHE_SWEEP.json`). Complete GPU texture unloading is therefore **not verified** in this Editor-only pass. No runtime catalog, menu panel or preview rig is kept to explain that cache retention. A clean Player/device memory measurement remains outside this task.
