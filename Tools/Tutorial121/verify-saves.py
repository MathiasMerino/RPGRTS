from pathlib import Path
import json,hashlib
r=Path.cwd();q=r/'ProyectoRPGRTS/Logs/Tutorial121';rows=json.loads(Path(json.loads((q/'protected-inputs.json').read_text())['manifest']).read_text());bad=[p['source'] for p in rows if not Path(p['source']).exists() or hashlib.sha256(Path(p['source']).read_bytes()).hexdigest()!=p['sha256']];out={'success':not bad,'files':len(rows),'mismatches':bad};(q/'protected-result.json').write_text(json.dumps(out,indent=2));print(json.dumps(out))
