# Native recordings

| Recording | Capture clock | Consecutive Unity frames | Video length | Purpose |
| --- | --- | --- | --- | --- |
| [TenHomes.mp4](TenHomes.mp4) | 30 FPS, 1× street | 5,946 | 198.2 s | Continuous ten-home route and finale |
| [Visit60.mp4](Visit60.mp4) | 60 FPS, 1× street | 1,038 | 17.3 s | Full first visit, grip, knock and departure |
| [Resume2x.mp4](Resume2x.mp4) | 30 FPS | 400 | 13.333 s | Resume at house eight, switch to 2× during knock |

Each capture reads the actual native Game view at EndOfFrame. Consecutive Time.frameCount values are recorded in the CSV. There were zero skipped Unity frames and no duplicated output frames in these takes. Raw frames are streamed to FFmpeg and tagged BT.709. The encoder uses H.264 with a controlled bitrate and a single vertical orientation correction. It does not add an image background, replace characters or alter colors through an artistic filter.

These are fixed-clock offline Editor captures. The 30 FPS full take processed faster than its playback duration. Its wall time is recorded separately in TenHomes.json. It does not demonstrate a phone or an uncapped 30/60 FPS runtime. The uncaptured Editor resource comparisons are in Matched.jsonl and Cycles.jsonl.

Unity’s offline mixer produced stereo floating-point samples at 48 kHz. Audio is muxed into the recorded frames without a replacement soundtrack. The full take’s audio spans 198.1867 seconds, within one capture frame of its video. The 60 FPS take’s mixer spans 17.28 seconds. Sample-block granularity accounts for the short final difference. Encoded metadata and non-zero waveform levels are in the corresponding *-encoded.json files.

The capture tool temporarily suppresses the Editor mute flag only after the offline mixer takes ownership, and restores the flag before releasing that mixer. System volume is unchanged. The last recording restores the original true mute state. An early muted take was rejected and replaced.

Representative handoff frames are saved separately for all ten homes. Street720.jpg, Street768.jpg, Street1080.jpg and Street480.jpg show the current native panel at the requested resolutions. The BeforeHome/BeforeRun and AfterHome/AfterRun PNGs record the original installation comparison. DisabledHome/EnabledHome and DisabledRun/EnabledRun provide the later within-process comparison with matching settings. The original runner rendering fault remains visible in these images.

EVIDENCE_SHA256.csv records both local working-file hashes and hashes of the staged Git blobs, accounting for normal text line-ending conversion. The media hashes agree across those forms.

The video frames were inspected locally with FFmpeg contact sheets and native screenshots. Audio waveform and sample timing were inspected, but audio tool playback was unavailable to the active model. Subjective audio quality is therefore unverified.
