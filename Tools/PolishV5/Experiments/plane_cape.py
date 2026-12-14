from pathlib import Path
p=Path('Tools/PolishV5/FixMageCape.cs');s=p.read_text()
s=s.replace('var world=new Vector3(wp[i].x,wp[i].y,near.Average(j=>wp[j].z)-.002f);weights[i]=weights[near[0]];', 'float sz=src.bones.First(b=>b.name=="UpperChest").position.y/human.GetComponent<HumanoidAnimationDriver>().Rig.Animator.GetBoneTransform(HumanBodyBones.UpperChest).position.y;var world=new Vector3(wp[i].x,wp[i].y,-.145f*(race=="dwarf"?1.35f:race=="orc"?1.3f:1));weights[i]=new BoneWeight{boneIndex0=Array.FindIndex(src.bones,b=>b.name=="UpperChest"),weight0=1};')
s=s.replace('Pose(target);target.GetComponent<HumanoidEquipmentGrip>()','var oldMantle=target.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.name=="V5 fitted back mantle - native staff covered");if(oldMantle!=null)Object.DestroyImmediate(oldMantle.gameObject);Pose(target);target.GetComponent<HumanoidEquipmentGrip>()')
p.write_text(s)
