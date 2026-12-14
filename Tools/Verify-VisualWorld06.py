"""Targeted preservation evidence. Only the authorized Chapter I scene may differ."""
from pathlib import Path
import csv, hashlib, json
root=Path.cwd().resolve()
if root != Path(r"C:\Users\Mathy\Desktop\PROYECTO GAME").resolve():
    raise SystemExit("Wrong project")
project=root/"ProyectoRPGRTS"
allowed=project/"Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity"
records=[]
failures=[]
for snapshot in ("Logs/WorldExpansion03/scenes.csv","Logs/KingdomFoundation01/hd2d.csv"):
    unchanged=[];authorized=[];unexpected=[]
    for row in csv.DictReader((project/snapshot).open(encoding="utf-8-sig",newline="")):
        p=Path(row["Path"])
        same=p.is_file() and hashlib.sha256(p.read_bytes()).hexdigest().upper()==row["Hash"].upper()
        if same:unchanged.append(str(p))
        elif p.resolve()==allowed.resolve():authorized.append(str(p))
        else:unexpected.append(str(p))
    records.append({"snapshot":snapshot,"unchanged":len(unchanged),"authorized_scene_changes":authorized,"unexpected":unexpected})
    failures.extend(unexpected)
evidence=project/"Logs/VisualWorld06"
physics=(evidence/"physics-before.txt").read_bytes()==(evidence/"production-physics.txt").read_bytes()
result={"preservation":records,"authoritative_physics_identical":physics}
(evidence/"preservation.json").write_text(json.dumps(result,indent=2,ensure_ascii=False),encoding="utf-8")
print(json.dumps({"snapshots":[{"unchanged":r["unchanged"],"authorized":len(r["authorized_scene_changes"]),"unexpected":len(r["unexpected"])} for r in records],"physics_identical":physics}))
if failures or not physics:raise SystemExit(1)
