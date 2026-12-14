from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/CampaignMasterV8/MasterCampaignRules.cs'
s=p.read_text(encoding='utf-8');s=s.replace('FORTALECE EL REINO'+'\\\\n','FORTALECE EL REINO'+'\\n');p.write_text(s,encoding='utf-8')
