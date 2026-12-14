from pathlib import Path
import json
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
assert Path.cwd().resolve()==root.resolve()
for rel in ['Logs/Chapter01/warrior-20261130-062300/chapter.json','Logs/KingdomEvolution02/Play-20261130-063323/evolution.json','Logs/MasterV8/arc45-20261130-065840/campaign.json']:
 d=json.loads((root/'ProyectoRPGRTS'/rel).read_text(encoding='utf-8-sig'))
 print(rel,list(d)[:6])
 def walk(d):
  if isinstance(d,dict):
   for k,v in d.items():
    if k.lower()=='facts': print('facts',[f for f in v if f.startswith(('ke02:','wge03:','kf01:'))])
    elif isinstance(v,(dict,list)):walk(v)
  elif isinstance(d,list):
   for v in d:walk(v)
 walk(d)
