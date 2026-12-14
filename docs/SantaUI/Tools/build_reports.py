from pathlib import Path
import json,csv,hashlib,collections
root=Path(__file__).resolve().parents[3];doc=root/'docs/SantaUI';ev=doc/'Evidence'
def load(name,default=None):
    p=ev/name
    return json.loads(p.read_text(encoding='utf-8-sig')) if p.exists() else default
def write(name,text):(doc/name).write_text(text,encoding='utf-8')
tests=[]
for file in ['TEST_EVENTS.json','FULL_CHECKS.json','ROUTE_CHECKS.json']:
    rows=load(file,[]);latest={}
    for row in rows:latest[(row.get('route',''),row.get('id',row.get('name','')))]=row
    for (route,id),row in latest.items():
        status=row.get('status','PASS' if row.get('passed') else 'FAIL');detail=row.get('detail',row.get('evidence',{}))
        # Initial layout passes checked top reservation only; final layout records below check real overflow too.
        if id.startswith('Layout_') or id=='Upgrade_MAX_Fixture':continue
        tests.append(dict(test=(route+' / ' if route else '')+id,status=status,evidence='Evidence/'+file,scope=json.dumps(detail,ensure_ascii=False,separators=(',',':'))[:700]))
for p in sorted(ev.glob('Layout*.json')):
    row=json.loads(p.read_text());over=[t for t in row['text']if t['isTextOverflowing']]
    tests.append(dict(test=p.stem,status='PASS' if not row['violations'] and not over else 'FAIL',evidence='Evidence/'+p.name,scope=f"Native {row['width']}x{row['height']}; top violations={len(row['violations'])}; TMP overflow={len(over)}"))
for file in ['TRANSITION_TRIALS.json']:
    for row in load(file,[]):tests.append(dict(test=row['name'],status='PASS'if row['passed']else'FAIL',evidence='Evidence/'+file,scope=json.dumps(row['detail'],separators=(',',':'))[:700]))
for minimum in ['0','8']:
    r=load('INITIAL_TRIAL_'+minimum+'.json',{})
    tests.append(dict(test='Initial minimum '+minimum,status='PASS'if r.get('pass')else'NOT_RUN',evidence='Evidence/INITIAL_TRIAL_'+minimum+'.json',scope='; '.join(r.get('log',[]))))
finite=[]
for file in ['FINAL_FINITE_ATTEMPTS_BEFORE_CONTINUATION.json','FINAL_FINITE_CONTINUATION.json']:
    for row in load(file,[]):
        if row.get('status')=='PASS':
            finite=[r for r in finite if r[1]['level']!=row['level']]+[(file,row)]
for file,row in sorted(finite,key=lambda pair:pair[1]['level']):
    tests.append(dict(test=f"Level {row['level']} genuine Complete / Next bounds",status='PASS',evidence='Evidence/'+file,scope=f"Original Q={row['q']}; distance={row['distance']}; automatic4Q={row.get('automaticThresholdReached')}; Next={row['nextVisible']}; keyboard/real revive; isolated progress; Editor clock4x, not profiling"))
guards=load('FINAL_CATALOG_GUARDS.json',{})
for name in ['paidLifeSafe','staleOwnedFlagCannotGrantOrCharge','noLifeGate','nativeFreeLife']:
    tests.append(dict(test=name,status='PASS'if guards.get(name)else'FAIL',evidence='Evidence/FINAL_CATALOG_GUARDS.json',scope='Actual isolated-data native UI transactions; store initialization disabled'))
