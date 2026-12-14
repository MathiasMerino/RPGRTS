from pathlib import Path
import json,hashlib,shutil
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
project=root/'ProyectoRPGRTS';folder=project/'Logs/Refinement11'
report=json.loads((project/'Logs/MasterV8/arc45-latest.json').read_text(encoding='utf-8-sig'))
assert report['passed'] and report['chapter4'] and report['chapter5'] and '20261204' in report['folder'],'Current native IV/V success required'
receipt=json.loads((root/'Tools/Refinement11/arc-source-receipt.json').read_text(encoding='utf-8-sig'))
third=folder/'checkpoint-chapter3-complete.json'
assert hashlib.sha256(third.read_bytes()).hexdigest()==receipt['sha256'],'New-game I–III lineage mismatch'
source=project/report['folder']/'campaign.json';state=json.loads(source.read_text(encoding='utf-8-sig'))
assert 'wge03:v8:v-complete' in state['Facts'] and 'wge03:v8:iv-complete' in state['Facts']
one=json.loads((folder/'continuous-route.json').read_text(encoding='utf-8-sig'));two=json.loads((folder/'native2/campaign-route.json').read_text(encoding='utf-8-sig'));three=json.loads((folder/'chapter3-route.json').read_text(encoding='utf-8-sig'))
assert one['success'] and two['success'] and three['success']
shutil.copy2(folder/'continuous-campaign.json',folder/'checkpoint-input-arc45.json')
shutil.copy2(source,folder/'continuous-campaign.json')
data={'success':True,'date':'2026-12-04','chapters':[1,2,3,4,5],'newGame':True,'class':state['ClassId'],'race':state['RaceId'],'finalLevel':state['HeroLevel'],'nativeArc':report['folder'],'sourceIIIsha256':receipt['sha256'],'finalSave':'Logs/Refinement11/continuous-campaign.json','evidence':['continuous-route.json','native2/campaign-route.json','chapter3-route.json','Logs/MasterV8/arc45-latest.json'],'limits':'Actual new-game chain with native saves/loads across validation blocks. QA warps for NPC reach, seeded battles and automated commands. No injected resources, facts, health or victories. Not a human playthrough or every class/race/difficulty.'}
(folder/'continuous-final.json').write_text(json.dumps(data,indent=2),encoding='utf-8')
print(json.dumps(data))
