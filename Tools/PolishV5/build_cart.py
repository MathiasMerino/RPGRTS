import bpy,math
from mathutils import Vector
from pathlib import Path
out=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME\LocalProduction\PolishV5\Props')
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
for n,c in [('V5_Oak',(.25,.13,.065,1)),('V5_Iron',(.2,.22,.24,1))]:
 m=bpy.data.materials.new(n);m.diffuse_color=c
def box(n,at,size,mat='V5_Oak'):
 bpy.ops.mesh.primitive_cube_add(size=1,location=at);o=bpy.context.object;o.name=n;o.scale=size;bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);o.data.materials.append(bpy.data.materials[mat]);mod=o.modifiers.new('Soft worn edges','BEVEL');mod.width=.006;mod.segments=2;o.modifiers.new('Weighted normals','WEIGHTED_NORMAL');return o
def beam(n,a,b,width,mat='V5_Oak'):
 a,b=Vector(a),Vector(b);o=box(n,(a+b)/2,(width,width,(b-a).length),mat);o.rotation_euler=(b-a).to_track_quat('Z','Y').to_euler();return o
for i in range(7):box('Oak floorboard '+str(i),(0,-.63+i*.21,.51),(1.68,.198,.075))
for side in [-1,1]:
 for z in [.69,.88,1.07]:box('Oak side plank',(0,side*.72,z),(1.74,.065,.17))
 for x in [-.82,.82]:box('Oak upright',(x,side*.72,.83),(.075,.075,.73))
 beam('Oak drawbar',(-.25,side*.62,.59),(2.05,side*.47,.46),.075)
for z in [.69,.88,1.07]:box('Oak tailboard',(-.84,0,z),(.065,1.38,.17))
for side in [-1,1]:
 y=side*.86
 for mat,radius,minor in [('V5_Oak',.38,.048),('V5_Iron',.42,.018)]:
  bpy.ops.mesh.primitive_torus_add(major_radius=radius,minor_radius=minor,major_segments=32,minor_segments=8,location=(-.17,y,.44),rotation=(math.pi/2,0,0));o=bpy.context.object;o.name='Iron wheel tire' if mat=='V5_Iron' else 'Oak wheel rim';o.data.materials.append(bpy.data.materials[mat])
 for i in range(12):
  t=i*math.tau/12;beam('Oak wheel spoke',(-.17,y,.44),(-.17+.36*math.cos(t),y,.44+.36*math.sin(t)),.034)
 bpy.ops.mesh.primitive_cylinder_add(vertices=24,radius=.09,depth=.19,location=(-.17,y,.44),rotation=(math.pi/2,0,0));o=bpy.context.object;o.name='Iron wheel hub';o.data.materials.append(bpy.data.materials['V5_Iron'])
beam('Iron axle',(-.17,-.98,.44),(-.17,.98,.44),.07,'V5_Iron')
bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.fbx(filepath=str(out/'Aethernia_Handcart_V5.fbx'),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',global_scale=1,apply_unit_scale=True,bake_anim=False,add_leaf_bones=False)
bpy.ops.wm.save_as_mainfile(filepath=str(out/'Aethernia_Handcart_V5.blend'))
print('Original medieval handcart exported, dimensions 2.93x1.96x1.20m')
