"""Assemble reviewable reports from native evidence. Never generates or edits evidence images."""
import csv, datetime, hashlib, json, pathlib, re, subprocess
import numpy as np
from PIL import Image

ROOT=pathlib.Path(__file__).resolve().parents[3]
DOC=ROOT/'docs/SantaSnowTheme'
E=DOC/'Evidence'
BACKUP=pathlib.Path('D:/Projects/SantaEndless_Backups/BeforeSnow_20261212_1725')
def read(p):return json.loads(pathlib.Path(p).read_text(encoding='utf-8-sig'))
def write(p,obj):pathlib.Path(p).write_text(json.dumps(obj,indent=2),encoding='utf-8')
def sha(p):return hashlib.sha256(pathlib.Path(p).read_bytes()).hexdigest()
def md(name,text):(DOC/name).write_text(text.strip()+'\n',encoding='utf-8')
def table(path,rows):
    with path.open('w',newline='',encoding='utf-8') as f:
        w=csv.DictWriter(f,fieldnames=list(rows[0]));w.writeheader();w.writerows(rows)
def guid(path):return re.search(r'^guid: (\w+)',(ROOT/(path+'.meta')).read_text(encoding='utf-8-sig'),re.M)[1]

register=read(E/'SNOW_ASSET_REGISTER.json')
registry=read(ROOT/'Assets/Art/Themes/SantaSnow/Editor/SantaSnowAssignments.json')
integrity=read(DOC/'SOURCE_INTEGRITY.json')
assets=read(E/'NATIVE_ASSET_VALIDATION.json')
restored=read(E/'RESTORE_REAPPLY_TEST.json')
final=read(E/'FINAL_EDITOR_STATE.json')
save=read(E/'SAVE_RESTORATION_FINAL_READBACK.json')
user=read(E/'USER_SETTINGS_RESTORATION.json')
routes=read(E/'FINAL_ROUTE_VIEWS.json')
checks=read(E/'SHORT_EDITOR_CHECKS_AllRoutes_Run.json')
restart=read(E/'INFINITY_RESTART_RECHECK.json')
semantic=read(E/'PREFAB_NON_MATERIAL_COMPARISON.json')
console=read(E/'Console_New_Errors_Since_Original_Cursor.json')
delivery=read(E/'DELIVERY_VERIFICATION.json') if (E/'DELIVERY_VERIFICATION.json').exists() else None
git_before=read(BACKUP/'Git_Before.json')
tex_by_path={r['source']:r for r in register['textures']}
mat_by_guid={r['originalGuid']:r for r in register['materials']}
before_files={r['path']:r for r in read(BACKUP/'Project_Inputs_Before.json')}
audit=read(E/'ASSIGNMENT_AUDIT.json')
runtime=read(E/'POOL_COVERAGE.json')

mapping=[]
for a in registry['assignments']:
    m=mat_by_guid[a['originalGuid']];t=tex_by_path[m['originalTexture']]
    mapping.append(dict(prefabPath=a['prefabPath'],prefabGuid=a['prefabGuid'],rendererPath=a['rendererPath'],rendererType=a['rendererType'],rendererComponentIndex=a['componentIndex'],materialSlot=a['slot'],meshGuid=a['meshGuid'],meshLocalId=a['meshLocalId'],originalMaterialPath=m['original'],originalMaterialGuid=m['originalGuid'],originalMaterialSha256=before_files[m['original']]['sha256'],snowMaterialPath=m['snow'],snowMaterialGuid=m['snowGuid'],snowMaterialSha256=sha(ROOT/m['snow']),originalTexturePath=t['source'],originalTextureGuid=t['sourceGuid'],originalTextureSha256=before_files[t['source']]['sha256'],snowTexturePath=t['output'],snowTextureGuid=t['guid'],snowTextureSha256=sha(ROOT/t['output'])))
table(DOC/'ORIGINAL_TO_SNOW.csv',mapping)

with (DOC/'Inputs/SOURCE_TEXTURE_REGISTER.csv').open(encoding='utf-8-sig',newline='') as f:candidates=list(csv.DictReader(f))
for path in tex_by_path:
    if path not in {r['sourcePath'] for r in candidates}:candidates.append(dict(sourcePath=path,sourceGuid=guid(path),family='Bridge road / shared monster atlas',reviewedGitBlobSha='ADDED_BY_ACTUAL_CONSUMER_AUDIT'))
