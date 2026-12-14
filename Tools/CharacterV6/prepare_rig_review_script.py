from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
p=root/'Tools/CharacterV6/prepare_rigged_orc.py';s=p.read_text(encoding='utf-8');s=s.replace("arm.matrix_world@(bone('LeftToes').head_local-bone('LeftFoot').head_local)","arm.matrix_world.to_3x3()@(bone('LeftToes').head_local-bone('LeftFoot').head_local)")
p.write_text(s,encoding='utf-8')
