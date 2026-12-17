"""Offline checks for the attached Unity Pipeline runs, from the project root."""
from pathlib import Path
import csv,json,statistics as st,hashlib,math,itertools,bisect
D=Path('docs/ChaserValidation')
def save(path,rows):
 if not rows:return
 with (D/path).open('w',newline='')as f:
  w=csv.DictWriter(f,fieldnames=list(dict.fromkeys(k for row in rows for k in row)),lineterminator='\n')
  w.writeheader();w.writerows(rows)
def read(p):
 with p.open(encoding='utf-8-sig')as f:return list(csv.DictReader(f))
def times():
 trials=[]
 for p in sorted((D/'Profiling').glob('*.json')):
  m=json.loads(p.read_text(encoding='utf-8-sig'))
  if 'elapsed' not in m or 'target' not in m:continue
  data=read(p.with_suffix('.csv'))
  complete=m['result']=='ok' and m['seconds']<=m['elapsed']<m['seconds']+2 and m['sim']>=m['warm']+m['seconds']-1 and m['count']==len(data)
  r=dict(label=m['label'],speed=m['speed'],target=m['target'],complete=complete,elapsed=round(m['elapsed'],4),frames=len(data),fps=round(len(data)/max(.001,m['elapsed']),3),boards=m.get('guards',0),result=m['result'])
  v=sorted(float(x['ms'])for x in data)
  q=lambda p:round(v[int(p*(len(v)-1))],4)if v else ''
  r.update(mean=round(st.mean(v),4)if v else '',median=q(.5),p95=q(.95),p99=q(.99),worst=q(1))
  for x in [16.67,33.33,50]:r['over'+str(x)]=sum(t>x for t in v)
  r.update(collections=sum(int(x['collections'])for x in data),visibleFrames=sum(x['visible']=='1'for x in data),visibleSeconds=round(sum(float(x['ms'])for x in data if x['visible']=='1')/1000,4))
  for k in 'main render gc batches physics animation camera canvas wait draws passes triangles vertices'.split():
   values=[int(x[k])for x in data if int(x[k])>=0]
   r[k]=round(st.mean(values)/(1e6 if k in 'main render physics animation camera canvas wait'.split()else 1),5)if values else ''
  trials.append(r)
 save('Profiling/Trials.csv',trials)
 summary=[]
 for key,rows in itertools.groupby(sorted((r for r in trials if r['complete']),key=lambda r:(r['label'].split('_')[0],r['speed'],r['target'])),lambda r:(r['label'].split('_')[0],r['speed'],r['target'])):
  rows=list(rows)
  rec=dict(phase=key[0],speed=key[1],target=key[2],n=len(rows))
  for name in 'fps mean median p95 p99 worst main gc camera physics draws passes triangles'.split():
   values=[r[name]for r in rows if r[name]!='']
   rec[name]=round(st.median(values),4)if values else ''
  summary.append(rec)
 save('Profiling/Medians.csv',summary)
 print(summary)
def video():
 vids=[];points=[];events=[];feet=[]
 for p in sorted((D/'Videos').glob('*.mp4')):
  name=p.stem
  m=json.loads(p.with_suffix('.json').read_text())
  if 'decoded'not in m:continue
  data=read(p.with_suffix('.csv'))
  assert m['sha256']==hashlib.sha256(p.read_bytes()).hexdigest()and len(data)==m['decoded']==m['count']
  vids.append({k:m[k]for k in 'seq seed fps speed width height count first last gaps duplicates decoded seconds t wall sha256 size'.split()})
  F=lambda r,k:float(r[k])
  z=[F(r,'z')for r in data]
  xs=[F(r,'x')for r in data]
  error=[];ahead=0;vs=[];mids=[];chase=0
  for i,r in enumerate(data):
   if i:
    prev=data[i-1];event=[]
    for k in ['panel','hits','armed','life','board','immune','wallet','visible','roll','ground','bike','jet','pause','reason','camera','enemyState']:
     if r[k]!=prev[k]:event.append(k+'='+r[k])
    if r['key']!='None':event.append(r['key'])
    if event:events.append(dict(file=name,t=r['t'],frame=r['frame'],action=' '.join(event),gap=r['gap'],x=r['x'],z=r['z']))
   if r['panel']!='GameplayHUD' or r['life']=='0' or r['pause']=='True':continue
   if i and F(r,'dt')>0:vs.append((z[i]-z[i-1])/F(r,'dt'))
   if r['visible']!='True':continue
   chase+=1
   if F(r,'gap')<0:ahead+=1
   q=F(r,'ez');j=bisect.bisect_left(z,q,0,i+1)
   if 0<j<=i and z[j]>z[j-1]:
    target=xs[j-1]+(xs[j]-xs[j-1])*(q-z[j-1])/(z[j]-z[j-1])
    error.append(abs(target-F(r,'ex')))
    if abs(xs[j]-xs[j-1])>.025:mids.append(F(r,'t')-F(data[j],'t'))
  points.append(dict(file=name,maxLaneError=max(error,default=None),meanDelay=st.mean(mids)if mids else None,ahead=ahead,visibleFrames=chase,travelMean=st.mean(vs)if vs else None,travelMin=min(vs,default=None),travelMax=max(vs,default=None),speedMin=min(F(r,'speed')for r in data),speedMax=max(F(r,'speed')for r in data),moveMin=min(F(r,'move')for r in data),moveMax=max(F(r,'move')for r in data),escape=next((r['t']for r in data if F(r,'gap')>5.7 and r['visible']=='False'),None),lifeMin=min(F(r,'life')for r in data)))
  for side,mid in [('l',.4),('r',.9)]:
   for width in [.045,.09]:
    candidates=[]
    for r in data:
     if r['state']!='-248335462' or F(r,'phase')<.5 or r['ground']!='True' or r['roll']=='True' or r['board']=='True' or r['panel']!='GameplayHUD' or abs(F(r,'x')-1.8*F(r,'lane'))>.05 or abs(F(r,'phase')%1-mid)>width:continue
     candidates.append(r)
    pairs=[(a,b)for a,b in zip(candidates,candidates[1:])if int(a['frame'])+1==int(b['frame'])and a['state']==b['state']]
    def rates(axis):return [abs(F(b,side+axis)-F(a,side+axis))/F(b,'dt')for a,b in pairs if F(b,'dt')>0]
    seconds=sum(F(b,'dt')for a,b in pairs)
    feet.append(dict(file=name,side=side,phaseHalfWidth=width,samples=len(candidates),pairs=len(pairs),seconds=seconds,toeZ=st.mean(rates('z'))if pairs else None,toeX=st.mean(rates('x'))if pairs else None,ankleZ=st.mean(rates('az'))if pairs else None,maxKneeVertical=max(rates('ky'),default=None)))
 save('VideoRegister.csv',vids);save('Verification/Events.csv',events);save('Verification/Path.csv',points);save('Verification/Feet.csv',feet)
def mem():
 rows=[]
 for p in sorted((D/'Memory').glob('*.json')):
  data=json.loads(p.read_text())
  if not isinstance(data,list)or not data or 'bytes' not in data[0]:continue
  for x in data:rows.append(dict(series=p.stem,**{k:v for k,v in x.items()if k!='assets'}))
 save('Memory/Series.csv',rows)
if __name__=='__main__':
 times();video();mem()
