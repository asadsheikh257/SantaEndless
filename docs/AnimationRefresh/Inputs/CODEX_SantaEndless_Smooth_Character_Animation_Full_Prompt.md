# Codex implementation task — smooth, grounded Santa animation

## Execute the authorized work

Implement the six imported animations in the actual SantaEndless Unity project. Diagnose and fix issues that make walking, running, sliding or jumping look stiff, floating, weightless, transparent, duplicated or deformed. The goal is natural, grounded motion appropriate to the existing stylized character, with responsive gameplay and good mobile performance.

This is an implementation task. Continue through import/retargeting, integration, Editor testing, corrections, reports, commit and push. Do not stop after an audit or merely assign clips and declare success.

Repository: https://github.com/asadsheikh257/SantaEndless  
Published animation-input reference: 991d325ce083c6d84a1a1191a5a911f50ac5e590  
Source folder: Assets/SantaUI/Animation/

Inspect actual local HEAD, branch and dirty state first. Preserve later owner changes; do not reset to the reference commit. Follow AGENTS.md and the applicable Unity/Blender instructions. Use the local connected Unity CLI/plugin and Editor APIs to edit native assets. Use Blender for demonstrated rig/weight/source faults when needed. Test in the Editor; no Android build/device task is authorized by this prompt.

Preserve Santa and the existing roster, mesh detail, appearance, economy, saves, movement rules, speed/caps, lane changes, gravity, jump trajectory, double jump, collider dimensions, slide vulnerability window, obstacles, pickups and level rules. Preserve approved UI/layout, scene flow and environment. Narrow character presentation/animation corrections are authorized.

## 1. Establish a recoverable baseline

Record the starting SHA, affected asset GUIDs, scene/Editor state and console cursor. Make a recoverable backup of affected importer settings, avatars, controllers, prefabs, character materials and preview scripts. Preserve raw typed game preferences and relevant owner caches before isolated tests. Do not clear the owner's console, globally save unrelated dirty assets during Play mode, automatically stash their work, or reset/clean the working tree.

Identify the real runtime Santa prefab, selected-character instantiation, menu preview actor, Animator Controller and Avatar references. Editing an unused demo/imported prefab is not completion. Inventory the complete existing playable roster.

The intake commit also includes 104 modified material files and other owner/tooling changes. Keep these separate from this task's changes. All three sampled Santa materials had GPU instancing switched off → on; this is not proof of a draw-call improvement. Do not indiscriminately revert the baseline or change all materials. Inspect actual rendering faults and apply only narrow, demonstrated corrections.

## 2. Inspect and use the existing FBXs

Locate the actual files and embedded clips; allow filename case differences. Do not request more downloads as a first step.

| File | Intended integration |
| --- | --- |
| Happy Idle.fbx | Animated Home/Characters idle and compatible existing idle presentation |
| Running.fbx | Normal run state named Rum |
| Walking.fbx | Existing walk use if present; otherwise controlled retargeting/ground-contact validation |
| Running Jump.fbx | Jump |
| Running Slide.fbx | Sliding, the existing down-swipe action |
| Running Forward Flip.fbx | Candidate for JumpSecond if compatible with the unchanged double jump |

Keep the spelling Rum and existing state/parameter interfaces. Do not install a stock Mixamo controller that discards the game's states. Do not add walking controls, a new crouch feature or new gameplay merely to assign every downloaded file. Test Walking on every character using a temporary Editor-only preview harness if no live walking action exists; do not ship an extra scene or debug UI.

All six exact input FBXs imported successfully in an independent Blender inspection: one matching 65-bone source skeleton, one action, zero meshes, 30 fps. The attached source-inspection CSV records hashes and measurements. This does not verify Unity Avatar validity or deformation on Santa.

Important measured source properties:

| Clip | Duration between keyed endpoints | Approximate net horizontal hips travel |
| --- | ---: | ---: |
| Happy Idle | 2.000 s | 0.0006 m |
| Running | 0.633 s | 3.433 m |
| Walking | 1.033 s | 1.690 m |
| Running Jump | 0.900 s | 4.078 m |
| Running Slide | 1.533 s | 6.134 m |
| Running Forward Flip | 1.100 s | 4.043 m |

These are source measurements in Blender after FBX unit conversion, not measured Unity player drift. Recheck actual imported clip lengths/root settings. The travelling clips need deliberate integration with the script-driven controller.

The six importers request automatic Humanoid mapping. Empty serialized mapping lists are not proof of a failed Avatar. Inspect the generated import results in Unity.

## 3. Validate rig, pose and deformation

Validate source Avatar and every target Avatar as valid Humanoid configurations. Check neutral pose, bone assignments, left/right limbs, hips, spine, shoulders, elbows, wrists, knees, feet, bone axes, object scale and facing.

Use each existing character's own target Avatar. Create the animation Avatar from its source skeleton, or copy only from a verified identical source rig. Do not copy Santa's different Bip-based Avatar onto the Mixamo source hierarchy.

