from pathlib import Path
import re
root=Path.cwd();heads=[];bodies=[]
for name in ['Core','Chapter','Preparation','Convoy','Navigation','Guidance','Economy']:
 text=(root/f'Tools/Tutorial122/{name}QA.cs').read_text(encoding='utf-8-sig');header,body=text.split('\n',1)
 for clause in header.replace('using UnityEditor;','').split(';'):
  clause=clause.strip()
  if clause and clause not in heads:heads.append(clause)
 body=body.replace(f'V122{name}QA',f'Tutorial122{name}Checks')
 body=re.sub(r'var priorInput=inputSettings.editorInputBehaviorInPlayMode;','',body)
 body=re.sub(r'inputSettings.editorInputBehaviorInPlayMode=[^;]+;','',body)
 body=re.sub(r'var focus=settings.editorInputBehaviorInPlayMode;','',body)
 body=re.sub(r'settings.editorInputBehaviorInPlayMode=[^;]+;','',body)
 bodies.append(body)
text=';\n'.join(heads)+';\n'+'\n\n'.join(bodies)
assert 'UnityEditor' not in text and 'editorInputBehaviorInPlayMode' not in text
path=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Diagnostics/Tutorial122NativeChecks.cs'
assert path.exists(),'R2 expects the backed-up R1 QA source'
path.write_text(text,encoding='utf-8')
print('Staged seven native QA helpers',len(text),'characters')
