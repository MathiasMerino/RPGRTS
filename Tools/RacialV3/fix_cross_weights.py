import bpy,json
from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r
bpy.ops.wm.open_mainfile(filepath=str(r/'LocalProduction/RacialV3/repair_work.blend'));o=bpy.data.objects['ELF_Warrior_Repaired'];arm=next(o for o in bpy.data.objects if o.type=='ARMATURE');changed=0
for v in o.data.vertices:
 p=o.matrix_world@v.co
 if p.z>.46 or abs(p.y)<.025:continue
 correct='Left_' if p.y>0 else 'Right_';wrong='Right_' if p.y>0 else 'Left_'
 weights={}
 for item in v.groups:
  name=o.vertex_groups[item.group].name
  if name.startswith(wrong) and any(k in name for k in ['Leg','Foot','Toes']):continue
  if 'ToesEnd' in name:name=name.replace('ToesEnd','Toes')
  weights[name]=weights.get(name,0)+item.weight
 total=sum(weights.values())
 if total<.001:weights={correct+('LowerLeg' if p.z>.09 else 'Foot'):1};total=1
 before={o.vertex_groups[w.group].name:round(w.weight,4) for w in v.groups}
 after={k:round(w/total,4) for k,w in weights.items()}
 if before!=after:
  for g in o.vertex_groups:g.remove([v.index])
  for name,w in weights.items():o.vertex_groups[name].add([v.index],w/total,'REPLACE')
  changed+=1
for obj in bpy.context.scene.objects:obj.select_set(False)
arm.select_set(True);o.select_set(True);bpy.context.view_layer.objects.active=arm
out=r/'ProyectoRPGRTS/Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior_Repair/ELF_Warrior.fbx'
bpy.ops.export_scene.fbx(filepath=str(out),use_selection=True,object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,bake_anim=False,path_mode='STRIP',apply_scale_options='FBX_SCALE_UNITS')
bpy.ops.wm.save_as_mainfile(filepath=str(r/'LocalProduction/RacialV3/ELF_Warrior_SkinCorrected.blend'))
report={'correctedVertices':changed,'rule':'Remove opposite-leg leakage below hip cloth; preserve correct-side weights and normalize; collapse unmapped toe-end influence into toe','unweighted':sum(not v.groups for v in o.data.vertices),'maxInfluences':max(len(v.groups) for v in o.data.vertices)}
(r/'LocalProduction/RacialV3/skin-correction.json').write_text(json.dumps(report,indent=2),encoding='utf-8');print('SKIN '+json.dumps(report))
