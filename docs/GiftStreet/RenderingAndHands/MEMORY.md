# Comparable Editor measurements

The final-source measurement is [Performance.jsonl](Performance.jsonl). It ran in one real Editor process after shader restoration, at 720×1280, Fantastic quality, Gamma, DX11, RX 570, vSync 1 and target 60. Capture frame rate was zero. Skin probes, video encoding, side-inspection cameras and fixed capture clocks were absent. All windows retained the same 433 loaded Editor assemblies.

These counters cover the whole Editor and the async test harness. Allocation bytes are not isolated production-script allocations. Driver/FrameTimingManager GPU times are reported where available, but capped Editor timing and asynchronous GPU collection do not establish phone headroom or a GPU speedup.

| Same restored-URP pose, 180 real-time frames | Original local fitting | Corrected fitting |
|---|---:|---:|
| Mean frame ms | 16.661 | 16.673 |
| p95 ms | 17.851 | 18.272 |
| Draws/frame | 23.0 | 23.0 |
| Submitted triangles/frame | 25,011.8 | 25,011.8 |
| Whole-Editor used MiB | 1,520.187 | 1,520.142 |
| Texture MiB | 151.117 | 151.117 |
| Mesh MiB | 17.005 | 17.005 |
| RenderTexture MiB | 82.386 | 82.394 |
| Whole-Editor GC bytes/frame | 66,082 | 64,266 |

Both fitting cases use the restored shaders and the same current delivery clip set. The original fixture comes from the verified before archive. This comparison isolates the fitting/binding changes. It is not a full pre-fix-to-post-fix rendering performance comparison. Comparing fast pink-error output with correctly lit, shadowed geometry would not measure equivalent visual work. The 8 KiB RT difference is recorded without claiming a meaningful regression or gain.

Five delivery entry/cleanup cycles returned to one production MainScene, one output listener, the intended Home screen camera plus RT preview camera, and identical texture/RT resource totals each time. Returned Home texture memory stayed 142.562 MiB, RT 109.398 MiB and mesh 10.174 MiB. Used memory ranged 1,489.608–1,490.444 MiB without monotonic growth. Active-delivery used memory ranged 1,519.390–1,520.186 MiB. This short repetition found no accumulating delivery resource leak. It is not an extended soak or a heap-reference proof.

Runner windows use 40 warmup frames followed by 90 sampled Running frames. The actual speed is checked on every sample and remains exactly the requested value. Each window ends before the first obstacle rather than enabling invulnerability or altering collision.

| Verified actual speed | Mean / p95 ms | Draws | Triangles | CPU ms | Reported GPU ms | Whole-Editor GC B/frame |
|---|---:|---:|---:|---:|---:|---:|
| 7 | 16.695 / 18.249 | 1,089.97 | 534,588 | 16.701 | 0.456 | 46,824 |
| 12.5 | 16.678 / 18.816 | 1,096.14 | 540,090 | 16.655 | 0.413 | 45,409 |
| 18 | 16.651 / 19.694 | 1,104.70 | 547,184 | 16.677 | 0.611 | 40,081 |

These short matched windows establish Editor smoke coverage at all approved speeds. They are not long maximum-speed runs or mobile benchmarks. Existing geometry, lights, quality, shadow settings and material instancing flags were retained byte-for-byte.

After the subsequent three runner route windows, Home used memory was 1,541.107 MiB, 64.444 MiB above the initial Home sample. Texture memory was 219.419 MiB, 76.857 MiB above initial Home, and mesh memory was 15.331 MiB. Those samples follow different route/resource usage and include Editor caches. The five matched delivery cycles did not show that growth. It would be incorrect to attribute the end-of-session difference to new palm markers, prove it is a runtime leak, or claim all of it was reclaimed. Reserved Editor memory stayed 3,384.102 MiB throughout.

No visual-quality cut or unrelated gameplay optimization was introduced to improve counters. Restored rendering necessarily adds real lighting/shadow work relative to error pink. The native Frame Debugger exports identify actual current passes. Shader variant counts and observed warmed variants are in [SHADER_VARIANTS.json](SHADER_VARIANTS.json). No exhaustive variant warmup or build stripping test was performed.
