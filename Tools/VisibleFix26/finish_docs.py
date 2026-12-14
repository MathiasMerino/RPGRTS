from pathlib import Path
import json,re,hashlib
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r.resolve()
e=r/'ProyectoRPGRTS/Logs/VisibleFix26'
folders=['WindowsR4Fresh','WindowsR4Resume']+['WindowsR4Race-'+race+'_'+cls for race in ['elf','dwarf'] for cls in ['warrior','monk','mage']]
records=[]
for folder in folders:
 p=e/folder/'result.txt';result=p.read_text(encoding='utf-8-sig')
 assert result.startswith('PASS'),(folder,result)
 steps=(e/folder/'steps.txt').read_text(encoding='utf-8-sig')
 heights=re.findall(r'PASS native animated racial height ([0-9.]+)m',steps)
 records.append({'case':folder,'outcome':result.strip(),'nativeAnimatedHeightMeters':heights,'sourceFixture':(e/folder/'fixture-source.txt').read_text(encoding='utf-8-sig') if (e/folder/'fixture-source.txt').exists() else None})
build=json.loads((e/'build-r4.json').read_text(encoding='utf-8-sig'));assert build['result']=='Succeeded' and build['errors']==0
tests=[json.loads((e/(n+'-final.json')).read_text(encoding='utf-8-sig'))['summary'] for n in ['chapter01','building','tactical']]
assert sum(t['passed'] for t in tests)==8 and all(t['failed']==0 for t in tests)
exe=r/'Builds/Aethernia_FullPower26_R4/CronicasDeAethernia.exe'
proof={'build':build,'executableSha256':hashlib.sha256(exe.read_bytes()).hexdigest(),'nunitDistinctPassed':8,'windowsFinalProcesses':records,'note':'Six racial resume fixtures validate FBX/avatar/material/animated scale/persistence, not six complete campaigns. Hidden player FPS not measured.'}
(e/'delivery-proof.json').write_text(json.dumps(proof,ensure_ascii=False,indent=2),encoding='utf-8')
p=r/'Docs/ENTREGA_FULLPOWER26.md';s=p.read_text(encoding='utf-8')
s=s.replace('105 muestras iniciales de deformación: siete modelos×cinco estados×tres tiempos, sin NaN ni explosiones.','147 muestras finales: siete modelos×siete mociones×tres tiempos, sin NaN/explosiones y con alturaIdle/suelo verificados.')
s=s.replace('Walk/llegada, guardar/cargar','Walk/Run/llegada, guardar/cargar')
s=s.replace('Build Windows nueva en curso: Builds/Aethernia_FullPower26. Estado final y QA nativa se añadirán al concluir, nunca se presume PASS por compilar.','Build final Builds/Aethernia_FullPower26_R4/CronicasDeAethernia.exe: Succeeded,0errores/2avisos antiguos AudioDirector.cs:64 por FindFirstObjectByType. Dos escenas correctas en perfil Windows,797,175,391bytes. Primer build2774.7s de shaders; R4 con caché37.0s; tiempo de build no es FPS.')
if '## Cierre Windows y correcciones de validación' not in s:
 s+='''
## Cierre Windows y correcciones de validación
R4:8procesos funcionales PASS: partida nueva con CapítuloI/construcción/producción/RPG/RTS/ruinas/guardado, reapertura en otro proceso y seis continuaciones raciales desde fixtures del Editor. Estas seis verifican candidatoFBX, AvatarHumanoid, shader soportado, altura animada e identidad/inventario/edificios/tropas/estado; no son seis campañas completas.
El Avatar derivado copiaba la escala interna1.84 del importador humano: el modelo se encogía al animar. Se reconstruyeron7Avatars con metadatos propios y mapeo público original; imágenes y muestras finales actualizadas. No se compensó con una escala artificial del actor.
NativeR1 falló en teclado virtual sin foco: QA ahora establece explícitamente teclado actual/estado por actualización y restaura configuración. R2/R3 completaron campaña Windows. R3Monje élfico falló al medir pose de importación en ventana oculta; R4 fuerza AlwaysAnimate/updateWhenOffscreen únicamente durante inspección, comprueba controlador real y restaura culling. Todos esos resultados anteriores permanecen en Logs/VisibleFix26.
No hay FPSWindows medidos: ventana oculta produjo0frames automáticos; capturas fuera de pantalla no se presentan como rendimiento. Galería y métricas son evidencia técnica; aprobación visual humana pendiente.
Resumen legible por herramientas y SHA del ejecutable en Logs/VisibleFix26/delivery-proof.json. Native Resume inicial con ExitCode no disponible se distingue del resultado propio PASS; las continuaciones raciales posteriores registran código0 cuando el manejador del proceso lo permite.
MAIN queda abierta, limpia, detenida, sin scripts ausentes; autoTick y overridebackground restaurados. Sin Git, sin compras ni publicación.
'''
p.write_text(s,encoding='utf-8')
p=r/'CHECKLIST.md';s=p.read_text(encoding='utf-8')
s=s.replace('captura final pendiente tras build.','capturas finales1920/1366 revisadas.')
s=s.replace('105muestras de deformación.','147muestras de deformación/alturaIdle, Walk/Run y6continuacionesWindows raciales.')
s=s.replace('| FP26-WIN | En desarrollo | Build.Run usa perfil existente con main+territorio y carpeta nueva Builds/Aethernia_FullPower26. Publicar estado real al terminar compilación y QA aislada; no sobrescribir previos. |','| FP26-WIN | Completado y verificado | R4 con main+territorio en perfil existente, carpeta nueva Aethernia_FullPower26_R4,0errores/2avisos antiguos.8procesosWindows PASS: campaña/reapertura/6fixturesraciales; FBX/Humanoid/material/altura/persistencia. Fallos anteriores registrados; sin FPS ni aceptación humana. |')
p.write_text(s,encoding='utf-8')
p=r/'REGISTRO_CAMBIOS.md';s=p.read_text(encoding='utf-8')
if 'Cierre FULL POWER26 R4' not in s:
 s+='''
#### Cierre FULL POWER26 R4
Siete Avatars reconstruidos conservando los metadatos de escala del importador de destino; copiar HumanDescription del origen1.84 causaba miniaturización al animar.147muestras finales7×7×3 con alturaIdle/suelo PASS; seis variantes Walk/Run/ataques/guardar-cargar y capturas actualizadas.
BuildR4 Succeeded0errores/2avisos antiguos AudioDirector,797175391bytes/37.0s con caché; primerbuild2774.7s recuperado de BuildReport tras timeoutCLI15min. R1/R2/R3 conservadas.2avisos no se presentan como errores ni se modifica AudioDirector fuera de alcance.
R4 Windows8procesos funcionales PASS: campaña nueva, reapertura y6fixturesraciales; estos últimos compruebanFBX/Avatar/materiales/altura animada/persistencia, no campañas completas. Teclado virtual QA reforzado tras falloR1; inspección QA temporal AlwaysAnimate/offscreen tras medida inválidaR3Monje oculto. Culling/controles normales intactos, ajustes QA restaurados; fallos previos conservados.
Sin FPS nativos: jugador oculto0frames automáticos. MAIN limpia/parada,0scripts ausentes; autoTick/backgroundfalse.34archivos nuevos conmeta válido/sin GUID repetido en ese alcance. Retratos, animaciones específicas, aceptación artística y acabado BG3 pendientes.
'''
p.write_text(s,encoding='utf-8')
p=r/'Docs/AI_STATE.md';s=p.read_text(encoding='utf-8')
s=s.replace('R4 en curso: salida nueva Aethernia_FullPower26_R4. R1/2/3 preservadas; R2/R3FreshWindows PASS.','Build final Aethernia_FullPower26_R4:0errores/2avisosAudioDirector;8procesosWindows PASS; previas conservadas.')
s=s.replace('NativeR3elf_monk falla medición de pose oculta1.596m; R4 fuerza animación/offscreen solo en QA, pendiente caso exacto.','R4:6resumes raciales verifican FBX/Avatar/material/altura/persistencia; cullingQA temporal/restaurado, no6campañas.')
s=s.replace('V26CharacterCheck PASS seis selecciones reales, Walk/Run/llegada, guardar/cargar y previews raciales.','V26CharacterCheck PASS6selecciones/Walk/Run/llegada/save-load/previews;147muestras incluyen escalaIdle/suelo.')
s=s.replace('V26AnimationCheck PASS147muestras:7modelos×7mociones×3tiempos; incluye alturaIdle/suelo, sin explosiones/NaN.','Nativo oculto sin FPS; galería/reportes/entregaSHA en Docs/ENTREGA_FULLPOWER26.md y Logs/VisibleFix26.')
s=s.replace('## Base2.1 conservada\n','')
s+='\nMAIN limpia/parada;0scripts ausentes; autoTick/backgroundfalse. Próximo: revisión humana/arte y retratos raciales.\n'
p.write_text(s,encoding='utf-8')
p=r/'Tools/VisibleFix26/README.md';s=p.read_text(encoding='utf-8')
s=s.replace('AnimationCheck:105 muestras','AnimationCheck:147 muestras').replace('compilación y QA aislada','compilación y QA aislada')
s+='\nCierre: build final R4; Resume QA usa fixtures reales por raza/clase y nunca el slot normal. FixAvatarScale aplicado7; conservar metadatos del importador de destino al copiar mapeoHumanoid. Fallos antiguos se mantienen. Ver delivery-proof.json.\n'
p.write_text(s,encoding='utf-8')
print('Final report/checklist/change log/state updated;8directed tests,8native outcomes, executable SHA; human art approval stays pending')
