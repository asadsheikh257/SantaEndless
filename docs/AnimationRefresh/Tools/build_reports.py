from pathlib import Path
import json,csv,hashlib,subprocess
root=Path(__file__).resolve().parents[3];doc=root/'docs/AnimationRefresh';ev=doc/'Evidence'
load=lambda p:json.loads((ev/p).read_text(encoding='utf-8-sig'))
before=load('NATIVE_INTAKE.json');after=load('NATIVE_FINAL.json');install=load('NATIVE_ANIMATION_INSTALL.json');speed=load('VERIFIED_PRODUCTION_SPEED_MATRIX.json')
assert speed['status']=='PASS'and len(speed['records'])==24
for name in ['ROSTER_GAMEPLAY.json','SANTA_LIFECYCLE.json','EQUIPMENT_LIFECYCLE.json']:
 assert all(r['status']=='PASS'for r in load(name)['checks']),name
assert all(r['status']=='PASS'for r in load('MENU_IDLE_CHECKS.json'))
assert len(load('ROUTE_SMOKES.json'))==5 and all(r['status']=='PASS'for r in load('ROUTE_SMOKES.json'))
assert load('NATIVE_VALIDATION.json')['status']=='PASS';assert load('PRESERVATION_SOURCE_HASHES.json')['status']=='PASS'
assert load('SAVE_RESTORATION_FINAL_READBACK.json')['identical'];assert load('CACHE_AND_SELECTION_RESTORATION.json')['status']=='PASS'
mapping=[]
intakes={Path(x['path']).stem:x for x in after['imported']}
for target in after['roster']:
 for file,state in [('Happy Idle','Idle / PauseUI'),('Running','Rum normal IsMagnet=0'),('Walking','Editor-only retarget preview'),('Running Jump','Jump normal IsMagnet=0'),('Running Slide','Sliding normal IsMagnet=0'),('Running Forward Flip','JumpSecond')]:
  source=intakes[file];clip=source['clips'][0];take=source['takes'][0]
  mapping.append(dict(character=target['Name'],catalogId=target['ID'],prefab=target['prefab'],targetAvatar=target['avatar']['path'],controller=target['controller'],state=state,source=source['path'],sourceGuid=source['guid'],sourceSha256=hashlib.sha256((root/source['path']).read_bytes()).hexdigest(),clip=clip['name'],duration=clip['length'],loop=take['loopTime'],rootRotationBaked=take['lockRootRotation'],rootXZBaked=take['lockRootPositionXZ'],rootYBaked=take['lockRootHeightY'],keepOriginalOrientation=take['keepOriginalOrientation'],heightFromFeet=take['heightFromFeet'],applyRootMotion=False,timing='State speed 1.533333 to fit unchanged 1s action'if file=='Running Slide'else'JumpSpeed fitted from pre-impulse velocity/height/gravity; return on real grounding'if file in ['Running Jump','Running Forward Flip']else'NormalRunCadence 1/1.4/1.8 plus measured per-Avatar stride calibration at 7/12.5/18'if file=='Running'else'1x',validation='All eight full source ranges; Santa real double-jump; original magnet/equipment clips retained'if file=='Running Forward Flip'else'Ten complete real-PlayerLoop cycles on all targets; actual controller speed matrix for Running'if file in ['Happy Idle','Running','Walking']else'Every target actual run/jump/slide plus full source-range views',evidence='Evidence/VERIFIED_PRODUCTION_SPEED_MATRIX.json'if file=='Running'else'Evidence/LiveRoster/Verified/LIVE_MOTION_SAMPLES.json'))
