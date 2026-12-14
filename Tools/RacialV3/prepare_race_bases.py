import bpy,json,struct,hashlib
from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r
reports=[]
for race,height in [('Dwarf',1.35),('Orc',1.98)]:
 bpy.ops.wm.open_mainfile(filepath=str(r/'LocalProduction/RacialV3'/(race.lower()+'-rig.blend')))
 arm=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE');meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
 for o in meshes:
  for x in bpy.context.scene.objects:x.select_set(False)
  o.select_set(True);bpy.context.view_layer.objects.active=o
  bpy.ops.object.vertex_group_limit_total(limit=4);bpy.ops.object.vertex_group_normalize_all(lock_active=False)
 pts=[o.matrix_world@v.co for o in meshes for v in o.data.vertices];lo=min(p.z for p in pts);hi=max(p.z for p in pts)
 if abs(lo)>.00001:
  for obj in bpy.context.scene.objects:
   if obj.parent is None:obj.location.z-=lo
 out=r/'ProyectoRPGRTS/Assets/LocalOnly/Tripo/RacialV3/Bases'/race.upper();out.mkdir(parents=True,exist_ok=True);tex=out/'Textures';tex.mkdir(exist_ok=True)
 dst=out/(race+'_Base.fbx');assert not dst.exists(),'Already prepared; inspect instead'
 for o in bpy.context.scene.objects:o.select_set(o.type in ['ARMATURE','MESH'])
 bpy.context.view_layer.objects.active=arm
 bpy.ops.export_scene.fbx(filepath=str(dst),use_selection=True,object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,bake_anim=False,path_mode='STRIP',apply_scale_options='FBX_SCALE_UNITS')
 blob=(r/'LocalProduction/RacialV3'/(race+'_Base_Source.bin')).read_bytes();n=struct.unpack_from('<I',blob,12)[0];g=json.loads(blob[20:20+n]);bin_start=20+n+8;paths={}
 for image,name in zip(g['images'],['BaseColor','MetallicRoughness','Normal']):
  bv=g['bufferViews'][image['bufferView']];data=blob[bin_start+bv.get('byteOffset',0):bin_start+bv.get('byteOffset',0)+bv['byteLength']]
  ext='.png' if data.startswith(b'\x89PNG') else '.jpg' if data.startswith(b'\xff\xd8') else None
  assert ext,'Unexpected embedded image format'
  file=tex/(name+ext);file.write_bytes(data);paths[name]=str(file.relative_to(r/'ProyectoRPGRTS')).replace('\\','/')
 reports.append({'race':race.lower(),'height':height,'nativeHeight':hi-lo,'sourceMinZ':lo,'fbx':str(dst.relative_to(r/'ProyectoRPGRTS')).replace('\\','/'),'textures':paths,'triangles':sum(len(f.vertices)-2 for o in meshes for f in o.data.polygons),'bones':len(arm.data.bones),'boneNames':[b.name for b in arm.data.bones],'unweighted':sum(not v.groups for o in meshes for v in o.data.vertices),'maxInfluences':max(len(v.groups) for o in meshes for v in o.data.vertices)})
 bpy.ops.wm.save_as_mainfile(filepath=str(r/'LocalProduction/RacialV3'/(race+'_UnityPrepared.blend')))
(r/'LocalProduction/RacialV3/race-bases-prepared.json').write_text(json.dumps(reports,indent=2),encoding='utf8')
for row in reports:print('BASE',json.dumps({k:v for k,v in row.items() if k!='boneNames'}))
