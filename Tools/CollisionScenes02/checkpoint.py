from pathlib import Path
import json,hashlib,csv
p=Path('ProyectoRPGRTS/Logs/CollisionScenes02')
read=lambda name:json.loads((p/name).read_text(encoding='utf-8-sig'))
inv=read('inventory.json')['rows']; edits=read('scene-edits.json')['results']; changes={x['path']:len(x['edits']) for x in edits}; tested={x['path']:x['success'] for x in read('standalone-result.json')['results']}; regions=read('region-edits.json')['results']; regions={x['path']:x for x in regions}
with (p/'scene-review.csv').open('w',newline='',encoding='utf-8-sig') as f:
 w=csv.writer(f);w.writerow(['scene','category','obsoleteCollisionsCorrected','newRegionNavigation','standaloneNativeMovement'])
 for r in inv:w.writerow([r['path'],r['category'],changes.get(r['path'],0),r['path'] in regions,tested.get(r['path'],'not standalone; see category/world-result')])
issues=[{'id':'QA-WORLD-API','status':'corrected adapter','detail':'TryPlanMove is internal; QA uses public Agent.CalculatePath and actual TryMoveTo.'},{'id':'QA-WORLD-HEIGHT','status':'corrected adapter','detail':'Interaction marker Y=0.5 exceeded QA sample radius; candidate is projected to current floor before sampling.'},{'id':'QA-WORLD-FORT-WALL','status':'corrected assertion','detail':'Fortress has a real visible wall at the old corridor; retained collision and validated a path around it. Sanctuary remains open.'},{'id':'QA-STANDALONE-R1','status':'corrected adapter; receipt retained','detail':'18 historical scenes have no SettlementTravel module. Added null guard, retried only those18; standalone-r1.json retained; final23/23 pass.'}]
(p/'qa-issues.json').write_text(json.dumps(issues,indent=2),encoding='utf-8')
report='''# Colisiones en todas las escenas — 2026-12-12
Se revisaron los 40 assets de escena; inventario y matriz por escena en `ProyectoRPGRTS/Logs/CollisionScenes02/scene-review.csv`.
## Cambios reales
- 175 colisiones/marcadores heredados corregidos en 22 escenas con DemoFlow, con NavMesh propio por escena; MAIN conserva la corrección anterior.
- Cripta, Fortaleza y Santuario reciben navegación propia y colisiones estáticas sobre la geometría visible. Los datos compartidos anteriores no se sobrescriben.
- WorldRegionScene activa únicamente la navegación del área visible y la libera al ocultarse/destruirse.
- WorldV10 desactiva reversiblemente los sólidos y la navegación de la cripta antigua cuando la nueva área los sustituye; conserva el suelo y las interacciones, y vuelve a vincular los agentes.
- Reproducción antes: en Santuario, muro inexistente frenaba al héroe en x73.38 al intentar llegar a x75. Después: recorre ese paso y llega. Los muros reales de Fortaleza/Cripta se conservan y se rodean.
- Dos scripts de runtime, 25 escenas y 25 assets nuevos de navegación. Cero cambios de GUID/meta existentes, modelos, texturas o mecánicas de progresión.
## Pruebas ejecutadas
- 23/23 escenas con flujo de juego: carga real y dos recorridos nativos por escena (46 llegadas).
- Áreas finales:129 comprobaciones/21 recorridos; acceso a sellos, registro e inscripciones, cambio repetido de área y regreso a aldea.
- MAIN:117 comprobaciones/32 recorridos de cuatro razas en aldea, bosque, campamento y cripta.
- Core55: teclado/ratón, pausa, diálogos, guardado/carga y movimiento táctico RPG; RTS: héroe y dos reclutas reciben orden y llegan.
- Total99 recorridos; son ensayos de movimiento, no campañas completas ni pruebas de cada polígono.
- Compilación final:0 errores/2 avisos AudioDirector heredados. NUnit1/1 existente con WASD contra muro físico y continuación al retirarlo.
- 21 partidas protegidas por SHA; respaldos fuera de Assets: LocalBackups/20261212T202420Z-manual-231386 y manifiesto protegido en Logs/CollisionScenes02.
## Alcance conservado
Recuperaciones, escenas técnicas deliberadas, dos prototipos sin DemoFlow, preview HD2D y escenas privadas de revisión fueron inspeccionados estructuralmente y conservados. No se presentan como probados en Play ni se eliminan sus obstáculos de prueba. Las cinco áreas aditivas y la escena de territorio se prueban desde MAIN.
Los ensayos fallidos de adaptadores se registran en qa-issues.json y standalone-r1.json; no se cuentan como aprobados.
MAIN: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity. Revisión humana pendiente.
Sin Git, paquetes, Tripo, compras ni build nueva: el ejecutable R4 anterior no incluye estas correcciones.
Herramientas: Tools/CollisionScenes02. No repetir SceneAuthor/RegionAuthor: son autoría puntual, no arranque.
'''
Path('Docs/COLISIONES_TODAS_ESCENAS_02.md').write_text(report,encoding='utf-8')
state='''# AI_STATE — Colisiones02 / base Alfa0.5.2R4
2026-12-12. Solo C:/Users/Mathy/Desktop/PROYECTO GAME; Unity: ProyectoRPGRTS.
Sin Git/subagentes/paquetes/Tripo; respaldos puntuales+.meta fuera deAssets; no repetir autorías.
Unity6000.5.8f1 URP17.5.0. GUI PID17784/7800; no cerrar/duplicar sobre esta copia.
MAIN: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
Abrir: Tools > Aethernia > Open Main Scene y Play. MAIN_SCENE; siete entradas Windows.
## Entrega Windows anterior
Builds/AetherniaAlpha052WindowsR4/Aethernia.exe; versión0.5.2 x64/LZ4HC.
PARA_COMPARTIR/Aethernia_0.5.2_R4_Windows:184archivos. Compartir carpeta completa.
ZIP PARA_COMPARTIR/Aethernia_Alfa_0.5.2_R4_Capitulo_Guiado_Windows.zip;940320685bytes.
SHA601c40f7ae51afb30aaf947201af3d4098f87d34fb209f5289b3c750371c537f.
CRC/x64/184SHA/arranque portátil comprobados entonces; sin guardados privados.
Versiones anteriores conservadas. R4 NO incluye Colisiones01/02; no se ha pedido una nueva build.
## Partidas protegidas
Activo original EnanoMago4:adventure-20261207-030842974-07f4b9.json; ElfoGuerrero4 conservado.
21archivos/selector SHA intactos. No restaurar ni seleccionar QA como aventura personal.
Manifiesto actual: ProyectoRPGRTS/Logs/CollisionScenes02/protected-inputs.json.
Backup de33objetivos/63archivos: LocalBackups/20261212T202420Z-manual-231386.
QA enLogs/CollisionScenes02 ydirectorios explícitos; respaldos V122 yColisiones01 conservados.
## V12.2 funcional conservado
Centro→Granja→Taller→Vivienda si falta población→Mina→Cuartel→Tarek→2soldados→RTS→molino.
Campamentos completados conservan requisitos, narrativa, cargas, costes/recompensas nativos.
Guía contextual, flecha/sendero persistentes, producción automática ycontratos finitos.
Compañeros: panel real, Ilan activo ypreparación; confirmar cobra2alimentos una vez.
ESC central conretención, ranuras nuevas, sobrescritura conrespaldo ycarga comocopia.
Convoy: dos cartas yconsecuencias persistentes; cuadrícula1m libre/ocupada/fuera dealcance.
V12.1: ración solo herido/stock, movimiento real, D20pausado bajomodales; armas no validadas ocultas.
## Colisiones01/02 implementadas
DemoHeroMotor compartido: deslizamiento con3barridos, cápsula delagente ypendientes transitables.
MAIN conserva13correcciones anteriores yChapter01CollisionSmooth.asset; datos compartidos originales intactos.
Colisiones02 revisó40escenas;175colisiones/marcadores corregidos en22escenas conDemoFlow.
Cripta/Fortaleza/Santuario: geometría sólida ynavegación propias enCollisionScenes02/Navigation.
WorldRegionScene activa/libera NavMesh porárea; WorldV10 sustituye reversiblemente sólidos/navE14 yrevincula agentes.
Se mantienen interacciones, suelos ymuros reales. Sin regenerar modelos ni cambiar reglas RPG/RTS.
25escenas modificadas; metas/GUID existentes intactos. Recuperaciones/privados/prototipos técnicos conservados.
## Validación Colisiones02
23/23escenas conflujo: carga y46llegadas nativas. Áreas finales:129checks/21recorridos ycambios repetidos.
MAIN117checks/32rutas4razas en4áreas; total99recorridos. No cada polígono ni campaña completa.
Core55 coninput real/guardado/RPG; formaciónRTS3aliados conorden/llegada; NUnit1/1 WASDcontra muro PASS.
Compila0errores/2avisos AudioDirector heredados. Ensayos deQA corregidos conservados enqa-issues ystandalone-r1.
Recibos: Logs/CollisionScenes02; herramientas homónimas enTools. No repetir SceneAuthor/RegionAuthor.
Informe/matriz: Docs/COLISIONES_TODAS_ESCENAS_02.md yLogs/CollisionScenes02/scene-review.csv.
## Evidencia previa y pendientes
R4 anterior: NUnit25, Windows55/274/47/49/34+48rutas; portátil205. Docs/ENTREGA_V122.md.
12PNG originales: Docs/Validacion/V122R4/Capturas; conservar sualcance, no presentarlos como Colisiones02.
Revisión humana defluidez, legibilidad/audio/FPS ycampaña nuevaII–V pendiente.
P1histórica abierta: murióIlan enQA Mago4→6; patrullaIV exige compañero vivo. No revivir.
Checkpoint: Logs/Refinement112R3/chapter4-ready.json. Conservaroriginales/no repetir gastos.
Siguiente: probar MAIN actual enUnity; arreglos están locales, ejecutableR4 sigue anterior. Sin macrofase nueva.
'''
assert len(state.splitlines())<=60
Path('Docs/AI_STATE.md').write_text(state,encoding='utf-8')
f=Path('CHECKLIST.md');s=f.read_text(encoding='utf-8-sig');s+='\n- [x] COLISIONES02 (2026-12-12):40escenas revisadas,175correcciones en22 yNavMesh propio de3áreas finales;23/23 escenas con flujo,99rutas,129+117+55checks,RTS3aliados,NUnit1 PASS.25escenas/GUIDintactos;21partidasSHA. Docs/COLISIONES_TODAS_ESCENAS_02.md.\n- [ ] COLISIONES02: revisión humana de todo el terreno; no cada polígono ni campaña completa; sin build nueva.\n';f.write_text(s,encoding='utf-8')
f=Path('Docs/REGISTRO_V112.md');s=f.read_text(encoding='utf-8-sig');s+='\n## COLISIONES02 — 2026-12-12\nExtendida la revisión a40escenas;175sólidos/marcadores antiguos corregidos en22escenas con DemoFlow. Cripta/Fortaleza/Santuario reciben NavMesh yMeshColliders sobre geometría visible. WorldRegionScene administra suNavData; WorldV10 suspende/restituye sólidos yNavE14 al sustituirlos yrevincula agentes. Reproducido yresuelto el muro invisible deSantuario; muro realFortaleza conservado.25escenas modificadas,0metas/GUID existentes cambiados; técnicos/recuperaciones/privados originales intactos.\n23/23escenas conflujo y46llegadas; mundo129/21,MAIN117/32,Core55,RTS3aliados,NUnit1 PASS (99trayectos, no campañas completas). Compilación0errores/2avisos antiguos;21partidasSHA intactas. Backup20261212T202420Z-manual-231386. Fallos de adaptadores retenidos enstandalone-r1/qa-issues. SinGit/Tripo/paquetes/build nueva. Docs/COLISIONES_TODAS_ESCENAS_02.md; Logs/CollisionScenes02.\n';f.write_text(s,encoding='utf-8')
print('State',len(state.splitlines()),'lines; scoped report, matrix and history written')
