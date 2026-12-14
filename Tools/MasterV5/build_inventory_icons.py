import bpy,math
from pathlib import Path
from mathutils import Vector
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
out=root/'LocalProduction/MasterV5/InventoryIcons';out.mkdir(exist_ok=True)
def mat(name,color,metal=0,rough=.7):
 m=bpy.data.materials.new(name);m.use_nodes=True;p=m.node_tree.nodes.get('Principled BSDF');p.inputs['Base Color'].default_value=(*color,1);p.inputs['Metallic'].default_value=metal;p.inputs['Roughness'].default_value=rough
 n=m.node_tree.nodes.new('ShaderNodeTexNoise');n.inputs['Scale'].default_value=95;n.inputs['Detail'].default_value=2
 bump=m.node_tree.nodes.new('ShaderNodeBump');bump.inputs['Strength'].default_value=.12;bump.inputs['Distance'].default_value=.006;m.node_tree.links.new(n.outputs['Fac'],bump.inputs['Height']);m.node_tree.links.new(bump.outputs['Normal'],p.inputs['Normal'])
 return m
def apply(o,m):o.data.materials.append(m);return o
def uv(name,at,scale,m):
 bpy.ops.mesh.primitive_uv_sphere_add(segments=24,ring_count=12,location=at);o=bpy.context.object;o.name=name;o.scale=scale;return apply(o,m)
def cyl(name,at,r,depth,m,vertices=24):
 bpy.ops.mesh.primitive_cylinder_add(vertices=vertices,radius=r,depth=depth,location=at);o=bpy.context.object;o.name=name;apply(o,m);bevel=o.modifiers.new('Soft worn edge','BEVEL');bevel.width=.012;bevel.segments=2;o.modifiers.new('Weighted normals','WEIGHTED_NORMAL');return o
def torus(name,at,r,t,m):
 bpy.ops.mesh.primitive_torus_add(major_radius=r,minor_radius=t,major_segments=48,minor_segments=12,location=at);o=bpy.context.object;o.name=name;return apply(o,m)
for item in ['iron-helm','travel-gloves','traveller-boots','bronze-ring']:
 if (out/(item+'.png')).exists():raise RuntimeError('Icon exists, preserve checkpoint')
 bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
 steel=mat('Worn iron',(.22,.25,.27),.8,.4);leather=mat('Brown leather',(.105,.045,.018),0,.67);dark=mat('Dark sole',(.027,.019,.012),0,.85);bronze=mat('Aged bronze',(.31,.17,.055),.7,.45)
 if item=='iron-helm':
  o=uv('Curved iron helmet', (0,0,.28),(.29,.26,.31),steel)
  # Open the lower half: an actual shell with a readable medieval brow and nasal.
  import bmesh
  bm=bmesh.new();bm.from_mesh(o.data);bmesh.ops.delete(bm,geom=[v for v in bm.verts if v.co.z<-.25],context='VERTS');bm.to_mesh(o.data);bm.free();o.modifiers.new('Iron shell thickness','SOLIDIFY').thickness=.025
  rim=torus('Brow rim',(0,0,.205),.268,.016,bronze);rim.scale.y=.92
  nasal=cyl('Nasal guard',(0,-.255,.145),.023,.22,steel,8);nasal.scale.y=.45
  uv('Leather padding',(0,.015,.22),(.25,.22,.14),leather)
 elif item=='traveller-boots':
  for x in [-.13,.13]:
   cyl('Leather boot shaft',(x,0,.34),.10,.43,leather)
   uv('Leather foot',(x,-.055,.10),(.11,.20,.10),leather);uv('Thick sole',(x,-.055,.035),(.115,.21,.04),dark)
   torus('Folded cuff',(x,0,.55),.10,.023,leather)
   strap=torus('Boot strap',(x,0,.28),.103,.012,dark);strap.scale.y=.9
   for y in [-.1,-.06,-.02]:uv('Lace',(x,y,.19),(.055,.007,.007),dark)
 elif item=='travel-gloves':
  for x in [-.17,.17]:
   palm=uv('Leather glove palm',(x,0,.28),(.115,.06,.13),leather)
   for i in range(4):
    finger=cyl('Glove finger',(x+(i-1.5)*.047,0,.45),.023,.19-(abs(i-1.5)*.02),leather,16)
    torus('Finger seam',(x+(i-1.5)*.047,0,.44),.023,.004,dark)
   thumb=cyl('Glove thumb',(x+(.13 if x>0 else -.13),-.015,.29),.032,.16,leather,16);thumb.rotation_euler[1]=.7 if x>0 else -.7
   cuff=cyl('Wrist cuff',(x,0,.14),.095,.13,leather,24);cuff.scale.y=.68
 else:
  ring=torus('Bronze ring',(0,0,.18),.23,.047,bronze);ring.rotation_euler[0]=math.radians(65)
  for i in range(8):
   a=2*math.pi*i/8;uv('Engraved stud',(.23*math.cos(a),.09*math.sin(a),.18+.20*math.sin(a)),(.015,.015,.015),steel)
 for o in bpy.context.scene.objects:
  if o.type=='MESH':
   for p in o.data.polygons:p.use_smooth=True
 centre=Vector((0,0,.30));bpy.ops.object.camera_add(location=(1.2,-1.7,1.25));cam=bpy.context.object;cam.rotation_euler=(centre-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.type='ORTHO';cam.data.ortho_scale=.86;bpy.context.scene.camera=cam
 for pos,power,size in [((0,-2,3),180,2),((2,1,2),120,2)]:
  bpy.ops.object.light_add(type='AREA',location=pos);o=bpy.context.object;o.data.energy=power;o.data.size=size;o.rotation_euler=(centre-o.location).to_track_quat('-Z','Y').to_euler()
 scene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.samples=24;scene.render.resolution_x=256;scene.render.resolution_y=256;scene.render.resolution_percentage=100;scene.render.film_transparent=True;scene.world.color=(.16,.16,.16);scene.render.image_settings.file_format='PNG';scene.render.filepath=str(out/(item+'.png'));bpy.ops.wm.save_as_mainfile(filepath=str(out/(item+'.blend')));bpy.ops.render.render(write_still=True)
 print('Original icon rendered '+item,flush=True)
