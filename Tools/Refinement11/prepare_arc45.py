from pathlib import Path
import json,shutil,hashlib,datetime
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
source=root/'ProyectoRPGRTS/Logs/Refinement11/continuous-campaign.json'
s=json.loads(source.read_text(encoding='utf-8-sig'))
assert 'wge03:chapter-done' in s['Facts'],'Chapter III must actually complete first'
assert 'wge03:v8:iv-intro' not in s['Facts'],'Do not replay already started arc'
target=root/'ProyectoRPGRTS/Logs/WorldExpansion03/campaign-warrior/campaign.json'
backup=root/'LocalBackups'/('20261204-refinement11-arc-source-'+datetime.datetime.now(datetime.timezone.utc).strftime('%H%M%S'))
backup.mkdir()
shutil.copy2(target,backup/'original-campaign.json')
shutil.copy2(source,target)
receipt={'qaSource':str(source.relative_to(root)),'temporaryNativeTestInput':str(target.relative_to(root)),'backup':str((backup/'original-campaign.json').relative_to(root)),'sha256':hashlib.sha256(source.read_bytes()).hexdigest(),'reason':'Run native IV/V test from the actual new-game V10 I–III checkpoint, no fixture resources. Restore historical QA input afterward.'}
(root/'Tools/Refinement11/arc-source-receipt.json').write_text(json.dumps(receipt,indent=2))
print('Native IV/V input prepared from verified continuous Chapter III; original QA input recoverable.')
