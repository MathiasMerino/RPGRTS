from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
s=(root/'Tools/CharacterV6/prepare_rigged_orc_canonical.py').read_text(encoding='utf-8').replace("ORC_Warrior_Rigged_ReviewedV5'","ORC_Warrior_Rigged_ReviewedV6'")
s=s.replace("yaw=-math.pi/2-math.atan2(f.y,f.x)","yaw=math.pi/2-math.atan2(f.y,f.x)")
s=s.replace("ORC_Warrior_Humanoid.fbx","ORC_Warrior_Humanoid_Forward.fbx").replace("ORC_Warrior_Humanoid.blend","ORC_Warrior_Humanoid_Forward.blend")
(root/'Tools/CharacterV6/prepare_rigged_orc_forward.py').write_text(s,encoding='utf-8')
s=(root/'Tools/CharacterV6/ImportQualityRig.cs').read_text(encoding='utf-8').replace('class CharacterV6ImportRig','class CharacterV6ImportRigForward').replace('ORC_Warrior_Humanoid.fbx','ORC_Warrior_Humanoid_Forward.fbx').replace('ORC_Warrior_Equipped_Candidate','ORC_Warrior_Equipped_Forward_Candidate').replace('float yaw=-Mathf.Atan2(forward.x,forward.z)*Mathf.Rad2Deg;','float yaw=0;').replace('rig-import.json','rig-forward-import.json')
(root/'Tools/CharacterV6/ImportQualityRigForward.cs').write_text(s,encoding='utf-8')