source_rows=[]
for c in candidates:
    path=c['sourcePath'];im=Image.open(ROOT/path);rgba=im.convert('RGBA');t=tex_by_path.get(path)
    direct=[r['route'] for r in runtime if path in {s['texture'] for s in r['seen']}]
    if '/Obstacle/texture/Tx_Bridge' in path:
        mat='Tx_Bridge(2).mat' if '(2)' in path else 'Tx_Bridge.mat'
        direct=[r['route'] for r in runtime if any(x['active'] and x['enabled'] and any(p.endswith('/'+mat) for p in x['materials']) for f in r['floors'] for x in f['renderers'])]
    if t:reason='Active native pool/render evidence; distinct source-specific Snow artwork implemented.'
    elif path.endswith('/RoadSpecial.png'):reason='Reachable legacy special-floor mesh, but all four modelRoad(3) renderers are disabled. Native special mode on all five routes had no active Building/Floor/Tunnel texture consumers. Original alpha 242..255 retained.'
    else:reason='No configured consumer in the five-route dependency/pool audit; all three actual title menus have zero active environment texture consumers. Source retained; no redundant Snow map generated.'
    source_rows.append(dict(sourcePath=path,sourceGuid=guid(path),freshSha256=sha(ROOT/path),reviewedGitBlobSha=c.get('reviewedGitBlobSha',''),currentGitBlobSha=subprocess.check_output(['git','hash-object','--',path],cwd=ROOT,text=True).strip(),width=im.width,height=im.height,channels=im.mode,alphaMin=rgba.getchannel('A').getextrema()[0],alphaMax=rgba.getchannel('A').getextrema()[1],family=c.get('family',''),status='IMPLEMENTED' if t else 'NOT_APPLICABLE_UNUSED',activeRouteProof=';'.join(direct),snowPath=t['output'] if t else '',snowGuid=t['guid'] if t else '',uvEvidence='Evidence/UVLayouts/'+pathlib.Path(path).stem.replace(' ','_')+'_UV.png' if any(x['textures'][0]['path']==path for x in audit) else '',reason=reason))
table(DOC/'SOURCE_TEXTURE_AUDIT.csv',source_rows)

pixel_checks=[];performance=[]
for p in sorted(E.glob('*_Comparison.json')):
    r=read(p)
    if not all(k in r for k in ['before','control','restore','after']):continue
    a=np.array(Image.open(DOC/r['before']).convert('RGBA'))
    for key in ['control','restore']:
        b=np.array(Image.open(DOC/r[key]).convert('RGBA'));delta=np.abs(a.astype(np.int16)-b.astype(np.int16))
        pixel_checks.append(dict(case=r['label'],comparison=key,changedPixels=int(np.any(delta,axis=2).sum()),maxChannelDelta=int(delta.max()),width=a.shape[1],height=a.shape[0]))
    if r['label'].startswith('Matched'):
        for metric in ['drawCalls','setPassCalls','triangles','vertices']:
            x=r['beforeCounts'][metric];y=r['afterCounts'][metric]
            performance.append(dict(case=r['label'],width=r['initial']['width'],height=r['initial']['height'],metric=metric,before=x,after=y,delta=y-x,context='Identical paused game frame/camera/pose/lights; native UnityStats. Editor render observation, not phone profiling.',evidence='Evidence/'+p.name))
        for metric in ['sharedMaterialCount','environmentMaterialCount','textureCount','referencedTextureBytes']:
            x=r['beforeResources'][metric];y=r['afterResources'][metric]
            performance.append(dict(case=r['label'],width=r['initial']['width'],height=r['initial']['height'],metric=metric,before=x,after=y,delta=y-x,context='Actual instantiated renderer references including inactive pool. Editor caches excluded from this sum; not phone RAM.',evidence='Evidence/'+p.name))
write(E/'PIXEL_RESTORE_COMPARISON.json',pixel_checks)
table(DOC/'PERFORMANCE_SANITY.csv',performance)

alpha=[]
for t in register['textures']:
    a=np.array(Image.open(ROOT/t['source']).convert('RGBA'))[:,:,3];b=np.array(Image.open(ROOT/t['output']).convert('RGBA'))[:,:,3]
    alpha.append(dict(source=t['source'],snow=t['output'],sourceSize=list(a.shape[::-1]),snowSize=list(b.shape[::-1]),alphaIdentical=bool(np.array_equal(a,b)),differentGuid=t['sourceGuid']!=t['guid']))
protected=[]
for path,rect in [('Tx_Bridge(2)',(476,0,1024,1024)),('Tx_Tunnel(2)',(282,50,377,137)),('Tx_TunnelRL01(2)',(917,522,1024,661))]:
    t=next(t for t in register['textures'] if pathlib.Path(t['source']).stem==path)
    a=np.array(Image.open(ROOT/t['source']).convert('RGBA'));b=np.array(Image.open(ROOT/t['output']).convert('RGBA'));x,y,r,d=rect
    protected.append(dict(source=t['source'],snow=t['output'],rectTopLeftPixels=list(rect),rgbaIdentical=bool(np.array_equal(a[y:d,x:r],b[y:d,x:r]))))
write(E/'ALPHA_DIMENSION_AND_PROTECTED_PIXEL_CHECKS.json',dict(textures=alpha,protectedObstacleRegions=protected))

starts=[]
for p in E.glob('*.command.json'):
    r=read(p);args=r.get('arguments',[])
    if args[:2]==['editor.playmode','start'] and r.get('exitCode')==0:starts.append(r['utc'])
