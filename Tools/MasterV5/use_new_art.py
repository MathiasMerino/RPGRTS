from pathlib import Path
root=Path.cwd();assert str(root).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/UI/ProductionUiSkin.cs';s=p.read_text(encoding='utf-8');needle='Resources.Load<Sprite>("AetherniaProduction06/"+path)';assert needle in s;s=s.replace(needle,'Resources.Load<Sprite>("AetherniaMasterV5/"+path)??'+needle);p.write_text(s,encoding='utf-8')
