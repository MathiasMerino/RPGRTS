from pathlib import Path
for name in ['ChapterQA.cs','PreparationQA.cs']:
 p=Path('Tools/Tutorial122')/name;s=p.read_text(encoding='utf-8-sig').replace('menu.GetComponentsInChildren<UnityEngine.UI.Button>(true)','f.ExistingHud.GetComponentsInChildren<UnityEngine.UI.Button>(true)').replace('k.GetComponentsInChildren<Button>()','f.ExistingHud.GetComponentsInChildren<Button>()');p.write_text(s,encoding='utf-8')
