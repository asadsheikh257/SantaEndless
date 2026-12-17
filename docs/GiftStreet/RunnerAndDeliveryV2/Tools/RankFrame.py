"""Rank actual debugger event fields; do not multiply aggregate counts twice."""
import json,collections,re,csv
from pathlib import Path
d=Path('docs/GiftStreet/RunnerAndDeliveryV2/Performance')
events=json.loads((d/'FrameDraws-Infinity-GameplayHUD.json').read_text())
catalog=json.loads((d/'FRAME_RENDERER_CATALOG.json').read_text())
ranks=collections.defaultdict(lambda:dict(events=0,drawCalls=0,nativeIndexCount=0,nativeVertexCount=0,instanceCount=0))
rows=[]
for e in events:
 a=e.get('data')or{}
 if not int(a.get('m_IndexCount',0)):continue
 mesh=re.sub(r' \(UnityEngine.Mesh\)$','',a.get('m_Mesh')or'')
 subset=int(a.get('m_MeshSubset',0));instances=max(1,int(a.get('m_InstanceCount',0)));per_instance=int(a.get('m_IndexCount',0))/instances
 by_name=[r for r in catalog['renderers'] if mesh and r.get('mesh')==mesh]
 exact=[r for r in by_name if subset<len(r.get('submeshes')or[]) and r['submeshes'][subset]['indices']==per_instance]
 candidates=exact or by_name
 materials=sorted({r['materials'][min(subset,len(r['materials'])-1)]['path']or r['materials'][min(subset,len(r['materials'])-1)]['name']for r in candidates if r['materials']})
 key=(a.get('m_OriginalShaderName',''),a.get('m_PassName',''),mesh or '(native mesh unavailable)')
 count=ranks[key];count['events']+=1
 for out,src in [('drawCalls','m_DrawCallCount'),('nativeIndexCount','m_IndexCount'),('nativeVertexCount','m_VertexCount'),('instanceCount','m_InstanceCount')]:count[out]+=int(a.get(src,0))
 rows.append(dict(event=e['index'],camera='Main Camera' if 'Main Camera/' in e['name'] else e['name'].split('/')[0],shader=key[0],passName=key[1],mesh=key[2],submesh=subset,indices=int(a.get('m_IndexCount',0)),instances=int(a.get('m_InstanceCount',0)),drawCalls=int(a.get('m_DrawCallCount',0)),materialCandidates=';'.join(materials),candidateRendererCount=len(candidates),attribution=('Mesh/submesh and per-instance index-count match'if exact else'Mesh-name-only candidates')+'; native material ID unavailable'))
rank=[dict(shader=k[0],passName=k[1],mesh=k[2],**v)for k,v in sorted(ranks.items(),key=lambda kv:-kv[1]['nativeIndexCount'])]
result=dict(nativeFrame=catalog['frame'],nativeUnityStatsDraws=catalog['draws'],nativeUnityStatsTriangles=catalog['triangles'],events=len(events),ranked=rank,note='Debugger index/vertex counts are retained as exposed aggregate event fields; instance count is NOT multiplied again. Native UnityStats is authoritative for submitted triangles. Material paths are candidates joined by mesh name/submesh, not fabricated exact material IDs; ambiguous/inaccessible native IDs remain explicit. Wrapper/non-geometry events excluded from rank.')
(d/'FRAME_RANKS.json').write_text(json.dumps(result,indent=2)+'\n')
with(d/'FRAME_EVENT_MATERIALS.csv').open('w',newline='')as f:
 w=csv.DictWriter(f,fieldnames=rows[0]);w.writeheader();w.writerows(rows)
print(json.dumps(dict(events=len(events),geometryEvents=len(rows),top=rank[:6]),indent=2))
