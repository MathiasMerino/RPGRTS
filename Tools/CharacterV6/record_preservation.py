from pathlib import Path
import json,hashlib
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
paths=['ProyectoRPGRTS/Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity','ProyectoRPGRTS/Assets/LocalOnly/Tripo/PresentationFix27/ClassVisualsClean.asset']
for s in (root/'ProyectoRPGRTS/Assets/01_Scenes').rglob('AetherniaProduction2.unity'):paths.append(str(s.relative_to(root)))
data={p:hashlib.sha256((root/p).read_bytes()).hexdigest() for p in paths}
dest=root/'ProyectoRPGRTS/Logs/CharacterV6/preservation-before-qa.json'
if dest.exists():raise SystemExit('Baseline already exists')
dest.write_text(json.dumps(data,indent=2),encoding='utf-8');print('Recorded '+str(len(data))+' hashes before staging/gameplay QA; no main scene authored in this phase.')
