from pathlib import Path
import json,hashlib,shutil,datetime
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
source=Path(r'C:\Users\Mathy\AppData\LocalLow\DefaultCompany\Crónicas de Aethernia\AetherniaPrototype')
backup=root/'LocalBackups'/('V111-user-saves-'+datetime.datetime.now(datetime.timezone.utc).strftime('%Y%m%d-%H%M%S'));backup.mkdir()
manifest=[]
for p in source.glob('chapter01-frontier-v1.json*'):
 if not p.is_file():continue
 dst=backup/p.name;shutil.copy2(p,dst);sha=hashlib.sha256(p.read_bytes()).hexdigest();assert hashlib.sha256(dst.read_bytes()).hexdigest()==sha
 manifest.append({'source':str(p),'backup':str(dst),'sha256':sha,'bytes':p.stat().st_size})
(backup/'manifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
logs=root/'ProyectoRPGRTS/Logs/Refinement111';logs.mkdir(exist_ok=True)
inputs={}
for key,name in [('current','chapter01-frontier-v1.json'),('advanced','chapter01-frontier-v1.json.backup-20261204-144704394')]:
 original=backup/name;assert original.exists();target=logs/(key+'-input.json');assert not target.exists();shutil.copy2(original,target);inputs[key]={'source':str(source/name),'immutableBackup':str(original),'testInput':str(target),'sha256':hashlib.sha256(target.read_bytes()).hexdigest()}
(logs/'protected-inputs.json').write_text(json.dumps({'backup':str(backup),'verifiedFiles':len(manifest),'inputs':inputs},indent=2),encoding='utf-8')
print(json.dumps({'backup':str(backup),'verifiedFiles':len(manifest),'originalsUntouched':True}))
