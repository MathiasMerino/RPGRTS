from pathlib import Path
r=Path.cwd()
assert str(r).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
p=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Demo/DemoSettlementPanel.cs'
s=p.read_text(encoding='utf-8')
a='ui.Surface(panel,new Color(.035f,.043f,.046f,.97f));'
assert s.count(a)==1;s=s.replace(a,a+'Aethernia21Skin.Apply(panel);Aethernia21Skin.Apply(manage.transform);')
p.write_text(s,encoding='utf-8')
p=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Demo/DemoSettlementPanel.Catalog.cs'
s=p.read_text(encoding='utf-8')
s=s.replace('var rect=(RectTransform)button.transform;','var rect=(RectTransform)button.transform;Aethernia21Skin.Apply(rect);')
p.write_text(s,encoding='utf-8')
p=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Demo/GuidedIntroduction.cs'
s=p.read_text(encoding='utf-8')
s=s.replace('ui.Surface(box,new Color(.07f,.055f,.035f,.95f));','ui.Surface(box,new Color(.07f,.055f,.035f,.95f));Aethernia21Skin.Apply(box);')
a='''            // Reserve the bottom row of the existing help panel.
            foreach(var label in help.GetComponentsInChildren<TMP_Text>())
                if(label!=replayButton.GetComponentInChildren<TMP_Text>())
                    label.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,166);'''
assert s.count(a)==1;s=s.replace(a,'''            // Extend instead of clipping the existing controls text.
            help.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,282);''')
# A skipped/completed guide must be idempotent even when invoked by automation.
s=s.replace('if(observed!=null&&!replay)observed.Facts.Add(Prefix+"skipped");','if(observed!=null&&!replay&&!observed.Facts.Contains(Prefix+"skipped"))observed.Facts.Add(Prefix+"skipped");')
s=s.replace('if(!replay)observed.Facts.Add(Prefix+index);','if(!replay&&!observed.Facts.Contains(Prefix+index))observed.Facts.Add(Prefix+index);')
p.write_text(s,encoding='utf-8')
print('Shared skin and title/action sizes; help text preserved')
