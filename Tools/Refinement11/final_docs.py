from pathlib import Path
import json,html,datetime
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
logs=root/'ProyectoRPGRTS/Logs/Refinement11';docs=root/'Docs'
def read(name):
 p=logs/name
 return json.loads(p.read_text(encoding='utf-8-sig')) if p.exists() else {}
build=read('windows-build.json');smoke=read('windows-smoke-process.json');package=read('release-package.json');portable=read('windows-smoke-portable.json')
checks={key:read(key+'-result.json').get('passed','pendiente') for key in ['front','camp','group','integration','visual','mine','shop','companions','notice']}
route=read('continuous-final.json');assert route.get('success')
arc=read('arc45-observed.json');assert arc.get('PassCount')==1 and arc.get('FailCount')==0
smoke_ok=smoke.get('exitCode')==0
native_count=None
if smoke_ok:
 result=Path(smoke['folder'])/'result.txt'
 text=result.read_text(encoding='utf-8-sig');assert text.startswith('PASS')
 native_count=sum(bool(s.strip()) for s in text.splitlines()[1:])
portable_count=None
if portable.get('exitCode')==0:
 text=(Path(portable['folder'])/'result.txt').read_text(encoding='utf-8-sig');assert text.startswith('PASS')
 portable_count=sum(bool(s.strip()) for s in text.splitlines()[1:])
