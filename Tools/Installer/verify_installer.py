from pathlib import Path
import json,hashlib,sys
root=Path(__file__).resolve().parents[2]
assert Path.cwd().resolve()==root
mode=sys.argv[1]
if mode=='payload':
 target=Path(sys.argv[2]).resolve();assert target.is_relative_to(root/'Builds')
 rows=json.loads((root/'Tools/Installer/payload.json').read_text(encoding='utf-8-sig'))
 for row in rows:
  path=(target/row['path']).resolve();assert path.is_relative_to(target) and path.is_file(),row['path']
  with path.open('rb') as f:assert hashlib.file_digest(f,'sha256').hexdigest()==row['sha256'],row['path']
 print(json.dumps({'verifiedFiles':len(rows),'sha256':'PASS'}))
elif mode=='snapshot':
 out=Path(sys.argv[2]).resolve();assert out.is_relative_to(root/'ProyectoRPGRTS/Logs')
 previous=json.loads((root/'LocalBackups/V112R3-saves-20261208-223946/manifest.json').read_text(encoding='utf-8-sig'))
 parents={Path(row['source']).parent for row in previous};files={p for parent in parents for p in parent.iterdir() if p.is_file()}
 data=[]
 for path in sorted(files):
  with path.open('rb') as f:sha=hashlib.file_digest(f,'sha256').hexdigest()
  data.append({'path':str(path),'sha256':sha})
 out.write_text(json.dumps(data,indent=2),encoding='utf-8');print(json.dumps({'count':len(data)}))
elif mode=='saves':
 rows=json.loads(Path(sys.argv[2]).read_text(encoding='utf-8-sig'))
 for row in rows:
  path=Path(row['path']);assert path.is_file(),row['path']
  with path.open('rb') as f:assert hashlib.file_digest(f,'sha256').hexdigest()==row['sha256'],row['path']
 print(json.dumps({'preservedFiles':len(rows),'sha256':'PASS'}))
else:raise ValueError(mode)
