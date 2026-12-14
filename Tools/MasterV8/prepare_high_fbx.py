import bpy,json,sys,math
from pathlib import Path
from mathutils import Vector,Matrix
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
args=sys.argv[sys.argv.index('--')+1:];tag=args[0];height=1.35 if tag.startswith('DWARF') else 1.98;out=root/'LocalProduction/MasterV8'/tag;folder=out/'HighExport'
if (out/'HighReviewed.blend').exists():raise RuntimeError('Preserve high checkpoint')
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.fbx(filepath=str(next(folder.rglob('*.fbx'))))
meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
pts=[o.matrix_world@v.co for o in meshes for v in o.data.vertices];lo=Vector(tuple(min(p[i] for p in pts) for i in range(3)));hi=Vector(tuple(max(p[i] for p in pts) for i in range(3)))
matrix=Matrix.Scale(height/(hi.z-lo.z),4)@Matrix.Translation(Vector((0,0,-lo.z)))
for o in list(bpy.context.scene.objects):
 if o.parent is None:o.matrix_world=matrix@o.matrix_world
mat=bpy.data.materials.new(tag+' explicit PBR');mat.use_nodes=True;nodes=mat.node_tree.nodes;links=mat.node_tree.links;shader=nodes.get('Principled BSDF')
for role,socket in [('basecolor','Base Color'),('metallic','Metallic'),('roughness','Roughness'),('normal','Normal')]:
 files=list(folder.rglob('*_'+role+'.jpg'))+list(folder.rglob('*_'+role+'.png'))
 if not files:raise RuntimeError('Missing PBR '+role)
 node=nodes.new('ShaderNodeTexImage');node.image=bpy.data.images.load(str(files[0]));node.image.colorspace_settings.name='sRGB' if role=='basecolor' else 'Non-Color'
 if role=='normal':
  normal=nodes.new('ShaderNodeNormalMap');links.new(node.outputs['Color'],normal.inputs['Color']);links.new(normal.outputs['Normal'],shader.inputs['Normal'])
 else:links.new(node.outputs['Color'],shader.inputs[socket])
for o in meshes:
 o.data.materials.clear();o.data.materials.append(mat)
 for f in o.data.polygons:f.material_index=0
(out/(tag+'-stats.json')).write_text(json.dumps({'triangles':sum(sum(len(f.vertices)-2 for f in o.data.polygons) for o in meshes),'vertices':sum(len(o.data.vertices) for o in meshes),'uv_layers':[len(o.data.uv_layers) for o in meshes],'material_images':[{'name':n.image.name,'size':list(n.image.size)} for n in nodes if n.type=='TEX_IMAGE'],'height_m':height},indent=2),encoding='utf-8')
scene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.samples=12
pref=bpy.context.preferences.addons['cycles'].preferences;pref.compute_device_type='CUDA';pref.get_devices()
for dev in pref.devices:dev.use=dev.type=='CUDA'
if any(dev.use for dev in pref.devices):scene.cycles.device='GPU'
scene.render.resolution_x=768;scene.render.resolution_y=1024;scene.render.resolution_percentage=100
scene.world.use_nodes=True;scene.world.node_tree.nodes['Background'].inputs[0].default_value=(.11,.12,.14,1);scene.world.node_tree.nodes['Background'].inputs[1].default_value=.45
scene.view_settings.view_transform='AgX';scene.view_settings.look='AgX - Medium High Contrast';scene.view_settings.exposure=0
centre=Vector((0,0,height*.50))
def aim(o,p):o.rotation_euler=(p-o.location).to_track_quat('-Z','Y').to_euler()
for at,power,size in [((3,-3,4),350,3),((2,3,2),140,3),((-3,1,3),220,2)]:
 bpy.ops.object.light_add(type='AREA',location=at);light=bpy.context.object;light.data.energy=power;light.data.size=size;aim(light,centre)
bpy.ops.object.camera_add();cam=bpy.context.object;scene.camera=cam;cam.data.type='ORTHO';cam.data.ortho_scale=height*1.14
for label,offset in [('front',(5,0,.10)),('side',(0,-5,.10)),('back',(-5,0,.10)),('iso',(4,-5,3))]:
 cam.location=centre+Vector(offset);aim(cam,centre);scene.render.filepath=str(out/(tag+'-'+label+'.png'));bpy.ops.render.render(write_still=True)
bpy.ops.wm.save_as_mainfile(filepath=str(out/'HighReviewed.blend'))
print(json.dumps({'tag':tag,'triangles':sum(sum(len(f.vertices)-2 for f in o.data.polygons) for o in meshes),'height_m':height,'maps':'Explicit BaseColor/Metallic/Roughness/Normal, correct colour spaces','renders':4}))