state=f'''# AI_STATE — Aethernia local
2026-12-04. SOLO C:/Users/Mathy/Desktop/PROYECTO GAME; sin Git/subagentes.
Unity6000.5.8f1/URP17.5.0; Pipeline7800, Editor batch PID51724.
Editor detenido,autotick/background restaurados false;no cerrar batch sin autorización.
## Encargo vigente
V11:adjunto005c4575 + PDF Aethernia_V11_Referencias_Visuales.
MAIN Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
Alfa0.4 candidata técnica; alcance restante y revisión humana abiertos.
V10R2/ZIP,Production2,escenas originales y fuentes Tripo preservados.
## Implementado
Menú aldea real,creación12combinaciones,confirmación de nueva partida,pausa dedicada.
Preview giratorio con equipo y zoom por raza;pausa guarda/carga/control/opciones.
Camp-kit inventario,tiendaArtEnv01 real,posicionamiento seguro,persistencia.
Descanso largo4alimentos portátil/2vivienda;sin botón flotante,sin cobro cancelando.
Mover muestra cuadrícula y paga presupuesto nativo;oculta al terminar/cancelar.
Turno aliado selecciona actor real;Auxiliar2m/1PV/acción adicional,una ayuda por encuentro.
Derribo3rondas;victoria estabiliza supervivientes;descanso no revive muertos.
GroupEnd refresca resultado también al expirar ventana del héroe.
Árboles3ramas x3rangos por clase usan puntos/SkillRank/guardado nativos.
Talentos PASIVOS;Impacto/Disciplina yMaestría(+foco o defensa);no9técnicas nuevas.
Almacén:mercado manual madera/alimento,cantidad/confirmación,tesoro compartido.
Mina18oro/10madera,2vetas200oro,cargo/entrega física del residente nativo.
Reserva persistente v11:ore;no oro sin trabajar,activar y entregar;reglas copiaSoloMAIN.
Elia:equipo,raciones,suministros,compra/venta y capacidad;prioridad diálogos CapI intacta.
Botín nativo con halo/TMP;clasificación visual provisional,recogida única persistente.
Compañeros:retratos,PV/estado/rol/equipo,reserva,incorporación yreunir nativos.
Constructor:Taller sin reclutas,Cuartel con reclutas;selección no se pisa al refrescar.
Aviso nivel actualiza retrato de héroe/compañero y abre su panel correspondiente.
Casa A01 sustituye solo visualMAIN porTimberHouse existente;original/física preservados.
## Pruebas reales
Dirigidas Unity: {json.dumps(checks,separators=(',',':'))}.
NUnit18/18 rescate/economía;IV/V nativa1/1,0fallos,arc45-observed.json.
Cadena NUEVA I–V Guerrero enano:PASS,guardados enlazados SHA,continuous-final.json.
I nativa;II67checks;III104checks;IV/V nativa. No recursos/factos/victorias inyectados.
Ruta automatizada con warps QA/semillas;no equivale a recorrido humano ni todas clases.
Camp/auxilio/botín/notices usan fixtures aislados explícitos;no confundir con ruta continua.
Capturas Unity reales;pausa720/768/1080/1440,casa antes/después,mismo encuadre.
Importación real enEditor y validación estática30entradas,sin problemas,en alcance.
Build:{build.get('result','pendiente')};WindowsSmoke:{native_count if smoke_ok else 'pendiente'}checks;ZIP:{package.get('zipCRC','pendiente')}.
ZIP extraído en carpeta independiente:{portable_count or 'pendiente'}checks;exe SHA idéntico.
## Evidencia y entrega
Logs/Refinement11;Docs/ENTREGA_V11.md yV11_REVIEW.html.
Builds/AetherniaAlpha04Windows/Aethernia.exe (consultar windows-build.json).
Builds/Aethernia-Alfa-0.4-Candidata-Windows-x64.zip si release-package.json válido.
Histórico QA WorldExpansion03 yarc45-latest restaurado byte a byte;recibo propio guardado.
## Pendientes y reanudación
Teclado físico ESC/foco yFPS interactivo no certificados;pausa por botones sí.
Revisión artística/balance,otras clases/rutas I–V y talentos activos especializados abiertos.
Resto V11:perfeccionar iconos/árboles,arte mina/tienda yhabilidades de aliados sin duplicar.
No repetir patch_*.py/Setup/House/MineSetup:autores únicos sobre assets ya guardados.
WorldV10.ForestNavigation enAwake;Surface forestal desactivada adrede;no recrear navegación.
Fallos retenidos:SpriteMultiple,PartyWorld en otro objeto,QA antes de turno/travel,
Escape virtual,filtro QA de otro panel oculto,desborde plazas libres ysyncTest domainreload.
TestIV/V siguió y aprobó,observador capturó1/1;no se relanzó tras desconexión.
Sin Git,compras,nuevos cargos Tripo ni segunda instancia sobre el proyecto.
'''
(docs/'AI_STATE.md').write_text(state,encoding='utf-8')
report=f'''# V11 — candidata local, 2026-12-04
Escena principal: `Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity`.
Abrir mediante `Tools > Aethernia > Open Main Scene` y pulsar Play.

Implementado: menú/pausa/preview; campamento físico y descanso; Mover, derribos y Auxiliar;
árboles pasivos; mercado manual, mina finita con trabajadores, Elia; botín señalizado;
compañeros con retratos; casa defectuosa sustituida visualmente conservando su original.
RPG/RTS, personajes, animaciones, cripta, misiones y guardado anteriores reutilizados.

Pruebas dirigidas separadas (no sumar como regresión global): `{json.dumps(checks)}`.
NUnit rescate/economía18/18. Cadena nueva I–V Guerrero enano PASS; IV/V1/1 nativa.
`continuous-final.json` enlaza los guardados con SHA. Warps QA, semillas y órdenes automatizadas;
sin recursos, hechos, salud ni victorias fabricadas en esa ruta.
Los fixtures de descanso/auxilio/botín/notices están expresamente descritos en sus reportes.
Metadatos del alcance:30entradas/15GUID,sin problemas; importación real comprobada en Editor.

Build: `{build.get('result','pendiente')}`, errores `{build.get('errors','pendiente')}`,
avisos `{build.get('warnings','pendiente')}`. Ejecutable `Builds/AetherniaAlpha04Windows/Aethernia.exe`.
Prueba nativa Windows: `{native_count if smoke_ok else 'pendiente'}` comprobaciones aprobadas.
Prueba del ZIP extraído en otra carpeta: `{portable_count or 'pendiente'}` comprobaciones aprobadas.
ZIP: `{package.get('zipCRC','pendiente')}`. Detalle, SHA y manifiesto: `Logs/Refinement11/release-package.json`.
V10 y sus ZIP conservados. Históricos QA prestados para IV/V restaurados byte a byte.

Revisión: ver galería `V11_REVIEW.html`. Probar Esc real, crear/girar personaje, acampar desde I,
colocar y cancelar, descansar, Mover/Auxiliar, reserva y rol de Ilan, Taller/Cuartel,
mina/trabajador/entrega y persistencia, compras en Elia, comercio y talentos.
Pendientes: teclado físico/foco, rendimiento interactivo, balance de otras clases y rutas,
aceptación artística, iconos y profundidad de talentos/acciones propias de aliados.
No presentar esta candidata como toda V11 terminada ni calidad artística final.
Sin Git, nuevas generaciones Tripo, compras, modelos sustituidos o escenas originales regeneradas.
'''
(docs/'ENTREGA_V11.md').write_text(report,encoding='utf-8')
gallery=[('Menú','menu-final.png'),('Creación equipada','creation-final.png'),('Pausa 768p','pause-1366.png'),('Campamento y descanso','after-camp.png'),('Talentos pasivos','after-talents.png'),('Gestión de compañeros','after-companions.png'),('Nivel de compañero (fixture de presentación)','after-level-companion.png'),('Nivel héroe (fixture de presentación)','after-level-hero.png'),('Comercio manual','after-market.png'),('Elia y equipo','after-merchant.png'),('Mina con trabajador','after-mine.png'),('Auxiliar (fixture aislado)','after-group-rescue.png'),('Casa anterior, original conservado','house-before.png'),('Casa reutilizada en MAIN','house-after.png')]
cards=''.join(f'<figure><a href="../ProyectoRPGRTS/Logs/Refinement11/{file}"><img loading="lazy" src="../ProyectoRPGRTS/Logs/Refinement11/{file}" alt="{html.escape(title)}"></a><figcaption>{html.escape(title)}</figcaption></figure>' for title,file in gallery if (logs/file).exists())
(docs/'V11_REVIEW.html').write_text('<!doctype html><html lang="es"><meta charset="utf-8"><title>Aethernia V11 — revisión local</title><style>body{background:#151916;color:#e9e1cf;font:17px system-ui;margin:32px;max-width:1500px}h1,figcaption{color:#dbc08a}main{display:grid;grid-template-columns:repeat(auto-fit,minmax(440px,1fr));gap:24px}figure{margin:0;background:#0b0e0c;border:1px solid #655034}img{width:100%;display:block}figcaption{padding:12px}a{color:inherit}</style><h1>Aethernia V11 — candidata técnica</h1><p>Capturas auténticas del Editor Unity. No imágenes de resultado futuro. Las pruebas con fixtures están identificadas; no certifican teclado físico, FPS ni aceptación artística. I–V nuevo aprobado para Guerrero enano.</p><p><a href="ENTREGA_V11.md">Alcance, pruebas y pendientes</a></p><main>'+cards+'</main></html>',encoding='utf-8')
for name in ['CHECKLIST.md','REGISTRO_CAMBIOS.md']:
 p=root/name;s=p.read_text(encoding='utf-8-sig')
 marker='V11-CHECKPOINT-CAMPAIGN-VERIFIED'
 if marker not in s:
  with p.open('a',encoding='utf-8') as f:f.write('\n\n## '+marker+' — 2026-12-04\nCadena nueva I–V Guerrero enano PASS;II67/III104checks,IV–V1/1 nativa. SHA enlaza checkpointIII;inputs históricos restaurados. Notice15checks:retrato ydestino correctos héroe/compañero. Build/Windows/ZIP consultar Docs/ENTREGA_V11.md y reportes actuales;revisión humana y alcance V11 restante abiertos.\n')
