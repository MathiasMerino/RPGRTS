from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
p=root/'Tools/Refinement10/CampaignRoute.cs';s=p.read_text(encoding='utf-8')
s=s.replace('while(dungeon.RestHealing>0){','await Travel(true);Check(f.Director.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(-4,0,-5)),"return to actual camp recovery");\nwhile(dungeon.RestHealing>0){')
s=s.replace('await Talk(Chapter01Log.Camp);Check(f.Session.State.Facts.Contains(KingdomOperations.Supplies)','await Travel(false);await Talk(Chapter01Log.Camp);Check(f.Session.State.Facts.Contains(KingdomOperations.Supplies)')
p.write_text(s,encoding='utf-8')
