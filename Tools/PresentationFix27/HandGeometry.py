import bpy,json,re
from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
assert Path.cwd().resolve()==r.resolve()
rows=[]
for name in ['VillagerMan','VillagerWoman']:
 bpy.ops.wm.read_factory_settings(use_empty=True)
 bpy.ops.import_scene.fbx(filepath=str(r/f'ProyectoRPGRTS/Assets/LocalOnly/Tripo/{name}/{name}.fbx'),use_anim=False)
 row={'name':name,'meshes':[]}
 for o in bpy.context.scene.objects:
  if o.type!='MESH':continue
  groups=[g for g in o.vertex_groups if re.search('hand|finger|thumb|index|pinky',g.name,re.I)]
  result=[]
  for g in groups:
   vs=[o.matrix_world@v.co for v in o.data.vertices if any(w.group==g.index and w.weight>.15 for w in v.groups)]
   if vs:result.append({'group':g.name,'verts':len(vs),'bounds':[[min(v[i] for v in vs),max(v[i] for v in vs)] for i in range(3)]})
  row['meshes'].append({'mesh':o.name,'hands':result})
 rows.append(row)
(r/'ProyectoRPGRTS/Logs/PresentationFix27/hand-geometry.json').write_text(json.dumps(rows,indent=2),encoding='utf-8')
print('Read-only FBX hand-weight inspection saved')
