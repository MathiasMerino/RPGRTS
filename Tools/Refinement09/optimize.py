from pathlib import Path
import sys
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
assert Path.cwd().resolve()==root.resolve()
name=sys.argv[sys.argv.index('--')+1]
target={'ELF_Warrior':70000,'ELF_Mage':65000,'ELF_Monk':60000}[name];height=1.88
s=(root/'Tools/CharacterV6/optimize_orc_fallback_v2.py').read_text(encoding='utf-8').replace('ORC_Warrior',name)
lines=s.splitlines()
for i,line in enumerate(lines):
 if line.startswith('source=root/'):lines[i]="source=root/'LocalProduction/Refinement09/"+name+"/HighReviewed.blend'"
 if line.startswith('out=root/'):lines[i]="out=root/'LocalProduction/Refinement09/"+name+"/Optimized'"
s='\n'.join(lines).replace('70000/before',str(target)+'/before').replace("'height_m':1.98","'height_m':"+str(height))
s=s.replace("cage_extrusion=.008","cage_extrusion="+str(.008*height/1.98)).replace("max_ray_distance=.035","max_ray_distance="+str(.035*height/1.98))
exec(compile(s,str(root/'Tools/CharacterV6/optimize_orc_fallback_v2.py'),'exec'))