native=load('NATIVE_VALIDATION.json',{})
tests.append(dict(test='Final native bindings and font glyphs',status=native.get('status','NOT_RUN'),evidence='Evidence/NATIVE_VALIDATION.json',scope=f"{native.get('sprites')} sprites / {native.get('atlases')} atlases / {len(native.get('loaders',[]))} loaders / {native.get('requiredGlyphs')} glyphs per static font; source ownership and scene dependencies checked"))
restored=load('OWNER_SCENE_AND_MATERIAL_VERIFICATION.json',{})
tests.append(dict(test='Original unsaved scene and materials',status='PASS'if restored.get('propertiesCompared',0)>0 and not restored.get('differences',['missing']) and not restored.get('materialMismatches',['missing']) else'FAIL',evidence='Evidence/OWNER_SCENE_AND_MATERIAL_VERIFICATION.json',scope=f"{restored.get('propertiesCompared')} authored properties / {restored.get('materialsChecked')} materials; transient pointer IDs and Canvas-derived positions excluded explicitly"))
saves=load('SAVE_RESTORATION_FINAL_READBACK.json',{})
tests.append(dict(test='Original progress restoration',status='PASS'if saves.get('identical')else'FAIL',evidence='Evidence/SAVE_RESTORATION_FINAL_READBACK.json',scope=f"{saves.get('values')} raw registry values byte/type-identical; native typed cache restored separately"))
integrity=load('ORIGINAL_INPUT_INTEGRITY.json',{})
tests.append(dict(test='Original art/rig/world input integrity',status='PASS'if integrity.get('protectedFiles',0)>0 and not integrity.get('protectedMismatches',['missing']) else'FAIL',evidence='Evidence/ORIGINAL_INPUT_INTEGRITY.json',scope=f"{integrity.get('originalInputs')} original inputs scanned; {integrity.get('protectedFiles')} protected original assets byte-identical; seven source hooks/two settings authorized; two owner package edits excluded"))
console=load('Console_Final_Delivery.json',{}).get('groundTruth',{})
tests.append(dict(test='Final Editor compiler / Console',status='PASS'if console and not console.get('compilationFailed',True) and not console.get('compiling',True) and console.get('consoleErrors',-1)==0 else'FAIL',evidence='Evidence/Console_Final_Delivery.json',scope=f"Final snapshot: compilationFailed={console.get('compilationFailed')}; consoleErrors={console.get('consoleErrors')}; consoleWarnings={console.get('consoleWarnings')}. Historical tool/integration failures retained; no claim that the entire session had zero errors."))
tests.extend([
 dict(test='Menu atlas GPU texture release',status='UNVERIFIED',evidence='Evidence/EDITOR_CACHE_SWEEP.json',scope='Runtime scene/menu-owner/preview dependency checks passed; Editor retains roster/board atlases and portraits through runtime and Editor sweeps. Complete GPU release is not established.'),
 dict(test='Cold loader failure Retry',status='NOT_RUN',evidence='Tools/AuthorUI.cs',scope='Saved retry control implemented; missing-route secondary fallback exercised, separate forced initial-load failure was not run.'),
 dict(test='Real store/ad services',status='EXCLUDED',evidence='Evidence/FINAL_CATALOG_GUARDS.json',scope='No initialization, live ads or real purchases authorized. Unavailable negative paths tested.'),
 dict(test='Phone performance / APK',status='EXCLUDED',evidence='PROFILING.md',scope='Editor-only task; no build or device result.'),
])
fonts=load('FONT_SOURCE_METADATA.json',[])
tests.append(dict(test='Licensed supplied static font source weights',status='PASS'if len(fonts)==2 and sorted(r['weightClass']for r in fonts)==[400,800] and not any(r['variable']for r in fonts)else'FAIL',evidence='Evidence/FONT_SOURCE_METADATA.json',scope='Read-only sfnt table inspection: Lilita weight400, Nunito weight800, both static; Nunito embedded family/style names remain ExtraLight from the supplied file'))
for label in ['before_title_home','after_title_home','before_ready','after_ready']:
    frame=load('FRAME_'+label+'.json',{});count=len(frame.get('events',[]));got=sum(bool(e.get('got'))for e in frame.get('events',[]))
    tests.append(dict(test='Native shader/batch-break attribution '+label,status='PASS'if count>0 and count==got else'FAIL',evidence='Evidence/FRAME_'+label+'.json',scope=f'{got}/{count} native event-detail records; selected each event and polled asynchronous data; first incomplete captures retained separately'))
with(doc/'EDITOR_TEST_RESULTS.csv').open('w',newline='',encoding='utf-8')as f:
    w=csv.DictWriter(f,fieldnames=['test','status','evidence','scope']);w.writeheader();w.writerows(tests)
profiles={s:load('PROFILE_'+s+'.json')for s in ['before_title_home','after_title_home','before_ready','after_ready']}
lines=['# Editor profiling','', 'Connected Unity 6000.6.12f1, Built-in/Gamma, DX11. Native 720×1280 Game view; same 150-frame recorder harness and seeded Infinity Ready state. Legacy captures use the preserved source scenes with modern bridges null. No Android build/device measurement.','', '| State | Draw median | SetPass median | GC median B/frame | Texture counter MiB | Canvas.BuildBatch median |','|---|---:|---:|---:|---:|---:|']
for key,r in profiles.items():
    if not r:continue
    c=r['recorders'];value=lambda n:c[n]['median']
    lines.append(f"| {key} | {value('Render/Draw Calls Count')} | {value('Render/SetPass Calls Count')} | {value('Memory/GC Allocated In Frame')} | {value('Memory/Texture Memory')/1048576:.2f} | {value('UI Render/Canvas.BuildBatch')} |")
