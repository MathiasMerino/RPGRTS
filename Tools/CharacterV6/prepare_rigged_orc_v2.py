import bpy,bmesh,json,math,hashlib
from pathlib import Path
from mathutils import Vector,Matrix
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');base=root/'LocalProduction/CharacterV6/QualityPilot'
src=base/'ORC_Warrior_Rigged_Export';out=base/'ORC_Warrior_Rigged_ReviewedV2'
if out.exists():raise RuntimeError('Preserve rigged checkpoint')
out.mkdir()
def sig(mesh):
 uv=mesh.uv_layers.active
 rows=[]
 for p in mesh.polygons:
  rows.append(tuple(sorted((round(uv.data[i].uv.x,4),round(uv.data[i].uv.y,4)) for i in p.loop_indices)))
 return hashlib.sha256(repr(sorted(rows)).encode()).hexdigest()
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.fbx(filepath=str(base/'ORC_Warrior_Optimized_DecimateV2/ORC_Warrior_Optimized_Apose.fbx'))
native=next(o for o in bpy.context.scene.objects if o.type=='MESH');before_sig=sig(native.data);before_tri=sum(len(p.vertices)-2 for p in native.data.polygons)
source_uv=[q.uv.copy() for q in native.data.uv_layers.active.data];source_topology=[tuple(p.vertices) for p in native.data.polygons]
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.fbx(filepath=str(next(src.rglob('*.fbx'))))
arm=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE');meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
if len(meshes)!=1:raise RuntimeError('Inspect multi-mesh rig')
body=meshes[0];uv_signature=sig(body.data)
report={'source_uv_signature':before_sig,'rigged_uv_signature':uv_signature,'uv_exact_rounded4':before_sig==uv_signature,'source_triangles':before_tri,'rigged_triangles':sum(len(p.vertices)-2 for p in body.data.polygons)}
if not report['uv_exact_rounded4']:
 if [tuple(p.vertices) for p in body.data.polygons]!=source_topology:raise RuntimeError('Rig changed topology; surface transfer required')
 delta=max((a-b.uv).length for a,b in zip(source_uv,body.data.uv_layers.active.data))
 if delta>.001:raise RuntimeError('UV deviation is not small quantization; inspect mapping')
 for old,current in zip(source_uv,body.data.uv_layers.active.data):current.uv=old
 report.update({'UV_restored_from_baked_source':True,'UV_max_quantization_error_before':delta,'UV_topology_exactly_preserved':True,'uv_exact_rounded4':sig(body.data)==before_sig})

def norm(s):return ''.join(c for c in s if c.isalnum()).lower().replace('little','pinky')
bones={norm(b.name):b for b in arm.data.bones}
def bone(name):return bones[norm(name)]
def pose(name):return arm.pose.bones[bone(name).name]
left=(arm.matrix_world@bone('LeftUpperArm').head_local)-(arm.matrix_world@bone('RightUpperArm').head_local);left.z=0;left.normalize()
corrections=[]
for side,sign in [('Left',1),('Right',-1)]:
 for part in ['UpperArm','LowerArm']:
  pb=pose(side+part);head=arm.matrix_world@pb.head;tail=arm.matrix_world@pb.tail
  q=(tail-head).normalized().rotation_difference(left*sign)
  delta=Matrix.Translation(head)@q.to_matrix().to_4x4()@Matrix.Translation(-head);pb.matrix=arm.matrix_world.inverted()@delta@arm.matrix_world@pb.matrix
  bpy.context.view_layer.update();corrections.append({'bone':pb.name,'angle_deg':math.degrees(q.angle)})
bpy.ops.object.select_all(action='DESELECT');body.select_set(True);bpy.context.view_layer.objects.active=body
for m in list(body.modifiers):
 if m.type=='ARMATURE':bpy.ops.object.modifier_apply(modifier=m.name)
bpy.ops.object.select_all(action='DESELECT');arm.select_set(True);bpy.context.view_layer.objects.active=arm;bpy.ops.object.mode_set(mode='POSE');bpy.ops.pose.armature_apply(selected=False);bpy.ops.object.mode_set(mode='OBJECT')
body.modifiers.new('Humanoid original weights','ARMATURE').object=arm
pts=[body.matrix_world@v.co for v in body.data.vertices];lo=Vector(tuple(min(p[i] for p in pts) for i in range(3)));hi=Vector(tuple(max(p[i] for p in pts) for i in range(3)))
f=arm.matrix_world.to_3x3()@(bone('LeftToes').head_local-bone('LeftFoot').head_local);f.z=0
if f.length<.001:raise RuntimeError('Cannot determine native forward')
yaw=-math.pi/2-math.atan2(f.y,f.x);scale=1.98/(hi.z-lo.z)
matrix=Matrix.Translation(Vector((0,0,-lo.z*scale)))@Matrix.Rotation(yaw,4,'Z')@Matrix.Scale(scale,4)
for obj in list(bpy.context.scene.objects):
 if obj.parent is None:obj.matrix_world=matrix@obj.matrix_world
bpy.context.view_layer.update();bpy.ops.object.select_all(action='SELECT');bpy.context.view_layer.objects.active=arm;bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
bpy.ops.object.select_all(action='DESELECT');body.select_set(True);bpy.context.view_layer.objects.active=body;bpy.ops.object.vertex_group_limit_total(group_select_mode='BONE_DEFORM',limit=4);bpy.ops.object.vertex_group_normalize_all(group_select_mode='BONE_DEFORM',lock_active=False)
report.update({'Tpose_corrections':corrections,'height_m':1.98,'source_scale':scale,'yaw_degrees':math.degrees(yaw),'bones':len(arm.data.bones),'unweighted':sum(not v.groups for v in body.data.vertices),'max_influences':max(len(v.groups) for v in body.data.vertices),'weapons_fused':False,'UV_after_pose_unchanged':sig(body.data)==before_sig})
if report['unweighted'] or not report['UV_after_pose_unchanged']:raise RuntimeError('Skin/UV validation failed')
bpy.ops.object.select_all(action='SELECT');bpy.ops.export_scene.fbx(filepath=str(out/'ORC_Warrior_Humanoid.fbx'),use_selection=True,object_types={'MESH','ARMATURE'},axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_ALL',global_scale=1,apply_unit_scale=True,bake_anim=False,add_leaf_bones=False)
bpy.ops.wm.save_as_mainfile(filepath=str(out/'ORC_Warrior_Humanoid.blend'))
(out/'manifest.json').write_text(json.dumps(report,indent=2),encoding='utf-8');print(json.dumps(report))
