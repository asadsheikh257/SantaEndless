from pathlib import Path
import csv,json,hashlib,shutil,datetime,collections
root=Path(__file__).resolve().parents[4];doc=root/'docs/SantaUI/CorrectionPass_256a3e9a';ev=doc/'Evidence';prof=ev/'Profiler'
def load(path):return json.loads(path.read_text(encoding='utf-8-sig'))
def records(path):
 text=path.read_text(encoding='utf-8-sig').strip()
 if not text:return []
 try:value=json.loads(text);return value if isinstance(value,list)else[value]
 except json.JSONDecodeError:return [json.loads(line)for line in text.splitlines()if line.strip()]
def write(name,text):(doc/name).write_text(text.strip()+'\n',encoding='utf-8')
def csvwrite(name,rows):
 with (doc/name).open('w',encoding='utf-8',newline='')as f:w=csv.DictWriter(f,fieldnames=list(rows[0]));w.writeheader();w.writerows(rows)
pres=load(ev/'PRESERVATION_SOURCE_HASHES.json');assert pres['status']=='PASS'
assert load(ev/'SAVE_RESTORATION_FINAL_READBACK.json')['identical']
assert load(ev/'CACHE_AND_SELECTION_RESTORATION.json')['status']=='PASS'
assert not load(ev/'Final_Normal_And_Failure_Window_Errors.json')['entries']
assert load(ev/'FINAL_NORMAL_SMOKE.json')['status']=='PASS'
assert load(ev/'FRESH_PROFILE_RESULTS.json')['status']=='PASS'
assert len(load(ev/'ROUTE_SMOKES.json'))==5
rollback=load(ev/'ROLLBACK_EVIDENCE.json');assert len(rollback)==48 and all(r['status']=='PASS'for r in rollback)
shutil.copyfile(ev/'ROLLBACK_EVIDENCE.json',doc/'ROLLBACK_EVIDENCE.json')
layout=[load(p)for p in ev.glob('*.layout.json')];positive=[r for r in layout if not r['label'].startswith('ExpectedNegative_')];assert all(r['status']=='PASS'for r in positive)
captureRows=[];matrix=[]
for size in ['720x1280','768x1024','1080x2400']:
 hashes=[]
 for state,panel in [('HUD','GameplayHUD'),('Pause','PausePanel'),('Game_Settings','SettingsPanel'),('Game_Upgrades','UpgradesPanel')]:
  name='After_'+state+'_'+size;r=load(ev/(name+'.capture.json'));path=doc/r['image'];digest=hashlib.sha256(path.read_bytes()).hexdigest();assert digest==r['sha256']and r['actualPanel']==r['expectedPanel']==panel and r['foregroundPanels']==1 and r['renderedFrame']>=r['requestedRender']+2
  hashes.append(digest);matrix.append((size,state,r['image'],name+'.capture.json',r['frame'],digest))
 assert len(set(hashes))==4
for path in sorted(ev.glob('*.capture.json')):
 r=load(path);assert hashlib.sha256((doc/r['image']).read_bytes()).hexdigest()==r['sha256'];captureRows.append(dict(label=r['label'],panel=r['actualPanel'],width=r['width'],height=r['height'],frame=r['frame'],renderedFrame=r['renderedFrame'],sha256=r['sha256'],image=r['image'],metadata=path.name))
csvwrite('CAPTURE_REGISTER.csv',captureRows)
(ev/'CAPTURE_MATRIX_VERIFICATION.json').write_text(json.dumps(dict(status='PASS',requiredImages=len(matrix),distinctHashesPerSize=4,capturesChecked=len(captureRows),positiveLayoutChecks=len(positive),negativeCalibration=load(ev/'ASSERTION_CALIBRATION.json'),scope='All PNG hashes re-read from disk; actual expected panels, completed render IDs, foreground count and positive strict layout results checked. Visual inspection remains separately recorded.'),indent=2),encoding='utf-8')
states=[('Home','Home',180),('Ready','Ready',180),('Running','Running_Driven',120),('Paused Settings','PausedSettings',180)];perf=[]
for display,key,frames in states:
 for phase in ['before','after']:
  label=phase+'_'+key;s=load(prof/(label+'.summary.json'));conditions=load(prof/(label+'.before.json'));end=load(prof/(label+'.after.json'));c=load(prof/(label+'.counters.json'))['counters']
  def counter(name,cat):return next((r['stats']['median']for r in c if r['name']==name and r['category']==cat),None)
  canvas=next((r for r in records(prof/(label+'.markers_Canvas.json'))if r['name']=='PostLateUpdate.PlayerUpdateCanvases'),None)
  gc=records(prof/(label+'.markers_GC_Collect.json'))
  perf.append(dict(state=display,phase=phase,capture=label,frames_saved=s['frameRange']['count'],frames_analyzed=s['analyzedRange']['count'],cpu_median_ms=s['cpuFrameMs']['median'],cpu_p95_ms=s['cpuFrameMs']['p95'],cpu_max_ms=s['cpuFrameMs']['max'],editor_gc_median_B=s['gcAllocBytes']['median'],editor_gc_mean_B=s['gcAllocBytes']['mean'],editor_gc_max_B=s['gcAllocBytes']['max'],gc_collect_calls=sum(r['calls']for r in gc),gameview_draws_at_start=conditions['draws'],gameview_setpass_at_start=conditions['setPass'],gameview_triangles_at_start=conditions['triangles'],whole_editor_render_draws_median=counter('Draw Calls Count','Render'),whole_editor_render_setpass_median=counter('SetPass Calls Count','Render'),whole_editor_render_triangles_median=counter('Triangles Count','Render'),editor_texture_memory_median_MiB=counter('Texture Memory','Memory')/1048576,canvas_update_mean_ms=canvas['totalMs']['perAnalyzedFrame']if canvas else None,start_distance=conditions['distance'],end_distance=end['distance'],viewport='720x1280',time_scale=conditions['timeScale'],vSync=conditions['vSyncCount'],target_fps=conditions['targetFrameRate'],gpu_timing='UNAVAILABLE',scope='Editor-inclusive; checkpoint UnityStats is Game view, recorded Rendering counters include other Editor surfaces'))
