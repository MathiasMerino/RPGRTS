from pathlib import Path
b=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime')
p=b/'Tutorial12/AdventurerGuideView.cs';s=p.read_text(encoding='utf-8-sig').replace('"inventory"=>"I · Inventario",','"ration"=>"Consumir","unit-select"=>"Tu retrato","enemy-select"=>"Elegir rival","building-select"=>"Seleccionar","build-category"=>"Categoría","blueprint"=>"Plano","build"=>"B · Construir","economy"=>"Automática","bonus"=>"Auxiliar","dice"=>"D20 real","log"=>"Registro","inventory"=>"I · Inventario",').replace('_=>"Clic en el control"','_=>"Control real"');p.write_text(s,encoding='utf-8')
p=b/'Demo/GuidedIntroduction.cs';s=p.read_text(encoding='utf-8-sig').replace('TutorialLessons.All.Count(Finished),TutorialLessons.All.Count(l=>l.Automatic)','TutorialLessons.All.Count(l=>l.Automatic&&Finished(l)),TutorialLessons.All.Count(l=>l.Automatic)');p.write_text(s,encoding='utf-8')
p=b/'Tutorial12/CombatDiceView.cs';s=p.read_text(encoding='utf-8-sig').replace('RectTransform panel;TMP_Text', 'RectTransform panel;CanvasGroup panelFade;TMP_Text')
s=s.replace('Aethernia21Skin.Apply(panel);','Aethernia21Skin.Apply(panel);panelFade=panel.gameObject.AddComponent<CanvasGroup>();')
needle='if(!panel.gameObject.activeSelf){if(pending.Count==0)return;Begin(pending.Dequeue());}'
replacement='''bool covered=flow.ExistingHud.CompactView.WindowOpen||flow.Session.WorldUiOpen||flow.Front.Screen!=DemoScreen.None;
            panelFade.alpha=covered?0:1;panelFade.interactable=!covered;panelFade.blocksRaycasts=!covered;
            // Preserve the immutable roll and pause only its presentation while a modal covers it.
            if(covered){if(panel.gameObject.activeSelf)started+=Time.unscaledDeltaTime;return;}
            '''+needle
assert needle in s;s=s.replace(needle,replacement);p.write_text(s,encoding='utf-8')
s=Path('Tools/Tutorial121/BuildWindows.cs').read_text(encoding='utf-8-sig').replace('V121BuildWindows','V121BuildWindowsR2').replace('AetherniaAlpha051Windows/','AetherniaAlpha051WindowsR2/').replace('bundleVersion!="0.5.0"','bundleVersion!="0.5.1"').replace('windows-build.json','windows-build-r2.json').replace('build-messages.txt','build-messages-r2.txt').replace('"ui-final-result.json"','"ui-final-result.json","modal-dice-result.json"');Path('Tools/Tutorial121/BuildWindowsR2.cs').write_text(s,encoding='utf-8')
p=Path('Tools/Tutorial121/package_release.py');s=p.read_text(encoding='utf-8-sig').replace('windows-build.json','windows-build-r2.json').replace('windows-raw-process.json','windows-r2-process.json');p.write_text(s,encoding='utf-8')
