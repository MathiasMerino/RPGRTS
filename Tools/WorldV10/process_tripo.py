import bpy, math, json, shutil
from pathlib import Path
from mathutils import Vector
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
report={}
for name,height in [('Portal',3.8),('Statue',3)]:
 source=root/'LocalProduction/WorldV10'/name/'Original'
 dest=root/'ProyectoRPGRTS/Assets/LocalOnly/TripoEnvironment/WorldV10'/name
 dest.mkdir(parents=True,exist_ok=True)
 if (dest/(name+'.fbx')).exists():raise ValueError('Do not replace finished import')
 bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
 bpy.ops.import_scene.fbx(filepath=str(next(source.glob('*.fbx'))))
 meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
 # Apply only unit normalization; retain original UVs and PBR maps.
 points=[o.matrix_world@Vector(c) for o in meshes for c in o.bound_box]
 mn=Vector(tuple(min(p[i] for p in points) for i in range(3)));mx=Vector(tuple(max(p[i] for p in points) for i in range(3)))
 factor=height/(mx.z-mn.z);center=Vector(((mn.x+mx.x)/2,(mn.y+mx.y)/2,mn.z))
 for o in meshes:
  o.matrix_world.translation-=center
  o.location*=factor;o.scale*=factor
  bpy.context.view_layer.objects.active=o;o.select_set(True);bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);o.select_set(False)
 tris=sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in meshes)
 copies=[]
 for lod,ratio in [(1,.25),(2,.08)]:
  for o in meshes:
   cp=o.copy();cp.data=o.data.copy();bpy.context.collection.objects.link(cp);cp.name=f'{name}_LOD{lod}'
   dec=cp.modifiers.new('UV-preserving distance LOD','DECIMATE');dec.ratio=ratio;bpy.context.view_layer.objects.active=cp;bpy.ops.object.modifier_apply(modifier=dec.name);copies.append(cp)
 for o in meshes:o.name=f'{name}_LOD0'
 bpy.ops.object.select_all(action='DESELECT')
 for o in meshes+copies:o.select_set(True)
 bpy.ops.export_scene.fbx(filepath=str(dest/(name+'.fbx')),use_selection=True,add_leaf_bones=False,axis_forward='-Z',axis_up='Y',path_mode='AUTO',bake_anim=False)
 for p in source.rglob('*.jpg'):shutil.copy2(p,dest/p.name)
 # Authentic source render: original detail only, neutral studio.
 for o in copies:o.hide_render=True
 scene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.samples=24
 scene.render.resolution_x=480;scene.render.resolution_y=600;scene.render.resolution_percentage=100
 scene.world.color=(.13,.13,.13)
 for pos,energy,size in [((3,-4,6),700,5),((-3,-1,3),400,4),((0,3,5),800,3)]:
  bpy.ops.object.light_add(type='AREA',location=pos);o=bpy.context.object;o.data.energy=energy;o.data.shape='DISK';o.data.size=size;o.rotation_euler=(Vector((0,0,height/2))-o.location).to_track_quat('-Z','Y').to_euler()
 bpy.ops.object.camera_add(location=(height*1.2,-height*1.9,height*.95));cam=bpy.context.object;cam.rotation_euler=(Vector((0,0,height*.48))-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.type='ORTHO';cam.data.ortho_scale=height*1.28;scene.camera=cam
 scene.render.filepath=str(root/'ProyectoRPGRTS/Logs/WorldV10'/f'{name}-source.png');bpy.ops.render.render(write_still=True)
 report[name]={'sourceTriangles':tris,'lodTriangles':[sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in copies if f'LOD{lod}' in o.name) for lod in [1,2]],'heightMetres':height}
(root/'LocalProduction/WorldV10/tripo-metrics.json').write_text(json.dumps(report,indent=2))
print(json.dumps(report))