first_play=min(starts)
classification=dict(originalCursor=438,session='56a414cfddeb4046863c30322ce31981',newHistoricalErrors=console['entries'],firstPlayCommandUtc=first_play,errorsAfterFirstPlay=[r for r in console['entries'] if r['timestampUtc']>=first_play],currentNativeConsole=console['groundTruth'],interpretation='One TimeManager manager-load diagnostic was recorded during pre-play Editor audit/preparation. No stack trace identifies its exact internal call. No new errors were recorded during subsequent Play checks. Do not claim zero new historical errors. Current native Console has zero errors and compilation has not failed. The later TimeManager file-format-only change was separately recovered from the fresh backup through Unity FileUtil after proving all native time values unchanged.')
write(E/'CONSOLE_CLASSIFICATION.json',classification)

assert integrity['allImmutableInputsPreserved']
assert final['originalUnsavedSceneSnapshotByteIdentical'] and final['sdkOriginalAbsencePreserved']
assert save['identical'] and user['allMatch']
assert all(x['pass'] for x in semantic['prefabs'])
assert all(t['alphaIdentical'] and t['differentGuid'] for t in alpha) and all(p['rgbaIdentical'] for p in protected)
assert all(p['changedPixels']==0 for p in pixel_checks)
assert not classification['errorsAfterFirstPlay'] and console['groundTruth']['consoleErrors']==0

recycles={r['route']:r['evidence'] for r in checks if r['test']=='generated and recycled chunks'}
route_table='\n'.join('| '+r['route']+' | '+str(recycles[r['route']]['recycled'])+' | '+str(recycles[r['route']]['frameEnd']-recycles[r['route']]['frameStart'])+' | '+format(recycles[r['route']]['timeEnd']-recycles[r['route']]['timeStart'],'.2f')+' | '+str(recycles[r['route']]['snapshot']['game']['ScoreToWin'])+' | PASS |' for r in routes)
status='COMPLETE — implementation, Editor verification and verified implementation-commit delivery' if delivery else 'EDITOR IMPLEMENTATION VERIFIED — Git delivery pending'
md('IMPLEMENTATION_REPORT.md',f'''# Santa Snow theme — 2026-12-12 (Asia/Karachi)

Status: **{status}**.

The approved winter surface treatment is active through the existing shared environment pool prefabs on all five registered gameplay scenes. Sixteen source-specific Snow albedo PNGs and seventeen shared material configurations have new GUIDs. Twenty-one existing prefab files changed; twenty-four mapped prefab consumers cover 495 stable renderer/material slots, including nested inheritance. No gameplay scene was saved or modified on disk.

The previous environment's dark albedo atlases were the cause of dark roofs, walls and paving. New artwork supplies white roof/ledge snow, cream/slate facades, warm existing windows and pale blue packed-snow stone/road detail. The real source UVs and meshes were reused. The bridge atlas's monster regions and the tunnel spider/owl mesh regions preserve original decoded RGBA pixels exactly. Fence caps and upper edges were refined by baking generated frost into their measured UV triangles, without changing geometry.

The package was extracted beside the project at `D:/Projects/Santa_Snow_Theme_Codex_Package`. Its ZIP SHA-256 is `48d3a28f774a96e6655107fd1d23a951580f97f9554fc0ebd5c533afcbba08e2`. The exact approved image was opened; its SHA-256 is `3030b0dd8d82bcd72d4e1954b861e87dbcd77831adc432c1531097a018a93b0a`.

Actual tools: connected Unity CLI 1.0.1 / Pipeline 1.0.1, Unity 6000.6.12f1, and the built-in image-generation tool for sixteen distinct atlas edits. Native Editor APIs created materials, copied import settings, changed prefab assignments and performed UV-aware pixel packing. Original mesh UVs were read with MeshUtility for the three non-readable road meshes; their importer Read/Write flags were not changed. Blender, new packages, pipeline migration and builds were unnecessary.

Changed asset paths are `Assets/Art/Themes/SantaSnow/Textures`, `Materials`, and `Editor`, plus the 21 pool-prefab assignment files listed in [SOURCE_INTEGRITY.json](SOURCE_INTEGRITY.json). [ORIGINAL_TO_SNOW.csv](ORIGINAL_TO_SNOW.csv) records all 495 assignments with GUIDs, mesh local IDs and hashes. [SOURCE_TEXTURE_AUDIT.csv](SOURCE_TEXTURE_AUDIT.csv) classifies all twenty starting candidates and two additional active bridge maps; six unused candidates were retained without redundant Snow artwork. Actual title-menu inspection found no active environment consumers.

New materials preserve the current curved shaders, channels, queue, keywords, GI flags and instancing settings. Only new Snow road tints use 1.25 and new pavement uses 1.10; other tints match their originals. New textures retain source authoring dimensions (1024 or 512), runtime dimensions, sRGB, filtering, wrapping, mips, compression and platform settings. Eight new variants disable unnecessary Read/Write; originals remain unchanged. No extra snow pass, mesh, light, particles, post effect or runtime theme scanner was added.

The fresh baseline was `{git_before['base']}` on `main`, including 104 owner-enabled instancing states among 164 native material objects and the owner's dirty scene. All 1,889 original input files were compared with the durable backup: only the 21 authorized prefab assignment assets differ. Original textures, material files/metas, FBXs/metas, scene files/metas, code, Packages and ProjectSettings are preserved. Native comparison of 50,572 non-material properties across all 24 mapped prefabs passed. The owner's unsaved scene's native before/after safety copies are byte-identical; all 29 raw save values/types and the Unity cache were restored.

All five routes passed actual start, lane, jump, slide, pause/resume, pickup, recycling, native restart and scene reload checks. There were 6–7 recycling events per route with no original environment assignments or Snow material instances. Natural collisions during the input driver were followed by real revive-button checks in NoEnemy and Variant2. An early shield fixture mistakenly awaited hoverboard state, and one restart pulse preceded the native Ready gate; corrected tests and actual reruns passed. These were test-driver corrections, not game changes.

Matched 720x1280, 1080x2400 and bridge-approach captures have identical before/after draw, SetPass, triangle, vertex and referenced texture-resource counts. Native restore/control images are pixel-identical. These are Editor observations; no phone performance, thermal or release-memory result is claimed. See [PERFORMANCE_SANITY.csv](PERFORMANCE_SANITY.csv).

One historical TimeManager manager-load error was recorded before Play during audit/preparation; it has no stack trace identifying the exact internal call. No later gameplay errors were recorded and the final native Console has zero errors. Unity also re-encoded TimeManager to binary during final scene-copy work while keeping all time values unchanged; guarded recovery through Unity FileUtil restored the exact original bytes without changing Mixed serialization mode. Both facts are documented in [TEST_RESULTS.md](TEST_RESULTS.md).

Retained differences from the concept: existing route-specific skies/light colors and hard shadows, flat source snow-edge silhouettes, and existing monster/witch/gravestone obstacle art. The road's diagonal bright/dark bands were proven to be the existing hard shadows, not UV seams; the temporary diagnostic toggle was restored. No snow overhang volume was added. There is no unresolved core artwork, UV, restore or runtime blocker. Android/device performance and full level-completion/endurance suites were not tested in this art-only pass.

The owner's 104 unrelated original-material edits remain local and unstaged. Measurements therefore describe that fresh local baseline; a fresh remote-only checkout does not contain those unrelated owner edits. The new Snow material instancing flags themselves are delivered. [BACKUP_AND_RESTORE.md](BACKUP_AND_RESTORE.md), [VISUAL_COMPARISON.md](VISUAL_COMPARISON.md), [VISUAL_ACCEPTANCE.csv](VISUAL_ACCEPTANCE.csv) and [TEST_RESULTS.md](TEST_RESULTS.md) contain the review evidence.
''')

