from pathlib import Path
import json,hashlib,html,re
from PIL import Image
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
logs=root/'ProyectoRPGRTS/Logs/CharacterV6'
for name,count in [('animation-final-qa',113),('gameplay-result',28),('review-final-play-result',7)]:
 assert json.loads((logs/(name+'.json')).read_text(encoding='utf-8-sig'))['passed']==count,name
a=json.loads((logs/'final-assets.json').read_text(encoding='utf-8-sig'));assert a['activeOriginalContracts']==12 and not a['published']
before=json.loads((logs/'preservation-before-qa.json').read_text(encoding='utf-8'))
after={p:hashlib.sha256((root/p).read_bytes()).hexdigest() for p in before}
preservation={'unchanged':before==after,'paths':after,'scope':'Main scene, Production2 scene, active character catalog byte hashes; comparison baseline before staging/gameplay QA'}
assert preservation['unchanged'],'Preserve changed files, investigate before closing'
(logs/'preservation-final.json').write_text(json.dumps(preservation,indent=2),encoding='utf-8')
ledger=json.loads((root/'Tools/CharacterV6/production-ledger.json').read_text(encoding='utf-8'))
assert ledger['quality_pilot_result']['body_generations_after_quality_directive']==1
refs=root/'LocalProduction/CharacterV6/References/references.json';r=json.loads(refs.read_text(encoding='utf-8'))
r['missing']=[];r['reference_count']=9;r['ELF_Warrior_mapping']='PM-3 confirmed by user'
orc=root/'LocalProduction/CharacterV6/References/ORC_Warrior_Original.png'
if not any(x['character']=='ORC_Warrior' for x in r['references']):r['references'].append({'character':'ORC_Warrior','source':'C:/Users/Mathy/Downloads/Orc Warlord in Weathered Tribal Armor.png','copy':str(orc.relative_to(root)),'sha256':hashlib.sha256(orc.read_bytes()).hexdigest(),'mapping':'confirmed latest user reference, A-pose without weapons'})
refs.write_text(json.dumps(r,indent=2),encoding='utf-8')
report="""# Character V6 — piloto Orco y corrección de calidad
2026-11-29. Hito técnico local; **tandas pausadas y aprobación artística humana pendiente**. Sin Git ni compras.
## Resultado
- Una sola generación corporal nueva tras la directiva: ORC_Warrior desde la referencia más reciente, sin armas.
- Original:950.724tri; candidato:70.000tri/34.978vértices en Blender,1,98m. Original/ZIP y fuentes preservados.
- Blender: reducción triangular conservando UV, shrinkwrap y baking seleccionado→activo de BaseColor/Metallic/Roughness/Normal4K y AO2K mediante CUDA. No se declara retopología quad.
- 8491muestras de superficie: errorp95=0,787mm, máximo1,477mm; no es una medición exhaustiva de Hausdorff ni sustituye la revisión visual.
- Rig:67huesos,54correspondencias Humanoid,0vértices sin pesos y máximo4influencias. UV restauradas en70.000caras después de cuantización de exportación; firma igual a fuente redondeada a4decimales.
- Espada y escudo existentes reutilizados como objetos independientes. El cuerpo no contiene armas. Arte definitivo del equipo no se generó en esta tanda.
- Materiales URP compartidos:mapas preservados; multiplicador de smoothness0,65 y AO0,35 reducen brillo excesivo sin pintar la textura. Mapas/materiales originales disponibles para comparar.
## Dónde se perdía detalle
| Etapa | Evidencia y corrección |
|---|---|
| Referencia | Se conservó el original del Orco sin editar; nueve referencias identificadas, PM-3 es Elfo Guerrero. |
| Generación anterior | Elfo96.052tri, calidad estándar; nuevo Orco H3.1 detailed con1Msolicitados. La generación limita el detalle antes de cualquier optimización. |
| Reducción anterior | Elfo pasó a35k(-63,56%) sin bake geométrico. El nuevo piloto conserva high y transfiere detalle antes de riggear. |
| Texturas | Elfo2K; nuevo piloto4K, UV y colores de datos comprobados. La normal nueva proviene del high, además de las normales originales del material. |
| Rig/export | Se corrigieron MIME de subida, cuantizaciónUV y eje del bind que producía brazos elevados. Ninguno exigió otra generación. |
| Visualización | Preview anterior recortaba por DPI125% y estaba sobreiluminado. Se usa EndStaticPreview completo; iluminación y cámara comunes. |
- [H3.5 está disponible en Studio Web](https://www.tripo3d.ai/product-doc/ai-3d-models/h-series-hd-model), pero no figura en el enum del MCP conectado. Este sí admite H3.1 detailed, imagen/multivista, PBR y2K/4K. Contrato guardado en Tools/CharacterV6/mcp-capabilities-snapshot.json; no se usó API comercial.
- Solo había una vista consistente del Orco; no se mezclaron imágenes de otras clases ni se inventaron vistas como evidencia real.
## Pruebas ejecutadas
- 113comprobaciones dirigidas finales:contrato visual, Avatar, equipo y13muestras de siete clips; nueve renders Unity. No son113pruebas NUnit ni aprobación artística.
- 28comprobaciones Play en MAIN con catálogo clonado y slot privado:nueva partida Orco/Guerrero, Idle con manos bajo hombros, navegación/gait, selección y acción RPG aceptada, RTS iniciado, equipo único, guardar/cargar y AudioDirector único. No victoria ni campaña completa.
- 7comprobaciones de la escena de revisión en Play, con tres capturas reales Idle/carrera/ataque, cámara y rótulos corregidos.
- 12contratos de personajes activos anteriores válidos, sin publicar el candidato. MAIN/Production2/catálogo iguales por SHA256 antes/después de staging/QA; cero scripts perdidos en revisión.
- Metadatos por alcance:58entradas/29GUID/4ModelImporter/11TextureImporter,0problemas;15referencias externas al alcance no son ausencias. No auditoría global.
- Compilación actual Unity sin errores; scripts de la última validación compilaron sin diagnósticos. Sin suite global, build Windows ni FPS de una batalla larga.
- Historial preservado:Quadriflow detenido tras>15min; error de slicing del arnés corregido; importación rechazada por MIME corregida; UV y bind rechazados antes de la variante final; primeras capturas recortadas/rótulos superpuestos. Los113checks iniciales de finitud NO validaban la postura incorrecta.
## Créditos
- Este Orco:≈55generación detallada4K/PBR +20rig=75créditos documentales. Una generación y cero regeneraciones.
- Antes de la pausa:Elfo Mago y su bastón≈85documentales. Total V6≈160; separado del MasterV5anterior.15registros:14tareas exitosas y1rechazo de argumentos conservado.
- Importación/exportación se registran según reglas documentales de no-crédito; cuotas y cargos reales no consultables. Saldo1240comunicado por el usuario era previo, no saldo vivo. Ninguna compra.
## Para revisar
- Escena:Assets/LocalOnly/Tripo/CharacterV6/QualityPilot/CharacterV6_QualityReview.unity. Abrir y Play a16:9: originalhigh / optimizado+bake / HumanoidIdle. Scene View permite orbitar y acercar; no es una escena RPG.
- Prefab candidato:OrcWarrior/ORC_Warrior_Equipped_Forward_Candidate.prefab. El bind anterior está marcado QA_REJECTED, conservado.
- Juego original:Tools > Aethernia > Open Chapter I Gameplay. No se cambió su selección normal, guardado ni escenas.
- [Galería auténtica y comparación deslizante](CHARACTER_V6_QUALITY_REVIEW.html). JSON detallados en ProyectoRPGRTS/Logs/CharacterV6.
## Pendientes
- Revisión humana de parecido facial, barba/cabello, dedos, cuero/fur, penetraciones y calidad isométrica. La referencia 2D tiene microdetalle que todavía no se declara reproducido por completo.
- Quadriflow no produjo una salida verificable; el candidato utiliza reducción triangular, no loops quad reconstruidos. Revisar topología/pesos y LOD/perfilado antes de escalar la producción.
- No reemplazar personajes ni reanudar tandas hasta aceptar el piloto. Las mejoras de mundo/NPC y magos antiguos del MasterV5 siguen fuera de este hito.
"""
(root/'Docs/ENTREGA_CHARACTER_V6_CALIDAD.md').write_text(report,encoding='utf-8')
cards=[]
def card(title,rel,note=''):
 assert (root/rel).is_file(),rel
 with Image.open(root/rel) as im:im.verify()
 cards.append('<figure><a href="../'+html.escape(rel)+'" target="_blank"><img loading="lazy" src="../'+html.escape(rel)+'"></a><figcaption><b>'+html.escape(title)+'</b><br>'+html.escape(note)+'</figcaption></figure>')
