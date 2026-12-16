# Motion evidence

## Production Game view

All movies use 30 successive game frames per second at normal playback. Unity Time.captureFramerate sets the simulation step to 1/30. A coroutine reads RGB24 after WaitForEndOfFrame and writes one raw frame per simulation frame. FFmpeg vertically orients the readback and encodes tagged BT.709 H.264 without padding, interpolation or audio. MP4 compression is lossy. It is not a native panel refresh benchmark. The [video register](VIDEO_REGISTER.csv) lists decoded frame counts, wall time where measured, unique source pixels and sequence gaps. Per-frame JSON beside each movie includes frame, state and pre-encode hashes. Input markers reflect injection requests. The observed clip and game state determine the result.

- [Idle and selection](Evidence/Videos/Menu.mp4) revisits identical idle phases on re-entry.
- [7](Evidence/Videos/Run70.mp4), [12.5](Evidence/Videos/Run125.mp4), [18](Evidence/Videos/Run180.mp4) and [boost](Evidence/Videos/Boost.mp4). The three normal speeds are controlled runtime values on the native controller. A supplied pickup initiates the boost. A collision can occur near the end of the cap run.
- [Lanes](Evidence/Videos/Lanes.mp4), [jumps](Evidence/Videos/Jump.mp4), [double jump](Evidence/Videos/Double.mp4), [two roll barriers](Evidence/Videos/Slide.mp4) and [chaser](Evidence/Videos/Chase.mp4). The two slide barriers are real kit prefabs positioned in the player's lane. The double jump uses the existing ability method.
- [Continuous mixed run](Evidence/Videos/Mixed.mp4) includes shield assistance after three seconds and repeated double-jump availability. The world, pickups, collisions, speeds and action rules continue to run. No cuts.
- [Eight-character inspection](Evidence/Videos/Roster.mp4) uses separate temporary inspection views and lighting during Play. The film concatenates 24 complete source-rate segments, front, side and rear. The three run segments repeat the source-rate sequence. The speed field identifies the preceding timed exercise, not the playback rate of that segment. No missing frames within shots. [Live poses](Evidence/LiveRoster/Verified/LIVE_MOTION_SAMPLES.json) include the earlier full-travel calibration exercise. Use the [controller matrix](Evidence/VERIFIED_PRODUCTION_SPEED_MATRIX.json) for the revised rates.

## Still and numeric evidence

[Still register](SCREENSHOT_REGISTER.csv) includes native resolution, panel and hashes. The corresponding capture JSON records the foreground panel, frame and safe area. Use the Air and Land PNGs together with [per-frame camera projections](Evidence/RuntimeTests/Framing.json). The static Settings warm-up renders were pixel-identical, so only one copy is included. The videos and their metadata are the motion evidence.

[Runtime tests](Evidence/RuntimeTests/) include initial failed trials. ShieldOnlyAttempt and ShieldOnlyFailure document an assisted run which ended early. SessionErrors records exceptions discovered before the startup guard. These files are historical diagnostics. The final results use [the acceptance register](EDITOR_TEST_RESULTS.csv). [Profiler files](Evidence/Profiler/) are zipped individually. Extract a .data member before opening it in Unity. Associated .status.json files describe the original recording paths. No device recordings or phone benchmarks are included.