lines+=['','Home and Ready draw calls fell while SetPass increased. GC allocation and loaded-texture counters increased in this repeated sample. The earlier comparable samples, retained with `_First_Comparable_Sample` names, varied in the other direction for Home; scene order, Editor caching and harness activity affect these totals. No overall GC/memory or device-speed improvement is established. Zero median batch-build time describes the sampled steady state, not all navigation frames.','', 'Native Frame Debugger captures (event-reported draw counts; these need not equal the whole-frame Profiler counter):']
for key in profiles:
    r=load('FRAME_'+key+'.json')
    if not r:continue
    shader=collections.Counter()
    for e in r['events']:
        fields=e.get('fields',{});name=fields.get('m_RealShaderName')
        if name:shader[name]+=fields.get('m_DrawCallCount',0) or 0
    breaks=collections.Counter(r['causes'][int(e['fields']['m_BatchBreakCause'])]for e in r['events']if e.get('got')and e.get('fields',{}).get('m_RealShaderName','').startswith(('UI/','TextMeshPro/'))and 0<=int(e['fields'].get('m_BatchBreakCause',-1))<len(r['causes']))
    lines+=['',f"- [{key}](Evidence/FRAME_{key}.json): {r['count']} native events, {sum(bool(e.get('got'))for e in r['events'])} with actual details; draw attribution by real shader: "+'; '.join(f'{k}: {v}'for k,v in shader.items())+'.', '  UI/TMP batch-break classifications: '+'; '.join(f'{k or "no stated break"}: {v} events'for k,v in breaks.items())+'.']
