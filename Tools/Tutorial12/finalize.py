from pathlib import Path
import json,hashlib
r=Path.cwd().resolve();assert str(r).lower()==r'c:\users\mathy\desktop\proyecto game';logs=r/'ProyectoRPGRTS/Logs/Tutorial12'
def read(p):return json.loads(Path(p).read_text(encoding='utf-8-sig'))
b=read(logs/'windows-build-r2.json');raw=read(logs/'windows-r2-process.json');p=read(logs/'release-package.json');portable=read(logs/'windows-portable-legacy-process.json')
w=read(Path(raw['qa'])/'Logs/Tutorial12/windows-result.json')
assert b['result']=='Succeeded' and b['errors']==0 and raw['exitCode']==portable['exitCode']==0 and raw['inputUnchanged'] and portable['inputUnchanged'] and w['success']
assert (Path(portable['qa'])/'result.txt').read_text(encoding='utf-8-sig').startswith('PASS 193 checks')
assert p['zipCRC']==p['extractedFilesSHA']=='PASS' and p['version']=='0.5.0'
rows=read(read(logs/'protected-inputs.json')['manifest']);unchanged=sum(Path(x['source']).exists() and hashlib.sha256(Path(x['source']).read_bytes()).hexdigest()==x['sha256'] for x in rows)
protection={'checked':len(rows),'unchanged':unchanged,'phase':'After R2 Windows and portable regression'};(logs/'protected-result.json').write_text(json.dumps(protection),encoding='utf-8');assert unchanged==len(rows)==18
unit=[read(logs/name) for name in ['nunit-tutorial-final.json','nunit-auto-initial.json','nunit-foundation.json','nunit-evolution.json']];assert sum(x['summary']['passed'] for x in unit)==24 and all(x['summary']['failed']==0 for x in unit)
summary={'version':'0.5.0','revision':'V12 R2','build':b,'nunit':24,'windows':{k:w[k]['passed'] for k in ['entry','chapter','economy']},'portableChecks':193,'protected':protection,'zip':p['zip'],'bytes':p['bytes'],'sha256':p['sha256'],'files':p['files'],'folder':p['extracted'],'limits':'Technical candidate. Human onboarding/audio/FPS review and a new full II-V walkthrough remain pending; prior permanent Ilan death issue retained.'}
(logs/'final-result.json').write_text(json.dumps(summary,indent=2),encoding='utf-8')
state=f'''# AI_STATE — V12 Alfa0.5 R2 candidata técnica
2026-12-10. Solo C:/Users/Mathy/Desktop/PROYECTO GAME; Unity: ProyectoRPGRTS.
Sin Git/subagentes; respaldar reemplazos+.meta fuera deAssets. Conservar Tripo/Production2 yescenas.
Unity6000.5.8f1 URP17.5.0; Editor PID51724/7800 batch existente; no cerrar/duplicar.
MAIN: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
Editor detenido, MAIN abierta ylimpia; compilación0errores/2avisos heredadosAudioDirector.
Tools > Aethernia > Open Main Scene. No repetir autorías/generadores.
## Entrega vigente
Builds/AetherniaAlpha050WindowsR2/Aethernia.exe; versión0.5.0, siete escenas Windows, LZ4HC.
Carpeta para compartir PARA_COMPARTIR/Aethernia_0.5.0_Windows (184archivos).
ZIP PARA_COMPARTIR/Aethernia_Alfa_0.5_El_Despertar_Windows.zip; {p['bytes']}bytes.
SHA {p['sha256']}.
ZIPCRC/x64/184SHA yarranque portátil PASS. No incluye guardados privados.
Builds R0/R1,0.4.4 ysu instalador se conservan; no sobrescribirlos.
## Partidas protegidas
Original activo Enano Mago4: adventure-20261207-030842974-07f4b9.json; ElfoGuerrero4 conservado.
No restaurar/seleccionar QA ni cambiar .last-adventure.18originales/selector SHA final PASS.
Manifiesto LocalBackups/V12-saves-20261210-232716/manifest.json; Logs/Tutorial12/protected-result.json.
QA solamente enLogs/Tutorial12 o raíces explícitas de jugadores de prueba.
## Base conservada
RPG/RTS,12combinaciones raciales/clase Tripo, esqueletos, inventario/equipo, misiones,audio yguardado.
R3:Centro mejorable, requisitosDefensa,suministros confirmados,caminos NavMesh visuales.
Detalles previos Docs/ENTREGA_V112.md. GuardiánIII QA llevó Mago4→6; Ilan murió permanentemente.
La patrullaIV exige compañero vivo: incidencia conservada. No revivir/borrar ni fabricarvictoria.
Checkpoint deesa rama Logs/Refinement112R3/chapter4-ready.json; no repetir gastos anteriores.
## V12 implementado
Fuente adjunto26c61f88; entrega/guía Docs/ENTREGA_V12.md. GuidedIntroduction existente, no duplicado.
30lecciones, omitir/repasar/preferencias; hechos tutorial separados denarrativa/recompensas.
Nuevo jugador conserva inicio tutorial trasI; partidas avanzadas anteriores no reinician lecciones.
UImedieval, franja inferior inventario, WindowOpen/ActivePage reales, retirada/reequipado yremapeoE.
Sendero dorado pool128/96visibles, rutas completas NavMesh/terreno ypuerta apropiada.
D20 real20caras/números legibles, roll/modificador/defensa nativos; rápido/detallado, sin RNG visual.
Efectos Select/Block porcanal existente; audición/mezcla humana pendientes.
R2 registra el dado presentado incluso tras golpeletal; QA espera ActorPlayer, no eldado rival encola.
Producción automática MAIN sinActivar/Pausar: trabajadores,insumos,capacidad,tiempo yentregas reales.
Load MAIN respalda bytes exactos BeforeV12 antes demigrar; consulta de menú no migra archivos.
ch01:cycle/ascenso/IV piden organización productiva sin espera extra; costes/mantenimiento intactos.
Auxiliares antiguas conservan economía manual compatible. ShaderGoldenMotes sin12avisos #line.
## Validación real
NUnit24/24 dirigidas: tutorial4/economía7/fundación6/evolución7; no regresión general nueva.
Editor R2 entrada114 ycasoletal19/Sequence10 PASS; modoExploration ycara19 verificados.
WindowsR2 entrada{w['entry']['passed']}/CapítuloI{w['chapter']['passed']}/economía{w['economy']['passed']} PASS, gráficos activos.
CapítuloI:6misiones,3reclutas pagados, defensaRTS,molino ysave-load; sin recursos/hechos/victoria inyectados.
Economía avanzada:previo/invalid/cancel/colocar,costes,trabajador,entrega física,mantenimiento yreload.
Portátil193 PASS:12combinaciones,Humanoid/materiales/movimiento/RTS/save-load yguardadofinalV.
Son comprobaciones/transiciones/sondeos, noese número de escenarios independientes.
R1Windows falló enespera delrival; fallo retenido ycorregido/reverificado R2. No contarlo comoPASS.
Recibos/PNG auténticos1080/1366x768: Logs/Tutorial12; cierre final-result.json.
## Pendientes y siguiente tarea
Revisión humana deltutorial, legibilidad,audio ycomodidad; FPS yrecorrido nuevoII–V no certificados.
V11.2 conserva expansiones/ambiente/inventario avanzado yrelevoP1 pendientes; no iniciar macrofase nueva.
Sin Tripo/créditos/compras. Escenas/modelos originales conservados. Continuar desde estacandidata.
'''
assert len(state.splitlines())<=60
(r/'Docs/AI_STATE.md').write_text(state,encoding='utf-8')
q=r/'CHECKLIST.md';s=q.read_text(encoding='utf-8-sig');s+=f'\n- [x] V12R2:0errores/2avisos heredados; Editor114+golpeletal19; Windows{w["entry"]["passed"]}/{w["chapter"]["passed"]}/{w["economy"]["passed"]};24NUnit; ZIP940265684bytes/184SHA/CRC; portátil193;18originales intactos.\n- [ ] V12 revisión humana/FPS/nuevo recorridoII–V pendientes. No declarar aprobada por elusuario ni resuelto relevoP1. Docs/ENTREGA_V12.md.\n';q.write_text(s,encoding='utf-8')
q=r/'Docs/REGISTRO_V112.md';s=q.read_text(encoding='utf-8-sig');s+=f'\n## Cierre técnico V12 R2 — 2026-12-10\nD20 presentado trasgolpeletal validado enexploración (19/Sequence10); espera QA distingueActorPlayer delrival. Build0.5R2:0errores/2avisosAudioDirector,shader limpio. Windows{w["entry"]["passed"]}/{w["chapter"]["passed"]}/{w["economy"]["passed"]}; portátil193,ZIPCRC/184SHA y18originales PASS. ZIP {p["sha256"]}. Revisiónhumana yFPS pendientes; R1fallo conservado. Sin Git/Tripo/compras.\n';q.write_text(s,encoding='utf-8')
q=r/'Docs/ENTREGA_V12.md';s=q.read_text(encoding='utf-8-sig').replace('(candidata en validación)','(candidata técnica para revisión humana)').replace('corregidos y reprobados','corregidos y comprobados de nuevo');qa_rel=Path(raw['qa']).relative_to(r/'ProyectoRPGRTS').as_posix()+'/Logs/Tutorial12/'
s+='\n## Distribución verificada\n- Carpeta: `PARA_COMPARTIR/Aethernia_0.5.0_Windows`; ZIP `Aethernia_Alfa_0.5_El_Despertar_Windows.zip`, 940.265.684 bytes.\n- R2: 0 errores y 2 avisos heredados de AudioDirector. Windows '+str(w['entry']['passed'])+'/'+str(w['chapter']['passed'])+'/'+str(w['economy']['passed'])+'; portátil 193 comprobaciones, 24 NUnit dirigidas.\n- CRC y SHA de los 184 archivos extraídos, x64 y 18 partidas/selector originales: PASS.\n- Los fallos previos no se borraron. R2 distingue el dado del rival y acredita la presentación del golpe letal tras volver a exploración.\n- [D20 real a 1366×768](../ProyectoRPGRTS/'+qa_rel+'refined-native-d20-1366.png) · [Cuadrícula](../ProyectoRPGRTS/'+qa_rel+'refined-movement-grid.png).\n- [Producción automática](../ProyectoRPGRTS/'+qa_rel+'automatic-production.png) · [Capítulo I terminado](../ProyectoRPGRTS/'+qa_rel+'chapter-completed.png).\n- Antes: [guía que tapaba inventario](../ProyectoRPGRTS/Logs/Tutorial12/inventory-lesson.png); después: [inventario actual](../ProyectoRPGRTS/'+qa_rel+'refined-inventory-lesson.png).\n- La regresión del portátil comprueba doce combinaciones y la persistencia de un guardado final V; no demuestra un recorrido nuevo completo de II–V.\n'
q.write_text(s,encoding='utf-8')
print(json.dumps({k:v for k,v in summary.items() if k not in ['build','sha256']},ensure_ascii=False))
