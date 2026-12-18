# Shared running and foot contact — native Unity implementation

Reference **9f82e1082953882acea8a717b1766affb8e1c4bd** on `codex/santa-gift-split-buy-send`. The local native Distance500 and equipment corrections were preserved in checkpoint `6cd7cc8` and merged with the supplied source handoff. Unity 6000.6.12f1 was used through the connected Editor.

## Import and graph

The requested **Santa → Gameplay → Install shared running animations** menu was executed in Edit Mode. The supplied minimal FBX metadata was upgraded through the actual ModelImporter. The installed API uses `lockRootHeightY`. The existing controller exposes a layer called CharacterAnimationGame, while its native state machine paths use Base Layer. A live state query showed that the short-name hashes work in both controllers.

| Motion | Native range | Length | Loop |
| --- | --- | ---: | --- |
| Shared_Run | 1–20 | 0.633333 s | Yes |
| Shared_TurnToRun | 1–30 | 0.966667 s | No |
| Shared_ForwardFlip | 10–28 | 0.600000 s | No |

All three imported motions have valid Humanoid source Avatars with 52 mapped human bones and zero imported average root travel. Root rotation, horizontal translation and vertical translation are baked into the pose. The source FBX bytes and source GUIDs were preserved.

Both player controllers retain Rum and all their existing action states. The normal IsMagnet blend child references Shared_Run, with a 1.50× base scale and a bounded per-avatar running cadence adjustment based on leg proportions. The existing magnet child and earlier Santa magnet presentation are retained. SantaRunIntro and SantaRunningFlip are native saved states. The flip consumes the existing JumpSpeed parameter and exits through the grounded Rum transition.

The start pose is evaluated while the existing loader covers the world. The Animator temporarily uses AlwaysAnimate during preparation, then holds its evaluated sideways pose until the actual scene handoff. The original culling mode is restored at release. The owner observed the character taking running steps while the road remained static. The first recording reproduced forward-facing strides at approximately 0.62–1.08 seconds while the movement gate was still held. The final importer retains the supplied turn's frames 1–30, ending as the body faces the road. Its native state speed is 0.93×, so the visible turn still takes about one second. Held shoe contacts are anchored, and the pivot transfers support to the lower shoe as the other foot steps. Movement, collisions, chaser, scoring and gift receipt begin through the existing engine gate once, immediately after the forward-facing transition. The original 52-frame source FBX remains intact. Pause holds the rendered pose and the loader policy is unchanged.

The legacy NoEnemy route reproduced a separate readiness failure because its serialized AutoRun value was already true. The production GameScene now holds the engine start flag on every route before world activation. A second rollback probe showed that the pool's delayed initial fade re-enabled collisions during a paused intro even though all source owners were restored correctly. Initial-load fade completion now leaves the intro gate authoritative, and recovery fades verify that they still belong to the active gameplay owner.

## Foot retargeting correction

The owner reported Santa's left boot twisting outward during gameplay. A matched live baseline at speed 18 reproduced the outward twist in the rear inspection view. Initial source playback also showed the other sole entering the road by approximately 61 mm. A neutral-Humanoid calibration removed the outward twist but left the boots pitched down. Native inspection found that the zero-muscle pose rotates Santa's anatomical foot-up axis by about 50 degrees. Several other character prefabs are serialized in a running pose.

The final calibration uses the real mesh vertices and skin bind matrices for each named Humanoid ankle, toe, knee and hip. Native measurement shows the flat dressed shoe support surfaces at the bind pose for all eight players. The eight saved player prefabs reference the same original Avatar and skin. Only their serialized visual contact calibration was authored.

The shared run continues to supply the running posture, arm swing, body motion and swing trajectory. The visual pass reconstructs the anatomical ankle/toe rotation from the actual shoe bind orientation, preserves the authored swing outside the bounded contact region, matches the support foot's fore-aft travel to actual root displacement per animation cycle, and eases into heel strike and toe-off. Each shoe uses a small sampled support envelope. The two-bone reach remains within 99.4% of the actual combined limb length. When a flat sole would otherwise be unreachable, the animated pelvis lowers by only the needed amount, capped at 85 mm. These are bone transforms; the player root, CharacterController, movement and camera are unchanged.

The prior Santa runner-only boot/coat skin and its magnet branch remain in place. The full somersault remains the supplied trimmed forward-flip motion. Full-frame inspection found the initial flip ended with the shoes around 80–102 mm above the road at physical touchdown, followed by a brief grounded blend that could penetrate the road. The final upright landing fits the lower shoe before physical contact and carries the surface constraint through the actual grounded transition into Rum. The source flight and body rotation retain their original motion. All 24 final normal/flip/normal sequences reached the same measured physical peak height and completed the grounded transition above the road.

## Native source paths

- `Assets/Runner/Characters/SharedMotion/*.fbx.meta`
- `Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller`
- `Assets/Runner/Characters/Santa/Athletic/SantaAthletic.controller`
- `Assets/Runner/Characters/Santa/Player(1).prefab` and the seven existing `Assets/3D Runner Engine/Prefabs/Character/Player(n).prefab`
- `Assets/3D Runner Engine/Scripts/Gameplay/D3AnimationManager.cs`
- `Assets/3D Runner Engine/Scripts/Gameplay/D3Controller.cs` (shared intro release guard merged with the protected prior native work)
- `Assets/Runner/Scripts/SharedRunningContact.cs`, `SantaAthleticRun.cs`
- `Assets/SantaUI/Editor/SantaSharedRunningAuthoring.cs`, `SantaSharedContactAuthoring.cs`
- `Assets/SantaUI/Runtime/SantaGameUI.cs`

## Evidence

- [Native before/after rear view at speed 18](BeforeAfter/Santa-18-rear.jpg)
- [Matching side-view boot comparison at speed 18](BeforeAfter/Santa-18-boots.jpg)
- [Native import readback](NativeImport.json)
- [Actual shoe bind-pose audit](BindPoseAudit.json)
- [Final roster contact samples](Gait/FinalSummary.csv)
- [Corrected turn and road synchronization](BeforeAfter/Intro-GroundSynchronization.jpg)
- [Verified original prefab properties](PrefabPreservation.json)
- [Protected asset and source GUID integrity](AssetIntegrity.json)
- [Restored owner progress](ProgressRestoration.json)
- [Matched Editor resource comparison](Performance/MatchedComparison.json)
- [Main verification report](TEST_RESULTS.md)

The original routine gameplay camera supplies all portrait gameplay recordings. Front, side and rear inspection cameras exist only during the isolated measurement harness. No device or Android build was performed.
