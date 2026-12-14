from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
s=(root/'Tools/CharacterV6/QualityAnimationQA.cs').read_text(encoding='utf-8').replace('class CharacterV6AnimationQA','class CharacterV6AnimationQAForward').replace('ORC_Warrior_Equipped_Candidate','ORC_Warrior_Equipped_Forward_Candidate').replace('ORC_Rig_','ORC_Forward_').replace('animation-qa.json','animation-forward-qa.json').replace('float maxEdge=0;','')
(root/'Tools/CharacterV6/QualityAnimationQAForward.cs').write_text(s,encoding='utf-8')
