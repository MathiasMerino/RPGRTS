from pathlib import Path
import shutil,json
from PIL import Image,ImageOps
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
src=root/'LocalProduction/CharacterV6/QualityPilot/ORC_Warrior_Optimized_Decimate'
manifest=json.loads((src/'manifest.json').read_text(encoding='utf-8'))
dest=root/'ProyectoRPGRTS/Assets/LocalOnly/Tripo/CharacterV6/QualityPilot/OrcWarrior'
if dest.exists():raise SystemExit('Preserve existing assets')
dest.mkdir(parents=True)
for file in ['ORC_Warrior_High_Preserved.fbx','ORC_Warrior_Optimized_Apose.fbx']:shutil.copy2(src/file,dest/file)
high=root/'LocalProduction/CharacterV6/QualityPilot/ORC_Warrior_HighOriginal'
for category,base in [('TexturesHigh',high),('TexturesBaked',src)]:
 folder=dest/category;folder.mkdir()
 for role in ['BaseColor','Normal','Metallic','Roughness']:
  file=next(base.rglob('*_'+role.lower()+'.jpg')) if category=='TexturesHigh' else base/(role+'.png')
  with Image.open(file) as im:im.save(folder/(role+'.png'))
 metal=Image.open(folder/'Metallic.png').convert('L');rough=Image.open(folder/'Roughness.png').convert('L');black=Image.new('L',metal.size,0)
 Image.merge('RGBA',(metal,black,black,ImageOps.invert(rough))).save(folder/'MetallicSmoothness.png')
 if category=='TexturesBaked':shutil.copy2(base/'AO.png',folder/'AO.png')
print(json.dumps({'destination':str(dest.relative_to(root)),'triangles':manifest['triangles'],'source':manifest['source_triangles'],'maps4k':True,'main_modified':False,'rigged':False}))
