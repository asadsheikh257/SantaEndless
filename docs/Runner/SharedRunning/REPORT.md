# Supplied running animation integration — SantaEndless

Base reviewed: 9c8cac07e2aaf665820ad1dd927b0fa475aab35e. Owner confirmed alternating the regular jump and forward flip, beginning with the original jump; preserve the equipped double jump and existing equipment poses.

## Actual source inspection

All three supplied FBXs imported into Blender 4.3.2 as animation-only Mixamo-compatible armatures with the same 65 named bones and 30 FPS samples; no mesh was supplied in these files. The existing Santa and seven selectable character meshes/avatars remain authoritative.

| Source motion | Samples / duration | Measured original net planar hip travel | Selected use |
|---|---:|---:|---|
| Running (1).fbx | 20 / 0.6333 s | 3.4331 m | Repeating normal run; identical endpoint orientations |
| Turn To Running (1).fbx | 52 / 1.7 s | 2.9113 m | Single side-facing turn into road, then run |
| Running Forward Flip (1).fbx | 34 / 1.1 s | 4.0429 m | Optional airborne forward somersault, alternating with original normal jump |

The turn is about a quarter-turn, not a 180-degree turnaround. Rotate the derived turn source +90 degrees around Blender world Z so the last running direction aligns with the regular clip's travel direction. Normal gameplay root never rotates away from the road. The clip visibly starts sideways. The flip has an inverted pose, not ordinary jumping; use its measured takeoff-through-landing segment (source frames 10–28) and preserve the existing physics-controlled jump. Non-mag­net normal jumps alternate original, flip, original, flip. Double jump unchanged. Flip is not used while magnet, board, rocket or special ride owns the pose.

## Derived assets and verification

The three derived in-place FBXs are under Assets/Runner/Characters/SharedMotion. Originals remain unchanged in the owner's uploaded files. The Blender preprocessing source is normalize_fbx.py (run with the owner's original directory and desired output folder). It removes authored forward hip translation, aligns the turn's final direction to the run, and removes the flip's duplicate airborne elevation while preserving limb motion, bind structure and crouch/landing. There is no mesh or external artwork. Re-imported each final FBX in Blender; all 65 bone names and sample counts match the source. Net planar endpoint travel is below 0.0001 m in all three. Across sampled joint rotations, worst normalized quaternion orientation error was below 0.002 degrees after compensating for the intentional turn yaw. See CLIP_METRICS.json for sha256 values and exact numbers and POSE_CHECK.png for skeletal side-view contact sheets. The contact sheet is actual evaluated armature data, not a Unity skinned Santa capture.

## Unity source integration

- A menu command, Santa/Gameplay/Install shared running animations, imports the derived source as Humanoid; enforces clip names, run loop and one-shot turn/flip. It checks both current controller graphs, uses existing IsMagnet blend tree child 0 (normal run), retains magnet child 1 and the original normal run state and cadence parameter, and adds isolated SantaRunIntro and SantaRunningFlip states to the SantaAthletic and CharacterAnimationGame controllers. Both native controller files are intentionally untouched by the remote patch until the Editor command runs. It preserves animations for idle, normal jump, double jump, board, rocket, shield, slide, turns, death, revive and UI. The flip's landing transition uses existing AnimationGrounded. Run playback initial multiplier 1.10, existing 1–1.8 speed cadence remains; intro multiplier 1.45 (~1.17 s) is an initial fit, not a final native visual approval.
- During existing GameScene preparation the selected player's intro pose is held, with the existing world/scene loading gate. After successful scene handoff the turn progresses visibly and the real run starts only once, including the existing BeginRunning call, collision enable, enemy spawn if needed, and authoritative distance/coin update. During turn, time may animate but no run score, collision pickups, control movement, or chaser travel. Pausing during the turn holds the pose; resume continues; the existing scene router owns rollback. An uninstalled controller safely retains the old startup behavior.
- The normal Jump method keeps the original as its first choice, alternating eligible plain jumps with a new flip, using existing JumpSpeed timing against the controller's physical jump duration. Magnet jumps remain ordinary; special/board and double-jump paths remain original. Existing normal action/grounded and pause logic recognizes the flip.
- Existing Santa-only bounded sole clearance remains; legacy manual stride correction is bypassed for characters with the new authored run graph. This prevents old procedural post-pose rotations from competing with the new clip.
- Scope: no camera, route definitions, level targets, UI layout, environment, character meshes/ownership, gift economy, gravity, jump impulse, collider shape or movement-speed changes.

## Available verification / remaining work

Blender actual import, conversion, re-import, measured motion and skeleton montage completed. Roslyn C# 9 syntax (Editor and Android defines) for four changed C# files passed with zero parse errors. No Unity executable/session was available here. The native installer, actual humanoid avatar mapping, final play mode behavior, real-world stride fitting, boot contact, facial/hand/prop clipping, start-camera framing and timings must be validated in the owner's Editor. Read NATIVE_CODEX.md. No claim of native compilation, native saved controller changes, gameplay video, or Android validation.
