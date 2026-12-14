import bpy,bmesh,math,json
from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
out=root/'LocalProduction/PolishV5/Weapons';out.mkdir(parents=True,exist_ok=True)
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
mats={}
for name,color,metal,rough in [('V5_Steel',(.32,.35,.38,1),.85,.32),('V5_Leather',(.12,.055,.025,1),0,.7),('V5_DarkOak',(.22,.12,.055,1),0,.8)]:
 m=bpy.data.materials.new(name);m.diffuse_color=color;m.use_nodes=True;bs=m.node_tree.nodes.get('Principled BSDF');bs.inputs['Base Color'].default_value=color;bs.inputs['Metallic'].default_value=metal;bs.inputs['Roughness'].default_value=rough;mats[name]=m
def material(obj,name):
 obj.data.materials.append(mats[name])
def bevel(obj,width=.002,segments=2):
 mod=obj.modifiers.new('Crafted edge bevel','BEVEL');mod.width=width;mod.segments=segments
 mod=obj.modifiers.new('Weighted surface normals','WEIGHTED_NORMAL')
def mesh(name,verts,faces,mat):
 data=bpy.data.meshes.new(name);data.from_pydata(verts,[],faces);data.update()
 obj=bpy.data.objects.new(name,data);bpy.context.collection.objects.link(obj);material(obj,mat)
 uv=data.uv_layers.new(name='UVMap')
 for loop in data.loops:
  v=data.vertices[loop.vertex_index].co;uv.data[loop.index].uv=(v.x*3+.5,v.z*3+.5)
 return obj
def cylinder(name,radius,depth,at,mat):
 bpy.ops.mesh.primitive_cylinder_add(vertices=24,radius=radius,depth=depth,location=at);obj=bpy.context.object;obj.name=name;material(obj,mat);bevel(obj);return obj
def export(name,objects):
 bpy.ops.object.select_all(action='DESELECT')
 for o in objects:o.select_set(True)
 bpy.context.view_layer.objects.active=objects[0]
 bpy.ops.object.convert(target='MESH');objects=list(bpy.context.selected_objects)
 for o in objects:
  bm=bmesh.new();bm.from_mesh(o.data);bmesh.ops.recalc_face_normals(bm,faces=bm.faces);bm.to_mesh(o.data);bm.free()
 bpy.ops.export_scene.fbx(filepath=str(out/(name+'.fbx')),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',global_scale=1,apply_unit_scale=True,bake_anim=False,add_leaf_bones=False,path_mode='AUTO',use_mesh_modifiers=True)
 return sum(len(o.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh().polygons) for o in objects if o.type=='MESH')
sword=[]
v=[];faces=[]
for z,w,d in [(.11,.024,.005),(.17,.028,.005),(.65,.021,.004),(.83,.014,.003),(.91,0,.001)]:
 v.extend([(w,0,z),(0,-d,z),(-w,0,z),(0,d,z)])
for i in range(4):
 for j in range(4):a=i*4+j;b=i*4+(j+1)%4;faces.append((a,b,b+4,a+4))
faces.extend([(0,3,2,1),(16,17,18,19)])
blade=mesh('Forged lozenge blade',v,faces,'V5_Steel');bevel(blade,.0008,2);sword.append(blade)
sword.append(cylinder('Leather wrapped grip',.017,.18,(0,0,0),'V5_Leather'))
for z in [-.095,.095]:sword.append(cylinder('Grip steel collar',.020,.016,(0,0,z),'V5_Steel'))
bpy.ops.mesh.primitive_uv_sphere_add(segments=20,ring_count=12,radius=.029,location=(0,0,-.127));pom=bpy.context.object;pom.name='Steel pommel';pom.scale=(1,.8,1);material(pom,'V5_Steel');sword.append(pom)
curve=bpy.data.curves.new('Swept cross guard','CURVE');curve.dimensions='3D';curve.bevel_depth=.009;curve.bevel_resolution=3
spline=curve.splines.new('BEZIER');spline.bezier_points.add(4)
for b,co in zip(spline.bezier_points,[(-.115,0,.085),(-.065,0,.112),(0,0,.12),(.065,0,.112),(.115,0,.085)]):b.co=co;b.handle_left_type=b.handle_right_type='AUTO'
guard=bpy.data.objects.new('Forged swept guard',curve);bpy.context.collection.objects.link(guard);material(guard,'V5_Steel');sword.append(guard)
sword_polys=export('Aethernia_Sword_V5',sword)
shield=[]
radius=.30
for i in range(7):
 a=-radius+i*(2*radius/7)+.0018;b=-radius+(i+1)*(2*radius/7)-.0018;xs=[a,(a+b)/2,b]
 outline=[(x,math.sqrt(max(0,radius*radius-x*x))) for x in xs]+[(x,-math.sqrt(max(0,radius*radius-x*x))) for x in reversed(xs)]
 verts=[(x,y,z) for y in [-.02,.02] for x,z in outline];n=len(outline);fs=[tuple(reversed(range(n))),tuple(range(n,n*2))]
 for j in range(n):fs.append((j,(j+1)%n,(j+1)%n+n,j+n))
 plank=mesh('Oak plank '+str(i+1),verts,fs,'V5_DarkOak');bevel(plank,.002,2);shield.append(plank)
bpy.ops.mesh.primitive_torus_add(major_radius=.293,minor_radius=.016,major_segments=48,minor_segments=8,rotation=(math.pi/2,0,0));rim=bpy.context.object;rim.name='Iron shield rim';material(rim,'V5_Steel');shield.append(rim)
bpy.ops.mesh.primitive_uv_sphere_add(segments=24,ring_count=12,radius=.078,location=(0,-.034,0));boss=bpy.context.object;boss.name='Domed shield boss';boss.scale=(1,.46,1);material(boss,'V5_Steel');shield.append(boss)
for i in range(16):
 t=i*math.tau/16;bpy.ops.mesh.primitive_uv_sphere_add(segments=8,ring_count=4,radius=.006,location=(.274*math.cos(t),-.027,.274*math.sin(t)));o=bpy.context.object;o.name='Iron rivet';material(o,'V5_Steel');shield.append(o)
for x in [-.075,.075]:
 bpy.ops.mesh.primitive_cube_add(size=1,location=(x,.05,0));o=bpy.context.object;o.name='Back leather brace';o.scale=(.027,.025,.15);material(o,'V5_Leather');bevel(o,.005,3);shield.append(o)
shield_polys=export('Aethernia_Shield_V5',shield)
bpy.ops.wm.save_as_mainfile(filepath=str(out/'Aethernia_Weapon_Kit_V5.blend'))
(out/'manifest.json').write_text(json.dumps({'original_geometry':True,'sword_meters':1.066,'shield_diameter_meters':.618,'sword_polygons_before_triangulation':sword_polys,'shield_polygons_before_triangulation':shield_polys,'credits':0},indent=2))
print('V5_WEAPONS_EXPORTED',sword_polys,shield_polys)
