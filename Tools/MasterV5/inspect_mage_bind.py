import bpy,json,math
from pathlib import Path
from mathutils import Vector
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.fbx(filepath=str(next((root/'LocalProduction/MasterV5/ElfMage_Export').rglob('*.fbx'))))
arm=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE');mesh=next(o for o in bpy.context.scene.objects if o.type=='MESH')
names=['Head','Hips','Left_UpperArm','Right_UpperArm','Left_LowerArm','Right_LowerArm','Left_Hand','Right_Hand']
bones={n:list(arm.matrix_world@arm.data.bones[n].head_local) for n in names}
weighted={}
for name in names:
 g=mesh.vertex_groups.get(name)
 vs=[mesh.matrix_world@v.co for v in mesh.data.vertices if g and any(x.group==g.index and x.weight>.25 for x in v.groups)]
 weighted[name]={'vertices':len(vs),'min':[min(v[i] for v in vs) for i in range(3)] if vs else [],'max':[max(v[i] for v in vs) for i in range(3)] if vs else []}
p=root/'LocalProduction/MasterV5/mage-bind-anatomy.json';p.write_text(json.dumps({'bones':bones,'weighted':weighted},indent=2),encoding='utf-8')
for material in bpy.data.materials:material.use_backface_culling=False
bpy.ops.object.camera_add(location=(2.5,.8,1.1));cam=bpy.context.object;cam.rotation_euler=(Vector((0,0,.5))-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.type='ORTHO';cam.data.ortho_scale=1.5;bpy.context.scene.camera=cam
for xyz,power,size in [((2,0,3),180,2),((-1,2,1.8),100,2)]:
 bpy.ops.object.light_add(type='AREA',location=xyz);o=bpy.context.object;o.data.energy=power;o.data.shape='DISK';o.data.size=size;o.rotation_euler=(Vector((0,0,.5))-o.location).to_track_quat('-Z','Y').to_euler()
scene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.samples=16;scene.cycles.device='CPU';scene.render.resolution_x=720;scene.render.resolution_y=720;scene.render.resolution_percentage=100;scene.world.color=(.15,.15,.15);scene.render.film_transparent=False;scene.render.filepath=str(root/'LocalProduction/MasterV5/mage-source-bind.png');bpy.ops.render.render(write_still=True)
print(json.dumps({'bones':bones,'weighted':{n:weighted[n]['vertices'] for n in names}}))
