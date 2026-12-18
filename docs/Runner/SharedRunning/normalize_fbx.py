import bpy, math, os, sys
from pathlib import Path
from mathutils import Vector, Matrix
args=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
if len(args)!=2: raise SystemExit('Pass input and output folders after --')
src=Path(args[0]).resolve(); out=Path(args[1]).resolve(); out.mkdir(parents=True,exist_ok=True)
configs=[
 ('Running (1).fbx','Shared_Run_InPlace.fbx','run'),
 ('Turn To Running (1).fbx','Shared_TurnToRun_InPlace.fbx','turn'),
 ('Running Forward Flip (1).fbx','Shared_ForwardFlip_InPlace.fbx','flip')]
for file, dest, mode in configs:
 bpy.ops.wm.read_factory_settings(use_empty=True)
 bpy.ops.import_scene.fbx(filepath=str(src/file),automatic_bone_orientation=False)
 scene=bpy.context.scene
 arm=next(o for o in scene.objects if o.type=='ARMATURE')
 hips=next(p for p in arm.pose.bones if p.name.split(':')[-1]=='Hips')
 action=arm.animation_data.action
 start,end=map(int,action.frame_range)
 # Preserve all pose rotations, local skeletal bone scales, and bind transforms.
 # Only edit the hip motion in world space, retaining the imported skeleton.
 samples={}
 for frame in range(start,end+1):
  scene.frame_set(frame)
  samples[frame]=(arm.matrix_world@hips.matrix).copy()
 a,b=samples[start].translation.copy(),samples[end].translation.copy()
 yaw=Matrix.Rotation(math.pi/2,4,'Z') if mode=='turn' else Matrix.Identity(4)
 aw=arm.matrix_world.copy(); inv=aw.inverted()
 for frame,original in samples.items():
  scene.frame_set(frame)
  t=(frame-start)/(end-start)
  adjusted=original.copy(); p=original.translation.copy()
  if mode=='turn':
   # Strip the long running translation, keep small lateral hip sway.
   p.x=a.x
   p.y-= (b.y-a.y)*t
  else:
   # Keep minor lateral sway and strip the continuous forward trajectory.
   p.y=a.y if mode=='flip' else p.y-(b.y-a.y)*t
  if mode=='flip' and 10<=frame<=27:
   # Keep the crouch/landing and somersault rotations; actual world jump
   # elevation is supplied by the existing CharacterController impulse.
   ground=samples[10].translation.z+(samples[27].translation.z-samples[10].translation.z)*((frame-10)/17)
   p.z=min(p.z,ground)
  adjusted.translation=p
  hips.matrix=inv@yaw@adjusted
  # Explicit quaternion for the root; avoid Euler wrap through the turn.
  hips.rotation_mode='QUATERNION'
  hips.keyframe_insert('location',frame=frame)
  hips.keyframe_insert('rotation_quaternion',frame=frame)
  hips.keyframe_insert('scale',frame=frame)
 # Keep full motion to allow the editor to select the measured flip takeoff/landing subrange.
 scene.frame_start=start;scene.frame_end=end
 bpy.ops.object.select_all(action='DESELECT');arm.select_set(True);bpy.context.view_layer.objects.active=arm
 action.name=dest.replace('.fbx','')
 bpy.ops.export_scene.fbx(filepath=str(out/dest),use_selection=True,object_types={'ARMATURE'},
    add_leaf_bones=False,bake_anim=True,bake_anim_use_all_bones=True,bake_anim_use_nla_strips=False,
    bake_anim_use_all_actions=False,bake_anim_simplify_factor=0.0,axis_forward='-Z',axis_up='Y')
 print('WROTE',dest,'frames',start,end,flush=True)
