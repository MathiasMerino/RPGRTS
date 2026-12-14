from pathlib import Path
assert str(Path.cwd()).lower()==r"C:\Users\Mathy\Desktop\PROYECTO GAME".lower()
p=Path("ProyectoRPGRTS/Assets/03_Scripts/Runtime/UI/ProductionUiSkin.cs")
s=p.read_text(encoding="utf-8-sig");a='result=Resources.Load<Sprite>("AetherniaRefinement09/"+path)'
assert a in s
p.write_text(s.replace(a,'result=Resources.Load<Sprite>("AetherniaRefinement11/"+path)??Resources.Load<Sprite>("AetherniaRefinement09/"+path)',1),encoding="utf-8")
