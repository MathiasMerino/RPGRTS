from pathlib import Path
import json,hashlib
p=Path('ProyectoRPGRTS/Logs/CollisionScenes02');read=lambda name:json.loads((p/name).read_text(encoding='utf-8-sig'))
inv=read('inventory-final.json');assert inv['scenes']==40 and sum(x['missingScripts'] for x in inv['rows'])==0
n=read('nunit-result.json');n=n.get('data',n);assert n['summary']['passed']==1 and n['summary']['failed']==0
s=read('standalone-result.json');assert s['success'] and s['scenes']==23
for name in ['world-result.json','qa-result.json','core-result.json','rts-result.json','editor-final.json']:assert read(name)['success'],name
final=read('editor-final.json');assert not final['playing'] and not final['dirty'] and final['enabledBuildScenes']==7
c=read('console-final.json');c=c.get('data',c);assert c['groundTruth']['consoleErrors']==0
original=read('scene-inputs.json');changed=[x['path'] for x in original if hashlib.sha256(Path(x['path']).read_bytes()).hexdigest()!=x['sha256']];assert len(changed)==25 and not any(x.endswith('.meta') for x in changed)
m=read('protected-inputs.json');saves=json.loads(Path(m['manifest']).read_text(encoding='utf-8-sig'));assert all(hashlib.sha256(Path(x['source']).read_bytes()).hexdigest()==x['sha256'] for x in saves)
files=changed+['ProyectoRPGRTS/Assets/03_Scripts/Runtime/WorldV10/WorldV10.cs','ProyectoRPGRTS/Assets/03_Scripts/Runtime/WorldV10/WorldRegionScene.cs']+[x.as_posix() for x in Path('ProyectoRPGRTS/Assets/Art/Environments/Aethernia/CollisionScenes02').rglob('*.asset')]
files=sorted(set(x for f in files for x in (f,f+'.meta') if Path(x).exists()))
(p/'source-hashes.json').write_text(json.dumps([{'path':x,'sha256':hashlib.sha256(Path(x).read_bytes()).hexdigest()} for x in files],indent=2),encoding='utf-8')
result={'success':True,'scenesReviewed':40,'scenesModified':25,'standaloneScenesPassed':23,'actualMovementRoutes':99,'worldChecks':129,'mainChecks':117,'coreChecks':55,'rtsAllies':3,'nunitPassed':1,'missingScripts':0,'protectedSaves':len(saves),'guidChanges':0,'consoleErrors':0,'mainClean':True,'newWindowsBuild':False}
(p/'final-result.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
print(json.dumps(result))
f=Path('Docs/AI_STATE.md');text=f.read_text(encoding='utf-8');text=text.replace('MAIN_SCENE; siete entradas Windows.','MAIN_SCENE; siete entradas Windows; MAIN detenida/limpia,0scriptsfaltantes/erroresConsole.');f.write_text(text,encoding='utf-8')
