from pathlib import Path
import json,hashlib,shutil,datetime,subprocess
r=Path.cwd();base=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime';files=['Chapter01/Chapter01Log.cs','Chapter01/Chapter01Flow.cs','Expeditions/ExpeditionPanel.cs','Demo/GuidedIntroduction.cs','Tutorial12/TutorialLessons.cs','Tutorial12/AdventurerGuideView.cs','Tutorial12/DestinationTrail.cs','Demo/DemoFrontEnd.Refinement11.cs','Demo/DemoFrontEnd.SaveBrowser.cs','Exploration/PlayerCommands.cs','Kingdom/KingdomPanel.Preparation.cs','Kingdom/KingdomPanel.cs','WorldV10/WorldV10.cs','UI/TacticalGridView.cs','Combat/TacticalBoard.cs','Combat/TurnEncounter.Grid.cs','Demo/DemoFlow.cs']
subprocess.run(['python','Tools/aeth-local.py','backup',*[str((base/p).relative_to(r)) for p in files]],check=True)
old=json.loads((r/'ProyectoRPGRTS/Logs/Tutorial121/protected-inputs.json').read_text(encoding='utf-8-sig'));rows=json.loads(Path(old['manifest']).read_text());out=r/'LocalBackups'/('V122-saves-'+datetime.datetime.now(datetime.timezone.utc).strftime('%Y%m%d-%H%M%S'));out.mkdir();saved=[]
for i,row in enumerate(rows):
 p=Path(row['source']);q=out/(str(i)+'-'+p.name);shutil.copy2(p,q);saved.append({'source':str(p),'backup':str(q),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
(out/'manifest.json').write_text(json.dumps(saved,indent=2));(r/'ProyectoRPGRTS/Logs/Tutorial122/protected-inputs.json').write_text(json.dumps({'manifest':str(out/'manifest.json'),'count':len(saved)}));print('Protected',len(saved),'current saves')
