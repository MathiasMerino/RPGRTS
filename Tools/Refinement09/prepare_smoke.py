from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
s=(root/'Tools/MasterV8/Invoke-PlayerSmoke.ps1').read_text(encoding='utf-8')
s=s.replace("Logs/MasterV8/windows-build.json","Logs/Refinement09/windows-build.json").replace("Logs/MasterV8/WindowsSmoke-","Logs/Refinement09/WindowsSmoke-").replace("Logs/MasterV8/windows-smoke-process.json","Logs/Refinement09/windows-smoke-process.json")
(root/'Tools/Refinement09/Invoke-PlayerSmoke.ps1').write_text(s,encoding='utf-8')
print('Reused native smoke runner with isolated receipt/logs; original runner unchanged.')
