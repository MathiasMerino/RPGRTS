from pathlib import Path
s=Path('Tools/PolishV4/HudQA.cs').read_text(encoding='utf-8').replace('V4HudQA','V5HudQA').replace('Logs/PolishV4/','Logs/PolishV5/Menus/')
Path('Tools/PolishV5/HudQA.cs').write_text(s,encoding='utf-8')
Path('ProyectoRPGRTS/Logs/PolishV5/Menus').mkdir(exist_ok=True)
