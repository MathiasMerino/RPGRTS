from pathlib import Path
import re,json
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
assert Path.cwd().resolve()==r.resolve()
p=r/'ProyectoRPGRTS'
roots=[p/'Assets/LocalOnly/Tripo/DerivedRaces26',p/'Assets/Art/Environments/Aethernia/VisibleFix26']
files=[f for root in roots for f in root.rglob('*') if f.is_file() and f.suffix!='.meta']
files+=[p/'Assets/03_Scripts/Runtime/Presentation/RacialVisualIdentity.cs']
missing=[];invalid=[];seen={}
for f in files:
 meta=Path(str(f)+'.meta')
 if not meta.exists():missing.append(str(f.relative_to(p)));continue
 m=re.search(r'^guid:\s*([0-9a-f]{32})\s*$',meta.read_text(encoding='utf-8-sig'),re.M)
 if not m:invalid.append(str(meta.relative_to(p)));continue
 seen.setdefault(m.group(1),[]).append(str(f.relative_to(p)))
duplicates=[v for v in seen.values() if len(v)>1]
data={'filesChecked':len(files),'missingMeta':missing,'invalidGuid':invalid,'duplicateGuidInScope':duplicates,'scopeOnly':True}
(p/'Logs/VisibleFix26/meta-check.json').write_text(json.dumps(data,indent=2),encoding='utf-8')
print(json.dumps(data))
if missing or invalid or duplicates:raise SystemExit(1)
