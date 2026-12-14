import bpy,bmesh,json,math,statistics,time
from pathlib import Path
from mathutils import Vector,Matrix
from mathutils.bvhtree import BVHTree
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
source=root/'LocalProduction/CharacterV6/QualityPilot/ORC_Warrior_HighReview_PBR_Review.blend'
out=root/'LocalProduction/CharacterV6/QualityPilot/ORC_Warrior_Optimized'
if out.exists():raise RuntimeError('Preserve optimized checkpoint')
out.mkdir();started=time.time();bpy.ops.wm.open_mainfile(filepath=str(source))
highs=[o for o in bpy.context.scene.objects if o.type=='MESH']
assert len(highs)==1,'Inspect multi-mesh before retopology'
high=highs[0];high.name='ORC_Warrior_High_Preserved';bpy.context.view_layer.objects.active=high
bpy.ops.object.select_all(action='DESELECT');high.select_set(True);bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
# Bake in source coordinates; convert both exports identically only after baking.
source_material=high.data.materials[0]
low=high.copy();low.data=high.data.copy();bpy.context.collection.objects.link(low);low.name='ORC_Warrior_Retopo'
bpy.ops.object.select_all(action='DESELECT');low.select_set(True);bpy.context.view_layer.objects.active=low
pre=low.modifiers.new('Quadriflow input acceleration','DECIMATE');pre.ratio=min(1,240000/len(low.data.polygons));pre.use_collapse_triangulate=True;bpy.ops.object.modifier_apply(modifier=pre.name)
bm=bmesh.new();bm.from_mesh(low.data);bmesh.ops.remove_doubles(bm,verts=list(bm.verts),dist=.000002);bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));nonmanifold=sum(not e.is_manifold for e in bm.edges);bm.to_mesh(low.data);bm.free()
bpy.ops.wm.save_as_mainfile(filepath=str(out/'RetopoInput_Checkpoint.blend'))
before=len(low.data.polygons)
res=bpy.ops.object.quadriflow_remesh(use_mesh_symmetry=False,use_preserve_sharp=True,use_preserve_boundary=True,preserve_attributes=False,smooth_normals=False,mode='FACES',target_faces=30000,seed=0)
if 'FINISHED' not in res or len(low.data.polygons)>=before:raise RuntimeError('Quadriflow failed; inspect checkpoint, do not silently accept decimation')
quad_faces=len(low.data.polygons)
for f in low.data.polygons:f.use_smooth=True
shrink=low.modifiers.new('Preserve original surface','SHRINKWRAP');shrink.target=high;shrink.wrap_method='NEAREST_SURFACEPOINT';shrink.offset=0;bpy.ops.object.modifier_apply(modifier=shrink.name)
bpy.ops.object.mode_set(mode='EDIT');bpy.ops.mesh.select_all(action='SELECT');bpy.ops.uv.smart_project(angle_limit=math.radians(66),island_margin=.008,area_weight=0,correct_aspect=True,scale_to_bounds=False);bpy.ops.object.mode_set(mode='OBJECT')
tri=low.modifiers.new('Game triangles','TRIANGULATE');tri.keep_custom_normals=True;bpy.ops.object.modifier_apply(modifier=tri.name)
# Real high-surface deviation samples include centroids and vertices, in metres.
bvh=BVHTree.FromPolygons([v.co for v in high.data.vertices],[p.vertices[:] for p in high.data.polygons],all_triangles=True)
points=[v.co.copy() for v in low.data.vertices[::max(1,len(low.data.vertices)//4000)]]+[p.center.copy() for p in low.data.polygons[::max(1,len(low.data.polygons)//4000)]]
dist=sorted(bvh.find_nearest(p)[3] for p in points)
metrics={'source_triangles':len(high.data.polygons),'quad_faces_before_triangulation':quad_faces,'triangles':len(low.data.polygons),'vertices':len(low.data.vertices),'input_nonmanifold_edges':nonmanifold,'sample_count':len(dist),'surface_error_p95_m':dist[int(len(dist)*.95)],'surface_error_max_m':max(dist),'uv_layers':len(low.data.uv_layers),'method':'Quadriflow -> shrinkwrap -> new UV -> triangulate -> selected-to-active PBR/normal bake'}
(out/'geometry-metrics.json').write_text(json.dumps(metrics,indent=2),encoding='utf-8')
if metrics['surface_error_p95_m']>.006 or metrics['surface_error_max_m']>.04:raise RuntimeError('Surface preservation threshold exceeded; inspect before baking')
# Static UV/material high-low checkpoint, before paid rigging.
scene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.samples=16;device='CPU'
try:
 pref=bpy.context.preferences.addons['cycles'].preferences;pref.compute_device_type='CUDA';pref.get_devices()
 for d in pref.devices:d.use=d.type=='CUDA'
 if any(d.use for d in pref.devices):scene.cycles.device='GPU';device='CUDA'
except Exception as ex:print('GPU unavailable, CPU fallback: '+type(ex).__name__)
scene.render.bake.use_selected_to_active=True;scene.render.bake.cage_extrusion=.008;scene.render.bake.max_ray_distance=.035;scene.render.bake.margin=12
lowmat=bpy.data.materials.new('ORC_Warrior_Baked_PBR');lowmat.use_nodes=True;low.data.materials.clear();low.data.materials.append(lowmat)
for f in low.data.polygons:f.material_index=0
target=lowmat.node_tree.nodes.new('ShaderNodeTexImage')
nodes=source_material.node_tree.nodes;links=source_material.node_tree.links;bsdf=nodes.get('Principled BSDF');output=nodes.get('Material Output');original_surface=output.inputs['Surface'].links[0].from_socket
emission=nodes.new('ShaderNodeEmission');emission.inputs['Strength'].default_value=1
def select():
 bpy.ops.object.select_all(action='DESELECT');high.select_set(True);low.select_set(True);bpy.context.view_layer.objects.active=low
def bake(role,kind,size=4096,source_socket=None):
 image=bpy.data.images.new(role,width=size,height=size,alpha=True);image.colorspace_settings.name='sRGB' if role=='BaseColor' else 'Non-Color'
 target.image=image;lowmat.node_tree.nodes.active=target
 if source_socket is not None:
  links.new(source_socket,emission.inputs['Color']);links.new(emission.outputs['Emission'],output.inputs['Surface'])
 else:links.new(original_surface,output.inputs['Surface'])
 select();bpy.ops.object.bake(type=kind,use_selected_to_active=True,normal_space='TANGENT',normal_r='POS_X',normal_g='POS_Y',normal_b='POS_Z')
 image.filepath_raw=str(out/(role+'.png'));image.file_format='PNG';image.save()
 print('Baked '+role,flush=True);return image
maps={}
for role,socket in [('BaseColor','Base Color'),('Metallic','Metallic'),('Roughness','Roughness')]:
 maps[role]=bake(role,'EMIT',source_socket=bsdf.inputs[socket].links[0].from_socket)
maps['Normal']=bake('Normal','NORMAL')
maps['AO']=bake('AO','AO',2048)
links.new(original_surface,output.inputs['Surface'])
# Real baked materials on the optimized body, not the source material.
ln=lowmat.node_tree.nodes;ll=lowmat.node_tree.links;lb=ln.get('Principled BSDF')
for role,socket in [('BaseColor','Base Color'),('Metallic','Metallic'),('Roughness','Roughness'),('Normal','Normal')]:
 node=ln.new('ShaderNodeTexImage');node.image=maps[role]
 if role=='Normal':
  normal=ln.new('ShaderNodeNormalMap');ll.new(node.outputs['Color'],normal.inputs['Color']);ll.new(normal.outputs['Normal'],lb.inputs['Normal'])
 else:ll.new(node.outputs['Color'],lb.inputs[socket])
# Blender -Y is the visual forward. Export high and low under exactly the same correction.
rotation=Matrix.Rotation(-math.pi/2,4,'Z')
for obj in [high,low]:
 obj.matrix_world=rotation@obj.matrix_world
 bpy.ops.object.select_all(action='DESELECT');obj.select_set(True);bpy.context.view_layer.objects.active=obj;bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
 path=out/('ORC_Warrior_High_Preserved.fbx' if obj==high else 'ORC_Warrior_Optimized_Apose.fbx')
 bpy.ops.export_scene.fbx(filepath=str(path),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_ALL',global_scale=1,apply_unit_scale=True,bake_anim=False)
bpy.ops.wm.save_as_mainfile(filepath=str(out/'ORC_Warrior_HighLow_Baked.blend'))
metrics.update({'bake_maps':list(maps),'bake_device':device,'duration_seconds':round(time.time()-started,2),'height_m':1.98,'original_preserved':True})
(out/'manifest.json').write_text(json.dumps(metrics,indent=2),encoding='utf-8');print(json.dumps(metrics))