card('1 · Referencia artística 2D','LocalProduction/CharacterV6/References/ORC_Warrior_Original.png','Original del usuario; no es un modelo 3D.')
card('2 · Original high real en Unity','ProyectoRPGRTS/Logs/CharacterV6/ORC_High_v2_front.png','950.724 triángulos, PBR original 4K; cámara y escala compartidas.')
card('3 · Optimizado real en Unity','ProyectoRPGRTS/Logs/CharacterV6/ORC_Optimized_material_front.png','70.000 triángulos, bake4K; brillo/AO calibrados. No hay retoque de la captura.')
primary=''.join(cards);cards=[]
for m,title in [('Idle_front','Idle frontal'),('Walk','Caminar'),('Run','Correr con equipo'),('Attack','Ataque'),('Defend','Defensa'),('Hit','Impacto'),('Defeat','Caída')]:
 card(title,'ProyectoRPGRTS/Logs/CharacterV6/ORC_Ready_'+m+'.png','Pose muestreada del rig en Unity; clip existente. Revisión humana pendiente.')
for m,title in [('idle','Revisión en Play · Idle'),('run','Revisión en Play · carrera'),('attack','Revisión en Play · ataque')]:
 card(title,'ProyectoRPGRTS/Logs/CharacterV6/ORC_review_final_'+m+'.png','Reproducción real del Animator en la escena de comparación.')
