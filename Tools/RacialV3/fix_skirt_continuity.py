import bpy,json,math,hashlib,heapq
from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r
bpy.ops.wm.open_mainfile(filepath=str(r/'LocalProduction/RacialV3/ELF_Warrior_SlitBase.blend'))
o=bpy.data.objects['ELF_Warrior_Repaired'];arm=next(x for x in bpy.data.objects if x.type=='ARMATURE')
def smooth(t):
 t=max(0,min(1,t));return t*t*(3-2*t)
coords=[o.matrix_world@v.co for v in o.data.vertices]
adj=[[] for v in coords]
for edge in o.data.edges:
 i,j=edge.vertices;cost=(coords[i]-coords[j]).length;adj[i].append((j,cost));adj[j].append((i,cost))
def distances(seeds):
 ds=[float('inf')]*len(coords);q=[]
 for i in seeds:ds[i]=0;heapq.heappush(q,(0,i))
 while q:
  d,i=heapq.heappop(q)
  if d!=ds[i]:continue
  for j,cost in adj[i]:
   nd=d+cost
   if nd<ds[j]:ds[j]=nd;heapq.heappush(q,(nd,j))
 return ds
armSeeds=[v.index for v in o.data.vertices if abs(coords[v.index].y)>.175 and any('Arm' in o.vertex_groups[w.group].name or 'Hand' in o.vertex_groups[w.group].name for w in v.groups)]
bodySeeds=[i for i,p in enumerate(coords) if abs(p.y)<.085 and (.33<p.z<.61 or .70<p.z<.78)]
da=distances(armSeeds);db=distances(bodySeeds)
cleaned=0
for v in o.data.vertices:
 p=coords[v.index]
 if p.z>.65 or da[v.index]<db[v.index]:continue
 before={o.vertex_groups[w.group].name:w.weight for w in v.groups}
 after={n:w for n,w in before.items() if not any(k in n for k in ['Arm','Hand','Thumb','Index','Middle','Ring','Pinky'])}
 if p.z<.46 and abs(p.y)>.008:
  wrong='Right_' if p.y>0 else 'Left_'
  after={n:w for n,w in after.items() if not(n.startswith(wrong) and any(k in n for k in ['Leg','Foot','Toes']))}
 if len(after)==len(before):continue
 if not after:after={('Left_' if p.y>0 else 'Right_')+'UpperLeg':1}
 total=sum(after.values())
 for g in o.vertex_groups:g.remove([v.index])
 for n,w in after.items():o.vertex_groups[n].add([v.index],w/total,'REPLACE')
 cleaned+=1
changed=0;old_calf=0;old_cross=0
for v in o.data.vertices:
 p=o.matrix_world@v.co
 if not(.32<p.z<.645):continue
 original={o.vertex_groups[w.group].name:w.weight for w in v.groups}
 arms=sum(w for n,w in original.items() if any(k in n for k in ['Arm','Hand','Thumb','Index','Middle','Ring','Pinky']))
 if da[v.index]<db[v.index]:continue
 if abs(p.y)>.22:continue
 # Broad, continuous hip garment zone. Waist stays on hips; lower cloth follows its own thigh, never knee/foot.
 blend=smooth((p.z-.32)/.045)*smooth((.645-p.z)/.035)
  # Keep original knee/pants deformation; only the outer leather layer bypasses calf weights.
 leg_y=.0525+max(0,min(1,(.5735-p.z)/.2255))*.0155
 radial=math.sqrt((p.x+.0019)**2+(abs(p.y)-leg_y)**2)
 outer=smooth((radial-.038)/.020)
 blend*=outer+(1-outer)*smooth((p.z-.44)/.065)
 thigh=.90*(1-smooth((p.z-.43)/.12))
 left=1 if p.y>0 else 0
 target={'Hips':1-thigh,'Left_UpperLeg':thigh*left,'Right_UpperLeg':thigh*(1-left)}
 weights={k:w*(1-blend) for k,w in original.items()}
 for k,w in target.items():weights[k]=weights.get(k,0)+w*blend
 weights={k:w for k,w in sorted(weights.items(),key=lambda i:-i[1])[:4] if w>.0001};total=sum(weights.values())
 old_calf+=any(('LowerLeg' in n or 'Foot' in n or 'Toes' in n) and w>.03 for n,w in original.items())
 for g in o.vertex_groups:g.remove([v.index])
 for n,w in weights.items():o.vertex_groups[n].add([v.index],w/total,'REPLACE')
 changed+=1
for obj in bpy.context.scene.objects:obj.select_set(False)
arm.select_set(True);o.select_set(True);bpy.context.view_layer.objects.active=arm
bpy.ops.export_scene.fbx(filepath=str(r/'ProyectoRPGRTS/Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior_Repair/ELF_Warrior.fbx'),use_selection=True,object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,bake_anim=False,path_mode='STRIP',apply_scale_options='FBX_SCALE_UNITS')
bpy.ops.wm.save_as_mainfile(filepath=str(r/'LocalProduction/RacialV3/ELF_Warrior_ContinuousCloth.blend'))
report={'changedVertices':changed,'nonArmVerticesWithFingerLeakCleaned':cleaned,'garmentVerticesPreviouslyCalfWeighted':old_calf,'triangles':sum(len(f.vertices)-2 for f in o.data.polygons),'unweighted':sum(not v.groups for v in o.data.vertices),'maxInfluences':max(len(v.groups) for v in o.data.vertices),'geometryAndUV':'Unchanged from original repaired whole body; no fragmented panels','rule':'Smooth hips/own upper thigh cloth field; no knee/foot weights within skirt; preserve arms; normalized max4'}
(r/'LocalProduction/RacialV3/continuous-cloth.json').write_text(json.dumps(report,indent=2),encoding='utf8');print('CLOTH '+json.dumps(report))
