from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd()==root
r=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'
p=r/'Demo/DemoWidgets.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('lr.offsetMin=new Vector2(12,4);lr.offsetMax=new Vector2(-12,-4);','lr.offsetMin=new Vector2(w<=50?2:12,h<=32?1:4);lr.offsetMax=new Vector2(w<=50?-2:-12,h<=32?-1:-4);')
s=s.replace('var t=Text(r,"Caption",caption,12,4,w-24,h-8,','var padx=w<=50?2:12;var pady=h<=32?1:4;\n            var t=Text(r,"Caption",caption,padx,pady,w-2*padx,h-2*pady,')
p.write_text(s,encoding='utf-8')
p=r/'UI/HudHoverHint.cs';s=p.read_text(encoding='utf-8')
s=s.replace('text.text=owner.Description;panel.transform.SetAsLastSibling();','text.text=owner.Description;float height=Mathf.Clamp(text.GetPreferredValues(owner.Description,436,200).y+20,44,104);((RectTransform)panel.transform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,height);text.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,height-20);panel.transform.SetAsLastSibling();')
p.write_text(s,encoding='utf-8')
