import bpy,json,re
from pathlib import Path
from mathutils import Vector
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r
bpy.ops.wm.open_mainfile(filepath=str(r/'LocalProduction/RacialV3/ELF_Warrior_ContinuousCloth.blend'));o=bpy.data.objects['ELF_Warrior_Repaired'];uv=o.data.uv_layers.active.data
rows=json.loads((r/'LocalProduction/RacialV3/strain-audit.json').read_text())
for row in rows[:1]+rows[2:3]:
 for key in ['a','b']:
  target=Vector([float(v) for v in re.findall(r'-?[\d.]+',row[key]['uv'])])
  loop=min(o.data.loops,key=lambda l:(uv[l.index].uv-target).length);v=o.data.vertices[loop.vertex_index]
  print('UV',row[key]['uv'],'native',tuple(o.matrix_world@v.co),'weights',{o.vertex_groups[w.group].name:round(w.weight,3) for w in v.groups})