csvwrite('PROFILING_BEFORE_AFTER.csv',perf)
table='\n'.join('| '+r['state']+' | '+r['phase']+' | '+str(r['cpu_median_ms'])+' | '+str(r['cpu_p95_ms'])+' | '+str(int(r['editor_gc_median_B']))+' | '+str(round(r['editor_texture_memory_median_MiB'],2))+' |'for r in perf)
write('PROFILING.md',f'''# Editor profiling — 15 December 2026

The safe allocation fixes are measured, small changes. These recordings do **not** establish faster phone performance or a general memory reduction. No build/device run or quality reduction was performed.

Unity 6000.6.12f1, Built-in/Gamma/DX11, Radeon RX 570, existing Fantastic quality, shadow distance 60, 720×1280 Game view, vSync 0, target 60, normal 1× clock. Santa/Infinity, seed 12345; 0.75 s Ready warm-up. Home/Ready/paused windows saved 180 frames (179 analyzed); actual running saved 120 (119 analyzed). Running used the same cached native-key avoidance driver, original collisions/health/speed and approximately 10–47 m checkpoints before and after. It did not modify distance, immunity or goals. Driver activity is harness cost, not shipped code. End checkpoints confirm Running/alive, and paused distance unchanged. Commands/checkpoints accompany every capture.

| State | Phase | CPU median ms | CPU p95 ms | Whole-Editor GC median B/frame | Editor texture counter MiB |
|---|---|---:|---:|---:|---:|
{table}

[Full counters/conditions](PROFILING_BEFORE_AFTER.csv) include maxima, actual collection markers, Game-view checkpoint draws and separate whole-Editor rendering counters. Do not mix those two draw/SetPass scopes: e.g. Home has 9 Game-view draws while recorded Editor counters include hundreds of Editor UI draws. GPU sample trust is **unavailable**, despite a numerical GPU Frame Time counter; it is not used for conclusions.

## Actual allocation attribution

| Source | Evidence | Correction/recheck |
|---|---|---|
| `SantaGameUI.Refresh → TMP_Text.SetText → InternalTextBackingArrayToString` | [Exact raw child stacks](Evidence/Profiler/before_Ready_Stacks.raw_stacks.json): a refresh performs 12 allocations totaling 480 B; Ready marker mean about 51 B/frame. Installed TMP source guards this backing-string synchronization with `UNITY_EDITOR`. | Cache last authoritative displayed values, goal and rounded effect time. Ready GUI marker allocation is 0 across the final 179-frame sample; [24-frame direct raw recheck](Evidence/Profiler/after_Ready_Stacks.raw_stacks.json) found zero GC children under GUI Update and controller UpdateAction. This is primarily an Editor allocation saving; player benefit is avoiding redundant TMP/layout updates, not a proven 480 B mobile saving. |
| `D3Controller.UpdateAction` boxed `yield return 0` | Native baseline marker and exact GC child stacks show 20 B each frame. | `yield return null`, same next-frame coroutine behavior. Final Ready marker is 0 B, with actual route/movement/collision/revive checks retained. |
| `OnGUI → UnityEditor.DockArea/IMGUI` | Separate GCAlloc recordings/exported stacks; e.g. Home about 53–54 KB per analyzed frame under OnGUI. | Dominant remaining Editor activity. No production rewrite or unsupported runtime attribution. |
| Other kit coroutines | Baseline/post markers show unchanged boxing in `D3GameController.UpdatePerDistance` / `D3PatternSystem.WaitCheckFloor`. | Left unchanged; tiny relative to Editor costs. No unrelated gameplay/pattern fix. |

Allocation stacks were recorded separately (24 frames) from representative timing windows. The CLI hierarchy sample-ID stack export sometimes selected an Editor node for a script marker. The direct public `RawFrameDataView.GetSampleCallstack` export uses the exact `GC.Alloc` child index and supplies the reliable attribution; both raw outputs are retained. No forced collection was added.

## Transition costs and limits

Actual post-change Home→Game and Game→Home handoffs took 3.400 s / 0.838 s in the instrumented probe. Native 300-frame recordings show CPU maxima 1448.238 ms / 467.700 ms. The largest command-dispatch/JIT frames include about 443–445 ms in Pipeline's work queue; these are harness overhead. Home→Game also recorded a 1343.1 ms presentation wait and texture uploads. Do not describe all of these as UI script cost or infer phone stall duration.

[Direct all-thread native marker export](Evidence/Profiler/TRANSITION_RAW_MARKERS.json) records `GarbageCollectAssetsProfile` once per direction: **220.784 ms / 207.939 ms**. This is the existing post-handoff asset reclamation lifecycle, which remains unchanged. Removing it could retain unloaded menu/loader art; no safe replacement/release behavior was demonstrated, so it was retained. Native managed `GC.Collect` markers occurred 4 / 2 times in those windows, totaling 24.229 / 15.449 ms; no new forced GC call was added. UI rebuild/Canvas marker exports and the three largest spike breakdowns are retained separately. Transition recordings include test-command overhead and have no matched before-transition capture; no transition-speed improvement is claimed.

Whole-Editor memory totals differ with accumulated scripts, imports, inspectors and cached assets. [Three-cycle retaining-reference study](MEMORY_RETENTION.md) separates these from stable runtime ownership. The entire managed heap, native/GPU residency and the unexplained portion of Editor cache totals were not fully attributed. No leak-free or GPU-release claim follows from object counts alone.

The only production change after these timing captures was EventSystem selection ordering on the **failure** path. It is not executed in the four normal sampled states. All affected failure paths and the final ordinary smoke were rerun on that correction; the normal profiling code/quality/assets did not change.

## Raw files and disqualified attempts

[15 verified native capture archives](Evidence/Profiler/RAW_CAPTURE_ARCHIVES.json) preserve the original `.data` bytes with SHA-256. Unzip each archive into this Profiler folder before using the analysis tools or opening it in Unity. Raw copies also remain in the private durable backup. Supported JSON exports remain directly readable here.

`before_Running` was actually Ready; `before_Running_Valid` failed before its end checkpoint. Both are **disqualified**, retained for transparency, and excluded from the table. Only `before_Running_Driven` and `after_Running_Driven` are compared. Historical handoff measurements are not this baseline. Short windows, Editor repaints, sampling and harness overhead limit statistical significance; running median 16.629→16.620 ms is effectively unchanged.
''')
mem=[]
for phase in ['before','after']:
 for cycle in range(1,4):
  for state in ['Game','Home']:
   r=load(ev/f'{phase}_Cycle{cycle}_{state}.memory.json');c=r['counts'];mem.append(dict(phase=phase,cycle=cycle,state=state,game_objects=c['runtimeGameObjects'],material_instances=c['materialInstances'],render_textures=c['renderTextures'],input_references=c['inputReferences'],loaded_catalogs=c['loadedCatalogs'],runtime_menu_links=len(r['runtimeMenuLinks'])))
