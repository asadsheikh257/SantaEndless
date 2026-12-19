# Sheru and Santa • Four-hit catch

Local review build based on asadsheikh257/SantaEndless at 009e7a9bcff6572850982decb8a7836c0258667d. No character meshes or textures included. The movie is a separate offline rendering of the same motion using the original project skins with simplified shading and a winter backdrop. Sound is for the preview only.

## Unity preview state

Copy FourHitCatch.cs and FourHit.bytes together into an isolated Assets folder. Create an empty stage at unit scale, facing positive Z, with camera at (0, 0.9, -3) looking toward positive Z. Use fresh copies of the skinned models from Assets/Runner/Characters/SheruPolice/SheruPolice_Rig.fbx and Assets/Ergin3d/Santa Claus/Mesh/SantaClaus.FBX with the game materials. Use exposed bone transforms, no optimized skeleton, and disable Animator and any controllers on the two preview copies. Keep the two model roots separate from the stage, with positive uniform scale and visible bounds. Size the models to approximately 1.76 m for Sheru and 1.74 m for Santa in rest pose. Enable Update When Offscreen on the preview renderers. Assign both SkinnedMeshRenderers and the bytes asset to FourHitCatch on the stage. Enter Play mode. Play() restarts both tracks. The final pose holds. Discard the preview copies to restore normal play.

The component drives the named bones of these two specific rigs. It reads a 30 fps table with 145 samples per actor, stage-space positions in metres, and rotation deltas from bind pose. Impact emits hits 1–4 at frames 42, 59, 77 and 97. Finished fires at frame 144. No audio, camera, controller, life or UI changes are wired into the state.

## Editable alternatives

The two skeleton-only FBX files contain the full motion for animation editing. Import both at a shared origin in Blender and synchronize frames 0–144 at 30 fps, using import animation offset 0. Scale the Santa armature and motion together by 0.866 about the shared world origin. Sheru uses 1.0. The Unity preview component uses the bytes file directly and does not require these FBXs.

## Verification and integration

Both FBX exports were reimported in Blender and all bone heads compared against the motion data at all 145 samples. Maximum difference under 0.01 mm. The binary track names, positions and unit quaternions were checked. Unity compilation, actual game framing, clipping, skin binding, device performance and gameplay transitions are untested. The opening uses a short reaching gesture and Santa turns himself. The feet can slide during staging. This is an isolated review state. Before gameplay use, validate with the actual prefabs, preserve the existing single life deduction and revive logic, and test interruptions and non-Santa characters. The current state is specific to Santa.
