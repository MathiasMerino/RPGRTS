from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
s=(root/'Tools/CharacterV6/QualityAnimationQAForward.cs').read_text(encoding='utf-8').replace('class CharacterV6AnimationQAForward','class CharacterV6AnimationQAFinal').replace('ORC_Forward_','ORC_Ready_').replace('animation-forward-qa.json','animation-final-qa.json')
(root/'Tools/CharacterV6/QualityAnimationQAFinal.cs').write_text(s,encoding='utf-8')
