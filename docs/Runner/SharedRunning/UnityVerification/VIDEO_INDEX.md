# Native portrait recordings

This evidence was captured in the connected Unity Editor after the final synchronized turn correction. The primary recordings use the approved gameplay camera. Each includes the actual planted turn and 30 seconds of movement at the specified physical speed. The turn ends before the forward running lead-out; world movement, scoring and the chaser begin through the real engine gate.

| Speed | FPS | Native/decoded frames | Unique decoded frames | Run frames | First turn frames | Video |
| ---: | ---: | ---: | ---: | ---: | ---: | --- |
| 7.0 | 30 | 931 / 931 | 931 | 900 | 31 | [Shared_Run_7_30fps.mp4](Videos/Shared_Run_7_30fps.mp4) |
| 7.0 | 60 | 1861 / 1861 | 1861 | 1800 | 61 | [Shared_Run_7_60fps.mp4](Videos/Shared_Run_7_60fps.mp4) |
| 12.5 | 30 | 931 / 931 | 931 | 900 | 31 | [Shared_Run_12p5_30fps.mp4](Videos/Shared_Run_12p5_30fps.mp4) |
| 12.5 | 60 | 1861 / 1861 | 1861 | 1800 | 61 | [Shared_Run_12p5_60fps.mp4](Videos/Shared_Run_12p5_60fps.mp4) |
| 18.0 | 30 | 931 / 931 | 931 | 900 | 31 | [Shared_Run_18_30fps.mp4](Videos/Shared_Run_18_30fps.mp4) |
| 18.0 | 60 | 1861 / 1861 | 1861 | 1800 | 61 | [Shared_Run_18_60fps.mp4](Videos/Shared_Run_18_60fps.mp4) |

All six final takes completed on their first attempt with contiguous native Unity frame numbers, zero dropped capture frames and no interpolated or multiplied frames. The fixed capture clock held the specified speed for repeatable inspection. Actual root distance, actions, power states and collision/pickup events are recorded in the corresponding per-frame CSV. Real-time performance was measured separately.

## Additional native recordings

| Inspection | FPS | Duration (s) | Decoded frames | Video |
| --- | ---: | ---: | ---: | --- |
| Rear and side feet at speed 18, temporary diagnostic camera | 60 | 6.00 | 360 | [FootFocus_18_60.mp4](Videos/FootFocus_18_60.mp4) |
| Actual rocket pickup, mount, flight and dismount | 60 | 21.00 | 1260 | [Power_Rocket_60.mp4](Videos/Power_Rocket_60.mp4) |
| Actual special ride, flight and recovery | 60 | 31.00 | 1860 | [Power_Special_60.mp4](Videos/Power_Special_60.mp4) |
| Actual magnet, double jump, shield, multiplier and board | 60 | 21.00 | 1260 | [Power_Buffs_Board_60.mp4](Videos/Power_Buffs_Board_60.mp4) |

The frame checks use native RGB backbuffer captures, full H.264 frame decoding, BT.709 video conversion and the Unity offline audio mixer. Each recording has a corresponding native metadata JSON, encoded verification JSON, original frame 30, decoded frame 30 and decoded review sheet. Native/decoded RGB residual values are included for the colour check. The diagnostic rear/side inspection isolates unrelated pickups and collisions for the short gait sample; the production-camera clips use actual gameplay collision and input paths.

- [Start movement before/after comparison](BeforeAfter/Intro-GroundSynchronization.jpg)
- [Decoded review sheets and actual state transitions](VideoReview/)
- [Native frame timelines](Videos/)
- [Editor performance and test results](TEST_RESULTS.md)
