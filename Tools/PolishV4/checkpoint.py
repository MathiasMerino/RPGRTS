from pathlib import Path
import json,re
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r
logs=r/'ProyectoRPGRTS/Logs/PolishV4'
names=['market-monk','hud','combat','final','portrait','upper-runtime']
results={n:json.loads((logs/f'{n}-result.json').read_text(encoding='utf8')) for n in names}
total=sum(j['passed'] for j in results.values());assert total==161,total
publication=json.loads((logs/'final-published.json').read_text(encoding='utf8'));assert publication['published'] and publication['bodyPositionsWeightsUVRestored']
manifest={'phase':'Correction and Polish V4','playChecks':{n:j['passed'] for n,j in results.items()},'playChecksTotal':total,'finalPoseSamples':{'candidate':15,'baseline':15,'motions':['Idle','Walk','Run','Attack','Hit']},'nunitUnique':{'passed':3,'failed':0},'compilation':'Unity Editor recompiled successfully; final console checked separately','scene':'Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity','publishedPrefab':'Assets/LocalOnly/Tripo/PolishV4/ElfMonk/ElfMonk_V4_Visual.prefab','credits':0,'remoteCalls':0,'originalsRetained':True,'normalSaveUntouched':True,'humanArtReview':'Pending','fullNarrativeRegression':'Not run','rejectedExperiments':'Vertex standoff and local apron weight transfer reverted to exact original body vertices/weights/UV. Final repair uses masked Attack/Hit arm/head layer. Numerical bounding checks alone did not detect cloth intersection; visual review corrected it.','editorClosure':'One earlier Editor closed, cause unconfirmed; resumed successfully. No unrelated Editor stopped.'}
(logs/'summary.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n',encoding='utf8')
p=r/'Docs/AI_STATE.md';s=p.read_text(encoding='utf8').split('## Racial V3')[0]
s+='''## Racial V3 y estructuras — conservados
9combinaciones elfo/enano/orco×Guerrero/Mago/Monje; humanos y sus prefabs originales intactos.
PBR/Humanoid:Elfo original,Enano1,35m/Orco1,98m;2bases/2rigs/2exportaciones remotas previas SUCCESS.
Tanda previa autorizada≈120orientativos; saldo/cargo real no consultables. V4 no usó Tripo.
RacialV3 anterior:36poses/166checks personajes;124checks construcción/15NUnit, alcances dirigidos.
6roles:townhall,barracks,farm,workshop(aserradero),smithy,warehouse; vivienda/empalizada conservadas.
3tiers visuales Ayuntamiento/Cuartel con BuildingRecord1–2 y Kingdom.Level3 existentes; guardado sin nuevo schema.
Biblioteca ProductionFastRacialV3; forja/producción/reclutamiento existentes. No repetir autorías.
## Corrección y pulido V4 — 27/11
MAIN modificada solo en Elia/mercado; producción original y demás escenas conservadas.
Elia(4.2,0.01,-10.65), rutas normal/libre hasta(4.2,0,-11.9); visible al lado del puesto, mira al jugador.
Nuevo mostrador sólido3.25×1.3×1.6m y NavMeshObstacle carving; antiguo collider era insuficiente.
InteractionPoint.PreferredInteraction delega mostrador→Elia; conversación conserva Examinar el puesto.
HUD esquina derecha:Construir108,Reino62,Descanso16; anclajes coherentes, accesos según territorio/desbloqueo.
Nombre muestra raza/clase/nivel; LegacySdfPresenter respeta autoajuste; formaciones con estado seleccionado.
Elfo Monje V4:LocalOnly/Tripo/PolishV4/ElfMonk; cabeza/orejas y tela ámbar; UV/PBR originales.
Cuerpo/posiciones/pesos originales RESTAURADOS. No repetir FixCloth/TransferApron: experimentos rechazados.
Ataque/Hit heredados torcían faldón; perfil/controller derivados con máscara brazos/cabeza preserva pelvis/piernas.
Locomoción original intacta;5mociones×3muestras candidato y15baseline. Sin remesh destructivo.
Catálogo principal publica solo nuevo Monje tras QA; originalRacialV3 retenido. Retrato real Unity, fallback humano intacto.
V4:161checks Play (35mercado/Monje+69HUD+22RPG/RTS+18arranque/save+3retratos+14máscara),3NUnit.
1280×720/1366×768/1920×1080: límites/textos/clic sin bloqueo en Construir/Reino/Descanso; capturas reales.
RPG:ataque aceptado puede fallar por tirada; RTS:despliegue/Compacta/Línea y acciones, no campaña completa.
Elia probada después de reabrir escena yContinue; comercio/carreta/2edificios ysave en slotsQA privados.
Evidencias Logs/PolishV4; herramientas Tools/PolishV4; galería Docs/POLISH_V4_REVIEW.html.
Skills:character-pipeline,unity-validator,uGUI,CLI/Pipeline; guías scripts/build-and-compilation/AboutObstacles.
Pendiente:aprobación artística humana, animaciones avanzadas y recorrido completo; no declarar regresión global.
Sin Git,build nueva,descargas ni generaciones. Dejar MAIN limpia/EditMode,autoTick/backgroundfalse.
'''
p.write_text(s,encoding='utf8')
assert len(s.splitlines())<=65,len(s.splitlines())
section='''
## CORRECCIÓN Y PULIDO V4 — 2026-11-27
| ID | Estado | Aceptación, archivos y pruebas |
|---|---|---|
|V4-01|Completado y verificado técnico|Elia fuera del puesto, rutas normal/libre persistentes, colisión y carving ampliados; MAIN/InteractionPoint/PlayerCommands/WorldExploration. Comercio, opción Examinar, mirada, arranque y Continue dirigidos PASS; captura final.|
|V4-02|Completado y verificado técnico|Construir/Reino/Descanso sin solapamiento: anclajes108/62/16. DemoSettlementPanel/KingdomPanel/MedievalHudView/LegacySdfPresenter;69checks HUD,3resoluciones yclic real por eventos/raycast.|
|V4-03|Completado y verificado técnico|CampaignFormationView:jerarquía/cuenta/selección de Compacta yLínea. RPG/RTS originales conservados;22checks combate/despliegue/acciones/capturas3res. No patrulla completa.|
|V4-04|Completado y verificado localizado|Carreta sólida/carving y rechazo de entrada conservados;NPC próximos fuera del mostrador. No otros props modificados sin defecto comprobado.|
|V4-05|Completado y verificado básico|Monje V4 local, original conservado; cabeza/orejas/PBR y retrato. Cuerpo/pesos originales restaurados; ataque/Hit en capa brazos/cabeza evita torsión heredada.15poses nuevas/15baseline,14checks máscara real, publicación ysave comprobados.|
|V4-06|Completado y verificado dirigido|161checks Play,3NUnit únicas, compilación Unity sin errores; Logs/PolishV4/summary.json. No regresión completa.|
|V4-HUM|Pendiente|Aprobación artística por usuario, recorrido narrativo completo y animaciones avanzadas. Galería POLISH_V4_REVIEW.html.|
'''
p=r/'CHECKLIST.md';p.write_text(p.read_text(encoding='utf8')+section,encoding='utf8')
p=r/'REGISTRO_CAMBIOS.md'
with p.open('a',encoding='utf8') as f:f.write('''
### Corrección y pulido V4 — integración local
- Elia patrullaba sobre el mercado nuevo; antiguo collider cubría solo mostrador pequeño. MAIN guarda nueva posición lateral/rutas, mostrador sólido y carving. Interacción preferida del puesto apunta a Elia; se conserva Examinar mediante diálogo.
- Reino utilizaba coordenadas absolutas sobre Construir. Anclajes de esquina separan Construir/Reino/Descanso y mantienen accesibilidad según desbloqueo/territorio. Cabecera con raza y autoajuste TMP; estados de formación más claros.
- Monje V4 deriva de recursos existentes: cabeza/orejas más legibles, tela ámbar, PBR/UV/rig preservados; retrato real Unity opcional en catálogo. Originales y otras8variantes conservados.
- Revisión visual detectó intersección de faldón heredada durante ataque. Dos ensayos locales de vértices/pesos fueron rechazados y restaurados exactamente. Solución final: perfil/controller derivado y máscara de brazos/cabeza para Attack/Hit; locomoción/pelvis/piernas originales. Se volvió a probar antes de republicar.
- 161comprobaciones Play dirigidas,15poses candidato+15baseline y3NUnit únicas PASS. UI3resoluciones, RPG/RTS, construcción2edificios, comercio, carro, guardado/Continue y nueva apertura. No campaña completa ni aprobación artística humana.
- Scripts:InteractionPoint,PlayerCommands,WorldExploration,DemoSettlementPanel,KingdomPanel,MedievalHudView,CampaignFormationView,LegacySdfPresenter,CharacterVisualCatalog. MAIN yClassVisualsClean; nuevos recursos LocalOnly/Tripo/PolishV4/ElfMonk.
- Backups.meta locales; cierre previo del Editor sin causa confirmada, reabierto correctamente. Sin Git/build/Tripo;0generaciones/0créditos nuevos. Evidencias auténticas Logs/PolishV4; galería Docs/POLISH_V4_REVIEW.html.
''')
def fig(path,label):
 return f'<figure><a href="../ProyectoRPGRTS/{path}"><img loading="lazy" src="../ProyectoRPGRTS/{path}" alt="{label}"></a><figcaption>{label}</figcaption></figure>'
