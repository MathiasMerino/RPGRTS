from pathlib import Path
r=Path.cwd();heads=[];body=[]
for name,old,new in [('EditorQA.cs','V121EditorQA','Tutorial12EntryChecks'),('ChapterQA.cs','V121ChapterQA','Tutorial12ChapterChecks'),('EconomyQA.cs','V121EconomyQA','Tutorial12EconomyChecks'),('IdentityQA.cs','V121IdentityQA','Tutorial121IdentityChecks')]:
 lines=(r/'Tools/Tutorial121'/name).read_text(encoding='utf-8-sig').splitlines();h=lines[0].replace('using UnityEditor;','')
 for clause in h.split(';'):
  clause=clause.strip()
  if clause and clause not in heads:heads.append(clause)
 body.append('\n'.join(lines[1:]).replace(old,new).replace('!ShaderUtil.ShaderHasError(Resources.Load<Shader>("Tutorial12/GoldenMotes"))','Resources.Load<Shader>("Tutorial12/GoldenMotes").isSupported'))
(r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Diagnostics/Tutorial12NativeChecks.cs').write_text(';\n'.join(heads)+';\n'+'\n\n'.join(body),encoding='utf-8')
