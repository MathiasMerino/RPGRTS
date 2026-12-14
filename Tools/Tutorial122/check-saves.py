from pathlib import Path
import json,hashlib
r=Path.cwd();meta=json.loads((r/'ProyectoRPGRTS/Logs/Tutorial122/protected-inputs.json').read_text(encoding='utf-8-sig'));rows=json.loads(Path(meta['manifest']).read_text(encoding='utf-8-sig'));bad=[x['source'] for x in rows if hashlib.sha256(Path(x['source']).read_bytes()).hexdigest()!=x['sha256']];assert not bad,bad
print('Protected original saves SHA: PASS',len(rows))
