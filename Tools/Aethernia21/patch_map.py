from pathlib import Path
r=Path.cwd()
assert str(r).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
p=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/WorldExpansion03/RegionalMapView.cs'
s=p.read_text(encoding='utf-8-sig')
a='            open=ui.Button(host,"Open regional map","Mapa · M",990,610,132,38,Open);'
assert s.count(a)==1
s=s.replace(a,a+'\n            RegionalMiniMap.Attach(flow,ui,open);')
p.write_text(s,encoding='utf-8')
print('Existing map button reused as orientation minimap; travel rules unchanged')
