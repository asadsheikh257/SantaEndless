# Gift Street hand contact and character animation

[Tests](TEST_RESULTS.md) · [Video index](Videos/README.md) · [Per-door findings](DOOR_SUMMARY.csv) · [Before and after](BEFORE_AFTER/README.md) · [Measurement method](Tools/README.md)

Reviewed [2d669b9](https://github.com/asadsheikh257/SantaEndless/commit/2d669b98909ae042a12a3f24f5489ebe5944d7d7) on `codex/santa-gift-split-buy-send`. Captured in the existing Windows project with Unity 6000.6.12f1 and both private neighborhoods installed.

## What caused the gap

The old tests could certify empty space. They checked crossings, while the grip used separate authored parcel markers and palm offsets. The resident wrists could come close to those targets without their dressed hands reaching the lower surface. The local palm axes, horizontal offset, wrist rotation and bevel all affect where the glove actually lands. Moving the IK pole alone would leave the gap.

* At the Riveras at 6.407962 s, actual skinned vertices were 1.94 and 1.33 mm from the old bounds proxy for Santa and **50.10 and 65.77 mm** for the resident. The resident's pad errors were just 12.34 and 20.97 mm. At 7.407961 s the same receiver gaps persisted with Santa already clear. [Original capture](BEFORE_AFTER/before-4.csv) · [Before](BEFORE_AFTER/before-4-7380-game.jpg) · [After](BEFORE_AFTER/after-4-7380-game.jpg)
* At the Chens at 6.417284 s the shortest original skin vertex distances to actual base-mesh triangles were 59.47 and 79.38 mm for the receiver. At House 7 at 6.404081 s they were 60.33 and 78.90 mm. No wrist-dominant palm vertex even projected onto the underside in these poses. [Chens](BEFORE_AFTER/before-skin-3.csv) · [House 7](BEFORE_AFTER/before-skin-7.csv)
* The supplied 14–15 pixel run over 42 frames is a useful visual reference. The native comparisons here use the project camera at 720 × 1280. Their measurements are in millimetres. The supplied compressed recording is not redistributed.
* The fitted fallback held free hands at world-space rest targets with a live elbow hint. During exit it also asked both arms to reach too far. At the Riveras at 6.87463 s both bends reached 0° and the directions from forearm to middle knuckle were 104.87° and 106.54°. The earlier [body review](../UnityVerification/BODY_REVIEW.md) identified the same failure pattern. The imported rigs, avatars and existing reaction clips had the motion and finger chains needed for a local correction.

## Runtime changes

Only the following scripts and the new script's Unity metadata change the game.

* [GiftStage.cs](../../../../Assets/SantaGiftStreet/Runtime/GiftStage.cs) keeps the fitted parcel independent of wrists. It uses the measured underside height, preserves a small walking bob, sends the box forward, holds the exchange until release and draws it closer to the recipient. Receiver carry is relative to body scale and turns with the actor through the backward step. A small weight transfer, lateral shift and lift accompany the existing head and shoulder reactions. Door travel, camera code and non-fitted presentation stay on their original paths.
* [GiftActor.cs](../../../../Assets/SantaGiftStreet/Runtime/GiftActor.cs) hands fitted delivery goals to the base Animator IK pass, reuses the calibrated goal frames, adds gaze from face to parcel and back and finishes the arm solve after Mecanim. The fitted delivery path bypasses the old always-on free-hand lock. It retains the original fallback for other pose callers.
* [GiftReach.cs](../../../../Assets/SantaGiftStreet/Runtime/GiftReach.cs) fits each hand using its palm basis, hand proportions and actor scale. The table corrects the wrist relative to a nominal width and depth in millimetres with separate pitch, roll and yaw. Santa's asymmetric gloves have separate fits. Receiver profiles cover the two hand topologies at the scales of all eight existing residents and their assigned gifts. Both palms and proximal fingers share the underside, thumbs cup the edges and the hands occupy opposite halves in depth. The existing finger bones are posed in the palm frame. No baked mesh query runs in the player.
* The loaded two-bone solve corrects residual reach after Mecanim distributes twist. The links keep their lengths. Lowering precedes lateral clearance, then the wrist, elbow guide and position return separately to the clip. A shoulder clearance adjustment on low free arms keeps sleeves outside the coat. Santa's left palm retains its loaded pose throughout the three knocks. The right rotates inward around the strike, returns under the near edge and later follows a bent-elbow wave arc.

[GiftTiming.cs](../../../../Assets/SantaGiftStreet/Runtime/GiftTiming.cs) and [GiftParcel.cs](../../../../Assets/SantaGiftStreet/Runtime/GiftParcel.cs) were inspected and left intact. Contact is established by 6.12 s. The receiver and Santa support together through 6.62 s. Santa lowers and retracts before the 7.10 s take. The existing 7.98 s light and confirmation, rewards, skip, manual dispatch and speed semantics remain in charge. No new ownership, parenting, save format or economy logic.

## Corrections made after testing

1. Moving the left glove under the centre for the knock drove the cuff through the parcel. Keeping its fitted grip while the right hand clears fixed that. A low pole that looked good at rest crossed the coat when the right hand returned. Loaded and relaxed pole directions now differ.
2. One Lantern Lane teddy pose had finger support without a palm patch. Moving it too far forward traded the gap for opposing-hand contact. The retested fit moves the palm to a clear edge. The final support test specifically requires wrist-dominant skin.
3. A first wave crossed a face. Moving it outward cleared the face, but a 60 FPS replay showed an abrupt straight-arm swing near the screen edge. The retake bends the elbow before lifting. At the Riveras the largest single-frame change in upper-arm angle from down during the measured lift fell from 9.38° to 2.99°. [Retest trace](Checks/WaveRetest.csv)
4. A draft compile needed the qualified `GiftTiming.Touch` reference. A duplicate helper definition in an early temporary inspection run was removed. Neither failure was used for acceptance.

## Reproduction and limits

The checkout needs the owner's fitted `Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab`, `LanternLane.prefab`, their referenced character meshes, avatars, controllers, props, materials, audio, street definitions and existing presentation approval. Keep the installed private assets and their metadata. They are outside this delivery. A clean public checkout by itself cannot replay the private fitted stages. No new model, animation import, Blender work, prefab authoring, SDK initialization or build was needed.

This is a kinematic animation fit to the installed cast and assigned parcels. Changing an avatar, costume, hand marker, scale or bevel warrants calibration again. The optional generic fallback is not certified for arbitrary new combinations. Performance, other aspect ratios and phone behavior are outside these Editor checks. See [preservation](Preservation.json) and [progress restoration](ProgressRestoration.json).
