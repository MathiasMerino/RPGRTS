from pathlib import Path
p=Path('Tools/WorldV10/CampaignThree.cs');s=p.read_text(encoding='utf-8')
s=s.replace('Check(f.Director.Construction.Place(PlayerSettlementTravel.Origin+local),"placed "+id);','''var c=f.Director.Construction;var target=PlayerSettlementTravel.Origin+local;
  if(c.PlacementError(target)!=null){var candidates=from x in Enumerable.Range(-3,7) from z in Enumerable.Range(-3,7) let p=PlayerSettlementTravel.Origin+new Vector3(x*4,0,z*4) orderby Vector3.Distance(p,target) select p;foreach(var candidate in candidates)if(c.PlacementError(candidate)==null){target=candidate;break;}}
  Check(c.Place(target),"placed "+id);''')
s=s.replace('Record("chapter3-start");','f.Director.Execute("explore");Record("chapter3-start");\n   if(!S.Facts.Contains(WorldCampaignOperations.ConvoyClaimed)){')
s=s.replace('await Base();\n   for(int i=0;', 'await Base();}\n   for(int i=0;')
p.write_text(s,encoding='utf-8')