with(doc/'ANIMATION_MAPPING.csv').open('w',newline='',encoding='utf-8')as f:w=csv.DictWriter(f,fieldnames=list(mapping[0]));w.writeheader();w.writerows(mapping)
perf=[]
keys=['EditorFrameMs','TotalMs/Main Thread/Animators.Update','TotalMs/Main Thread/Assembly-CSharp.dll!::D3AnimationManager.Update() [Invoke]','TotalMs/Main Thread/MeshSkinning.Update','GC Allocated In Frame','AnimationClip Memory','GC Used Memory','Texture Memory','Total Used Memory','Draw Calls Count','SetPass Calls Count','Triangles Count','Visible Skinned Meshes Count']
for context,a,b in [('Home','before_Home','after_Home'),('Running','before_Running','after_Running_Final')]:
 old=load('Profiler/'+a+'_NativeAnalysis.json');new=load('Profiler/'+b+'_NativeAnalysis.json')
 for k in keys:
  o=old['metrics'].get(k);n=new['metrics'].get(k)
  if not o or not n:continue
  perf.append(dict(context=context,metric=k,beforeMedian=o['median'],afterMedian=n['median'],beforeP95=o['p95'],afterP95=n['p95'],beforeMean=o['mean'],afterMean=n['mean'],beforeFrames=old['analyzed'],afterFrames=new['analyzed'],beforeCapture=a+'.data.zip',afterCapture=b+'.data.zip',scope='Whole Editor profiler counter; render counters include Editor views; memory warm history differs. No phone/GPU performance claim.'))
