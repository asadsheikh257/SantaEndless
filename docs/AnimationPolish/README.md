# Santa Endless Runner · Animation polish

Unity 6000.6.12f1 Editor on Windows. Baseline f11a1dd2b6f8e7f873ed4529f96429e7bab73fe6. [Implementation](IMPLEMENTATION_REPORT.md) · [Changed files](CHANGED_FILES_REGISTER.csv) · [Preservation](PRESERVATION_REPORT.md)

**127 passed, 0 failed, 1 partial, 2 not tested** across 130 [recorded checks](EDITOR_TEST_RESULTS.csv), including repeated trials. Exact stride matching remains partial. GPU time and overdraw and mobile performance remain untested. The rendering targets were missed.

## Review the motion

[Continuous 60-second run](Evidence/Videos/Mixed.mp4) · [Double jump](Evidence/Videos/Double.mp4) · [Chaser](Evidence/Videos/Chase.mp4) · [Slides](Evidence/Videos/Slide.mp4) · [Roster](Evidence/Videos/Roster.mp4)

- [Evidence guide](EVIDENCE_INDEX.md) covers 12 final films, their fixtures and capture limits. The mixed film has 1,800 distinct consecutive frames at 30 simulated frames per second. See [movie hashes](VIDEO_REGISTER.csv) and [85 unique stills](SCREENSHOT_REGISTER.csv).
- [Camera and chaser](CAMERA_AND_CHASER_REPORT.md) covers 430 sampled frames across Infinity, NoEnemy and Levels 1–3 at three portrait sizes. [720×1280](Evidence/Screenshots/Infinity_720_Air.png) · [768×1024](Evidence/Screenshots/Levels1_768_Air.png) · [1080×2400](Evidence/Screenshots/Levels3_1080_Air.png)
- [Movement quality](MOVEMENT_QUALITY_REPORT.md) and [eight characters](CHARACTER_TEST_MATRIX.csv) cover 24 controller speed trials, six retargets per character and 80 idle returns. The bounded cadence trades stride accuracy for readable motion at speed.
- [Level finishes](Evidence/RuntimeTests/Levels.json) reached 2,067.5, 4,222.5 and 7,163.6 m at the original goals with repeated sprint and shield assistance at 10× simulation. All earned three stars. Both Next actions and [two contact, revive and retry trials](Evidence/RuntimeTests/Contact.json) ran after the last startup guard. [Play Console](Evidence/RuntimeTests/ConsolePlay.txt) reported zero current errors. [Exit](Evidence/RuntimeTests/EditorExit.txt) was stopped with a clean scene and [41 original values](Evidence/SAVE_RESTORATION_FINAL_READBACK.json) restored.

## Performance limits

[Profiling comparison](PROFILING_BEFORE_AFTER.csv) · [Allocation stacks](ALLOCATION_CALLSTACK_REGISTER.csv) · [Ten return cycles](MEMORY_RETENTION_TESTS.csv) · [Animation costs](ANIMATION_OPTIMIZATION_REPORT.md) · [Memory and rendering](MEMORY_INVESTIGATION.md)

Home median improved from 17.582 to 16.142 ms. Running median rose from 17.263 to 17.525 ms. Running mean GC fell from 24,806 to 24,606 B/frame while median GC rose slightly. Total Editor memory grew by about 145 MiB with different cache histories. The checkpoint rose from 113 to 119 draws and 526,678 to 527,055 triangles. These samples do not demonstrate an overall performance gain. No device test or build.
