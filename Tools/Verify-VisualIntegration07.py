"""Checks historical scene/HD2D hashes and own-scope metadata without Git."""
from pathlib import Path
import csv,hashlib,json,re
root=Path.cwd().resolve()
assert root==Path(r"C:\Users\Mathy\Desktop\PROYECTO GAME").resolve(),"Wrong project"
p=root/"ProyectoRPGRTS"; reports=[]
allowed=(p/"Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity").resolve()
for snapshot in ("Logs/WorldExpansion03/scenes.csv","Logs/KingdomFoundation01/hd2d.csv"):
    same=0;auth=[];unexpected=[]
    for row in csv.DictReader((p/snapshot).open(encoding="utf-8-sig",newline="")):
        path=Path(row["Path"])
        if path.is_file() and hashlib.sha256(path.read_bytes()).hexdigest().upper()==row["Hash"].upper():same+=1
        elif path.resolve()==allowed:auth.append(str(path))
        else:unexpected.append(str(path))
    reports.append({"snapshot":snapshot,"unchanged":same,"authorized":auth,"unexpected":unexpected})
folder=p/"Assets/Art/Environments/Aethernia/VisualIntegration07"
files=[f for f in folder.rglob("*") if f.is_file() and f.suffix!=".meta"]
missing=[str(f) for f in files if not Path(str(f)+".meta").is_file()]
guids=[]
for f in folder.rglob("*.meta"):
    m=re.search(r"^guid: ([a-f0-9]{32})$",f.read_text(encoding="utf-8-sig"),re.M)
    if m:guids.append(m[1])
result={"scenes":reports,"own_files":len(files),"missing_meta":missing,"own_guids":len(guids),"duplicate_own_guids":len(guids)-len(set(guids))}
(p/"Logs/VisualIntegration07/preservation.json").write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding="utf-8")
print(json.dumps(result,ensure_ascii=False))
assert not missing and len(guids)==len(set(guids))
assert all(not r["unexpected"] for r in reports)
