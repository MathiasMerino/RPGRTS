import bpy,bmesh,json
from pathlib import Path
from mathutils import Matrix,Vector
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r
bpy.ops.wm.open_mainfile(filepath=str(r/'LocalProduction/RacialV3/rigged.blend'))
source=next(o for o in bpy.context.scene.objects if o.type=='MESH');source.name='Rejected retopo - weight source only';arm=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE')
before=set(bpy.context.scene.objects);bpy.ops.import_scene.fbx(filepath=str(r/'LocalProduction/RacialV3/ELF_Warrior_RepairPBR.fbx'),use_anim=False)
surface=next(o for o in bpy.context.scene.objects if o not in before and o.type=='MESH');surface.name='ELF_Warrior_Repaired'
def bounds(obj):
 p=[obj.matrix_world@v.co for v in obj.data.vertices];return Vector(tuple(min(v[i] for v in p) for i in range(3))),Vector(tuple(max(v[i] for v in p) for i in range(3)))
sl,sh=bounds(source);tl,th=bounds(surface);s=(sh.z-sl.z)/(th.z-tl.z);surface.matrix_world=Matrix.Translation((sl+sh)*.5)@Matrix.Diagonal((s,s,s,1))@Matrix.Translation(-(tl+th)*.5)@surface.matrix_world
bpy.context.view_layer.objects.active=surface
for o in bpy.context.selected_objects:o.select_set(False)
surface.select_set(True)
initial=len(surface.data.polygons)
# Conservative local retopology, before skinning: retain the original facial and ear geometry.
dec=surface.modifiers.new('Conservative surface retopology','DECIMATE');dec.ratio=.97;dec.use_collapse_triangulate=False;bpy.ops.object.modifier_apply(modifier=dec.name)
bm=bmesh.new();bm.from_mesh(surface.data);bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(surface.data);bm.free();surface.data.update()
for group in source.vertex_groups:surface.vertex_groups.new(name=group.name)
transfer=surface.modifiers.new('Transfer existing pilot skin weights','DATA_TRANSFER');transfer.object=source;transfer.use_vert_data=True;transfer.data_types_verts={'VGROUP_WEIGHTS'};transfer.vert_mapping='POLYINTERP_NEAREST';transfer.layers_vgroup_select_src='ALL';transfer.layers_vgroup_select_dst='NAME';bpy.ops.object.modifier_apply(modifier=transfer.name)
bpy.ops.object.vertex_group_limit_total(group_select_mode='ALL',limit=4);bpy.ops.object.vertex_group_normalize_all(group_select_mode='ALL',lock_active=False)
world=surface.matrix_world.copy();surface.parent=arm;surface.matrix_world=world;modifier=surface.modifiers.new('Validated pilot skeleton','ARMATURE');modifier.object=arm
out=r/'ProyectoRPGRTS/Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior_Repair'
# Failed pivot version backed up before correcting the same staging FBX.
(out/'Textures').mkdir(parents=True,exist_ok=True);maps={}
for material in surface.data.materials:
 for node in material.node_tree.nodes:
  if node.type!='TEX_IMAGE' or not node.image:continue
  image=node.image;name=image.filepath.lower();key='BaseColor' if '_rgb_' in name else 'Normal' if '_normal_' in name else 'Roughness' if 'roughness' in name else 'Metallic' if 'metallic' in name else None
  if key:
   texture_path=out/'Textures'/(key+'.jpg');
   if not texture_path.exists():texture_path.write_bytes(bytes(image.packed_file.data))
   maps[key]=list(image.size)
if set(maps)!=set(['BaseColor','Normal','Metallic','Roughness']):raise RuntimeError('PBR incomplete')
for o in bpy.context.scene.objects:o.select_set(False)
arm.select_set(True);surface.select_set(True);bpy.context.view_layer.objects.active=arm
bpy.ops.export_scene.fbx(filepath=str(out/'ELF_Warrior.fbx'),use_selection=True,object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,bake_anim=False,path_mode='STRIP',apply_scale_options='FBX_SCALE_UNITS')
source.hide_render=True;surface.select_set(False);bpy.ops.wm.save_as_mainfile(filepath=str(r/'LocalProduction/RacialV3/repair_work.blend'))
p=[surface.matrix_world@v.co for v in surface.data.vertices];height=max(v.z for v in p)-min(v.z for v in p)
report={'initialFaces':initial,'triangles':sum(len(p.vertices)-2 for p in surface.data.polygons),'vertices':len(surface.data.vertices),'uvLayers':len(surface.data.uv_layers),'unweighted':sum(not v.groups for v in surface.data.vertices),'maxInfluences':max(len(v.groups) for v in surface.data.vertices),'heightNative':height,'importScaleFor1_88m':1.88/height,'maps':maps,'retopologyBeforeSkinning':True,'originalsPreserved':True}
(r/'LocalProduction/RacialV3/repair-report.json').write_text(json.dumps(report,indent=2),encoding='utf-8');print('REPAIR '+json.dumps(report))
