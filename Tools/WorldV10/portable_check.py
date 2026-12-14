from pathlib import Path
import zipfile,json,hashlib,shutil
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
logs=root/'ProyectoRPGRTS/Logs/WorldV10';receipt=json.loads((logs/'release-package.json').read_text(encoding='utf-8-sig'))
dest=(root/'Builds/QA_Alpha03Portable').resolve();assert dest.is_relative_to(root/'Builds') and not dest.exists()
dest.mkdir()
with zipfile.ZipFile(receipt['zip']) as archive:
 for info in archive.infolist():
  path=(dest/info.filename).resolve()
  assert path.is_relative_to(dest),'Unsafe distribution archive path'
 archive.extractall(dest)
exe=dest/'AetherniaAlfa03/Aethernia.exe'
assert hashlib.sha256(exe.read_bytes()).digest()==hashlib.sha256((root/'Builds/AetherniaAlpha03Windows/Aethernia.exe').read_bytes()).digest()
shutil.copy2(logs/'windows-smoke-process.json',logs/'windows-smoke-built.json')
print(str(exe))