card('Isométrica del optimizado','ProyectoRPGRTS/Logs/CharacterV6/ORC_Optimized_material_iso.png','Geometría completa, iluminación neutra; no ilustración de concepto.')
high='../ProyectoRPGRTS/Logs/CharacterV6/ORC_High_v2_front.png';low='../ProyectoRPGRTS/Logs/CharacterV6/ORC_Optimized_v2_front.png'
page='''<!doctype html><html lang="es"><meta charset="utf-8"><meta name="viewport" content="width=device-width"><title>Aethernia · Orco piloto de calidad</title><style>body{max-width:1500px;margin:28px auto;padding:0 18px;background:#171d20;color:#ded8c7;font:16px system-ui}h1,h2,b{color:#cdb378}a{color:#e5c17a}.notice{border:1px solid #826a3f;padding:16px;background:#232929;line-height:1.6}.grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:16px}figure{margin:0;padding:10px;background:#232a2d;border:1px solid #5b5548}img{display:block;width:100%;height:600px;object-fit:contain;background:#192126}figcaption{padding:12px;line-height:1.5}.poses img{height:440px}.slider{max-width:650px;margin:18px auto;position:relative;aspect-ratio:1000/1280}.slider img{position:absolute;inset:0;width:100%;height:100%;object-fit:contain}.control{display:block;width:min(650px,100%);margin:auto}@media(max-width:900px){.grid{grid-template-columns:1fr}.grid img{height:550px}}</style><h1>Aethernia · Orco Guerrero: piloto de calidad</h1><p class="notice"><b>Candidato técnico, no aprobado artísticamente ni publicado.</b> Tandas detenidas. Una sola generación nueva tras la directiva. Las imágenes de modelos son renders auténticos de Unity; la primera columna es la referencia2D. <a href="ENTREGA_CHARACTER_V6_CALIDAD.md">Resultados, créditos y límites</a>.</p><div class="grid">'''+primary+'''</div><h2>Conservación del detalle: original / reducido</h2><p>Mismo encuadre, luz y materiales sin calibración adicional de brillo; el reducido añade su AO horneado. Mueve la división y abre las imágenes para inspeccionar. El parecido visual sigue pendiente de tu revisión.</p><div class="slider"><img src="'''+high+'''"><img id="reduced" src="'''+low+'''" style="clip-path:inset(0 0 0 50%)"></div><input class="control" aria-label="División original y reducido" type="range" min="0" max="100" value="50" oninput="document.getElementById('reduced').style.clipPath='inset(0 0 0 '+this.value+'%)'"><h2>Rig, equipo independiente y Play real</h2><p>Siete clips reutilizados, 13muestras por clip; las tres capturas anchas reproducen Animator en Play. No equivalen a una campaña completa ni a una aprobación de todas las intersecciones.</p><div class="grid poses">'''+''.join(cards)+'</div></html>'
(root/'Docs/CHARACTER_V6_QUALITY_REVIEW.html').write_text(page,encoding='utf-8')
state="""# AI_STATE — Aethernia local
Actualizado 2026-11-29. SOLO Desktop; SIN Git/subagentes.
Raíz C:/Users/Mathy/Desktop/PROYECTO GAME; Unity ProyectoRPGRTS.
Unity6000.5.8f1/URP17.5.0, PID27396, una instancia; CLI/Pipeline.
Respaldos +.meta: python Tools/aeth-local.py backup RUTA...
Skills character-pipeline/unity-validator; CLI/Pipeline/Tripo bajo demanda.
## Escenas y base preservada
MAIN Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
Tools > Aethernia > Open Chapter I Gameplay; selección normal sin cambios.
Revisión abierta:Assets/LocalOnly/Tripo/CharacterV6/QualityPilot/CharacterV6_QualityReview.unity.
Pulsar Play en revisión muestra high / optimizado / HumanoidIdle; no es una escena RPG.
MAIN/Production2/catálogo iguales por SHA256 antes/después de staging/QA.
Catálogo ClassVisualsClean.asset conserva12personajes previos; ningún V6 publicado.
RPG/RTS/economía/misiones/guardado/audio originales conservados; slots QA privados.
MasterV5 previo:UI/contexto/8slots/botín/kits; Docs/ENTREGA_MASTER_V5.md.
V5 pendiente:magos antiguos con bastón espalda, mundo/NPC y E sintético intermitente.
## V6 — directiva de calidad vigente
Docs/CHARACTER_V6_QUALITY_DIRECTIVE.md; promptV6 attachments/4a6aa75d-ab3d-4f31-a8df-3317a2c09881.
GENERACIÓN MASIVA PAUSADA. Único piloto tras corrección:ORCO GUERRERO.
Nueve referencias guardadas en LocalProduction/CharacterV6/References; PM-3=ELF_Warrior.
H3.5 existe en Web; MCP actual soloH3.1. Contrato en Tools/CharacterV6/mcp-capabilities-snapshot.json.
Multivista admitida, pero solo una vista consistente del Orco; no mezclar clases.
Elfo V6 anterior96.052→35k(-63,56%),2K y sinbake; no publicado, conservado.
Diagnóstico Logs/CharacterV6/elf-quality-audit.json; preview anterior sobreiluminado.
## Orco piloto implementado en staging
Original950.724tri/PBR4K; candidato70.000tri/34.978vértices Blender,1.98m.
LocalProduction/CharacterV6/QualityPilot guarda ZIP/high/fuentes y todos los intentos.
Blender reducción triangular+shrinkwrap+UV nativas+bake high→low Base/Metal/Rough/Normal4K,AO2K.
8491muestras:desviaciónp95=.787mm/max1.477mm; no Hausdorff exhaustivo.
Quadriflow >15min sin salida verificable:detenido propio proceso; checkpoint conservado.
NO declarar retopologíaquad completada. Sources finales ORC_Warrior_Optimized_DecimateV2.
Rig67huesos/54Humanoid,0sinpesos,4influencias; UV70kcaras restauradas tras cuantización.
Fuente final:ORC_Warrior_Rigged_ReviewedV6/ORC_Warrior_Humanoid_Forward.fbx.
Bind +Z Unity corrige brazos elevados; ModelFacing180 separado de Avatar/clips.
Prefab:Assets/LocalOnly/Tripo/CharacterV6/QualityPilot/OrcWarrior/ORC_Warrior_Equipped_Forward_Candidate.prefab.
Etiquetas QA_TECHNICAL_PASS/HUMAN_APPROVAL_PENDING/STAGING_ONLY. Bind anterior QA_REJECTED.
Espada/escudo existentes independientes, únicos; cuerpo sin armas fusionadas.
ORC_Baked_Calibrated.mat:smoothness*.65/AO*.35; originales/mapas preservados.
## Verificación real
113checks dirigidos finales de contrato/Avatar/13muestrasx7clips;9renders. No NUnit ni aprobación humana.
28checks Play MAIN:Idle correcto, movimiento/NavMesh, acción RPG aceptada, RTS iniciado, equipo y save/load.
7checks revisiónPlay y3capturas:Idle/carrera/ataque; rótulos corregidos, una cámara/listener.
12contratos originales válidos;0scripts perdidos en revisión; escena fuera del BuildSettings global.
Estático58entradas/29GUID/0problemas por alcance;15refs externas no son roturas.
Sin campaña completa, victoria RTS nueva, suiteglobal, build ni FPS de batalla larga.
## Créditos y herramientas
Ledger Tools/CharacterV6/production-ledger.json:15registros/14tareasSUCCESS/1rechazo argumentos.
Este piloto≈75documentales(55gen+20rig);1generación/0regeneraciones después de la directiva.
V6 previo Elfo+bastón≈85; totalV6≈160; cargo real y saldo posterior NO consultables.
Saldo1240 lo informó usuario antes; no calcular saldo actual ni sumar V5 como consumo verificado.
Subidas modelo requieren Content-Type:application/octet-stream; MIME corrigió rechazo; clave de intención conservada.
Blender4.5.17 local/CUDA; HTTP2 aislado LocalTools/TripoHttp. Sin compras/instalaciones/Git.
## Siguiente
Galería Docs/CHARACTER_V6_QUALITY_REVIEW.html; informe Docs/ENTREGA_CHARACTER_V6_CALIDAD.md.
Revisión humana de cara/barba/dedos/materiales/penetraciones y calidad isométrica; no declarar paridad2D.
No publicar ni reanudar tandas hasta aceptar piloto. No repetir generadores o tareas Tripo por incertidumbre.
Unity queda revisión abierta/limpia/Edit; restaurar autoTick/backgroundfalse al cerrar y comprobar Console.
"""
assert len(state.splitlines())<=60,len(state.splitlines())
(root/'Docs/AI_STATE.md').write_text(state,encoding='utf-8')
p=root/'CHECKLIST.md';s=p.read_text(encoding='utf-8')
if '## Character V6 — piloto de calidad Orco' not in s:
 s+="""

## Character V6 — piloto de calidad Orco · 2026-11-29
Tandas pausadas por directiva adicional; ningún candidato V6 sustituye personajes.
| ID | Estado | Criterio / archivos | Pruebas y límites |
|---|---|---|---|
| V6Q-REF | Completado y verificado | Nueve referencias correctas, PM-3=ElfoGuerrero; References/references.json | Orco último PNG sin armas, copias/SHA, originales conservados |
| V6Q-CAPS | Completado y verificado | mcp-capabilities-snapshot.json y directiva calidad; H3.1detailed/imagen/multivista/4K/PBR; H3.5soloWeb | Enum real MCP y documento oficial; sin API comercial |
| V6Q-HIGH | Completado y verificado técnico | Una generación Orco, high/ZIPPBR4K preservados; ledger | 950.724tri,4K y cuatro vistas reales Blender; aceptación artística pendiente |
| V6Q-BAKE | Completado y verificado dirigido | Optimized_DecimateV2:70ktri,UV/bake4K+AO2K; materiales URP | 8491muestras p95.787mm/max1.477mm, cinco mapas no vacíos; renders A/B Unity |
| V6Q-QUAD | Pendiente | No salidaQuadriFlow; checkpoint conservado tras detención>15min | Reducción triangular comprobada; no declarar loops quad ni retopo manual |
| V6Q-RIG | Completado y verificado dirigido | Forward.fbx/Forward_Candidate, UVrestauradas, bind +Z, ModelFacing180, equipo existente separado | 67huesos/54Humanoid/0sinpeso/4influencias;113checks finales/7clipsx13frames; primer bind rechazado y conservado |
| V6Q-PLAY | Completado y verificado dirigido | Private catalog/slots Logs/CharacterV6, sin cambios a MAIN/catálogo | 28checks reales navegación/RPGacción/RTSinicio/save; no victoria ni campaña completa |
| V6Q-REVIEW | Completado y verificado dirigido | CharacterV6_QualityReview.unity, galería/informe y rótulos con anclas estables | 7checks Play/3capturas;12contratos originales;0scripts perdidos;SHA Main/Production2/catálogo iguales |
| V6Q-COST | Completado y registrado | production-ledger.json:Orco≈75documentales;V6previo85,total160 | 1nueva generación después de directiva, sin compras/regeneraciones; cargo y saldo real no consultables |
| V6Q-HUM | Pendiente | Aceptación de fidelidad/rostro/manos/piel/fur/intersecciones/perfilado; no nuevas tandas | Galería con referencia2D, original3D y optimizado3D; no paridad artística automática |
"""
 p.write_text(s,encoding='utf-8')
