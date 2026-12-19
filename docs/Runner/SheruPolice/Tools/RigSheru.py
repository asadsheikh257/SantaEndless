"""Build a humanoid skin for the supplied static Sheru Police geometry with local Blender."""
import bpy
import hashlib
import json
import math
import sys
from pathlib import Path
from mathutils import Vector

source, output = map(Path, sys.argv[sys.argv.index("--") + 1:])
output.mkdir(parents=True, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=str(source), merge_vertices=True)
mesh = next(o for o in bpy.context.scene.objects if o.type == "MESH")
image = next(i for i in bpy.data.images if i.packed_file and i.size[0] > 0)
texture = output / "SheruPolice_Albedo.png"
texture.write_bytes(bytes(image.packed_file.data))
image.name = "SheruPolice_Albedo"
image.filepath = str(texture)
world=mesh.matrix_world.copy()
mesh.parent=None
mesh.matrix_world=world
for obj in list(bpy.context.scene.objects):
    if obj != mesh:
        bpy.data.objects.remove(obj, do_unlink=True)
bpy.ops.object.select_all(action="DESELECT")
mesh.select_set(True)
bpy.context.view_layer.objects.active=mesh
bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
bpy.ops.object.mode_set(mode="EDIT")
bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.mesh.remove_doubles(threshold=0.00001)
bpy.ops.object.mode_set(mode="OBJECT")
mesh.name="SheruPoliceMesh"
mesh.data.name="SheruPoliceSkin"
minimum=min(v.co.z for v in mesh.data.vertices)
height=max(v.co.z for v in mesh.data.vertices)-minimum
scale=1.76/height
origin=Vector((0.0,0.055,minimum))
def fitted(p): return (Vector(p)-origin)*scale
source_points=[v.co.copy() for v in mesh.data.vertices]
for vertex in mesh.data.vertices:
    vertex.co=fitted(vertex.co)
mesh.data.update()
rig=bpy.data.objects.new("SheruRig",bpy.data.armatures.new("SheruHumanoid"))
bpy.context.collection.objects.link(rig)
rig.show_in_front=True
bpy.ops.object.select_all(action="DESELECT")
rig.select_set(True)
bpy.context.view_layer.objects.active=rig
bpy.ops.object.mode_set(mode="EDIT")
bone_points={}
def bone(name,head,tail,parent=None,roll_reference=(0,-1,0)):
    b=rig.data.edit_bones.new(name)
    b.head=fitted(head);b.tail=fitted(tail)
    if parent:
        b.parent=rig.data.edit_bones[parent]
    b.align_roll(Vector(roll_reference))
    bone_points[name]=(Vector(head),Vector(tail))
    return name
bone("Hips",(0,.050,1.37),(0,.043,1.54))
bone("Spine",(0,.043,1.54),(0,.045,1.74),"Hips")
bone("Chest",(0,.045,1.74),(0,.040,1.94),"Spine")
bone("UpperChest",(0,.040,1.94),(0,.045,2.10),"Chest")
bone("Neck",(0,.045,2.10),(0,.025,2.25),"UpperChest")
bone("Head",(0,.025,2.25),(0,.030,2.60),"Neck")
for side,sign in (("Left",1),("Right",-1)):
    def p(x,y,z):return (sign*x,y,z)
    shoulder=p(.32,.065,2.095)
    elbow=p(.687,.067,2.025)
    wrist=p(1.035,-.004 if sign<0 else .006,2.004)
    palm=p(1.205,-.025,2.002)
    bone(side+"Shoulder",p(.11,.045,2.07),shoulder,"UpperChest",(0,0,1))
    bone(side+"UpperArm",shoulder,elbow,side+"Shoulder",(0,0,1))
    bone(side+"LowerArm",elbow,wrist,side+"UpperArm",(0,0,1))
    bone(side+"Hand",wrist,palm,side+"LowerArm",(0,0,1))
    # The sculpted glove's individual fingers are separated in the supplied mesh.
    # Each has a measured knuckle and tip in the top-view reference.
    fingers = {
        "Index":((1.195,-.096,2.000),(1.265,-.116,1.989),(1.317,-.128,1.980),(1.359,-.129,1.976)),
        "Middle":((1.218,-.047,2.010),(1.283,-.055,2.000),(1.340,-.066,1.988),(1.381,-.066,1.979)),
        "Ring":((1.202,.003,2.012),(1.266,.002,2.001),(1.312,.000,1.990),(1.355,-.001,1.975)),
        "Little":((1.188,.044,2.015),(1.237,.048,2.007),(1.281,.054,1.997),(1.319,.051,1.989)),
        "Thumb":((1.106,-.071,1.981),(1.146,-.127,1.955),(1.183,-.163,1.943),(1.213,-.202,1.930))
    }
    for digit,points in fingers.items():
        parent=side+"Hand"
        for index,part in enumerate(("Proximal","Intermediate","Distal")):
            # The right glove has slightly shorter fingertips than the left.
            def finger_point(point):
                x,y,z=point
                return p(x-(.014 if sign<0 and digit!="Thumb" else 0),y,z)
            name=side+digit+part
            bone(name,finger_point(points[index]),finger_point(points[index+1]),parent,(0,0,1))
            parent=name
    hip=p(.184,.049,1.347)
    knee=p(.214,.010,.786)
    ankle=p(.271,.065,.192)
    toe=p(.273,-.106,.070)
    bone(side+"UpperLeg",hip,knee,"Hips")
    bone(side+"LowerLeg",knee,ankle,side+"UpperLeg")
    bone(side+"Foot",ankle,toe,side+"LowerLeg",(0,0,1))
    bone(side+"Toes",toe,p(.276,-.219,.066),side+"Foot",(0,0,1))
