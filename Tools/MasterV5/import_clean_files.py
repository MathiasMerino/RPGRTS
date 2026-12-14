from pathlib import Path
import shutil
root=Path.cwd();assert str(root).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
for cls in ['mage','monk']:
 name='Elf'+cls.title()
 source=root/'LocalProduction/MasterV5'/f'{name}_CleanBindV2'/f'{name}_CleanBindV2.fbx'
 target=root/'ProyectoRPGRTS/Assets/LocalOnly/Tripo/MasterV5'/name/source.name
 assert not target.exists();shutil.copy2(source,target)
 s=(root/'Tools/MasterV5'/f'Import{name}.cs').read_text(encoding='utf-8')
 s=s.replace('MasterV5Import'+name,'MasterV5Import'+name+'Clean').replace(f'{name}_MasterV5.fbx',f'{name}_CleanBindV2.fbx').replace(f'{name}_Candidate.prefab',f'{name}_Clean_Candidate.prefab').replace(f'elf-{cls}-import.json',f'elf-{cls}-clean-import.json')
 lines=s.splitlines()
 for i,line in enumerate(lines):
  if line.startswith('var mat=new Material'):
   lines[i]=f'var mat=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/{name}_PBR.mat");if(mat==null)throw new Exception("Existing PBR material missing");'
 (root/'Tools/MasterV5'/f'Import{name}Clean.cs').write_text('\n'.join(lines),encoding='utf-8')
s=(root/'Tools/MasterV5/EquipRemainingElves.cs').read_text(encoding='utf-8').replace('MasterV5EquipRemaining','MasterV5EquipRemainingClean').replace('_Equipped_Candidate.prefab','_Clean_Equipped_Candidate.prefab').replace('+"_Candidate.prefab"','+"_Clean_Candidate.prefab"')
(root/'Tools/MasterV5/EquipRemainingClean.cs').write_text(s,encoding='utf-8')
s=(root/'Tools/MasterV5/ElfStudioQA.cs').read_text(encoding='utf-8').replace('MasterV5ElfStudioQA','MasterV5ElfCleanStudioQA').replace('var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);','if(cls!="warrior")path=path.Replace("_Equipped_Candidate.prefab","_Clean_Equipped_Candidate.prefab");var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);').replace('studio-elf-','studio-clean-elf-').replace('studio-compare-','studio-clean-compare-').replace('elf-studio-result.json','elf-clean-studio-result.json')
(root/'Tools/MasterV5/ElfCleanStudioQA.cs').write_text(s,encoding='utf-8')
print('Clean rig candidates staged, PBR materials and old candidates preserved')
