"""Restore exact, separately licensed external assets; never replace differing files."""
from pathlib import Path
import argparse,json,hashlib,shutil
p=argparse.ArgumentParser();p.add_argument('--source-project',required=True);p.add_argument('--apply',action='store_true');a=p.parse_args();r=Path(__file__).resolve().parents[2];source=Path(a.source_project).resolve();target=r/'ProyectoRPGRTS';rows=json.loads((r/'Docs/DEPENDENCIAS_EXTERNAS_R7.json').read_text(encoding='utf-8-sig'))['files']
def sha(f):return hashlib.sha256(f.read_bytes()).hexdigest()
missing=[];different=[];ready=[]
for row in rows:
 rel=Path(row['path']);assert not rel.is_absolute() and '..' not in rel.parts
 s=source/rel;t=target/rel
 if t.exists():
  if sha(t)!=row['sha256']:different.append(row['path'])
  continue
 if not s.is_file() or sha(s)!=row['sha256']:missing.append(row['path'])
 else:ready.append((s,t))
print(json.dumps({'exactAvailableToCopy':len(ready),'sourceMissingOrDifferent':len(missing),'existingDestinationDifferent':len(different),'apply':a.apply}))
if different:raise SystemExit('Refusing to overwrite differing destination files.')
if a.apply:
 for s,t in ready:t.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(s,t)
if missing:raise SystemExit('External set incomplete; review manifest. No substitute assets generated.')
