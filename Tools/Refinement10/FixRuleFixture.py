from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
p=root/'Tools/Refinement10/GuidanceRulesQA.cs';s=p.read_text(encoding='utf-8')
s=s.replace('var s=new PrototypeState{InPlayerSettlement=true};foreach','var s=new PrototypeState{InPlayerSettlement=true};s.Kingdom.Revision=1;s.Facts.Add(PlayerSettlementTravel.Campaign);foreach')
p.write_text(s,encoding='utf-8')
