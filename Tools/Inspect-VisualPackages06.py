"""Inspect only the four cached environment packages; never import or alter sources."""
from pathlib import Path
from collections import Counter
import os,tarfile,json,hashlib,time,gzip
root=Path.cwd().resolve()
assert root==Path(r"C:\Users\Mathy\Desktop\PROYECTO GAME").resolve()
cache=Path(os.environ["APPDATA"])/"Unity/Asset Store-5.x"
names=("Medieval Fantasy Town Village Environment - Demo Scenes","Viking Village 3D Sample Project","Stylized fantasy pagan village Demo","Nature Starter Kit 2")
dest=root/"ProyectoRPGRTS/Logs/VisualWorld06"
dest.mkdir(parents=True,exist_ok=True)
reports=[]
for name in names:
    matches=list(cache.rglob(name+".unitypackage"))
    if len(matches)!=1:raise SystemExit(f"{name}: expected one archive, got {len(matches)}")
    source=matches[0];records={};started=time.perf_counter()
    with gzip.open(source,"rb") as compressed, tarfile.open(fileobj=compressed,mode="r|") as package:
        for member in package:
            bits=member.name.strip("./").split("/")
            if len(bits)!=2:continue
            guid,leaf=bits
            if len(guid)!=32:continue
            row=records.setdefault(guid,{"guid":guid})
            if leaf=="pathname":row["path"]=package.extractfile(member).read().decode("utf-8-sig").splitlines()[0].rstrip("\0")
            elif leaf=="asset":row["bytes"]=member.size
    rows=[v for v in records.values() if "path" in v]
    counts=Counter(Path(v["path"]).suffix.lower() or "(folder)" for v in rows)
    report={"name":name,"archive":str(source),"archive_bytes":source.stat().st_size,"entries":rows,"extensions":dict(counts),"seconds":round(time.perf_counter()-started,1)}
    (dest/(name.replace(" ","_")+".json")).write_text(json.dumps(report,indent=2),encoding="utf-8")
    reports.append({k:v for k,v in report.items() if k!="entries"})
    print(json.dumps(reports[-1]),flush=True)
(dest/"package-summary.json").write_text(json.dumps(reports,indent=2),encoding="utf-8")
