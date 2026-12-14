from pathlib import Path
root=Path.cwd()
s=(root/'Tools/Refinement10/CampaignRoute.cs').read_text(encoding='utf-8')
s=s.replace('Refine10CampaignRoute','V10CampaignTwo')
s=s.replace('f.SlotPath=Path.GetFullPath("Logs/Refinement10/campaign-continuation.json");File.Copy("Logs/Chapter01/warrior-20261130-062300/chapter.json",f.SlotPath,true);','f.SlotPath=Path.GetFullPath("Logs/WorldV10/continuous-campaign.json");Check(File.Exists(f.SlotPath),"continuous new-game Chapter I checkpoint");')
s=s.replace('Logs/Refinement10','Logs/WorldV10/native2')
s=s.replace('Continues a genuine completed Chapter I save.','Continues the new-game V10 Chapter I checkpoint from this session.')
s=s.replace('not a new-game I–V traversal.','this block covers I checkpoint through first Chapter III mission; full I–V validation pending.')
pos=s.rfind('}')
s=s[:pos]+'''public static async Task<object> All(){Directory.CreateDirectory("Logs/WorldV10/native2");await Run();return await ChapterTwo();}
'''+s[pos:]
(root/'Tools/WorldV10/CampaignTwo.cs').write_text(s,encoding='utf-8')
