from pathlib import Path
import json,re
r=Path.cwd();assert str(r).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
p=r/'ProyectoRPGRTS/Logs/Aethernia21'
perf=json.loads((p/'performance-summary.json').read_text())
state=json.loads((p/'final-state.json').read_text())
assert not state['dirty'] and not state['playing'] and not state['compilationFailed'] and not state['missingScripts']
old=r/'LocalBackups/20261126T024957Z-manual-e77575/ProyectoRPGRTS/Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity'
new=r/'ProyectoRPGRTS/Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity'
def blocks(f):return {int(i):b for i,b in re.findall(r'^--- !u!114 &(-?\d+)\n(.*?)(?=^--- !u!|\Z)',f.read_text(encoding='utf-8-sig'),re.M|re.S)}
a,b=blocks(old),blocks(new)
proof={'previousMonoBehaviours':len(a),'identical':sum(k in b and a[k]==b[k] for k in a),'changed':[k for k in a if k in b and a[k]!=b[k]],'missing':[k for k in a if k not in b],'sceneMetaIdentical':Path(str(old)+'.meta').read_bytes()==Path(str(new)+'.meta').read_bytes()}
assert proof['identical']==754 and len(proof['changed'])==2 and not proof['missing'] and proof['sceneMetaIdentical']
(p/'preservation.json').write_text(json.dumps(proof,indent=2),encoding='utf-8')
for name,n in [('building-test.json',1),('tactical-tests.json',3),('building-test-final.json',1)]:
 d=json.loads((p/name).read_text(encoding='utf-8-sig'));assert d['summary']['passed']==n and d['summary']['failed']==0
