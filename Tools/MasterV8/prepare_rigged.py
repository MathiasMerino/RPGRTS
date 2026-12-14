from pathlib import Path
import sys
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
if Path.cwd().resolve()!=root.resolve():raise RuntimeError('Wrong workspace')
name=sys.argv[sys.argv.index('--')+1]
if name not in {'DWARF_Warrior','DWARF_Mage','DWARF_Monk','ORC_Mage','ORC_Monk'}:raise RuntimeError('Unknown character')
height=1.35 if name.startswith('DWARF') else 1.98
s=(root/'Tools/CharacterV6/prepare_rigged_orc_forward.py').read_text(encoding='utf-8').replace('ORC_Warrior',name)
s=s.replace("root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');base=root/'LocalProduction/CharacterV6/QualityPilot'","root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');base=root/'LocalProduction/MasterV8'/"+repr(name))
s=s.replace("src=base/"+repr(name+"_Rigged_Export")+";out=base/"+repr(name+"_Rigged_ReviewedV6"),"src=base/'RiggedExport';out=base/'RiggedReviewed'")
s=s.replace("base/"+repr(name+"_Optimized_DecimateV2/"+name+"_Optimized_Apose.fbx"),"base/"+repr("Optimized/"+name+"_Optimized_Apose.fbx"))
s=s.replace("scale=1.98/(hi.z-lo.z)","scale="+str(height)+"/(hi.z-lo.z)").replace("'height_m':1.98","'height_m':"+str(height))
exec(compile(s,str(root/'Tools/CharacterV6/prepare_rigged_orc_forward.py'),'exec'))
