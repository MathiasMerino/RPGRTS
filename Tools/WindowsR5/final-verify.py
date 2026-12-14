from pathlib import Path
import json,hashlib
r=Path.cwd();p=r/'ProyectoRPGRTS/Logs/WindowsR5';read=lambda x:json.loads(Path(x).read_text(encoding='utf-8-sig'))
b=read(p/'build-result.json');raw=read(r/'ProyectoRPGRTS/Logs/Tutorial122/windows-collisions-r5-process.json');w=read(Path(raw['qa'])/'Logs/Tutorial122/windows-result.json');pack=read(p/'release-package.json');portable=read(p/'portable-process.json')
assert b['result']=='Succeeded' and b['errors']==0 and raw['exitCode']==0 and raw['inputUnchanged'] and raw['convoyUnchanged'] and w['success']
assert pack['zipCRC']=='PASS' and pack['extractedFilesSHA']=='PASS' and portable['exitCode']==0 and portable['inputUnchanged']
assert (Path(portable['qa'])/'result.txt').read_text(encoding='utf-8-sig').startswith('PASS ')
m=read(p/'protected-inputs.json');saves=read(m['manifest']);assert all(hashlib.sha256(Path(x['source']).read_bytes()).hexdigest()==x['sha256'] for x in saves)
for folder in ['CollisionSmooth01','CollisionScenes02']:
 for x in read(r/'ProyectoRPGRTS/Logs'/folder/'source-hashes.json'):assert hashlib.sha256(Path(x['path']).read_bytes()).hexdigest()==x['sha256'],x['path']
with Path(pack['zip']).open('rb') as f:assert hashlib.file_digest(f,'sha256').hexdigest()==pack['sha256']
for x in pack['manifest']:
 f=Path(pack['extracted'])/x['path']
 with f.open('rb') as stream:assert hashlib.file_digest(stream,'sha256').hexdigest()==x['sha256']
