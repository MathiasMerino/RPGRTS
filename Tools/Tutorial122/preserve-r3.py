from pathlib import Path
r=Path.cwd();q=r/'ProyectoRPGRTS/Logs/Tutorial122'
for name in ['final-result.json','release-package.json']:
 p=q/name
 if p.exists():p.rename(p.with_name(p.stem+'-r3.json'))
p=r/'Tools/Tutorial122/final-verify.py';s=p.read_text(encoding='utf-8-sig').replace('windowsR3Focused','windowsR4Focused');p.write_text(s,encoding='utf-8')
p=r/'Tools/Tutorial122/report.py';s=p.read_text(encoding='utf-8-sig').replace('V122/Capturas','V122R4/Capturas').replace('V122/capturas.json','V122R4/capturas.json').replace('0.5.2R3','0.5.2R4').replace('0.5.2 R3','0.5.2 R4').replace("windowsR3Focused","windowsR4Focused").replace('R3:','R4:').replace('R3 solo','R4 solo').replace('R3;','R4;');p.write_text(s,encoding='utf-8')
