import json,statistics as st,csv,zipfile
from pathlib import Path
D=Path(__file__).resolve().parents[1]
E=D/'Evidence'
def read(n):return json.loads((E/(n+'.json')).read_text())
def save(n,rows):
 with (D/n).open('w',newline='')as f:csv.writer(f,lineterminator='\n').writerows(rows)
def summary(n,t):
 for side,phase in enumerate([.4,.9]):
  s=[abs(a[side+2]-b[side+2])*1000 for a,b in zip(t,t[1:]) if a[0]>0.5 and max(abs(a[0]%1-phase),abs(b[0]%1-phase))<.045]
  assert s
  data.append([n,('L','R')[side],len(s),st.mean(s),max(s)])
data=[['sample','foot','pairs','meanAbsoluteZmm','maxAbsoluteZmm']]
for tag in ['before','final']:
 rows=read(tag+'Probe')
 summary(tag,[[a[1],a[2],a[2]+a[6],a[2]+a[8]]for a in rows])
 for floor in [.01,.015,.02,.03]:
  s=[]
  for a,b in zip(rows,rows[1:]):
   if a[1]<.5 or max(x[3]+min(x[-2:])for x in (a,b))>floor:continue
   i=6 if a[5]<a[7] else 8
   s.append(abs(a[2]+a[i]-b[2]-b[i])*1000)
  print(tag,floor,len(s),st.mean(s)if s else None,max(s,default=None))
for r in read('Roster'):
 assert r['actual']==r['id']
 summary(r['avatar'],r['track'])
save('Contact.csv',data)
runs=[read('Profiler/'+tag+str(i)+'_NativeAnalysis')for tag in ('before','final')for i in range(1,4)]
header=['counter','stat']+[r['label'] for r in runs]+['beforeMedian','finalMedian','delta']
result=[header]
for key in runs[0]['metrics']:
 if '/' in key and 'TotalMs/Main Thread/Assembly-CSharp.dll!::D3AnimationManager.LateUpdate' not in key:continue
 for stat in (['median','mean','p95'] if key in ('EditorFrameMs','GC Allocated In Frame')else ['median']):
  vals=[r['metrics'][key][stat]for r in runs]
  a,b=st.median(vals[:3]),st.median(vals[3:])
  result.append([key,stat,*vals,a,b,b-a])
for key in ['WaitCheckFloor','UpdatePerDistance','D3AnimationManager.LateUpdate']:
 vals=[sum(v for k,v in r['directGcBytes'].items()if key in k)/r['analyzed']for r in runs]
 a,b=st.median(vals[:3]),st.median(vals[3:])
 result.append([key,'direct bytes/frame',*vals,a,b,b-a])
save('Profile.csv',result)
for row in result:
 if row[0]in ('EditorFrameMs','GC Allocated In Frame','Total Used Memory'):print(row[0:2],row[-3:])
for p in (E/'Profiler').glob('*.data'):
 z=p.with_suffix('.data.zip')
 with zipfile.ZipFile(z,'w',zipfile.ZIP_DEFLATED,compresslevel=3)as archive:archive.write(p,p.name)
 with zipfile.ZipFile(z)as archive:assert archive.read(p.name)==p.read_bytes()
