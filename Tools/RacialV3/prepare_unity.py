import bpy,json,math,bmesh
from pathlib import Path
from mathutils import Vector,Matrix
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r
bpy.ops.wm.open_mainfile(filepath=str(r/'LocalProduction/RacialV3/rigged.blend'))
out=r/'ProyectoRPGRTS/Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior'
if (out/'ELF_Warrior.fbx').exists():raise RuntimeError('Already exported; inspect before replacing')
(out/'Textures').mkdir(parents=True,exist_ok=True)
meshes=[o for o in bpy.context.scene.objects if o.type=='MESH'];arm=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE')
points=[o.matrix_world@v.co for o in meshes for v in o.data.vertices];lo=Vector(tuple(min(v[i] for v in points) for i in range(3)));hi=Vector(tuple(max(v[i] for v in points) for i in range(3)))
scale=1.88/(hi.z-lo.z);M=Matrix.Diagonal((scale,scale,scale,1))@Matrix.Rotation(-math.pi/2,4,'Z')@Matrix.Translation(Vector((-(hi.x+lo.x)*.5,-(hi.y+lo.y)*.5,-lo.z)))
old_arm=arm.matrix_world.copy();old_mesh={o.name:o.matrix_world.copy() for o in meshes}
arm.parent=None;arm.data.transform(M@old_arm);arm.matrix_world=Matrix.Identity(4)
for o in meshes:
 o.parent=arm;o.matrix_parent_inverse=Matrix.Identity(4);o.matrix_world=Matrix.Identity(4);o.data.transform(M@old_mesh[o.name])
 # Merge only coincident vertices in the inspection copy; preserve UV seams and skin weights by not editing production topology after rig.
material=meshes[0].data.materials[0];maps={}
for node in material.node_tree.nodes:
 if node.type!='TEX_IMAGE' or not node.image:continue
 image=node.image;name=image.filepath.lower()
 key='BaseColor' if '_rgb_' in name else 'Normal' if '_normal_' in name else 'Roughness' if 'roughness' in name else 'Metallic' if 'metallic' in name else None
 if key:
  path=out/'Textures'/(key+'.jpg')
  if not image.packed_file:raise RuntimeError('Missing embedded image '+key)
  path.write_bytes(bytes(image.packed_file.data));image.filepath=str(path);maps[key]={'width':image.size[0],'height':image.size[1]}
if set(maps)!=set(['BaseColor','Normal','Roughness','Metallic']):raise RuntimeError('Incomplete PBR')
for o in bpy.context.scene.objects:o.select_set(False)
arm.select_set(True)
for o in meshes:o.select_set(True)
bpy.context.view_layer.objects.active=arm
bpy.ops.export_scene.fbx(filepath=str(out/'ELF_Warrior.fbx'),use_selection=True,object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,bake_anim=False,path_mode='RELATIVE',apply_scale_options='FBX_SCALE_UNITS',use_armature_deform_only=False)
bpy.ops.wm.save_as_mainfile(filepath=str(r/'LocalProduction/RacialV3/ELF_Warrior_Units.blend'))
report={'heightMeters':1.88,'uniformUnitScale':scale,'maps':maps,'bones':[b.name for b in arm.data.bones],'unweightedVertices':sum(not v.groups for o in meshes for v in o.data.vertices),'maxInfluences':max(len(v.groups) for o in meshes for v in o.data.vertices),'meshCount':len(meshes),'originalsUntouched':True}
(r/'LocalProduction/RacialV3/unity-export.json').write_text(json.dumps(report,indent=2),encoding='utf-8');print('EXPORT '+json.dumps({k:v for k,v in report.items() if k!='bones'}))
