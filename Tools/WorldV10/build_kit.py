import bpy,math,random,json
from pathlib import Path
from mathutils import Vector
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
out=root/'LocalProduction/WorldV10/ModularKit';out.mkdir(parents=True,exist_ok=True)
if (out/'WorldV10_Kit.fbx').exists():raise RuntimeError('Preserve authored kit')
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
random.seed(310)
def box(name,loc,size,bevel=.035):
 bpy.ops.mesh.primitive_cube_add(size=1,location=loc);o=bpy.context.object;o.name=name;o.dimensions=size;bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
 if bevel:
  m=o.modifiers.new('Worn edges','BEVEL');m.width=bevel;m.segments=2;bpy.ops.object.modifier_apply(modifier=m.name)
 return o
def join(name,items):
 bpy.ops.object.select_all(action='DESELECT')
 for o in items:o.select_set(True)
 bpy.context.view_layer.objects.active=items[0];bpy.ops.object.join();o=bpy.context.object;o.name=name;bpy.context.scene.cursor.location=(0,0,0);bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
 bpy.ops.object.mode_set(mode='EDIT');bpy.ops.mesh.select_all(action='SELECT');bpy.ops.uv.smart_project(island_margin=.015);bpy.ops.object.mode_set(mode='OBJECT');return o
parts=[]
items=[]
for z in range(6):
 for x in range(5):
  px=-2+x*.8+(z%2)*.20;items.append(box('Masonry', (px,0,z*.48+.24),(.77,.43+random.uniform(-.025,.025),.455),.025))
parts.append(join('Wall_4m',items))
items=[]
for z,r in [(0,.44),(.16,.38),(.36,.31),(2.85,.31),(3.05,.40),(3.22,.46)]:
 bpy.ops.mesh.primitive_cylinder_add(vertices=12,radius=r,depth=.18 if z<.36 or z>2.85 else 2.55,location=(0,0,z if z<.36 or z>2.85 else 1.58));items.append(bpy.context.object)
parts.append(join('Pillar_3m',items))
items=[box('Step',(0,i*.34,.09+i*.18),(2.5,.37,.18),.025) for i in range(6)]
parts.append(join('Stairs_1m',items))
items=[box('Base',(0,0,.16),(1.15,2.25,.32),.08),box('Stone coffin',(0,0,.55),(.95,2,.6),.07),box('Carved lid',(0,0,.94),(1.1,2.18,.20),.06)]
for y in [-.65,0,.65]:items.append(box('Lid rib',(0,y,1.06),(.84,.07,.05),.015))
parts.append(join('Sarcophagus',items))
items=[]
for i in range(15):
 a=math.pi*i/14;loc=(math.cos(a)*1.30,0,2.1+math.sin(a)*1.3);o=box('Voussoir',loc,(.29,.55,.40),.035);o.rotation_euler.y=-a;items.append(o)
for x in [-1.3,1.3]:
 for i in range(5):items.append(box('Pier',(x,0,.21+i*.42),(.43,.58,.40),.035))
parts.append(join('Arch_3m',items))
items=[]
def branch(a,b,r1,r2):
 d=Vector(b)-Vector(a);bpy.ops.mesh.primitive_cone_add(vertices=7,radius1=r1,radius2=r2,depth=d.length,location=(Vector(a)+Vector(b))/2);o=bpy.context.object;o.rotation_euler=d.to_track_quat('Z','Y').to_euler();items.append(o)
branch((0,0,0),(.18,0,2.1),.32,.22);branch((.18,0,2.1),(-.05,.1,4.8),.22,.07)
for a,b in [((.12,0,2.1),(1.6,.2,3.7)),((.1,0,3),(-1.7,-.2,4.1)),((.02,.1,4),(.9,.6,5.2)),((1,.15,3.1),(1.9,-.2,3.55)),((-1,-.1,3.7),(-1.3,.4,4.8))]:branch(a,b,.13,.025)
parts.append(join('DeadTree_5m',items))
items=[box('Altar plinth',(0,0,.2),(1.8,1.1,.4),.06),box('Carved altar',(0,0,.75),(1.45,.85,.8),.05),box('Upper slab',(0,0,1.2),(1.95,1.18,.19),.055)]
for x in [-.6,.6]:items.append(box('Altar rib',(x,-.44,.78),(.13,.1,.68),.02))
parts.append(join('Altar',items))
# Keep every modular mesh at a real metre-scale origin and as separate objects.
for o in parts:o.hide_render=False
bpy.ops.object.select_all(action='SELECT')
bpy.ops.wm.save_as_mainfile(filepath=str(out/'WorldV10_Kit.blend'))
bpy.ops.export_scene.fbx(filepath=str(out/'WorldV10_Kit.fbx'),use_selection=True,add_leaf_bones=False,apply_unit_scale=True,bake_space_transform=False,axis_forward='-Z',axis_up='Y')
(out/'metrics.json').write_text(json.dumps({o.name:sum(len(p.vertices)-2 for p in o.data.polygons) for o in parts},indent=2))
print('Original modular kit:',len(parts),'pieces')
