from pathlib import Path
import shutil,json,hashlib,zipfile
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
src=root/'LocalProduction/CharacterV6/References';src.mkdir(exist_ok=True)
mapping={'ELF_Mage':'01_34_41 PM-2','ELF_Warrior':'01_34_47 PM-3','ELF_Monk':'01_34_50 PM-4','DWARF_Warrior':'01_34_56 PM-6','DWARF_Mage':'01_35_08 PM-8','DWARF_Monk':'01_34_59 PM-7','ORC_Mage':'01_34_34 PM-1','ORC_Monk':'01_34_53 PM-5'}
rows=[]
for name,stamp in mapping.items():
 p=Path(r'C:/Users/Mathy/Downloads')/f'ChatGPT Image Nov 29, 2026, {stamp}.png'
 dest=src/(name+'_Original.png')
 digest=hashlib.sha256(p.read_bytes()).hexdigest()
 if dest.exists():
  assert hashlib.sha256(dest.read_bytes()).hexdigest()==digest,'Changed source'
 else:shutil.copy2(p,dest)
 rows.append({'character':name,'source':str(p),'copy':str(dest.relative_to(root)),'sha256':digest,'mapping':'ELF_Warrior armored reference provisionally assigned; clarification requested' if name=='ELF_Warrior' else 'identified visually'})
(src/'references.json').write_text(json.dumps({'references':rows,'missing':['ORC_Warrior'],'originals_modified':False,'body_edit':'ELF_Mage_Body_NoStaff.png; original identity/clothing preserved, staff removed with built-in imagegen','staff_edit':'ELF_Staff.png; separate image derived from original crown and reconstructed hidden shaft'},indent=2),encoding='utf-8')
arc=root/'LocalProduction/CharacterV6/Pilot/ELF_Staff_Original.zip'
if arc.exists():
 out=arc.with_name('ELF_Staff_Export')
 if not out.exists():
  with zipfile.ZipFile(arc) as z:
   if z.testzip():raise SystemExit('Corrupt export')
   for info in z.infolist():
    if not (out/info.filename).resolve().is_relative_to(out.resolve()):raise SystemExit('Unsafe archive path')
   z.extractall(out)
print(json.dumps({'originals_preserved':len(rows),'missing_reference':['ORC_Warrior'],'staff_fbx_files':len(list((root/'LocalProduction/CharacterV6/Pilot/ELF_Staff_Export').rglob('*.fbx')))}))
