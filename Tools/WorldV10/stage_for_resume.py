import pathlib,shutil,json,hashlib
root=pathlib.Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve()
assert pathlib.Path.cwd().resolve()==root
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
stage=root/'Tools/WorldV10/Staged'
stage.mkdir(exist_ok=True)
if (stage/'manifest.json').exists():raise ValueError('Staging already preserved')
base='ProyectoRPGRTS/Assets/03_Scripts/Runtime/'
entries=[]
backups=[
 ('Audio/AudioDirector.cs','20261204T014624Z-manual-928107'),
 ('UI/ProductionJournalView.cs','20261204T014624Z-manual-928107'),
 ('WorldExpansion03/RegionalMiniMap.cs','20261204T015408Z-manual-a7a192')]
for rel,backup in backups:
 target=root/(base+rel);original=root/'LocalBackups'/backup/(base+rel)
 prepared=stage/rel;prepared.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(target,prepared)
 entries.append({'target':base+rel,'staged':str(prepared.relative_to(root)).replace('\\','/'),'baseline':sha(original),'prepared':sha(prepared)})
 # This restores only this task's own unvalidated edits; checkpoint preserves them.
 shutil.copy2(original,target)
for rel in ['WorldV10/WorldV10.cs','WorldV10/WorldRegionScene.cs']:
 target=(root/(base+rel)).resolve();prepared=(stage/rel).resolve()
 if not target.is_relative_to((root/(base+'WorldV10')).resolve()) or not prepared.is_relative_to(stage.resolve()):raise ValueError('Unsafe move')
 prepared.parent.mkdir(parents=True,exist_ok=True)
 entries.append({'target':base+rel,'staged':str(prepared.relative_to(root)).replace('\\','/'),'baseline':None,'prepared':sha(target)})
 shutil.move(str(target),str(prepared))
 if target.with_suffix(target.suffix+'.meta').exists():shutil.move(str(target.with_suffix(target.suffix+'.meta')),str(prepared.with_suffix(prepared.suffix+'.meta')))
(stage/'manifest.json').write_text(json.dumps(entries,indent=2),encoding='utf-8')
for e in entries:
 p=root/e['target']
 assert (sha(p)==e['baseline']) if e['baseline'] else not p.exists()
print('Preserved five prepared files outside Assets; three shared scripts restored byte-for-byte.')
main=root/'ProyectoRPGRTS/Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity'
backup=root/'LocalBackups/20261204T014624Z-manual-928107'/main.relative_to(root)
assert sha(main)==sha(backup)
print('MAIN scene unchanged SHA256 PASS.')