md('BACKUP_AND_RESTORE.md','''# Backup and restoration

Durable private recovery directory: `D:/Projects/SantaEndless_Backups/BeforeSnow_20261212_1725`.

`Project_Before_Snow.zip` contains 1,889 fresh Assets/Packages/ProjectSettings files. SHA-256: `a4b5fd0530cc69b9bf70baedbcb8c80c4d113dcd10f9c31de4631ab17d8d311d`. ZIP CRC and every archived file hash were checked when created. `Project_Inputs_Before.json` records every original file hash. The directory also contains the native safe copy `Scene_0.unity` of the dirty user scene, fresh UserSettings, original material state, and private typed/raw preference snapshots. None of the private backup or preference contents is committed.

In a stopped Editor, use **Tools > Santa Endless Runner > Environment Theme > Restore Original**. To return to the delivered environment, use **Apply Snow** from the same menu. These operations modify recorded shared prefab slots through Unity APIs and save no gameplay scenes. Original materials/textures remain in their established locations and retain their GUIDs/bytes.

The registry is `Assets/Art/Themes/SantaSnow/Editor/SantaSnowAssignments.json`. It identifies prefab GUID, relative renderer hierarchy/index, renderer component, material slot, original/Snow material GUID and mesh GUID/local ID. Every assignment is preflighted before any write. A later unrelated material, hierarchy or mesh change blocks the operation and reports a conflict. Do not bypass that guard to overwrite later owner work.

Actual tests: all 495 slots restored to original and verified, Snow reapplied and verified, then repeated Apply changed zero slots and created zero materials. Material count stayed 17. The registered menu items themselves all executed successfully. A deliberate foreign material in one task-owned Fence slot caused Apply to refuse without changing any prefab bytes; the fixture was restored. Evidence: `Evidence/RESTORE_REAPPLY_TEST.json`, `MENU_OPERATIONS.json`, `FUTURE_EDIT_GUARD_TEST.json` and the pixel-identical native Original/Restored capture pairs.

For full disaster recovery, extract the archive to a separate empty recovery project directory rather than overwriting later work. Open it with the recorded Unity version, retaining all original metas. The native `Scene_0.unity` safety copy contains the additional unsaved scene state and can be imported/opened as a recovery scene. The final `Scene_After_Snow_Safe_Copy.unity` is byte-identical to that original safe copy. Restore private saves only deliberately from the private recovery directory; they contain real user progress.

The final Editor was stopped/unpaused, the original dirty scene retained, two owned capture sizes removed, original input/GameView/Profiler/audio settings restored, and 13 fresh UserSettings files restored. All 29 raw preference values, types and bytes match; native typed cache readback also matched all 29. The original absence of the three GDKEdition auto-generated SDK files was preserved. No Git reset or old-task temporary snapshot was used.
''')

