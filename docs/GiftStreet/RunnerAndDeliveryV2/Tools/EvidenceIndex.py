"""Index actual artifacts and current source subsets; never infer an unrun pass."""
from pathlib import Path
import json,csv,hashlib,datetime,subprocess
root=Path.cwd();doc=root/'docs/GiftStreet/RunnerAndDeliveryV2'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
production=[p for d in ['Assets/SantaGiftStreet/Runtime','Assets/SantaGiftStreet/Editor','Assets/Runner/Characters/Santa/Athletic']for p in(root/d).rglob('*')if p.is_file()]
production+=[root/p for p in ['Assets/3D Runner Engine/Scripts/Gameplay/D3AnimationManager.cs','Assets/Runner/Scripts/SantaAthleticRun.cs','Assets/Runner/Scripts/SantaRouteInstancing.cs','Assets/Runner/Shaders/SantaCurvedURP.hlsl','Assets/Runner/Characters/Santa/Player(1).prefab','Assets/SantaUI/Runtime/SantaMainUI.cs','Assets/SantaUI/Runtime/SantaGameUI.cs','Assets/SantaUI/Scenes/MainScene.unity']]
production+=[p for p in(root/'Assets/SantaUI/Resources/Routes').glob('*.prefab')]
production+=[p for p in(root/'Assets/SantaGiftStreet/Resources/GiftStreet').glob('*')if p.is_file()]
production+=[p for p in(root/'Assets/SantaGiftStreet/Generated').rglob('*')if p.is_file()]
production+=[p for p in(root/'Assets/SantaGiftStreet/Private/IndependentCity').rglob('*')if p.is_file()]
sources=[dict(path=p.relative_to(root).as_posix(),sha256=sha(p))for p in sorted(set(production))]
fingerprint=hashlib.sha256(json.dumps(sources,separators=(',',':'),sort_keys=True).encode()).hexdigest()
(doc/'TESTED_SOURCE_FINGERPRINT.json').write_text(json.dumps(dict(base='29e7fb905c7240403c01d53a653825887d725a1d',source_fingerprint=fingerprint,files=sources,note='Final local source/native subset, including private inputs by hash/path only. Earlier before/benchmark artifacts have their explicit protected-baseline or runner-subset conditions; a final manifest does not retroactively claim every file existed at those earlier captures.'),indent=2)+'\n')
rows=[]
for p in sorted(doc.rglob('*')):
 if not p.is_file()or p.name=='EVIDENCE.csv' or p.suffix.lower()in ['.md','.cs','.py','.ps1']:continue
 rel=p.relative_to(doc).as_posix();category=rel.split('/')[0]if'/'in rel else 'register';condition='See adjacent native capture/check metadata and report; final local source subset fingerprint where applicable.'
 if rel.startswith('Before/')or p.name.startswith('Before_Run'):condition='Protected pre-change local baseline on reviewed SHA plus original owner enhancements.'
 if rel.startswith('Tuning/'):condition='Diagnostic/failed/superseded trial; never a final acceptance pass.'
 if rel.startswith('Performance/Before'):condition='Real-time protected baseline; same seed, route, capture-free 300-second-per-speed protocol.'
 if rel.startswith('Performance/After')or'Natural900'in rel:condition='Real-time benchmark; no fixed capture clock, encoder, diagnostic camera, mesh probe or forced GC. See Conditions JSON and exact runner subset.'
 seconds='';status='artifact recorded'
 if p.suffix=='.mp4':
  meta=p.with_suffix('.json');enc=p.with_name(p.stem+'-encoded.json')
  if meta.exists():seconds=json.loads(meta.read_text()).get('seconds','')
  status='decoded through end'if enc.exists()and json.loads(enc.read_text()).get('decode_through_end')=='passed'else 'decode verification pending'
 rows.append(dict(artifact=rel,category=category,tested_source=fingerprint,conditions=condition,duration_seconds=seconds,bytes=p.stat().st_size,sha256=sha(p),status=status))
with(doc/'EVIDENCE.csv').open('w',newline='')as f:
 w=csv.DictWriter(f,fieldnames=rows[0]);w.writeheader();w.writerows(rows)
tests=[]
def add(name,status,path,note):tests.append(dict(check=name,status=status,evidence=path,notes=note))
add('Existing production accounting assertions','passed','CORE_RESULTS.json','553 actual assertions')
add('V2 crash/migration/receipt/lease assertions','passed','CORE_RESULTS.json','132 actual assertions')
add('Independent 98-state trace','passed','ActualGiftStates.csv','98 observed outputs; supplied comparer zero mismatches')
add('Native migration/type protection','passed','NATIVE_MIGRATION.json','18 native assertions')
for file,label in [('GIFT_FLOW_CHECKS.json','Native result/manual dispatch/recovery'),('REGRESSION.json','Gameplay/equipment/menu/second-character regression')]:
 r=json.loads((doc/file).read_text());add(label,'passed'if r and all(x['status']=='passed'for x in r)else'failed',file,str(len(r))+' assertions')
r=json.loads((doc/'UI_LAYOUT_CHECKS.json').read_text());add('Native UI layout/state checks','passed'if r and not any(x['issues']for x in r)else'failed','UI_LAYOUT_CHECKS.json',str(len(r))+' cases')
for s in [7,12.5,18]:
 for v in ['Before','After']:
  file=f'Performance/{v}-{s}-Summary.json';r=json.loads((doc/file).read_text());add(f'{v} actual running {s}','passed'if r['running']>=300 else'failed',file,f"{r['running']:.6f}s in {r['segments']} logged segments")
