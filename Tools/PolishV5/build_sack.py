import bpy,bmesh,math,json
from pathlib import Path
out=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME\LocalProduction\PolishV5\Props');out.mkdir(parents=True,exist_ok=True)
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
mat=bpy.data.materials.new('V5_Jute');mat.diffuse_color=(.43,.34,.22,1)
verts=[];faces=[];N=24
profile=[(0,.17),(.05,.25),(.20,.30),(.43,.29),(.59,.23),(.65,.10),(.69,.13),(.73,.115)]
for z,r in profile:
 for i in range(N):
  a=i*math.tau/N;rr=r*(1+.035*math.sin(a*7+z*8)+.028*math.sin(a*3))
  verts.append((rr*math.cos(a),rr*.85*math.sin(a),z))
for j in range(len(profile)-1):
 for i in range(N):a=j*N+i;b=j*N+(i+1)%N;faces.append((a,b,b+N,a+N))
faces.extend([tuple(reversed(range(N))),tuple(range((len(profile)-1)*N,len(profile)*N))])
m=bpy.data.meshes.new('Folded jute sack');m.from_pydata(verts,[],faces);m.update()
o=bpy.data.objects.new('Tied grain sack',m);bpy.context.collection.objects.link(o);m.materials.append(mat)
uv=m.uv_layers.new(name='UVMap')
for p in m.polygons:
 p.use_smooth=True
 for k in p.loop_indices:
  idx=m.loops[k].vertex_index;uv.data[k].uv=(idx%N/N,verts[idx][2])
bpy.ops.mesh.primitive_torus_add(major_radius=.105,minor_radius=.012,major_segments=24,minor_segments=8,location=(0,0,.651))
rope=bpy.context.object;rope.name='Rope tie';rope.scale=(1,.85,1);rope.data.materials.append(mat)
bpy.ops.object.select_all(action='SELECT');bpy.context.view_layer.objects.active=o
for item in [o,rope]:
 bm=bmesh.new();bm.from_mesh(item.data);bmesh.ops.recalc_face_normals(bm,faces=bm.faces);bm.to_mesh(item.data);bm.free()
bpy.ops.export_scene.fbx(filepath=str(out/'Aethernia_JuteSack_V5.fbx'),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',global_scale=1,apply_unit_scale=True,bake_anim=False,add_leaf_bones=False,use_mesh_modifiers=True)
bpy.ops.wm.save_as_mainfile(filepath=str(out/'Aethernia_JuteSack_V5.blend'))
print('Original jute sack exported; 384 faces approximately')