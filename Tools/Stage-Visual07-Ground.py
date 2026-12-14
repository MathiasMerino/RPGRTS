"""Extract four already downloaded Viking ground maps; no downloads or source edits."""
from pathlib import Path
import json,tarfile,gzip
root=Path.cwd().resolve()
if root!=Path(r"C:\Users\Mathy\Desktop\PROYECTO GAME").resolve():raise SystemExit("Wrong project")
index=json.loads((root/"ProyectoRPGRTS/Logs/VisualWorld06/Viking_Village_3D_Sample_Project.json").read_text())
wanted={f"terrain_{kind}_01_{channel}.tif" for kind in ["wetmud","mudslide"] for channel in ["a","n"]}
rows=[r for r in index["entries"] if Path(r["path"]).name in wanted]
if len(rows)!=4:raise SystemExit("Expected four source maps")
guids={r["guid"]:r for r in rows}
out=root/"LocalBackups/VisualIntegration07-staging"
with gzip.open(index["archive"],"rb") as compressed,tarfile.open(fileobj=compressed,mode="r|") as archive:
    for member in archive:
        parts=member.name.strip("./").split("/")
        if len(parts)!=2 or parts[0] not in guids or parts[1] not in ("asset","asset.meta"):continue
        row=guids[parts[0]]
        relative=Path("Assets/ThirdParty/VisualWorld06/Viking")/Path(row["path"]).relative_to("Assets")
        target=out/relative
        if parts[1]=="asset.meta":target=Path(str(target)+".meta")
        target.parent.mkdir(parents=True,exist_ok=True)
        if target.exists():raise SystemExit("Staged file exists; preserve "+str(target))
        with archive.extractfile(member) as source,target.open("wb") as dest:
            while block:=source.read(1024*1024):dest.write(block)
report=[{"source":r["path"],"guid":r["guid"],"bytes":r.get("bytes")} for r in rows]
(root/"ProyectoRPGRTS/Logs/VisualIntegration07/ground-source.json").write_text(json.dumps(report,indent=2),encoding="utf-8")
print(json.dumps({"staged_assets":len(rows),"originals_unchanged":True}))