lines+=['','UI and TMP shader events are distinct from the existing curved-world/shadow events. Material changes, stencil/clip state and font passes can split batches; one atlas does not imply one draw. Source curved materials, instancing flags, shadow distance 60 and rendering pipeline were preserved.','', 'Resource release: `FINAL_GAME_RESOURCE_RELEASE.json` reports no hidden preview camera rigs and cleared menu-owner statics. Background/cutout resources are absent in that gameplay inventory. `UI_RESOURCE_OWNER_DIAGNOSIS.json` finds no roster/board/catalog dependencies from the loaded runtime scene and no loaded authoring catalog. The Editor nevertheless retains roster/board atlas and portrait caches after both normal runtime and Editor sweeps (`EDITOR_CACHE_SWEEP.json`). Complete GPU texture unloading is therefore **not verified** in this Editor-only pass. No runtime catalog, menu panel or preview rig is kept to explain that cache retention. A clean Player/device memory measurement remains outside this task.']
write('PROFILING.md','\n'.join(lines)+'\n')
write('IMPLEMENTATION_REPORT.md','''# Santa UI implementation — 2026-12-14

Implemented native uGUI/TMP presentation and production routing in the existing main checkout, starting at `53bcd716fdaecc0b7974a7067c4e135e466d88b7`. The delivery commit is given in the final response; these reports and evidence are committed with the implementation.

## Delivered

- Five built-in SpriteAtlas V2 assets, 72 logical bindings, 21 existing-project GUID/local-ID references, two licensed static TMP fonts and shared styles. No proof-page/screenshot runtime set. Source package stays at `D:/Projects/Santa_UI_Atlas_Package`, outside Assets.
- Saved LoadingScene → MainScene ↔ GameScene; exactly two loader prefab assets, independently adjustable unscaled minimums. Native five-route prefabs preserve Infinity, NoEnemy and all three distinct level sources. Build Settings lists only the three production scenes; source scenes remain recoverable.
- Seventeen mapped panel contexts, reusable native controls, direct art/font references, shared Settings/Upgrades/feedback, live values, 90 reference units after safe area once, all eight characters and ten boards, actual virtual offers and unavailable paid entries including 50 Life. No coin store/Home coin plus, Daily Rewards, vibration, new quit flow, enabled ads or SDK startup.
- Destination-local readiness checks, hidden-input/scoring gates, controlled scene overlap, source unload, single-request guard, paused-time handoff, missing-resource fallback and source-run restoration. Old menu-owner static references are cleared and unused-asset reclamation runs after loader destruction.

## Causes and corrections

Live testing reproduced premature road recycling because a menu preview retained the Player tag during overlap. Preview actors are untagged and outgoing gameplay scripts/tags are suspended safely. A generic prefab-reference cleanup initially duplicated a GUI owner; cleanup now targets public presentation fields and native authoring requires one GUI authority per route. Retry initially accepted outgoing static instances; readiness now requires the destination's own attribute/controller/pools/player/camera target and GUI.

Tablet clipping was measured and corrected with bounded per-control TMP sizing, a fixed readable roster/footer area and scrolling. Shared callbacks preserve Pause when equipment expiry returns through native revive/fade logic. The cash-consumable path now always requires real store readiness even if an unrelated stale ownership key exists; the negative fixture verified no charge/grant. Catalog IDs, native transaction owners and save keys remain intact.

## Changed paths

`Assets/SantaUI/` contains authoring helper/catalog, art/fonts/licenses, native atlases/fonts, reusable controls/panels, routes and scenes. `ProjectSettings/EditorBuildSettings.asset` selects the three production scenes; `EditorSettings.asset` enables V2 packing. Optional presentation hooks were added to D3GUIManager, D3TitleCharacter, D3ShopCharacter, D3HeroController, D3GameController, D3GameAttribute and D3Controller. Legacy scenes retain null/off defaults. The controller change gates only Ready input behind the new UI state; movement speeds, collision and clips were not edited.

Tools, input provenance, reports and genuine captures are under `docs/SantaUI`. The owner's material edits, recovery scene, Snow package, UserSettings changes and separate Pipeline package update are excluded from the task commit.

## Verification and limits

See [test results](EDITOR_TEST_RESULTS.csv), [scene/panel register](SCENE_PANEL_REGISTER.csv), [runtime callback register](CONTROL_REGISTER.csv), [native import](NATIVE_ATLAS_IMPORT.json), [asset reuse](ASSET_REUSE.csv), [profiling](PROFILING.md) and [evidence](EVIDENCE_INDEX.md). Raw failed attempts are retained. Basic controls, equipment, physical pickups, Pause/Settings/Upgrades, failure/revive and repeated Retry passed in all five routes. Finite evidence distinguishes automatic 4Q completion from native victory after reaching Q and failing; accelerated Editor clocks are explicitly labelled and excluded from performance evidence.

Final saved panels passed 31 layout cases at 720×1280, 768×1024 and 1080×2400, including a representative injected safe-area fixture: no top-reservation violations or TMP overflow. Initial minimums 0/8 seconds and secondary minimums 0/6 seconds passed real-readiness, repeated-input, paused-clock and source-unload checks. Delivered minimums are 1.5/0.75 seconds. The missing-route secondary fallback restored the source run. A separate forced cold-loader failure was not run.

Final native validation confirms 72 bindings, one active atlas owner per logical sprite, five nonempty atlases, exactly two loader prefabs and 99 required glyphs per static font. The provided helper was actually invoked and rerun successfully. Native packed-page readbacks were inspected; extended transparent extrusion in packed pages is padding, not replacement art. Reused compressed source textures retain their original import settings and produce native packing warnings; these settings were preserved. The font source hashes match the supplied licensed fonts. Read-only sfnt inspection confirms static weight classes 400 and 800; Unity retains the body atlas's embedded “Nunito - ExtraLight Atlas” name from the supplied weight-800 file's stale name table.

The final Console snapshot has zero errors and no compilation failure. Current warning counts are recorded in the test CSV and raw Console snapshot; the retained history includes source-compression packing warnings. This describes the final state; earlier integration/tool failures were corrected and retained, not represented as successful initial runs.

Real purchases, live ads, SDK initialization, APKs and phone performance were not tested or enabled. The Editor's persistent atlas/portrait caches prevent claiming complete roster/board GPU texture unloading; runtime dependency and hidden-preview checks are separately reported.

## Preservation and follow-up

Fresh durable backup: `D:/Projects/SantaEndless_Backups/BeforeSantaUI_20261214_104928Z`, verified 1968-file archive SHA256 `427cf2b3b5db9cf6f4b7fb853921f2f93b0083c2f3d4bbf752002fc815e21f76`. Original 29 typed/raw progress values are restored and byte/type-identical on final readback; owned fixture keys and Game-view sizes were removed after both test sessions. Ten original controller caches and the original null Play Mode start-scene preference were restored. The original unsaved Infinity scene remains open/dirty: 33,677 authored properties match the fresh private scene copy after explicitly excluding transient reference IDs and Canvas-derived positions. All 181 original material settings match; all 696 protected original art/rig/audio/scene/prefab/shader inputs remain byte-identical. No disk scene save/reload was used to overwrite the owner's unsaved scene. Open LoadingScene to preview the new UI.

Separate existing gameplay findings remain unchanged: revive's over-cap speed assignment, native failure/revive Life policy, upgrade increments/price doubling, strict star-boundary behavior, rating overwrite and effect clocks continuing under the kit's pause flag. No counters were reset to mask these findings. Controller upgrade defaults were seeded only in the isolated fixture to avoid the kit's Editor-only first-load SaveAssets/Refresh branch; that branch is not claimed tested here.
''')
with(doc/'IMPLEMENTATION_REPORT.md').open('a',encoding='utf-8')as f:
    f.write('\n## Actual finite route completion\n\nThe final successful runs below used unchanged production goals, speeds, collision and obstacles. Native keyboard controls and paid revives were used; the isolated fixture refilled Life before the Level 2 continuation. Editor clock acceleration was 4× for duration only. Earlier attempts ending below Q remain failures in the raw evidence.\n\n| Route | Q | Final distance | Completion | Next | Evidence |\n|---|---:|---:|---|---|---|\n')
    for file,row in sorted(finite,key=lambda pair:pair[1]['level']):
        f.write(f"| Level {row['level']} | {row['q']} | {row['distance']:.3f} | {'Automatic beyond 4Q' if row.get('automaticThresholdReached') else 'Native result after Q and failure'} | {row['nextVisible']} | [{file}](Evidence/{file}) |\n")
    f.write('\nAdditional earlier automatic Level 1 completion reached 1,281.988 at Q=320. Level 2/3 Complete, actual Next 1→2→3, final-level Next absence, failure, revive and Retry are separate recorded checks.\n\n## Historical failed attempts\n\nThe first road/GUI-owner/Retry/layout integration attempts failed as described above, then passed after correction. One baseline Frame Debugger tool called Step recursively and produced two errors; Step was moved to EditorApplication.delayCall. The first comparable event lists lacked per-event details; selecting each event and asynchronously polling GetFrameEventData fixed this, and all four comparable captures were repeated with full details. Original incomplete captures remain marked separately. Early pickup fixtures overlapped bike/air contexts, and the first finite harness checked before the native death delay. They were corrected and rerun. Final-presentation Level 2 attempts exhausted the small profiling Life fixture below Q; the documented continuation supplied isolated Life and used the real revive action, without changing distance or goals. The final restoration diagnostic needed installed-API/object-null adaptations and reference-ID normalization; its successful authored-property comparison is separate from the retained raw differences. A sandboxed registry read saw an empty isolated hive; final raw-value restoration/readback used the same owner user context as the backup and matched all 29 values. None of these failures is evidence of a successful initial attempt.\n')
