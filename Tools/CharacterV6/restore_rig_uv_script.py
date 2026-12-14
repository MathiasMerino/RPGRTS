from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
s=(root/'Tools/CharacterV6/prepare_rigged_orc.py').read_text(encoding='utf-8').replace("ORC_Warrior_Rigged_Reviewed'","ORC_Warrior_Rigged_ReviewedV2'")
s=s.replace("before_sig=sig(native.data);before_tri=sum(len(p.vertices)-2 for p in native.data.polygons)","before_sig=sig(native.data);before_tri=sum(len(p.vertices)-2 for p in native.data.polygons)\nsource_uv=[q.uv.copy() for q in native.data.uv_layers.active.data];source_topology=[tuple(p.vertices) for p in native.data.polygons]")
s=s.replace("if not report['uv_exact_rounded4']:raise RuntimeError('Rig changed UV topology; do not reuse baked textures blindly')","""if not report['uv_exact_rounded4']:
 if [tuple(p.vertices) for p in body.data.polygons]!=source_topology:raise RuntimeError('Rig changed topology; surface transfer required')
 delta=max((a-b.uv).length for a,b in zip(source_uv,body.data.uv_layers.active.data))
 if delta>.001:raise RuntimeError('UV deviation is not small quantization; inspect mapping')
 for old,current in zip(source_uv,body.data.uv_layers.active.data):current.uv=old
 report.update({'UV_restored_from_baked_source':True,'UV_max_quantization_error_before':delta,'UV_topology_exactly_preserved':True,'uv_exact_rounded4':sig(body.data)==before_sig})
""")
(root/'Tools/CharacterV6/prepare_rigged_orc_v2.py').write_text(s,encoding='utf-8')
