"""Select a dependency-closed art subset from owned local caches. No network, scripts, scenes or project settings."""
from pathlib import Path
import json,gzip,tarfile,re,hashlib,shutil
root=Path.cwd().resolve()
assert root==Path(r"C:\Users\Mathy\Desktop\PROYECTO GAME").resolve()
logs=root/"ProyectoRPGRTS/Logs/VisualWorld06";stage=root/"LocalBackups/VisualWorld06-vendor-staging"
stage.mkdir(parents=True,exist_ok=True)
guid_pattern=re.compile(r"\b[a-fA-F0-9]{32}\b")
reports=[]
for info in sorted(logs.glob("*.json")):
 data=json.loads(info.read_text(encoding="utf-8"))
 if not isinstance(data,dict) or "entries" not in data:continue
 records={r["guid"]:r for r in data["entries"]}
 for row in records.values():row["path"]=row["path"].splitlines()[0].rstrip("\0")
 name=data["name"]
 label="Viking" if name.startswith("Viking") else "Nature" if name.startswith("Nature") else "Pagan" if name.startswith("Stylized") else "MedievalDemo"
 texts={};metas={}
 with gzip.open(data["archive"],"rb") as compressed,tarfile.open(fileobj=compressed,mode="r|") as package:
  for member in package:
   bits=member.name.strip("./").split("/")
   if len(bits)!=2 or bits[0] not in records:continue
   guid,leaf=bits;row=records[guid]
   if leaf=="asset.meta":metas[guid]=package.extractfile(member).read()
   elif leaf=="asset" and member.size<4000000 and Path(row["path"]).suffix.lower() in (".prefab",".mat",".shadergraph",".shadersubgraph",".shader",".hlsl",".txt",".json",".md"):
    texts[guid]=package.extractfile(member).read()
 seeds=[]
 if label=="Viking":
  wanted={"pf_build_small_house_01","pf_build_small_house_tall_roof_01","pf_build_small_house_straw_roof_01","pf_build_barracks_single_01","pf_build_bighouse_02","pf_build_blacksmith_01","pf_build_storage_01","pf_build_big_storage_01","pf_fence_01","pf_fence_02","pf_barrel_01","pf_buckets_01","pf_logpile_01","pf_plankpile_01","pf_torch_stick_01","pf_boulder_01","pf_boulder_02_025","pf_pillar_03","pf_menhir_02","pf_scaffold_01","pf_plankpath_01","GreenBush_Var01_Prefab","Fern_var01_Prefab","Meadow_Grass_01_Var2_Prefab","PH_Plant_Perennials_a2_1x1x2_B_Prefab"}
  seeds=[g for g,r in records.items() if Path(r["path"]).suffix.lower()==".prefab" and Path(r["path"]).stem in wanted]
 elif label=="Pagan":
  seeds=[g for g,r in records.items() if "/Prefabs/" in r["path"] and Path(r["path"]).stem in ("House_1","Wheelbarrow","Sack_closed_2","Flower_1","Grass_1","Bush_2","Chest_plank_apple","Fence_1")]
 elif label=="Nature":seeds=[g for g,r in records.items() if "/Nature/" in r["path"] and Path(r["path"]).suffix==".prefab"]
 else:seeds=[g for g,r in records.items() if "/Real Ivy/" in r["path"] and Path(r["path"]).suffix==".prefab"]
 allowed={".prefab",".fbx",".obj",".mat",".png",".tga",".tif",".tiff",".psd",".jpg",".jpeg",".asset",".shadergraph",".shadersubgraph",".shader",".hlsl",".cginc",".txt",".md",".json"}
 selected=set();missing=set();blocked=set()
 def visit(g):
  if g in selected or g not in records:return
  row=records[g];suffix=Path(row["path"]).suffix.lower()
  if suffix not in allowed:blocked.add(row["path"]);return
  selected.add(g)
  content=texts.get(g,b"")+metas.get(g,b"")
  for ref in guid_pattern.findall(content.decode("utf-8","ignore")):
   ref=ref.lower()
   if ref==g or ref.startswith("00000000"):continue
   if ref in records:visit(ref)
   else:missing.add(ref)
 for g in seeds:visit(g)
 # A demo referencing commercial meshes/materials remains reference-only.
 if label=="MedievalDemo":selected=set()
 for g,r in records.items():
  if Path(r["path"]).suffix.lower() in (".txt",".md") and "Standard Assets" not in r["path"] and "Water System" not in r["path"]:selected.add(g)
 output=stage/label
 rowmap={}
 for g in selected:
  original=Path(records[g]["path"])
  if original.parts[0]!="Assets" or ".." in original.parts:raise ValueError(str(original))
  # Preserve original hierarchy below a single vendor scope; all links are GUID based.
  path=Path("Assets/ThirdParty/VisualWorld06")/label/Path(*original.parts[1:])
  rowmap[g]={"guid":g,"source":str(original).replace("\\","/"),"target":str(path).replace("\\","/"),"bytes":records[g].get("bytes",0)}
 with gzip.open(data["archive"],"rb") as compressed,tarfile.open(fileobj=compressed,mode="r|") as package:
  for member in package:
   bits=member.name.strip("./").split("/")
   if len(bits)!=2 or bits[0] not in rowmap or bits[1] not in ("asset","asset.meta"):continue
   row=rowmap[bits[0]];path=(output/row["target"]).resolve()
   assert path.is_relative_to(output.resolve())
   if bits[1]=="asset.meta":path=Path(str(path)+".meta")
   path.parent.mkdir(parents=True,exist_ok=True)
   with package.extractfile(member) as source,path.open("wb") as target:shutil.copyfileobj(source,target)
 report={"package":name,"label":label,"archive":data["archive"],"seed_prefabs":[records[g]["path"] for g in seeds],"selected":list(rowmap.values()),"missing_external_guids":sorted(missing),"excluded_dependencies":sorted(blocked),"uncompressed_mb":round(sum(r["bytes"] for r in rowmap.values())/1048576,1)}
 (logs/(label+"-selection.json")).write_text(json.dumps(report,indent=2),encoding="utf-8")
 reports.append(report)
 print(json.dumps({k:len(v) if k in ("selected","seed_prefabs","missing_external_guids","excluded_dependencies") else v for k,v in report.items() if k not in ("archive",)}),flush=True)
(logs/"selected-art-summary.json").write_text(json.dumps(reports,indent=2),encoding="utf-8")
