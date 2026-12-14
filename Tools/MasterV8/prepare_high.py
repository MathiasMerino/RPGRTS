import bpy,sys,json,math,time
from pathlib import Path
from mathutils import Vector,Matrix
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
if Path.cwd().resolve()!=root.resolve():raise RuntimeError('Wrong workspace')
name=sys.argv[sys.argv.index('--')+1];height=1.35 if name.startswith('DWARF') else 1.98
folder=root/'LocalProduction/MasterV8'/name;dest=folder/'HighReviewed.blend'
if dest.exists():raise RuntimeError('Preserve high checkpoint')
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.gltf(filepath=str(folder/'HighOriginal.glb'))
meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
if len(meshes)!=1:raise RuntimeError('Inspect multiple meshes before optimization')
high=meshes[0];high.name=name+'_High'
pts=[high.matrix_world@v.co for v in high.data.vertices];lo=Vector(tuple(min(p[i] for p in pts) for i in range(3)));hi=Vector(tuple(max(p[i] for p in pts) for i in range(3)))
matrix=Matrix.Scale(height/(hi.z-lo.z),4)@Matrix.Translation(Vector((-(lo.x+hi.x)/2,-(lo.y+hi.y)/2,-lo.z)))
for o in list(bpy.context.scene.objects):
 if o.parent is None:o.matrix_world=matrix@o.matrix_world
bpy.context.view_layer.objects.active=high;bpy.ops.object.select_all(action='DESELECT');high.select_set(True);bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
maps=[]
for i,im in enumerate(bpy.data.images):
 if im.size[0]>1:
  path=folder/('HighMap_'+str(i)+'.png');im.filepath_raw=str(path);im.file_format='PNG';im.save();maps.append({'name':im.name,'size':list(im.size),'file':path.name})
scene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.samples=12
pref=bpy.context.preferences.addons['cycles'].preferences;pref.compute_device_type='CUDA';pref.get_devices()
for d in pref.devices:d.use=d.type=='CUDA'
if any(d.use for d in pref.devices):scene.cycles.device='GPU'
scene.render.resolution_x=768;scene.render.resolution_y=1024;scene.render.resolution_percentage=100
scene.world.use_nodes=True;scene.world.node_tree.nodes['Background'].inputs[0].default_value=(.11,.12,.14,1);scene.world.node_tree.nodes['Background'].inputs[1].default_value=.45
scene.view_settings.view_transform='AgX';scene.view_settings.look='AgX - Medium High Contrast'
centre=Vector((0,0,height*.5))
def aim(o):o.rotation_euler=(centre-o.location).to_track_quat('-Z','Y').to_euler()
for at,power,size in [((3,-3,4),350,3),((2,3,2),140,3),((-3,1,3),220,2)]:
 bpy.ops.object.light_add(type='AREA',location=at);o=bpy.context.object;o.data.energy=power;o.data.size=size;aim(o)
bpy.ops.object.camera_add();cam=bpy.context.object;scene.camera=cam;cam.data.type='ORTHO';cam.data.ortho_scale=height*1.16
for label,offset in [('front',(0,-5,.1)),('back',(0,5,.1)),('iso',(3,-5,2.5))]:
 cam.location=centre+Vector(offset);aim(cam);scene.render.filepath=str(folder/('High_'+label+'.png'));bpy.ops.render.render(write_still=True)
report={'character':name,'height':height,'triangles':sum(len(p.vertices)-2 for p in high.data.polygons),'vertices':len(high.data.vertices),'maps':maps,'materials':len(high.data.materials),'uv_layers':len(high.data.uv_layers),'rendered_views':3,'source_original_preserved':True}
(folder/'high-review.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
bpy.ops.wm.save_as_mainfile(filepath=str(dest));print(json.dumps(report))
