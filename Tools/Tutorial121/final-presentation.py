from pathlib import Path
b=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime')
p=b/'Tutorial12/AdventurerGuideView.cs';s=p.read_text(encoding='utf-8-sig').replace('progress,key,worldCue,success;', 'progress,key,worldCue,controlCue,success;').replace('104,137,124,32','104,137,114,32').replace('234,137,54,32','224,137,64,32')
s=s.replace('outline.effectDistance=new Vector2(2,-2);', 'outline.effectDistance=new Vector2(3,-3);outline.useGraphicAlpha=false;')
s=s.replace('worldCue=ui.Text', 'controlCue=ui.Text(flow.ExistingHud.transform,"Learning control arrow","↓",0,0,40,40,27);controlCue.color=ui.Gold;controlCue.alignment=TextAlignmentOptions.Center;controlCue.raycastTarget=false;controlCue.gameObject.SetActive(false);worldCue=ui.Text')
s=s.replace('success.text="✓ "+', 'success.text="Listo · "+')
s=s.replace('if(worldCue!=null)worldCue.gameObject.SetActive(false);}', 'if(worldCue!=null)worldCue.gameObject.SetActive(false);if(controlCue!=null)controlCue.gameObject.SetActive(false);}')
s=s.replace('highlight.gameObject.SetActive(true);', 'highlight.gameObject.SetActive(true);highlight.SetAsLastSibling();var outline=highlight.GetComponent<UnityEngine.UI.Outline>();outline.effectColor=new Color(ui.Gold.r,ui.Gold.g,ui.Gold.b,.65f+.3f*Mathf.Sin(Time.unscaledTime*4));var arrow=controlCue.rectTransform;arrow.anchorMin=arrow.anchorMax=arrow.pivot=Vector2.zero;arrow.anchoredPosition=highlight.anchoredPosition+new Vector2(highlight.sizeDelta.x*.5f-20,highlight.sizeDelta.y+4+4*Mathf.Sin(Time.unscaledTime*3));controlCue.gameObject.SetActive(true);arrow.SetAsLastSibling();')
s=s.replace('else highlight.gameObject.SetActive(false);\n            DrawWorldTarget', 'else{highlight.gameObject.SetActive(false);controlCue.gameObject.SetActive(false);}\n            DrawWorldTarget')
s=s.replace('var screen=Camera.main.WorldToScreenPoint', 'worldCue.transform.SetAsLastSibling();var screen=Camera.main.WorldToScreenPoint')
p.write_text(s,encoding='utf-8')
p=b/'Tutorial12/CombatDiceView.cs';s=p.read_text(encoding='utf-8-sig').replace('ui.Button(panel,"Accelerate dice","Acelerar",110,130,126,20,()=>guide.SetPreference("dice",1));','var speed=ui.Button(panel,"Accelerate dice","Acelerar",110,124,126,24,()=>guide.SetPreference("dice",1));var caption=speed.GetComponentInChildren<TMP_Text>();caption.fontSize=12;caption.enableAutoSizing=true;caption.fontSizeMin=10;caption.fontSizeMax=12;');p.write_text(s,encoding='utf-8')
p=b/'Tutorial12/TutorialLessons.cs';s=p.read_text(encoding='utf-8-sig').replace('Done(s,"ration")||Done(s,"recover")||Done(s,"rest")','Done(s,"ration")');p.write_text(s,encoding='utf-8')
# One native verification helper set, inert unless the explicit QA flag is passed.
heads=[];body=[]
for name,old,new in [('EditorQA.cs','V121EditorQA','Tutorial12EntryChecks'),('ChapterQA.cs','V121ChapterQA','Tutorial12ChapterChecks'),('EconomyQA.cs','V121EconomyQA','Tutorial12EconomyChecks'),('IdentityQA.cs','V121IdentityQA','Tutorial121IdentityChecks')]:
 lines=(Path('Tools/Tutorial121')/name).read_text(encoding='utf-8-sig').splitlines();h=lines[0].replace('using UnityEditor;','')
 for clause in h.split(';'):
  clause=clause.strip()
  if clause and clause not in heads:heads.append(clause)
 text='\n'.join(lines[1:]).replace(old,new).replace('!ShaderUtil.ShaderHasError(Resources.Load<Shader>("Tutorial12/GoldenMotes"))','Resources.Load<Shader>("Tutorial12/GoldenMotes").isSupported');body.append(text)
(b/'Diagnostics/Tutorial12NativeChecks.cs').write_text(';\n'.join(heads)+';\n'+'\n\n'.join(body),encoding='utf-8')
p=b/'Diagnostics/Tutorial12PlayerSmoke.cs';s=p.read_text(encoding='utf-8-sig').replace('-aetherniaTutorial12Smoke','-aetherniaTutorial121Smoke').replace('Logs/Tutorial12','Logs/Tutorial121').replace('0.5.0','0.5.1').replace('var economy=await Tutorial12EconomyChecks.Run();','var economy=await Tutorial12EconomyChecks.Run();var identities=await Tutorial121IdentityChecks.Run();').replace('entry,chapter,economy,graphics','entry,chapter,economy,identities,graphics');p.write_text(s,encoding='utf-8')
