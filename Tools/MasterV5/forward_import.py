from pathlib import Path
assert str(Path.cwd()).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
s=Path('Tools/MasterV5/ImportElf.cs').read_text(encoding='utf-8').replace('MasterV5ImportElf','MasterV5ImportElfForward').replace('ElfWarrior_MasterV5.fbx','ElfWarrior_FacingForward.fbx').replace('ElfWarrior_Candidate.prefab','ElfWarrior_Forward_Candidate.prefab').replace('float yaw=-Mathf.Atan2(foot.x,foot.z)*Mathf.Rad2Deg','float yaw=0')
s=s.replace('AssetDatabase.CreateAsset(mat,Folder+"/ElfWarrior_PBR.mat");','Object.DestroyImmediate(mat);mat=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/ElfWarrior_PBR.mat");')
Path('Tools/MasterV5/ImportElfForward.cs').write_text(s,encoding='utf-8')
s=Path('Tools/MasterV5/ElfPilotQA.cs').read_text(encoding='utf-8').replace('ElfWarrior_Candidate.prefab','ElfWarrior_Forward_Candidate.prefab').replace('MasterV5ElfPilotQA','MasterV5ElfForwardQA').replace('elf-pilot-','elf-forward-')
# Correct human comparison placement in world, keep both natural root orientations.
s=s.replace('var elf=Object.Instantiate','var elf=Object.Instantiate')
Path('Tools/MasterV5/ElfForwardQA.cs').write_text(s,encoding='utf-8')
