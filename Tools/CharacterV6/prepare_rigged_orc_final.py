import bpy,bmesh,json,math,hashlib
from pathlib import Path
from mathutils import Vector,Matrix
from mathutils.kdtree import KDTree
from itertools import permutations
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');base=root/'LocalProduction/CharacterV6/QualityPilot'
src=base/'ORC_Warrior_Rigged_Export';out=base/'ORC_Warrior_Rigged_ReviewedV4'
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
def q(uv):return (round(uv.x*4096),round(uv.y*4096))
source_uv=native.data.uv_layers.active
source_faces={}
for face in native.data.polygons:
 values=[source_uv.data[i].uv.copy() for i in face.loop_indices]
 key=tuple(sorted(q(v) for v in values))
 coords=[native.matrix_world@native.data.vertices[i].co for i in face.vertices]
 source_faces.setdefault(key,[]).append((values,coords))
source_all=[entry for items in source_faces.values() for entry in items]
source_tree=KDTree(len(source_all))
for idx,entry in enumerate(source_all):source_tree.insert(sum(entry[1],Vector())/len(entry[1]),idx)
source_tree.balance()
source_points=[native.matrix_world@v.co for v in native.data.vertices]
source_lo=Vector(tuple(min(p[i] for p in source_points) for i in range(3)));source_hi=Vector(tuple(max(p[i] for p in source_points) for i in range(3)))
source_anchor=Vector(((source_lo.x+source_hi.x)/2,(source_lo.y+source_hi.y)/2,source_lo.z))

bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.fbx(filepath=str(next(src.rglob('*.fbx'))))
arm=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE');meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
if len(meshes)!=1:raise RuntimeError('Inspect multi-mesh rig')
body=meshes[0];uv_signature=sig(body.data)
report={'source_uv_signature':before_sig,'rigged_uv_signature':uv_signature,'uv_exact_rounded4':before_sig==uv_signature,'source_triangles':before_tri,'rigged_triangles':sum(len(p.vertices)-2 for p in body.data.polygons)}
if not report['uv_exact_rounded4']:
 uv=body.data.uv_layers.active
 raw=[body.matrix_world@v.co for v in body.data.vertices]
 lo=Vector(tuple(min(p[i] for p in raw) for i in range(3)));hi=Vector(tuple(max(p[i] for p in raw) for i in range(3)))
 anchor=Vector(((lo.x+hi.x)/2,(lo.y+hi.y)/2,lo.z));ratio=(source_hi.z-source_lo.z)/(hi.z-lo.z)
 aligned=[(p-anchor)*ratio+source_anchor for p in raw]
 max_error=0;max_position_error=0;unmatched=0
 for face in body.data.polygons:
  key=tuple(sorted(q(uv.data[i].uv) for i in face.loop_indices));choices=source_faces.get(key)
  if not choices:
   centre=sum((aligned[i] for i in face.vertices),Vector())/len(face.vertices)
   best=None
   for _,idx,_ in source_tree.find_n(centre,8):
    vals,coords=source_all[idx]
    for order in permutations(range(3)):
     errors=[(coords[order[k]]-aligned[vi]).length for k,vi in enumerate(face.vertices)]
     score=sum(e*e for e in errors)
     if best is None or score<best[0]:best=(score,vals,order,errors)
   score,vals,order,errors=best
   if max(errors)>.0005:unmatched+=1;continue
   for k,li in enumerate(face.loop_indices):
    old=vals[order[k]];max_error=max(max_error,(uv.data[li].uv-old).length);uv.data[li].uv=old
   max_position_error=max(max_position_error,max(errors))
   continue
  centre=sum((aligned[i] for i in face.vertices),Vector())/len(face.vertices)
  values,coords=min(choices,key=lambda item:(sum(item[1],Vector())/len(item[1])-centre).length_squared)
  for li,vi in zip(face.loop_indices,face.vertices):
   quant=q(uv.data[li].uv);options=[j for j,v in enumerate(values) if q(v)==quant]
   j=min(options,key=lambda j:(coords[j]-aligned[vi]).length_squared)
   max_error=max(max_error,(uv.data[li].uv-values[j]).length);max_position_error=max(max_position_error,(coords[j]-aligned[vi]).length)
   uv.data[li].uv=values[j]
 report.update({'UV_source_faces_matched':len(body.data.polygons)-unmatched,'UV_unmatched_faces':unmatched,'UV_quantization_grid':4096,'UV_max_error_before':max_error,'UV_correspondence_position_error_max_m':max_position_error,'UV_restored_from_baked_source':True,'uv_exact_rounded4':sig(body.data)==before_sig})
 (out/'UV_restore_report.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
 if unmatched or max_position_error>.003 or not report['uv_exact_rounded4']:raise RuntimeError('UV correspondence did not pass; do not attach baked textures')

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
