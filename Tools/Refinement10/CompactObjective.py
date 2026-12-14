from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/CampaignMasterV8/CampaignGuidance.cs';s=p.read_text(encoding='utf-8')
needle='            if(s.Facts.Contains(MasterCampaignRules.Four)&&!s.Facts.Contains(MasterCampaignRules.Prepared)&&s.Kingdom.Level>=3)'
s=s.replace(needle,'            if(s.Facts.Contains(MasterCampaignRules.Four)&&!s.Facts.Contains(MasterCampaignRules.Prepared)&&s.Kingdom.Level<3)\n                return "FORTALECE EL REINO\\nAbre Reino (K) en tu territorio y asciende a nivel 3.";\n'+needle)
p.write_text(s,encoding='utf-8')
# Reuse the main-scene final inspector, writing exclusively to this phase's logs.
s=(root/'Tools/Refinement09/FinishEditor.cs').read_text(encoding='utf-8').replace('Refine09FinishEditor','Refine10FinishEditor').replace('Logs/Refinement09','Logs/Refinement10')
(root/'Tools/Refinement10/FinishEditor.cs').write_text(s,encoding='utf-8')
