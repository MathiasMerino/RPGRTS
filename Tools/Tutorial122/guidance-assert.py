from pathlib import Path
import json
p=Path('ProyectoRPGRTS/Logs/Tutorial122/guidance-result.json');s=json.loads(p.read_text(encoding='utf-8-sig'))
if not s.get('arrowAfterLoad'):s['success']=False;s['note']='Arrow visibility after capture not yet stable; repeat with settled camera and assert final visibility.';p.write_text(json.dumps(s,indent=2),encoding='utf-8')
p=Path('Tools/Tutorial122/GuidanceQA.cs');s=p.read_text(encoding='utf-8-sig').replace('await W(()=>!f.Session.SettlementTravel.Pending&&trail.RenderedCount>0&&arrow.gameObject.activeInHierarchy);bool done=false;','await W(()=>!f.Session.SettlementTravel.Pending);await Task.Delay(900);await W(()=>trail.RenderedCount>0&&arrow.gameObject.activeInHierarchy);bool done=false;').replace('await W(()=>done);var result=','await W(()=>done);await Task.Delay(300);if(!arrow.gameObject.activeInHierarchy)throw new Exception("World arrow hidden after settled save/load and capture");var result=');p.write_text(s,encoding='utf-8')
