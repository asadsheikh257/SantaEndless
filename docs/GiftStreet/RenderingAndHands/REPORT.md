# Implemented corrections

The live project used URP 17.6.0 on Fantastic quality, Gamma colour, Direct3D11 and an RX 570. The intended owner-local Fantastic pipeline and renderer data were already present. The affected shaders only had Built-in subshaders. This reproduced the pink Home Santa and almost entirely pink runner while the overlay UI remained visible.

Both supplied candidate patches were applied and adapted. The character shader hunks required manual reconciliation with the owner's existing Santa enhancement. The initial backup was verified before implementation. No checkout reset, pipeline migration, mass conversion, global serialization change or library deletion was used.

| Cause | Correction | Native evidence |
|---|---|---|
| Six curved shaders lacked a compatible URP path | Added URP subshaders and a common include while preserving names, properties, original Built-in blocks, squared curvature and the additive shader's separate deformation | [Matched Home before](MatchedBeforeHome.png), [after](MatchedAfterHome.png), [runner before](MatchedBeforeNoEnemy.png), [after](MatchedAfterNoEnemy.png) |
| Locally enhanced Santa uses private clothing, face, beard and portrait functions | Ported the existing functions into the local URP character path. Retained the local normal/fold controls, textures, alpha edges, material properties and delivery portrait path | [Final Home](FinalHome.png), [Santa preview](FinalSelectionSanta.png), [second preview](FinalSelectionSecond.png), actual delivery videos |
| Home only had a RenderTexture preview output, with its existing screen camera disabled | Enabled the existing empty Base screen camera with a zero world culling mask and solid clear. Kept its output owner active across menu panels while the existing child controls preview visibility | Native camera/listener surveys, live loading/skip/run/return checks and [MainScene authoring tool](Tools/Author.cs) |
| Old wrist targets were inside nominal parcel sides and did not represent hand skin | Measured dressed hand surfaces. Saved wrist-child palm markers with full contact frames, individual parcel contacts, torso-relative carries and elbow poles on the private prefab | [SurfaceCalibration.json](SurfaceCalibration.json), [SharedHands.jpg](SharedHands.jpg), [SharedHands2x.jpg](SharedHands2x.jpg) |
| Humanoid hand goals differ from the imported bone's frame. Reading the previous solved pose causes IK feedback | Calibrate the goal-to-bone frame once from matching evaluated poses. Solve subsequent goals from the fitted marker frame | `GiftActor.Initialize`, `OnAnimatorIK`, `LateUpdate` and continuous skin traces |
| Newly created actors had not evaluated their first supported pose before the loading cover opened | Evaluate calibration and support twice at zero delta before revealing the stage | Final normal and 2× videos start with the gift supported. Earlier failed capture metadata remains in `InitializationTrial` |
| A wrist-only knock target let the closed dressed fist pass into the door | Added a separate fitted knuckle marker and a return arc. Measured the actual 873 right-hand vertices | [KnockBefore.jpg](KnockBefore.jpg), [KnockAfter.jpg](KnockAfter.jpg), [KnockBefore.csv](KnockBefore.csv), [TenHomesKnock.csv](TenHomesKnock.csv) |
| Wave inherited an unsuitable palm orientation | Fitted the existing wave target to an upright, outward palm while retaining the delivery animation and timing | [WaveAfter.jpg](WaveAfter.jpg), both full delivery videos |

At the three original sound attacks, the first home's old fist was approximately 90–103 mm through the wood plane. After fitting, all ten homes' sampled normal-speed attack gaps are approximately 3.11–3.13 mm. The nearest 2× capture frames give 3.11–4.72 mm, with coarser temporal sampling. The actual saved prefab's onsets are 0.0649, 0.2694 and 0.5039 seconds after the 0.62-second audio start. The per-house report reads these native values rather than the fallback defaults in GiftStage. Santa's left hand remains under the parcel while the right knocks, then both hands re-establish support. Support, withdrawal and the Animator's IK weight have separate smooth envelopes.

