"""Prepare a fresh clone without requiring the author's optional Editor bridge path."""
from pathlib import Path
import argparse,json,shutil,datetime
p=argparse.ArgumentParser();p.add_argument('--apply',action='store_true');args=p.parse_args()
r=Path(__file__).resolve().parents[2];project=r/'ProyectoRPGRTS';manifest=project/'Packages/manifest.json';lock=project/'Packages/packages-lock.json';d=json.loads(manifest.read_text(encoding='utf-8-sig'));name='com.tripo3d.unitybridge';value=d['dependencies'].get(name,'')
if not value.startswith('file:'):print('No external Tripo bridge path to repair.');raise SystemExit()
source=Path(value[5:]);source=source if source.is_absolute() else manifest.parent/source
if (source/'package.json').exists():print('Optional Tripo Editor bridge is present; no change.');raise SystemExit()
print('Missing optional Tripo Editor bridge. Remove its machine-specific dependency from this clone only.')
if not args.apply:print('Dry run; add --apply to back up manifests and remove the optional dependency.');raise SystemExit()
backup=r/'LocalBackups'/('CloneSetup-'+datetime.datetime.now().strftime('%Y%m%d-%H%M%S'));backup.mkdir(parents=True,exist_ok=False)
for f in [manifest,lock]:
 if f.exists():shutil.copy2(f,backup/f.name)
d['dependencies'].pop(name);manifest.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
if lock.exists():
 d=json.loads(lock.read_text(encoding='utf-8-sig'));d['dependencies'].pop(name,None);lock.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
print('Prepared clone; manifests backed up. Asset Store dependencies remain separately required.')
