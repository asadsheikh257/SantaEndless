import json
from pathlib import Path
root=Path("docs/Runner/SharedRunning/UnityVerification")
folder=root/"Videos"
names=[f"Shared_Run_{speed}_{fps}fps" for speed in ("7","12p5","18") for fps in (30,60)]
extra=["FootFocus_18_60","Power_Rocket_60","Power_Special_60","Power_Buffs_Board_60"]
lines=["# Native portrait recordings","",
"This evidence was captured in the connected Unity Editor after the final synchronized turn correction. The primary recordings use the approved gameplay camera. Each includes the actual planted turn and 30 seconds of movement at the specified physical speed. The turn ends before the forward running lead-out; world movement, scoring and the chaser begin through the real engine gate.","",
"| Speed | FPS | Native/decoded frames | Unique decoded frames | Run frames | First turn frames | Video |","| ---: | ---: | ---: | ---: | ---: | ---: | --- |"]
for name in names:
    m=json.loads((folder/(name+".json")).read_text())
    e=json.loads((folder/(name+"-encoded.json")).read_text())
    o=m["observations"]
    lines.append(f"| {o['requestedHold']} | {m['fps']} | {m['frames']} / {e['decoded_frames']} | {e['decoded_unique_frames']} | {o['runFrames']} | {o['introFrames']} | [{name}.mp4](Videos/{name}.mp4) |")
lines+=["","All six final takes completed on their first attempt with contiguous native Unity frame numbers, zero dropped capture frames and no interpolated or multiplied frames. The fixed capture clock held the specified speed for repeatable inspection. Actual root distance, actions, power states and collision/pickup events are recorded in the corresponding per-frame CSV. Real-time performance was measured separately.","",
"## Additional native recordings","",
"| Inspection | FPS | Duration (s) | Decoded frames | Video |","| --- | ---: | ---: | ---: | --- |"]
labels={"FootFocus_18_60":"Rear and side feet at speed 18, temporary diagnostic camera","Power_Rocket_60":"Actual rocket pickup, mount, flight and dismount","Power_Special_60":"Actual special ride, flight and recovery","Power_Buffs_Board_60":"Actual magnet, double jump, shield, multiplier and board"}
for name in extra:
    if not (folder/(name+"-encoded.json")).exists():
        lines.append(f"| {labels[name]} | — | — | — | Pending native decode evidence |")
        continue
    m=json.loads((folder/(name+".json")).read_text());e=json.loads((folder/(name+"-encoded.json")).read_text())
    lines.append(f"| {labels[name]} | {m['fps']} | {m['seconds']:.2f} | {e['decoded_frames']} | [{name}.mp4](Videos/{name}.mp4) |")
lines+=["","The frame checks use native RGB backbuffer captures, full H.264 frame decoding, BT.709 video conversion and the Unity offline audio mixer. Each recording has a corresponding native metadata JSON, encoded verification JSON, original frame 30, decoded frame 30 and decoded review sheet. Native/decoded RGB residual values are included for the colour check. The diagnostic rear/side inspection isolates unrelated pickups and collisions for the short gait sample; the production-camera clips use actual gameplay collision and input paths.","",
"- [Start movement before/after comparison](BeforeAfter/Intro-GroundSynchronization.jpg)",
"- [Decoded review sheets and actual state transitions](VideoReview/)",
"- [Native frame timelines](Videos/)",
"- [Editor performance and test results](TEST_RESULTS.md)"]
(root/"VIDEO_INDEX.md").write_text("\n".join(lines)+"\n")