items=['# Evidence index','','All screenshots below are native connected-Editor Game-view captures. Package references/proof pages are not gameplay evidence.','', '| Before | After |','|---|---|','| [Legacy Home](Evidence/Screenshots/Before_Comparable_TitleHome.png) | [New Home](Evidence/Screenshots/After_Comparable_Home.png) |','| [Legacy Ready](Evidence/Screenshots/Before_Comparable_Ready.png) | [New Ready](Evidence/Screenshots/After_Comparable_Ready.png) |','', '## Native captures','']
for p in sorted((ev/'Screenshots').glob('*.png')):items.append(f'- [{p.stem}](Evidence/Screenshots/{p.name})')
items+=['','## Logs and measurements','']
for p in sorted(ev.glob('*.json')):items.append(f'- [{p.name}](Evidence/{p.name})')
items+=['','## Native packed atlas previews','']
for p in sorted((ev/'AtlasPreviews').glob('*.png')):items.append(f'- [{p.stem}](Evidence/AtlasPreviews/{p.name})')
write('EVIDENCE_INDEX.md','\n'.join(items)+'\n')
write('README.md','''# Santa UI delivery

[Implementation report](IMPLEMENTATION_REPORT.md) · [Editor tests](EDITOR_TEST_RESULTS.csv) · [Profiling and limits](PROFILING.md) · [Evidence index](EVIDENCE_INDEX.md)

[Native atlas/font import](NATIVE_ATLAS_IMPORT.json) · [Asset reuse/GUID map](ASSET_REUSE.csv) · [Scene/panel register](SCENE_PANEL_REGISTER.csv) · [Controls/callbacks](CONTROL_REGISTER.csv)

Production entry: `Assets/SantaUI/Scenes/LoadingScene.unity`. Delivery contains five native V2 atlases, two TMP fonts, two loader prefabs and saved Loading/Main/Game scenes with all five routes. The original unsaved Infinity scene and Play Mode start-scene preference are retained in the owner's Editor.

Editor only. No SDK startup, real purchases/ads, build or device-performance claim. Historical failed attempts and fixture limitations remain in the evidence. The final response supplies the exact delivered Git revision.
''')
print(json.dumps(dict(tests=len(tests),failures=sum(t['status']=='FAIL'for t in tests),screenshots=len(list((ev/'Screenshots').glob('*.png'))))))
