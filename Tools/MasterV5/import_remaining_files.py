from pathlib import Path
import shutil
from PIL import Image,ImageOps
root=Path.cwd();assert str(root).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
source_code=(root/'Tools/MasterV5/ImportElf.cs').read_text(encoding='utf-8')
for cls in ['mage','monk']:
 name='Elf'+cls.title();folder=root/'ProyectoRPGRTS/Assets/LocalOnly/Tripo/MasterV5'/name
 if folder.exists():raise RuntimeError('Candidate directory exists: '+name)
 folder.mkdir()
 shutil.copy2(root/'LocalProduction/MasterV5'/f'{name}_Forward'/f'{name}_MasterV5.fbx',folder/f'{name}_MasterV5.fbx')
 src=root/'LocalProduction/MasterV5'/f'{name}_Export'
 for role,target in [('basecolor','BaseColor.jpg'),('normal','Normal.jpg'),('metallic','Metallic.jpg'),('roughness','Roughness.jpg')]:shutil.copy2(next(src.rglob('*_'+role+'.jpg')),folder/target)
 m=Image.open(folder/'Metallic.jpg').convert('L');r=Image.open(folder/'Roughness.jpg').convert('L');blank=Image.new('L',m.size,0)
 Image.merge('RGBA',(m,blank,blank,ImageOps.invert(r))).save(folder/'MetallicSmoothness.png')
 s=source_code.replace('MasterV5ImportElf','MasterV5Import'+name).replace('ElfWarrior',name).replace('Find("warrior","human")',f'Find("{cls}","human")').replace('id.ClassId="warrior"',f'id.ClassId="{cls}"').replace('float yaw=-Mathf.Atan2(foot.x,foot.z)*Mathf.Rad2Deg','float yaw=0').replace('elf-warrior-import.json',f'elf-{cls}-import.json')
 (root/'Tools/MasterV5'/f'Import{name}.cs').write_text(s,encoding='utf-8')
print('Two new independent PBR model folders staged; original ZIPs untouched')
