from pathlib import Path
import json,hashlib,shutil,datetime
r=Path.cwd();previous=json.loads((r/'ProyectoRPGRTS/Logs/Tutorial122/protected-inputs.json').read_text(encoding='utf-8-sig'));old=json.loads(Path(previous['manifest']).read_text(encoding='utf-8-sig'));folder=r/'LocalBackups'/('CollisionSmooth01-saves-'+datetime.datetime.now(datetime.timezone.utc).strftime('%Y%m%d-%H%M%S'));folder.mkdir();paths=set()
for row in old:
 p=Path(row['source'])
 if p.exists():paths.add(p)
 for v in p.parent.glob('*.json*'):
  if v.is_file():paths.add(v)
 pointer=p.parent/'.last-adventure'
 if pointer.exists():paths.add(pointer)
rows=[]
for i,p in enumerate(sorted(paths)):
 dest=folder/(str(i)+'-'+p.name);shutil.copy2(p,dest);rows.append({'source':str(p),'backup':str(dest),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
(folder/'manifest.json').write_text(json.dumps(rows,indent=2),encoding='utf-8');(r/'ProyectoRPGRTS/Logs/CollisionSmooth01/protected-inputs.json').write_text(json.dumps({'manifest':str(folder/'manifest.json'),'count':len(rows)}),encoding='utf-8');print('Current save files protected:',len(rows))
