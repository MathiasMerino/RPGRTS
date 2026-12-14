from pathlib import Path
import subprocess,json,hashlib,datetime,shutil
r=Path.cwd();base=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'
files=['Presentation/CharacterVisualModel.cs','Demo/GuidedIntroduction.cs','Tutorial12/TutorialLessons.cs','Tutorial12/AdventurerGuideView.cs','Tutorial12/CombatDiceView.cs','Tutorial12/DestinationTrail.cs','Combat/TurnEncounter.cs','Combat/TurnEncounter.Grid.cs','Combat/TurnEncounter.Movement.cs','Combat/TurnEncounter.Group.cs','UI/CoreTacticalHud.cs','Demo/DemoSettlementPanel.Catalog.cs','Demo/DemoSettlementPanel.cs','CampaignMasterV8/MasterV8PlayerSmoke.cs']
subprocess.run(['python','Tools/aeth-local.py','backup',*[str((base/p).relative_to(r)) for p in files]],check=True)
old=json.loads((r/'ProyectoRPGRTS/Logs/Tutorial12/protected-inputs.json').read_text(encoding='utf-8-sig'));rows=json.loads(Path(old['manifest']).read_text(encoding='utf-8-sig'))
out=r/'LocalBackups'/('V121-saves-'+datetime.datetime.now(datetime.timezone.utc).strftime('%Y%m%d-%H%M%S'));out.mkdir();saved=[]
for i,row in enumerate(rows):
 p=Path(row['source']);q=out/(str(i)+'-'+p.name);shutil.copy2(p,q);saved.append({'source':str(p),'backup':str(q),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
(out/'manifest.json').write_text(json.dumps(saved,indent=2),encoding='utf-8');(r/'ProyectoRPGRTS/Logs/Tutorial121/protected-inputs.json').write_text(json.dumps({'manifest':str(out/'manifest.json'),'count':len(saved)}),encoding='utf-8');print('Protected',len(saved),'current save files')
