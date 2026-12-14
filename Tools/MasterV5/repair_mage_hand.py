from pathlib import Path
p=Path('Tools/MasterV5/clean_bind_rigs_v2.py')
s=p.read_text(encoding='utf-8').replace("for cls in ['mage','monk']:","for cls in ['mage']:").replace('_CleanBindV2','_CleanBindV3')
needle=" # Source GLB marks cloth double-sided. Preserve source winding and UV loops."
s=s.replace(needle,needle+'''
 # Cache the unarmed right hand before removing the fused prop on the left.
 original=body.data.copy()
''')
needle=" # Preserve split UVs while welding exact coincident vertices"
insert='''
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
      vertex[deform][group_ids[name]]=influence.weight
    vertices.append(created[index])
   face=bm.faces.new(vertices);face.material_index=f.material_index;face.smooth=f.use_smooth
   for loop,li in zip(face.loops,reversed(f.loop_indices)):
    loop[uv].uv=original.uv_layers.active.data[li].uv
  seam=[v for v in bm.verts if (body.matrix_world@v.co-lh).length<.035]
  bmesh.ops.remove_doubles(bm,verts=seam,dist=.00002)
  bm.to_mesh(body.data);bm.free();body.data.update()
  report['hand_repair']={'method':'mirrored source unarmed right hand; mirrored winding/UV and Right-to-Left skin groups','copied_vertices':len(created),'removed_left_hand_vertices':len(discard),'UV_preserved':True}
'''
assert needle in s;s=s.replace(needle,insert+needle)
Path('Tools/MasterV5/clean_bind_rigs_v3.py').write_text(s,encoding='utf-8')
