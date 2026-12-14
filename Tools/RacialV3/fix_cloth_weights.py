import bpy,json
from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r
bpy.ops.wm.open_mainfile(filepath=str(r/'LocalProduction/RacialV3/ELF_Warrior_SkinCorrected.blend'));o=bpy.data.objects['ELF_Warrior_Repaired'];arm=next(x for x in bpy.data.objects if x.type=='ARMATURE');count=0
for v in o.data.vertices:
 p=o.matrix_world@v.co
 if not(.365<p.z<.615) or abs(p.y)>.145:continue
 factor=max((p.x-.035)/.025,(-p.x-.035)/.025,(abs(p.y)-.105)/.035);factor=max(0,min(1,factor))
 factor*=min(1,(p.z-.365)/.025,(.615-p.z)/.025)
 if factor<=0:continue
 weights={o.vertex_groups[g.group].name:g.weight*(1-factor) for g in v.groups};weights['Hips']=weights.get('Hips',0)+factor
 for group in o.vertex_groups:group.remove([v.index])
 for name,w in weights.items():
  if w>.00001:o.vertex_groups[name].add([v.index],w,'REPLACE')
 count+=1
bpy.context.view_layer.objects.active=o
for obj in bpy.context.scene.objects:obj.select_set(False)
o.select_set(True);bpy.ops.object.vertex_group_limit_total(group_select_mode='ALL',limit=4);bpy.ops.object.vertex_group_normalize_all(group_select_mode='ALL',lock_active=False);arm.select_set(True);bpy.context.view_layer.objects.active=arm
bpy.ops.export_scene.fbx(filepath=str(r/'ProyectoRPGRTS/Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior_Repair/ELF_Warrior.fbx'),use_selection=True,object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,bake_anim=False,path_mode='STRIP',apply_scale_options='FBX_SCALE_UNITS')
bpy.ops.wm.save_as_mainfile(filepath=str(r/'LocalProduction/RacialV3/ELF_Warrior_ClothCorrected.blend'));(r/'LocalProduction/RacialV3/cloth-correction.json').write_text(json.dumps({'vertices':count,'rule':'External short leather armour panels follow hips; inner trousers preserve leg skinning','maxInfluences':max(len(v.groups) for v in o.data.vertices)},indent=2),encoding='utf-8');print('CLOTH vertices '+str(count))
