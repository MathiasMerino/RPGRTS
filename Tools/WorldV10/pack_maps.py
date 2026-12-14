from PIL import Image,ImageOps
from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
for name in ['Portal','Statue']:
 d=root/'ProyectoRPGRTS/Assets/LocalOnly/TripoEnvironment/WorldV10'/name
 m=Image.open(next(d.glob('*_metallic.jpg'))).convert('L')
 r=Image.open(next(d.glob('*_roughness.jpg'))).convert('L')
 Image.merge('RGBA',(m,m,m,ImageOps.invert(r))).save(d/'MetalSmooth.png')
print('Two URP metallic/smoothness maps packed; original maps preserved')
