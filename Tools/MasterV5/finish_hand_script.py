from pathlib import Path
p=Path('Tools/MasterV5/clean_bind_rigs_v3.py');s=p.read_text(encoding='utf-8').replace("if out.exists():raise RuntimeError('Clean bind exists; preserve checkpoint')","if out.exists() and any(out.iterdir()):raise RuntimeError('Clean bind exists; preserve checkpoint')").replace('out.mkdir()','out.mkdir(exist_ok=True)')
s=s.replace("vertex[deform][group_ids[name]]=influence.weight","if name not in group_ids:group_ids[name]=body.vertex_groups.new(name=name).index\n      vertex[deform][group_ids[name]]=influence.weight")
p.write_text(s,encoding='utf-8')