md="""# Aethernia 2.1 — entrega local
2026-11-25. Implementación técnica disponible; ampliación Tripo y evaluación humana pendientes.
## Abrir y probar
Unity: **Tools > Aethernia > Open Chapter I Gameplay > Play**.
Escena: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
WASD/E/I/C/J; CONSTRUIR o B al habilitar el territorio; K gestión; M mapa. Ayuda permite repetir el tutorial.
La construcción sigue reservada al territorio y a los requisitos de misiones. No se eliminó esa protección.
## Implementado
- Dos viviendas reutilizadas con escala1/.97, seis decoraciones y dos senderos texturados; prefab ResidentialCourts en Assets/Art/Environments/Aethernia/Aethernia21.
- Colliders de vivienda5.6×6.4×2.5m y NavMesh privado Village21Collision. El acceso de la casa girada sigue una rutaNav completa16.5m.
- Cuatro aldeanos humanos anteriores con tono por instancia, sin materiales duplicados; funciones, nombres y posiciones conservados.
- Skeleton_Warrior existente en el primer RPG. Visual independiente del agente comprobado por malla real y animación que avanza; IA, vida y recompensas conservadas.
- CONSTRUIR/B visible, siete tarjetas con miniaturas reales, cinco categorías, costes y acción. Bordes madera-bronce originales128px compartidos.
- Recursos desde el comienzo y minimapa esquemático sobre el botón del mapa anterior. Sin cámara extra, enemigos ocultos revelados ni viaje nuevo.
- Tutorial de cinco acciones reales, omisión sin coste, repetición desde Ayuda y hechos tutorial21:* compatibles con el guardado actual.
- Recortes de nombres/acción/Omitir corregidos y Ayuda se cierra mediante el controlador existente al repetir.
## Causas y correcciones
RTS buscaba y=0 con radio.35m, pero seis posiciones enemigas estaban sobre terrazaNav a1.45–1.50m.
RtsDeployment proyecta al suelo físico antes del muestreo corto; mantiene cápsula, obstáculos, ruta completa y preflight atómico.
Un cubo real rechaza el inicio sin mover al héroe; al retirarlo, ambos equipos se despliegan sobreNav.
«Terreno no navegable» sigue indicando un destino inválido. RPG: suelo elevado alcanzable, destino fueraNav rechazado y consumo de movimiento comprobados; no se ocultó el aviso.
Las viviendas importadas no tenían colliders: corregidos antes de guardar MAIN. No se desactivó seguridad.
## Archivos y conservación
Modificados: RtsBattleController.cs, DemoSettlementPanel.cs, GameSession.cs, UxExperienceView.cs y RegionalMapView.cs.
Nuevos: RtsDeployment.cs, DemoSettlementPanel.Catalog.cs, GuidedIntroduction.cs, Aethernia21Skin.cs, RegionalMiniMap.cs y VillagerAppearance.cs.
Recursos: un prefab compuesto, dos mallas de sendero, Nav propios, siete miniaturas y una texturaUI; originales referenciados.
754 de756MonoBehaviours anteriores idénticos; solo referenciasNav y visualenemigo cambiaron. Ninguno eliminado; .meta/GUID idénticos.
Tres Tripo humanos, clases/razas/IDs, equipos, guardado, economía, construcción, RPG/RTS y AudioDirector/OGG conservados.
Respaldos con.meta: 402651, b707cd, e77575, 29dccb, 277eac y d17013 bajo LocalBackups/20261126T*.
Git: solo status de lectura autorizado,458entradas previas conservadas; sin commits, ramas, limpieza ni publicaciones.
## Pruebas reales
| Alcance | Resultado |
|---|---|
| MAIN abierta/parada/limpia | Compilación sin errores,0scripts ausentes; final-state.json |
| BuildingPlacementTests | 1/1; repetida1/1 trasUI: cursor/preview, rechazo, costes, cancelación, Granja/Cuartel, misión, producción y cargar |
| TacticalCombatIntegrationTests | 3/3; regresión de sus escenas existentes, fases, tres clases, animaciones/PCM/URP |
| Play en MAIN por Pipeline | RTS libre/bloqueado, agentesNav y llegada real PASS |
| RPG en MAIN | Skeleton real/rig animado, movimiento elevado, presupuesto y destino inválido PASS; tres rigs humanos válidos |
| Tutorial en MAIN | Caminar, hablar, recoger, colocar/gestionar y ordenarRTS PASS; cinco hechos sobreviven guardar/cargar |
| Vivienda nueva | Colisión y recorrido físico alrededor de su huella PASS; materialesURP disponibles |
| UI final | Botones reales Ayuda/Repetir/Omitir; filtros3económicos/2militares/7total y texto sin overflow PASS |
| Recursos nuevos, alcance estático | 50entradas/25GUID sin incidencias;8importadores de textura, importación/render comprobados enUnity |
Son cuatro pruebas NUnit distintas; la repetición no suma una quinta. Comprobaciones adicionales: automatización en Play, no revisión humana.
El tutorial preparó requisitos de capítulo para aislar acciones; no equivale a repetir toda la campaña. Ensayos fallidos conservados en logs.
Fixtures corregidos: faltaban campamento habilitado/arribo, se buscó collider en el padre y visual bajo el agente en lugar del presentador independiente. Ayuda se probó finalmente desde su botón.
No nueva regresión general: histórico56/57 y balanceMonje abiertos. Sin modelos raciales nuevos, buildWindows, escucha humana o sesión larga.
## Capturas y rendimiento
[Galería real](GALERIA_AETHERNIA_21.html): HUD/tutorial, construcción, Ayuda, RPG/esqueleto, patios y A/B; PNG1920×1080/1366×768 en Logs/Aethernia21.
A/B: misma escena/cámara dentro1mm, sector nuevo oculto/visible en Play. No es una reconstrucción ni captura de Tripo.
45muestras por pasada, Editor con mundo pausado: CPU mediana8.4126→8.4246ms; GPU2.6696→2.7382ms.
Llamadas1034→1646; triángulos1440292→1652240. Arte agrega coste; no se afirma optimización ni FPSWindows.
Cámara: diferencia máxima0.00001330m, tamaño ortográficoΔ0.000001; rotación/calidad iguales. GPU usa muestras válidas>0.
Primeras village-before/after: zoom diferente, conservar como proceso, no comparar su rendimiento.
## Bloqueo Tripo / siguiente
Confirmado: elfo/enano×Guerrero/Mago/Monje. Aldea inicial mayormente humana; aldeanos de otras razas para bases propias después.
Generados0modelos; gasto por acciones de esta tarea0créditos. SaldoStudio no verificado; ~1580 es dato del usuario.
Bridge instalado/servidor activo, sin clienteStudio al inspeccionar. Control nativo falló y @oai/sky no disponible. No se simularon operaciones.
Acción manual: abrir Studio en Edge, reconectar únicamente Unity y revisar saldo/coste total del primer modelo. Reservar10%; no comprar.
[Seis prompts y preparación](TRIPO_AETHERNIA21.md). Humanos intactos; escalados provisionales no se presentan como modelos raciales finales.
Revisión humana artística/usabilidad, rendimientoWindows y campaña completos pendientes antes de ampliar más la aldea.
Skills: unity-validator, character-pipeline, ui/ui-ugui, initialize-ai-navigation, unity-cli/pipeline.
Referencias leídas: common-workflows.md, integration-advanced.md, playmode-verification-loop.md, navigation-system.md y NavMeshSurface.md local.
"""
(r/'Docs/ENTREGA_AETHERNIA_21.md').write_text(md,encoding='utf-8')
items=[('HUD y tutorial','hud-tutorial'),('Construcción: siete planos','construction-cards'),('Ayuda y repetición','help-replay'),('RPG: Skeleton real','rpg-skeleton'),('Patio del tejedor','weaver-courtyard'),('Patio del huerto','orchard-courtyard')]
html='''<!doctype html><html lang="es"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Aethernia2.1 · Capturas Unity</title><style>
body{background:#14130f;color:#ece3d1;font:17px system-ui;max-width:1440px;margin:32px auto;padding:0 20px}h1,h2{color:#d0ae72}p{max-width:1000px;line-height:1.5}.pair{display:grid;grid-template-columns:1fr 1fr;gap:16px}img{width:100%;display:block;border:1px solid #7d6340}figure{margin:0 0 24px}figcaption{padding:8px;color:#c8b99f}a{color:#dfc18b}@media(max-width:800px){.pair{grid-template-columns:1fr}}</style><h1>Aethernia2.1 · Unity real</h1><p>Capturas auténticas de Chapter I Gameplay,1920×1080 y1366×768. Estado técnico; nuevos elfos/enanos y evaluación humana pendientes. <a href="ENTREGA_AETHERNIA_21.md">Informe</a>.</p><h2>Comparación A/B</h2><p>Misma escena y cámara: se oculta/muestra únicamente el prefab nuevo en Play. No compara builds publicadas.</p><div class="pair">'''
for title,name in [('Antes: añadido oculto','courts-comparison-before'),('Después: añadido visible','courts-comparison-after')]:
 html+=f'<figure><a href="../ProyectoRPGRTS/Logs/Aethernia21/{name}-1920.png"><img loading="lazy" src="../ProyectoRPGRTS/Logs/Aethernia21/{name}-1920.png" alt="{title}"></a><figcaption>{title}</figcaption></figure>'
