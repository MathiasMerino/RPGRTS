import bpy,bmesh,json
from pathlib import Path
from mathutils import Vector,Matrix
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
src=root/'LocalProduction/CharacterV6/Pilot/ELF_Staff_Export'
out=root/'LocalProduction/CharacterV6/Pilot/ELF_Staff_Reviewed'
if out.exists():raise RuntimeError('Preserve reviewed staff')
out.mkdir()
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.fbx(filepath=str(next(src.rglob('*.fbx'))))
meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
pts=[o.matrix_world@v.co for o in meshes for v in o.data.vertices]
lo=Vector(tuple(min(p[i] for p in pts) for i in range(3)));hi=Vector(tuple(max(p[i] for p in pts) for i in range(3)))
scale=1.78/(hi.z-lo.z)
middle=[p for p in pts if lo.z+(hi.z-lo.z)*.38<p.z<lo.z+(hi.z-lo.z)*.56]
cx=sum(p.x for p in middle)/len(middle);cy=sum(p.y for p in middle)/len(middle)
matrix=Matrix.Translation(Vector((-cx*scale,-cy*scale,-lo.z*scale-.80)))@Matrix.Scale(scale,4)
for o in list(bpy.context.scene.objects):
 if o.parent is None:o.matrix_world=matrix@o.matrix_world
bpy.context.view_layer.update()
for o in meshes:
 bpy.ops.object.select_all(action='DESELECT');o.select_set(True);bpy.context.view_layer.objects.active=o
 bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
 bm=bmesh.new();bm.from_mesh(o.data)
 bad=[f for f in bm.faces if f.calc_area()<1e-14]
 if bad:bmesh.ops.delete(bm,geom=bad,context='FACES')
 bm.to_mesh(o.data);bm.free()
bpy.ops.object.select_all(action='DESELECT')
for o in meshes:o.select_set(True)
bpy.context.view_layer.objects.active=meshes[0]
bpy.ops.export_scene.fbx(filepath=str(out/'ELF_Staff_V6.fbx'),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_ALL',global_scale=1,apply_unit_scale=True,bake_anim=False,add_leaf_bones=False)
bpy.ops.wm.save_as_mainfile(filepath=str(out/'ELF_Staff_V6.blend'))
report={'height_m':1.78,'grip_pivot_m_above_bottom':.80,'rigged':False,'triangles':sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in meshes),'UV_preserved':True}
(out/'manifest.json').write_text(json.dumps(report,indent=2),encoding='utf-8');print(json.dumps(report))
