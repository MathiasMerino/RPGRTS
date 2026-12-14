from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
s=(root/'Tools/Refinement09/GuidanceQA.cs').read_text(encoding='utf-8').replace('Refine09GuidanceQA','Refine10GuidanceQA').replace('Logs/Refinement09','Logs/Refinement10')
needle='Check(f.Session.Chapter01.IsComplete,"actual Chapter I complete");'
add='''var fixture=new PrototypeState();fixture.Kingdom.Revision=1;fixture.Facts.Add(PlayerSettlementTravel.Campaign);foreach(var m in Chapter01Log.For(fixture)){foreach(var o in m.Objectives)fixture.Facts.Add(o.Key);fixture.Facts.Add(m.Completion);}fixture.Facts.Add(KingdomEvolutionOps.FinalReward);fixture.Facts.Add(WorldCampaignOperations.Done);fixture.Facts.Add(MasterCampaignRules.Four);
var label=(TMPro.TMP_Text)typeof(UxExperienceView).GetField("objective",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(f.GetComponent<UxExperienceView>());string realText=label.text;try{for(int level=1;level<=3;level++){fixture.Kingdom.Level=level;label.text=CampaignGuidance.CompactObjective(fixture);label.ForceMeshUpdate();Check(!label.isTextOverflowing,"actual HUD text layout for realm level "+level);}}finally{label.text=realText;label.ForceMeshUpdate();}
'''
s=s.replace(needle,needle+add)
(root/'Tools/Refinement10/GuidanceQA.cs').write_text(s,encoding='utf-8')
print('Final guidance QA uses isolated text fixtures only for layout, keeps real save facts unchanged.')