md('TEST_RESULTS.md',f'''# Editor test results — 2026-12-12

Connected project: `D:/Projects/SheruKiAseiTesi`; Unity 6000.6.12f1, PID 7572, Built-in/Gamma, Radeon RX 570 / Direct3D11, Android import target, Fantastic quality, shadow distance 60 / four cascades. Original material instancing edits were retained. No APK or device run was made.

Each route passed fresh-state/start, actual configured keyboard lane/jump/slide input, actual pause/resume buttons with distance held, a native shield pickup, multiple recycled chunks, native restart and scene reload. Final texture presentation rechecks ran for 420–421 advancing frames / 7.00–7.02 game seconds per route without controlled shielding. Final instantiated environment materials referenced Snow only.

| Route | Recycle events | Advancing smoke-test frames | Game seconds through recycling | Unchanged native goal | Required checks |
|---|---:|---:|---:|---:|---|
{route_table}

Variant2 and Variant3 were tested separately with their unchanged seeded production targets 1116 and 1716. This was a short art smoke test, not a claim that those full goals or the prior animation/endurance suite were rerun. NoEnemy and Variant2 had natural input-driver collisions; their real revive buttons restored play, with actual source speed remaining 7. The diagnostic life budget was temporary and all original progress was restored afterward.

The initial shield fixture waited for IsHoverboard although the configured shield sets IsImmortality; it timed out on five routes despite the actual pickup succeeding. The corrected predicate was verified in the rerun. One infinity restart key pulse arrived before the native StopPlayer Ready gate set by WaitStart/UpdateAction. Waiting for that actual gate resolved the test race; two real infinity restarts and a reload then passed. No game code, timing, speed, score or counters were changed to hide a test result. Raw first attempts remain in `SHORT_EDITOR_CHECKS_Initial_Fixture_Probe.json` and `SHORT_EDITOR_CHECKS_AllRoutes_Run.json`; the definitive missing-check rerun is `INFINITY_RESTART_RECHECK.json`.

Restoration checks passed: 495 slots original → Snow → repeated Snow; zero duplicate materials; deliberate later-edit conflict refused before any prefab write. All 24 mapped prefabs passed 50,572 non-material serialized-property comparisons with the fresh archive. Their scene/object references were normalized; only material arrays and prefab linkage metadata were excluded. Original geometry, component fields, colliders, layers and configuration remained equal.

Every original file was checked against the fresh durable archive. Only 21 authorized prefab assignment files differ. All original materials/metas, textures/metas, FBXs/metas, scenes/metas, code, Packages and ProjectSettings match. All 164 original native material states retain their flags; exactly 104 remain instanced. The dirty user-scene safety copies are byte-identical. Twenty-nine raw save values/types/bytes and Unity's typed cache match; original diagnostics and 13 UserSettings files were restored.

Console: original history cursor 438 / session `56a414cfddeb4046863c30322ce31981` was retained; the Console was not manually cleared. One new historical error, seq 439 at 12:24:02 UTC, reads `Multiple managers are loaded of type: TimeManager`. It was recorded during pre-play audit/preparation, before the first Play command at {first_play}; no stack trace proves the exact internal caller. No errors were recorded after the first Play command. Final native Console error count is 0, compilationFailed/compiling are false. Do not interpret the historical total of 9 as nine new game errors, or claim that the task produced zero historical errors. See `Evidence/CONSOLE_CLASSIFICATION.json`.

Unity's final scene-copy operation also re-encoded TimeManager from its starting YAML bytes to binary under the unchanged Mixed serialization mode. Native fixed timestep, maximum timestep, time scale and particle timestep still matched. `RestoreTimeSerialization.cs` guarded those values and the recovery hash, then used Unity FileUtil to restore the complete fresh original file. Final source integrity is clean apart from the intended assignments. This recovery changed no game settings.

Native 720x1280 and 1080x2400 before/after pairs, actual roof/facade/road/fence close-ups, original restore controls and all five final-route captures are under `Evidence/Screenshots`. No image evidence was AI-repainted or color-corrected. Detail views used temporary existing-camera poses and disabled canvases only for inspection, restoring both afterward. Ordinary gameplay captures use the existing production camera and HUD.

Limitations: retained route-specific colored lighting/skies, hard-shadow bands and original flat snow-edge silhouettes; existing actual obstacle art remains. No core texture, UV, restore or runtime blocker remains. Phone frame rate, thermal behavior, APK residency and full goal completion remain unverified.
''')

