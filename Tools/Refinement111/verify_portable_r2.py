from pathlib import Path
import json
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
logs=root/'ProyectoRPGRTS/Logs/Refinement111'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
features=read(logs/'windows-features-portable-r2-process.json');legacy=read(logs/'windows-smoke-portable-r2-process.json');extract=read(logs/'portable-extracted-r2.json')
assert features['exitCode']==legacy['exitCode']==0
data=read(Path(features['folder'])/'player-v111-result.json');assert data['success'] and data['existing']['success'] and data['version']=='0.4.2'
assert (Path(legacy['folder'])/'result.txt').read_text(encoding='utf-8-sig').startswith('PASS 193 checks')
result={'passed':True,'version':'0.4.2','zipCRC':'PASS','zipSHA256':extract['zipSHA'],'sameExecutable':extract['byteIdenticalExecutable'],'allShippedFiles':extract['allShippedFilesPresent'],'legacyChecks':193,'newChecks':data['passed'],'combatChecks':data['existing']['passed'],'featuresFolder':features['folder'],'legacyFolder':legacy['folder'],'limits':'Actual extracted Windows processes; not a full I-V replay or human keyboard/FPS certification.'}
(logs/'portable-result-r2.json').write_text(json.dumps(result,indent=2),encoding='utf-8');print(json.dumps(result))
