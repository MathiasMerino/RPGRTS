from pathlib import Path
import json,hashlib
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==r
manifest=json.loads((r/'LocalBackups/V112-user-saves-20261207-034322/manifest.json').read_text(encoding='utf-8'))
checks=[{'path':e['source'],'unchanged':Path(e['source']).is_file() and hashlib.sha256(Path(e['source']).read_bytes()).hexdigest()==e['sha256']} for e in manifest]
result={'success':all(e['unchanged'] for e in checks),'files':len(checks),'checks':checks}
(r/'ProyectoRPGRTS/Logs/Refinement112/originals-sha-check.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
print('Originales/pointer SHA256:',result['files'],'PASS' if result['success'] else 'CHANGED — no restore attempted')