bpy.ops.object.mode_set(mode="OBJECT")

# Heat skinning on the welded manifold supplies the joint transition weights.
# The source has a few tiny detached details, so independently guarantee every
# vertex a valid influence and pin rigid regions using its actual coordinates.
bpy.ops.object.select_all(action="DESELECT")
mesh.select_set(True);rig.select_set(True)
bpy.context.view_layer.objects.active=rig
bpy.ops.object.parent_set(type="ARMATURE_AUTO")
initial_unweighted=sum(not any(g.weight>1e-7 for g in v.groups) for v in mesh.data.vertices)

def smooth(a,b,value):
    u=max(0.0,min(1.0,(value-a)/(b-a)))
    return u*u*(3.0-2.0*u)
def blend(a,b,t):
    result={name:w*(1-t) for name,w in a.items()}
    for name,w in b.items():result[name]=result.get(name,0)+w*t
    return result
def solid(name):return {name:1.0}
def head_mask(ax,z):
    # The mane reaches down between the collar and both epaulettes. Fade the
    # lower head influence before the sleeve patch, which must follow the arm.
    lower=smooth(2.06,2.23,z)*(1-smooth(.23,.31,ax))
    upper=smooth(2.24,2.34,z)*(1-smooth(.30,.36,ax))
    return max(lower,upper)
def segment_distance(p,name):
    a,b=bone_points[name];axis=b-a
    t=max(0.0,min(1.0,(p-a).dot(axis)/axis.length_squared))
    return (p-a-axis*t).length
def fallback(p):
    x,y,z=p;side="Left" if x>=0 else "Right";ax=abs(x)
    trunk=blend(solid("Hips"),solid("Spine"),smooth(1.39,1.66,z))
    trunk=blend(trunk,solid("Chest"),smooth(1.65,1.88,z))
    trunk=blend(trunk,solid("UpperChest"),smooth(1.88,2.07,z))
    if ax<.36 and z>2.04:
        trunk=blend(trunk,solid("Head"),head_mask(ax,z))
    if z<1.42:
        leg=blend(solid(side+"LowerLeg"),solid(side+"UpperLeg"),smooth(.70,.87,z))
        foot=blend(solid(side+"Foot"),solid(side+"Toes"),smooth(.08,.18,-y))
        leg=blend(foot,leg,smooth(.15,.28,z))
        return blend(leg,trunk,smooth(1.19,1.43,z))
    if z>1.81 and ax>.25:
        arm=blend(solid(side+"UpperArm"),solid(side+"LowerArm"),smooth(.60,.76,ax))
        arm=blend(arm,solid(side+"Hand"),smooth(.99,1.09,ax))
        return blend(trunk,arm,smooth(.27,.43,ax)*smooth(1.82,1.94,z))
    return trunk

groups={group.name:group for group in mesh.vertex_groups}
for name in bone_points:
    if name not in groups:groups[name]=mesh.vertex_groups.new(name=name)
