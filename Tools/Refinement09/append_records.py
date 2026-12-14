from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
for file,part in [('CHECKLIST.md','checklist-entry.md'),('REGISTRO_CAMBIOS.md','changes-entry.md')]:
 p=root/file;s=p.read_text(encoding='utf-8-sig')
 if '## REFINEMENT09' in s or '## 2026-11-30 \u2014 REFINEMENT09' in s:raise RuntimeError('Already appended '+file)
 with p.open('a',encoding='utf-8') as f:f.write((root/'Tools/Refinement09'/part).read_text(encoding='utf-8'))
print('Records appended; prior history retained.')
