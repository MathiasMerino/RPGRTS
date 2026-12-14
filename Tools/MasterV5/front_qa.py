from pathlib import Path
s=Path('Tools/MasterV5/ElfForwardQA.cs').read_text(encoding='utf-8').replace('MasterV5ElfForwardQA','MasterV5ElfFacingQA').replace('elf-forward-','elf-facing-')
s=s.replace('var d=elf.GetComponent<HumanoidAnimationDriver>();','var facing=new GameObject("Visual facing correction").transform;facing.SetParent(elf.transform,false);var bd=elf.GetComponent<HumanoidAnimationDriver>().Rig.Animator.transform;bd.SetParent(facing,false);facing.localRotation=Quaternion.Euler(0,180,0);var d=elf.GetComponent<HumanoidAnimationDriver>();')
Path('Tools/MasterV5/ElfFacingQA.cs').write_text(s,encoding='utf-8')
