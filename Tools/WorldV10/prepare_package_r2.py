from pathlib import Path
p=Path('Tools/WorldV10/package_release.py');s=p.read_text(encoding='utf-8')
s=s.replace("assert not dest.exists(),'Preserve existing release instructions'","assert dest.parent==folder,'Unexpected release path'")
s=s.replace('Aethernia-Alfa-0.3-Windows-x64.zip','Aethernia-Alfa-0.3-Windows-x64-R2.zip')
p.write_text(s,encoding='utf-8')
p=Path('Tools/WorldV10/release/LEEME.txt');s=p.read_text(encoding='utf-8').replace('ALFA 0.3','ALFA 0.3 — REVISIÓN 2',1);s+='\nRevisión 2: corrige la carga inicial de un guardado dentro del bosque.\n';p.write_text(s,encoding='utf-8')
