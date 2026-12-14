from pathlib import Path
import shutil,json
from PIL import Image,ImageOps
root=Path.cwd();assert str(root).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
folder=root/'ProyectoRPGRTS/Assets/LocalOnly/Tripo/MasterV5/ElfWarrior'
if folder.exists():raise RuntimeError('Candidate folder already exists')
folder.mkdir(parents=True)
shutil.copy2(root/'LocalProduction/MasterV5/ElfWarrior_Reviewed/ElfWarrior_MasterV5.fbx',folder/'ElfWarrior_MasterV5.fbx')
src=root/'LocalProduction/MasterV5/ElfWarrior_Export'
for role,target in [('basecolor','BaseColor.jpg'),('normal','Normal.jpg'),('metallic','Metallic.jpg'),('roughness','Roughness.jpg')]:
 p=next(src.rglob('*_'+role+'.jpg'));shutil.copy2(p,folder/target)
metal=Image.open(folder/'Metallic.jpg').convert('L')
rough=Image.open(folder/'Roughness.jpg').convert('L')
blank=Image.new('L',metal.size,0)
Image.merge('RGBA',(metal,blank,blank,ImageOps.invert(rough))).save(folder/'MetallicSmoothness.png')
print(json.dumps({'candidate_folder':str(folder.relative_to(root)),'maps_2K':5,'source_untouched':True}))
