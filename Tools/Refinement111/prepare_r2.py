from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
folder=root/'Tools/Refinement111'
for original,target in [('BuildWindows.cs','BuildWindowsR2.cs'),('Invoke-FeatureSmoke.ps1','Invoke-FeatureSmokeR2.ps1'),('Invoke-PlayerSmoke.ps1','Invoke-PlayerSmokeR2.ps1'),('package_release.py','package_release_r2.py')]:
    text=(folder/original).read_text(encoding='utf-8-sig')
    text=text.replace('V111BuildWindows','V111BuildWindowsR2').replace('0.4.1','0.4.2').replace('Alpha041','Alpha042').replace('Alfa041','Alfa042')
    text=text.replace('windows-build.json','windows-build-r2.json').replace('windows-features-process.json','windows-features-r2-process.json').replace('windows-smoke-process.json','windows-smoke-r2-process.json').replace('release-package.json','release-package-r2.json')
    if original=='BuildWindows.cs':text=text.replace('revision="V11.1"','revision="V11.1 R2 — resident navigation"')
    (folder/target).write_text(text,encoding='utf-8')
p=folder/'PlayerLauncher.cs';text=p.read_text(encoding='utf-8-sig').replace('0.4.1','0.4.2');p.write_text(text,encoding='utf-8')
print('R2 authoring/build/validation tools prepared outside Assets; initial build and receipts retained.')
