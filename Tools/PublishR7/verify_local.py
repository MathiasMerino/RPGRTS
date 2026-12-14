from pathlib import Path
import json,hashlib,subprocess,re
r=Path.cwd();assert str(r)==r'C:\Users\Mathy\Desktop\PROYECTO GAME';l=r/'ProyectoRPGRTS/Logs/PublishR7';load=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
rows=load(r/'ProyectoRPGRTS/Logs/Inventory64/source-hashes.json');assert all(sha(r/v['path'])==v['sha256'] for v in rows),'R7 source changed'
q=load(r/'ProyectoRPGRTS/Logs/Inventory64/final-result.json');assert q['success'];z=r/'PARA_COMPARTIR/Aethernia_Alfa_Windows.zip';assert z.stat().st_size==q['zipBytes'] and sha(z)==q['zipSHA256']
s=load(r/'ProyectoRPGRTS/Logs/Inventory64/protected-inputs.json');saved=load(Path(s['manifest']));assert all(sha(Path(v['source']))==v['sha256'] for v in saved)
files=[v for v in subprocess.check_output(['git','ls-files','-c','-o','--exclude-standard','-z'],cwd=r).decode().split('\0') if v and (r/v).is_file()];files=list(dict.fromkeys(files));suspect=[]
pat=re.compile(rb'''(?im)["']?(?:api[_-]?key|client[_-]?secret|access[_-]?token|refresh[_-]?token|password)["']?\s*[:=]\s*["']([A-Za-z0-9_./+=-]{18,})["']''')
for f in files:
 p=r/f
 if p.suffix.lower() in {'.json','.py','.cs','.ps1','.yml','.yaml','.toml','.ini','.cfg','.xml'} and p.stat().st_size<8*1048576 and pat.search(p.read_bytes()):suspect.append(f)
print('Credential literal review files',json.dumps(suspect));assert not suspect
public={k:q[k] for k in ['editorChecks','nunitPassed','windowsCore','windowsPreparation','windowsGuidance','portableChecks','buildErrors','buildWarnings','zipCRC','shippingFilesSHA','protectedSavesSHA','zipBytes','zipSHA256','limits']}
(r/'Docs/VALIDACION_R7.json').write_text(json.dumps(public,ensure_ascii=False,indent=2),encoding='utf-8')
(r/'Docs/PUBLICACION_R7.md').write_text('''# Publicación aprobada 0.5.2 R7

Autorización explícita del autor, 2026-12-14: publicar toda la última versión aprobada en MathiasMerino/RPGRTS. Se conserva historial existente, sin force/reset ni eliminar ramas. main y dev recibirán el mismo commit por avance rápido; main permanece predeterminada. Ramas y PR históricos se conservan.

Se incluyen código, escenas, configuración, modelos/prefabs/animaciones/PBR de producción Tripo, audio, fuentes, herramientas propias y documentación actuales. Se excluyen cachés, partidas personales, credenciales, respaldos, duplicados originales, herramientas descargadas y experimentos Meshy privados, que permanecen localmente.

Los originales sujetos a licencia Asset Store y tres mallas derivadas se recuperan según DEPENDENCIAS_EXTERNAS_R7.md y su manifiesto de601 archivos. No se certificó una importación limpia del clon con otra cuenta. El ZIP contiene la experiencia completa. Dos exportaciones grandes de aldea Tripo se almacenan en Git LFS, sin reescribir historia. El puente Tripo de Editor opcional conserva su configuración local; prepare_clone.py prepara otro clon sin esa ruta absoluta, con respaldo.

[Release Windows](https://github.com/MathiasMerino/RPGRTS/releases/tag/v0.5.2-r7). Archivo:Aethernia_Alfa_0.5.2_R7_Inventario_Windows.zip;939889274bytes;SHA256 ea8655c707fb21e68c77255dc65d45625221bd735389092c193815749055f003. El ZIP local fue renombrado Aethernia_Alfa_Windows.zip; se comprobó que conserva exactamente el SHA deR7. Usar carpeta extraída completa.

Pruebas ya ejecutadas: Editor48,NUnit7,Windows55/49/guía,portable205;build0errores/2avisos previos. VALIDACION_R7.json resume recibos sin partidas/datos personales. Publicar no implica otra ejecución ni campaña completaII–V/FPS aprobada. La aprobación del autor para publicar se distingue de esas limitaciones.

MAIN: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity. Incluye inventario64, misión independiente y correcciones delconvoy/colisiones. No se generaron modelos ni gastaron créditos enesta publicación.
''',encoding='utf-8')
(l/'verified-local.json').write_text(json.dumps({'zip':str(z),'zipSHA256':q['zipSHA256'],'sourceFilesMeta':len(rows),'protectedSaves':len(saved),'credentialsPatterns':0}),encoding='utf-8');print('R7 sources',len(rows),'ZIP SHA PASS; protected saves',len(saved))
