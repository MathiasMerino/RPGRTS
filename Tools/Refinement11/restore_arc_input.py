from pathlib import Path
import json,shutil,hashlib
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
logs=root/'ProyectoRPGRTS/Logs'; own=logs/'Refinement11'
receipt=json.loads((root/'Tools/Refinement11/arc-source-receipt.json').read_text())
backup=(root/receipt['backup']).resolve();assert backup.is_relative_to(root/'LocalBackups')
target=(root/receipt['temporaryNativeTestInput']).resolve();assert target==logs/'WorldExpansion03/campaign-warrior/campaign.json'
shutil.copy2(logs/'MasterV8/arc45-latest.json',own/'arc45-route.json')
shutil.copy2(backup,target)
assert target.read_bytes()==backup.read_bytes()
prior=root/'LocalBackups/20261204T142654Z-manual-db72c4/ProyectoRPGRTS/Logs/MasterV8/arc45-latest.json'
assert prior.exists();shutil.copy2(prior,logs/'MasterV8/arc45-latest.json')
report=json.loads((own/'continuous-final.json').read_text());report['evidence'][-1]='arc45-route.json';report['nativeTest']='arc45-observed.json'
(own/'continuous-final.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
(own/'historical-input-restored.json').write_text(json.dumps({'restored':str(target.relative_to(root)),'sha256':hashlib.sha256(target.read_bytes()).hexdigest(),'byteForByte':True,'historicalLatestRestored':True},indent=2))
print('Native historical input and prior latest report restored byte for byte; V11 evidence retained separately.')
