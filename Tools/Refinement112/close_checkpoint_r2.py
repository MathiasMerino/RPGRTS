from pathlib import Path
import json,hashlib
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==r
logs=r/'ProyectoRPGRTS/Logs/Refinement112'
def data(name):return json.loads((logs/name).read_text(encoding='utf-8-sig'))
b=data('windows-build-r2.json');n=data('windows-r2-new-process.json');l=data('windows-r2-legacy-process.json');p=data('windows-r2-portable-legacy-process.json');pack=data('release-package-r2.json');fresh=data('fresh-chapter-result.json');third=data('chapter3-result.json');convoy=data('convoy-result.json');ready=data('editor-ready.json');tests=data('nunit-supplies.json');compat=data('legacy-prepare-result.json')
assert b['result']=='Succeeded' and b['errors']==0 and all(x['exitCode']==0 and x['inputsUnchanged'] for x in [n,l,p]);assert fresh['success'] and third['success'] and convoy['success'] and compat['success'];assert tests['summary']['passed']==3 and tests['summary']['failed']==0
qa=json.loads((Path(n['folder'])/'player-v112-result.json').read_text(encoding='utf-8-sig'));assert qa['success'] and all(qa[k]['success'] for k in ['clue','ui','walls']);assert not ready['dirty'] and not ready['playing'] and ready['mainLabel'] and len(ready['scenes'])==7
for case in [l,p]:assert (Path(case['folder'])/'result.txt').read_text(encoding='utf-8-sig').startswith('PASS 193 checks')
manifest=json.loads((r/'LocalBackups/V112-user-saves-20261207-034322/manifest.json').read_text(encoding='utf-8'));assert all(hashlib.sha256(Path(e['source']).read_bytes()).hexdigest()==e['sha256'] for e in manifest)
old=r/'Builds/Aethernia-Alfa-0.4.2-V11.1-Windows-x64.zip'
with old.open('rb') as f:assert hashlib.file_digest(f,'sha256').hexdigest()=='0f019c651e43829c01a1a98bde0e1d3ae2c20b3b70ee6d77473c06a1b54a0be5'
state='''# AI_STATE — Aethernia V11.2 R2 / candidata Windows 0.4.3
2026-12-07. Solo C:/Users/Mathy/Desktop/PROYECTO GAME; Unity: ProyectoRPGRTS.
Sin Git/subagentes; conservar originales, Tripo/Production2, audio y builds anteriores.
Unity6000.5.8f1 URP17.5.0; Editor existente PID51724/7800 batch, no cerrar/duplicar.
MAIN: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
Editor detenido, MAIN seleccionada, sin cambios sucios; autoTick/background false.
Tools > Aethernia > Open Main Scene, MAIN_SCENE y7escenas del perfil Windows verificados.
## Encargo vigente
V11.2 adjunto82571bcb continúa V11.1; no está íntegramente terminado ni aprobado por humanos.
Docs/ENTREGA_V112.md y CAPTURAS_V112.md separan implementación, pruebas y pendientes.
Histórico V11.1: MATRIZ_V111/ENTREGA_V111; no sumar pruebas antiguas como nuevas.
No repetir autores/generadores; AlignDungeonWalls/WallBounds son autorías únicas.
No reinstalar los diagnósticos desde prepare/install_validation.py ni ejecutar checkpoints antiguos.
## Partidas protegidas
Actual original: Viajero Enano Mago4 XP60 PV22; adventure-20261207-030842974-07f4b9.json.
18archivos/selector preservados SHA: LocalBackups/V112-user-saves-20261207-034322/manifest.json.
Input QA inmutable: Logs/Refinement112/blocked-input.json; todas las pruebas usan copias.
ElfoGuerrero4 anterior conservado. No restaurar ni seleccionar copias QA automáticamente.
## Implementado
P0 Ecos: guía apunta al cajón ke02-clue, no al umbral-battle-1 ya completado.
WorldV10 mantiene visibles los puntos de interacción; sellos repetidos orientan al cajón.
Resolver encuentro usa combate nativo y exige compañero vivo cercano; victoria nunca se concede al activar.
Acercarse/guardianes calculan ruta NavMesh y posición con línea de ataque, respetando el presupuesto.
Cuadrícula elige ruta navegable; conserva coste, ocupación, Destrabarse y ataques de oportunidad.
Muros de cripta/fortaleza/santuario alineados; pivotes FBX compensados y2tramos de perímetro por escena.
No se borraron colisiones/NavMesh. CutawayFooting deja base visible al ocultar una pared/columna.
Centro→Preparar expedición muestra coste, grupo, alimentos, requisitos, confirmar y cancelar sin cargo.
Costes/guardado nativos; rechazo de duplicado/falta de alimentos/compañero. Guía apunta al Centro real.
R2 conserva el botón antiguo donde no existe panel contextual; fixture de compatibilidad comprobada.
Inventario oculta acciones ajenas al objeto/equipo; preview270x270, fondo neutro y3luces/apoyo de contacto.
Triángulo camp-kit sustituido por render de la tienda3D existente; icono de caja/cloth usa armadura genérica.
Modelos/materiales originales intactos. Mensaje III explica bolsa llena y abre Inventario sin dar la misión.
## Pruebas actuales
NUnit3/3 suministros. Primer runner bloqueado por escena sucia enbatch: cancelado, copia y reapertura limpia.
Antes de NUnit: detener Play, proteger escenas sucias, MAIN limpia; usar async y límite acotado.
R2 Windows: pista39/UI30/navegación30 y62checks de driver con3clases nuevas que ganan Lv2 real.
R2 regresión Windows193/193; ZIP extraído repite193/193. Son procesos separados, no386pruebas nuevas.
Partida actual: combate/salida/informe+40oro único/save/load y CapítuloIII, sin inyectar hechos ni PV.
Editor continuó esa copia: descanso pagado, mapa, suministros3alimentos, campamento/arco/convoy31checks.
Convoy: victoria real, ayudar+20oro/+4reputación/botín/duplicado/save/load,30checks.
Nueva aventura Guerrero humano:6misiones I,2RPG,3edificios,producción física,2reclutas,RTS y entrada a cripta.
Ruta nueva reutiliza coroutine Chapter01Tests.Route con semilla42; no es NUnitPASS ni teclado humano.
Fallos iniciales de guía/Acercarse y adaptadores retenidos en Logs/Refinement112; no ocultarlos.
## Entrega candidata
Builds/AetherniaAlpha043R2Windows/Aethernia.exe;0.4.3 R2;0errores/2avisos heredados AudioDirector.
ZIP Builds/Aethernia-Alfa-0.4.3-V11.2-R2-Windows-x64.zip; CRC/x64/211archivos extraídos SHA PASS.
SHA7869dd2a23d4b09890fbb8d04115c86b4faf9cccac87b07aff38e1eebb9f380a.
Recibos Logs/Refinement112/{windows-build-r2,windows-r2-*-process,release-package-r2,editor-ready}.json.
0.4.2 ZIP SHA original verificado; R1/otras builds conservadas. Sin Tripo/créditos/compras.
## Pendientes y siguiente tarea
P2: revisar personalmente otras salas de fortaleza/santuario y enriquecer asentamiento/caminos/vegetación.
Catálogo23misiones existentes:18principales/5opcionales; no todas recorridas de nuevo en V11.2.
Continuar copia convoy-current.json desde asalto III; no convertirla en partida del usuario sin solicitud.
Ampliación/profundización de misiones, árboles por clase y monedas separadas siguen pendientes V11.1/V11.2.
Equipo/UI: iconos genéricos restantes, acciones avanzadas de inventario y más pulido visual pendientes.
Revisión humana, teclado físico, FPS y calidad final BG3 no certificados; no declarar fase completa.
'''
assert len(state.splitlines())<=60;(r/'Docs/AI_STATE.md').write_text(state,encoding='utf-8')
base=Path(n['folder']).relative_to(r).as_posix()
report=f'''# V11.2 R2 — entrega candidata 0.4.3
La pista bloqueada queda corregida en la escena principal. V11.2 continúa en desarrollo.

## Cambios comprobados
- Guía/cajón/encuentro de Ecos: combate real, salida, premio único y continuidad al III.
- Acercarse y guardianes rodean obstáculos mediante NavMesh/LOS; coste y casillas conservados.
- Muros/pivotes de3escenas ajustados; pared oculta conserva base visible. Sin borrar física ni NavMesh.
- Centro: preparación con coste/grupo/confirmación/cancelar; botón antiguo conservado.
- Inventario: acciones por tipo, figura ampliada y estudio neutro; triángulo provisional sustituido por tienda real.
- Bolsa llena al recibir mensaje III: aviso y acceso a Inventario; no omite requisitos.

## Evidencia
| Alcance | Resultado real | Límite |
|---|---|---|
| Compilación R2 | 0errores/2avisos AudioDirector heredados | No se reconstruyó audio |
| NUnit suministros | 3/3 | Pruebas de reglas; no validación visual |
| Windows partida actual | pista39, UI30, navegación30; driver62 con3clases nuevas Lv2 | Comandos nativos automatizados |
| Regresión Windows R2 | 193/193 raw y193/193 extraído | Mismo conjunto en dos procesos |
| Compatibilidad botón antiguo | 5comprobaciones | Regla antigua clonada y vista ausente; no todas las escenas antiguas |
| Aventura nueva completa I | Guerrero humano Lv4,6misiones,2RPG,3edificios,producción,2reclutas,RTS,ruinas | Editor, semilla42; coroutine externa, no NUnitPASS |
| Continuación actual III | campamento/arco/convoy; victoria, decisión, botín y reload | Editor; asalto RTS III aún no repetido en esta copia |
| Protección |18originales/selector SHA yZIP0.4.2 SHA intactos | Ninguna copia QA seleccionada para el usuario |
| Paquete |x64,CRC y211archivos SHA; arranque extraído193PASS | Sin certificación humana/FPS |

## Abrir y revisar
Escena: `Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity`; menú Tools > Aethernia > Open Main Scene.
En Play: carga tu partida; vuelve al cajón sellado y pulsa Resolver encuentro. Mover muestra casillas; clic derecho elige destino.
Centro del campamento → Preparar expedición: revisar grupo/coste; cancelar no paga. Casa → Descansar para aliados estabilizados.
Bolsa llena: vende una pieza sin equipar en el campamento o usa una ración si estás herido; vuelve al explorador.
Build: `Builds/AetherniaAlpha043R2Windows/Aethernia.exe`.
ZIP: `Builds/Aethernia-Alfa-0.4.3-V11.2-R2-Windows-x64.zip` ({pack['bytes']}bytes).
SHA256: `{pack['sha256']}`.
Capturas auténticas: [CAPTURAS_V112.md](CAPTURAS_V112.md). Recibos: `ProyectoRPGRTS/Logs/Refinement112`.

## Pendientes
Más acabado de asentamiento/entorno, revisión de otras salas, iconos/acciones avanzadas y profundidad de habilidades/misiones/monedas.
Hay23misiones existentes (18principales/5opcionales); el catálogo no demuestra un recorrido completo nuevo de las23.
Conservar los fallos iniciales: guía antigua,67rondas de Acercarse, bolsa llena y adaptadores. La causa del runner fue un diálogo enbatch por escena sucia.
La revisión humana, teclado físico, rendimiento interactivo y las ampliaciones pendientes de V11.1 siguen abiertos.
'''
(r/'Docs/ENTREGA_V112.md').write_text(report,encoding='utf-8')
captures=f'''# Capturas V11.2 — auténticas
Imágenes de Unity/Windows; no conceptos ni montajes. El diálogo inicial usa copia de la partida actual.

| Vista | Archivo |
|---|---|
| Bloqueo antes de corregir | [Antes](../ProyectoRPGRTS/Logs/Refinement112/blocked-before.png) |
| Resolver encuentro real, Windows R2 | [Pista](../{base}/clue-resolve-action.png) |
| Victoria nativa | [Victoria](../{base}/clue-victory.png) |
| Capítulo III después del informe | [Siguiente objetivo](../{base}/clue-next-chapter.png) |
| Muros/cutaway con base visible | [Límites](../{base}/dungeon-visible-boundaries.png) |
| Casillas accesibles | [Cuadrícula](../{base}/dungeon-tactical-cells.png) |
| Inventario/Enano Mago1920 | [Inventario1080](../{base}/inventory-dwarf-mage-1080.png) |
| Inventario/Enano Mago1366 | [Inventario768](../{base}/inventory-dwarf-mage-768.png) |
| Centro y confirmación1920 | [Suministros1080](../{base}/townhall-preparation-1080.png) |
| Centro y confirmación1366 | [Suministros768](../{base}/townhall-preparation-768.png) |
| Convoy investigado y aceptado, Editor | [Campamento](../ProyectoRPGRTS/Logs/Refinement112/chapter3-convoy-accepted.png) |
| Convoy ganado y decisión guardada, Editor | [Convoy](../ProyectoRPGRTS/Logs/Refinement112/chapter3-convoy-won.png) |

Las capturas Windows de nivel por clase están en la misma carpeta R2: level-warrior/mage/monk.png y variantes1366.
El recorrido nuevo completo I conserva capturas en `{fresh['save'].rsplit('/',1)[0]}` dentro de ProyectoRPGRTS.
Estas imágenes no acreditan teclado humano ni FPS. No se han sustituido los personajes.
'''
(r/'Docs/CAPTURAS_V112.md').write_text(captures,encoding='utf-8')
with (r/'CHECKLIST.md').open('a',encoding='utf-8') as f:f.write('\n\n## V11.2 R2 — 2026-12-07, candidata0.4.3\n- [x] P0 pista y Acercarse: partida real/coste/combate/salida/informe/reload/siguiente capítulo, WindowsR2.\n- [x] Confirmación Centro, inventario y casillas: UI30/Nav30 Windows; NUnit3/3; compatibilidad antigua5checks.\n- [x] Nueva aventura Guerrero:6misiones I conRPG/construcción/producción/reclutas/RTS/save/load/ruinas, Editor.\n- [x] Continuación Enano III:campamento/arco/convoy ydecisión/botín persistentes, Editor.\n- [x] R2Windows193raw/193portable;ZIPx64/CRC/211SHA;18originales yZIP0.4.2 intactos;MAIN limpia preparada.\n- [ ] V11.2 íntegra/revisión humana/FPS, otras salas, mayor acabado/expansión ypendientes V11.1 continúan.\n- Evidencia y límites: Docs/ENTREGA_V112.md, CAPTURAS_V112.md yLogs/Refinement112.\n')
(r/'Docs/REGISTRO_V112.md').write_text('''# Registro V11.2 — 2026-12-07
- Diagnóstico dirigido sobre copia del Enano Mago4 real;18archivos protegidos.
- P0: objetivo antiguo y pista oculta; apertura nativa reparada sin regalar victorias.
- Acercarse/IA: ruta real yLOS. Muros/pivotes/cutaway:3escenas; física/NavMesh conservados.
- Centro: confirmación y validación; inventario/preview/iconos y guía de bolsa llena.
- R2: compatibilidad del botón antiguo cuando no existe vista contextual; fixture aislada.
- Fallos retenidos y corregidos; runner sync se bloqueaba por escena sucia enbatch. NUnit3/3 tras cancelación y copia/reapertura limpia.
- R1 yR2 generadas en carpetas diferentes; R2Windows guardado actual/nuevas3clases y193regresión; ZIP extraído repite193.
- Editor: Guerrero nuevo completa6misiones I; copia actual completa investigación/convoy III, premios ysave/load reales.
- MAIN detenida, limpia yseleccionada; 18originales/selector SHA yZIP0.4.2 SHA intactos.
- Recibo rawR1 resumido desde resultado/log al corregir colisión de nombre portable; todos los resultados retenidos. R2 ya usa nombres separados.
- Sin Git, generaciones Tripo, créditos, compras ni sustitución de modelos/audio.
- No se declara fase íntegra, revisión humana, todas las misiones recorridas ni FPS certificados.
''',encoding='utf-8')
summary={'success':True,'candidate':'0.4.3 V11.2 R2','build':b['output'],'zip':pack['zip'],'sha256':pack['sha256'],'nunit':tests['summary'],'windows':{'clue':qa['clue']['passed'],'ui':qa['ui']['passed'],'navigation':qa['walls']['passed'],'driver':qa['passed'],'rawLegacy':193,'portableLegacy':193},'freshChapterI':fresh,'chapterIII':{'camp':third['passed'],'convoy':convoy['passed']},'protectedOriginals':len(manifest),'old042ZipSHA':'PASS','editor':ready,'phaseComplete':False,'remaining':['visual environment/other rooms','inventory advanced actions/icons','campaign depth/skills/separate currencies','human review/interactive FPS']}
(logs/'delivery-summary-r2.json').write_text(json.dumps(summary,indent=2),encoding='utf-8')
print(json.dumps({'candidate':summary['candidate'],'windows':summary['windows'],'originals':len(manifest),'AI_STATE_lines':len(state.splitlines()),'phaseComplete':False}))
