from pathlib import Path
import json,zipfile,hashlib
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
logs=root/'ProyectoRPGRTS/Logs/Refinement111';report=json.loads((logs/'release-package-r2.json').read_text(encoding='utf-8-sig'))
archive=Path(report['zip']);assert archive.is_relative_to(root/'Builds')
with archive.open('rb') as f:assert hashlib.file_digest(f,'sha256').hexdigest()==report['sha256']
destination=root/'Builds/AetherniaAlpha042Extract';assert not destination.exists(),'Preserve prior extraction'
with zipfile.ZipFile(archive) as z:
    for entry in z.infolist():assert (destination/entry.filename).resolve().is_relative_to(destination.resolve()),'Unsafe archive path'
    assert z.testzip() is None
    destination.mkdir();z.extractall(destination)
exe=destination/'AetherniaAlfa042/Aethernia.exe';original=Path(json.loads((logs/'windows-build-r2.json').read_text(encoding='utf-8-sig'))['output'])
assert hashlib.sha256(exe.read_bytes()).digest()==hashlib.sha256(original.read_bytes()).digest()
for file in original.parent.rglob('*'):
    if not file.is_file():continue
    relative=file.relative_to(original.parent)
    if any('DoNotShip' in part or 'DontShip' in part for part in relative.parts):continue
    actual=exe.parent/relative;assert actual.is_file() and actual.stat().st_size==file.stat().st_size,relative
(logs/'portable-extracted-r2.json').write_text(json.dumps({'zipSHA':report['sha256'],'executable':str(exe),'byteIdenticalExecutable':True,'allShippedFilesPresent':True,'crc':'PASS'},indent=2),encoding='utf-8')
print(str(exe))
