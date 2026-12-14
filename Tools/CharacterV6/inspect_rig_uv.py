import bpy,json,hashlib
from pathlib import Path
from mathutils import Vector
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');base=root/'LocalProduction/CharacterV6/QualityPilot'
rows=[]
for folder in ['ORC_Warrior_Optimized_DecimateV2','ORC_Warrior_Rigged_Export']:
 bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
 file=base/folder/'ORC_Warrior_Optimized_Apose.fbx' if folder.startswith('ORC_Warrior_Optimized') else next((base/folder).rglob('*.fbx'))
 bpy.ops.import_scene.fbx(filepath=str(file));o=next(o for o in bpy.context.scene.objects if o.type=='MESH');pts=[o.matrix_world@v.co for v in o.data.vertices];uv=[x.uv.copy() for x in o.data.uv_layers.active.data]
 rows.append({'source':folder,'vertices':len(o.data.vertices),'triangles':sum(len(p.vertices)-2 for p in o.data.polygons),'min':[min(p[i] for p in pts) for i in range(3)],'max':[max(p[i] for p in pts) for i in range(3)],'uv_min':[min(p[i] for p in uv) for i in range(2)],'uv_max':[max(p[i] for p in uv) for i in range(2)],'uv_first':[list(p) for p in uv[:4]],'bones':[b.name for a in bpy.context.scene.objects if a.type=='ARMATURE' for b in a.data.bones][:15]})
(base/'rig-uv-inspect.json').write_text(json.dumps(rows,indent=2),encoding='utf-8');print(json.dumps(rows))
