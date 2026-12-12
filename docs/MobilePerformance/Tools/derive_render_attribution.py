"""Rank actual Frame Debugger events; keep missing object attribution explicit."""
from pathlib import Path
from collections import defaultdict,Counter
import json,csv,sys
DOC=Path(__file__).resolve().parents[1];E=DOC/'Evidence'
phase=sys.argv[1]if len(sys.argv)>1 else'before'
source_name='FrameDebug_ordinary_objects_'+phase+'.json'
suffix=''if phase=='before'else'_'+phase
d=json.loads((E/source_name).read_text(encoding='utf-8'))
groups=defaultdict(lambda:dict(draws=0,triangles=0,vertices=0,instances={},events=[],sourceTriangles=0,sourceVertices=0,submeshes=0))
passes=defaultdict(lambda:dict(draws=0,triangles=0,vertices=0))
breaks=Counter();unattributed=[];unique={}
for r in d['rows']:
    if r['type']not in ('Mesh','InstancedMesh','DynamicGeometry','DrawProcedural','DrawProceduralIndirect'):continue
    v=r['values'];material=r.get('materials')or[];sub=int(v.get('m_MeshSubset')or 0)
    mat=material[min(sub,len(material)-1)]if material else {}
    path=r.get('path')or'';mesh=r.get('mesh')or'';name=r.get('meshName')or''
    key=(mesh,name,mat.get('path')or'',v.get('m_OriginalShaderName')or'',v.get('m_PassLightMode')or'',v.get('m_RenderTargetName')or'')
    g=groups[key];n=int(v.get('m_DrawCallCount')or 1);instances=max(1,int(v.get('m_InstanceCount')or 0));tri=int(v.get('m_IndexCount')or 0)//3*instances;vertices=int(v.get('m_VertexCount')or 0)*instances
    g['draws']+=n;g['triangles']+=tri;g['vertices']+=vertices;g['instances'][r.get('component')or path or 'UNATTRIBUTED']=path or 'UNATTRIBUTED';g['events'].append(r['index']);g['sourceTriangles']=r.get('sourceTriangles',0);g['sourceVertices']=r.get('sourceVertices',0);g['submeshes']=r.get('sourceSubmeshes',0)
    if path and mesh:unique[(mesh,name)]=r.get('sourceTriangles',0)
    else:unattributed.append(dict(index=r['index'],shader=v.get('m_OriginalShaderName'),passName=v.get('m_PassName'),target=v.get('m_RenderTargetName'),triangles=tri,vertices=vertices))
    p=passes[(v.get('m_PassLightMode')or v.get('m_PassName')or'UI/sky/other',v.get('m_RenderTargetName'))];p['draws']+=n;p['triangles']+=tri;p['vertices']+=vertices
    breaks[r.get('batchBreak')or'Unavailable']+=1
rows=[]
for k,g in sorted(groups.items(),key=lambda x:-x[1]['draws']):
    mesh,name,material,shader,lightmode,target=k
    rows.append(dict(scene=d['scene'],sourceMesh=mesh,meshName=name,sourceTriangles=g['sourceTriangles'],sourceVertices=g['sourceVertices'],submeshes=g['submeshes'],material=material,shader=shader,lightMode=lightmode,renderTarget=target,participatingHierarchyInstances=len(g['instances'])if mesh else None,measuredDraws=g['draws'],submittedTriangles=g['triangles'],submittedVertices=g['vertices'],representativeHierarchy=sorted(g['instances'].values())[0],nativeComponentIds=sorted(g['instances']),hierarchyPaths=sorted(g['instances'].values()),eventIndices=g['events'],prefabPathAvailability='Native generated instances have no PrefabUtility source link; source mesh/material asset paths are resolved directly from the actual event object. Instance counts use native component IDs because recycled siblings can share the same hierarchy path.'if mesh else'Native Frame Debugger does not expose object references for these skinned/UI/sky events.',evidence='Evidence/'+source_name))
for r in rows:
    if r['lightMode']=='SHADOWCASTER':
        r['cause']='Measured repeated directional-shadow submissions at shadow distance '+('150'if phase=='before'else'60')
        r['proposedOrAppliedFix']='Owner-approved distance 60 retained; original mesh/material/resolution/cascades/lights preserved.'
    elif 'PlayerView'in r['renderTarget']:
        r['cause']='Dedicated UI actor render target submission.'
        r['proposedOrAppliedFix']='Visibility gate camera when no active RawImage consumes target; render normally in previews.'
    elif r['lightMode']=='FORWARDADD':
        r['cause']='Measured additional forward pixel-light pass.'
        r['proposedOrAppliedFix']='No light-count/lighting change retained; future visible tradeoff needs approval.'
    elif r['sourceMesh']:
        r['cause']='Repeated source-mesh instances submitted in this actual pass.'
        r['proposedOrAppliedFix']='Instancing timing was inconclusive and reverted; no static flags, merges or content removal.'
    else:
        r['cause']='Real native pass/count; object references unavailable.'
        r['proposedOrAppliedFix']='Keep source attribution explicitly unresolved; no guessed asset removal.'
result=dict(scene=d['scene'],sourceFrame=d['sourceFrame'],gameTime=d['gameTime'],totalNativeEvents=d['events'],drawEvents=sum(x['measuredDraws']for x in rows),submittedTriangles=sum(x['submittedTriangles']for x in rows),submittedVertices=sum(x['submittedVertices']for x in rows),uniqueAttributedSourceMeshTriangles=sum(unique.values()),uniqueAttributedMeshes=len(unique),unattributedDrawEvents=len(unattributed),unattributedSubmittedTriangles=sum(x['triangles']for x in unattributed),passes=[dict(lightMode=k[0],target=k[1],**v)for k,v in passes.items()],batchBreaks=breaks,ranked=rows,unattributed=unattributed,method='Real selected native render-event data and native GetFrameEventObject attribution, not a renderer-count estimate. Unique source triangles cover attributed meshes only. Submitted indices are counted per actual draw/pass. Missing native object links remain explicit; the separate camera A/B proves the preview contribution. No unsupported cascade multiplier is applied.')
(E/('RENDER_ATTRIBUTION'+suffix+'.json')).write_text(json.dumps(result,indent=2)+'\n')
fields=[k for k in rows[0]if k not in ('hierarchyPaths','eventIndices','nativeComponentIds')]
with(DOC/('RENDER_CONTRIBUTORS'+suffix+'.csv')).open('w',encoding='utf-8',newline='')as f:
    w=csv.DictWriter(f,fieldnames=fields);w.writeheader();w.writerows({k:r[k]for k in fields}for r in rows)
print(json.dumps({k:v for k,v in result.items()if k not in ('ranked','unattributed')},indent=2))
