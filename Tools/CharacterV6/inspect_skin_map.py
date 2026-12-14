from pathlib import Path
from PIL import Image,ImageChops,ImageStat
import json
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');folder=root/'ProyectoRPGRTS/Assets/LocalOnly/Tripo/CharacterV6/QualityPilot/OrcWarrior/TexturesBaked'
base=Image.open(folder/'BaseColor.png').convert('RGB');h,s,v=base.convert('HSV').split()
mask=ImageChops.multiply(h.point(lambda x:255 if 33<=x<=58 else 0),s.point(lambda x:255 if x>=55 else 0));mask=ImageChops.multiply(mask,v.point(lambda x:255 if x>=35 else 0))
metal=Image.open(folder/'Metallic.png').convert('L');rough=Image.open(folder/'Roughness.png').convert('L');count=ImageStat.Stat(mask).sum[0]/255
result={'skin_candidate_texel_percent':100*count/(base.width*base.height),'metal_mean_01':ImageStat.Stat(metal,mask).mean[0]/255,'rough_mean_01':ImageStat.Stat(rough,mask).mean[0]/255,'mask_method':'olive hue33..58/255, saturation>=55, value>=35; excludes neutral steel, blue/black fabric and red; physical-map review only'}
(root/'ProyectoRPGRTS/Logs/CharacterV6/skin-pbr-probe.json').write_text(json.dumps(result,indent=2),encoding='utf-8');print(json.dumps(result))
