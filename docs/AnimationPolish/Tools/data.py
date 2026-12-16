from pathlib import Path
import json,csv,statistics as st,sys,re,hashlib,itertools
D=Path('docs/AnimationPolish')
E=D/'Evidence'
P=E/'Profiler'
R=E/'RuntimeTests'
def load(path):return json.loads(path.read_text(encoding='utf-8-sig'))
def save(name,rows):
 with (D/name).open('w',encoding='utf-8',newline='') as f:
  w=csv.writer(f);w.writerows(rows)
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def med(a):return round(st.median(a),5) if a else 'unavailable'
if __name__=='__main__':
 table=[['state','metric','statistic','before1','before2','before3','final1','final2','final3','baselineMedian','finalMedian','source']]
 alloc=[['sample','owner','directBytes','bytesPerAnalyzedFrame','sampleFrame','sampleIndex','nativeAddresses','markerAncestry','reference']]
 for state in ['Home','Running']:
  names=[f'{phase}_{state}{i}' for phase in ['before','final']for i in range(1,4)]
  data=[load(P/(n+'_NativeAnalysis.json'))for n in names]
  for n,d in zip(names,data):
   for k,b in d['directGcBytes'].items():
    tr=d['traces'].get(k.split('/',1)[-1],{})
    alloc.append([n,k,b,round(b/d['analyzed'],3),tr.get('f'),tr.get('s'),len(tr.get('addresses',[])),' > '.join(tr.get('parents',[])),'Evidence/Profiler/'+n+'_NativeAnalysis.json'])
  keys=sorted({k for d in data for k in d['metrics'] if ('/'not in k and 'GPU'not in k)or(k.startswith('TotalMs/Main Thread/')and any(s in k for s in ['Animator','Animators.Update','D3Camera','D3Enemy','SantaPreviewCamera','D3AnimationManager','Skinning']))})
  for k in keys:
   for stat in (['median','p95','p99','mean']if k=='EditorFrameMs'else ['mean','median']if k=='GC Allocated In Frame'else ['median']):
    values=[d['metrics'].get(k,{}).get(stat)for d in data]
    if k=='Batches Count' and not any(values):values=[None]*6
    table.append([state,k,stat,*values,med([v for v in values[:3]if v!=None]),med([v for v in values[3:]if v!=None]),'Evidence/Profiler/{phase}_'+state+'{i}_NativeAnalysis.json'])
  for key in ['speed','distance','draws','triangles','vertices','setPass','managed','allocated','reserved','AnimationClip','Animator','Texture','RenderTexture','Material','Mesh','RuntimeAnimatorController','SkinnedMeshRenderer']:
   vals=[]
   for name in names:
    d=load(P/(name+'.before.json'));vals.append(d.get(key)if key in d else next(m['bytes']for m in d['memory'] if m['Name']==key))
   table.append([state,key,'checkpoint',*vals,med([x for x in vals[:3]if x!=None]),med([x for x in vals[3:]if x!=None]),'Evidence/Profiler/{phase}_'+state+'{i}.before.json'])
  for k in ['GPU time','overdraw']:table.append([state,k,'unverified',*['']*6,'unavailable','unavailable','No validated GPU samples'])
 save('PROFILING_BEFORE_AFTER.csv',table)
 save('ALLOCATION_CALLSTACK_REGISTER.csv',alloc)
 rows=load(R/'Retention.json');save('MEMORY_RETENTION_TESTS.csv',[rows[0].keys()]+[r.values()for r in rows])
 for r in table:
  if r[1]in ['EditorFrameMs','GC Allocated In Frame','AnimationClip Memory','Total Used Memory','draws','triangles','CPU Main Thread Active Time','CPU Render Thread Active Time','TotalMs/Main Thread/Animators.Update']or 'D3Camera' in r[1]or 'D3AnimationManager' in r[1]:print(*r[:3],*r[-3:-1])
