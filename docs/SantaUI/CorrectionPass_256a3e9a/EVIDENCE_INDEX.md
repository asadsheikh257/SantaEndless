# Fresh evidence index

Historical `docs/SantaUI/Evidence/After_{HUD,Pause,GameSettings,GameUpgrades}_{width}` images shared stale pixels and are **not** valid named-state proof. The fresh captures below replace that evidence; historical files remain unchanged.

| Size | Actual state | PNG | Metadata/frame | SHA-256 |
|---|---|---|---|---|
| 720x1280 | HUD | [Native image](Evidence/Screenshots/After_HUD_720x1280.png) | [frame 9601](Evidence/After_HUD_720x1280.capture.json) | `695bec4b3229cf60f80c58e524f26c69779a32c6f00f2932b3f81ea6c1a60f58` |
| 720x1280 | Pause | [Native image](Evidence/Screenshots/After_Pause_720x1280.png) | [frame 9637](Evidence/After_Pause_720x1280.capture.json) | `b721f63cb35b02fb88e5434cb4dc187cc3e12a8ebb0768b4d07c3d69ed2ba3de` |
| 720x1280 | Game_Settings | [Native image](Evidence/Screenshots/After_Game_Settings_720x1280.png) | [frame 9985](Evidence/After_Game_Settings_720x1280.capture.json) | `3a56019ce18e356626963083bfe783725f38ae81b8be574f710ad1e8c94c11ce` |
| 720x1280 | Game_Upgrades | [Native image](Evidence/Screenshots/After_Game_Upgrades_720x1280.png) | [frame 10052](Evidence/After_Game_Upgrades_720x1280.capture.json) | `ee509c781516ef161175442573aafbbdf9ecbd97fa0cda8bdd70cc6c9670fe62` |
| 768x1024 | HUD | [Native image](Evidence/Screenshots/After_HUD_768x1024.png) | [frame 10771](Evidence/After_HUD_768x1024.capture.json) | `b090cbbbed61a83fb7277ed1d80f88e2f980452f2b23214c3c1f073fb54c31d2` |
| 768x1024 | Pause | [Native image](Evidence/Screenshots/After_Pause_768x1024.png) | [frame 10806](Evidence/After_Pause_768x1024.capture.json) | `010028a42dd108ef35215ebd9eefa80273c7b5b755a47858cf2a549d241adbcc` |
| 768x1024 | Game_Settings | [Native image](Evidence/Screenshots/After_Game_Settings_768x1024.png) | [frame 11154](Evidence/After_Game_Settings_768x1024.capture.json) | `ff4ec52d6d9ac708995645aac7d0384579099cd9846589203f5ccfe5ed3c8ba6` |
| 768x1024 | Game_Upgrades | [Native image](Evidence/Screenshots/After_Game_Upgrades_768x1024.png) | [frame 11219](Evidence/After_Game_Upgrades_768x1024.capture.json) | `5e76de08ec2178ee145d138836d9d6ccdaf0c6439926bb404951d8586f8ed9d2` |
| 1080x2400 | HUD | [Native image](Evidence/Screenshots/After_HUD_1080x2400.png) | [frame 11948](Evidence/After_HUD_1080x2400.capture.json) | `4a2280ca24d8c409a1b12c6f750bccd3a131864c005948236574df708e005377` |
| 1080x2400 | Pause | [Native image](Evidence/Screenshots/After_Pause_1080x2400.png) | [frame 11982](Evidence/After_Pause_1080x2400.capture.json) | `17b529c6f490e3c5f1d4b8ca4870378deed26cfcd65fc8f225687c3899bcb1a0` |
| 1080x2400 | Game_Settings | [Native image](Evidence/Screenshots/After_Game_Settings_1080x2400.png) | [frame 12328](Evidence/After_Game_Settings_1080x2400.capture.json) | `8a0d5be2cc21dbd53882f494b5de26914ee0e1dc92559eee5548183fb48852bd` |
| 1080x2400 | Game_Upgrades | [Native image](Evidence/Screenshots/After_Game_Upgrades_1080x2400.png) | [frame 12394](Evidence/After_Game_Upgrades_1080x2400.capture.json) | `2dc4f2e6f44da90e925989cf64741600a5eccf9f0b67b6660c02af94b6065ac3` |

