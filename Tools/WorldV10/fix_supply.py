from pathlib import Path
p=Path('Tools/WorldV10/CampaignThree.cs');s=p.read_text(encoding='utf-8')
s=s.replace('if(dungeon.RestHealing>0&&dungeon.CanShortRest){','if(dungeon.RestHealing>0){await Wait(()=>S.Food>=dungeon.RestCost,180,"real food for rest");}\n   if(dungeon.RestHealing>0&&dungeon.CanShortRest){')
s=s.replace('if(allies){Check(dungeon.Rest(),','if(allies){await Wait(()=>S.Food>=4,180,"real food for group recovery");Check(dungeon.Rest(),')
s=s.replace('await Wait(()=>KingdomEvolutionOps.CanFortify(S,f.Session.Settlement),240,"real resources and production for fortification");\n   Check(f.GetComponent<KingdomPanel>().PromoteRealm(),"paid realm level3");','if(S.Kingdom.Level<3){await Wait(()=>KingdomEvolutionOps.CanFortify(S,f.Session.Settlement),240,"real resources and production for fortification");Check(f.GetComponent<KingdomPanel>().PromoteRealm(),"paid realm level3");}')
s=s.replace('while(S.Army.Count(c=>c.Health>0)+S.Kingdom.Training.Count<3)Check(panel.Recruit("swordsman"),"paid third guard");','while(S.Army.Count(c=>c.Health>0)+S.Kingdom.Training.Count<3){await Wait(()=>S.Food>=f.Session.Settlement.FoodCost("swordsman"),180,"real food for recruit");Check(panel.Recruit("swordsman"),"paid third guard");}')
s=s.replace('if(EquipmentOperations.ForgeSigil(S))','if(S.Accessory!="warden-sigil"&&EquipmentOperations.ForgeSigil(S))')
p.write_text(s,encoding='utf-8')