Compare the complete source motion and the same motion on the target. Diagnose whether an issue comes from clip data, import settings, Avatar mapping/reference pose, root orientation, proportions, weights, materials or runtime state selection. Do not label every defect a broken rig.

Check all angles, including the gameplay rear view, plus front and side views:
- Arms swing naturally; no reversed joints, twisted wrists or unexplained hands behind the back. Normal backwards arm swing during running is expected.
- Knees/elbows bend correctly; feet face sensibly and do not invert.
- Santa's arms clear the belly/coat where appropriate; wrists, beard, hat and clothing do not stretch or collapse.
- Skin retains volume without spikes, tearing, detached parts or scale/shear changes.

Prefer a correct import/Avatar/clip setup. If a demonstrated bind-pose or weighting fault remains, repair a backed-up duplicate in Blender and document the exact correction. Preserve visual detail and the originals; do not decimate or rebuild the character as an animation shortcut. Do not hide a persistent defect by freezing the actor.

## 4. Make motion smooth while preserving controller authority

Keep the gameplay controller responsible for world translation, lane movement, jumping and collision timing. Configure root extraction/body motion so the new clips do not add extra travel, yaw or a second jump arc. Inspect root rotation, XZ and Y independently; one blanket Bake Into Pose preset is not sufficient.

Verify the rendered body relative to the controller/collider over complete motions and repeated loops. Simply setting Apply Root Motion off is not proof that mesh drift is fixed.

For idle, walk and run:
- Select sensible loop boundaries at matching stride/pose phases and configure looping/blending accordingly.
- Preserve normal body bob and weight transfer; remove unintended accumulating drift, pose pops and abrupt resets.
- Tune normal-run stride/cadence for the actual character at starter, middle and normal maximum speeds, preserving the existing NormalRunCadence behavior and gameplay speed values.
- Keep animation playback/state timing appropriate to real movement. Do not alter global timeScale or every Animator's speed to conceal a mismatch.
- Evaluate foot planting relative to the moving ground, natural toe-off and heel/contact phases. Fix skating and persistent sole gaps/penetration through the underlying pose/root/timing setup.

For jumps and landings:
- Match takeoff, airborne pose, descent and landing to the existing controller-driven trajectory.
- Avoid a second visual lift, airborne running, hovering after the collider lands, snapping into the floor, or a landing that delays the next valid input.
- Test normal jump, existing double jump, interruptions and repeated jumps. Use the forward flip only if it fits the existing JumpSecond timing and clearance. If unsuitable, keep a correct existing second-jump motion and report why the candidate was rejected.
- Do not lengthen hang time, change jump force or alter the collider to make a clip fit.

For sliding:
- Inspect the actual authoritative slide/collider window. Existing code defaults/resets slide timing to one second, while the source clip is about 1.53 seconds.
- Use suitable trimming or state-local playback timing so entry, low pose and recovery fit the existing action. Preserve the collision window and immediate control responsiveness.
- Prevent standing visually while the collider remains low, lingering crouch after collision recovery, floor penetration and snapping on return to run.

Tune relevant transitions with appropriate blending and interruption rules. Keep action onset responsive, loop seams clean and recovery continuous. Do not use long blends that swallow valid jumps/slides. Inspect shared clip reuse before overriding: changing a shared asset must not accidentally retime equipment, sprint, result or pause states.

## 5. Diagnose the “ghost” appearance and grounding

Test this explicitly; do not assume it only means animation quality.

Check:
- Persistent floating, sliding without planted feet, mesh drifting away from the collider, and missing ground contact cues.
- Actual body/clothing material blend mode, effective alpha, shader compatibility, renderer color/property overrides, normals/tangents, and character-specific lighting where a concrete defect is visible.
- Menu RawImage tint, CanvasGroup alpha, RenderTexture alpha/compositing and the actual producer camera.
- Duplicate player/preview instances, unintended cross-fades between two renderers, or stale menu characters remaining visible in GameScene.
- Skinned-mesh bounds/culling through full jumps, slides, flips and curved track sections, so limbs/body do not disappear or flicker.

Group renderer checks by character instance: legitimate body, face, eyes and clothing submeshes are not duplicate characters. Preserve the intended chaser. Preserve intentional transparency on shield, particles and other effects; diagnose the character body separately.

Correct material/compositing defects narrowly, preserving the model's appearance and existing curved-world rendering. Use the existing lighting/contact setup or a small inexpensive character contact cue if needed. Avoid an environment-lighting overhaul or costly new shadow setup.

Report neutral-pose foot clearance/penetration and mesh-to-controller alignment where practical, together with front/side/rear motion evidence. Distinguish the normal airborne phase from persistent hovering. Additional IK must be justified, limited to relevant visible actors and measured for mobile cost.

## 6. Fix menu idle and panel re-entry

