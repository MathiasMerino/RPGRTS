import bpy,json
from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.fbx(filepath=str(next((root/'LocalProduction/MasterV5/ElfMage_Export').rglob('*.fbx'))))
o=next(o for o in bpy.context.scene.objects if o.type=='MESH');v=o.data.vertices
parent=list(range(len(v)))
def find(i):
 while parent[i]!=i:parent[i]=parent[parent[i]];i=parent[i]
 return i
def union(i,j):
 a,b=find(i),find(j)
 if a!=b:parent[b]=a
for p in o.data.polygons:
 for i in p.vertices[1:]:union(p.vertices[0],i)
components={}
for vertex in v:components.setdefault(find(vertex.index),[]).append(vertex.index)
rows=[]
for root_id,indices in components.items():
 pts=[o.matrix_world@v[i].co for i in indices]
 lo=[min(p[k] for p in pts) for k in range(3)];hi=[max(p[k] for p in pts) for k in range(3)]
 rows.append({'root':root_id,'count':len(indices),'min':lo,'max':hi})
rows.sort(key=lambda x:-x['count'])
(root/'LocalProduction/MasterV5/mage-components.json').write_text(json.dumps(rows,indent=2),encoding='utf-8')
print(json.dumps(rows[:25]))
