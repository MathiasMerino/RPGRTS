from pathlib import Path
import sys
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
if Path.cwd().resolve()!=root.resolve():raise RuntimeError('Wrong workspace')
name=sys.argv[sys.argv.index('--')+1]
allowed={'DWARF_Warrior':(1.35,65000),'DWARF_Mage':(1.35,60000),'DWARF_Monk':(1.35,55000),'ORC_Mage':(1.98,65000),'ORC_Monk':(1.98,60000)}
height,target=allowed[name]
s=(root/'Tools/CharacterV6/optimize_orc_fallback_v2.py').read_text(encoding='utf-8')
s=s.replace('ORC_Warrior',name)
lines=s.splitlines()
for i,line in enumerate(lines):
 if line.startswith('source=root/'):lines[i]="source=root/'LocalProduction/MasterV8/"+name+"/HighReviewed.blend'"
 if line.startswith('out=root/'):lines[i]="out=root/'LocalProduction/MasterV8/"+name+"/Optimized'"
s='\n'.join(lines).replace('70000/before',str(target)+'/before').replace("'height_m':1.98","'height_m':"+str(height))
s=s.replace("cage_extrusion=.008","cage_extrusion="+str(.008*height/1.98)).replace("max_ray_distance=.035","max_ray_distance="+str(.035*height/1.98))
exec(compile(s,str(root/'Tools/CharacterV6/optimize_orc_fallback_v2.py'),'exec'))
