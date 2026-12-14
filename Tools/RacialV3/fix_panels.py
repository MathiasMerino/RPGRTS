import bpy,bmesh,json
from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r
bpy.ops.wm.open_mainfile(filepath=str(r/'LocalProduction/RacialV3/ELF_Warrior_SkinCorrected.blend'));body=bpy.data.objects['ELF_Warrior_Repaired'];arm=next(x for x in bpy.data.objects if x.type=='ARMATURE')
sets={}
for face in body.data.polygons:
 ps=[body.matrix_world@body.data.vertices[i].co for i in face.vertices];p=sum(ps,ps[0]*0)/len(ps)
 arm_weight=sum(w.weight for i in face.vertices for w in body.data.vertices[i].groups if any(t in body.vertex_groups[w.group].name for t in ['Arm','Hand','Thumb','Index','Middle','Ring','Pinky']))/len(face.vertices)
 if not(.365<p.z<.615) or abs(p.y)>.17 or arm_weight>.05:continue
 if not(p.x>.058 or p.x<-.052 or abs(p.y)>.13):continue
 key=('front' if p.x>0 else 'back')+('_left' if p.y>0 else '_right');sets.setdefault(key,set()).add(face.index)
panels=[]
for key,indices in sets.items():
 obj=body.copy();obj.data=body.data.copy();bpy.context.scene.collection.objects.link(obj);obj.name='Leather armour panel '+key
 bm=bmesh.new();bm.from_mesh(obj.data);bm.faces.ensure_lookup_table();bmesh.ops.delete(bm,geom=[f for f in bm.faces if f.index not in indices],context='FACES');bmesh.ops.delete(bm,geom=[v for v in bm.verts if not v.link_faces],context='VERTS');bm.to_mesh(obj.data);bm.free()
 for g in obj.vertex_groups:g.remove(list(range(len(obj.data.vertices))))
 hip=obj.vertex_groups['Hips'];leg=obj.vertex_groups['Left_UpperLeg' if key.endswith('left') else 'Right_UpperLeg'];all_ids=list(range(len(obj.data.vertices)));hip.add(all_ids,.7,'REPLACE');leg.add(all_ids,.3,'REPLACE')
 for x in bpy.context.scene.objects:x.select_set(False)
 obj.select_set(True);bpy.context.view_layer.objects.active=obj
 solid=obj.modifiers.new('Leather thickness before skinning','SOLIDIFY');solid.thickness=.0015;solid.offset=-1;solid.use_even_offset=True
 bpy.ops.object.modifier_move_up(modifier=solid.name);bpy.ops.object.modifier_apply(modifier=solid.name);panels.append(obj)
remove=set().union(*sets.values());bm=bmesh.new();bm.from_mesh(body.data);bm.faces.ensure_lookup_table();bmesh.ops.delete(bm,geom=[f for f in bm.faces if f.index in remove],context='FACES');bmesh.ops.delete(bm,geom=[v for v in bm.verts if not v.link_faces],context='VERTS');bm.to_mesh(body.data);bm.free()
for obj in bpy.context.scene.objects:obj.select_set(False)
for obj in [body,arm]+panels:obj.select_set(True)
bpy.context.view_layer.objects.active=arm
bpy.ops.export_scene.fbx(filepath=str(r/'ProyectoRPGRTS/Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior_Repair/ELF_Warrior.fbx'),use_selection=True,object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,bake_anim=False,path_mode='STRIP',apply_scale_options='FBX_SCALE_UNITS')
bpy.ops.wm.save_as_mainfile(filepath=str(r/'LocalProduction/RacialV3/ELF_Warrior_PanelsCorrected.blend'))
report={'panels':len(panels),'sourceFacesSeparated':len(remove),'triangles':sum(len(p.vertices)-2 for o in [body]+panels for p in o.data.polygons),'weights':'Rigid leather follows hips70% and own thigh30%, consistent across each panel','thicknessMeters':.0015*1.8888521,'sameOriginalUvMaterial':True}
(r/'LocalProduction/RacialV3/panel-correction.json').write_text(json.dumps(report,indent=2),encoding='utf-8');print('PANELS '+json.dumps(report))
