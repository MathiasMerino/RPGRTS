"""Install selected cached art without importing vendor scripts, demo scenes, settings or water systems."""
from pathlib import Path
import json,gzip,tarfile,shutil,hashlib,re
root=Path.cwd().resolve();assert root==Path(r"C:\Users\Mathy\Desktop\PROYECTO GAME").resolve()
project=root/"ProyectoRPGRTS";logs=project/"Logs/VisualWorld06";stage=root/"LocalBackups/VisualWorld06-vendor-staging"
# Old Tree Creator prefabs serialize binary references: include their small primary art family, not Standard Assets.
index=json.loads((logs/"Nature_Starter_Kit_2.json").read_text(encoding="utf-8"))
rows={r["guid"]:r for r in index["entries"] if "Standard Assets/" not in r["path"] and Path(r["path"]).suffix.lower() in (".prefab",".mat",".png",".tga",".tif",".psd",".txt")}
for r in rows.values():
 r["target"]="Assets/ThirdParty/VisualWorld06/Nature/"+r["path"].split("Assets/",1)[1]
with gzip.open(index["archive"],"rb") as compressed,tarfile.open(fileobj=compressed,mode="r|") as package:
 for member in package:
  parts=member.name.strip("./").split("/")
  if len(parts)!=2 or parts[0] not in rows or parts[1] not in ("asset","asset.meta"):continue
  target=(stage/"Nature"/rows[parts[0]]["target"]).resolve();assert target.is_relative_to(stage.resolve())
  if parts[1]=="asset.meta":target=Path(str(target)+".meta")
  target.parent.mkdir(parents=True,exist_ok=True)
  with package.extractfile(member) as source,target.open("wb") as output:shutil.copyfileobj(source,output)
# Source files are preserved byte-for-byte. Refuse any GUID collision or overwrite.
existing={}
for meta in (project/"Assets").rglob("*.meta"):
 text=meta.read_text(encoding="utf-8-sig",errors="ignore");match=re.search(r"^guid:\s*([a-f0-9]{32})",text,re.M)
 if match:existing[match[1]]=meta
planned=[]
for vendor in ("Pagan","Nature","Viking"):
 for source in (stage/vendor/"Assets").rglob("*"):
  if not source.is_file():continue
  relative=source.relative_to(stage/vendor)
  target=(project/relative).resolve()
  assert target.is_relative_to(project/"Assets/ThirdParty/VisualWorld06")
  if target.suffix.lower() in (".cs",".dll",".exe",".asmdef",".unity",".lighting"):raise ValueError(str(target))
  if source.suffix==".meta":
   match=re.search(r"^guid:\s*([a-f0-9]{32})",source.read_text(encoding="utf-8-sig",errors="ignore"),re.M)
   if match and match[1] in existing and existing[match[1]].resolve()!=target:raise ValueError("Existing GUID: "+match[1])
  if target.exists() and hashlib.sha256(target.read_bytes()).digest()!=hashlib.sha256(source.read_bytes()).digest():raise ValueError("Refuse overwrite: "+str(target))
  planned.append((source,target))
for source,target in planned:
 if target.exists():continue
 target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(source,target)
summary={"installed_files":len(planned),"bytes":sum(s.stat().st_size for s,t in planned),"vendors":["Pagan","Nature","Viking"],"source_archives_unchanged":True,"scripts_scenes_settings_imported":0}
(logs/"installed-art.json").write_text(json.dumps(summary,indent=2),encoding="utf-8")
print(json.dumps(summary))
