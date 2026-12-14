from pathlib import Path
import json,hashlib,zipfile,struct
r=Path.cwd().resolve();assert str(r).lower()==r'c:\users\mathy\desktop\proyecto game'
logs=r/'ProyectoRPGRTS/Logs/Tutorial12'
b=json.loads((logs/'windows-build-r2.json').read_text(encoding='utf-8-sig'));assert b['result']=='Succeeded' and b['version']=='0.5.0'
receipt=json.loads((logs/'windows-r2-process.json').read_text(encoding='utf-8-sig'));assert receipt['exitCode']==0 and receipt['inputUnchanged']
qa=json.loads((Path(receipt['qa'])/'Logs/Tutorial12/windows-result.json').read_text(encoding='utf-8-sig'));assert qa['success']
folder=Path(b['output']).parent.resolve();assert folder.is_relative_to(r/'Builds')
raw=(folder/'Aethernia.exe').read_bytes();off=struct.unpack_from('<I',raw,0x3c)[0];assert raw[:2]==b'MZ' and struct.unpack_from('<H',raw,off+4)[0]==0x8664
out=r/'PARA_COMPARTIR/Aethernia_Alfa_0.5_El_Despertar_Windows.zip';assert not out.exists(),'Preserve existing package'
name='Aethernia_0.5.0_Windows';extracted=r/'PARA_COMPARTIR'/name;assert not extracted.exists(),'Preserve existing shared folder'
readme='''CRÓNICAS DE AETHERNIA — ALFA 0.5: EL DESPERTAR\nCandidata local V12 / Windows x64. Ejecuta Aethernia.exe conservando sus archivos adyacentes.\nUnity MAIN: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity\nWASD: caminar; clic derecho: destino; E: interacción; I: inventario; C: personaje; M: mapa.\nGuía: Omitir paso o desactivar; Ayuda > Guía del aventurero permite repasar y configurar sendero/dados.\nCombate: Mover activa casillas; clic derecho selecciona casilla, Atacar/Guardia/Recuperar/Técnica y Fin de turno usan las reglas existentes.\nEl D20 muestra la tirada real; no vuelve a tirar. Acelerar cambia solo su presentación.\nConstrucción: B, plano, clic izquierdo válido; Esc cancela sin coste. E junto a Granja/Taller, + Trabajador.\nProducción automática con trabajadores, insumos y espacio; entregas y mantenimiento militar siguen consumiendo tiempo y recursos.\nEl tutorial y el ascenso no exigen esperar ciclos de producción. El trabajo puede continuar mientras exploras.\nLas partidas antiguas se respaldan en Backups/BeforeV12 antes de activar la nueva economía al cargarlas.\nNo se incluyen guardados privados. Versiones anteriores y sus instaladores se conservan por separado.\nPruebas reales: NUnit24/24 dirigidas; CapítuloI completo, RTS, nueva Granja, trabajadores, entregas y guardado/carga en Editor y Windows.\nCandidata para revisión humana: comprobar orientación/legibilidad, audio y comodidad de las lecciones. No certificación FPS ni recorrido nuevo completo II-V.\n'''
readme_path=folder/'LEEME-ALFA-0.5.txt';assert not readme_path.exists();readme_path.write_text(readme,encoding='utf-8')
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
result={'version':'0.5.0','zip':str(out),'bytes':out.stat().st_size,'sha256':sha,'x64':True,'zipCRC':'PASS','extractedFilesSHA':'PASS','extracted':str(extracted),'files':len(manifest),'manifest':manifest,'limits':'Payload identical after extraction. Portable Windows launch is a separate check.'}
(logs/'release-package.json').write_text(json.dumps(result,indent=2),encoding='utf-8');out.with_suffix('.zip.sha256.txt').write_text(sha+'  '+out.name+'\n',encoding='ascii');print(json.dumps({k:v for k,v in result.items() if k!='manifest'}))
