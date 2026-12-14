from pathlib import Path
import zipfile,sys
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
assert Path.cwd().resolve()==root.resolve()
name=sys.argv[1];assert name in {'ELF_Mage','ELF_Monk'}
src=root/'LocalProduction/Refinement09'/name/'RiggedExport.zip'
dst=src.parent/'RiggedExport'
assert not dst.exists()
with zipfile.ZipFile(src) as z:
    for f in z.infolist():
        assert (dst/f.filename).resolve().is_relative_to(dst.resolve())
        assert f.file_size<200_000_000
    z.extractall(dst)
print(name,'extracted',len(list(dst.rglob('*.fbx'))),'FBX')
