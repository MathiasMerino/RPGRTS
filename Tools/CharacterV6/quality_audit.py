from pathlib import Path
import json,struct
from PIL import Image
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
p=root/'LocalProduction/CharacterV6/Pilot/ELF_Mage_Base.glb'
data=p.read_bytes();n=struct.unpack_from('<I',data,12)[0];gltf=json.loads(data[20:20+n])
tri=0
for m in gltf.get('meshes',[]):
 for primitive in m.get('primitives',[]):
  if primitive.get('mode',4)==4 and 'indices' in primitive:tri+=gltf['accessors'][primitive['indices']]['count']//3
report={'source_reference':'ELF_Mage_Body_NoStaff.png','generation':{'version':'v3.1-20260211','geometry_quality':'standard','requested_faces':100000,'actual_triangles_from_glb_accessors':tri,'texture':False},'remesh':{'triangles':35000,'triangle_reduction_percent':round((1-35000/tri)*100,2)},'surface_transfer':{'actual_high_to_low_geometry_bake_before_rig':False,'normal_map_origin':'Tripo PBR generation after remesh; no measured high-to-low projection'},'rig_export':{'rig_model':'01a228ae-ccb0-72ad-95d5-7135100bee19','rigged_fbx_present':True},'textures':[],'blender_preview':{'problem':'700W/400W lights at normalized 1m asset scale plus unverified FBX material mapping; not equivalent to final Unity lighting','confirmed_surface_quality_in_Unity':False},'conclusion':'Both standard 100k generation and 65% reduction before any source geometry bake limit fidelity. 2K and overlit preview are additional factors; individual perceptual contribution not measured.'}
for f in (root/'LocalProduction/CharacterV6/Pilot/ELF_Mage_Rigged').rglob('*.jpg'):
 with Image.open(f) as im:report['textures'].append({'name':f.name,'resolution':list(im.size)})
out=root/'ProyectoRPGRTS/Logs/CharacterV6/elf-quality-audit.json';out.write_text(json.dumps(report,indent=2),encoding='utf-8')
print(json.dumps(report,ensure_ascii=False))