md('VISUAL_COMPARISON.md','''# Approved reference and actual Unity output

The owner-approved image is the design reference, not an after screenshot. All other linked PNGs below came from native Unity GameView rendering with consistent capture code and no image repainting, filtering or color correction. The exact reference SHA-256 is recorded in the implementation report.

| Approved concept | Original native frame | Snow native frame |
|---|---|---|
| ![Approved](Evidence/Approved_Snow_Gameplay.png) | ![Original](Evidence/Screenshots/Matched720_Opening_Original.png) | ![Snow](Evidence/Screenshots/Matched720_Opening_Snow.png) |

The two native frames share resolution, paused game frame/time, camera matrix/pose, lights and quality. Original control and original restored images are pixel-identical, including at 1080x2400. Their native render/resource counts also match. See `Evidence/PIXEL_RESTORE_COMPARISON.json` and `PERFORMANCE_SANITY.csv`.

| Native view | Before | After |
|---|---|---|
| 1080x2400 gameplay | [Original](Evidence/Screenshots/Matched1080_Opening_Original.png) | [Snow](Evidence/Screenshots/Matched1080_Opening_Snow.png) |
| Bridge approach, gameplay camera | [Original](Evidence/Screenshots/Matched720_Bridge_Approach_Original.png) | [Snow](Evidence/Screenshots/Matched720_Bridge_Approach_Snow.png) |
| Roofs, ridges, facades and warm windows | [Original](Evidence/Screenshots/Detail_Roof_Facade_Original.png) | [Snow](Evidence/Screenshots/Detail_Roof_Facade_Snow.png) |
| Fence/post snow caps and rail edges | [Original](Evidence/Screenshots/Detail_Actual_Fence_Posts_Original.png) | [Snow](Evidence/Screenshots/Detail_Actual_Fence_Posts_Snow.png) |
| Near-road stone detail and curbs | [Original](Evidence/Screenshots/Detail_Near_Road_Original.png) | [Snow](Evidence/Screenshots/Detail_Near_Road_Snow.png) |
| Additional facade/ledge angle | [Original](Evidence/Screenshots/Detail_Fence_Ledge_Original.png) | [Snow](Evidence/Screenshots/Detail_Fence_Ledge_Snow.png) |

Detail camera poses/canvas toggles are inspection fixtures, not a delivered camera/UI change. The dedicated fence pair contains the final measured-UV snow-cap bake. Roof/road/bridge pairs were recaptured with the final delivered texture files.

| Final ordinary route, no controlled shield pickup | Actual 720x1280 view |
|---|---|
| Infinity runner | [Snow](Evidence/Screenshots/Final_Snow_GameSceneinfintyRunner.png) |
| NoEnemy | [Snow](Evidence/Screenshots/Final_Snow_GameSceneNoEnemy.png) |
| Variant1 | [Snow](Evidence/Screenshots/Final_Snow_GamePlayCurvedVariant1.png) |
| Variant2 | [Snow](Evidence/Screenshots/Final_Snow_GamePlayCurvedVariant2.png) |
| Variant3 | [Snow](Evidence/Screenshots/Final_Snow_GamePlayCurvedVariant3.png) |

Visible roofs/ledges now have white/pale-blue snow, existing walls remain detailed lighter materials, windows remain warm, road stone/worn detail remains readable, and fence tops retain wood contrast beneath their frost. The original mesh silhouettes, lanes, curb proportions, curved rendering and actual obstacles remain.

The concept's illustrated overhang thickness is absent because no geometry was added. Existing route-specific sky/light colors remain, so NoEnemy dusk is more blue/purple and Variant3 retains its cyan sky. The production chaser presentation and HUD remain as established, rather than copying illustrated character/HUD changes from the concept. These are retained constraints, not hidden model or pipeline changes.

The road's sharp bright/dark bands come from existing hard shadows. A temporary receiveShadows-off diagnostic removed them using the same texture; all flags were restored. `Diagnostic_Road_ReceiveShadows_Off.png` is labeled diagnostic and is not the delivered after appearance. No lighting/shadow adjustment was retained to mimic the concept.

Source UV overlays, the measured fence coverage mask, protected monster/spider/owl pixel comparisons and original-alpha checks are available in `Evidence/UVLayouts` and `ALPHA_DIMENSION_AND_PROTECTED_PIXEL_CHECKS.json`. No added footprints, new road markings, opaque screenshot background or global white-filter substitute was used.
''')

prompt_rows=[]
for r in read(DOC/'Tools/GeneratedMaps.json'):
    raw=pathlib.Path('C:/Users/Free Soul/.codex/generated_images/01a23fd6-f788-7ec2-9d50-70e96fb54142')/r['generated']
    prompt_rows.append(dict(source=r['source'],generatedFile=r['generated'],generatedSha256=sha(raw),output=tex_by_path[r['source']]['output'],outputSha256=sha(ROOT/tex_by_path[r['source']]['output']),references=['unaltered source preview','approved winter gameplay palette','actual source UV wire diagnostic'],family=r['family']))
