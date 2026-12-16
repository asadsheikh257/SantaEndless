# High-speed foot contact, memory and draw calls

Baseline 71a13a9b6658bfaed5a2407b91d8468075e8b6d0. Windows Unity 6000.6.12f1 Editor, Built-in, Gamma, Fantastic, 60-unit shadows, 720×1280, Santa Infinity. [Input checkpoint](Evidence/STARTING_STATE.json) and [file checks](Evidence/Check.json).

## Road contact

The animation moves the boots backwards too slowly relative to the forward controller. Speeding up the whole clip would reintroduce the excessive cadence. D3AnimationManager now uses actual root travel divided by animation cycles between samples. In normal grounded Rum it solves the supporting hip and knee rotations after animation, retaining the ankle orientation and the authored bending plane. It shortens stance at speed with a rounded release into swing. The weight ramps from zero at 7 to full at 12.5. No gameplay root translation, bone length changes, new clips, physics changes or extra Animator evaluation. It skips transitions, board, magnet, sprint and special movement. The test checks normal high speed, not a new boost animation.

[Toe results](Contact.csv) compare world forward displacement between adjacent 1/120-second simulation samples at speed 18. During central support (phase 0.40 left or 0.90 right, ±0.045, both samples in range, first half cycle excluded), Santa averaged 85.825 and 83.654 mm per step [before](Evidence/beforeProbe.json). [After](Evidence/finalProbe.json) both averaged below 0.003 mm over the same 14 pairs. All [eight selected Avatars](Evidence/Roster.json) had less than 0.02 mm maximum in these windows. Values near zero are subject to floating point precision. The intermediate [first attempt](Evidence/afterProbe.json) showed excessive right ankle lift on release. The final solve uses separate toe offsets and a softer travel limit.

An independent near-road check selects pairs by the minimum baked mesh height, irrespective of phase. At ≤1 cm the mean lower toe drift fell from 82.08 mm (28 pairs) to 0.003 mm (5 pairs). At ≤2 cm it fell from 82.66 mm (41) to 4.72 mm (14), with a 40.70 mm worst pair near the edge. Faster toe-off shortens contact. This is a forward toe test on the flat road, not a guarantee of fixed heel, lateral position, every slope or every render cadence. [Screenshots](Evidence/Screenshots/) are actual Game view frames. Run names encode catalog ID and sample number.

The [60 Hz check](Evidence/Sixty.json) held distance at 6.60 m during pause and progressed after resume. [Jump and slide](Evidence/Transitions.json) both returned to Rum. The high-speed samples retained distance from 9.30 through 23.55 m across all recorded windows. The only scoring and floor edits replace a boxed zero with null for the same next-frame coroutine yield.

## Six extra draws

[Before](Evidence/beforeDraw.json) at speed 7 and about 10 m, the frozen current pose cost 121 draws. Camera callbacks off still cost 121. Moving only the rig to the pre-offset local position took it to 115, removing three visible attachments and 336 submitted triangles. Restoring the offset restored 121. Hiding the whole chaser for diagnosis took it to 113. This reproduces the earlier six-draw delta under constant conditions. It does not reconstruct every old random frame.

The radio and its rigid antenna share a material and have no independent animation bindings in the six controller clips. [Editor authoring](Tools/Merge.cs) baked the local transform into [one shared mesh](Evidence/Merge.json), preserving all 104 vertices and 124 triangles. The prefab retains the child with its renderer disabled. No source model, shader, texture, lighting, shadow, LOD or camera changes. The [frozen A/B/A](Evidence/Radio.json) gave 121 → 119 → 121 draws with 529,017 triangles throughout. Only two RGB pixels differed by one red value [in the comparison](Evidence/Check.json). The two control images were identical. [Saved prefab retest](Evidence/finalDraw.json) gave 119 versus 115 with the old pose. The remaining four draws retain the distinct visible accessories and their passes. At speed 18 the measured median stayed at 146. No universal draw reduction is claimed.

## Matched profiling

