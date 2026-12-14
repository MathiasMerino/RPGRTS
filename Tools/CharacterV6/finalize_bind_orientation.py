from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
s=(root/'Tools/CharacterV6/prepare_rigged_orc_final.py').read_text(encoding='utf-8').replace("ORC_Warrior_Rigged_ReviewedV4'","ORC_Warrior_Rigged_ReviewedV5'")
s=s.replace("f=arm.matrix_world.to_3x3()@(bone('LeftToes').head_local-bone('LeftFoot').head_local);f.z=0","f=left.cross(Vector((0,0,1)));f.z=0")
(root/'Tools/CharacterV6/prepare_rigged_orc_canonical.py').write_text(s,encoding='utf-8')
p=root/'Tools/CharacterV6/ImportQualityRig.cs';s=p.read_text(encoding='utf-8').replace("var forward=a.GetBoneTransform(HumanBodyBones.LeftToes).position-a.GetBoneTransform(HumanBodyBones.LeftFoot).position;","var forward=(a.GetBoneTransform(HumanBodyBones.LeftToes).position-a.GetBoneTransform(HumanBodyBones.LeftFoot).position)+(a.GetBoneTransform(HumanBodyBones.RightToes).position-a.GetBoneTransform(HumanBodyBones.RightFoot).position);")
p.write_text(s,encoding='utf-8')