write(E/'ART_PROVENANCE.json',prompt_rows)
md('ART_AUTHORING.md','''# Artwork and prompt set

Sixteen source-specific raster edits used the built-in image-generation tool, one result per required map; no alternate provider, API-key workflow or paid asset/tool installation was used. Final texture paths and generated-result hashes are in `Evidence/ART_PROVENANCE.json` and `ORIGINAL_TO_SNOW.csv`. Generated results were 1254-square; native Texture2D resampling normalized them to each original 1024- or 512-square authoring layout before import. Source UVs were never rescaled/repacked.

The prompt set used three explicitly separated roles: first image = exact source atlas/layout invariant; second = the approved winter palette/coverage reference only; third = the same atlas's measured UV diagnostic, with colored wires forbidden in output. Common constraints: deliver a clean opaque material-ready square albedo; preserve every island, region boundary, orientation, padding footprint, window/door position and original scale; never output a game scene or new architecture; white snow F2F6FA, packed snow D2E1EC, cool creases 8BA6BF, cream E6DED1, muted evergreen 34584D and warm amber FFC86A. No global white wash, normal/roughness claims, new windows, labels, geometry, giant footprints or arbitrary road markings.

Per-family instructions were the source-specific B001 wall/window/ledge edits, C1 snowy roof/facade edits, snowy original cobblestone/curb sections, original worn-road/edge continuity, original fence post/rail islands and exposed bridge/tunnel surfaces in `Inputs/TEXTURE_CREATION_SPEC.md`. The four active B001 window-pattern variants and all three C1 layouts were edited separately. Both additional bridge road maps were audited on active native pool consumers before generation. All six B001 source images were inspected; the unused base and -6 maps were not generated.

Native source-aware corrections after generation: copy original alpha for every texel; preserve the bridge monster atlas and padding at x476..1023 inclusive, the tunnel spider region x282..376/y50..136 and owl region x917..1023/y522..660; replace the flat pumpkin mural region with generated neutral snowy stone sampled from the new tunnel wall atlas; bake generated curb frost into measured upward fence triangles and upper 10% of existing vertical faces. These are texture packing/UV-authoring repairs, not screenshot compositing or model UV changes. `CreateSnowAssets.cs`, `FinalAssetChecks.cs`, `BakeFenceSnow.cs` and their native results document the operations.

The new assets use only the albedo channels required by the current curved shaders. Runtime dimensions/formats match the originals, and all source platform settings are copied. Eight new variants disable Read/Write; no memory saving is claimed from that flag because measured Editor sizes remained equal. Original texture/material bytes and settings are preserved for restoration.
''')

