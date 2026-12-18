# Continuous Editor recordings

Each portrait recording shows the actual 720 × 1280 production Game view and Unity mixer. These are uninterrupted visits with a fixed capture clock. Frame indices in the sidecar CSVs are zero-based. The gameplay action clock restarts at each new home. The first visit starts during the approach after dispatch. The two full tours include their finales. Bank, skip and manual confirmation taps are documented in the [regression trace](../Traces/Guards.json).

| Route or inspection | Native recording | Slower inspection | Decoded review |
|---|---|---|---|
| Gift Street, all ten, 1× | [30 FPS · 195.77 s](GiftStreet30.mp4) | | [110 samples](GiftStreet30-review.jpg) |
| Lantern Lane, all ten, 2× | [30 FPS · 104.10 s](LanternLane30.mp4) | | [110 samples](LanternLane30-review.jpg) |
| The Chens through the Riveras, 1× | [60 FPS · 38.93 s](Chens-Riveras60.mp4) | [Half speed](Chens-Riveras60-half.mp4) | [Timeline](Chens-Riveras60.csv) |
| House 7, 1× switching to 2× during contact | [60 FPS · 15.67 s](House7-switch60.mp4) | [Half speed](House7-switch60-half.mp4) | [Timeline](House7-switch60.csv) |
| Chens hands | [60 FPS](Chens-Riveras60-3-hands.mp4) | [Half speed](Chens-Riveras60-3-hands-half.mp4) | 289 frames |
| Riveras hands | [60 FPS](Chens-Riveras60-4-hands.mp4) | [Half speed](Chens-Riveras60-4-hands-half.mp4) | 289 frames |
| House 7 hands | [60 FPS](House7-switch60-7-hands.mp4) | [Half speed](House7-switch60-7-hands-half.mp4) | 205 frames |

Hand recordings show three simultaneous views from left to right. The front-oblique view shows the lower edge and the receiver approaching. The side view shows vertical clearance. The underside shows the four contact regions separated in depth. The inspection cameras follow the same parcel and start near action time 4.25 s. They stop at 9.06 s, so use the production films for the full approach, knock, retreat and departure.

The two 30 FPS route sheets use crops from the encoded MP4s in chronological order. Each row is one door. Labels are the second in that film. Use the original MP4 for the full UI and original colors. The `-encoded.json` records include FFmpeg decode counts, native-to-decoded frame 30 RGB differences and audio measurements. Raw backbuffer hashes were sampled once a second plus frame 30. Empty hash fields on intervening rows are deliberate. Frame numbers and decoded counts cover every frame. The half-speed versions are silent remuxes with doubled video timestamps. [Decoded frame hashes matched in order](HalfSpeed.json). No duplicated or generated motion frames.

## Review cues

* In Gift Street, compare the Riveras around 67.97, 68.50 and 69.03 s. Santa's white gloves move below the edge while the dark palms remain under the football box. The final wave is visible beside the face around 71.87 s.
* At the Chens, look under the toy car in the three-view recording just after 2 s. The opposite fingertips remain apart. In the combined production view the revised lift is visible from 34.8 through 35.8 s.
* In the House 7 film, watch the speed control switch during the shared hold. Santa's hands are descending by 12.73 s. The tall teddy briefly hides part of the lower face from the game angle. The side and low views show the transfer.
* On Lantern Lane, check the small teddy grip around 14.60–15.13 s. At 55.60 s the right glove turns from carry into the knock at 2×. Around 59.13 s it clears the chocolates. The last bicycle transfer is around 97.73–98.27 s.
