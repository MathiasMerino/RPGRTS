import bpy,json
from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r
bpy.ops.wm.open_mainfile(filepath=str(r/'LocalProduction/RacialV3/ELF_Warrior_ContinuousCloth.blend'))
o=bpy.data.objects['ELF_Warrior_Repaired'];adj=[[] for v in o.data.vertices]
for e in o.data.edges:i,j=e.vertices;adj[i].append(j);adj[j].append(i)
seen=set();head=None
for v in o.data.vertices:
 if v.index in seen:continue
 q=[v.index];seen.add(v.index)
 for i in q:
  for j in adj[i]:
   if j not in seen:seen.add(j);q.append(j)
 ps=[o.matrix_world@o.data.vertices[i].co for i in q]
 if len(q)>1000 and min(p.z for p in ps)>.8 and max(p.z for p in ps)>.98:head=set(q);break
assert head is not None
uv=o.data.uv_layers.active.data
pairs=sorted({(round(uv[l.index].uv.x,6),round(uv[l.index].uv.y,6)) for l in o.data.loops if l.vertex_index in head})
(r/'LocalProduction/RacialV3/head-uv-mask.json').write_text(json.dumps(pairs),encoding='utf8')
print('HEAD',len(head),'UV pairs',len(pairs))