with (DOC/'Inputs/ACCEPTANCE_CHECKLIST.csv').open(encoding='utf-8-sig',newline='') as f:accept=list(csv.DictReader(f))
evidence={
'REF01':('Evidence/Approved_Snow_Gameplay.png','Exact image opened; manifest hash verified.'),
'BASE01':('Evidence/STARTING_STATE.json','Fresh HEAD/dirty scene/current settings/material flags; Console baseline cursor 438.'),
'BACK01':('BACKUP_AND_RESTORE.md','Durable archive CRC and 1,889 hashes verified; native dirty-scene copy retained.'),
'BACK02':('SOURCE_INTEGRITY.json','Original immutable inputs match fresh local bytes; only 21 intended prefab assignment files differ.'),
'MAP01':('SOURCE_TEXTURE_AUDIT.csv','20 starter candidates plus two active bridge maps; six unused candidates classified.'),
'MAP02':('ORIGINAL_TO_SNOW.csv','16 new texture GUIDs; 17 shared material GUIDs; 495 stable slots / 24 mapped prefabs.'),
'VIS01':('Evidence/Screenshots/Detail_Roof_Facade_Snow.png','White snowy roof islands and exposed ledges on existing geometry.'),
'VIS02':('Evidence/Screenshots/Detail_Roof_Facade_Snow.png','Lighter cream/slate facades retain wood/stone/shading.'),
'VIS03':('Evidence/Screenshots/Detail_Roof_Facade_Snow.png','Warm original window positions remain.'),
'VIS04':('Evidence/Screenshots/Detail_Near_Road_Snow.png','Packed-snow road retains original stone pattern; hard-shadow bands retained/proven separately.'),
'VIS05':('Evidence/PREFAB_NON_MATERIAL_COMPARISON.json','Curbs/road separated; non-material properties and original FBX geometry intact.'),
'VIS06':('Evidence/Screenshots/Detail_Actual_Fence_Posts_Snow.png','Final measured-UV fence snow caps/rail edges; wood contrast retained.'),
'VIS07':('Evidence/Screenshots/Matched720_Bridge_Approach_Snow.png','Existing bridge/tunnel architecture winterized; protected monster regions retained.'),
'VIS08':('Evidence/FINAL_ROUTE_VIEWS.json','Existing route-specific cool skies and colored lighting retained; no new effects.'),
'UV01':('Evidence/ALPHA_DIMENSION_AND_PROTECTED_PIXEL_CHECKS.json','Native on-mesh views plus exact original alpha/dimension and protected RGBA checks.'),
'UV02':('Evidence/SHORT_EDITOR_CHECKS_AllRoutes_Run.json','6–7 recycle events per route; near/far native views inspected. Sharp road bands identified as preserved shadows.'),
'SCOPE01':('SOURCE_INTEGRITY.json','Rig/mesh/clips/code/camera/HUD/scene files unchanged; user dirty-scene snapshot byte-identical.'),
'SCOPE02':('Evidence/ALPHA_DIMENSION_AND_PROTECTED_PIXEL_CHECKS.json','Actual obstacle geometry intact; bridge monster and spider/owl pixel regions retained.'),
'SCOPE03':('Evidence/PREFAB_NON_MATERIAL_COMPARISON.json','No added snow geometry/pass/lights/particles/packages or pipeline/settings changes.'),
'ROUTE01':('Evidence/Screenshots/Final_Snow_GameSceneinfintyRunner.png','6 recycle events; restart twice and reload passed after native Ready-gate test correction.'),
'ROUTE02':('Evidence/Screenshots/Final_Snow_GameSceneNoEnemy.png','6 recycle events; restart/reload and actual native revive passed.'),
'ROUTE03':('Evidence/Screenshots/Final_Snow_GamePlayCurvedVariant1.png','7 recycle events; restart/reload passed.'),
'ROUTE04':('Evidence/Screenshots/Final_Snow_GamePlayCurvedVariant2.png','6 recycle events; native goal 1116 preserved; restart/reload/revive checked.'),
'ROUTE05':('Evidence/Screenshots/Final_Snow_GamePlayCurvedVariant3.png','7 recycle events; native goal 1716 preserved; restart/reload checked.'),
'REST01':('Evidence/RESTORE_REAPPLY_TEST.json','All 495 original slots verified; registered menu execution and foreign-material conflict guard passed.'),
'REST02':('Evidence/RESTORE_REAPPLY_TEST.json','Snow reapply verified; repeat changed 0 slots and saved 0 prefabs; 17 materials remained.'),
'RUN01':('TEST_RESULTS.md','All required checks genuinely run; test-driver corrections and natural failures/revives disclosed.'),
'PERF01':('PERFORMANCE_SANITY.csv','Matched native render/resource counters have zero deltas; source geometry preserved.'),
'PERF02':('Evidence/NATIVE_ASSET_VALIDATION.json','All original 164 native states and 104 instancing flags retained; new curved material flags match.'),
'PERF03':('Evidence/NATIVE_ASSET_VALIDATION.json','Original/runtime dimensions and platform imports match; intentional new Read/Write reductions recorded. Editor cache is not phone RAM.'),
'EVID01':('Evidence/PIXEL_RESTORE_COMPARISON.json','Actual 720x1280 and 1080x2400 native captures; restore/control pixels identical.'),
'EVID02':('VISUAL_COMPARISON.md','Approved image and actual captures compared; existing light/sky/shadow/silhouette differences explicit.'),
'END01':('Evidence/FINAL_EDITOR_STATE.json','Stopped/unpaused; original dirty scene byte-identical, progress/settings restored; historical pre-play diagnostic disclosed, no subsequent runtime errors.'),
'GIT01':('Evidence/DELIVERY_VERIFICATION.json','Only intended assets/metas/assignment prefabs/reports staged; owner original-material and local state edits excluded.'),
'GIT02':('Evidence/DELIVERY_VERIFICATION.json','Actual implementation commit pushed and remote branch SHA verified; final documentation revision returned after its push.'),
'GATE01':('IMPLEMENTATION_REPORT.md','No core artwork/UV/restore/runtime blocker. Phone/full-goal/device results not claimed; historical Editor diagnostic disclosed.')}
for r in accept:
    r['implementationStatus']='PASS'
    r['actualEvidencePath'],r['notes']=evidence[r['id']]
    if r['id'] in {'GIT01','GIT02','GATE01'} and not delivery:
        r['implementationStatus']='BLOCKED';r['notes']='Editor implementation verified; packaging/actual Git push verification still pending. This is not a claim of completed delivery.';r['actualEvidencePath']='IMPLEMENTATION_REPORT.md'
table(DOC/'VISUAL_ACCEPTANCE.csv',accept)

summary=dict(status=status,base=git_before['base'],newTextures=16,newSharedMaterials=17,mappedPrefabs=len({a['prefabGuid'] for a in registry['assignments']}),mappedSlots=len(registry['assignments']),changedOriginalAssignmentFiles=len(integrity['changedAssignmentAssets']),nonMaterialProperties=sum(p['comparedNonMaterialProperties'] for p in semantic['prefabs']),nativeOriginalMaterials=164,originalInstanced=104,sourceIntegrityPass=integrity['allImmutableInputsPreserved'],unsavedSceneByteIdentical=final['originalUnsavedSceneSnapshotByteIdentical'],rawPreferencesRestored=save['values'],historicalNewErrors=len(console['entries']),errorsAfterFirstPlay=len(classification['errorsAfterFirstPlay']),finalNativeConsoleErrors=console['groundTruth']['consoleErrors'],phonePerformanceVerified=False,androidBuildMade=False)
write(E/'REVIEW_SUMMARY.json',summary)
print(json.dumps(summary))
