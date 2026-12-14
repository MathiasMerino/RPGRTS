import bpy,json
from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r
bpy.ops.wm.open_mainfile(filepath=str(r/'LocalProduction/RacialV3/ELF_Warrior_ContinuousCloth.blend'));o=bpy.data.objects['ELF_Warrior_Repaired']
print('MATRIX',o.matrix_world)
cross=[]
for f in o.data.polygons:
 ps=[o.matrix_world@o.data.vertices[i].co for i in f.vertices]
 if all(.35<p.z<.54 for p in ps) and min(p.y for p in ps)<-.0001 and max(p.y for p in ps)>.0001:
  cross.append([tuple(round(x,5) for x in p) for p in ps])
print('CROSS',len(cross),json.dumps(cross[:6]))
