from pathlib import Path,PurePosixPath
import json,zipfile,datetime,hashlib,shutil
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
logs=root/'ProyectoRPGRTS/Logs/Refinement11'
report=json.loads((logs/'release-package.json').read_text(encoding='utf-8-sig'))
source=Path(report['zip']).resolve();assert source.is_relative_to(root/'Builds')
assert shutil.disk_usage(root).free>3*1024**3
target=root/'Builds/Validation'/('V11Portable-'+datetime.datetime.now(datetime.timezone.utc).strftime('%Y%m%d-%H%M%S'))
assert not target.exists();target.mkdir(parents=True)
with zipfile.ZipFile(source) as archive:
 for item in archive.infolist():
  dest=(target/item.filename).resolve()
  assert dest.is_relative_to(target) and not PurePosixPath(item.filename).is_absolute()
 archive.extractall(target)
exe=target/'AetherniaAlfa04/Aethernia.exe'
original=Path(json.loads((logs/'windows-build.json').read_text())['output'])
def sha(p):
 with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
assert exe.exists() and sha(exe)==sha(original)
shutil.copy2(logs/'windows-smoke-process.json',logs/'windows-smoke-original.json')
(logs/'portable-extracted.json').write_text(json.dumps({'exe':str(exe),'zip':str(source),'exeSha256':sha(exe),'sameBinary':True},indent=2))
print('Portable ZIP extracted safely; executable SHA matches original build.')
