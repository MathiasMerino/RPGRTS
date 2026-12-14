from pathlib import Path
import json,hashlib,shutil,datetime
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
source=Path(r'C:\Users\Mathy\AppData\LocalLow\DefaultCompany\Crónicas de Aethernia\AetherniaPrototype')
backup=root/'LocalBackups'/('V112-user-saves-'+datetime.datetime.now(datetime.timezone.utc).strftime('%Y%m%d-%H%M%S'));backup.mkdir()
manifest=[]
for p in source.iterdir():
    if not p.is_file() or ('.json' not in p.name and p.name!='.last-adventure'):continue
    target=backup/p.name;shutil.copy2(p,target);sha=hashlib.sha256(p.read_bytes()).hexdigest();assert hashlib.sha256(target.read_bytes()).hexdigest()==sha
    manifest.append({'source':str(p),'backup':str(target),'sha256':sha})
(backup/'manifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
name=(source/'.last-adventure').read_text(encoding='utf-8-sig').strip();assert Path(name).name==name
original=backup/name;s=json.loads(original.read_text(encoding='utf-8-sig'));assert 'ke02:clue' in s['Facts'] and 'ke02:fight' not in s['Facts']
logs=root/'ProyectoRPGRTS/Logs/Refinement112';logs.mkdir();target=logs/'blocked-input.json';shutil.copy2(original,target)
receipt={'backup':str(backup),'files':len(manifest),'source':str(source/name),'input':str(target),'sha256':hashlib.sha256(target.read_bytes()).hexdigest(),'hero':{key:s.get(key) for key in ['Name','RaceId','ClassId','HeroLevel','Experience','Health','Gold','Wood','Food','HeroPosition']},'facts':s['Facts'],'limits':'Read-only snapshot of actual current dwarf mage stuck at clue; not the previous elf test copy. All originals and pointer preserved.'}
(logs/'protected-inputs.json').write_text(json.dumps(receipt,indent=2),encoding='utf-8');print(json.dumps({k:v for k,v in receipt.items() if k!='facts'}))
