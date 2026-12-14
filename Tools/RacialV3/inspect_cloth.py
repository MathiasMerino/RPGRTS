import bpy,json
from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r
bpy.ops.wm.open_mainfile(filepath=str(r/'LocalProduction/RacialV3/ELF_Warrior_SkinCorrected.blend'))
o=bpy.data.objects['ELF_Warrior_Repaired'];a=next(x for x in bpy.data.objects if x.type=='ARMATURE')
for b in a.data.bones:
 if b.name in ['Hips','Spine','Left_UpperLeg','Left_UpperArm','Left_LowerArm','Left_Hand','Right_UpperArm','Right_LowerArm','Right_Hand']:
  print(b.name,'head',tuple(round(x,4) for x in a.matrix_world@b.head_local),'tail',tuple(round(x,4) for x in a.matrix_world@b.tail_local))
edges=[[] for _ in o.data.vertices]
for e in o.data.edges:edges[e.vertices[0]].append(e.vertices[1]);edges[e.vertices[1]].append(e.vertices[0])
seen=set();components=[]
for v in o.data.vertices:
 if v.index in seen:continue
 q=[v.index];seen.add(v.index)
 for i in q:
  for j in edges[i]:
   if j not in seen:seen.add(j);q.append(j)
 if len(q)>8:
  ps=[o.matrix_world@o.data.vertices[i].co for i in q]
  components.append({'n':len(q),'min':[round(min(p[j] for p in ps),4) for j in range(3)],'max':[round(max(p[j] for p in ps),4) for j in range(3)]})
print('COMPONENTS',json.dumps(sorted(components,key=lambda c:-c['n'])[:25]))
