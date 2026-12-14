import pathlib,json,hashlib,zipfile
from PIL import Image
root=pathlib.Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert pathlib.Path.cwd().resolve()==root
checks=[];maps={}
def check(ok,label):
 if not ok:raise AssertionError(label)
 checks.append(label)
for name in ['Portal','Statue']:
 source=root/'LocalProduction/WorldV10'/name/'source.zip'
 with zipfile.ZipFile(source) as z:check(z.testzip() is None,name+' original ZIP CRC')
 asset=root/'ProyectoRPGRTS/Assets/LocalOnly/TripoEnvironment/WorldV10'/name
 sizes={}
 for role in ['basecolor','normal','metallic','roughness']:
  path=next(asset.glob('*_'+role+'.jpg'))
  with Image.open(path) as im:
   im.verify()
  with Image.open(path) as im:sizes[role]=im.size
  check(min(sizes[role])>=4096,name+' '+role+' 4K verified')
 with Image.open(asset/'MetalSmooth.png') as packed:
  check(packed.mode=='RGBA' and packed.size==sizes['metallic'],name+' URP metallic/smoothness packing')
 check((asset/(name+'.fbx')).stat().st_size>10000,name+' optimized FBX delivered')
 maps[name]=sizes
kit=json.loads((root/'LocalProduction/WorldV10/ModularKit/metrics.json').read_text())
check(len(kit)==7 and all(n>0 for n in kit.values()),'seven Blender modules with nonempty triangle counts')
manifest=json.loads((root/'Tools/WorldV10/Staged/manifest.json').read_text())
for e in manifest:
 p=root/e['target'];prepared=root/e['staged']
 check(hashlib.sha256(prepared.read_bytes()).hexdigest()==e['prepared'],'checkpoint SHA '+prepared.name)
 check(hashlib.sha256(p.read_bytes()).hexdigest()==e['baseline'] if e['baseline'] else not p.exists(),'live baseline preserved '+p.name)
p=root/'ProyectoRPGRTS/Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity'
b=root/'LocalBackups/20261204T014624Z-manual-928107'/p.relative_to(root)
check(hashlib.sha256(p.read_bytes()).digest()==hashlib.sha256(b.read_bytes()).digest(),'MAIN byte-identical')
report={'success':True,'checks':checks,'passed':len(checks),'textureDimensions':maps,'kitTriangles':kit,'unityValidation':'BLOCKED: low disk modal; no scene authoring, compile, Play or build claimed'}
(root/'ProyectoRPGRTS/Logs/WorldV10/offline-validation.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
print(json.dumps({'passed':len(checks),'unity':'blocked','textures':maps,'kitTriangles':sum(kit.values())}))