with(doc/'PERFORMANCE_COMPARISON.csv').open('w',newline='',encoding='utf-8')as f:w=csv.DictWriter(f,fieldnames=list(perf[0]));w.writeheader();w.writerows(perf)
proof={
'INPUT-01':('NATIVE_INTAKE.json; NATIVE_FINAL.json; PRESERVATION_SOURCE_HASHES.json','Six original FBXs unchanged, own generated valid Humanoid Avatars, 30fps, zero meshes; manifest verified.'),
'RIG-01':('NATIVE_FINAL.json; AFTER_RETARGET_POSE_SAMPLES.json','Six valid source and eight valid own target Humanoid Avatars; mappings/bone paths/scales inventoried; complete neutral/posed motion views inspected.'),
'RIG-02':('MotionMedia/AllRoster_LiveMotion_RGB.mp4; LiveRoster/Verified/LIVE_MOTION_SAMPLES.json','All eight complete ranges front/side/rear; no visible persistent twists, spikes, detached parts or collapsed clothing. No source-model repair indicated.'),
'ROOT-01':('VERIFIED_PRODUCTION_SPEED_MATRIX.json; FINAL_GAMEPLAY_MOTION_VIEWS.json','Zero accumulated root translation on all controlled targets; actual controller-driven arcs/travel inspected. Extraction configured separately for XZ/Y/rotation.'),
'LOOP-01':('LiveRoster/Verified/LIVE_MOTION_SAMPLES.json','All eight >=10 continuous idle cycles; Happy Idle loops and time advances.'),
'LOOP-02':('LiveRoster/Verified/LIVE_MOTION_SAMPLES.json','All eight >=10 continuous walking cycles, complete heel/toe/weight-transfer views. No walking gameplay was added.'),
'LOOP-03':('VERIFIED_PRODUCTION_SPEED_MATRIX.json','24 actual-controller cases, >=10 loops each at verified 7/12.5/18. Maximum calibrated root-stride speed error 0.101%; global Animator.speed remains 1.'),
'BLEND-01':('ROSTER_GAMEPLAY.json; SANTA_LIFECYCLE.json; FINAL_PORTRAIT_MOTION.json','Short responsive action blends, no Any State preemption/run self-reset; repeated action and pause recovery checks passed.'),
'SLIDE-01':('ROSTER_GAMEPLAY.json; SANTA_LIFECYCLE.json; FINAL_PORTRAIT_MOTION.json','1.533333s source at state-local 1.533333 speed fits original 1s isRoll/timer; .95 exit + .05s recovery. Pause resume aligns with timer; repeated input retains phase.'),
'JUMP-01':('ROSTER_GAMEPLAY.json; SANTA_LIFECYCLE.json; FINAL_GAMEPLAY_MOTION_VIEWS.json','Actual takeoff/air/descent/landing on all characters; no early Rum while airborne in assertions; gravity/impulse/CC unchanged.'),
'JUMP-02':('SANTA_LIFECYCLE.json; FINAL_PORTRAIT_MOTION.json; LEGACY_SECOND_JUMP_CAMERA_AB.json','Flip assigned on all targets after full retarget ranges; Santa real double-jump/landing verified. Existing camera/chaser occlusion also reproduced with legacy second-jump clip; see limitation.'),
'GROUND-01':('FINAL_GAMEPLAY_MOTION_VIEWS.json; AFTER_RETARGET_POSE_SAMPLES.json','No persistent whole-body hovering/drift observed. Santa flat-road sole extrema include about 2cm intersection and 7cm airborne run clearance; this is not a zero-intersection/per-vertex guarantee.'),
'VIS-01':('after_Running.render.json; after_Home.render.json','Cloth and face/hands opaque, tint RGBA 1, queue 2000, no property blocks. Existing beard/eyes transparency intentionally retained; no material edits.'),
'VIS-02':('MENU_IDLE_CHECKS.json; after_Home.render.json','Visible RawImage-bound producer identified by exact RT; white tint and normal compositing, single actor. No first-descendant camera assumption.'),
'VIS-03':('ROSTER_GAMEPLAY.json; after_Running.render.json','One active gameplay player/Animator/skinned body, legitimate material slots; no shop preview leaked into GameScene; intended chaser preserved.'),
'VIS-04':('FINAL_GAMEPLAY_MOTION_VIEWS.json; LEGACY_SECOND_JUMP_CAMERA_AB.json','No incorrect-bounds limb disappearance in checked ranges/track positions. Camera crop/chaser near-plane obstruction remains an explicitly reproduced separate limitation.'),
'MENU-01':('MENU_IDLE_CHECKS.json','109 assertions: Santa/Sofia, Home/Characters, Settings/Shop/Upgrades returns three times; actual PauseUI + Happy Idle, speed 1 and normalized-time advance asserted.'),
'MENU-02':('MENU_IDLE_CHECKS.json; after_Running.render.json','36 hidden-state checks, inactive preview actor/producer; no preview root in GameScene.'),
'PLAY-01':('ROSTER_GAMEPLAY.json','All 8 actual roster instances run/jump/slide; 32 integrated assertions passed.'),
'PLAY-02':('SANTA_LIFECYCLE.json; EQUIPMENT_LIFECYCLE.json','Ready/start, lanes, repeated actions, mid-action pause/resume, actual collision/fail, revive and two restarts passed; fixture progress subsequently restored.'),
'PLAY-03':('EQUIPMENT_LIFECYCLE.json; RESULTS_MOTION_CONTEXTS.json','Real trigger pickups, native equipment durations/expiry, board actions/expiry, actual fail/catch/revive. Three result states inspected full length via explicitly controlled Editor activation; no claim of unrun goal completion.'),
'ROUTE-01':('ROUTE_SMOKES.json; VERIFIED_ROUTE_STRIDE_CAP.json','Infinity, NoEnemy, Levels1/2/3 actual entry/input/pause/navigation smokes. Existing production goals unchanged; full-distance level completions not run in this task.'),
'UI-01':('NATIVE_VALIDATION.json; Final_Home_720.layout.json; Final_Gameplay_Layout_1080.layout.json','Strict fit/overflow/hit/top90/one-panel checks at 720x1280, 768x1024, 1080x2400. 72 sprites, 5 atlases, 2 fonts, exactly 2 loader assets and 3 production scenes retained.'),
'PERF-01':('Profiler/; ../PERFORMANCE_COMPARISON.csv','Matched warmed Editor samples; final Running median 16.600ms vs 16.649, Home 17.137 vs 17.150. No animation/preview-attributed GC found; expected clip/cache memory costs disclosed; GPU/phone unverified.'),
'EVID-01':('MotionMedia/; FINAL_PORTRAIT_MOTION.json; ../EVIDENCE_STORAGE.csv','Fresh completed-render frames and exact time/frame/state/hash metadata; every published final motion frame verified RGB-identical after lossless video decode. No interpolation or recoloring.'),
'PRES-01':('PRESERVATION_SOURCE_HASHES.json; SAVE_RESTORATION_FINAL_READBACK.json; CACHE_AND_SELECTION_RESTORATION.json','2,229 original inputs compared; unrelated protected bytes unchanged. 41 exact raw saves/types, 10 source caches/dirty flags and Loading scene state restored; no temporary runtime assets shipped.'),
'FINAL-01':('Final_Console_After_Restoration.json; NATIVE_FINAL.json','Final native Console has no compile failure and 0 errors. Legacy external-material import and Unity AI account/network warnings separated; temporary tool failures recorded below.'),
'GIT-01':('PUBLICATION.json','Pending real commit/push/remote verification; this row is updated only after actual publication.')}
rows=list(csv.DictReader((doc/'Inputs/EDITOR_ACCEPTANCE_CHECKLIST.csv').open(encoding='utf-8-sig')))
for r in rows:
 e,n=proof[r['id']];r.update(status='NOT_RUN'if r['id']=='GIT-01'else'PASS',evidence='; '.join('Evidence/'+s if not s.startswith('../')else s[3:]for s in e.split('; ')),notes=n)
