from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
s=(root/'Tools/CharacterV6/ProbeLiveRig.cs').read_text(encoding='utf-8').replace('class CharacterV6ProbeLiveRig','class CharacterV6ProbeLiveRigForward').replace('ORC_Warrior_Equipped_Candidate','ORC_Warrior_Equipped_Forward_Candidate').replace('orc-live-probe','orc-live-forward-probe').replace('live-probe-result.json','live-forward-probe-result.json')
(root/'Tools/CharacterV6/ProbeLiveRigForward.cs').write_text(s,encoding='utf-8')