[Per-run comparison](Profile.csv) and [native captures and analysis](Evidence/Profiler/). Seed 12345, vsync off, target 60, one warm-up then three entries per condition. The real controller ran at 18 with a fixed 1/120 simulation step for precise sampling. This is independent of wall-clock FPS. Each window began after 62 frames. Each contains 96 gameplay readings and 94 usable native frames after boundary handling. The [before](Evidence/beforeStats.json) and [final](Evidence/finalStats.json) rows contain distance, player Z, camera Z, draws, triangles, SetPass, speed and frame index. Absolute spawn positions vary by centimetres. These are matched workloads in one warm Editor. Script reload, profiler history and caches differ. No movie readback inside the profiler window. The old 7-speed CLI profiler totals use a different harness and should not be compared directly to these 18-speed measurements.

| Median of three runs | Before | Final |
|---|---:|---:|
| Median / P95 frame ms | 16.540 / 19.409 | 16.549 / 19.021 |
| Animation manager LateUpdate ms | 0.0047 | 0.0138 |
| Mean / median GC bytes per frame | 248.5 / 40 | 211.8 / 70 |
| Direct distance + floor bytes per frame | 40 | 0 |
| Draws / submitted triangles | 146 / 555,946 | 146 / 555,946 |
| Total used bytes | 2,003,950,127 | 2,089,647,225 |

Both boxed yields accounted for 1,880 bytes each in every baseline capture and disappeared in every final capture. No allocation attributed to the contact solve. Aggregate median GC rose despite lower mean and P95. Frame time is essentially flat. The leg correction has a small measured CPU cost.

## Why memory rose

[Reanalysis of the six historical captures](Evidence/HistoricalMemory.json) confirms 145.17 MiB more total used and 125.73 MiB more resident. Managed reservation rose 93.48 MiB but managed used **fell** 14.30 MiB. Textures rose 10.44 MiB, graphics 5.71 MiB and profiler used 3.54 MiB. Clips rose 384 bytes and meshes stayed flat. Reserved capacity is distinct from used memory and categories overlap. These figures cannot be added to account for the rise.

[Alternating profiler off/on trials](Evidence/FrozenMemory.json) held the runner at Z 55.82023 with time scale zero. Over 96 frames, allocated memory grew 0.13, 102.61, 0.11 and 114.15 MiB respectively. Clearing captured frames between trials brought the next starting sample back down. This shows substantial measurement overhead. Both historical conditions recorded profiles, so this does **not** establish that overhead as the entire historical difference.

The new comparison still shows +81.73 MiB total used. Managed reservation rose 28.32 MiB and managed used 4.32 MiB. The final three total-used medians declined from 2,096,072,772 to 2,083,115,106 bytes. Mesh memory rose 6,912 bytes. Material counts, live GameObject, Animator and skinned mesh counts were stable across measured warm runs. Clip and texture counters rose about 0.45 and 0.54 MiB with unchanged sources. The remainder cannot be assigned to specific native allocations from these frame profiles. No proof of a persistent player leak or total memory saving. A separate cold-process heap comparison would be needed for that attribution. No forced production collections, unloading, fidelity cuts, build, GPU or phone performance claim.

## Recovery and reproduction

[Compile](Evidence/Compile.txt), [Play Console](Evidence/Console.txt), [Editor exit](Evidence/Exit.txt), [cache verification](Evidence/CACHE_AND_SELECTION_RESTORATION.json), [41 original save values](Evidence/SAVE_RESTORATION_FINAL_READBACK.json). Earlier diagnostic attempts included a wrong CLI script mode and a missing MeshFilter on the skinned character. The corrected renderer query checks component presence. The final Console had zero errors and one warning. The [private snapshot](Evidence/Backup.txt) restored generated GDK files removed on Play exit, the original time settings and hierarchy state. No owner progress archive is published.

Tools are review copies outside Assets. Do not reuse private checkpoint paths. Lab.Compare, Lab.Probe and Lab.Draw used Temp/StrideTag for before or final. The separate Roster and Verify files have their own Lab entry points. Analyze reads extracted .data files and History reads the previous AnimationPolish running captures extracted under Temp/StrideHistory. Run report.py for the tables. Probe fields are index, normalized time, root Z/Y, Rum flag, relative Y/Z for left and right toes, feet, left thigh and shin, then left and right half mesh minima. Roster rows are phase, root Z, world toe Z pair, world toe Y pair, speed and Rum flag.
