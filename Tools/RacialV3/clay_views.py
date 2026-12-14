import bpy,sys,json,math
from pathlib import Path
from mathutils import Vector
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==root
args=sys.argv[sys.argv.index('--')+1:];bpy.ops.wm.open_mainfile(filepath=str(root/'LocalProduction/RacialV3'/args[0]))
scene=bpy.context.scene;meshes=[o for o in scene.objects if o.type=='MESH'];pts=[o.matrix_world@v.co for o in meshes for v in o.data.vertices];lo=Vector(tuple(min(p[i] for p in pts) for i in range(3)));hi=Vector(tuple(max(p[i] for p in pts) for i in range(3)));s=1.9/(hi.z-lo.z)
anchor=bpy.data.objects.new('Inspection normalization only',None);scene.collection.objects.link(anchor)
for o in list(scene.objects):
 if o==anchor or o.parent:continue
 world=o.matrix_world.copy();o.parent=anchor;o.matrix_world=world
anchor.scale=(s,s,s);anchor.location=Vector((-(hi.x+lo.x)*.5,-(hi.y+lo.y)*.5,-lo.z))*s
scene.world=scene.world or bpy.data.worlds.new('InspectionWorld');scene.render.engine='BLENDER_WORKBENCH';scene.display.shading.light='STUDIO';scene.display.shading.studiolight_rotate_z=.5;scene.display.shading.color_type='SINGLE';scene.display.shading.single_color=(.55,.55,.55);scene.display.shading.show_shadows=True;scene.display.shading.show_cavity=True;scene.display.shading.background_type='WORLD';scene.world.color=(.07,.08,.09)
scene.render.resolution_x=1024;scene.render.resolution_y=1024;scene.render.resolution_percentage=100
camdata=bpy.data.cameras.new('InspectionCamera');cam=bpy.data.objects.new('InspectionCamera',camdata);scene.collection.objects.link(cam);scene.camera=cam;camdata.type='ORTHO';camdata.ortho_scale=2.35
for name,delta in [('plusX',Vector((4,0,.15))),('minusX',Vector((-4,0,.15))),('plusY',Vector((0,4,.15))),('iso',Vector((3,-4,3)))]:
 target=Vector((0,0,.95));cam.location=target+delta;cam.rotation_euler=(-delta).to_track_quat('-Z','Y').to_euler();scene.render.filepath=str(root/'LocalProduction/RacialV3/References'/f'{args[1]}-{name}.png');bpy.ops.render.render(write_still=True)
print('Authentic Blender geometric views saved, normalization uniform only')