html+='</div>'
for title,name in items:
 html+=f'<h2>{title}</h2><div class="pair">'
 for width in (1920,1366):html+=f'<figure><a href="../ProyectoRPGRTS/Logs/Aethernia21/{name}-{width}.png"><img loading="lazy" src="../ProyectoRPGRTS/Logs/Aethernia21/{name}-{width}.png" alt="{title} a {width}"></a><figcaption>{width}×{1080 if width==1920 else 768}</figcaption></figure>'
 html+='</div>'
html+='<p>Sin modelos nuevos de Tripo ni créditos gastados. Aldea/minimapa revisables; no se declara calidad comercial ni rendimientoWindows.</p></html>'
(r/'Docs/GALERIA_AETHERNIA_21.html').write_text(html,encoding='utf-8')
check="""
## AETHERNIA 2.1 — ALDEA, RTS Y EXPERIENCIA
2026-11-25. Implementación local; historial conservado. Detalle: Docs/ENTREGA_AETHERNIA_21.md.
| ID | Estado | Aceptación, archivos y pruebas |
|---|---|---|
| A21-RTS | Completado y verificado | RtsDeployment/RtsBattleController: altura física y validación atómica. Antes falla por terraza; libre/bloqueado, agentesNav y llegada PASS en MAIN. |
| A21-RPG | Completado y verificado | MAIN usa Skeleton_Warrior: malla independiente/animación reales; suelo elevado válido, destino inválido y presupuesto PASS. Tres rigs humanos conservados. |
| A21-WORLD | Completado y verificado | ResidentialCourts:2casas/6decoraciones/2senderos; collider/Nav propios. Recorrido alrededor de vivienda/URP PASS; acceso casa girada con rutaNav16.5m. |
| A21-NPC | Completado y verificado | VillagerAppearance:4humanos existentes, tonos por instancia; nombres/misiones/posiciones y materiales compartidos conservados. |
| A21-UI | Completado y verificado | Panel/Catalog/Skin:CONSTRUIR/B,7miniaturas/5categorías/textos/costes. Botones reales, filtros3/2/7 y resoluciones1920/1366 PASS. |
| A21-MAP | Completado y verificado | RegionalMiniMap sobre botón existente; recursos tempranos, mapa abre/cierra con rutas previas. Esquema sin cámara extra ni enemigos ocultos. |
| A21-GUIDE | Completado y verificado | GuidedIntroduction/GameSession:5acciones, omitir sin coste, repetirAyuda y5facts guardar/cargar. Prerrequisitos de capítulo preparados, no campaña completa. |
| A21-REG | Completado y verificado | Construcción1/1+tácticas3/3; repetición construcción1/1 no suma otra prueba. MAIN limpia/parada, compila,0scripts ausentes;754/756componentes idénticos,2referencias intencionales. |
| A21-PERF | Completado y verificado | A/B45muestrasEditor/cámara dentro1mm, PNGreales/galería. Coste añadido documentado; no FPSWindows ni optimización; primeras mediciones de zoom distinto no comparables. |
| A21-TRIPO | Bloqueado | Elfo/enano×3clases: sin acceso realStudio/clienteBridge.0modelos/0créditos gastados por la tarea. Acción/6prompts en TRIPO_AETHERNIA21.md; saldo~1580 no verificado. |
| A21-HUM | Pendiente | Aprobación artística/usabilidad, perfiladoWindows, sesión larga, general y nuevos modelos. HistóricoMonje56/57 abierto. |
"""
change="""
### 2026-11-25 · AETHERNIA 2.1 — ALDEA, NAVEGACIÓN Y UI
MAIN recibe2casas reutilizadas/6decoraciones/2senderos texturados y Nav privado, sin rehacer sistemas. Colliders ausentes detectados/corregidos antes de guardar.754/756componentes anteriores idénticos, solo referenciasNav/Skeleton_Warrior; .meta/GUID conservados. Cuatro aldeanos con tono por instancia y funciones intactas.
RTS buscaba y=0 sobre terraza1.45–1.50m: raycast físico antes del muestreo corto, obstáculos/ruta/preflight conservados. Libre/bloqueado, agentesNav/llegada PASS. Primer RPG con Skeleton real animado; movimiento elevado/presupuesto/destino inválido PASS; humanos Tripo intactos.
CONSTRUIR/B,7tarjetas con miniaturas,5categorías, recursos tempranos, skin128px compartida y minimapa esquemático reutilizando mapa. Tutorial5acciones, omitir/repetirAyuda y facts aditivos; costes, carga y botones comprobados. Recortes/etiquetaOmitir y cierreAyuda corregidos.
Cuatro NUnit distintas aprobadas(construcción1+tácticas3); construcción repetida1/1 trasUI. QAPlay por bloques/capturas1920/1366; fixtures fallidos conservados y corregidos, sin general nueva. MAIN abierta/limpia/parada, compilación sin errores y0scripts ausentes.
A/B45muestrasEditor/cámara dentro1mm: CPU8.4126→8.4246ms,GPU2.6696→2.7382ms,llamadas1034→1646,triángulos1440292→1652240. Arte agrega coste; sin afirmar FPSWindows/optimización. Mediciones iniciales de zoom distinto no comparables.
Tripo: elfo/enano×Guerrero/Mago/Monje; aldea humana predominante, otras bases después. Studio no operable y Bridge sin cliente al inspeccionar;0modelos/0créditos gastados por la tarea. Saldo~1580 del usuario/no verificado; CLI antiguo no usado como saldoStudio. Acción/prompts en Docs/TRIPO_AETHERNIA21.md. Sin compras/instalaciones/publicaciones/commits, solo statusGit de lectura autorizado.
Entrega/galería/memoria actualizadas. Revisión humana, seis modelos y rendimientoWindows pendientes. Autorías aplicadas no repetir; audio, originales y escenas anteriores conservados.
"""
for filename,text in [('CHECKLIST.md',check),('REGISTRO_CAMBIOS.md',change)]:
 f=r/filename;s=f.read_text(encoding='utf-8-sig');marker='## AETHERNIA 2.1 — ALDEA, RTS Y EXPERIENCIA' if filename=='CHECKLIST.md' else '### 2026-11-25 · AETHERNIA 2.1 — ALDEA, NAVEGACIÓN Y UI'
 assert marker not in s,'Already registered'
 f.write_text(s.rstrip()+'\n'+text,encoding='utf-8')
f=r/'Docs/AI_STATE.md';s=f.read_text(encoding='utf-8')
s=s.replace('Las primeras métricas village-before/after usaban zoom diferente: no comparar; usar courts-comparison y camera.json.','A/B45muestrasEditor CPU8.4126→8.4246/GPU2.6696→2.7382ms; llamadas1034→1646. Cámara dentro1mm; sin FPSWindows.')
s=s.replace('Ayuda/Repetir/Omitir y filtros/7tarjetas comprobados mediante botones reales. Siguiente: modelos reales Tripo y revisión humana.','MAIN parada/limpia,0scripts ausentes. Ayuda/Repetir/Omitir y7tarjetas PASS. Siguiente: modelos reales Tripo y revisión humana.')
f.write_text(s,encoding='utf-8')
print(json.dumps({'report':'Docs/ENTREGA_AETHERNIA_21.md','screenshots':len(list(p.glob('*.png'))),'preserved':proof['identical'],'memoryLines':len(s.splitlines()),'main':state['scene']},ensure_ascii=False))
