import bpy,json,math,bmesh
from pathlib import Path
from mathutils import Matrix,Vector
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
src=root/'LocalProduction/MasterV5/ElfWarrior_Export';out=root/'LocalProduction/MasterV5/ElfWarrior_ReviewedV3'
if out.exists():raise RuntimeError('Reviewed output already exists; preserve it')
out.mkdir()
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.fbx(filepath=str(next(src.rglob('*.fbx'))))
meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
pts=[o.matrix_world@v.co for o in meshes for v in o.data.vertices]
lo=Vector(tuple(min(p[i] for p in pts) for i in range(3)));hi=Vector(tuple(max(p[i] for p in pts) for i in range(3)))
factor=1.86/(hi-lo).z
matrix=Matrix.Rotation(-math.pi/2,4,'Z')@Matrix.Scale(factor,4)
for o in list(bpy.context.scene.objects):
 if o.parent is None:o.matrix_world=matrix@o.matrix_world
bpy.context.view_layer.update()
rows=[]
for o in meshes:
 bm=bmesh.new();bm.from_mesh(o.data);before=len(bm.faces);bad=[f for f in bm.faces if f.calc_area()<1e-14]
 if bad:bmesh.ops.delete(bm,geom=bad,context='FACES')
 bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(o.data);bm.free();o.data.update()
 # Preserve source weights and UVs. Limit and normalize actual deform groups only.
 bpy.context.view_layer.objects.active=o;bpy.ops.object.select_all(action='DESELECT');o.select_set(True)
 bpy.ops.object.vertex_group_limit_total(group_select_mode='BONE_DEFORM',limit=4)
 bpy.ops.object.vertex_group_normalize_all(group_select_mode='BONE_DEFORM',lock_active=False)
 rows.append({'name':o.name,'vertices':len(o.data.vertices),'triangles':sum(len(p.vertices)-2 for p in o.data.polygons),'uv_layers':len(o.data.uv_layers),'removed_degenerate_faces':before-len(o.data.polygons),'unweighted':sum(not v.groups for v in o.data.vertices)})
bpy.ops.object.select_all(action='SELECT')
bpy.context.view_layer.objects.active=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE')
bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
# UV and skinning are retained from actual Tripo output, no paid unwrap retry.
bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.fbx(filepath=str(out/'ElfWarrior_MasterV5.fbx'),use_selection=True,object_types={'MESH','ARMATURE'},axis_forward='-Z',axis_up='Y',global_scale=1,apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',bake_anim=False,add_leaf_bones=False,path_mode='AUTO')
bpy.ops.wm.save_as_mainfile(filepath=str(out/'ElfWarrior_Reviewed.blend'))
report={'source_height':float((hi-lo).z),'target_height_m':1.86,'scale_factor':factor,'forward_correction_degrees':-90,'mesh_checks':rows,'preserved':'UV and original skin groups; limited to four normalized influences; no automatic skirt reweighting without observed failure','bones':[b.name for a in bpy.context.scene.objects if a.type=='ARMATURE' for b in a.data.bones]}
(out/'manifest.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
print(json.dumps(report))
