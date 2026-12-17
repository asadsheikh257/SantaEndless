# Rendering and dressed-hand corrections

Implemented and visually checked in the connected Unity 6000.6.12f1 Editor on 17 December 2026. Started from `main` at `ba34fb47701b63ff94c044ccfdb2f66a57dd8c5d` and preserved the owner's newer local work.

The six curved shaders now render through URP. Home has a real Display 1 output. Santa and all eight receiver rigs have fitted palm, fist and elbow calibration using their actual dressed meshes. All ten deliveries were recorded and inspected at normal and 2× speed.

| Review | Evidence |
|---|---|
| Implementation and remaining limits | [REPORT.md](REPORT.md) |
| Editor checks and recovery | [TEST_RESULTS.md](TEST_RESULTS.md) |
| Every house, both speeds | [PER_HOUSE_INSPECTION.csv](PER_HOUSE_INSPECTION.csv) |
| Matched rendering comparison | [RenderingComparison.jpg](RenderingComparison.jpg) |
| Native captures for all five routes | [RouteComparison.jpg](RouteComparison.jpg) |
| Continuous normal deliveries | [TenHomes.mp4](TenHomes.mp4) |
| Continuous 2× deliveries | [TenHomes2x.mp4](TenHomes2x.mp4) |
| Continuous runner, pause, revive and retry | [Gameplay.mp4](Gameplay.mp4) |
| 60 FPS capture visit and speed switches | [Visit60.mp4](Visit60.mp4), [Switches60.mp4](Switches60.mp4) |
| Capture metadata and interpretation | [VIDEO_EVIDENCE.md](VIDEO_EVIDENCE.md), [VIDEO_REGISTER.csv](VIDEO_REGISTER.csv) |
| Comparable real-time Editor measurements | [MEMORY.md](MEMORY.md), [Performance.jsonl](Performance.jsonl) |
| Owner state and private restoration | [RESTORATION.md](RESTORATION.md), [SAVE_RESTORE.json](SAVE_RESTORE.json), [PRESERVATION.json](PRESERVATION.json) |

Private native bindings, generated delivery clips and the Santa appearance overlay remain installed locally and in a separately verified private archive. They are not published as source packs. [RESTORATION.md](RESTORATION.md) explains this boundary. No Android build or device performance claim is included.

[EVIDENCE_SHA256.csv](EVIDENCE_SHA256.csv) hashes the exact repository evidence blobs. Text hashes use the existing Git line-ending normalization. Native images and video are unchanged binary captures.
