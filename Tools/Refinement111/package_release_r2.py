from pathlib import Path
import json,hashlib,zipfile,struct
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
logs=root/'ProyectoRPGRTS/Logs/Refinement111';build=json.loads((logs/'windows-build-r2.json').read_text(encoding='utf-8-sig'))
assert build['result']=='Succeeded' and build['version']=='0.4.2'
legacy=json.loads((logs/'windows-smoke-r2-process.json').read_text(encoding='utf-8-sig'));features=json.loads((logs/'windows-features-r2-process.json').read_text(encoding='utf-8-sig'))
assert legacy['exitCode']==features['exitCode']==0
assert (Path(legacy['folder'])/'result.txt').read_text(encoding='utf-8-sig').startswith('PASS 193 checks')
result=json.loads((Path(features['folder'])/'player-v111-result.json').read_text(encoding='utf-8-sig'));assert result['success'] and result['existing']['success']
folder=Path(build['output']).parent.resolve();assert folder.is_relative_to(root/'Builds')
exe=(folder/'Aethernia.exe').read_bytes();offset=struct.unpack_from('<I',exe,0x3c)[0];assert exe[:2]==b'MZ' and struct.unpack_from('<H',exe,offset+4)[0]==0x8664
output=root/'Builds/Aethernia-Alfa-0.4.2-V11.1-Windows-x64.zip';assert not output.exists(),'Preserve previous package'
readme='''AETHERNIA — ALFA 0.4.2 / V11.1\nEjecuta Aethernia.exe conservando sus carpetas adyacentes.\nCargar partida abre un archivo de aventuras. Los respaldos se cargan como copias nuevas.\nPara recuperar Mathias: Elfo Guerrero, nivel 4, elige su respaldo en Cargar partida.\nLa build anterior y las partidas originales se conservan.\nWASD: explorar. E: interactuar. C: personaje/árbol. I: inventario. Esc: pausa.\nCampamento: inventario, Equipo de campamento, Acampar; descanso requiere comida.\nCasa propia: E, Descansar. Almacén: E, Economía, Mercado manual.\nMover se elige explícitamente en combate. Auxiliar: aliado derribado a 2 m.\nValidación: 193 comprobaciones heredadas + 62 nuevas + 43 combate, proceso Windows real.\nNo es aceptación humana ni certificación de FPS; funciones pendientes en Docs/MATRIZ_V111.md.\n'''
(folder/'LEEME-V11.1.txt').write_text(readme,encoding='utf-8')
manifest=[]
with zipfile.ZipFile(output,'w',compression=zipfile.ZIP_DEFLATED,compresslevel=5,allowZip64=True) as archive:
    for file in sorted(folder.rglob('*')):
        if not file.is_file():continue
        rel=file.relative_to(folder)
        if any('DoNotShip' in s or 'DontShip' in s for s in rel.parts):continue
        assert not file.is_symlink()
        archive.write(file,'AetherniaAlfa042/'+rel.as_posix());manifest.append({'path':rel.as_posix(),'bytes':file.stat().st_size})
with zipfile.ZipFile(output) as archive:assert archive.testzip() is None
with output.open('rb') as file:sha=hashlib.file_digest(file,'sha256').hexdigest()
report={'zip':str(output),'bytes':output.stat().st_size,'sha256':sha,'zipCRC':'PASS','x64':True,'version':'0.4.2','files':len(manifest),'legacyChecks':193,'newChecks':result['passed'],'combatChecks':result['existing']['passed'],'featuresProcess':features['folder'],'manifest':manifest}
(logs/'release-package-r2.json').write_text(json.dumps(report,indent=2),encoding='utf-8');output.with_suffix(output.suffix+'.sha256.txt').write_text(sha+'  '+output.name+'\n',encoding='ascii')
print(json.dumps({k:v for k,v in report.items() if k!='manifest'}))
