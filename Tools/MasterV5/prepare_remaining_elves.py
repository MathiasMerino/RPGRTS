import sys,zipfile,json,shutil
from pathlib import Path
root=Path.cwd();assert str(root).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
for cls in ['mage','monk']:
    name='Elf'+cls.title();folder=root/'LocalProduction/MasterV5'/f'{name}_Export'
    if folder.exists():raise RuntimeError('Source already extracted: '+name)
    with zipfile.ZipFile(root/'LocalProduction/MasterV5'/f'Elf_{cls}_StudioOriginal.zip') as z:
        assert all((folder/n).resolve().is_relative_to(folder.resolve()) for n in z.namelist())
        z.extractall(folder)
    s=(root/'Tools/MasterV5/prepare_elf_forward.py').read_text(encoding='utf-8').replace('ElfWarrior',name)
    p=root/'Tools/MasterV5'/f'prepare_{cls}_review.py';p.write_text(s,encoding='utf-8')
    print(p.name)
