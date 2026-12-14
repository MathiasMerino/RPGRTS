from pathlib import Path
import sys
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
assert Path.cwd().resolve()==root.resolve()
name=sys.argv[1];assert name in {'ELF_Warrior','ELF_Mage','ELF_Monk'}
s=(root/'Tools/MasterV8/copy_to_unity.py').read_text(encoding='utf-8')
s=s.replace("if name not in {'DWARF_Warrior','DWARF_Mage','DWARF_Monk','ORC_Mage','ORC_Monk'}","if name not in {'ELF_Warrior','ELF_Mage','ELF_Monk'}")
s=s.replace("LocalProduction/MasterV8","LocalProduction/Refinement09").replace("Assets/LocalOnly/Tripo/MasterV8/Characters","Assets/LocalOnly/Tripo/Refinement09/Characters")
exec(compile(s,str(root/'Tools/MasterV8/copy_to_unity.py'),'exec'))
