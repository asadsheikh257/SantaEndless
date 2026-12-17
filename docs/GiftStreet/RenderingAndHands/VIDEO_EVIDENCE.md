# Fresh continuous native captures

All five MP4s are real Unity Editor Game-view output at 720×1280. The encoding flips the native readback vertically, tags the colour conversion as BT.709, and writes H.264/AAC. It does not recolour materials, replace the background, interpolate motion or assemble separate shots into a purported continuous run. Camera cuts in delivery are the existing in-game five-shot system.

| Video | Frames / capture cadence | Duration | Content |
|---|---:|---:|---|
| [TenHomes.mp4](TenHomes.mp4) | 5,873 / 30 FPS | 195.767 s | Normal automatic ten-house route and finale |
| [TenHomes2x.mp4](TenHomes2x.mp4) | 2,941 / 30 FPS | 98.033 s | Actual in-game 2× control, ten houses and finale |
| [Visit60.mp4](Visit60.mp4) | 1,030 / 60 FPS | 17.167 s | Normal first visit with final fist/wave fitting |
| [Switches60.mp4](Switches60.mp4) | 989 / 60 FPS | 16.483 s | Speed switches before, during and after transfer |
| [Gameplay.mp4](Gameplay.mp4) | 2,215 / 30 FPS | 73.833 s | Home entry, start, pause/resume, fail/revive, coins/jetpack, fail/Retry/new start and Home |

Every take has zero skipped Unity frame numbers. Its CSV records output index and real Unity frame number. [VIDEO_REGISTER.csv](VIDEO_REGISTER.csv) provides sizes, SHA-256, wall recording time and exact audio sample duration. The corresponding `-encoded.json` records amplitude measurements and file hash.

The offline mixer supplied stereo 48 kHz samples. Audio duration differs from the video by less than one capture frame. The original Editor mute setting is restored after recording. System volume was not changed. Actual samples and waveform levels were checked. Subjective listening/mastering was not performed and gameplay reaches peak 1.0. No sound source or import setting was changed.

These are fixed-clock motion records. Encoding can run faster or slower than playback time, so a 60 FPS file does not prove the Editor rendered at 60 FPS in real time. [MEMORY.md](MEMORY.md) reports independent real-time measurements without capture or probes.

The final MP4s were inspected with sampled player-view frames spanning every home at both rates, a dense first-handoff sequence and native two-sided phase views. `Inspections` contains native images and frame/elapsed metadata from the full takes. `LateInspection` contains separately labelled native replays replacing obstructed late-phase diagnostic camera views. The raw blocked images remain in their capture folders and do not constitute visual approval.

No full natural completion of finite runner level goals is represented by the brief route screenshots. Gameplay is an actual Infinity run, including a natural obstacle failure and later failure after organic jetpack pickup. Its event JSON identifies the precise control frames. `Start`/`Resume` event panel names are sampled immediately before the command, so the following completed frame proves the new panel. Final source captures were retaken after the final shader and fitting changes.
