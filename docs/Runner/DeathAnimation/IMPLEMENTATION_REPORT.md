# Falling Back Death

The production runner uses the supplied **Falling Back Death** Humanoid motion for a fatal obstacle collision. Santa and the seven other playable characters keep their existing Avatars and root Animators.

## Native authoring

| Asset | Change |
| --- | --- |
| `Assets/Runner/Characters/SharedMotion/Falling Back Death.fbx` | Original supplied FBX, imported as a non-looping Humanoid take |
| `Assets/Runner/Characters/Santa/Athletic/SantaAthletic.controller` | Existing `Dead` state uses the new motion |
| `Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller` | Same `Dead` binding for the seven other runners |
| Eight active player prefabs | Individual, serialized floor-alignment curves |
| `Assets/3D Runner Engine/Scripts/Gameplay/D3AnimationManager.cs` | 50 ms impact transition and visual ground alignment during the existing dead state |
| `Assets/3D Runner Engine/Scripts/Gameplay/D3EnemyController.cs` | Existing side-step and idle poses clear the fallen runner's sightline after an obstacle death |
| `Assets/3D Runner Engine/Scripts/Gameplay/D3Item.cs` | A lethal moving hazard holds at the contact point during the failure presentation. Subsequent overlaps cannot damage a run that has already reached zero health. |

The original death state used the looping, 10-second `MaxFeel-Lose` clip. The supplied take is 78 source intervals at 30 FPS, or 2.6 seconds. Its original FBX SHA-256 is `6890fd583b06e2649c9c4a27a3193730903ed8ba25f7d663d948d35d885d78de`. The source file was copied byte-for-byte. The native importer generated a new GUID and a valid Humanoid Avatar.

Root rotation and translation are baked into the motion pose. The gameplay capsule remains controlled by the existing controller, including its original half-metre recoil coroutine. The impact state alone plays at 1.7x. The principal fall finishes within the existing one-second failure-panel delay on all five saved route definitions; the remaining settling movement completes under the results UI. Original running, jump, slide, equipment, menu and police-arrest state configurations are retained.

## Mesh and visibility corrections

During offline Editor sampling, differently proportioned roster models could penetrate the calibrated road plane during retargeting. The authoring tool sampled the actual dressed skin at each source frame, including both enabled skins where present. Each player receives a 79-key curve that adjusts the visual height as required by the measured lowest surface point, in the dead state and its blends. An airborne impact blends the visual pose toward the last grounded height while retaining the gameplay root/capsule. Santa's coat includes vertices weighted to Bip001 outside the pelvis hierarchy, so his complete `SantaVisual` hierarchy moves together. The other seven skins have bones within their respective pelvis hierarchies. Runtime evaluation uses the existing rig and one cached curve.

The first real recordings revealed presentation defects. The officer obscured the backwards fall, a moving vehicle could travel through the falling runner and block the camera, and lowering Santa's pelvis alone during an airborne impact stretched his root-weighted coat. The terminal-only officer step, lethal-contact vehicle hold and whole-visual alignment resolve these observed defects. Existing pursuit, collision, protection, camera, environment, active running speed, equipment, UI, gift distribution and persistent identities retain their established rules and assets.

The initial occluded frames are retained for comparison:

- [Officer occlusion](Screenshots/InitialChaserOcclusion.png)
- [Vehicle occlusion](Screenshots/InitialMovingVehicleOcclusion.png)
- [Airborne coat deformation](Screenshots/InitialAirborneCoatStretch.png)

## Review data

- [Original native graph, route delay and roster register](NativeBefore.json)
- [Saved native graph and roster register](NativeAfter.json)
- [Native graph comparison](NativeGraphComparison.json)
- [Saved bindings across five routes](RouteBindings.json)
- [Source import settings](SourceImport.json)
- [Per-character skin calibration](Calibrations.json)
- [Actual skin bone roots](VisualRoots.json)
- [Complete source-frame skin samples](CalibrationSamples.json)
- [Actual route pool inventory](InfinityPool.json)
- [Native authoring tool](Tools/NativeAuthoring.cs)
- [Editor Play Mode verification tool](Tools/PlayChecks.cs)

The two Animator controllers retain their GUIDs, parameters, other states, default states, Any State transitions and the original Dead-state transitions. Police arrest retains its separate `IsCatch` state and original motion. The eight roster Avatar/controller references and original disabled root-motion settings match the baseline.

Testing uses Unity 6000.6.12f1 and the existing connected Unity Pipeline. The installed Pipeline documentation for Editor lifecycle, script execution and capture guided the native work. The private restore point and typed profile backup are held under the project's ignored `SourceArt/DeathAnimation/LocalBackup` folder.
