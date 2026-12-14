from pathlib import Path
import json,hashlib,zipfile,struct
r=Path.cwd().resolve();assert str(r).lower()==r'c:\users\mathy\desktop\proyecto game'
logs=r/'ProyectoRPGRTS/Logs/Inventory64'
b=json.loads((logs/'build-result.json').read_text(encoding='utf-8-sig'));assert b['result']=='Succeeded' and b['version']=='0.5.2' and b['errors']==0
receipt=json.loads((r/'ProyectoRPGRTS/Logs/Tutorial122/windows-inventory-r7-process.json').read_text(encoding='utf-8-sig'));assert receipt['exitCode']==0 and receipt['inputUnchanged'] and receipt['convoyUnchanged']
qa=json.loads((Path(receipt['qa'])/'Logs/Tutorial122/windows-result.json').read_text(encoding='utf-8-sig'));assert qa['success']
folder=Path(b['output']).parent.resolve();assert folder.is_relative_to(r/'Builds')
raw=(folder/'Aethernia.exe').read_bytes();off=struct.unpack_from('<I',raw,0x3c)[0];assert raw[:2]==b'MZ' and struct.unpack_from('<H',raw,off+4)[0]==0x8664
name='Aethernia_0.5.2_R7_Windows';out=r/'PARA_COMPARTIR/Aethernia_Alfa_0.5.2_R7_Inventario_Windows.zip';extracted=r/'PARA_COMPARTIR'/name
assert not out.exists() and not extracted.exists(),'Preserve earlier packages'
readme='''CRÓNICAS DE AETHERNIA — ALFA 0.5.2 R7 / INVENTARIO
Para jugar: abre Aethernia.exe. Debe permanecer junto a Aethernia_Data y todas las DLL/carpetas incluidas.
Para compartir: envía el ZIP completo o la carpeta completa. Extrae el ZIP antes de ejecutar.
Controles: WASD/clic derecho caminar; E interactuar; I inventario; M mapa; B construir; K reino; ESC cerrar o pausa.
Incluye las correcciones de colisión y navegación. Inventario ampliado a64 objetos, conespacio de misión independiente para mensajes yfragmentos delconvoy. Los compañeros no cancelan conversaciones al cruzarse.
Capítulo I: Mara/carga → territorio → Centro → Granja → Taller → Vivienda si falta población → Mina → Cuartel → Tarek → dos soldados → defensa RTS → molino.
La guía, Ayuda y Mostrar/Ocultar camino orientan el objetivo. Guardar permite ranura nueva o sobrescritura con respaldo; cargar abre una copia.
RPG: Mover revela casillas de1m; clic derecho para caminar. Construcción: vista verde/roja; clic izquierdo confirma y ESC cancela sin coste.
No se incluyen partidas personales. Los guardados de cada jugador permanecen en su equipo.
Candidata para pruebas: revisión humana/FPS y recorrido nuevo completo II–V pendientes. Incidencia histórica IV con acompañante muerto aún abierta.
'''
(folder/'LEEME-AETHERNIA.txt').write_text(readme,encoding='utf-8-sig')
manifest=[]
with zipfile.ZipFile(out,'w',zipfile.ZIP_DEFLATED,compresslevel=6) as z:
 for f in sorted(folder.rglob('*')):
  if not f.is_file():continue
  rel=f.relative_to(folder)
  if any('DoNotShip' in part or 'DontShip' in part for part in rel.parts):continue
  assert not f.is_symlink() and not any(part in {'.git','Logs','AetherniaPrototype','.last-adventure'} for part in rel.parts)
  assert not f.name.startswith(('adventure-','demo-e22-'))
  z.write(f,name+'/'+rel.as_posix())
  with f.open('rb') as stream:sha=hashlib.file_digest(stream,'sha256').hexdigest()
  manifest.append({'path':rel.as_posix(),'bytes':f.stat().st_size,'sha256':sha})
with zipfile.ZipFile(out) as z:
 assert z.testzip() is None
 for info in z.infolist():
  target=(r/'PARA_COMPARTIR'/info.filename).resolve();assert target.is_relative_to(extracted)
  z.extract(info,r/'PARA_COMPARTIR')
for row in manifest:
 f=extracted/row['path']
 with f.open('rb') as stream:actual=hashlib.file_digest(stream,'sha256').hexdigest()
 assert actual==row['sha256'] and f.stat().st_size==row['bytes']
with out.open('rb') as stream:sha=hashlib.file_digest(stream,'sha256').hexdigest()
result={'version':'0.5.2','label':'R7 Inventario','zip':str(out),'bytes':out.stat().st_size,'sha256':sha,'x64':True,'zipCRC':'PASS','extractedFilesSHA':'PASS','extracted':str(extracted),'files':len(manifest),'manifest':manifest,'limits':'Portable launch verified separately; no private saves included.'}
(logs/'release-package.json').write_text(json.dumps(result,indent=2),encoding='utf-8');out.with_suffix('.zip.sha256.txt').write_text(sha+'  '+out.name+'\n',encoding='ascii');print(json.dumps({k:v for k,v in result.items() if k!='manifest'}))