final={'success':True,'label':'0.5.2R5 Colisiones','build':b,'windowsChecks':{k:w[k]['passed'] for k in ['core','chapter','preparation','convoy','economy']},'windowsNavigationWalks':w['navigation']['actualWalks'],'portableResult':(Path(portable['qa'])/'result.txt').read_text(encoding='utf-8-sig').splitlines()[0],'package':{k:pack[k] for k in ['zip','bytes','sha256','extracted','files','x64','zipCRC','extractedFilesSHA']},'protectedSaves':len(saves),'sourcesUnchanged':True}
(p/'final-result.json').write_text(json.dumps(final,indent=2),encoding='utf-8')
s=Path('Docs/AI_STATE.md').read_text(encoding='utf-8');s=s.replace('# AI_STATE — Colisiones02 / base Alfa0.5.2R4','# AI_STATE — Windows0.5.2R5 / Colisiones02').replace('2026-12-12. Solo','2026-12-13. Solo').replace('GUI PID17784/7800','GUI PID38512/7800').replace('## Entrega Windows anterior','## Entrega Windows vigente').replace('Builds/AetherniaAlpha052WindowsR4/Aethernia.exe; versión0.5.2 x64/LZ4HC.','Builds/AetherniaAlpha052WindowsR5/Aethernia.exe; versión0.5.2 R5 Colisiones x64/LZ4HC.').replace('PARA_COMPARTIR/Aethernia_0.5.2_R4_Windows:184archivos. Compartir carpeta completa.',f"PARA_COMPARTIR/Aethernia_0.5.2_R5_Windows:{pack['files']}archivos. Compartir carpeta completa.").replace('ZIP PARA_COMPARTIR/Aethernia_Alfa_0.5.2_R4_Capitulo_Guiado_Windows.zip;940320685bytes.',f"ZIP PARA_COMPARTIR/Aethernia_Alfa_0.5.2_R5_Colisiones_Windows.zip;{pack['bytes']}bytes.").replace('SHA601c40f7ae51afb30aaf947201af3d4098f87d34fb209f5289b3c750371c537f.','SHA'+pack['sha256']+'.').replace('CRC/x64/184SHA/arranque portátil comprobados entonces; sin guardados privados.','CRC/x64/SHA yarranque/regresión portátil comprobados enR5; sin guardados privados.').replace('Versiones anteriores conservadas. R4 NO incluye Colisiones01/02; no se ha pedido una nueva build.','R5 incluye Colisiones01/02. R4 yversiones anteriores conservadas.').replace('21archivos/selector SHA intactos.','22archivos/selector SHA intactos.').replace('Manifiesto actual: ProyectoRPGRTS/Logs/CollisionScenes02/protected-inputs.json.','Manifiesto actual: ProyectoRPGRTS/Logs/WindowsR5/protected-inputs.json.').replace('Siguiente: probar MAIN actual enUnity; arreglos están locales, ejecutableR4 sigue anterior. Sin macrofase nueva.','Siguiente: compartir ZIP/carpeta R5 yrecoger revisiónhumana; no macrofase nueva.')
s+='\n## WindowsR5 — 2026-12-13\nBuild0errores/2avisos heredados; sieteescenas/LZ4HC; fuentes deColisiones01/02 sin cambios.\nWindowsnativo: '+str(final['windowsChecks'])+';48rutas4razas,guía yregresiónportátil PASS.\nRecibos Logs/WindowsR5/final-result.json; herramientas Tools/WindowsR5; entrega Docs/ENTREGA_WINDOWS_R5.md.\n'
assert len(s.splitlines())<=60
Path('Docs/AI_STATE.md').write_text(s,encoding='utf-8')
report=f'''# Aethernia — Windows0.5.2 R5 / Colisiones
2026-12-13. Build x64 de la copia local, sin Git ni cambios de gameplay.
Carpeta: {pack['extracted']}
Ejecutable: Aethernia.exe; conservar Aethernia_Data y DLL/carpetas juntas.
ZIP: {pack['zip']}
Tamaño ZIP: {pack['bytes']}bytes. SHA256: {pack['sha256']}.
Incluye las correcciones Colisiones01/02 y las siete escenas de campaña.
Compilación:0errores/2avisos heredados; LZ4HC. Fuentes verificadas sin cambios.
Windows: {final['windowsChecks']};48rutas4razas, guía yproducción física.
Portable: {final['portableResult']}. ZIPCRC/x64/{pack['files']}SHA y22partidas protegidas PASS.
R4 yversiones anteriores preservadas. No se incluyen partidas personales.
Límites: QA automatizada; revisión humana/FPS y nuevo recorrido completoII–V pendientes; P1 deIlan conservada.
Recibos: ProyectoRPGRTS/Logs/WindowsR5/final-result.json yTutorial122/windows-collisions-r5-process.json.
'''
Path('Docs/ENTREGA_WINDOWS_R5.md').write_text(report,encoding='utf-8')
for path,text in [('CHECKLIST.md',f'\n- [x] WINDOWS-R5 (2026-12-13): ejecutable0.5.2R5 x64/LZ4HC conColisiones01/02,0errores; Windows{final["windowsChecks"]}/48rutas yportable PASS;ZIPCRC/{pack["files"]}SHA y22partidas intactas. Docs/ENTREGA_WINDOWS_R5.md.\n'),('Docs/REGISTRO_V112.md',f'\n## Windows0.5.2 R5 — 2026-12-13\nGenerada nueva build solicitada sin sobrescribir R4, sin modificar gameplay/fuentes decolisiones. Windows{final["windowsChecks"]},48recorridos4razas/guía yportable PASS. Sieteescenas,x64/LZ4HC,0errores/2avisos heredados;ZIP{pack["bytes"]}bytes,CRC/{pack["files"]}SHA,22partidas intactas. FuentesMeta congeladas. DocENTREGA_WINDOWS_R5;recibos Logs/WindowsR5; revisiónhumana/FPS/II–V yP1 pendientes.\n')]:
 f=Path(path);f.write_text(f.read_text(encoding='utf-8-sig')+text,encoding='utf-8')
print(json.dumps({k:v for k,v in final.items() if k not in ['build','package']}));print('Shared ZIP',pack['zip'],'bytes',pack['bytes'])
