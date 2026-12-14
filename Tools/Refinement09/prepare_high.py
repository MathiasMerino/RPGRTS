from pathlib import Path
import sys
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
assert Path.cwd().resolve()==root.resolve()
name=sys.argv[sys.argv.index('--')+1]
assert name in {'ELF_Warrior','ELF_Mage','ELF_Monk'}
s=(root/'Tools/MasterV8/prepare_high_fbx.py').read_text(encoding='utf-8')
s=s.replace("height=1.35 if tag.startswith('DWARF') else 1.98","height=1.88")
s=s.replace("out=root/'LocalProduction/MasterV8'/tag","out=root/'LocalProduction/Refinement09'/tag")
exec(compile(s,str(root/'Tools/MasterV8/prepare_high_fbx.py'),'exec'))
