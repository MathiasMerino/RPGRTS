from pathlib import Path
b=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime')
p=b/'World/PrototypeDirector.cs';s=p.read_text(encoding='utf-8-sig').replace('session.Say(result ? success', 'if(result&&id=="ration")session.NotifyLearning("ration-used");\n            session.Say(result ? success');p.write_text(s,encoding='utf-8')
p=b/'Tutorial12/TutorialLessons.cs';s=p.read_text(encoding='utf-8-sig').replace('f.Session.Paused||f.Session.WorldUiOpen','f.Session.Paused||(f.Session.WorldUiOpen&&!(f.ExistingHud.CompactView.WindowOpen&&f.ExistingHud.ActivePage==ExplorationPage.Inventory))');p.write_text(s,encoding='utf-8')
p=b/'Combat/TurnEncounter.cs';s=p.read_text(encoding='utf-8-sig');i=s.find('public bool TrySelect(');print(s[i:i+450])
