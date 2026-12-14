import bpy,bmesh,json,sys
from pathlib import Path
from mathutils import Vector
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==root
source=Path(sys.argv[sys.argv.index('--')+1]);tag=sys.argv[sys.argv.index('--')+2]
bpy.ops.wm.read_factory_settings(use_empty=True)
if source.suffix.lower()=='.fbx':bpy.ops.import_scene.fbx(filepath=str(source),use_anim=False)
else:bpy.ops.import_scene.gltf(filepath=str(source))
rows=[]
for obj in bpy.context.scene.objects:
 if obj.type!='MESH':continue
 mesh=obj.data;bm=bmesh.new();bm.from_mesh(mesh)
 points=[obj.matrix_world@v.co for v in mesh.vertices]
 rows.append({'name':obj.name,'vertices':len(mesh.vertices),'faces':len(mesh.polygons),'triangles':sum(len(p.vertices)-2 for p in mesh.polygons),'quads':sum(len(p.vertices)==4 for p in mesh.polygons),'nonmanifold_edges':sum(not e.is_manifold for e in bm.edges),'boundary_edges':sum(e.is_boundary for e in bm.edges),'loose_vertices':sum(not v.link_faces for v in bm.verts),'uv_layers':len(mesh.uv_layers),'dimensions':[max(v[i] for v in points)-min(v[i] for v in points) for i in range(3)],'materials':[m.name if m else None for m in mesh.materials],'groups':len(obj.vertex_groups)})
 bm.free()
out=root/'LocalProduction/RacialV3'
(out/(tag+'-geometry.json')).write_text(json.dumps(rows,indent=2),encoding='utf-8')
bpy.ops.wm.save_as_mainfile(filepath=str(out/(tag+'.blend')))
print('MESH_INSPECTION '+json.dumps(rows))
