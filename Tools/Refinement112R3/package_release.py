from pathlib import Path
import json,hashlib,zipfile,struct,datetime
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==r
logs=r/'ProyectoRPGRTS/Logs/Refinement112R3';b=json.loads((logs/'windows-build.json').read_text(encoding='utf-8-sig'));assert b['result']=='Succeeded' and b['version']=='0.4.4'
n=json.loads((logs/'windows-new-process.json').read_text(encoding='utf-8-sig'));l=json.loads((logs/'windows-legacy-process.json').read_text(encoding='utf-8-sig'));assert n['exitCode']==l['exitCode']==0 and n['inputsUnchanged'] and l['inputsUnchanged']
qa=json.loads((Path(n['folder'])/'player-v112-result.json').read_text(encoding='utf-8-sig'));assert qa['success'] and all(qa[x]['success'] for x in ['clue','ui','walls']);assert (Path(l['folder'])/'result.txt').read_text(encoding='utf-8-sig').startswith('PASS 193 checks')
r3=json.loads((logs/'windows-r3-process.json').read_text(encoding='utf-8-sig'));assert r3['exitCode']==0 and r3['inputUnchanged']
r3qa=json.loads((Path(r3['folder'])/'player-r3-result.json').read_text(encoding='utf-8-sig'));assert r3qa['success']
folder=Path(b['output']).parent.resolve();assert folder.is_relative_to(r/'Builds')
exe=(folder/'Aethernia.exe').read_bytes();off=struct.unpack_from('<I',exe,0x3c)[0];assert exe[:2]==b'MZ' and struct.unpack_from('<H',exe,off+4)[0]==0x8664
out=r/'Builds/Aethernia-Alfa-0.4.4-V11.2-R3-Windows-x64.zip';assert not out.exists(),'Preserve existing package'
readme='''AETHERNIA — ALFA 0.4.4 / V11.2 R3\nEjecuta Aethernia.exe con sus carpetas adyacentes.\nLa 0.4.2 y las partidas originales se conservan. No se incluyen guardados privados en este ZIP.\nUnity: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity\nEcos del Umbral: vuelve al cajón sellado, Resolver encuentro.\nEn combate: Mover muestra casillas; clic derecho elige destino; respeta movimiento y muros.\nCentro del campamento: seleccionar → Preparar expedición → revisar coste/grupo → Confirmar.\nEsc/cancelar no cobra suministros. Casa propia: E → Descansar (2 alimentos).\nBolsa llena: vende una pieza sin equipar en el campamento o consume ración si estás herido.\nWASD explorar; E interacción; C personaje; I inventario; Esc pausa.\nR3: Centro mejorable sin perder acciones, Defensa muestra requisitos y costes.\nCaminos visuales entre accesos de edificios, sin nuevas colisiones.\nR3Windows: asalto44 y caminos41; Editor: GuardiánIII50 hasta enlaceIV.\nPruebas anteriores repetidas: NUnit3, Windows pista39/UI30/navegación31 y partidas nuevas3clases;193regresión heredada.\nEl catálogo contiene23misiones existentes:18principales/5opcionales. Esto no certifica cada misión jugada en V11.2.\nV11.2 sigue en desarrollo: expansión/ambiente/profundización pendientes; no certificación humana ni de FPS.\n'''
readme=readme.replace('pista39/UI30/navegación31','pista'+str(qa['clue']['passed'])+'/UI'+str(qa['ui']['passed'])+'/navegación'+str(qa['walls']['passed']))
readme_path=folder/'LEEME-V11.2-R3.txt';assert not readme_path.exists();readme_path.write_text(readme,encoding='utf-8')
manifest=[]
with zipfile.ZipFile(out,'w',compression=zipfile.ZIP_DEFLATED,compresslevel=5,allowZip64=True) as z:
 for p in sorted(folder.rglob('*')):
  if not p.is_file():continue
  rel=p.relative_to(folder)
  if any('DoNotShip' in s or 'DontShip' in s for s in rel.parts):continue
  assert not p.is_symlink();z.write(p,'AetherniaAlfa044/'+rel.as_posix())
  with p.open('rb') as f:sha=hashlib.file_digest(f,'sha256').hexdigest()
  manifest.append({'path':rel.as_posix(),'bytes':p.stat().st_size,'sha256':sha})
with zipfile.ZipFile(out) as z:assert z.testzip() is None
with out.open('rb') as f:sha=hashlib.file_digest(f,'sha256').hexdigest()
extract=r/'Builds/AetherniaAlpha044Extract';assert not extract.exists(),'Preserve existing extraction';extract.mkdir()
with zipfile.ZipFile(out) as z:
 for info in z.infolist():
  target=(extract/info.filename).resolve();assert target.is_relative_to(extract);z.extract(info,extract)
extracted=extract/'AetherniaAlfa044'
for row in manifest:
 p=extracted/row['path']
 with p.open('rb') as f:actual=hashlib.file_digest(f,'sha256').hexdigest()
 assert p.stat().st_size==row['bytes'] and actual==row['sha256'],row['path']
result={'zip':str(out),'version':'0.4.4','bytes':out.stat().st_size,'sha256':sha,'zipCRC':'PASS','x64':True,'extractedFilesSHA':'PASS','extracted':str(extracted),'files':len(manifest),'manifest':manifest,'limits':'Payload identical after extraction; portable launch must still run separately.'}
(logs/'release-package.json').write_text(json.dumps(result,indent=2),encoding='utf-8');out.with_suffix(out.suffix+'.sha256.txt').write_text(sha+'  '+out.name+'\n',encoding='ascii')
print(json.dumps({k:v for k,v in result.items() if k!='manifest'}))
