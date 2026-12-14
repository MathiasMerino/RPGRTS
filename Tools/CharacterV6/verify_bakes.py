from pathlib import Path
from PIL import Image,ImageStat
import json,hashlib
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
folder=root/'LocalProduction/CharacterV6/QualityPilot/ORC_Warrior_Optimized_DecimateV2';rows=[]
for role in ['BaseColor','Metallic','Roughness','Normal','AO']:
 path=folder/(role+'.png')
 with Image.open(path) as im:
  im.load();size=4096 if role!='AO' else 2048
  assert im.size==(size,size),(role,im.size)
  extrema=im.getextrema();stat=ImageStat.Stat(im)
  assert any(hi>lo for lo,hi in extrema[:3]),'Empty/constant bake '+role
  rows.append({'map':role,'resolution':list(im.size),'mode':im.mode,'extrema':extrema,'mean':stat.mean,'sha256':hashlib.sha256(path.read_bytes()).hexdigest()})
data={'maps':rows,'file_checks':'PASS','visual_approval':False,'source_geometry':950724,'candidate_geometry':70000,'not_a_quad_retopology':True}
(root/'ProyectoRPGRTS/Logs/CharacterV6/bake-files.json').write_text(json.dumps(data,indent=2),encoding='utf-8')
print(json.dumps({'maps_checked':len(rows),'4K_maps':4,'AO_2K':True,'file_checks':'PASS','visual_check':'pending native comparison'}))
