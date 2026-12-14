import bpy,bmesh,json,hashlib
from pathlib import Path
from mathutils import Vector
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
out=root/'LocalProduction/VisualProduction06/Processed';out.mkdir(exist_ok=True)
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.fbx(filepath=str(next((root/'LocalProduction/VisualProduction06/ExportFBX').rglob('*.fbx'))))
meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
pts=[o.matrix_world@v.co for o in meshes for v in o.data.vertices]
lo=Vector(tuple(min(p[i] for p in pts) for i in range(3)));hi=Vector(tuple(max(p[i] for p in pts) for i in range(3)))
scale=.11/(hi-lo).z
for o in meshes:
 bpy.context.view_layer.objects.active=o;o.select_set(True)
 mw=o.matrix_world.copy()
 for v in o.data.vertices:
  raw=(mw@v.co-(lo+hi)/2)*scale;v.co=Vector((-raw.y,raw.x,raw.z))
 o.matrix_world.identity()
 bm=bmesh.new();bm.from_mesh(o.data);before=len(bm.verts);bmesh.ops.remove_doubles(bm,verts=list(bm.verts),dist=.000002);bmesh.ops.recalc_face_normals(bm,faces=bm.faces);bm.to_mesh(o.data);bm.free()
 o.data.update()
for im in list(bpy.data.images):
 if im.name=='Render Result' or im.name=='Viewer Node' or im.size[0]==0:continue
 im.filepath_raw=str(out/(bpy.path.clean_name(im.name)+'.png'));im.file_format='PNG';im.save()
manifest={'meshes':len(meshes),'original_dimensions':list(hi-lo),'target_height_m':.11,'triangles':sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in meshes),'vertices':sum(len(o.data.vertices) for o in meshes),'uv_layers':[len(o.data.uv_layers) for o in meshes],'materials':[m.name for m in bpy.data.materials],'images':[{'name':im.name,'size':list(im.size),'path':Path(im.filepath_raw).name} for im in bpy.data.images if im.filepath_raw]}
bpy.ops.object.select_all(action='DESELECT')
for o in meshes:o.select_set(True)
bpy.context.view_layer.objects.active=meshes[0]
bpy.ops.export_scene.fbx(filepath=str(out/'PilgrimCharm_11cm.fbx'),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',global_scale=1,apply_unit_scale=True,bake_anim=False,add_leaf_bones=False,path_mode='AUTO')
bpy.ops.wm.save_as_mainfile(filepath=str(out/'PilgrimCharm_Reviewed.blend'))
(out/'manifest.json').write_text(json.dumps(manifest,indent=2))
print(json.dumps(manifest))