Known defect: Santa and Sofia were recorded in MaxIdle-TypeA initially, then MaxFree-Run at Animator speed zero after Settings → return. A previous test returned PASS because it only logged the state.

Inspect SantaPreviewCamera, SantaMainUI.Show and actor activation/state caching. Restore the intended new idle when the same actor becomes visible again. Let the menu idle animate while visible; preserve actual gameplay pause behavior. Verify animation time advances where playback is intended.

Exercise Home and Characters → Settings, Shop and Upgrades → return at least three times for Santa and Sofia. Assert the actual expected state/clip after the appropriate transition settles; an unexpected frozen run is a failed test.

Identify the preview camera by the RenderTexture used by the visible RawImage, not the first descendant Camera. Keep hidden previews/actors/cameras inactive and prevent them from following into GameScene.

## 7. Keep the result performant

Use bounded, matched before/after Editor samples: same resolution, route/seed, quality, lighting/shadows, timeScale and real running state after warm-up. Record sample conditions and distinguish Editor overhead from game work.

Check frame/animation CPU cost, allocations, active Animator/SkinnedMeshRenderer/camera counts, Game-view draws/SetPass/triangles and texture/render-target ownership. Do not claim phone performance from Editor FPS.

Cache references and perform pose/framing setup when actors change or become visible. Avoid new per-frame allocations, scene searches, material instantiation, mesh baking or continuous Animator.Play resets. Any temporary expensive measurement harness must be excluded from performance windows and final runtime code.

Compress animation only after visual comparison at full motion. Verify bone/attachment dependencies before hierarchy optimization. Preserve equipment bindings. Keep existing UI batching/atlas/slicing and scene/panel rules unchanged.

## 8. Editor acceptance and fresh evidence

Complete the accompanying checklist. Mark each entry PASS, FAIL, BLOCKED or NOT_APPLICABLE with a concrete reason. No automatic PASS for a log that contains an incorrect state.

Minimum coverage:
- Full roster: valid Avatar and complete idle/run/walk/jump/slide motion plus the flip candidate. Document the final assignment/rejection for each character.
- At least ten continuous idle/walk/run cycles per character in a controlled test, checking loop seams and accumulated mesh/root drift.
- Santa gameplay: Ready → Run, all lane changes, repeated jump and slide sequences, double jump, landing, pause/resume including mid-action, collision/fail, revive, restart and return Home.
- Verify every playable character's integrated run/jump/slide; do not only test source rigs.
- Preserve and exercise sprint, hoverboard and jetpack entry/exit, shield/magnet and death/catch/result actions.
- Verify Infinity, NoEnemy and levels 1, 2 and 3 in the Editor.
- Verify Home/Characters and gameplay layout at 720×1280, 768×1024 and 1080×2400, with the existing top reservation and one foreground panel.
- Confirm one scene after handoff, correct input/camera ownership, no stale preview and no duplicate player.
- Finish with no new compile/runtime errors; disclose pre-existing unrelated warnings separately.

Capture actual motion, not only still poses. Retain native short video or a timestamped sequence showing walk, run, jump/landing, slide/recovery, transitions and menu re-entry. Include the gameplay camera and front/side views needed to judge grounding/deformation.

Wait for the expected state/panel and multiple real rendered frames before capturing. Record scene, character, clip/state, frame range, timeScale, dimensions and asset hashes. Confirm actual PlayerLoop/animation-time advancement. Do not relabel old images, reuse stale frames or fabricate smoothness/performance evidence.

Restore user saves/caches and relevant Editor state after isolated tests. Remove temporary drivers, validation actors and unneeded runtime instrumentation. Do not persist test-only ownership/unlocks or wallet values.

## 9. Reports, commit and push

Save under docs/AnimationRefresh/:
- IMPLEMENTATION_REPORT.md: exact assignments, diagnosed causes, fixes, preserved behavior and remaining problems.
- ANIMATION_MAPPING.csv: source clip → target character/state/avatar/controller, loop/root/timing configuration and validation.
- EDITOR_TEST_RESULTS.csv: the completed acceptance matrix with evidence paths.
- MOVEMENT_QUALITY_REVIEW.md: walk/run/slide/jump observations, foot contact, drift, opacity, deformation, transitions and any Blender work.
- PERFORMANCE_COMPARISON.csv: matched measured samples and limitations.
- EVIDENCE_INDEX.md plus native captures and their metadata/hashes.
- Restore-point/preservation details and exact changed-file list.

Rerun affected checks after any final production/configuration change. Do not report completion with hidden animation failures or untested characters.

Stage only intended task changes and required Unity metadata/evidence. Preserve unrelated owner work and follow existing Git LFS policy. Commit, push to the authorized existing remote/branch, and verify the full commit is reachable remotely. Do not force-push or fabricate publication status.

Return repository URL, branch, full 40-character commit hash and commit link, verified push status, test summary, report/evidence paths, final animation assignments and any remaining issue. State plainly what was not tested.
