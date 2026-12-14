from pathlib import Path
import zipfile,sys
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
archive=root/sys.argv[1];out=root/sys.argv[2]
if out.exists():raise SystemExit('Do not overwrite delivery')
with zipfile.ZipFile(archive) as z:
 if z.testzip():raise SystemExit('Corrupt archive')
 for i in z.infolist():
  if not (out/i.filename).resolve().is_relative_to(out.resolve()):raise SystemExit('Unsafe archive')
 z.extractall(out)
print('Original archive preserved; extracted '+str(len(list(out.rglob('*'))))+' entries')