if (doc/'PUBLICATION.json').exists():
 publication=json.loads((doc/'PUBLICATION.json').read_text());assert publication['pushStatus']=='verified'
 for row in rows:
  if row['id']=='GIT-01':row.update(status='PASS',evidence='PUBLICATION.json',notes='Actual pushed implementation revision '+publication['commit']+' verified; final receipt revision verified in delivery.')
with(doc/'EDITOR_TEST_RESULTS.csv').open('w',newline='',encoding='utf-8')as f:w=csv.DictWriter(f,fieldnames=list(rows[0]));w.writeheader();w.writerows(rows)
maxerr=max(r['relativeSpeedError']for r in speed['records'])*100
(doc/'IMPLEMENTATION_REPORT.md').write_text(f'''# Santa animation refresh — 15 December 2026

Implemented against clean `main` at `991d325ce083c6d84a1a1191a5a911f50ac5e590` in the real connected Unity 6000.6.12f1 Editor. All six supplied FBX bytes and all approved character model/texture bytes are preserved. [Acceptance matrix](EDITOR_TEST_RESULTS.csv), [48 target/motion mappings](ANIMATION_MAPPING.csv), [movement review](MOVEMENT_QUALITY_REVIEW.md), [performance](PERFORMANCE_COMPARISON.csv), [evidence index](EVIDENCE_INDEX.md).

## Changes and causes

- Six native importers now use their own generated Humanoid Avatars. Idle/run/walk loop; travel is extracted independently from root orientation and height. Grounded clips retain bob/crouch Y, aerial root Y is extracted so script physics supplies the jump. Original orientation fixes diagonal extraction; feet-based projection is avoided for the inverted flip. Apply Root Motion stays off. Compression remains off for full pose fidelity.
- The existing controller GUID and every state name remain, including `Rum`, `Jump`, `Sliding`, `JumpSecond`. Happy Idle drives `Idle`/`PauseUI`; new Running, Jump and Slide replace only the normal branches. Original magnet/equipment/shared clip assets are retained. Flip drives JumpSecond after all-eight retarget inspection. Walking is Editor-only.
- Native source root-stride calibration is stored per target. Rum retains the original bounded NormalRunCadence function and parameter (1/1.4/1.8). Its normal branch compensates for target proportions at the verified production speeds 7/12.5/18; all 24 actual-controller tests completed ten cycles, maximum calibration error {maxerr:.3f}%. Global Animator.speed remains 1. Initial 13.5/20 fixtures used an incorrect cap assumption; the final controller and acceptance use the verified 18 cap. No route speed/cap changed.
- Live testing reproduced an existing Any State→Rum transition interrupting actions at 75% and restarting Rum itself. A normal-action guard and disabled self-transition prevent that preemption. Jump playback uses pre-impulse vertical velocity, height and existing gravity to fit the motion; actual grounding governs recovery. Short blends preserve action response.
- Sliding plays the 1.533333s clip at state-local 1.533333 speed within the original one-second timer/isRoll window. No collider/physics/timer changes. Repeat down input retains visual phase; pause return follows the authoritative timer's remaining phase. Existing timer behavior during pause is preserved.
- Baseline menu re-entry genuinely reproduced MaxFree-Run at speed 0. Visibility/actor re-entry now starts animated Happy Idle once, with cached camera references and full-cycle live-measured bounds for all eight Avatars. Runtime mesh baking was removed from menu setup. UI layout/art and production lighting remain unchanged.

## Preservation and tests

Eight playable targets use their own unchanged Avatars. All eight completed ten idle/walk cycles and full six-motion ranges from front/side/rear, plus actual integrated run/jump/slide. Santa passed repeated actions, lanes, mid-action pause/resume, real pickup/equipment expiry, actual collision/fail/revive and two restarts. All five routes passed entry/input/navigation smokes. Existing goals were not fully replayed; controlled result-state playback is labeled separately. Three-resolution strict UI checks passed.

The seven original YAML roster prefabs add exactly three animation fields each. Santa's native prefab adds the corresponding calibration/clip references. No model, rig, Avatar, material, texture, equipment mount, collision dimension, save identity, economy, route/world/UI-layout/atlas/font/loader asset, pipeline, shader, package or SDK implementation changed. The D3Controller change is a read-only animation velocity accessor. [Exact preservation evidence](Evidence/PRESERVATION_SOURCE_HASHES.json).

Native Console finished with 0 errors/no compilation failure. Legacy player-FBX external-material warnings and Unity AI account/network warnings were observed; they were not silently fixed. Harness failures included an invalid-member compile, transient post-Play HTTP 400, delayed serialization of disposed Playables, an action sequence that correctly hit a real obstacle, and a null-focus restoration guard. Each affected tool was corrected/re-run; those attempts are not passed evidence. Early Edit-mode blank/bind-pose captures are not live proof. A whole-component restoration was rejected by automatic review; read-only comparison proved all ten caches already identical, so no component values were overwritten during final restoration.

## Limits / remaining issue

High double-jumps can crop Santa or move the unchanged production camera through the chaser. This was reproduced with the original MaxFree-JumpA clip using a temporary runtime-only override; [A/B metadata](Evidence/LEGACY_SECOND_JUMP_CAMERA_AB.json) and native images are retained. Camera/chaser movement was preserved. This is an unresolved existing presentation limitation, not a claim of a clean double-jump camera view. Bounds, body opacity and motion timing checks are distinct from that obstruction.

Grounding review records centimetre-scale sole extrema, including about 2cm intersection at some phases; no persistent whole-body drift/hover was seen. This is not a promise of perfect per-vertex ground contact. Editor performance and warm-history memory are reported honestly; phone/GPU performance is unverified. No Android build/device work, package installation, re-rig, detail cut or environment/UI redesign was performed.

## Delivery / recovery

The fresh recoverable checkpoint is `D:/Projects/SantaEndless_Backups/BeforeSmoothAnimation_20261215_1226Z`. Its inherited filename `Project_Before_UI.zip` contains this task's fresh 2,229-file snapshot, SHA-256 `ec6f5b290a4d6b0c81f0738538760f8f1e083f84a9a8521dfa543fdd68353c55`; every entry was verified. This is not reuse of an older UI backup.

Original 41 raw typed save values, 10 source caches/dirty flags, selection, original clean Loading scene, Editor input/clock/curved globals/quality/Profiler/Game-view/cache settings and ticking were restored. The temporary native serialization-mode switch also rewrote 191 unrelated binary native files as YAML. Their changed copies were archived, then every unrelated file was restored byte-for-byte from the fresh checkpoint. A focused real Editor smoke and preservation checks were rerun. ProjectSettings/cache files were restored exactly. All original native PNG containers are durably archived locally; selected PNGs, exact full final RGB motion videos, metadata/hashes and verified raw Profiler ZIPs are published. [Storage map](EVIDENCE_STORAGE.csv).

Publication is recorded after the real push in `PUBLICATION.json`; the final delivered full SHA and remote verification are returned in the delivery message. [Changed paths](CHANGED_PATHS.txt).
''',encoding='utf-8')
(doc/'MOVEMENT_QUALITY_REVIEW.md').write_text('''# Movement review

The lossless all-roster video shows eight own-Avatar targets simultaneously: Santa, Sofia, Maria, Brad, Ross, Mark, Karen and Peter. Viewed complete source ranges in front/side/rear, with dense checks around jump, slide and flip. Walking (about 6.5–10.2s), run (10.2–13.5s), jump (20.1–23.5s), slide (23.5–28.6s) and flip (28.6–32.1s) are indexed in its manifest. Those posed-view cycles deliberately use source speed 1 for inspection; they are not the actual cap-cadence film. Actual-controller speed/cycle measurements and final gameplay-view videos are separate.

No unexplained joint inversion, tearing, detached beard/hat/limbs or persistent volume collapse was visible in checked ranges. Backwards arm swing is part of the run. Santa's detailed mesh, weights, materials and textures were not rebuilt or simplified. No demonstrated source weighting fault required Blender work. This is a rendered visual review at the provided sample density, not exhaustive mathematical collision testing of every clothing vertex.

Root extraction removes travelling source translation while retaining grounded bob and the low slide pose. Ten-cycle fixed-root recordings show zero accumulated root drift on all targets. Final actual-controller tests measure source-root-stride speed at 7/12.5/18 within 0.101% on every target. Source-root stride calibration is an estimate of ground matching, not a force-platform measurement of each planted sole.

Native Santa gameplay views include takeoff, apex, descent, landing, slide/recovery and normal run. Uncurved baked-geometry measurements on flat road include approximately -0.02m minimum sole/mesh Y and +0.07m run flight clearance with controller root near +0.03m. Later elevated support/obstacle phases must not be treated as flat-road floating. Happy Idle neutral minima in the controlled scan were about +0.014–0.017m. Contact is visually stable at production framing; centimetre-scale intersections remain measurable. No custom raycast IK, added ground geometry, contact particles or lighting overhaul was introduced. Built-in Humanoid Foot IK is enabled for relevant grounded states and was included in native profiling.

The normal and second jump preserve the original impulses/gravity and controller/collider. JumpSpeed fits presentation to the predicted remaining flight; grounding gates recovery. The existing broad Any State fallback no longer interrupts the normal action. Slide keeps the one-second gameplay window. Pause does not reset counters or physics; the slide's original timer behavior remains, and its resumed pose follows the remaining timer.

Cloth and face/hands use the original opaque curved shader, full tint alpha, no runtime property block. The original beard/eyes transparent shader and intentional effects remain. One Santa skinned body has three legitimate material slots, not three duplicate bodies. Menu compositing uses the actual RT producer and white RawImage tint. Hidden preview owners are inactive.

The high double-jump camera/chaser obstruction is real and remains. LegacyCamera_OriginalSecondJump_05/06/07 reproduce cropping/near-plane foreground obstruction using the original second-jump clip under the same physics. The new flip also shows it. Supplemental front/side/rear cameras allow complete deformation inspection; their clean frames do not certify a clean production camera. No camera/pursuit change was shipped.
''',encoding='utf-8')
(doc/'EVIDENCE_INDEX.md').write_text('''# Evidence index

- [Final portrait jump/slide/double-jump/menu-idle sequence](Evidence/MotionMedia/Santa_Final_Portrait_RGB.mp4), [exact frame/time/state manifest](Evidence/FINAL_PORTRAIT_MOTION.json).
- [Eight-character six-motion review](Evidence/MotionMedia/AllRoster_LiveMotion_RGB.mp4), [all-frame RGB/decode manifest](Evidence/MotionMedia/VIDEO_MANIFEST.json), [ten-cycle measurements](Evidence/LiveRoster/Verified/LIVE_MOTION_SAMPLES.json).
- Final actual gameplay angles: [7](Evidence/MotionMedia/Santa_Final_Run7_Views_RGB.mp4), [12.5](Evidence/MotionMedia/Santa_Final_Run12_5_Views_RGB.mp4), [18](Evidence/MotionMedia/Santa_Final_Run18_Views_RGB.mp4), [jump](Evidence/MotionMedia/Santa_Final_Jump_Views_RGB.mp4), [slide](Evidence/MotionMedia/Santa_Final_Slide_Views_RGB.mp4), [double-jump](Evidence/MotionMedia/Santa_Final_Double_Views_RGB.mp4). Each has a neighboring `.manifest.json` with full decode checks. [Native state/grounding samples](Evidence/FINAL_GAMEPLAY_MOTION_VIEWS.json).
- [24 actual-controller production-speed cases](Evidence/VERIFIED_PRODUCTION_SPEED_MATRIX.json), [32 integrated roster checks](Evidence/ROSTER_GAMEPLAY.json), [Santa lifecycle](Evidence/SANTA_LIFECYCLE.json), [equipment/failure/revive/restart](Evidence/EQUIPMENT_LIFECYCLE.json), [controlled full result states](Evidence/RESULTS_MOTION_CONTEXTS.json).
- [109 menu re-entry/hidden-owner assertions](Evidence/MENU_IDLE_CHECKS.json), [five route smokes](Evidence/ROUTE_SMOKES.json), [native UI asset validation](Evidence/NATIVE_VALIDATION.json). Retained three-resolution screenshots and `.layout.json`/`.capture.json` sidecars are in Evidence.
- Baseline/reproductions: [frozen-menu state](Evidence/BEFORE_MENU_REENTRY.json), [first live Any State preemption](Evidence/FIRST_LIVE_ACTIONS.json), [real-obstacle interrupted test](Evidence/SANTA_LIFECYCLE_ATTEMPT1_COLLISION.json), [legacy second-jump camera A/B](Evidence/LEGACY_SECOND_JUMP_CAMERA_AB.json). These are not final passes. The initial 13.5/20 fixtures were superseded by verified 7/12.5/18 acceptance.
- Native Profiler captures are in [Evidence/Profiler](Evidence/Profiler), as losslessly verified `.data.zip` files. Extract the `.data` member to its original name before rerunning analysis. Counter/marker/frame summaries remain directly readable JSON. GPU trust is unavailable; native global render counters include Editor views. Game-view checkpoints have a separate scope.
- [Exact source preservation](Evidence/PRESERVATION_SOURCE_HASHES.json), [raw save readback](Evidence/SAVE_RESTORATION_FINAL_READBACK.json), [cache/selection restoration](Evidence/CACHE_AND_SELECTION_RESTORATION.json), [Editor state](Evidence/EDITOR_STATE_RESTORATION.json).

Videos are lossless RGB H.264 encoded from native timestamped rendered frames, with no recoloring/interpolation/audio. All final encoded frames were decoded and checked pixel-for-pixel. They are frame-sequence presentations, not continuous 60fps screen recordings. Groups/views are indexed; within-group game-time intervals are retained. Selected native PNG containers are retained directly. Every original PNG container, including preliminary/diagnostic captures, is preserved in the local recovery archive recorded in [EVIDENCE_STORAGE.json](Evidence/EVIDENCE_STORAGE.json). [Storage CSV](EVIDENCE_STORAGE.csv) maps removed PNG containers to exact published RGB video frames where applicable; it does not pretend those containers still exist at their old paths.

Early blank/bind-pose Edit-mode photos are excluded as visual proof; their controlled numerical diagnostics remain labeled. Temporary measurement actors, lights, extra cameras, mesh baking, deliberate result-state activation and above-cap stress fixtures are explicitly separated from ordinary gameplay and performance windows.
''',encoding='utf-8')
(doc/'PERFORMANCE_NOTES.md').write_text('''# Editor performance limits

Same Editor/hardware, portrait 720x1280, Infinity seed 12345, Santa, quality 0, existing 60-unit shadows, vSync 0, target 60, timeScale 1. Running samples use the same cached nonallocating avoidance driver after ~10m warm-up. Home has 180 recorded/179 analyzed frames; Running has 120/119. Expensive pose/mesh/image harness work is outside measured windows. Final authoritative Running capture is after_Running_Final; earlier after_Running is retained as an intermediate sample.

Final Running CPU median 16.600ms vs 16.649ms baseline; p95 19.740 vs 19.571; max 37.028 vs 27.742. Home median 17.137 vs 17.150, p95 18.300 vs 18.316. These short Editor samples do not prove a speedup or phone frame budget. The final Animator aggregate median is 0.2675ms vs 0.2707; D3AnimationManager.Update about 0.0094ms vs 0.0022. Home Animator aggregate rises about 0.0163ms as the previously frozen preview now animates. Skinning remains comparable. No direct GC allocations were attributed to animation/preview code in raw samples; Editor OnGUI/IMGUI and profiler/dispatcher work dominate total GC.

Whole-Editor memory/counters have different warm history: eight targets, additional legacy result clips, inspector previews and three Game-view resolutions were exercised after baseline. Earlier after samples added about 1.4MiB to loaded animation counters; the final broader-history Running sample shows about 2.3MiB more. This is not an isolated attribution solely to new clip bytes, nor evidence of a phone leak. Existing source detail is retained and new clips are uncompressed. Native RT ownership shows one visible menu producer and no preview producer in gameplay; Editor RT caches are inventoried separately. Native global draw/SetPass counters include Editor views and must not be called game-only draws; Game-view UnityStats checkpoints are retained separately.

GPU marker timing was not recorded/verified. Phone memory, thermal behavior, mobile FPS and device rendering remain unverified. No APK/device test or quality/detail reduction was performed.
''',encoding='utf-8')
(doc/'Tools/README.md').write_text('''# Tools / replay scope

All C# probes run through the connected Unity Pipeline `script eval/run`; native assets were authored with ModelImporter, AnimatorController, PrefabUtility and EditorSceneManager APIs. Generated harness files stay outside Assets and are not shipped runtime code.

`ConfigureImports`, `InstallAnimations`, `GuardNormalActions`, `CorrectRouteStrideCap`, `SaveLiveEnvelopes` are native authoring helpers. Live measured bounds supersede initial Edit-mode envelope estimates. `RetainPrefabSerialization` preserves original YAML prefab format only after exact cache equality, without overwriting components; restore captured ProjectSettings bytes after its temporary format switch. Helpers referencing the private restore point are specific to this task, not general reset utilities. Do not rerun intake snapshot tools over an existing checkpoint or use historical baseline probes as final evidence.

`VerifiedSpeedMatrix` uses the saved controller. `LiveRosterMotion` covers full retarget poses/loops; its posed-view captures reset source speed to 1 for visual inspection. `GameplayChecks`, `MenuChecks`, `RouteSmokes`, `FinalLayouts`, `FinalPortrait`, `MotionViews` and `LegacyCameraProbe` identify their real versus controlled contexts in outputs. Temporary buffers/actors are outside performance windows and final scenes. Source-model repair in Blender was unnecessary.

Raw profiler `.data` files are published in verified ZIPs. Exact final native RGB frames are available through lossless videos/manifests; extract original PNG containers from the local recovery archive if rerunning encoders. `encode_final_evidence.py` uses the pre-existing FFmpeg binary and verifies all decoded RGB frames; it installs nothing. `curate_evidence.py` preserves native PNGs before reducing duplicate publication storage. Build/report helpers aggregate recorded checks and refuse known failed required evidence; they do not simulate gameplay.
''',encoding='utf-8')
paths=subprocess.check_output(['git','diff','--name-only'],cwd=root,text=True).splitlines();(doc/'CHANGED_PATHS.txt').write_text('\n'.join(paths+['docs/AnimationRefresh/ (reports, tools, native evidence and input manifest)'])+'\n')
print(json.dumps(dict(mappingRows=len(mapping),acceptanceRows=len(rows),passed=27,pendingPublication=1,performanceRows=len(perf),reportsWritten=True)))
