import bpy,json,sys,math
from pathlib import Path
from mathutils import Vector
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
src=Path(sys.argv[sys.argv.index('--')+1])
tag=src.stem
out=root/'LocalProduction/CharacterV6/Pilot'
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.fbx(filepath=str(src)) if src.suffix.lower()=='.fbx' else bpy.ops.import_scene.gltf(filepath=str(src))
meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
pts=[o.matrix_world@v.co for o in meshes for v in o.data.vertices]
lo=Vector(tuple(min(p[i] for p in pts) for i in range(3)));hi=Vector(tuple(max(p[i] for p in pts) for i in range(3)))
report={'source':str(src.relative_to(root)),'min':list(lo),'max':list(hi),'dimensions':list(hi-lo),'meshes':[{'name':o.name,'verts':len(o.data.vertices),'triangles':sum(len(p.vertices)-2 for p in o.data.polygons),'uv':len(o.data.uv_layers),'materials':[m.name for m in o.data.materials]} for o in meshes],'armatures':[{'name':o.name,'bones':[b.name for b in o.data.bones]} for o in bpy.context.scene.objects if o.type=='ARMATURE']}
(out/(tag+'-inspection.json')).write_text(json.dumps(report,indent=2),encoding='utf-8')
# Neutral, actual 3D geometry render for pre-rig inspection.
scene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.samples=12
scene.render.resolution_x=700;scene.render.resolution_y=900;scene.render.resolution_percentage=100
scene.world.color=(.12,.12,.12)
centre=(lo+hi)/2;size=(hi-lo).length
def aim(o,p):o.rotation_euler=(p-o.location).to_track_quat('-Z','Y').to_euler()
for at,power in [(Vector((2,-4,5)),700),(Vector((-3,-1,3)),400)]:
 bpy.ops.object.light_add(type='AREA',location=centre+at*size/2)
 light=bpy.context.object;light.data.energy=power;light.data.shape='DISK';light.data.size=size*2;aim(light,centre)
bpy.ops.object.camera_add();cam=bpy.context.object;scene.camera=cam;cam.data.type='ORTHO';cam.data.ortho_scale=(hi.z-lo.z)*1.18
for label,offset in [('front',Vector((0,-4,0))),('back',Vector((0,4,0))),('side',Vector((4,0,0)))]:
 cam.location=centre+offset*size;aim(cam,centre);scene.render.filepath=str(out/(tag+'-'+label+'.png'));bpy.ops.render.render(write_still=True)
print(json.dumps({'source':tag,'triangles':sum(x['triangles'] for x in report['meshes']),'dimensions':report['dimensions']}))
