from pathlib import Path
import json,hashlib,zipfile,struct
r=Path.cwd().resolve();assert str(r).lower()==r'c:\users\mathy\desktop\proyecto game'
logs=r/'ProyectoRPGRTS/Logs/Tutorial122'
b=json.loads((logs/'windows-build-r4.json').read_text(encoding='utf-8-sig'));assert b['result']=='Succeeded' and b['version']=='0.5.2'
receipt=json.loads((logs/'windows-r4-process.json').read_text(encoding='utf-8-sig'));assert receipt['exitCode']==0 and receipt['inputUnchanged']
qa=json.loads((Path(receipt['qa'])/'Logs/Tutorial122/windows-result.json').read_text(encoding='utf-8-sig'));assert qa['success']
folder=Path(b['output']).parent.resolve();assert folder.is_relative_to(r/'Builds')
raw=(folder/'Aethernia.exe').read_bytes();off=struct.unpack_from('<I',raw,0x3c)[0];assert raw[:2]==b'MZ' and struct.unpack_from('<H',raw,off+4)[0]==0x8664
out=r/'PARA_COMPARTIR/Aethernia_Alfa_0.5.2_R4_Capitulo_Guiado_Windows.zip';assert not out.exists(),'Preserve existing package'
name='Aethernia_0.5.2_R4_Windows';extracted=r/'PARA_COMPARTIR'/name;assert not extracted.exists(),'Preserve existing shared folder'
readme='''CRÓNICAS DE AETHERNIA — ALFA 0.5.2 / V12.2
Abre Aethernia.exe junto a Aethernia_Data y las DLL incluidas. Para compartir, envía esta carpeta completa o su ZIP.
Controles: WASD / clic derecho para caminar; E interactuar; I inventario; M mapa; B construir; K reino; ESC cerrar o pausa.
Capítulo I: Mara y la carga → territorio → Centro → Granja → Taller → Vivienda si falta población → Mina en un yacimiento → Cuartel → Tarek → dos soldados → defensa RTS → molino.
La producción es automática con trabajadores, insumos, reservas finitas y espacio. Selecciona físicamente cada productor para asignar habitantes.
B: categoría y plano reales; vista verde/roja; clic izquierdo confirma; ESC cancela sin coste. Se reutilizan los edificios existentes.
El sendero y la flecha dorada siguen el objetivo; Mostrar/Ocultar camino y Ayuda permiten ajustarlos aunque la tarjeta esté desactivada.
RPG: Mover muestra casillas de1m. Dorado libre, rojo ocupado, gris fuera de alcance. Clic derecho mueve; destinos rechazados no gastan movimiento.
Tras el molino, habla con Tarek para Ilan. En tu territorio: Compañeros → incorporar. Centro → Preparar expedición → confirmar2alimentos. Abrir/cancelar no cobra y no se repite el cargo.
ESC cierra primero el diálogo/submenú abierto; desde exploración abre pausa. Guardar ofrece nueva ranura o sobrescritura con respaldo. Cargar abre una copia del archivo seleccionado.
El convoy presenta dos decisiones exclusivas. ESC permite posponer; elección, recompensa, fragmento y siguiente objetivo se guardan. Madera y alimento respetan la capacidad del almacén.
Tus partidas originales no se incluyen en esta carpeta. La build0.5.1 y versiones anteriores se conservan por separado.
Validación: recorrido nativo del CapítuloI/RTS, UI con entrada de teclado/ratón, compañeros/suministros, convoy en copias de prueba,48trayectos de4razas y producción física.
Límites: candidata para revisión humana de legibilidad, audio, comodidad y balance. Sin certificación FPS ni recorrido nuevo completo deII–V. Continúa pendiente la incidencia histórica de la patrullaIV cuando muere el acompañante.
'''
readme_path=folder/'LEEME-ALFA-0.5.2.txt';assert not readme_path.exists();readme_path.write_text(readme,encoding='utf-8')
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
result={'version':'0.5.2','zip':str(out),'bytes':out.stat().st_size,'sha256':sha,'x64':True,'zipCRC':'PASS','extractedFilesSHA':'PASS','extracted':str(extracted),'files':len(manifest),'manifest':manifest,'limits':'Payload identical after extraction. Portable Windows launch is a separate check.'}
(logs/'release-package.json').write_text(json.dumps(result,indent=2),encoding='utf-8');out.with_suffix('.zip.sha256.txt').write_text(sha+'  '+out.name+'\n',encoding='ascii');print(json.dumps({k:v for k,v in result.items() if k!='manifest'}))
