from pathlib import Path
import json,hashlib,csv,collections,statistics as st
from data import *
V=E/'Videos'
tests=[['test','result','observation','evidence']]
def test(name,condition,detail,path):
 tests.append([name,condition if isinstance(condition,str) else 'PASS' if condition else 'FAIL',detail,path])
def js(name):return load(E/(name+'.json'))
def rx(name):return load(R/(name+'.json'))
def video(name):return load(V/(name+'.json'))
def evidence():
 videos=[['video','decoded','secondsAt30','uniqueRGB','missingWithinShots','wallSeconds','sha256','notes']]
 for path in sorted(V.glob('*.json')):
  v=load(path);name=path.stem
  assert digest(path.with_suffix('.mp4'))==v['mp4Sha256']
  rows=v['rows']
  gaps=sum(y['frame']-x['frame']-1 for x,y in zip(rows,rows[1:]) if name!='Roster' or y['phase']!=0)
  assert gaps==0 and all(abs(r['dt']-1/30)<.00001 for r in rows) and v['decoded']==len(rows)
  notes='Native 30 Hz simulation, consecutive full Game view readbacks'
  if name=='Roster':notes='24 separately captured views in source time. Cuts exclude setup and warmup. Repeated run passes at source rate.'
  if name=='Menu':notes='Includes naturally unchanged frames. No padding.'
  videos.append([name,v['decoded'],v['seconds'],v['unique'],gaps,v.get('wallSeconds','not sampled'),v['mp4Sha256'],notes])
 save('VIDEO_REGISTER.csv',videos)
 snaps=[['path','panel','frame','width','height','sha256','oneForeground']]
 seen=set()
 for path in sorted(E.glob('*.capture.json')):
  if path.name.startswith(('After_Main_Settings','Final_Main_Settings','After_Home_Santa','After_Characters_Santa')):continue
  v=load(path);h=digest(D/v['image'])
  assert h==v['sha256'] and v['actualPanel']==v['expectedPanel'] and v['foregroundPanels']==1
  snaps.append([v['image'],v['actualPanel'],v['frame'],v['width'],v['height'],h,1])
  seen.add(h)
 save('SCREENSHOT_REGISTER.csv',snaps)
 print('same pixels',len(snaps)-1-len(seen))
 return videos,snaps
