from pathlib import Path
import shutil,sys,json
import numpy as np
from PIL import Image
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
if Path.cwd().resolve()!=root.resolve():raise RuntimeError('Wrong workspace')
name=sys.argv[1]
if name not in {'DWARF_Warrior','DWARF_Mage','DWARF_Monk','ORC_Mage','ORC_Monk'}:raise RuntimeError('Unknown character')
base=root/'LocalProduction/MasterV8'/name
report=json.loads((base/'RiggedReviewed/manifest.json').read_text())
if report['unweighted'] or not report['UV_after_pose_unchanged']:raise RuntimeError('Source validation failed')
final=root/'ProyectoRPGRTS/Assets/LocalOnly/Tripo/MasterV8/Characters'/name
if final.exists():raise RuntimeError('Preserve existing import')
dest=base/'UnityStaging'
if dest.exists():raise RuntimeError('Inspect prior staging before resuming')
(dest/'Textures').mkdir(parents=True)
shutil.copy2(base/'RiggedReviewed'/(name+'_Humanoid_Forward.fbx'),dest/(name+'_Humanoid_Forward.fbx'))
for role in ['BaseColor','Normal','AO']:shutil.copy2(base/'Optimized'/(role+'.png'),dest/'Textures'/(role+'.png'))
metal=np.array(Image.open(base/'Optimized/Metallic.png').convert('RGB'))[:,:,0]
rough=np.array(Image.open(base/'Optimized/Roughness.png').convert('RGB'))[:,:,0]
if metal.shape!=rough.shape:raise RuntimeError('Map size mismatch')
z=np.zeros_like(metal);Image.fromarray(np.stack([metal,z,z,255-rough],axis=2),'RGBA').save(dest/'Textures/MetallicSmoothness.png')
final.parent.mkdir(parents=True,exist_ok=True)
if not dest.resolve().is_relative_to(root.resolve()) or not final.resolve().is_relative_to(root.resolve()):raise RuntimeError('Unsafe workspace move')
dest.rename(final)
print(json.dumps({'character':name,'copied_fbx':1,'textures':4,'packed':'metal R / inverted roughness A','source_originals_modified':False}))
