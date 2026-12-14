from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
s=(root/'Tools/CharacterV6/prepare_rigged_orc.py').read_text(encoding='utf-8').replace("ORC_Warrior_Rigged_Reviewed'","ORC_Warrior_Rigged_ReviewedV3'")
s=s.replace("before_sig=sig(native.data);before_tri=sum(len(p.vertices)-2 for p in native.data.polygons)","""before_sig=sig(native.data);before_tri=sum(len(p.vertices)-2 for p in native.data.polygons)
def q(uv):return (round(uv.x*4096),round(uv.y*4096))
source_uv=native.data.uv_layers.active
source_faces={}
for face in native.data.polygons:
 values=[source_uv.data[i].uv.copy() for i in face.loop_indices]
 key=tuple(sorted(q(v) for v in values))
 coords=[native.matrix_world@native.data.vertices[i].co for i in face.vertices]
 source_faces.setdefault(key,[]).append((values,coords))
source_points=[native.matrix_world@v.co for v in native.data.vertices]
source_lo=Vector(tuple(min(p[i] for p in source_points) for i in range(3)));source_hi=Vector(tuple(max(p[i] for p in source_points) for i in range(3)))
source_anchor=Vector(((source_lo.x+source_hi.x)/2,(source_lo.y+source_hi.y)/2,source_lo.z))
""")
s=s.replace("if not report['uv_exact_rounded4']:raise RuntimeError('Rig changed UV topology; do not reuse baked textures blindly')","""if not report['uv_exact_rounded4']:
 uv=body.data.uv_layers.active
 raw=[body.matrix_world@v.co for v in body.data.vertices]
 lo=Vector(tuple(min(p[i] for p in raw) for i in range(3)));hi=Vector(tuple(max(p[i] for p in raw) for i in range(3)))
 anchor=Vector(((lo.x+hi.x)/2,(lo.y+hi.y)/2,lo.z));ratio=(source_hi.z-source_lo.z)/(hi.z-lo.z)
 aligned=[(p-anchor)*ratio+source_anchor for p in raw]
 max_error=0;max_position_error=0;unmatched=0
 for face in body.data.polygons:
  key=tuple(sorted(q(uv.data[i].uv) for i in face.loop_indices));choices=source_faces.get(key)
  if not choices:unmatched+=1;continue
  centre=sum((aligned[i] for i in face.vertices),Vector())/len(face.vertices)
  values,coords=min(choices,key=lambda item:(sum(item[1],Vector())/len(item[1])-centre).length_squared)
  for li,vi in zip(face.loop_indices,face.vertices):
   quant=q(uv.data[li].uv);options=[j for j,v in enumerate(values) if q(v)==quant]
   j=min(options,key=lambda j:(coords[j]-aligned[vi]).length_squared)
   max_error=max(max_error,(uv.data[li].uv-values[j]).length);max_position_error=max(max_position_error,(coords[j]-aligned[vi]).length)
   uv.data[li].uv=values[j]
 report.update({'UV_source_faces_matched':len(body.data.polygons)-unmatched,'UV_unmatched_faces':unmatched,'UV_quantization_grid':4096,'UV_max_error_before':max_error,'UV_correspondence_position_error_max_m':max_position_error,'UV_restored_from_baked_source':True,'uv_exact_rounded4':sig(body.data)==before_sig})
 (out/'UV_restore_report.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
 if unmatched or max_position_error>.003 or not report['uv_exact_rounded4']:raise RuntimeError('UV correspondence did not pass; do not attach baked textures')
""")
(root/'Tools/CharacterV6/prepare_rigged_orc_v3.py').write_text(s,encoding='utf-8')
