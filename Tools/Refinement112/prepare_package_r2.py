from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==r
s=(r/'Tools/Refinement112/package_release.py').read_text(encoding='utf-8-sig').replace('windows-build.json','windows-build-r2.json').replace('windows-new-process.json','windows-r2-new-process.json').replace('windows-legacy-process.json','windows-r2-legacy-process.json').replace('Aethernia-Alfa-0.4.3-V11.2-Windows-x64.zip','Aethernia-Alfa-0.4.3-V11.2-R2-Windows-x64.zip').replace('AetherniaAlpha043Extract','AetherniaAlpha043R2Extract').replace('AetherniaAlfa043','AetherniaAlfa043R2').replace('LEEME-V11.2.txt','LEEME-V11.2-R2.txt').replace('release-package.json','release-package-r2.json').replace('ALFA 0.4.3 / V11.2','ALFA 0.4.3 / V11.2 R2')
s=s.replace("readme_path=folder/'LEEME-V11.2-R2.txt'","readme=readme.replace('pista39/UI30/navegación31','pista'+str(qa['clue']['passed'])+'/UI'+str(qa['ui']['passed'])+'/navegación'+str(qa['walls']['passed']))\nreadme_path=folder/'LEEME-V11.2-R2.txt'")
(r/'Tools/Refinement112/package_release_r2.py').write_text(s,encoding='utf-8')
print('R2 packaging prepared; requires its own successful raw Windows runs.')