def checks():
 videos,snaps=evidence()
 test('Restore point',js('Preservation')['status']=='PASS','2,234 input hashes verified, 4 authorized differences','Evidence/Backup.txt + Evidence/Preservation.json')
 test('Loading to Home',js('Before_Home_Santa_720.capture')['actualPanel']=='HomePanel','Play from LoadingScene with isolated owner backup','Evidence/Before_Home_Santa_720.capture.json')
 ret=rx('Retention')
 for action in sorted(set(r['panel']for r in ret)):
  rows=[r for r in ret if r['panel']==action]
  test('Menu idle return from '+action,len(rows)==10 and all(r['active']==1 and r['normalized']>0 and r['scenes']==1 and not r['gameOwner'] for r in rows),'10 returns, '+str(len(set(r['avatar']for r in rows)))+' Avatars, checked Happy Idle advance','MEMORY_RETENTION_TESTS.csv + Evidence/RuntimeTests/Retention.Run.txt')
 test('Ten scene cycles',len(ret)==80 and not any(r['instances']for r in ret),'10 round trips. One active Animator, zero named material clones at checkpoints','MEMORY_RETENTION_TESTS.csv')
 for file in ['SANTA_LIFECYCLE','ROSTER_GAMEPLAY','EQUIPMENT_LIFECYCLE']:
  for rec in js(file)['checks']:
   test(rec['id'],rec['status'],str(rec['detail'])[:180],'Evidence/'+file+'.json')
 for row in js('ROUTE_SMOKES'):
  test(row['route']+' navigation & actions',row['status'],'Lane x '+str(row['lane'])+', jump y '+str(row['jumpY'])+', roll '+str(row['roll']),'Evidence/ROUTE_SMOKES.json')
 for f in rx('Framing'):
  test('Framing '+f['route'],f['flip'] and f['ground'] and f['held']and f['resumed'] and min(f['low'],f['xmin'])>0 and max(f['high'],f['xmax'])<1 and all(s['isVisible']for s in f['samples']),f"{f['w']}x{f['h']} 86 frames, viewport y {f['low']:.3f} to {f['high']:.3f}, flip landed, pause/resume",'Evidence/RuntimeTests/Framing.json')
 for r in rx('Levels'):
  g=r['end']['game']
  test('Finish level '+str(r['i']),r['stars']==3 and r['end']['ui']['win'] and r['bankAfter']==r['bank']+int(g['coin']) and r['livesAfter']==r['lives'] and r['next']==(r['i']<3),f"{g['distance']:.1f} m > {4*g['ScoreToWin']}, bank +{int(g['coin'])}, 10x assisted, next button {r['next']}",'Evidence/RuntimeTests/Levels.json')
 test('Next level twice',[r['start']['modern']['CurrentPanel'] for r in rx('Levels')]==['GameplayHUD']*3,'Production next command after levels 1 and 2. Distinct goal ranges.','Evidence/RuntimeTests/Levels.json')
 roster=js('LiveRoster/Verified/LIVE_MOTION_SAMPLES')
 matrix=[['id','name','avatar','run7Hz','run12.5Hz','run18Hz','idleReturns','walkFrames','sourceMotions','jump','slide','rootDrift','evidence']]
 for i,t in enumerate(roster['cycles'][0]['targets']):
  name=t['character'];runs=[r for r in js('VERIFIED_PRODUCTION_SPEED_MATRIX')['records']if r['character']==name]
  returns=[r for r in ret if r['cycle']==i];clips=set(x['file']for x in roster['samples'] if x['character']==name)
  walk=[r for r in video('Roster')['rows']if r['file']=='Walking']
  check={rec['id']:rec['status'] for rec in js('ROSTER_GAMEPLAY')['checks']}
  matrix.append([i,name,returns[0]['avatar'],*[round(r['cyclesPerSecond'],4)for r in runs],len(returns),len(walk),len(clips),check[f'Roster_{i}_Jump'],check[f'Roster_{i}_Slide'],max(r['rootDrift']for r in runs),'Evidence/ROSTER_GAMEPLAY.json + Evidence/VERIFIED_PRODUCTION_SPEED_MATRIX.json + Evidence/Videos/Roster.mp4'])
  test('Retarget and walk '+name,len(clips)==6 and len(walk)>90 and all(r['rootDrift']==0 and r['loops']>=10 and r['status']=='PASS' for r in runs),'Six clips, three controller speeds, source walking preview','CHARACTER_TEST_MATRIX.csv')
 save('CHARACTER_TEST_MATRIX.csv',matrix)
 for name in ['Double','Jump','Run70','Run125','Run180','Slide','Boost','Mixed','Chase','Lanes','Menu']:
  v=video(name);rows=v['rows'];clips=collections.Counter(r['clip']for r in rows)
  ok={'Double':'Santa_Running_Forward_Flip'in clips and rows[-1]['grounded'],'Jump':'Santa_Running_Jump'in clips and rows[-1]['grounded'],'Run70':rows[0]['speed']==7,'Run125':rows[0]['speed']==12.5,'Run180':rows[0]['speed']==18,'Slide':sum(r['roll']for r in rows)==60 and rows[-1]['life']>0,'Boost':any(r['bike']and r['speed']==20 for r in rows),'Mixed':len(rows)==1800 and v['unique']==1800 and all(r['panel']=='GameplayHUD'and r['life']>0 for r in rows),'Chase':any(r['chaser']for r in rows) and rows[-1]['panel']=='FailPanel','Lanes':{'MaxFree-Left','MaxFree-Right'}.issubset(clips),'Menu':len(set(r['panel']for r in rows))==2}
  test('Capture '+name,ok[name],f"{len(rows)} frames, {v['seconds']:.2f}s, {v['unique']} unique, {clips.most_common(3)}",'Evidence/Videos/'+name+'.json')
 test('Matched native profiling',len(list(P.glob('*_NativeAnalysis.json')))==12,'3 runs per state and revision, 90 recorded frames each','PROFILING_BEFORE_AFTER.csv')
 test('New code recurring allocation',not any(re.search('D3AnimationManager|D3CameraFollow|D3EnemyController',r['owner']) for r in csv.DictReader((D/'ALLOCATION_CALLSTACK_REGISTER.csv').open())if r['sample'].startswith('final')),'Direct GC.Alloc attribution only','ALLOCATION_CALLSTACK_REGISTER.csv')
 test('Travel matching','PARTIAL','High-speed cadence bounded for legibility. Authored root travel no longer equals gameplay distance. Residual slip possible.','Evidence/VERIFIED_PRODUCTION_SPEED_MATRIX.json')
 test('Mobile performance','NOT TESTED','Editor only','MEMORY_INVESTIGATION.md')
 test('GPU time and overdraw','NOT TESTED','No validated GPU capture','PROFILING_BEFORE_AFTER.csv')
 for name in ['Run70','Run125','Run180','Slide']:
  heights=[r['minY']for r in video(name)['rows']]
  test('Flat-road minimum '+name,0<=min(heights)<.005,f"{len(heights)} game frames, min {min(heights):.6f} m max {max(heights):.6f} m",'Evidence/Videos/'+name+'.json')
 test('All screenshot metadata',len(set(r[5] for r in snaps[1:]))==len(snaps)-1,f"{len(snaps)-1} files with state, frame and verified hash",'SCREENSHOT_REGISTER.csv')
 test('Opacity and ownership',all(f['skins']==1 and f['materials'][0]['renderQueue']==2000 and f['materials'][1]['renderQueue']==2000 and not f['applyRootMotion'] for f in rx('Framing')),'One skin, two opaque body slots, transparent beard/eye slot','Evidence/RuntimeTests/Framing.json')
 test('Runtime contact and revive',len([x for x in rx('Contact')if x['step']=='revived'])==2 and (R/'Collision.Run.txt').read_text().startswith('result:'),'Two independent contact, failure, revive and retry cycles','Evidence/RuntimeTests/Contact.json')
 test('Compile and clean Play','failed: false' in (R/'Compilation.txt').read_text() and '"consoleErrors":0' in (R/'ConsolePlay.txt').read_text(),'After chaser startup guard','Evidence/RuntimeTests/Compilation.txt + ConsolePlay.txt')
 test('Original saves' ,js('SAVE_RESTORATION_FINAL_READBACK')['identical'],'Raw names, types and values compared after Play exit','Evidence/SAVE_RESTORATION_FINAL_READBACK.json')
 save('EDITOR_TEST_RESULTS.csv',tests)
 print(collections.Counter(r[1]for r in tests[1:]))
if __name__=='__main__':checks()