Every required image was opened and visually inspected: correct named panel, thin sliders/centered knobs, legible content, fixed Back/Done actions, expected scrolling and preserved top area. Metadata and distinct hashes alone were not treated as visual proof.

## Matching native comparisons

| Before | Final/after |
|---|---|
| [Home Santa](Evidence/Screenshots/Before_Home_Santa_720.png) | [Final saved Home Santa](Evidence/Screenshots/Final_Home_Santa_720x1280.png) |
| [Characters Santa](Evidence/Screenshots/Before_Characters_Santa_720.png) | [Final saved Characters Santa](Evidence/Screenshots/Final_Characters_Santa_720x1280.png) |
| [Main sliders](Evidence/Screenshots/Before_Main_Settings_720.png) | [Main sliders](Evidence/Screenshots/After_Main_Settings_720x1280.png) |
| [Game sliders](Evidence/Screenshots/Before_Game_Settings_720.png) | [Game sliders](Evidence/Screenshots/After_Game_Settings_720x1280.png) |

Native same 720×1280 Game-view RGBA readback, Gamma pipeline, no tint/crop/recolor correction. Old bank/best values reflect explicitly protected test progress; they are not a visual-style change. Final preview key is 0.25; earlier Review1 images were 0.85 trials and are superseded by Final_* and the latest selected-character captures.

## Additional real evidence

- [Actual running Santa](Evidence/Screenshots/Final_Actual_Gameplay_Running_720x1280.png), [final normal state/owners](Evidence/FINAL_NORMAL_SMOKE.json).
- [Selected Sofia Home](Evidence/Screenshots/After_Home_Selected_1_720x1280.png), [selected Santa](Evidence/Screenshots/After_Home_Selected_0_720x1280.png), [selection/re-entry/clip identities](Evidence/PREVIEW_SELECTION_AND_REENTRY.json).
- [Safe-area/MAX/long bank](Evidence/Screenshots/After_Game_Upgrades_MAX_LongBank_SafeArea_768x1024.png), [strict layout](Evidence/After_Game_Upgrades_MAX_LongBank_SafeArea_768x1024.layout.json). Display-only text/state fixture; no upgrade data change.
- [Zero/tiny/half/full sliced bars](Evidence/Screenshots/After_Sliced_Upgrades_Zero_Tiny_Half_Full_720x1280.png), [78 edge checks](Evidence/SLICED_FILL_EDGE_CASES.json).
- [Cold failure with visible Retry](Evidence/Screenshots/Cold_Loader_Failure_Visible_Retry.png); native frame/hash and subsequent successful click are in [rollback evidence](ROLLBACK_EVIDENCE.json).
- [Unseeded fresh profile Home](Evidence/Screenshots/Fresh_Profile_Cold_Home_720x1280.png), [fresh results](Evidence/FRESH_PROFILE_RESULTS.json).
- [Full capture register](CAPTURE_REGISTER.csv), [matrix verification](Evidence/CAPTURE_MATRIX_VERIFICATION.json), [real drags/keyboard/persistence](Evidence/SLIDER_AND_LAYOUT_INTERACTIONS.json), [real taps](Evidence/REAL_SLIDER_TAPS.json), [negative assertion calibration](Evidence/ASSERTION_CALIBRATION.json).
- [Profiler archive hashes](Evidence/Profiler/RAW_CAPTURE_ARCHIVES.json), [counter comparison](PROFILING_BEFORE_AFTER.csv), [memory cycles](MEMORY_CYCLE_COUNTS.csv).

Early failed previews, rejected baseline windows, diagnostic compile/API attempts and pre-ordering-error evidence remain in Evidence with their actual command exit codes. Final acceptance uses the post-ordering Final_Order_* rechecks and final normal/error-window outputs; 48 historical/subsequent rollback records are not claimed as 48 independent acceptance cases.
