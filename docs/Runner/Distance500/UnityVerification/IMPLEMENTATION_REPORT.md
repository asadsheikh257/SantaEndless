# Distance milestones and native runner correction

Reviewed commit **9c8cac07e2aaf665820ad1dd927b0fa475aab35e** on `codex/santa-gift-split-buy-send`. Native authoring and testing used the connected Unity 6000.6.12f1 Editor, with the owner's working checkout and protected temporary preferences.

## Corrected causes

| Area | Reproduced or source finding | Native correction |
| --- | --- | --- |
| Compilation | The reviewed distance HUD produced an ambiguous integer TMP SetText overload | Select the float overload in `SantaGameUI` |
| Saved Home | An obsolete Mode control remained active in the serialized MainScene | Execute the native Save Endless-only Home authoring command, reopen the saved scene and verify the Gift Street control IDs |
| Level grid | Native text approached the rounded tile edges at the small portrait resolution | Fit the same font and sliced tile art with inset bounds, controlled autosizing and line spacing |
| All 500 complete | Home Play still selected the final completed distance target | Request ordinary Infinity after completion, retain replay of the final tile |
| Normal gait | Native retargeting mixed copied source foot effectors with independently authored leg muscle curves. Live ankle-up directions became negative and sole vertices entered the road | Keep phase-aligned generated clips and cadence, disable the competing Santa Rum foot IK, fit the two dressed legs with one bounded presentation pass using actual distance per cycle and the real ankle/toe axes |
| Boot skin | Dominant foot sole vertices still carried shin influence, moving the heel despite a stationary ankle | Save a native runner mesh copy with tapered sole weights, preserve the original FBX and its vertex positions, UVs, normals, topology and bind poses |
| Coat hem | In sampled deep knee poses the pants crossed the visible coat-trim edge | Fit the actual front/back coat UV islands and coincident pants seam, taper weight transfer upward and limit extreme swing flexion |
| Arm motion | The initial native fast run brought a swinging hand across Santa's face | Author humanoid arm and wrist channels from the real shoulder, elbow and hand orientations, retain a practical magnet grip and phase alignment |
| Rocket | The mount used a victory motion, the Any State rider transition could self-restart, and the exit reconstructed an incorrect normal speed | Blend into the existing rider motion during ascent, remove rider self-transition, retain actual rise and duration, restore the accumulated pre-ride normal speed, recover airborne until grounded |
| Special ride | Actual mount and expiry called the full revival/reset handler. The baseline special pickup speed 20 changed to 7, the root reset, and unrelated effects were cleared | Use the existing ride pause gate and resume it at the authored mount completion, preserve distance and compatible active buffs |
| Special death | A real obstacle during the special ride reached Fail with its prop still active. Revival retained 20 units/s after the special flags cleared | End active power presentation and timers on genuine failure, restore normal capped speed on actual revive |
| Board | The previous disable method could force Rum during mount, death or an aerial board collision | Keep the original no-argument method entry, use a recovery-aware internal path, reject equipment conflicts before charging a board use |
| Pause | User menu pause forced an idle transition and action timing could continue underneath. A subsequent rendered-bone probe observed 202.7 mm of limb movement and 28.34 degrees of rotation during a nominally frozen run | Freeze the existing Animator phase, slide action timer, visual presentation and exact last rendered skeletal transforms. Resume contact fitting from the frozen phase, preserving the internal mounting gate. The repeated probe measured 0 mm and 0 degrees |
| Prop visibility | Equipment meshes appeared or disappeared instantly while their HUD and Animator blended | Add a lazy mesh-only presentation sibling that shares original materials and follows the original mount. Ease over 0.16 seconds, keep the original collider, particles, target transform and duration authoritative |

## Asset and state boundaries

The Santa Avatar, rig hierarchy and original imported character files remain in place. The generated runner-only mesh has 11,461 vertices and three submeshes. The sole calibration changed 88 left and 87 right vertices. The coat calibration changed 263 vertices, including 43 coincident pants-seam vertices. Both native authoring operations measured a maximum rest-surface difference of approximately 0.00018 mm with identical positions, normals, tangents, UVs, triangles and bind poses.

The ordinary run presentation leaves the player root, CharacterController capsule, input, physics, camera, scoring and collision authority with the existing engine. All new profile and pose fixtures live outside Assets. The shared controller changes concern equipment transitions and grounding, with existing state names and action clips retained.

The saved Home and runtime tile grid reuse the existing atlas, fonts, sliced art, routes and top reservation. Normal distance selection always loads the existing Infinity world. The legacy route implementations remain available to their established callers.

The protected intake archived 1,291 targeted files and verified readback. The original hash inventory covers 2,793 files. The owner's existing local shader/material-rendering and quality configuration was used in the actual connected Editor. Those owner edits are outside this commit. The delivered `D3GameController.cs` diff stages only the normal-speed milestone handling hunk, preserving the owner's separate local surface application line.

## Native changed paths

- `Assets/SantaUI/Scenes/MainScene.unity`
- `Assets/SantaUI/Runtime/SantaMainUI.cs`, `SantaDistanceLevelMenu.cs`, `SantaGameUI.cs`
- `Assets/3D Runner Engine/Scripts/Gameplay/D3Controller.cs`, `D3AnimationManager.cs`, `D3GameAttribute.cs`, `D3GUIManager.cs`, `D3GameController.cs`
- `Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller`
- `Assets/Runner/Scripts/SantaAthleticRun.cs`, `SantaEquipmentVisuals.cs`
- `Assets/Runner/Characters/Santa/Player(1).prefab`
- `Assets/Runner/Characters/Santa/Athletic/` contains the existing native Santa controller and three regenerated runs, three phase-matched magnet runs and the runner mesh copy with its generated Unity metadata.

## Actual baked motion evidence

The probe reads real skinned boot vertices in the native game scene at 120 sampled frames per game second. The measured ground minimum and anatomical up-axis test cover both feet. Flat-contact pairs require a sole within 8 mm of the road and anatomical foot up-dot above 0.995 on adjacent frames.

| Actual speed | Reviewed sole min L/R (mm) | Final sole min L/R (mm) | Reviewed inverted frames L/R | Final inverted frames L/R | Final flat heel median L/R (m/s) |
| --- | --- | --- | --- | --- | --- |
| 7 | −14.36 / +8.50 | +4.00 / +4.00 | 18 / 36 | 0 / 0 | 0.148 / 0.149 |
| 12.5 | −26.65 / +1.26 | +4.00 / +4.00 | 15 / 37 | 0 / 0 | 0.103 / 0.164 |
| 18 | −40.82 / −9.16 | +4.00 / +4.00 | 12 / 40 | 0 / 0 | 0.246 / 0.197 |

There were 144 sampled frames per foot per speed. Final detected cadence was 2.500, 3.402 and 4.205 cycles per game second. The final measured root travel was 7.000, 12.500 and 18.000 units per game second in the steady short gait probes. Residual motion during heel strike and toe-off is expected. The broad near-road metric also includes those moving boot points.

The first offline PlayableGraph diagnostic did not advance the imported clip on the preview prefab. It is recorded as a diagnostic limitation. The subsequent direct source muscle sampling and the live retargeted gameplay captures provide the motion evidence.

- [Measured gait CSV](Gait/GaitSummary.csv)
- [Rig and boot axes before](Gait/RigBefore.json)
- [Original and calibrated mesh weight evidence](Gait/BootSkinCalibration.json)
- [Coat fit and seam evidence](Gait/CoatHemCalibration.json)
- [Phase-labelled side and front comparisons](BeforeAfter/)
