from pathlib import Path
root=Path.cwd()
assert str(root).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Demo/DemoSettlementPanel.cs'
s=p.read_text(encoding='utf-8-sig')
assert s.count('public sealed class DemoSettlementPanel')==1
s=s.replace('public sealed class DemoSettlementPanel','public sealed partial class DemoSettlementPanel')
s=s.replace('manage=Button(root,"Manage camp","Administrar campamento",1000,235,264,Open);','''manage=Button(root,"Manage camp","CONSTRUIR · B",0,0,218,Open);
            var access=(RectTransform)manage.transform;
            access.anchorMin=access.anchorMax=access.pivot=new Vector2(1,0);
            access.anchoredPosition=new Vector2(-16,62);''')
s=s.replace('var extra = Math.Max(0,Rules.Blueprints.Length-5)*44;','var extra = 0;')
s=s.replace('panel=DemoWidgets.Rect(root,"Settlement management",456,98,570,496+extra);','''panel=DemoWidgets.Rect(root,"Settlement management",0,78,760,566);
            panel.anchorMin=panel.anchorMax=panel.pivot=new Vector2(.5f,1);
            panel.anchoredPosition=new Vector2(0,-78);''')
s=s.replace('12,10,546,32,23','12,10,736,32,23').replace('12,42,546,28,17','12,42,736,28,16')
a='''            var row=0;foreach(var profile in Rules.Blueprints)
            {
                var id=profile.Id;Button(panel,"Build "+id,Category(profile.Id)+" · "+profile.Title+(id=="palisade"?" · Nv3":"")+" · "+profile.Gold+" oro / "+profile.Wood+" madera",12,76+row++*44,546,()=>SelectBlueprint(id));
            }'''
assert s.count(a)==1
s=s.replace(a,'''            CreateCatalog();
            var row=0;''')
s=s.replace('12,304+extra,546,32,17','12,390,736,30,16')
for a,b in [('12,341+extra,126','12,428,174'),('150,341+extra,132','198,428,174'),('294,341+extra,126','384,428,174'),('432,341+extra,126','570,428,174'),('12+row++*184,396+extra,170','12+row++*248,476,236')]:
 s=s.replace(a,b)
s=s.replace('''(Rules.Units==null?"Reclutar: 5 oro + 2 alimento":"Costes por rol indicados arriba; requiere cuartel")+"\\nMejorar nivel 2: 10 oro + 5 madera · producción/almacén",12,447+extra,546,45,16''','''"Reclutamiento: requiere cuartel · E: gestionar edificio · Esc: cancelar plano",12,524,736,28,15''')
s=s.replace('''if(Flow.Session.State.Demo==null||Flow.Session.State.Demo.Chapter<DemoChapter.Settlement)return;''','''if(Flow.Session.State.Demo==null||Flow.Session.State.Demo.Chapter<DemoChapter.Settlement)
            {Flow.Session.Say("Construcción: avanza hasta la fundación del campamento.");return;}''')
s=s.replace('''manage.gameObject.SetActive(!Flow.Session.Rules.CoreRefine && available && !modal && Flow.Session.Mode == PrototypeMode.Exploration);''','''manage.gameObject.SetActive(Flow.IsPlaying && !Flow.Session.Paused && !modal && Flow.Session.Mode == PrototypeMode.Exploration);''')
s=s.replace('''            if(lastCount!=state.Buildings.Count)''','''            UpdateCatalog();
            if(lastCount!=state.Buildings.Count)''')
s=s.replace('            var extra = 0;\n','')
assert 'extra' not in s
p.write_text(s,encoding='utf-8')
print('Construction cards and direct access updated; operations retained')
