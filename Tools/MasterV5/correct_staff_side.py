from pathlib import Path
p=Path('Tools/MasterV5/clean_bind_rigs.py');s=p.read_text(encoding='utf-8').replace('_CleanBind','_CleanBindV2')
s=s.replace('p.y<-.30 and .05<p.z<.48','abs(p.y)>.30 and .05<p.z<.48')
s=s.replace('def staff(p):','side=1 if cy>0 else -1\n  def staff(p):')
s=s.replace('(p.y<-.27 and p.z>.69) or (p.y<-.30 and p.z<.54)','(side*p.y>.27 and p.z>.69) or (side*p.y>.30 and p.z<.54)')
Path('Tools/MasterV5/clean_bind_rigs_v2.py').write_text(s,encoding='utf-8')
