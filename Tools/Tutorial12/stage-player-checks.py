from pathlib import Path
root=Path.cwd(); heads=[];body=[]
for name,old,new in [('EditorQA.cs','V12EditorQA','Tutorial12EntryChecks'),('ChapterQA.cs','V12ChapterQA','Tutorial12ChapterChecks'),('EconomyQA.cs','V12EconomyQA','Tutorial12EconomyChecks')]:
 lines=(root/'Tools/Tutorial12'/name).read_text(encoding='utf-8-sig').splitlines();h=lines[0].replace('using UnityEditor;','')
 for clause in h.split(';'):
  clause=clause.strip()
  if clause and clause not in heads:heads.append(clause)
 text='\n'.join(lines[1:]).replace(old,new).replace('!ShaderUtil.ShaderHasError(Resources.Load<Shader>("Tutorial12/GoldenMotes"))','Resources.Load<Shader>("Tutorial12/GoldenMotes").isSupported')
 body.append(text)
out=';\n'.join(heads)+';\n'+'\n\n'.join(body)
(root/'Tools/Tutorial12/NativeChecks.staged.cs').write_text(out,encoding='utf-8')
print('Staged dormant standalone native checks:',len(out),'characters')
