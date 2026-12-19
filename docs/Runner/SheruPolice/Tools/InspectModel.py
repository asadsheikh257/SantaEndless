"""Import the supplied GLB in a separate background Blender session and inspect its real geometry."""
import bpy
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
points = [mesh.matrix_world @ v.co for v in mesh.data.vertices]
mins = [min(v[i] for v in points) for i in range(3)]
maxs = [max(v[i] for v in points) for i in range(3)]
report = {
    "blender": bpy.app.version_string, "source": source.name,
    "mesh": mesh.name, "vertices": len(points), "triangles": sum(len(p.vertices)-2 for p in mesh.data.polygons),
    "minimum": mins, "maximum": maxs, "matrix": [list(row) for row in mesh.matrix_world],
    "uv_layers": [uv.name for uv in mesh.data.uv_layers],
    "images": [{"name": i.name, "size": list(i.size), "packed": bool(i.packed_file)}
               for i in bpy.data.images if i.size[0] > 0],
    "armatures": [o.name for o in bpy.context.scene.objects if o.type == "ARMATURE"],
    "actions": [{"name": a.name, "frame_range": list(a.frame_range)} for a in bpy.data.actions],
}
(output / "ModelInspection.json").write_text(json.dumps(report, indent=2))
print(json.dumps(report))
scene = bpy.context.scene
scene.render.engine = 'BLENDER_WORKBENCH'
scene.render.resolution_x = 900
scene.render.resolution_y = 900
scene.render.resolution_percentage = 100
scene.render.image_settings.file_format = "PNG"
shading = scene.display.shading
shading.light = "STUDIO"
shading.studiolight_rotate_z = 0.3
shading.color_type = "TEXTURE"
shading.show_shadows = True
shading.show_cavity = True
shading.cavity_type = "BOTH"
shading.background_type = "WORLD"
scene.world = bpy.data.worlds.new("Inspection world")
scene.world.color = (0.075, 0.085, 0.1)
center = Vector([(a+b)*0.5 for a,b in zip(mins,maxs)])
size = max(b-a for a,b in zip(mins,maxs))
bpy.ops.object.camera_add()
camera = bpy.context.object
scene.camera = camera
camera.data.type = "ORTHO"
camera.data.ortho_scale = size * 1.12
for name, direction in (("Front", (0, -1, 0)), ("Side", (1, 0, 0)), ("Back", (0, 1, 0))):
    camera.location = center + Vector(direction) * size * 2
    camera.rotation_euler = (center-camera.location).to_track_quat('-Z','Y').to_euler()
    scene.render.filepath = str(output / f"Source{name}.png")
    bpy.ops.render.render(write_still=True)
for name, hand_x in (("LeftHand", 1.18), ("RightHand", -1.16)):
    target = Vector((hand_x, -0.015, 2.0))
    camera.location = target + Vector((0, 0, 2))
    camera.rotation_euler = (target-camera.location).to_track_quat('-Z','Y').to_euler()
    camera.data.ortho_scale = 0.60
    scene.render.filepath = str(output / f"Source{name}.png")
    bpy.ops.render.render(write_still=True)
