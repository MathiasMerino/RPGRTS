import bpy, json, math, sys
from mathutils import Vector
from pathlib import Path
args=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
jobs={j['key']:j for j in json.load(open(root/'LocalTools/CharacterDerived26/jobs.json'))}
out=root/'ProyectoRPGRTS/Assets/LocalOnly/Tripo/DerivedRaces26'
out.mkdir(parents=True,exist_ok=True)
variants=[(race,cls,key) for race in ['elf','dwarf'] for cls,key in [('warrior','WarriorHuman'),('monk','MonkHuman'),('mage','MageHuman')]]+[('human','guard','VillagerMan')]
if args:variants=[v for v in variants if f'{v[0]}_{v[1]}' in args]
for race,cls,key in variants:
 name=f'{race}_{cls}';dest=out/name/(name+'.fbx')
 if dest.exists() and "--refresh-pilot" not in args:print('EXISTS',name,flush=True);continue
 dest.parent.mkdir(exist_ok=True)
 bpy.ops.wm.read_factory_settings(use_empty=True)
 j=jobs[key];bpy.ops.import_scene.fbx(filepath=j['source'],use_anim=False)
 meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
 arm=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE')
 for o in [arm]+meshes:
  if o.animation_data:o.animation_data_clear()
 coords=[o.matrix_world@v.co for o in meshes for v in o.data.vertices]
 low=min(v.z for v in coords);height=max(v.z for v in coords)-low
 mapping={m['humanName']:m['boneName'] for m in j['map']}
 hips=arm.matrix_world@arm.data.bones[mapping['Hips']].head_local
 base_scale=1.8/height
 def deform(p):
  n=(p.z-low)/height
  if race=='dwarf':anchors=[(0,0),(.5,.33),(.83,.60),(1,.75)];wide=1.24 if n<.84 else 1.14;deep=1.16
  elif race=='elf':anchors=[(0,0),(.5,.54),(.83,.87),(1,1.045)];wide=.94 if n<.84 else .92;deep=.97
  else:anchors=[(0,0),(1,1)];wide=deep=1.
  a,b=anchors[-2],anchors[-1]
  for aa,bb in zip(anchors,anchors[1:]):
   if n<=bb[0]:a,b=aa,bb;break
  z=a[1]+(n-a[0])/(b[0]-a[0])*(b[1]-a[1])
  return Vector(((p.x-hips.x)*base_scale*wide,(p.y-hips.y)*base_scale*deep,z*1.8))
 # Preserve weights/UVs. Deform BOTH rest skeleton and surface consistently in world metres.
 for o in meshes:
  inv=o.matrix_world.inverted()
  for v in o.data.vertices:v.co=inv@deform(o.matrix_world@v.co)
 bpy.context.view_layer.objects.active=arm
 bpy.ops.object.mode_set(mode='EDIT')
 inv=arm.matrix_world.inverted()
 rest={b.name:(arm.matrix_world@b.head.copy(),arm.matrix_world@b.tail.copy()) for b in arm.data.edit_bones}
 for bone in arm.data.edit_bones:
  head=deform(rest[bone.name][0]);tail=deform(rest[bone.name][1])
  bone.head=inv@head;bone.tail=inv@tail
 bpy.ops.object.mode_set(mode='OBJECT')
 def bonepos(h):return arm.matrix_world@arm.data.bones[mapping[h]].head_local
 forward=bonepos('LeftToes')-bonepos('LeftFoot');forward.z=0
 if forward.length<.001:forward=Vector((0,-1,0))
 forward.normalize()
 head=bonepos('Head');body=meshes[0];skin=body.data.materials[0] if body.data.materials else bpy.data.materials.new('ExistingSkin')
 # Existing UV skin patch near the ear avoids new duplicate skin textures.
 uv=(.5,.5);near=10.
 if body.data.uv_layers.active:
  for loop in body.data.loops:
   p=body.matrix_world@body.data.vertices[loop.vertex_index].co
   distance=(p-(head+forward*.12+Vector((.075,0,.075)))).length
   if distance<near:near=distance;uv=tuple(body.data.uv_layers.active.data[loop.index].uv)
 def part(label,verts,faces,human,material=skin,patch=False):
  mesh=bpy.data.meshes.new(label);mesh.from_pydata(verts,[],faces);mesh.update()
  obj=bpy.data.objects.new(label,mesh);bpy.context.collection.objects.link(obj);mesh.materials.append(material)
  group=obj.vertex_groups.new(name=mapping[human]);group.add(list(range(len(verts))),1,'REPLACE')
  mod=obj.modifiers.new('Existing humanoid skin','ARMATURE');mod.object=arm
  layer=mesh.uv_layers.new(name='UVMap')
  for poly in mesh.polygons:
   poly.use_smooth=True
   for li in poly.loop_indices:layer.data[li].uv=uv if patch else ((li%3)/2,(li//3)%2)
  return obj
 if race=='elf':
  for side in [-1,1]:
   center=head+Vector((side*.102,0,.085))
   verts=[center+Vector((0,-.025,-.022)),center+Vector((0,.025,-.018)),center+Vector((side*.065,.005,.035)),center+Vector((side*.036,-.021,.012)),center+Vector((side*.036,.018,.012)),center+Vector((side*.025,0,.01))]
   part('PointedEar_L' if side<0 else 'PointedEar_R',verts,[(0,3,2),(0,2,1),(1,2,4),(0,1,5),(1,4,5),(4,2,3),(3,5,4),(0,5,3)],'Head',patch=True)
 if race=='dwarf':
  hair=bpy.data.materials.new('Aethernia_FacialHair');hair.diffuse_color=(.12,.055,.025,1)
  # Rounded jaw-following tufts, tapered in depth and width instead of a flat panel.
  verts=[];faces=[]
  for strand in range(13):
   ratio=(strand-6)/6; x=ratio*.083
   top=head+Vector((x,-.132+.04*abs(ratio),-.018+.04*abs(ratio)**1.5))
   length=.06+.135*(1-abs(ratio)**1.2); n=len(verts)
   for ring in range(5):
    t=ring/4; radius=(.011+.005*math.sin(t*math.pi))*(1-t*.88)
    center=top+Vector((-x*.16*t,-.018*math.sin(t*math.pi),-length*t))
    for side in range(8):
     theta=side*math.tau/8
     verts.append(center+Vector((math.cos(theta)*radius,math.sin(theta)*radius*.70,0)))
   for ring in range(4):
    for side in range(8):
     i=n+ring*8+side; nxt=n+ring*8+(side+1)%8
     faces.append((i,nxt,nxt+8,i+8))
  part('Dwarf_layered_beard',verts,faces,'Head',hair)
 if cls=='guard':
  steel=bpy.data.materials.new('Aethernia_GuardSteel');steel.diffuse_color=(.20,.22,.23,1)
  leather=bpy.data.materials.new('Aethernia_GuardLeather');leather.diffuse_color=(.19,.085,.035,1)
  # Helmet cap with open face; no body/face replacement.
  vs=[];fs=[]
  for level,rad in [(0,.115),(.075,.105),(.14,.035)]:
   for i in range(16):
    a=i*math.tau/16;vs.append(head+Vector((math.cos(a)*rad,math.sin(a)*rad,level+.12)))
  for row in range(2):
   for i in range(16):a=row*16+i;b=row*16+(i+1)%16;fs.append((a,b,b+16,a+16))
  part('Village_guard_helmet',vs,fs,'Head',steel)
  chest=bonepos('Chest');vs=[];fs=[]
  for z,rx,ry in [(-.19,.18,.115),(.05,.235,.145),(.17,.195,.12)]:
   for i in range(12):
    a=i*math.tau/12;vs.append(chest+Vector((math.cos(a)*rx,math.sin(a)*ry,z)))
  for row in range(2):
   for i in range(12):a=row*12+i;b=row*12+(i+1)%12;fs.append((a,b,b+12,a+12))
  part('Village_guard_leather_jerkin',vs,fs,'Chest',leather)
  hand=bonepos('LeftHand');vs=[hand+forward*.07]
  for i in range(16):
   a=i*math.tau/16;vs.append(hand+forward*.09+Vector((math.cos(a)*.24,0,math.sin(a)*.24)))
  fs=[(0,1+i,1+(i+1)%16) for i in range(16)]
  part('Village_guard_buckler',vs,fs,'LeftHand',steel)
 # Export only geometry/rig, no regenerated animations or copied texture libraries.
 bpy.ops.object.select_all(action='DESELECT')
 for o in bpy.context.scene.objects:
  if o.type in {'ARMATURE','MESH'}:o.select_set(True)
 bpy.context.view_layer.objects.active=arm
 bpy.ops.export_scene.fbx(filepath=str(dest),use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=False,apply_unit_scale=True,apply_scale_options='FBX_SCALE_UNITS',axis_forward='-Z',axis_up='Y',path_mode='STRIP',use_mesh_modifiers=True)
 result={'name':name,'source':j['source'],'method':'Blender rest-skeleton and weighted mesh derivation','sourceHeight':height,'heightMeters':1.8*(.75 if race=='dwarf' else 1.045 if race=='elf' else 1),'ears':race=='elf','layeredBeard':race=='dwarf','guardEquipment':cls=='guard','originalsUnchanged':True}
 (dest.parent/'derivation.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
 print('DERIVED',json.dumps(result),flush=True)
