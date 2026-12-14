from pathlib import Path
import json,hashlib,zipfile,struct
r=Path.cwd().resolve();assert str(r).lower()==r'c:\users\mathy\desktop\proyecto game'
logs=r/'ProyectoRPGRTS/Logs/Tutorial121'
b=json.loads((logs/'windows-build-r2.json').read_text(encoding='utf-8-sig'));assert b['result']=='Succeeded' and b['version']=='0.5.1'
receipt=json.loads((logs/'windows-r2-process.json').read_text(encoding='utf-8-sig'));assert receipt['exitCode']==0 and receipt['inputUnchanged']
qa=json.loads((Path(receipt['qa'])/'Logs/Tutorial121/windows-result.json').read_text(encoding='utf-8-sig'));assert qa['success']
folder=Path(b['output']).parent.resolve();assert folder.is_relative_to(r/'Builds')
raw=(folder/'Aethernia.exe').read_bytes();off=struct.unpack_from('<I',raw,0x3c)[0];assert raw[:2]==b'MZ' and struct.unpack_from('<H',raw,off+4)[0]==0x8664
out=r/'PARA_COMPARTIR/Aethernia_Alfa_0.5.1_Tutorial_Contextual_Windows.zip';assert not out.exists(),'Preserve existing package'
name='Aethernia_0.5.1_Windows';extracted=r/'PARA_COMPARTIR'/name;assert not extracted.exists(),'Preserve existing shared folder'
readme='''CRÓNICAS DE AETHERNIA — ALFA 0.5.1: TUTORIAL CONTEXTUAL
Candidata local V12.1 / Windows x64. Ejecuta Aethernia.exe conservando los archivos de esta carpeta.
Unity MAIN: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity
Para revisar el tutorial completo, crea una partida nueva. Las partidas avanzadas conservan su progreso.
WASD: caminar; clic derecho: destino; E: interactuar; I: inventario; C: personaje; M: mapa.
La primera indicación conduce a Mara. Las lecciones aparecen según el estado real y pueden omitirse o repasarse desde Ayuda.
Mostrar/Ocultar camino controla el sendero; continúa aunque la tarjeta de tutorial esté desactivada. Solo muestra rutas completas por NavMesh.
Combate: selecciona tu retrato, Mover y casilla con clic derecho, rival y Atacar; luego Fin de turno. Rechazar un destino no completa la lección.
El D20 lateral presenta la tirada nativa, con modificador y defensa. Acelerar cambia solo la presentación.
Curación: con PV incompletos y ración disponible, Inventario > Ración > Consumir. Solo una curación real con consumo completa la lección.
Construcción: B > Administración > Centro; después Producción > Granja/Taller. Vista verde/roja; clic izquierdo confirma y Esc cancela sin coste.
Selecciona el edificio construido y usa su botón real + Trabajador. La producción es automática con habitantes, insumos y espacio; puedes seguir explorando.
Espadas, báculos y escudos con montaje no validado se ocultan visualmente; equipo lógico, costes, daño y guardados se conservan. Los assets originales no se eliminan.
Pruebas automatizadas: entrada y movimiento corto, D20 real, CapítuloI/defensaRTS, Granja/cancelación/trabajador/entrega/save-load y12identidades.
No incluye guardados privados. La versión0.5.0 anterior se conserva por separado.
Límites: candidata para revisión humana del tutorial, legibilidad, mezcla de audio y comodidad. Sin certificación FPS ni recorrido nuevo completo II–V.
'''
readme_path=folder/'LEEME-ALFA-0.5.1.txt';assert not readme_path.exists();readme_path.write_text(readme,encoding='utf-8')
manifest=[]
with zipfile.ZipFile(out,'x',compression=zipfile.ZIP_DEFLATED,compresslevel=5,allowZip64=True) as z:
 for p in sorted(folder.rglob('*')):
  if not p.is_file():continue
  rel=p.relative_to(folder)
  if any('DoNotShip' in s or 'DontShip' in s for s in rel.parts):continue
  assert not p.is_symlink() and not any(s in {'.git','Logs','AetherniaPrototype','.last-adventure'} for s in rel.parts)
  z.write(p,name+'/'+rel.as_posix())
  with p.open('rb') as f:sha=hashlib.file_digest(f,'sha256').hexdigest()
  manifest.append({'path':rel.as_posix(),'bytes':p.stat().st_size,'sha256':sha})
with zipfile.ZipFile(out) as z:
 assert z.testzip() is None
 for info in z.infolist():
  target=(r/'PARA_COMPARTIR'/info.filename).resolve();assert target.is_relative_to(extracted)
  z.extract(info,r/'PARA_COMPARTIR')
for row in manifest:
 p=extracted/row['path']
 with p.open('rb') as f:actual=hashlib.file_digest(f,'sha256').hexdigest()
 assert actual==row['sha256'] and p.stat().st_size==row['bytes'],row['path']
with out.open('rb') as f:sha=hashlib.file_digest(f,'sha256').hexdigest()
result={'version':'0.5.1','zip':str(out),'bytes':out.stat().st_size,'sha256':sha,'x64':True,'zipCRC':'PASS','extractedFilesSHA':'PASS','extracted':str(extracted),'files':len(manifest),'manifest':manifest,'limits':'Payload identical after extraction. Portable Windows launch is a separate check.'}
(logs/'release-package.json').write_text(json.dumps(result,indent=2),encoding='utf-8');out.with_suffix('.zip.sha256.txt').write_text(sha+'  '+out.name+'\n',encoding='ascii');print(json.dumps({k:v for k,v in result.items() if k!='manifest'}))
