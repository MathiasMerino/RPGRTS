import pathlib,zipfile,shutil,json
root=pathlib.Path.cwd().resolve()
if root!=pathlib.Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME'):raise ValueError('Wrong root')
for name in ['Portal','Statue']:
 src=root/'LocalProduction/WorldV10'/name
 target=src/'Original'
 target.mkdir(exist_ok=True)
 with zipfile.ZipFile(src/'source.zip') as z:
  for info in z.infolist():
   dest=(target/info.filename).resolve()
   if not dest.is_relative_to(target.resolve()):raise ValueError('Unsafe zip path')
   if info.file_size>200_000_000:raise ValueError('Unexpected size')
  z.extractall(target)
 print(name,[str(p.relative_to(target)) for p in target.rglob('*') if p.is_file()])
dest=root/'ProyectoRPGRTS/Assets/06_Environment/WorldV10/Models'
dest.mkdir(parents=True,exist_ok=True)
kit=dest/'WorldV10_Kit.fbx'
if not kit.exists():shutil.copy2(root/'LocalProduction/WorldV10/ModularKit/WorldV10_Kit.fbx',kit)