body='<h1>Aethernia · corrección y pulido V4</h1><p>Integración local comprobada. 161checks Play dirigidos,15poses del candidato y15de comparación,3NUnit únicas. Son alcances distintos; no equivalen a una regresión completa ni a aprobación artística humana. Todas las imágenes proceden de Unity.</p>'
body+='<h2>Elia y mercado</h2><div class="grid">'+fig('Logs/PolishV4/elia-before.png','Antes: patrulla dentro del puesto y prompt del mostrador')+fig('Logs/PolishV4/elia-final-after.png','Después: Elia visible a la derecha del puesto, E para comerciar')+'</div><p>Posición y las dos rutas guardadas en MAIN; mostrador físico/carving acorde a la malla. Validado tras reabrir escena,guardar yContinuar. Comercio y opción Examinar conservados.</p>'
body+='<h2>Elfo Monje</h2><div class="grid">'+fig('Logs/PolishV4/ELF_monk-Idle.png','Original retenido · iluminación de comparación')+fig('Logs/PolishV4/ElfMonk_V4-Idle.png','V4 · cabeza, orejas y ropa ámbar')+fig('Logs/PolishV4/ELF_monk-Attack.png','Ataque heredado: intersección de faldón')+fig('Logs/PolishV4/ElfMonk_V4-Attack.png','V4 final: ataque con máscara de brazos/cabeza')+fig('Logs/PolishV4/ElfMonk_V4-Run.png','V4 · carrera con locomoción original')+fig('Logs/PolishV4/ElfMonk_V4-Hit.png','V4 · reacción al daño')+'</div><p>Edición local en Unity; ninguna generación remota. UV,topología,pesos y posiciones del cuerpo originales restaurados; sin remesh innecesario. El ataque completo heredado torcía el faldón: la capa de brazos/cabeza evita modificar pelvis/piernas. Las pruebas de desplazamiento de vértices y transferencia parcial de pesos fueron rechazadas, no son la versión publicada. Perfil/controller derivados preservan las otras clases y clips originales. Movimiento,daño,ataque real ysave/load comprobados; animaciones especiales y aprobación estética humana pendientes.</p>'
body+='<h2>HUD y botones</h2><div class="grid">'
for size in ['1280x720','1366x768','1920x1080']:body+=fig('Logs/PolishV4/hud-'+size+'.png','Construir/Reino/Descanso · '+size)
body+='</div><p>Límites completos,textos sin desborde,raycast y clic de eventos comprobados para tres botones en tres resoluciones. B/K se ofrecen en territorio propio tras desbloqueo de campaña. El descanso conserva sus requisitos. Cabecera muestra raza/clase/nivel y retrato racial del modelo.</p><div class="grid">'+fig('Logs/PolishV4/portrait-hud-1280x720.png','Retrato élfico auténtico en el HUD')+fig('Logs/PolishV4/construction-1366x768.png','Panel de construcción operativo')+fig('Logs/PolishV4/kingdom-1366x768.png','Administración del reino')+'</div>'
body+='<h2>RPG y RTS</h2><div class="grid">'+fig('Logs/PolishV4/rpg-1280x720.png','Ataque de Monje aceptado; puede fallar la tirada')+fig('Logs/PolishV4/rts-1280x720.png','RTS · despliegue, acciones y formaciones')+'</div><p>Escenarios controlados con slots y requisitos privados de QA. No se ha repetido todo el recorrido narrativo ni garantizado el balance o todas las animaciones posibles. La carreta conserva su colisión y rechazo de entrada; no se reorganizó la aldea.</p>'
body+='<h2>Revisar en Unity</h2><p><code>Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity</code><br>Tools → Aethernia → Open Chapter I Gameplay → Play → Nueva partida → Elfo / Monje. WASD,Shift,E;I inventario,B construir,K reino. Elia está en el lateral derecho del mercado, posición(4.2,0.01,-10.65),antes del mojón. Construcción/Reino requieren territorio propio y avance del CapítuloI.</p><p>Original: <code>RacialV3/ElfClasses/ELF_monk_Visual.prefab</code>. Nuevo: <code>LocalOnly/Tripo/PolishV4/ElfMonk/ElfMonk_V4_Visual.prefab</code>. PBR originales; nuevo retrato renderizado en Unity.0Tripo/0créditos nuevos, sin Git/build. Evidencias y límites:<code>Logs/PolishV4/summary.json</code>.</p>'
page='<!doctype html><html lang="es"><meta charset="utf-8"><title>Aethernia V4 · revisión</title><style>body{margin:2rem;background:#151713;color:#e6dfcf;font:16px system-ui;max-width:1440px}h1,h2{color:#dfbd7a}.grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(340px,1fr));gap:1rem}figure{margin:0;background:#252820;padding:.5rem}img{width:100%;height:auto}figcaption{padding:.5rem}a{color:#eacb8a}code{overflow-wrap:anywhere}</style>'+body+'</html>'
(r/'Docs/POLISH_V4_REVIEW.html').write_text(page,encoding='utf8')
for path in re.findall(r'(?:src|href)="([^"]+)"',page):assert (r/'Docs'/path).is_file(),path
print(json.dumps({'stateLines':len(s.splitlines()),'playChecks':total,'newPoses':15,'baselinePoses':15,'nunitUnique':3,'gallery':'Docs/POLISH_V4_REVIEW.html'},ensure_ascii=False))
