# Memory ownership findings and remaining work

The historical +81.73 MiB (Stride) and +145.17 MiB (AnimationPolish) differences came from different workloads. They remain unattributed in full. No material or quality reduction was used to hide them.

The BaselineV2 fresh pre-fix Editor completed a ten-minute normal-timing speed-7 soak and twenty Home/Game/retry/Home cycles, with revive every fifth cycle. The JSON and Series.csv contain sampled counters. The warm gameplay used counter was about 1,076 MiB at the start and 1,071 MiB at ten minutes, without continuous growth in that workload. This is one baseline run, not a final comparison or proof about every retaining owner. Raw native/managed heaps were kept private; only snapshot size/success metadata is included.

Investigation found that each `script run` loads a separate helper assembly. Old helper statics retained destroyed player, game, UI and officer wrappers and prefab references. RetainedHarnessReferences.json identifies actual fields and directly reachable assets. A captured retry local also prolonged an old UI reference. This biases repeated-cycle asset ownership; do not characterize the original BaselineV2 cycle delta as a production leak.

The helper now releases Unity object statics, collider buffers and retry locals. HarnessReleaseControl.json compares clearing only helper references, then an ordinary scene round trip without forced GC or a new production unload. Total allocated fell from 1,258,615,888 to 1,187,763,044 bytes (approximately 67.57 MiB). Independently overlapping texture counters fell about 119.33 MiB and mesh counters also declined. These cannot be added into a total. This is a controlled harness-retention finding, not a production memory optimization.

BaselineV2_Controls.json alternates frozen-game profiler off/on/off/on, clearing captured history after recorded blocks. It documents measurement overhead but does not isolate all Editor/import/cache costs. No final matched fresh-process comparison, reverse-order repeat, historical 71a13a9b versus 4840b594 reproduction, complete retaining graph or unexplained-byte attribution was completed. Corrected BaselineV3/FinalV3 automation is supplied for continuation; neither phase has completed evidence in this revision.

Static enemy references and actual officers returned to zero on the brief Home smokes. That is lifecycle evidence for these sampled routes, not a general proof of no stale reference. Do not interpret overlapping reserved/used/native/graphics counters as an additive accounting of resident process memory.
