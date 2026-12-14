from pathlib import Path
import json,subprocess,re,hashlib,collections,os
r=Path.cwd();assert str(r)==r'C:\Users\Mathy\Desktop\PROYECTO GAME'
l=r/'ProyectoRPGRTS/Logs/PublishR7';l.mkdir(exist_ok=True)
p=r/'.gitignore';txt=p.read_text(encoding='utf-8-sig');marker='# Publicación autorizada R7'
assert marker not in txt
extra='''
# Publicación autorizada R7 — 2026-12-14. Conservación local sin subir duplicados/privados.
/LocalBackups/
/LocalProduction/
/LocalTools/
/MODELOS_TRIPO_ORIGINALES/
/PARA_COMPARTIR/
# Recursos Tripo de producción autorizados; el experimento Meshy E17 sigue privado.
!/ProyectoRPGRTS/Assets/LocalOnly/
!/ProyectoRPGRTS/Assets/LocalOnly.meta
/ProyectoRPGRTS/Assets/LocalOnly/*
!/ProyectoRPGRTS/Assets/LocalOnly/Tripo/
!/ProyectoRPGRTS/Assets/LocalOnly/Tripo.meta
!/ProyectoRPGRTS/Assets/LocalOnly/TripoEnvironment/
!/ProyectoRPGRTS/Assets/LocalOnly/TripoEnvironment.meta
!/ProyectoRPGRTS/Assets/LocalOnly/Production06/
!/ProyectoRPGRTS/Assets/LocalOnly/Production06.meta
# Paquetes Asset Store: distribuir incorporados al juego; fuentes mediante licencia propia.
/ProyectoRPGRTS/Assets/ThirdParty/VisualWorld06/
/ProyectoRPGRTS/Assets/Art/Environments/Aethernia/VisualIntegration07/Meshes/
# Herramientas descargadas/instaladores de pruebas, no fuentes del proyecto.
/Tools/Installer/nsis-*/
/Tools/Installer/*.zip
/Tools/Installer/*.exe
/Tools/Installer/*.bin
# Cachés de Python y temporales locales.
*.pyc
*.pyo
'''
p.write_text(txt.rstrip()+'\n'+extra,encoding='utf-8')
a=r/'AGENTS.md';s=a.read_text(encoding='utf-8');s=s.replace('- No ejecutar operaciones Git, incluida consulta de estado o diferencias. No modificar ni eliminar `.git`. Los nombres de ramas, PR y pruebas de fases inferiores son antecedentes históricos.','- Por defecto el desarrollo es local y sin Git. Excepción explícita del usuario (2026-12-14): publicar la versión aprobada 0.5.2 R7 en RPGRTS, conservar historial, actualizar main/dev por avance rápido y publicar su ZIP como Release. Sin force/reset ni credenciales, partidas personales, respaldos o recursos de terceros sin licencia de redistribución. Fuera de esta publicación se mantiene el flujo local. Los PR anteriores son históricos.')
a.write_text(s,encoding='utf-8')
# Manifest only: original third-party bytes stay local and are not redistributed as loose assets.
excluded=[]
for root in [r/'ProyectoRPGRTS/Assets/ThirdParty/VisualWorld06',r/'ProyectoRPGRTS/Assets/Art/Environments/Aethernia/VisualIntegration07/Meshes']:
 for p in sorted(root.rglob('*')):
  if not p.is_file():continue
  row={'path':p.relative_to(r/'ProyectoRPGRTS').as_posix(),'bytes':p.stat().st_size,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()}
  if p.suffix=='.meta':
   m=re.search(r'^guid: ([0-9a-f]{32})',p.read_text(encoding='utf-8-sig',errors='replace'),re.M)
   if m:row['guid']=m.group(1)
  excluded.append(row)
(r/'Docs/DEPENDENCIAS_EXTERNAS_R7.json').write_text(json.dumps({'version':'0.5.2-r7','files':excluded},ensure_ascii=False,indent=2),encoding='utf-8')
files=[v for v in subprocess.check_output(['git','ls-files','-c','-o','--exclude-standard','-z'],cwd=r).decode().split('\0') if v and (r/v).is_file()]
files=list(dict.fromkeys(files)); large=[];counts=collections.Counter();size=0
for f in files:
 n=(r/f).stat().st_size;size+=n;counts[f.split('/')[0]]+=1
 if n>=40*1048576:large.append({'path':f,'MB':round(n/1048576,1)})
# Keep only the large new Tripo exports in LFS, without rewriting old history.
attr=r/'.gitattributes';s=attr.read_text(encoding='utf-8-sig')
for v in large:
 if v['path'].lower().endswith('.fbx'):
  s+='\n"'+v['path']+'" filter=lfs diff=lfs merge=lfs -text\n'
attr.write_text(s,encoding='utf-8')
secret_patterns=[re.compile(rb'gh[pousr]_[A-Za-z0-9]{30,}'),re.compile(rb'github_pat_[A-Za-z0-9_]{45,}'),re.compile(rb'sk-(?:proj-)?[A-Za-z0-9_-]{35,}'),re.compile(rb'-----BEGIN (?:RSA |EC |OPENSSH )?PRIVATE KEY-----'),re.compile(rb'AKIA[0-9A-Z]{16}')]
text_ext={'.cs','.py','.ps1','.json','.md','.txt','.yml','.yaml','.toml','.ini','.cfg','.xml','.html','.js','.ts','.nsi','.asset','.unity','.prefab','.mat'};hits=[]
for f in files:
 p=r/f
 if p.suffix.lower() not in text_ext or p.stat().st_size>15*1048576:continue
 data=p.read_bytes()
 if any(pattern.search(data) for pattern in secret_patterns):hits.append(f)
report={'files':len(files),'GB':round(size/1073741824,3),'top':dict(counts),'large':large,'secretPatternFiles':hits,'thirdPartyFilesManifest':len(excluded)}
(l/'preflight.json').write_text(json.dumps(report,indent=2),encoding='utf-8');print(json.dumps(report))
assert not hits,'Review secret pattern files before staging'
assert not any((r/f).stat().st_size>=100*1048576 for f in files),'Unmanaged oversized Git file'
