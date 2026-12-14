import bpy,json,sys
from mathutils import Vector
from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
j=json.load(open(root/'LocalTools/CharacterDerived26/jobs.json'))[0]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(root/'ProyectoRPGRTS/Assets/LocalOnly/Tripo/DerivedRaces26/dwarf_warrior/dwarf_warrior.fbx'),use_anim=False)
a=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE')
for name in ['Head','Left_Foot','Left_Toes']:
 b=a.data.bones.get(name);print('BONE',name,tuple(a.matrix_world@b.head_local),tuple(a.matrix_world@b.tail_local),flush=True)
for o in bpy.context.scene.objects:
 if o.type!='MESH' or 'beard' in o.name.lower():continue
 g=o.vertex_groups.get('Head')
 if not g:continue
 pts=[o.matrix_world@v.co for v in o.data.vertices if any(t.group==g.index and t.weight>.5 for t in v.groups)]
 if pts:
  print('HEAD_BOUNDS',o.name,[(min(v[i] for v in pts),max(v[i] for v in pts)) for i in range(3)],flush=True)