missing=0
for vertex,point in zip(mesh.data.vertices,source_points):
    x,y,z=point;ax=abs(x);side="Left" if x>=0 else "Right";other="Right" if x>=0 else "Left"
    previous={mesh.vertex_groups[g.group].name:float(g.weight) for g in vertex.groups
              if g.weight>1e-6 and mesh.vertex_groups[g.group].name in bone_points}
    safe=fallback(point)
    if not previous:
        missing+=1
        previous=safe
    # Reject heat leaks to the opposite limb and the fingers from the body.
    filtered={name:w for name,w in previous.items()
              if not (ax>.10 and name.startswith(other))
              and not (ax<.98 and any(d in name for d in ("Index","Middle","Ring","Little","Thumb")))}
    total=sum(filtered.values())
    if total>1e-8:filtered={name:w/total for name,w in filtered.items()}
    else:filtered=safe
    weights=blend(filtered,safe,.25)
    # The mane, glasses and head are a rigid assembly. The lower mane is softly
    # connected to the neck/chest so shoulder motion cannot tear its surface.
    if ax<.36 and z>=2.06:
        weights=blend(weights,solid("Head"),head_mask(ax,z))
    if .29<ax<.58 and 1.88<z<2.255:
        # Prevent head tracking from pulling the sleeve badge into a long
        # triangular spike during the arrest's shoulder turn.
        mask=smooth(.29,.37,ax)
        removed=(weights.get("Head",0)+weights.get("Neck",0))*mask
        if removed>0:
            for name in ("Head","Neck"):
                if name in weights:weights[name]*=1-mask
            name=side+"UpperArm"
            weights[name]=weights.get(name,0)+removed
        patch=smooth(.31,.44,ax)*smooth(2.04,2.15,z)
        weights=blend(weights,solid(side+"UpperArm"),.85*patch)
    if 1.39<=z<=1.55 and ax<.39:
        weights=blend(weights,solid("Hips"),.70*(1-smooth(1.48,1.56,z)))
    if z<.135:
        weights=blend(weights,blend(solid(side+"Foot"),solid(side+"Toes"),smooth(.08,.18,-y)),.94)
    if ax>1.10:
        # No second hand can influence this glove. Select the actual finger
        # nearest its centerline and blend only that chain at the joints.
        finger_names=[name for name in bone_points if name.startswith(side)
                      and any(digit in name for digit in ("Index","Middle","Ring","Little","Thumb"))]
        closest=min(finger_names,key=lambda name:segment_distance(point,name))
        digit=closest[len(side):].replace("Proximal","").replace("Intermediate","").replace("Distal","")
        chain=[side+digit+part for part in ("Proximal","Intermediate","Distal")]
        a=bone_points[chain[0]][0];tip=bone_points[chain[-1]][1]
        progress=(point-a).dot(tip-a)/(tip-a).length_squared
        finger_weight=smooth(-.10,.20,progress)
        if digit=="Thumb":
            finger_weight*=smooth(.055,.11,-y)
        else:
            finger_weight*=smooth(1.15,1.22,ax)
        chain_weights=blend(solid(chain[0]),solid(chain[1]),smooth(.22,.50,progress))
        chain_weights=blend(chain_weights,solid(chain[2]),smooth(.55,.83,progress))
        weights=blend(solid(side+"Hand"),chain_weights,finger_weight)
    # At most four normalized weights, appropriate for the existing mobile skinning.
    ranked=sorted(((name,w) for name,w in weights.items() if w>.0005),
                  key=lambda pair:pair[1],reverse=True)[:4]
    if not ranked:ranked=list(safe.items())
    for group in list(vertex.groups):
        mesh.vertex_groups[group.group].remove([vertex.index])
    denom=sum(w for _,w in ranked)
    for name,w in ranked:groups[name].add([vertex.index],w/denom,"REPLACE")

modifier=next((m for m in mesh.modifiers if m.type=="ARMATURE"),None)
if modifier is None:modifier=mesh.modifiers.new("Sheru skin","ARMATURE")
modifier.object=rig
# Unity uses linear skinning; inspect the same deformation in Blender.
modifier.use_deform_preserve_volume=False
unweighted=sum(not v.groups for v in mesh.data.vertices)
worst=max(abs(sum(g.weight for g in v.groups)-1.0) for v in mesh.data.vertices)
if unweighted or worst>.0001:
    raise RuntimeError("Incomplete final skin")
report={"source_sha256":hashlib.sha256(source.read_bytes()).hexdigest(),
        "albedo_sha256":hashlib.sha256(texture.read_bytes()).hexdigest(),
        "source_height":height,"game_height":1.76,"welded_vertices":len(mesh.data.vertices),
        "triangles":sum(len(p.vertices)-2 for p in mesh.data.polygons),
        "bone_count":len(rig.data.bones),"initial_unweighted":initial_unweighted,
        "corrected_unweighted":missing,"final_unweighted":unweighted,
        "maximum_influences":max(len(v.groups) for v in mesh.data.vertices),
        "max_weight_sum_error":worst,"bone_positions":{n:[list(a),list(b)] for n,(a,b) in bone_points.items()}}
image.pack()
bpy.ops.object.select_all(action="DESELECT")
mesh.select_set(True);rig.select_set(True)
bpy.context.view_layer.objects.active=rig
bpy.ops.wm.save_as_mainfile(filepath=str(output/"SheruPolice_Rig.blend"))
bpy.ops.export_scene.fbx(filepath=str(output/"SheruPolice_Rig.fbx"),use_selection=True,
                        object_types={"ARMATURE","MESH"},apply_unit_scale=True,
                        add_leaf_bones=False,bake_anim=False,axis_forward="-Z",axis_up="Y",
                        use_mesh_modifiers=True,mesh_smooth_type="FACE",path_mode="RELATIVE")
(output/"RigReport.json").write_text(json.dumps(report,indent=2))
print(json.dumps({k:v for k,v in report.items() if k!="bone_positions"}))
