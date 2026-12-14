import bpy,math,random
from mathutils import Vector
from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
dest=root/'ProyectoRPGRTS/Assets/06_Environment/WorldV10/Models/DeadOak.fbx'
if dest.exists():raise RuntimeError('Preserve existing authored model')
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
random.seed(3104);verts=[];faces=[];uvs=[]
def limb(points,radii,sides=14):
 start=len(verts);length=0
 for row,(p,r) in enumerate(zip(points,radii)):
  p=Vector(p);direction=Vector(points[min(row+1,len(points)-1)])-Vector(points[max(0,row-1)])
  direction.normalize();a=direction.cross(Vector((0,1,0)))
  if a.length<.1:a=direction.cross(Vector((1,0,0)))
  a.normalize();b=direction.cross(a).normalized()
  if row:length+=(Vector(points[row])-Vector(points[row-1])).length
  for n in range(sides+1):
   angle=2*math.pi*n/sides;rough=1+.055*math.sin(angle*5+row*.6)+.025*math.cos(angle*9)
   verts.append(p+r*rough*(math.cos(angle)*a+math.sin(angle)*b));uvs.append((n/sides,length*.55))
   if row and n<sides:
    at=start+row*(sides+1)+n;faces.append((at-sides-1,at-sides,at+1,at))
limb([(0,0,0),(.06,.04,.6),(.14,.04,1.3),(-.08,.12,2.1),(.12,.14,2.9),(.02,.05,3.8),(.22,.12,4.7),(.42,.08,5.2)],[.48,.39,.32,.27,.22,.15,.08,.008],18)
for i in range(8):
 angle=i*2.399;h=1.8+(i%4)*.6;reach=1.5+(i%3)*.4
 points=[]
 for n in range(7):
  t=n/6;points.append((math.cos(angle)*(reach*t)+.12*math.sin(t*4),math.sin(angle)*(reach*t),h+t*(1.2+math.sin(i)*.4)+.25*math.sin(t*3)))
 limb(points,[.19*(1-n/6)**1.3+.006 for n in range(7)],14)
 if i%2==0:
  limb([points[3],(points[3][0]+.4,points[3][1]+.25,points[3][2]+.4),(points[3][0]+.6,points[3][1]+.4,points[3][2]+1.1)],[.08,.045,.005],12)
for i in range(7):
 a=i*math.pi*2/7;limb([(0,0,.35),(.65*math.cos(a),.65*math.sin(a),.12),(1.25*math.cos(a),1.25*math.sin(a),.025)],[.22,.13,.008],12)
mesh=bpy.data.meshes.new('Curved bark with continuous cylindrical UV');mesh.from_pydata(verts,[],faces);mesh.update()
obj=bpy.data.objects.new('DeadOak',mesh);bpy.context.collection.objects.link(obj);bpy.context.view_layer.objects.active=obj;obj.select_set(True)
uv=mesh.uv_layers.new(name='Bark UV')
for p in mesh.polygons:
 p.use_smooth=True
 for loop in p.loop_indices:uv.data[loop].uv=uvs[mesh.loops[loop].vertex_index]
bpy.ops.export_scene.fbx(filepath=str(dest),use_selection=True,axis_forward='-Z',axis_up='Y',bake_anim=False)
bpy.ops.wm.save_as_mainfile(filepath=str(root/'LocalProduction/WorldV10/ModularKit/DeadOak.blend'))
print('DeadOak triangles',sum(len(p.vertices)-2 for p in mesh.polygons))
