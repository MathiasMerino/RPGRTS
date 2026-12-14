from pathlib import Path
b=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime')
for rel in ['UI/UiEscapeRouter.cs','Tutorial12/Tutorial122Context.cs','Tutorial12/AdventurerGuideView.cs','Demo/GuidedIntroduction.cs','Kingdom/KingdomPanel.Preparation.cs']:
 p=b/rel;s=p.read_text(encoding='utf-8-sig');s=s.replace('flow.GetComponent<ExpeditionPanel>()','UnityEngine.Object.FindAnyObjectByType<ExpeditionPanel>()').replace('f.GetComponent<ExpeditionPanel>()','UnityEngine.Object.FindAnyObjectByType<ExpeditionPanel>()');p.write_text(s,encoding='utf-8')
p=Path('Tools/Tutorial122/CoreQA.cs');s=p.read_text(encoding='utf-8-sig').replace('f.GetComponent<ExpeditionPanel>()','Object.FindAnyObjectByType<ExpeditionPanel>()');p.write_text(s,encoding='utf-8')
