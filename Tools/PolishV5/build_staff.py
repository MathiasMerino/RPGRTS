import bpy,math,bmesh
from pathlib import Path
out=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME\LocalProduction\PolishV5\Weapons')
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
for name,color,metal,rough in [('V5_DarkOak',(.22,.12,.055,1),0,.8),('V5_Leather',(.12,.055,.025,1),0,.7),('V5_Steel',(.32,.35,.38,1),.8,.35)]:
 m=bpy.data.materials.new(name);m.diffuse_color=color
def cyl(name,r,depth,z,mat,verts=16):
 bpy.ops.mesh.primitive_cylinder_add(vertices=verts,radius=r,depth=depth,location=(0,0,z))
 o=bpy.context.object;o.name=name;o.data.materials.append(bpy.data.materials[mat])
 for p in o.data.polygons:p.use_smooth=len(p.vertices)==4
 return o
cyl('Dark oak staff shaft',.019,1.60,-.15,'V5_DarkOak')
cyl('Leather staff grip',.024,.23,0,'V5_Leather')
for z in [-.125,.125,.64,-.94]:cyl('Forged staff collar',.027,.024,z,'V5_Steel',24)
for i in range(12):cyl('Grip leather winding',.025,.006,-.11+i*.02,'V5_Leather')
bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.fbx(filepath=str(out/'Aethernia_StaffShaft_V5.fbx'),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',global_scale=1,apply_unit_scale=True,bake_anim=False,add_leaf_bones=False)
bpy.ops.wm.save_as_mainfile(filepath=str(out/'Aethernia_StaffShaft_V5.blend'))
print('Staff shaft: native Tripo crystal will be reused, no generation')
