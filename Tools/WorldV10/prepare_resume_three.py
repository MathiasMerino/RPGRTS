from pathlib import Path
p=Path('Tools/WorldV10/CampaignThree.cs');s=p.read_text(encoding='utf-8')
s=s.replace('if(KingdomOperations.Assigned(S,farm)==0)Check(KingdomOperations.Assign(S,f.Session.Settlement,farm),"real farm worker");','while(KingdomOperations.Assigned(S,farm)<3&&S.Kingdom.Residents.Any(r=>r.Building<0))Check(KingdomOperations.Assign(S,f.Session.Settlement,farm),"real farm worker");')
pos=s.rfind('}')
s=s[:pos]+'''public static async Task<object> Resume()
 {
  f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/WorldV10/continuous-campaign.json");f.Director.SavePathOverride=f.SlotPath;
  Check(f.Continue(),"resume continuous native checkpoint");f.Session.Paused=false;await Wait(()=>f.GetComponent<WorldV10>().Ready&&!f.Session.SettlementTravel.Pending,40,"loaded campaign regions");return await Run();
 }
'''+s[pos:];p.write_text(s,encoding='utf-8')