csvwrite('MEMORY_CYCLE_COUNTS.csv',mem)
mt='\n'.join('| '+' | '.join(str(r[k])for k in ['phase','cycle','state','game_objects','material_instances','render_textures','input_references','loaded_catalogs','runtime_menu_links'])+' |'for r in mem)
write('MEMORY_RETENTION.md',f'''# Live resources and retaining references

Three actual Main→Infinity Ready→Home cycles were sampled before and after, at consistent checkpoints with the same pool/route and 0.5 s settling. Input harness callbacks/buffers were cleared before the final cycle study. No extra unload sweep, `GC.Collect`, Editor restart or lower quality was used.

| Phase | Cycle | State | Scene/native GOs* | Material instances | RTs* | Input refs* | Loaded authoring catalogs* | Runtime menu-art links |
|---|---:|---|---:|---:|---:|---:|---:|---:|
{mt}

*Native inventory includes Editor-owned scene-view objects/RTs and loaded caches; the per-scene split is in each `.memory.json`. It is not a player-memory measurement. Initial pre-warm Home had more temporary input references; cycles 1–3 are the comparison, not that initial checkpoint.

After warm-up, counts stayed flat across all three cycles. Home increased from 678 to 688 GOs: five upgrade FillAreas, four slider area objects and one preview-only light. Game increased 11529→11544: six effect FillAreas, five upgrade FillAreas and four slider area objects. This is explicit saved hierarchy, not accumulating objects. Material instances stayed 43, Home RTs 25 / Game 27, input references 8.

Every Game checkpoint reports **zero runtime menu/roster/board-art retaining links**, zero loaded `SantaUIAssets` authoring catalogs and zero active menu preview actors. Native scene dependency validation separately rejects authoring catalog or large menu-art dependencies in GameScene. Home owns the catalog rows and 18 actual serialized menu-art links, including `ShopData.ListItemShop[*].Image`; those are expected. Exact static owner identities/scenes are exported at every checkpoint. Owned destruction now clears a stale WorldCurver reference, and a transition ledger releases its strong references after success/failure.

Preview uses the existing shared render texture and shared source materials. It does not create a new material or RT per character/frame. Posed mesh bounds use one temporary baked mesh per newly visible actor, destroyed afterward. Hidden previews are disabled. Three-cycle counts support bounded ownership for these observed flows.

Loaded font/atlas/roster/board texture inventories are retained separately from live runtime serialized links. Editor/import/inspector and ephemeral diagnostic assemblies can retain caches; a global texture/allocated-memory increase is not proof that Game retained the Home catalog. This pass did not obtain a complete managed-heap dominator graph or GPU residency map, so the remaining Editor memory delta is only partially explained. No claim that all cached textures were released, or that phone RAM improved, is made.

See [cycle CSV](MEMORY_CYCLE_COUNTS.csv), `Evidence/before_Cycle*.memory.json`, `Evidence/after_Cycle*.memory.json`, [native dependencies](Evidence/NATIVE_VALIDATION.json), and [profiling limits](PROFILING.md).
''')
mapping={
'ROLLBACK-01':('Final_Order_Exact_Rollback_And_Gameplay_Verified.json','Exact source identities, enemy/item/building, tags and enabled flags after both failure phases.'),
'ROLLBACK-02':('Final_Order_Exact_Rollback_And_Gameplay_Verified.json','Actual A/D movement, native coin/obstacle trigger, surviving chaser, paid revive, new Retry and Home.'),
'ROLLBACK-03':('Final_Order_Zero_Clock_Late_Failure.json','Late failure at Time.timeScale=0 retains Pause caller, clock, route, level and source owner identities.'),
'ROLLBACK-04':('Final_Order_Real_Completed_Next_Failure.json','Real production Level1 goal/completion, failed Next retains completed source; successful Next then Level2.'),
'LOAD-01':('Final_Order_Cold_Retry_And_Minimums_Verified.json','Actual cold initial failure, native visible/usable Retry, one Home and no player/autorun.'),
'LOAD-02':('Final_Order_Cold_Retry_And_Minimums_Verified.json','Initial/secondary zero and 3 s, repeated requests and paused clock; restore 1.5/0.75 defaults.'),
'UI-01':('SLIDER_AND_LAYOUT_INTERACTIONS.json','Both sliders drag 0/.5/1 at all sizes; keyboard, taps, native source volume and persisted/readback values.'),
'UI-02':('SLIDER_AND_LAYOUT_INTERACTIONS.json','Game caller tests plus paused return and unchanged distance; REAL_SLIDER_TAPS.json also covers native track taps.'),
'UI-03':('SLICED_FILL_EDGE_CASES.json','All 13 loading/upgrade/effect views at 0/.001/.5/1/NaN/Infinity: 78 rect checks and unchanged data.'),
'CAPTURE-01':('CAPTURE_MATRIX_VERIFICATION.json','12 required fresh images, completed renders, expected panels, frame/size/hash metadata; visually inspected.'),
'CAPTURE-02':('ASSERTION_CALIBRATION.json','Main/Game controls, scroll endpoints, safe-area and MAX/long-bank fixtures; deliberate wrong panel/overflow/offscreen rejected.'),
'PREVIEW-01':('PREVIEW_SELECTION_AND_REENTRY.json','Saved 0.25 preview key, existing supported held idle, Santa Home/Characters re-entry; final 3-size captures.'),
'PREVIEW-02':('PREVIEW_SELECTION_AND_REENTRY.json','Actual existing Sofia selection/Home/Characters, then Santa selected again; one visible preview and hidden activity off.'),
'PRESERVE-01':('NATIVE_VALIDATION.json','5 atlases/72 bindings/2 TMP fonts/99 glyphs/2 loaders; no missing scripts; hashes/GUIDs checked separately.'),
'PRESERVE-02':('ROUTE_SMOKES.json','All 5 selections and actual move/jump/roll/pause; original finite ranges and native start policies retained.'),
'PRESERVE-03':('FRESH_PROFILE_RESULTS.json','Empty isolated backed-up game key set: no wallet/upgrade flags seeded; cold Home, native defaults, explicit Play/Start.'),
'PROFILE-01':('Profiler/RAW_CAPTURE_ARCHIVES.json','Matched 1x Home/Ready/actual Running/paused Settings; raw timings/counters/condition manifests, invalid attempts excluded.'),
'PROFILE-02':('Profiler/after_Ready_Stacks.raw_stacks.json','Actual native allocation stacks; Editor TMP and IMGUI attribution; zero measured Ready GUI/controller allocation after safe fixes.'),
'PROFILE-03':('after_Cycle3_Game.memory.json','Three before/after resource cycles, stable warm counts and live reference paths; full heap/GPU attribution remains a stated limit.'),
'PROFILE-04':('Profiler/TRANSITION_RAW_MARKERS.json','Both actual handoffs, UI/Canvas/managed GC and asset collector markers; sweep retained, harness spikes distinguished.'),
'FINAL-01':('Final_Normal_And_Failure_Window_Errors.json','Final compiled normal roundtrip and rerun failure paths: zero new errors; account-service warnings separately retained.'),
'FINAL-02':('SAVE_RESTORATION_FINAL_READBACK.json','41 exact raw typed values, 10 full caches, original clean Loading scene, material flags and Editor/display restoration.'),
}
cases=list(csv.DictReader((doc/'Inputs/ACCEPTANCE_MATRIX.csv').open(encoding='utf-8-sig')));testRows=[]
for row in cases:
 if row['id']=='GIT-01':testRows.append(dict(id=row['id'],area=row['area'],status='DELIVERY_STEP',evidence='PUBLICATION.md (written after first verified push)',result='Commit/push/reachability are final delivery steps; never count as an Editor test. Full delivered tip is returned after remote verification.'));continue
 evidence,result=mapping[row['id']];assert(ev/evidence).is_file();testRows.append(dict(id=row['id'],area=row['area'],status='PASS',evidence='Evidence/'+evidence,result=result))
