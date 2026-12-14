import bpy,math,json
from pathlib import Path
from mathutils import Vector
out=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME\LocalProduction\VisualProduction06\IconProps');out.mkdir(exist_ok=True)
def clear():
 bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
def mat(name,color,metal=0,rough=.7):
 m=bpy.data.materials.get(name) or bpy.data.materials.new(name);m.diffuse_color=(*color,1);m.use_nodes=True;p=m.node_tree.nodes.get('Principled BSDF');p.inputs['Base Color'].default_value=(*color,1);p.inputs['Metallic'].default_value=metal;p.inputs['Roughness'].default_value=rough;return m
linen=mat('VP6_Linen',(.61,.53,.38));leather=mat('VP6_Leather',(.18,.08,.035));bronze=mat('VP6_Bronze',(.48,.30,.12),.75,.35);stone=mat('VP6_Ore',(.19,.23,.25),.65,.45);purple=mat('VP6_Umbral',(.19,.07,.25),.3,.24);paper=mat('VP6_Paper',(.73,.64,.45));bread=mat('VP6_Bread',(.49,.24,.08));iron=mat('VP6_Steel',(.30,.34,.36),.8,.3)
def meshmat(o,m):
 o.data.materials.append(m);return o
def sphere(name,at,scale,m):
 bpy.ops.mesh.primitive_uv_sphere_add(segments=24,ring_count=12,location=at);o=bpy.context.object;o.name=name;o.scale=scale;meshmat(o,m)
 for p in o.data.polygons:p.use_smooth=True
 return o
def cyl(name,r,d,at,m):
 bpy.ops.mesh.primitive_cylinder_add(vertices=32,radius=r,depth=d,location=at);o=bpy.context.object;o.name=name;meshmat(o,m);be=o.modifiers.new('Soft edges','BEVEL');be.width=.005;be.segments=2;return o
def cube(name,at,size,m):
 bpy.ops.mesh.primitive_cube_add(size=1,location=at);o=bpy.context.object;o.name=name;o.scale=size;bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);meshmat(o,m);be=o.modifiers.new('Rounded seams','BEVEL');be.width=.018;be.segments=3;return o
def rope(name,coords,m,width=.012):
 c=bpy.data.curves.new(name,'CURVE');c.dimensions='3D';c.bevel_depth=width;c.bevel_resolution=3;s=c.splines.new('BEZIER');s.bezier_points.add(len(coords)-1)
 for p,co in zip(s.bezier_points,coords):p.co=co;p.handle_left_type=p.handle_right_type='AUTO'
 o=bpy.data.objects.new(name,c);bpy.context.collection.objects.link(o);o.data.materials.append(m);return o
def export(id):
 bpy.ops.object.select_all(action='SELECT');bpy.ops.object.convert(target='MESH')
 bpy.ops.export_scene.fbx(filepath=str(out/(id+'.fbx')),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,bake_anim=False,add_leaf_bones=False)
 bpy.ops.wm.save_as_mainfile(filepath=str(out/(id+'.blend')))
clear()
sphere('Field bread',(-.12,0,.08),(.20,.11,.08),bread);sphere('Leather waterskin',(.14,0,.13),(.11,.08,.17),leather)
cyl('Waterskin neck',.033,.06,(.14,0,.32),leather)
rope('Bread score one',[(-.22,-.05,.14),(-.14,0,.159),(-.06,.05,.14)],paper,.005)
export('ration')
clear()
for at in [(-.12,0,.07),(.10,0,.07),(0,0,.18)]:
 cyl('Layered linen bandage',.085,.10,at,linen)
 bpy.ops.mesh.primitive_torus_add(major_radius=.035,minor_radius=.014,major_segments=24,minor_segments=8,location=(at[0],at[1],at[2]+.056));meshmat(bpy.context.object,paper)
export('weighted-wraps')
clear()
for j in range(3):
 cube('Folded travelling cloth',(0,0,.05+j*.06),(.37,.28,.065),linen)
 for x in [-.15,.15]:rope('Seam',[(x,-.13,.08+j*.06),(x,0,.086+j*.06),(x,.13,.08+j*.06)],paper,.003)
export('cloth')
clear()
# A torso garment prop for its inventory miniature; not a replacement character mesh.
sphere('Padded leather cuirass',(0,0,.26),(.24,.12,.27),leather)
cube('Hem', (0,0,.055),(.42,.20,.08),leather)
for x in [-.17,.17]:rope('Shoulder strap',[(x,0,.29),(x,-.05,.52),(x,.07,.49),(x,.09,.30)],leather,.026)
for z in [.17,.28,.39]:rope('Stitched front seam',[(-.19,-.085,z),(0,-.126,z),(.19,-.085,z)],linen,.003)
for z in [.15,.39]:cube('Bronze buckle',(.05,-.125,z),(.05,.016,.04),bronze)
export('reinforced-vest')
clear()
for at,sc in [((-.1,0,.10),(.16,.12,.12)),((.12,.03,.13),(.12,.10,.13)),((0,-.05,.24),(.10,.09,.14))]:
 bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=1,location=at);o=bpy.context.object;o.scale=sc;meshmat(o,stone)
export('forge-ore')
clear()
for at,scale in [((0,0,.18),(.09,.08,.28)),((-.10,.0,.10),(.06,.06,.15)),((.09,.03,.1),(.05,.05,.13))]:
 bpy.ops.mesh.primitive_cone_add(vertices=6,radius1=1,radius2=0,depth=2,location=at);o=bpy.context.object;o.scale=scale;meshmat(o,purple)
export('umbral-shard')
clear()
o=cyl('Rolled parchment',.055,.38,(0,0,.07),paper);o.rotation_euler=(0,math.pi/2,0)
cube('Document', (0,0,.04),(.34,.25,.02),paper);sphere('Wax seal',(0,-.06,.07),(.035,.035,.01),bronze)
export('frontier-dispatch')
clear()
rope('Yew bow',[(0,0,-.42),(-.10,0,-.20),(-.13,0,0),(-.10,0,.20),(0,0,.42)],leather,.023)
rope('Bow string',[(0,0,-.42),(.012,0,0),(0,0,.42)],linen,.004)
cyl('Bow grip',.027,.16,(-.13,0,0),leather)
export('field-bow')
clear()
for i in range(4):
 o=cyl('Stamped gold coin',.075,.015,((i%2)*.09,(i//2)*.075,.02+i*.014),bronze)
export('gold')
clear()
for z in [.07,.18]:
 o=cyl('Firewood log',.065,.39,(0,0,z),leather);o.rotation_euler=(0,math.pi/2,0)
export('wood')
print('10 original prop sources exported for UI rendering')