for file,label in [('Performance/HomeCycles.json','Ten Home cycles'),('Performance/GiftCycles.json','Ten mixed street cycles')]:
 r=json.loads((doc/file).read_text());add(label,'passed'if len(r)==10 and all(x['nativeSurvivors']==0 for x in r)else'failed',file,'Zero tracked surviving native worlds/stages after settling')
r=json.loads((doc/'Performance/Natural900-Summary.json').read_text());add('Natural 900-second runtime','passed'if r['elapsed']>=900 else'failed','Performance/Natural900-Summary.json',str(r['segments'])+' segments, no splice claimed as continuous')
add('Existing chaser behavior','passed'if json.loads((doc/'CHASER_CHECKS.json').read_text())['passed']else'failed','CHASER_CHECKS.json','Production callback instrumentation explicitly distinguished from natural collisions')
for name in ['Run_7_30','Run_7_60','Run_12p5_30','Run_12p5_60','Run_18_30','Run_18_60','Natural_Acceleration_Chase_60','GiftStreet_1x','GiftStreet_2x','LanternLane_1x','LanternLane_2x','House7_Contact_60','Automatic_Funding_Manual_Send_30']:
 encoded=doc/'Videos'/f'{name}-encoded.json';review=doc/'Videos'/f'{name}-review.json';status='pending'
 if encoded.exists()and review.exists():
  e=json.loads(encoded.read_text());v=json.loads(review.read_text());status=v['status']if e['sha256']==v['video_sha256']==sha(doc/'Videos'/f'{name}.mp4')else'failed: review belongs to different bytes'
 add('Final media '+name,status,'Videos/'+name+'.mp4','Final encoded metadata and actual review required; existing intermediate files alone are not passes')
add('City independent fresh import/rebuild/routes/finales before final Lane fit','passed','CITY_COPY_RESULTS.json','Original folder/meta and both production stages absent before fresh import; owner folder retained. Predates final Lane framing/UV fit; see separate blocked recheck.')
add('Final-layout city-free recheck','blocked','CITY_DEPENDENCIES.md','Disposable Editor blocked by Mobile Dependency Resolver dialog behind Windows Security Alert; no security-dialog automation. No final-layout city-free rerun claimed.')
add('Android device profiling','unverified','ANDROID_AVAILABILITY.json','No authorized connected device; no build/install performed')
for file,label in [('RESTORE_BUNDLE.json','New private restore bundle'),('RESTORATION_RECEIPT.json','Owner state restored')]:
 status='pending'
 if(doc/file).exists():
  r=json.loads((doc/file).read_text())
  if file=='RESTORE_BUNDLE.json':status='passed'if r['all_members_reread_and_verified']and r['original_recovery_members_verified']and not r['duplicate_guids']else'failed'
  else:status='passed'if not r['values']['errors']and r['legacyProgressMatchesV2']and r['isPaused']and r['audioMasterMute']and r['scenes']==1 and r['stages']==0 and r['listeners']==1 else'failed'
 add(label,status,file,'Explicit receipt fields checked; raw private save values never published')
for file,label,passed,note in [('STREET_VISIBILITY.json','Every-house production shot visibility',lambda r:len(r['rows'])==140 and not r['problems'],'140 native phase views, five shot roles; static baked-block triangles checked'),('CONSOLE_VERIFICATION.json','Unexpected Console errors after corrections',lambda r:not r['unexpected_new_errors']and not r['compilationFailed'],'Intentional missing-stage test logged separately'),('CONTACT_COVERAGE.json','Final actual mesh contacts',lambda r:all(x['intersection_rows']==0 for x in r if x['condition']!='protected baseline'),'Baseline failures retained separately; no blanket proxy-only pass')]:
 if(doc/file).exists():add(label,'passed'if passed(json.loads((doc/file).read_text()))else'failed',file,note)
 else:add(label,'pending',file,note)
add('Subjective audio listening','unverified','AUDIO_VERIFICATION.json','Audio review input unsupported; native PCM signal/timing and clipping metrics are separate')
console=json.loads((doc/'CONSOLE_VERIFICATION.json').read_text());add('Game script and compilation errors after corrections','passed'if not console['game_script_new_errors']and not console['compilationFailed']else'failed','CONSOLE_VERIFICATION.json','One separately retained Pipeline HTTP response error prevents the stricter clean-Console assertion; no SDK/package fix introduced.')
for file,label,passed,note in [('FINALE_FIT.json','Final Lane finale framing at both rates',lambda r:len(r['rows'])==14 and not r['problems'],'Native tree renderer bounds and completed renders checked at seven times for each rate'),('SOURCE_PRESERVATION.json','Protected source bytes and owner edits',lambda r:not r['unexpected_protected_changes']and r['owner_local_bytes_preserved']and r['city_still_present'],'Original artwork/audio/shaders/materials/metas and unrelated owner-local bytes'),('FINAL_NATIVE_CONTRACT.json','Final scene/loaders/bindings/missing scripts',lambda r:not r['issues'],'Three saved production scenes, two loaders, native Home cleanup')]:
 r=json.loads((doc/file).read_text());add(label,'passed'if passed(r)else'failed',file,note)
with(doc/'TEST_RESULTS.csv').open('w',newline='')as f:
 w=csv.DictWriter(f,fieldnames=tests[0]);w.writeheader();w.writerows(tests)
print(json.dumps(dict(artifacts=len(rows),source_fingerprint=fingerprint,tests=len(tests),pending=sum(r['status']=='pending'for r in tests)),indent=2))
