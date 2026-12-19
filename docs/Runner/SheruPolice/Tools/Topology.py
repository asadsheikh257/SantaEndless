import bpy
import json
import sys
from pathlib import Path
import numpy as np

source, destination = map(Path, sys.argv[sys.argv.index("--") + 1:])
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=str(source), merge_vertices=True)
obj = next(o for o in bpy.context.scene.objects if o.type == "MESH")
bpy.ops.object.select_all(action="DESELECT")
obj.select_set(True)
bpy.context.view_layer.objects.active = obj
bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
bpy.ops.object.mode_set(mode="EDIT")
bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.mesh.remove_doubles(threshold=0.00001)
bpy.ops.object.mode_set(mode="OBJECT")
v = np.array([tuple(v.co) for v in obj.data.vertices])
def stats(a):
    return {"count":len(a),"min":[round(float(x),4) for x in a.min(axis=0)],
            "max":[round(float(x),4) for x in a.max(axis=0)],
            "p50":[round(float(x),4) for x in np.median(a,axis=0)]}
arm = {}
for s, name in ((1, "Left"), (-1,"Right")):
    for x in (.30,.42,.64,.70,.85,1.02,1.08,1.20,1.26,1.32):
        m=(abs(s*v[:,0]-x)<.018)&(v[:,2]>1.84)&(v[:,2]<2.25)
        if m.any(): arm[f"{name}-{x}"]=stats(v[m])
leg = {}
for z in (.13,.20,.32,.66,.77,.82,1.05,1.31,1.40,1.50):
    m=(abs(v[:,2]-z)<.018)&(v[:,0]>.04)
    if m.any(): leg[str(z)]=stats(v[m])
neighbors=[[] for _ in v]
for edge in obj.data.edges:
    a,b=edge.vertices
    neighbors[a].append(b);neighbors[b].append(a)
seen=set(); parts=[]
for i in range(len(v)):
    if i in seen:continue
    queue=[i];seen.add(i);component=[]
    while queue:
        item=queue.pop();component.append(item)
        for n in neighbors[item]:
            if n not in seen:seen.add(n);queue.append(n)
    if len(component)>25: parts.append(stats(v[component]))
result={"welded_vertices":len(v),"triangles":sum(len(p.vertices)-2 for p in obj.data.polygons),
        "arm_slices":arm,"leg_slices":leg,"components_over_25":sorted(parts,key=lambda p:p["count"],reverse=True)[:20]}
destination.write_text(json.dumps(result,indent=2))
print(json.dumps({"vertices":len(v),"large_components":len(parts),"largest": sorted((p["count"] for p in parts),reverse=True)[:12]}))
