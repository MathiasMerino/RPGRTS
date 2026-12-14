import bpy,json,sys
from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
src=root/'LocalProduction/MasterV5/ElfWarrior_Export'
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
fbx=next(src.rglob('*.fbx'));bpy.ops.import_scene.fbx(filepath=str(fbx))
from mathutils import Vector
meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
pts=[o.matrix_world@v.co for o in meshes for v in o.data.vertices]
lo=Vector(tuple(min(p[i] for p in pts) for i in range(3)));hi=Vector(tuple(max(p[i] for p in pts) for i in range(3)))
arms=[o for o in bpy.context.scene.objects if o.type=='ARMATURE']
result={'fbx':str(fbx.relative_to(root)),'dimensions':list(hi-lo),'bounds_min':list(lo),'bounds_max':list(hi),'meshes':[{'name':o.name,'vertices':len(o.data.vertices),'triangles':sum(len(p.vertices)-2 for p in o.data.polygons),'uv_layers':len(o.data.uv_layers),'weights_unassigned':sum(not v.groups for v in o.data.vertices),'groups':[g.name for g in o.vertex_groups]} for o in meshes],'armatures':[{'name':a.name,'bones':[{'name':b.name,'head':list(a.matrix_world@b.head_local),'tail':list(a.matrix_world@b.tail_local)} for b in a.data.bones]} for a in arms],'images':[{'name':i.name,'size':list(i.size),'path':i.filepath} for i in bpy.data.images if i.size[0]>0],'materials':[m.name for m in bpy.data.materials]}
(root/'LocalProduction/MasterV5/elf-warrior-inspect.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
print(json.dumps({'dimensions':result['dimensions'],'meshes':len(meshes),'triangles':sum(x['triangles'] for x in result['meshes']),'bones':len(arms[0].data.bones) if arms else 0,'images':result['images']}))