The original shared hold at 6.12–6.62 seconds, release by 7.10, Light confirmation at 7.98, route automation, price/ledger logic, sound assets and speed control are unchanged. No new player action is required. Native cameras' poses, FOV and composition are unchanged. The sole screen-camera correction restores its output ownership.

## Changed paths

Public production changes are limited to these paths and the new evidence directory.

- `Assets/3D Runner Engine/CurvedWorld/Shaders Build-In/Curved/CurvedSurface.shader`
- `Assets/3D Runner Engine/CurvedWorld/Shaders Build-In/Curved/CurvedSurfaceAdditive.shader`
- `Assets/3D Runner Engine/CurvedWorld/Shaders Build-In/Curved/CurvedSurfaceAlpha.shader`
- `Assets/3D Runner Engine/CurvedWorld/Shaders Build-In/Curved/CurvedSurfaceUnlitAlpha.shader`
- `Assets/Runner/Shaders/CurvedCharacter.shader`
- `Assets/Runner/Shaders/CurvedCharacterTransparent.shader`
- `Assets/Runner/Shaders/SantaCurvedURP.hlsl` and its new `.meta`
- `Assets/SantaGiftStreet/Runtime/GiftActor.cs`
- `Assets/SantaGiftStreet/Runtime/GiftParcel.cs`
- `Assets/SantaGiftStreet/Runtime/GiftStage.cs`
- `Assets/SantaGiftStreet/Runtime/GiftTiming.cs`
- `Assets/SantaUI/Runtime/SantaMainUI.cs`
- `Assets/SantaUI/Scenes/MainScene.unity`

Local private native changes are the GUID-preserving `Resources/GiftStreet/Street.prefab` and fourteen existing editable `Generated/GS *.anim` delivery clips. No original FBX, PNG, material, Avatar, original runner clip, equipment, gameplay camera, physics, UI layout, catalog, economy or save implementation was changed. The native prefab and clips were saved through Editor APIs. The permit is enabled only after validation. See the verified before/after archive records and preservation inventory.

The public character shader changes were separately compiled and rendered without the private include, with zero error-pink pixels and zero shader errors. Their staged content excludes the owner's private appearance implementation. The local working versions keep that overlay and the corresponding URP include hook. The common HLSL guards private appearance calls so the public shaders remain usable on their own.

## Visual inspection and measurements

Every house was inspected at normal and 2× playback using its actual Santa/resident dressed mesh. Coverage includes all eight receiver rigs, six present designs, five reactions, both cap variants, the shortest receiver at about 1.668 m and tallest at about 1.892 m in the bind-height inventory, all five shots per home and the finale. These heights are bind-pose inventory measurements, not dynamically posed head heights.

Each full take includes continuous player output, thirteen recorded phase snapshots from both inspection directions and a complete ten-region skin trace on every non-finale frame. The normal trace has 5,707 complete samples and the 2× trace has 2,858. A further 60 FPS visit and a 60 FPS speed-switch visit include complete skin traces. Native side/reverse views show support, fingers, cuffs, withdrawal, reaction and door retreat. The continuous video was reviewed with sampled frames across every delivery and dense frames around the first transfer. This is not a claim that a human watched every encoded frame.

The raw retreat Phase 11 inspection camera could sit in the moving porch leaf. Those obstructed images are retained as raw diagnostics and do not approve a pose. Fresh native replays at both rates replace that inspection angle with cameras inside the clear porch opening. See [Retreat.jpg](Retreat.jpg), [Retreat2x.jpg](Retreat2x.jpg) and `LateInspection`, which explicitly identify replay frames separately from the continuous takes. Production cameras were never adjusted for this.

