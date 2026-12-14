import bpy,bmesh,json,math
from pathlib import Path
from mathutils import Vector,Matrix
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
for cls in ['mage']:
 name='Elf'+cls.title();out=root/'LocalProduction/MasterV5'/f'{name}_CleanBindV3'
 if out.exists() and any(out.iterdir()):raise RuntimeError('Clean bind exists; preserve checkpoint')
 out.mkdir(exist_ok=True)
 bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
 bpy.ops.import_scene.fbx(filepath=str(next((root/'LocalProduction/MasterV5'/f'{name}_Export').rglob('*.fbx'))))
 arm=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE');body=next(o for o in bpy.context.scene.objects if o.type=='MESH')
 report={'class':cls,'source_vertices':len(body.data.vertices),'source_triangles':sum(len(p.vertices)-2 for p in body.data.polygons)}
 # Source GLB marks cloth double-sided. Preserve source winding and UV loops.
 # Cache the unarmed right hand before removing the fused prop on the left.
 original=body.data.copy()

 if cls=='mage':
  raw=[body.matrix_world@v.co for v in body.data.vertices]
  stem=[p for p in raw if abs(p.y)>.30 and .05<p.z<.48]
  assert len(stem)>20,'No isolated lower staff section'
  cx=sum(p.x for p in stem)/len(stem);cy=sum(p.y for p in stem)/len(stem)
  side=1 if cy>0 else -1
  def staff(p):
   return (side*p.y>.27 and p.z>.69) or (side*p.y>.30 and p.z<.54) or ((p.x-cx)**2+(p.y-cy)**2<.010**2 and .52<p.z<.71)
  indices=[v.index for v,p in zip(body.data.vertices,raw) if staff(p)]
  assert 30<len(indices)<len(raw)*.12,'Staff separation exceeds narrow anatomical bounds'
  bm=bmesh.new();bm.from_mesh(body.data);bm.verts.ensure_lookup_table()
  chosen=[bm.verts[i] for i in indices]
  bpy.ops.object.select_all(action='DESELECT');body.select_set(True);bpy.context.view_layer.objects.active=body
  bmesh.ops.delete(bm,geom=chosen,context='VERTS');bm.to_mesh(body.data);bm.free();body.data.update()
  report['staff_removed_vertices']=len(indices);report['staff_axis_raw']=[cx,cy]

 if cls=='mage':
  # Mirror only the original unarmed hand, retaining its UV loops and bone weights.
  group_names={g.index:g.name for g in body.vertex_groups}
  group_ids={g.name:g.index for g in body.vertex_groups}
  def sum_hand(v,side):
   return sum(g.weight for g in v.groups if group_names.get(g.group,'').startswith(side+'_') and any(n in group_names[g.group] for n in ['Hand','Thumb','Index','Middle','Ring','Pinky']))
  faces=[f for f in original.polygons if all(sum_hand(original.vertices[i],'Right')>=.40 for i in f.vertices)]
  arm_world=arm.matrix_world
  lh=arm_world@arm.data.bones['Left_Hand'].head_local;rh=arm_world@arm.data.bones['Right_Hand'].head_local
  mirror=Matrix.Translation(lh)@Matrix.Diagonal((1,-1,1,1))@Matrix.Translation(-rh)
  bm=bmesh.new();bm.from_mesh(body.data);bm.verts.ensure_lookup_table()
  discard=[bm.verts[v.index] for v in body.data.vertices if sum_hand(v,'Left')>=.40]
  bmesh.ops.delete(bm,geom=discard,context='VERTS')
  uv=bm.loops.layers.uv.active;deform=bm.verts.layers.deform.verify();created={}
  for f in faces:
   vertices=[]
   for index in reversed(f.vertices):
    if index not in created:
     source_v=original.vertices[index];world=body.matrix_world@source_v.co
     vertex=bm.verts.new(body.matrix_world.inverted()@(mirror@world));created[index]=vertex
     for influence in source_v.groups:
      old=group_names[influence.group];name=old.replace('Right_','Left_') if old.startswith('Right_') else old
      if name not in group_ids:group_ids[name]=body.vertex_groups.new(name=name).index
      vertex[deform][group_ids[name]]=influence.weight
    vertices.append(created[index])
   face=bm.faces.new(vertices);face.material_index=f.material_index;face.smooth=f.use_smooth
   for loop,li in zip(face.loops,reversed(f.loop_indices)):
    loop[uv].uv=original.uv_layers.active.data[li].uv
  seam=[v for v in bm.verts if (body.matrix_world@v.co-lh).length<.035]
  bmesh.ops.remove_doubles(bm,verts=seam,dist=.00002)
  bm.to_mesh(body.data);bm.free();body.data.update()
  report['hand_repair']={'method':'mirrored source unarmed right hand; mirrored winding/UV and Right-to-Left skin groups','copied_vertices':len(created),'removed_left_hand_vertices':len(discard),'UV_preserved':True}
 # Preserve split UVs while welding exact coincident vertices (sub-micrometre in source metres).
 bm=bmesh.new();bm.from_mesh(body.data);before=len(bm.verts);bmesh.ops.remove_doubles(bm,verts=list(bm.verts),dist=.000001);bm.to_mesh(body.data);bm.free();body.data.update()
 report['coincident_vertices_welded']=before-len(body.data.vertices)
 # Canonical T pose required by Unity Humanoid; current generated rig is a relaxed A pose.
 corrections=[]
 for side,sign in [('Left',1),('Right',-1)]:
  for part in ['UpperArm','LowerArm']:
   pb=arm.pose.bones[side+'_'+part]
   head=arm.matrix_world@pb.head;tail=arm.matrix_world@pb.tail
   current=(tail-head).normalized();target=Vector((0,sign,0))
   q=current.rotation_difference(target)
   delta=Matrix.Translation(head)@q.to_matrix().to_4x4()@Matrix.Translation(-head)
   pb.matrix=arm.matrix_world.inverted()@delta@arm.matrix_world@pb.matrix
   bpy.context.view_layer.update();corrections.append({'bone':pb.name,'angle_deg':math.degrees(q.angle)})
 # Bake the posed mesh first, then make that pose the new skeleton rest.
 mods=[m for m in body.modifiers if m.type=='ARMATURE']
 bpy.ops.object.select_all(action='DESELECT');body.select_set(True);bpy.context.view_layer.objects.active=body
 for m in mods:bpy.ops.object.modifier_apply(modifier=m.name)
 bpy.ops.object.select_all(action='DESELECT');arm.select_set(True);bpy.context.view_layer.objects.active=arm;bpy.ops.object.mode_set(mode='POSE');bpy.ops.pose.armature_apply(selected=False);bpy.ops.object.mode_set(mode='OBJECT')
 mod=body.modifiers.new('Humanoid skin','ARMATURE');mod.object=arm
 pts=[body.matrix_world@v.co for v in body.data.vertices];lo=Vector(tuple(min(p[i] for p in pts) for i in range(3)));hi=Vector(tuple(max(p[i] for p in pts) for i in range(3)))
 scale=1.86/(hi.z-lo.z);matrix=Matrix.Rotation(math.pi/2,4,'Z')@Matrix.Scale(scale,4)
 for o in list(bpy.context.scene.objects):
  if o.parent is None:o.matrix_world=matrix@o.matrix_world
 bpy.context.view_layer.update();bpy.ops.object.select_all(action='SELECT');bpy.context.view_layer.objects.active=arm;bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
 bpy.ops.object.select_all(action='DESELECT');body.select_set(True);bpy.context.view_layer.objects.active=body;bpy.ops.object.vertex_group_limit_total(group_select_mode='BONE_DEFORM',limit=4);bpy.ops.object.vertex_group_normalize_all(group_select_mode='BONE_DEFORM',lock_active=False)
 report.update({'Tpose_corrections':corrections,'vertices':len(body.data.vertices),'triangles':sum(len(p.vertices)-2 for p in body.data.polygons),'uv_layers':len(body.data.uv_layers),'unweighted':sum(not v.groups for v in body.data.vertices),'target_height_m':1.86,'scale':scale})
 bpy.ops.object.select_all(action='SELECT');bpy.ops.export_scene.fbx(filepath=str(out/f'{name}_CleanBindV3.fbx'),use_selection=True,object_types={'MESH','ARMATURE'},axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_ALL',global_scale=1,apply_unit_scale=True,bake_anim=False,add_leaf_bones=False,path_mode='AUTO')
 bpy.ops.wm.save_as_mainfile(filepath=str(out/f'{name}_CleanBindV3.blend'))
 (out/'manifest.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
 print(json.dumps(report))