testRows.extend([dict(id='ANDROID_DEVICE',area='Excluded',status='EXCLUDED',evidence='PROFILING.md',result='No APK/build/device work authorized or run.'),dict(id='OLD_GAMEPLAY_BUGS',area='Preservation',status='EXCLUDED',evidence='IMPLEMENTATION_REPORT.md',result='Revive over-cap speed/Life policy/upgrade increments/star boundaries/pause-effect clocks not rebalanced.'),dict(id='INVALID_BASELINE_WINDOWS',area='Historical failed harness attempts',status='EXCLUDED',evidence='PROFILING.md',result='Two mislabeled/failed running attempts retained, excluded from measurements.')]);csvwrite('EDITOR_TEST_RESULTS.csv',testRows)
write('IMPLEMENTATION_REPORT.md',f'''# Santa UI correction pass

Implemented the four corrections in the existing checkout on **15 December 2026**. Reviewed/start revision: `256a3e9a61a5a202b35bc9a768897a57c4a38917`, branch `main`, repository https://github.com/asadsheikh257/SantaEndless. No reset/history rewrite. Owner material/package/scene/settings work remains outside this task commit. The package prompt, independent review, acceptance matrix and bundled UI rules were read as task reference; authorization comes from the owner's explicit request.

## Four corrections

1. **Exact failed-handoff recovery — fixed and rerun.** Baseline late-failure injection reproduced lost enemy/item/building owners and eagerly changed route/level state. `SantaOwnerState` snapshots exact source references, level/navigation state, input overrides, camera/curvature/audio ownership; router cleanup disposes the failed destination, restores source identity/state and clears transaction references. Route/level authorization is published only at successful handoff; Next no longer increments first. Newly created unpublished persistent level owners are removed without rewriting earned data. Console review caught an intermediate ordering error selecting a disabled EventSystem. Final code re-enables/registers the source first, then restores EventSystem selection. All affected late-failure, real post-recovery gameplay, completed-level Next, zero-clock and cold Retry paths were rerun after that fix.
2. **Sliders and shared sliced width — fixed.** The Slider drove a fill stretched over the tall outer touch control. Saved native prefab now gives track/fill matching 20-reference-unit height, centered thumb and transparent full hit area. `SantaSettings` saves through the native sound owner plus `PlayerPrefs.Save`. Real drags, track taps, keyboard moves, volume readback, persistence and paused caller return passed. A shared lightweight `SantaSlicedFill` clamps/display-width changes for the 13 existing loading/upgrade/effect bars; empty emits no image, tiny values have no minimum cap protrusion. Original Image references, sprites/borders and authoritative data are retained. Authoring helper compiles and recreates the corrected structure; its full regeneration was not run.
3. **Capture and fit assertions — fixed.** Capture waits for expected ready panel, TMP/Canvas updates and at least three player-loop/two rendered frames before freezing and reading the native Game-view target. PNG/frame/panel/scene/route/safe-area/clock/hash metadata is verified after writing. Strict assertions check actual panel, single foreground, real raycast reachability, overlap/offscreen controls, TMP overflow/ink fit, exact-once 90-unit reservation and slider geometry. Expected negative fixtures prove wrong state, overflow and offscreen actions fail. All 12 required HUD/Pause/Settings/Upgrades captures at 720×1280, 768×1024 and 1080×2400 are fresh, have four distinct hashes at each size and were visually inspected. Shared Main panels, first/last scroll positions and a 34-bottom/54-top-pixel safe-area fixture plus display-only MAX/long-bank state also passed.
4. **Preview-only presentation — fixed.** Native inspection found white RawImage tint, existing linear render texture in Gamma, shared unchanged curved character materials, no preview key and actual running clip. Final menu clones hold the verified existing `PauseUI` idle clip rather than an assumed full state path; `IsUIManger` prevents AnyState returning to Run. A once-per-actor baked posed bound fits the whole model instead of expanded curved-world renderer bounds. One warm, no-shadow light at intensity 0.25 and an isolated layer 31 affect only visible menu clones. Native comparisons selected this restrained value over 0.85/0.45 trials. Feet now form a stable standing reference on the existing road composition; no physical floor/shadow/art substitute was added. Santa and actual selected Sofia passed re-entry, then Santa was selected again. Gameplay layer, Animator/controller/clips, model, rig and camera remain unchanged.

## Verification and profiling

[Acceptance results](EDITOR_TEST_RESULTS.csv), [fresh evidence](EVIDENCE_INDEX.md), [rollback identities](ROLLBACK_EVIDENCE.json), [profiling](PROFILING.md), [memory references](MEMORY_RETENTION.md), [restoration](PRESERVATION_AND_RESTORATION.md).

Final ordinary smoke includes cold Home with no player/autorun, Infinity Ready distance 0, actual Start/run, pause→Settings→Done with no movement/scoring, resume and Home. It observes one active EventSystem, one AudioListener and one gameplay camera. Every route passed a brief real move/jump/roll/pause smoke; finite goals/ranges stayed distinct. Existing NoEnemy/finite route AutoRun **after explicit Play** is retained, not confused with forbidden cold-Home autorun. Actual Level1 production completion was used for Next-failure testing; no additional long Level2/3 completion runs were required or claimed.

A genuinely empty protected key-set launch initialized the real defaults (0 coins, 3 lives, 0 board uses) and configured upgrade prices/bonuses without pre-seeding upgrade keys. Native first-launch preference initialization no longer calls global Editor SaveAssets/Refresh during Play, protecting the owner's dirty assets; configured defaults and keys are unchanged. This is the necessary initialization/integration fix, not an economy change.

Allocation fixes: changed-value label updates and a measured boxed next-frame yield. Ready GUI/controller GC children become zero in the sampled recheck. Running median 16.629→16.620 ms is effectively unchanged. Most GC is Editor IMGUI; persistent total memory is not fully attributed. Existing asset reclamation causes roughly 208–221 ms Editor transition work and remains unchanged because safe removal was not demonstrated. No phone-performance claim.

## Changed production paths

`Assets/SantaUI/Runtime/`: new `SantaOwnerState.cs`, `SantaSlicedFill.cs` (+ native metas); changed `SantaFlow.cs`, `SantaGameUI.cs`, `SantaMainUI.cs`, `SantaLoader.cs`, `SantaSettings.cs`, `SantaUpgrades.cs`.

`Assets/Runner/Scripts/SantaPreviewCamera.cs`; `Assets/3D Runner Engine/Scripts/Gameplay/D3Controller.cs`; `Assets/3D Runner Engine/Scripts/Level Manager/D3LevelSystemManager.cs`.

Six saved native assets: `Assets/SantaUI/Scenes/MainScene.unity`; `Assets/SantaUI/Prefabs/Panels/SettingsPanel.prefab`, `UpgradesPanel.prefab`, `GameplayHUD.prefab`; `Assets/SantaUI/Prefabs/InitialLoadingPanel.prefab`; `Assets/SantaUI/Resources/SantaUI/TransitionLoadingPanel.prefab`. Existing GUIDs preserved. Tooling/report paths are under this pass plus updated `docs/SantaUI/Tools/AuthorUI.cs` and root summary/index.

## Preserved and disclosed

All 53 UI source PNGs, Santa inputs/materials/shaders, rig/Avatar/clips, equipment, game root/physics/camera, world/curved rendering, route data, economy/save schema and service behavior are protected by fresh file hashes. Five atlases, 72 bindings, two TMP fonts/99 required glyphs, three production scenes and exactly two loader assets retain their identities/defaults (1.5 / 0.75 s). No new art, package, startup/plugin init, SDK/ads, feature, quality cut or Android work.

Old revive over-cap speed, Life semantics, double upgrade/cap logic, strict star boundaries/rating overwrite and paused effect clocks remain unchanged. Revive over-cap behavior was observed during genuine testing and explicitly not rebalanced. Historical failed harness compiles, a transient HTTP 400 during Play reload, early preview trials, two rejected baseline windows, and the intermediate EventSystem ordering error remain distinguishable in raw logs. They are not final PASS evidence. Final normal/failure error window after the ordering correction contains **zero new errors**; installed Unity account-service connectivity warnings remain separate.

No implementation blocker remains. Limits are Editor-only profiling, no GPU/phone performance validation, incomplete whole-heap/cache attribution and the explicitly retained transition reclamation cost. Original clean Loading scene/progress are restored; three derived live Editor-layout differences are disclosed, not misreported as byte-identical serialized runtime properties.
''')
write('PRESERVATION_AND_RESTORATION.md',f'''# Preservation and owner restoration

Fresh checkpoint: `D:/Projects/SantaEndless_Backups/BeforeUICorrections_20261215_0915Z`, created before this task's fixtures/edits. `Project_Before_UI.zip` contains 2212 files, each entry SHA-256 verified; archive SHA-256 `7ab78b590796a156e6326fb4ddc1f984d5d036573c490c02ef0989b9de84def0`. It preserves current owner edits, not just the reviewed Git baseline. Raw progress, typed cache and original Editor/scene/selection state remain private outside the repository.

[Source hash audit](Evidence/PRESERVATION_SOURCE_HASHES.json): {pres['freshOriginalFiles']} original files checked; only the 15 authorized existing code/native paths changed, plus two new runtime scripts/metas. {pres['protectedFiles']} protected source assets match their fresh hashes; all 53 UI PNGs and existing metas/GUIDs are unchanged. Source Santa FBX/PNGs, materials, shaders, animation/controllers, world assets, pipeline/performance/settings and owner package/material/scene edits are unchanged from task start. No missing/duplicate SantaUI meta GUIDs. Native asset checks are [here](Evidence/NATIVE_VALIDATION.json).

[Progress readback](Evidence/SAVE_RESTORATION_FINAL_READBACK.json) confirms **all 41 original registry values/types/raw bytes identical**, with temporary values removed. Native typed cache was restored first, then exact raw registry data in the actual owner's context, followed by read-only verification. No owner save values are published. Fresh testing used a temporarily empty backed-up game key set; application identity and other profiles/EditorPrefs were not changed.

[Cache/selection verification](Evidence/CACHE_AND_SELECTION_RESTORATION.json) compares all ten original serialized controller caches and dirty flags exactly, with no mismatches. Original selection and Play-start scene preference are restored. Temporary level eligibility, wallet, owned-character flags, source-prefab cache values and SDK-generated files absent at task start were removed/restored. Original UserSettings files were copied back and hash-checked separately.

Original active scene is **Assets/SantaUI/Scenes/LoadingScene.unity, clean**; it is retained, not replaced by a historical unsaved Infinity backup. Play exit restored that scene. No owner scene/material was globally saved. [Native scene/material comparison](Evidence/OWNER_SCENE_AND_MATERIAL_VERIFICATION.json) checks 2308 properties and all 188 material shader/keyword/queue/instancing states, including 121 enabled instancing flags. No unexpected differences or material mismatches.

Three derived live display differences remain explicitly recorded: TMP enables standard Canvas shader channels 0→25, and the existing enabled EnvelopeParent AspectRatioFitter computes the background SizeDelta/SizeDelta.y after viewport layout. The fresh private copy is unrendered. These do not change source scene bytes or dirty the scene. The first strict comparison that exposed them is retained as `OWNER_SCENE_LAYOUT_DERIVED_DIFFERENCES.json`; all other authoritative component values/anchors/tags/layers remain checked. This is not an assertion that every derived runtime layout property was identical.

Original Game-view selection/stats/vSync and three owned temporary sizes, input/background policy, audio mute, random state, quality/frame pacing/time scale, profiler configuration/history and auto-tick=false were restored. [Editor restoration](Evidence/EDITOR_STATE_RESTORATION.json), [extra restoration](Evidence/EXTRA_STATE_RESTORATION.json), [auto tick](Evidence/Restore_Original_Auto_Tick.json). No Console-clear command was issued. Native Clear-on-Play behavior may reset visible counts; historical buffered entries remain separate from the final zero-new-error window.

Native edits were saved through Editor APIs before Play. Full authoring regeneration was not run. No preview-only lighting reaches world layer 10; no new per-frame RT/material creation. No model/detail cuts, package changes or unrelated gameplay fixes. Working-copy code hashes may differ from Git blob hashes solely through the repository's normal text line-ending conversion; binary art/native preservation is byte-for-byte.
''')
lines=['# Fresh evidence index','','Historical `docs/SantaUI/Evidence/After_{HUD,Pause,GameSettings,GameUpgrades}_{width}` images shared stale pixels and are **not** valid named-state proof. The fresh captures below replace that evidence; historical files remain unchanged.','','| Size | Actual state | PNG | Metadata/frame | SHA-256 |','|---|---|---|---|---|']
for size,state,image,meta,frame,digest in matrix:lines.append(f'| {size} | {state} | [Native image]({image}) | [frame {frame}](Evidence/{meta}) | `{digest}` |')
lines+=['','Every required image was opened and visually inspected: correct named panel, thin sliders/centered knobs, legible content, fixed Back/Done actions, expected scrolling and preserved top area. Metadata and distinct hashes alone were not treated as visual proof.','','## Matching native comparisons','','| Before | Final/after |','|---|---|','| [Home Santa](Evidence/Screenshots/Before_Home_Santa_720.png) | [Final saved Home Santa](Evidence/Screenshots/Final_Home_Santa_720x1280.png) |','| [Characters Santa](Evidence/Screenshots/Before_Characters_Santa_720.png) | [Final saved Characters Santa](Evidence/Screenshots/Final_Characters_Santa_720x1280.png) |','| [Main sliders](Evidence/Screenshots/Before_Main_Settings_720.png) | [Main sliders](Evidence/Screenshots/After_Main_Settings_720x1280.png) |','| [Game sliders](Evidence/Screenshots/Before_Game_Settings_720.png) | [Game sliders](Evidence/Screenshots/After_Game_Settings_720x1280.png) |','','Native same 720×1280 Game-view RGBA readback, Gamma pipeline, no tint/crop/recolor correction. Old bank/best values reflect explicitly protected test progress; they are not a visual-style change. Final preview key is 0.25; earlier Review1 images were 0.85 trials and are superseded by Final_* and the latest selected-character captures.','','## Additional real evidence','','- [Actual running Santa](Evidence/Screenshots/Final_Actual_Gameplay_Running_720x1280.png), [final normal state/owners](Evidence/FINAL_NORMAL_SMOKE.json).','- [Selected Sofia Home](Evidence/Screenshots/After_Home_Selected_1_720x1280.png), [selected Santa](Evidence/Screenshots/After_Home_Selected_0_720x1280.png), [selection/re-entry/clip identities](Evidence/PREVIEW_SELECTION_AND_REENTRY.json).','- [Safe-area/MAX/long bank](Evidence/Screenshots/After_Game_Upgrades_MAX_LongBank_SafeArea_768x1024.png), [strict layout](Evidence/After_Game_Upgrades_MAX_LongBank_SafeArea_768x1024.layout.json). Display-only text/state fixture; no upgrade data change.','- [Zero/tiny/half/full sliced bars](Evidence/Screenshots/After_Sliced_Upgrades_Zero_Tiny_Half_Full_720x1280.png), [78 edge checks](Evidence/SLICED_FILL_EDGE_CASES.json).','- [Cold failure with visible Retry](Evidence/Screenshots/Cold_Loader_Failure_Visible_Retry.png); native frame/hash and subsequent successful click are in [rollback evidence](ROLLBACK_EVIDENCE.json).','- [Unseeded fresh profile Home](Evidence/Screenshots/Fresh_Profile_Cold_Home_720x1280.png), [fresh results](Evidence/FRESH_PROFILE_RESULTS.json).','- [Full capture register](CAPTURE_REGISTER.csv), [matrix verification](Evidence/CAPTURE_MATRIX_VERIFICATION.json), [real drags/keyboard/persistence](Evidence/SLIDER_AND_LAYOUT_INTERACTIONS.json), [real taps](Evidence/REAL_SLIDER_TAPS.json), [negative assertion calibration](Evidence/ASSERTION_CALIBRATION.json).','- [Profiler archive hashes](Evidence/Profiler/RAW_CAPTURE_ARCHIVES.json), [counter comparison](PROFILING_BEFORE_AFTER.csv), [memory cycles](MEMORY_CYCLE_COUNTS.csv).','','Early failed previews, rejected baseline windows, diagnostic compile/API attempts and pre-ordering-error evidence remain in Evidence with their actual command exit codes. Final acceptance uses the post-ordering Final_Order_* rechecks and final normal/error-window outputs; 48 historical/subsequent rollback records are not claimed as 48 independent acceptance cases.','']
write('EVIDENCE_INDEX.md','\n'.join(lines))
write('README.md','''# Santa UI corrections and profiling

[Implementation](IMPLEMENTATION_REPORT.md) · [Editor acceptance](EDITOR_TEST_RESULTS.csv) · [Native comparisons/evidence](EVIDENCE_INDEX.md) · [Rollback](ROLLBACK_EVIDENCE.json) · [Profiling](PROFILING.md) · [Memory](MEMORY_RETENTION.md) · [Preservation/restoration](PRESERVATION_AND_RESTORATION.md)

Four corrections implemented and tested in the connected Unity Editor. Reviewed baseline `256a3e9a61a5a202b35bc9a768897a57c4a38917`; newer/unrelated owner work preserved. Editor-only; phone/GPU performance is not verified. Publication verification is added after the first real push; final delivered full SHA is returned with the remote reachability check.
''')
rootread=root/'docs/SantaUI/README.md';text=rootread.read_text(encoding='utf-8-sig');notice='''> **15 December correction pass:** [Four fixes, genuine replacement captures and profiling](CorrectionPass_256a3e9a/README.md). Historical gameplay panel screenshots below contained stale pixels; use the new pass for named HUD/Pause/Settings/Upgrades proof. Current owner state was the clean Loading scene, restored after testing; the previous pass's unsaved Infinity note below is historical.

'''
if notice not in text:rootread.write_text(text.replace('# Santa UI delivery\n\n','# Santa UI delivery\n\n'+notice,1),encoding='utf-8')
rootidx=root/'docs/SantaUI/EVIDENCE_INDEX.md';text=rootidx.read_text(encoding='utf-8-sig');notice='''> **Historical capture erratum:** the old HUD/Pause/GameSettings/GameUpgrades sets shared stale pixels at each width. Their filenames and earlier PASS counts do not establish the named rendered states. [Fresh completed-render replacements, strict assertions and metadata](CorrectionPass_256a3e9a/EVIDENCE_INDEX.md) supersede them. Historical images are retained unchanged.

'''
if notice not in text:rootidx.write_text(text.replace('# Evidence index\n\n','# Evidence index\n\n'+notice,1),encoding='utf-8')
print(json.dumps(dict(acceptanceCases=len(cases),positiveLayouts=len(positive),verifiedCaptureFiles=len(captureRows),requiredMatrixImages=len(matrix),rollbackHistoryRecords=len(rollback),reportsWritten=True)))