Actual positive supported hand-to-box minima include sub-millimetre clearances. The lowest Santa values across the two full takes are 0.303 mm left and 0.584 mm right. Receiver-left minimum is 1.827 mm. One resident-right oriented-box proxy flag reaches −1.412 mm in house 7's Delight reaction. That exact pose was replayed from both directions, with and without a 6 mm vertex marker. No visible hand crossing was found. See `FlagReview/House7-*`. Box proxies include space around bevels and ribbons and do not equal a triangle intersection test.

The conservative torso proxy also flags arm vertices as deep as −78.518 mm. The worst right-forearm pose and neighbouring poses were replayed on the actual dressed Santa, including isolated native views with the flagged vertex marked in red. See `FlagReview/TorsoVertex359-*`. No gross sleeve/body penetration was visible. The proxy uses maximum torso/coat radii over a range of heights, which can envelop normal underarm/inner-sleeve space. These raw negative values remain in the CSV and are not relabelled as positive clearance. The parcel-to-dressed-torso box-proxy minimum is approximately 90.97 mm.

Unity 6000.6's `BakeMesh(false)` followed by `TransformPoint` double-applied the renderer's scale on this imported Santa. The probe was adapted to `BakeMesh(true)` after a native static-mesh render comparison. [MeshBakeValidation.json](MeshBakeValidation.json) records the large false-scale mismatch and the near-identical correctly baked view. Original mesh readability/import settings were preserved. Every required region has sampled vertices.

## Rendering verification

[RENDER_CAPTURE_REGISTER.csv](RENDER_CAPTURE_REGISTER.csv) contains matching native dimensions, hashes and exact error-pink pixel counts. Home drops from 28,001 to zero. The matched NoEnemy view drops from 789,765 to zero. Fresh Santa/second-character selection and NoEnemy, Infinity and Levels 1–3 captures also have zero exact error-pink pixels. This detector is corroboration, not a substitute for native material and draw inspection.

The current `FrameDraws-*-GameplayHUD.json` and Home export come from the real Frame Debugger. They contain the URP forward, shadow and depth passes, UI/TMP and skybox, with no InternalErrorShader draw. Standard/VertexLit references in those exports are shadow-caster events. The old `*-PausePanel.json` trial exports are excluded from publication because their event data was stale. Active/generated track renderers were surveyed in the corresponding TSV files.

The purple bridge creatures seen in gameplay are source texture colours in `Assets/Art/Themes/SantaSnow/Textures/BridgesAndTunnels/Tx_Bridge(2)_Snow.png`. Their visible material uses `SEUniversalForwardOnly`. [PurpleObstacleCheck.png](PurpleObstacleCheck.png) and the material survey distinguish these preserved purple surfaces from error pink. Their texture bytes were not modified.

[FinalShaderImport.json](FinalShaderImport.json) has no shader errors. The separate [SHADER_VARIANTS.json](SHADER_VARIANTS.json) uses Unity 6000.6's three-argument native variant API. All nine surveyed shader counts completed. The warmed collection observed 23 shaders and 90 variants. No mass warmup, stripping configuration, quality setting or package was added. Real-world batching/draw costs are recorded in [MEMORY.md](MEMORY.md).

## Limits

No unresolved visible rendering or delivery-contact defect was found in the inspected native views. The probes are geometric approximations and do not prove that every triangle of cuffs, bows, cards, toys, sack and moving door is collision-free at every possible subframe. Inspection covers the specified local bindings and fixed tests.

Cold recovery's one-time ledger outcome was verified after a domain reload, but the CLI attached after its playback ended. That particular cold playback was not visually watched. Finite route win/loss accounting tests invoked existing callbacks and are not evidence of naturally playing all production level goals. Actual brief route smokes and fresh native screenshots were run separately.

Actual mixer samples and timing are present in every MP4. Subjective listening/mastering was not performed. The gameplay mix reaches a peak of 1.0. Fixed-clock 30/60 FPS captures do not establish real-time rendering performance. No phone, device or Android build was tested. Editor measurement scope is stated in [MEMORY.md](MEMORY.md).