p=root/'REGISTRO_CAMBIOS.md';s=p.read_text(encoding='utf-8')
if '## Character V6 — corrección de calidad' not in s:
 s+="""

## Character V6 — corrección de calidad · 2026-11-29
- Producción masiva detenida. Ocho referencias iniciales y OrcoGuerrero añadido; PM-3 confirmado ElfoGuerrero. Copias de referencias sin tocar originales.
- Diagnóstico Elfo:96.052→35k(-63,56%)sinbake,2K y preview mal iluminado; recursos preservados/no publicados. Nuevo Orco único H3.1detailed/4KPBR,950.724tri.
- Candidato70ktri con UV nativas/shrinkwrap/bake real high→low;CUDA202,8s para reducción+bakes en la pasada final. Errorp95.787mm/max1.477mm en8491muestras, no Hausdorff global.
- Quadriflow no completó; se detuvo proceso propio>15min sin borrar checkpoint. Se conserva reducción triangular, no se declara quadretopo.
- ImportaciónMCP corregida al declarar application/octet-stream; mismo idempotency_key. Rig67/54Humanoid, cuatro pesos normalizados y UV restauradas en70kcaras tras cuantización; sin otra generación.
- Se rechazó el primer bind por brazos elevados pese a finitud113checks. Bindforward+Z y ModelFacing180 separados corrigen poses;113checks finales y28checks Play nativo con catálogo/slots privados.
- Materiales compartidos URP calibrados sin pintar mapas; espada/escudo existentes como objetos únicos independientes. Ningún recurso nuevo reemplaza selección jugable.
- PreviewDPI125% recortaba ReadPixels; EndStaticPreview lo resuelve. Rótulos revisión con Transformpadre evitan resetRectTransform;7checks/3capturas finales. Evidencia fallida previa conservada.
- MAIN/Production2/catálogo iguales por SHA;12contratos originales válidos,0scripts perdidos. Metadatos58entradas/29GUID/0problemas. Sin Git/build/cambios de gameplay.
- Solo Orco≈75créditos documentales después de directiva;V6 previoElfo+staff85,total160; cargos/saldo real no consultables. No compras/regeneraciones.
- Entrega Docs/ENTREGA_CHARACTER_V6_CALIDAD.md, galería interactiva CHARACTER_V6_QUALITY_REVIEW.html y escena aislada LocalOnly/Tripo/CharacterV6/QualityPilot. Aprobación humana/tandas siguen pendientes.
"""
 p.write_text(s,encoding='utf-8')
directive=root/'Docs/CHARACTER_V6_QUALITY_DIRECTIVE.md';d=directive.read_text(encoding='utf-8')
if '## Checkpoint técnico' not in d:
 d+='\n## Checkpoint técnico\nOrco único generado/optimizado/riggeado y probado en staging; reportes en ENTREGA_CHARACTER_V6_CALIDAD.md. Masivas siguen pausadas y no hay publicación. El fallo de bind inicial se conservó como QA_REJECTED. Retopologíaquad y aprobación humana permanecen pendientes.\n'
 directive.write_text(d,encoding='utf-8')
print(json.dumps({'state_lines':len(state.splitlines()),'report_lines':len(report.splitlines()),'gallery_images':len(re.findall(r'<img ',page)),'preserved_hashes':len(before),'all_unchanged':True},ensure_ascii=False))
