import bpy,bmesh,json
from pathlib import Path
from mathutils import Vector
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r
bpy.ops.wm.open_mainfile(filepath=str(r/'LocalProduction/RacialV3/ELF_Warrior_SkinCorrected.blend'))
o=bpy.data.objects['ELF_Warrior_Repaired'];bm=bmesh.new();bm.from_mesh(o.data)
region=lambda f:.34<(o.matrix_world@f.calc_center_median()).z<.55
faces=[f for f in bm.faces if region(f)];geom=set(faces)
for f in faces:geom.update(f.edges);geom.update(f.verts)
result=bmesh.ops.bisect_plane(bm,geom=list(geom),dist=.000001,plane_co=o.matrix_world.inverted()@Vector((0,0,0)),plane_no=o.matrix_world.to_3x3().transposed()@Vector((0,1,0)),clear_outer=False,clear_inner=False)
faces=[f for f in bm.faces if region(f)];uvlayers=list(bm.loops.layers.uv.values());deform=bm.verts.layers.deform.active
# Explicitly separate left/right topology. Edge split alone retains non-manifold fans in this generated mesh.
cache={};created=[];opened=0
for f in faces:
 side=1 if (o.matrix_world@f.calc_center_median()).y>0 else -1
 verts=[]
 for v in f.verts:
  key=(v,side)
  if key not in cache:
   nv=bm.verts.new(v.co);nv[deform]=v[deform];p=o.matrix_world@v.co
   if abs(p.y)<.00001:
    nv.co+=o.matrix_world.inverted().to_3x3()@Vector((0,side*.0015,0));opened+=1
   cache[key]=nv
  verts.append(cache[key])
 nf=bm.faces.new(verts);nf.material_index=f.material_index;nf.smooth=f.smooth
 for src,dst in zip(f.loops,nf.loops):
  for layer in uvlayers:dst[layer].uv=src[layer].uv
 created.append(nf)
bmesh.ops.delete(bm,geom=faces,context='FACES')
bmesh.ops.delete(bm,geom=[v for v in bm.verts if not v.link_faces],context='VERTS')
bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(o.data);bm.free()
bpy.ops.wm.save_as_mainfile(filepath=str(r/'LocalProduction/RacialV3/ELF_Warrior_SlitBase.blend'))
report={'separatedFaces':len(created),'seamVerticesOpened':opened,'UV':'Original UV retained/interpolated on local seam cuts; PBR unchanged','purpose':'Separate original left/right garment lobes below belt; consistent skinning across each side'}
(r/'LocalProduction/RacialV3/seam-correction.json').write_text(json.dumps(report,indent=2),encoding='utf8');print('SEAMS',json.dumps(report))