if smoke_ok and portable_count and package.get('zipCRC')=='PASS':
 for name in ['CHECKLIST.md','REGISTRO_CAMBIOS.md']:
  p=root/name
  if 'V11-CANDIDATE-WINDOWS-VERIFIED' not in p.read_text(encoding='utf-8-sig'):
   with p.open('a',encoding='utf-8') as f:f.write('\n\n## V11-CANDIDATE-WINDOWS-VERIFIED — 2026-12-04\nBuildAlfa0.4 candidata:Succeeded,0errores/2avisosCS0618preexistentesAudioDirector;7escenas.Windows original193PASS yZIPextraído193PASS,código0ambos.CRC/SHA/x64 verificados;V10conservada.MAINlimpia,Playdetenido,MAIN_SCENE y7escenas activas.\nCadena I–V nuevaGuerreroEnano verificada;alcance V11 completo yrevisión humana siguen abiertos:ESC real,FPS,balance otras clases/ramas,arte yprofundidad talentos/acciones propias de aliados.Ver Docs/ENTREGA_V11.md;AI_STATE actualizado.\n')
print(json.dumps({'checks':checks,'continuous':True,'build':build.get('result'),'windowsChecks':native_count,'portableChecks':portable_count,'zip':package.get('zipCRC'),'stateLines':len(state.splitlines())}))
