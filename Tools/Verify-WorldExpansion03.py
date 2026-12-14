"""Read-only preservation check, plus a compact QA report outside Assets."""
from pathlib import Path
import csv,hashlib,json,re
root=Path.cwd().resolve()
expected=Path(r"C:\Users\Mathy\Desktop\PROYECTO GAME").resolve()
if root!=expected:raise SystemExit("Wrong project")
project=root/"ProyectoRPGRTS"
reports=[]
for name in ("Logs/WorldExpansion03/scenes.csv","Logs/KingdomFoundation01/hd2d.csv"):
    path=project/name
    failures=[];rows=list(csv.DictReader(path.open(encoding="utf-8-sig",newline="")))
    for row in rows:
        p=Path(row["Path"])
        if not p.is_file() or hashlib.sha256(p.read_bytes()).hexdigest().upper()!=row["Hash"].upper():failures.append(str(p))
    reports.append({"snapshot":name,"count":len(rows),"unchanged":len(rows)-len(failures),"failures":failures})
metas=[]
for scope in ("Assets/03_Scripts/Runtime/WorldExpansion03","Assets/Art/Environments/Aethernia/WorldExpansion03"):
    for p in (project/scope).rglob("*"):
        if not p.is_file() or p.suffix==".meta":continue
        m=Path(str(p)+".meta")
        if not m.is_file() or not re.search(r"^guid: [a-f0-9]{32}$",m.read_text(encoding="utf-8-sig"),re.M):metas.append(str(p.relative_to(project)))
result={"preservation":reports,"missing_or_invalid_meta":metas}
destination=project/"Logs/WorldExpansion03/preservation.json"
destination.write_text(json.dumps(result,indent=2,ensure_ascii=False),encoding="utf-8")
print(json.dumps({"snapshots":[{"count":r["count"],"unchanged":r["unchanged"]} for r in reports],"meta_issues":len(metas)},ensure_ascii=False))
if metas or any(r["failures"] for r in reports):raise SystemExit(1)
