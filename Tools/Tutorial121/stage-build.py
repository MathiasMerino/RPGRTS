from pathlib import Path
s=Path('Tools/Tutorial12/BuildWindowsR2.cs').read_text(encoding='utf-8-sig').replace('V12BuildWindowsR2','V121BuildWindows').replace('Logs/Tutorial12','Logs/Tutorial121').replace('AetherniaAlpha050WindowsR2','AetherniaAlpha051Windows').replace('windows-build-r2.json','windows-build.json').replace('build-messages-r2.txt','build-messages.txt')
s=s.replace('"late-die-result.json"','"late-die-result.json","identities-result.json"')
s=s.replace('new[]{"nunit-auto-initial.json","nunit-foundation.json","nunit-evolution.json"}', 'new[]{"nunit-initial.json","nunit-legacy.json","nunit-economy.json"}')
s=s.replace('PlayerSettings.bundleVersion="0.5.0";', 'PlayerSettings.bundleVersion="0.5.1";').replace('Preserve existing0.5 output','Preserve existing0.5.1 output')
Path('Tools/Tutorial121/BuildWindows.cs').write_text(s,encoding='utf-8')
s=Path('Tools/Tutorial12/Invoke-WindowsQA.ps1').read_text(encoding='utf-8-sig').replace('AetherniaAlpha050Windows','AetherniaAlpha051Windows').replace('Logs/Tutorial12','Logs/Tutorial121').replace('-aetherniaTutorial12Smoke','-aetherniaTutorial121Smoke').replace('PASS Windows0.5:', 'PASS Windows0.5.1:')
Path('Tools/Tutorial121/Invoke-WindowsQA.ps1').write_text(s,encoding='utf-8')
s=Path('Tools/Tutorial12/Invoke-PortableRegression.ps1').read_text(encoding='utf-8-sig').replace('Aethernia_0.5.0_Windows','Aethernia_0.5.1_Windows').replace('Logs/Tutorial12','Logs/Tutorial121');Path('Tools/Tutorial121/Invoke-PortableRegression.ps1').write_text(s,encoding='utf-8')
