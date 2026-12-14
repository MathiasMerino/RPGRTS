from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
s=(root/'Tools/Refinement09/PublishedGameplayQA.cs').read_text(encoding='utf-8').replace('Refine09PublishedQA','Refine10GameplayQA').replace('Logs/Refinement09','Logs/Refinement10')
s=s.replace(' int before=checks.Count;string label=', ' if(!(race=="dwarf"&&cls=="monk"||race=="elf"&&cls=="warrior"))continue;\n int before=checks.Count;string label=')
(root/'Tools/Refinement10/GameplayQA.cs').write_text(s,encoding='utf-8')
