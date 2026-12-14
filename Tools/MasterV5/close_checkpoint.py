from pathlib import Path
import json,re,html
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
logs=root/'ProyectoRPGRTS/Logs/MasterV5'
expected={'context-result':101,'tutorial-result':32,'map-result':23,'inventory-extended-result':30,'enemy-loot-result':29,'elf-final-studio-result':321,'elf-three-gameplay-result':64,'final-review-result':12,'creation-rts-result':33,'starter-gear-result':27}
for name,n in expected.items():
 data=json.loads((logs/(name+'.json')).read_text(encoding='utf-8-sig'))
 if data['passed']!=n:raise SystemExit('Unexpected QA '+name)
assets=json.loads((logs/'asset-final.json').read_text(encoding='utf-8-sig'))
if not assets['clean'] or assets['newElves']!=3:raise SystemExit('Main/catalog not ready')
state="""# AI_STATE — Aethernia local
Actualizado 2026-11-29. Desktop exclusivamente; SIN Git ni subagentes.
Raíz C:/Users/Mathy/Desktop/PROYECTO GAME; Unity ProyectoRPGRTS.
Unity6000.5.8f1/URP17.5.0; una instancia PID27396; CLI/Pipeline.
Respaldos puntuales +.meta: python Tools/aeth-local.py backup RUTA...
Skills unity-validator/character-pipeline; CLI/Pipeline/uGUI/Tripo bajo demanda.
## Escena y base
MAIN Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
Tools > Aethernia > Open Chapter I Gameplay > Play.
Territorio aditivo Aethernia_Player_Settlement_01.unity; origen(-200,0,0).
Slot chapter01-frontier-v1.json intacto; QA usa Logs/MasterV5 privados.
WASD/E/I/C/J/B/Esc; K reino; M mapa; Shift corre; Shift+central orbita.
Production2/escenas originales/ZIP preservados; no repetir autorías.
Humanos Tripo/Skeletons, AudioDirector único/24OGG, fuentes/dañoTMP conservados.
Cuadrícula1m/reacciones/Destrabarse; capítulosI–III/RPG/RTS/economía/guardado.
Catálogo activo Assets/LocalOnly/Tripo/PresentationFix27/ClassVisualsClean.asset.
Tres elfos MasterV5 activos; modelos humanos/enanos/orcos y elfos anteriores conservados.
8edificios: smithy=Herrería; workshop=Aserradero; costes originales.
NO repetir FixCloth/TransferApron; Monje previo conserva cuerpo/UV/pesos V4.
## Master V5 — checkpoint implementado, megaprompt en desarrollo
Prompt attachments/5c20e1a8-21a9-42ce-9705-891d6d68cbe1/Pasted text.txt.
Tutorial6pasos: recursos/construcción/combate/gestión reales; cofre no progresa.
Clic izquierdo lejano propio/E cercano: KingdomPanel.Contextual no modal.
K560x396 mantiene ascenso/defensa/doctrina/grupo/expedición; costes nativos.
Cabecera5indicadores; descanso/avisos compactos; HudHoverHint compartido.
Minimapa280x242/captura URP384px en caché; foco sin órdenes RTS; iniciativa separada.
Inventario8slots aditivos: stats/equipar/retirar/venta/arrastre/save; bolsa8incluye equipo.
5objetos de equipo + bastón aprendiz/vendas novicio para nuevas partidas Chapter01.
Kits +1daño conservado; escenas antiguas/IDs guardados mantienen espada anterior.
4iconos Blender +1bastón render Unity +6retratos elfos; fallback Resources V6.
Equipo casco/guantes/botas no cambia todavía la geometría vestida.
EnemyLootRules/Operations/Presenter:4encuentros RPG finitos, probabilidad/pesos.
Bolsas físicas con E, espacio, posición/claimed persistidos; sin reroll de vacíos.
ConstructionPreview.Dispose tolera raíz/material destruidos; salidas posteriores sin error nuevo.
## Tripo y personajes
Usuario confirmó1240créditos Studio; cargo real/saldo posterior no consultables.
Tools/MasterV5/elf-production-plan.json:18SUCCESS,≈180créditos DOCUMENTALES, límite330.
3generaciones/remesh/texturas/PBR/rig/export;0regeneraciones/animaciones pagadas.
Guerrero28k/Mago24.115k/Monje25.998k; UV/PBR2K/67huesos/Avatar54/1.86m.
Blender transforms/FBX_SCALE_ALL/pesos4; Tpose Mago/Monje, doubleSided fuente recuperado.
Mago:826verts bastón retirados; mano desde original opuesta/UV/pesos; HumanoidStaffGrip.
Espada/escudo contextuales Guerrero, bastón modular Mago elfo, Monje sin arma.
HTTP2 aislado LocalTools/TripoHttp; Tools/MasterV5/tripo_io.py elimina payload temporal.
## Últimas pruebas reales
Play dirigido:101contexto/32tutorial/23mapa/30inventario/29botín/12revisión RPG-RTS.
Elfos:321poses(7clipsx13frames),64gameplay,33selector+RTS3clases,27kits/save antiguo.
NUnit:9/9EquipmentLoot y4/4Chapter01 antes del cambio final de IDs de kit.
Tras IDs:27kits+64gameplay+33selector/RTS PASS; sin repetir campaña completa.
Gestión NUnit:último1/1PASS63.63s; intento previo falla callback E sintético, incidencia abierta.
Assets:9variantes raciales válidas/3elfos nuevos/0scripts perdidos; MAIN/GUID limpia.
Estático alcance124entradas/62GUID/0problemas; no sustituye importación/QA real.
Sin suite global/build/FPS de batalla larga ni aprobación artística humana.
## Pendientes y siguiente tarea
Bloque C: magos humano/enano/orco conservan bastón fusionado;4candidatos viejos QA_REJECTED.
NO publicar candidatos de capa dañada. Separación exige una reparación localizada validada.
Bloque D: revisión específica enanos/orcos/NPC/estructuras; no se autoró mundo nuevo aquí.
Revisión humana de piel/tela/agarres/arte y control E; agacharse dedicado no existe.
Entrega Docs/ENTREGA_MASTER_V5.md; galería auténtica Docs/MASTER_V5_REVIEW.html.
Logs/MasterV5 conserva fallos y fixtures; no sumar pruebas históricas V6.
Al cerrar: MAIN abierta/limpia/Edit; autoTick/backgroundfalse, verificar estado final.
"""
if len(state.splitlines())>60:raise SystemExit('AI_STATE too long')
(root/'Docs/AI_STATE.md').write_text(state,encoding='utf-8')
p=root/'Docs/ENTREGA_MASTER_V5.md';s=p.read_text(encoding='utf-8')
s=s.replace('Cinco objetos iniciales añadidos; cuatro iconos originales de Blender y seis retratos de los modelos nuevos.','Siete objetos añadidos: cinco piezas de equipo y bastón/vendas iniciales por clase. Cuatro iconos de Blender, uno de bastón renderizado en Unity y seis retratos nuevos.')
s=s.replace('## Producción 3D comprobada','- Corregido el texto y kit inicial de nuevas partidas Chapter01: Mago con bastón y Monje con vendas; mismo bono de daño +1. Guardados con espada y escenas antiguas siguen válidos.\n## Producción 3D comprobada')
s=s.replace('- Las poses son renders nativos', '- Selección publicada y RTS: 33 aserciones aprobadas para las tres clases; [evidencia](../ProyectoRPGRTS/Logs/MasterV5/creation-rts-result.json). Capturas actualizadas tras corregir los kits.\n- Kits y compatibilidad de guardado: 27 aserciones aprobadas; [evidencia](../ProyectoRPGRTS/Logs/MasterV5/starter-gear-result.json).\n- Las poses son renders nativos')
s=s.replace('Regresión NUnit actual Chapter01Tests:', 'Regresión NUnit antes del último ajuste de IDs de kit: Chapter01Tests:')
s=s.replace('- Console no se borró.', '- Tras cambiar los IDs se repitieron 27 checks de kits, 64 de gameplay y 33 de selección/RTS; no la campaña completa.\n- Gestión NUnit: último intento 1/1 PASS, 63,63 s. Se conserva el intento fallido anterior (callback E sintético = 0). InputProbe recibió E correctamente; causa intermitente no confirmada, sin cambios del runtime para ocultarla.\n- Revisión final de assets: 9 variantes raciales válidas, tres elfos nuevos, cero scripts perdidos en raíces; escena principal abierta y limpia, mismo GUID. Comprobación estática del alcance: 124 entradas, 62 GUID, cero problemas; no implica auditoría global de referencias.\n- Console no se borró.')
p.write_text(s,encoding='utf-8')
p=root/'CHECKLIST.md';s=p.read_text(encoding='utf-8')
s=s.replace('campos aditivos, cinco objetos, cuatro iconos originales | 30 checks finales','campos aditivos, siete objetos, cuatro iconos Blender y uno Unity | 30 checks finales')
s=s.replace('| MV5-REG | En desarrollo | Unity6000.5.8f1/URP17.5.0; validación final y escena principal conservada | EquipmentLootTests9/9; Chapter01Tests4/4; gestión final/creación/RTS de tres clases todavía en cierre al añadir esta fila |','| MV5-REG | Completado y verificado dirigido; incidencia abierta | Unity6000.5.8f1/URP17.5.0; MAIN limpia/GUID conservado; nueve variantes válidas | Equipment9/9 y Chapter01 4/4 antes de kits; tras kits27+gameplay64+selector/RTS33PASS; gestión1/1PASS63,63s después de un fallo E sintético conservado. Sin suite global |')
s+='\n- MV5-KITS: Completado y verificado dirigido. ItemCatalog/DemoFlow/ProductionUiSkin: bastón Mago y vendas Monje solo en nuevas partidas Chapter01; bonus+1, IDs/guardados anteriores conservados. 27 checks +64 gameplay +33 selección/RTS.\n'
p.write_text(s,encoding='utf-8')
p=root/'REGISTRO_CAMBIOS.md';s=p.read_text(encoding='utf-8')
s+='\n### Cierre del checkpoint Master V5 (no cierre del megaprompt)\n- Kit inicial corregido: bastón Mago/vendas Monje en Chapter01, mismo +1daño; guardados viejos y otras escenas conservan IDs válidos. Icono de bastón renderizado en Unity;27checksPASS.\n- Repetición posterior:64gameplay y33selector/RTS para las tres clases PASS. No se repitió campaña completa tras este ajuste; NUnit previo Chapter01 4/4 y equipo9/9 se distinguen.\n- Gestión: último NUnit1/1PASS63,63s tras fallo callback E sintético; diagnóstico recibe E, causa intermitente abierta. No se modificaron controles para ocultar el fallo.\n- MAIN abierta/limpia, GUID conservado;9variantes raciales válidas/3elfos MasterV5/0scripts perdidos en raíces. Estático124entradas/62GUID/0problemas, alcance limitado.\n- Galería/informe/AI_STATE actualizados. Bloques C magos antiguos, D mundo/NPC y revisión humana continúan pendientes. Sin Git ni nueva build.\n'
p.write_text(s,encoding='utf-8')
p=root/'Docs/MASTER_V5_REVIEW.html';s=p.read_text(encoding='utf-8')
cards=[]
for cls,title in [('warrior','Guerrero'),('mage','Mago'),('monk','Monje')]:
 for base,caption in [('creation-elf-','Selección y kit de partida'),('rts-elf-','RTS: inicio real')]:
  suffix='-1366' if base=='creation-elf-' else ''
  rel=f'ProyectoRPGRTS/Logs/MasterV5/{base}{cls}{suffix}.png'
  if not (root/rel).exists():raise SystemExit('Missing screenshot '+rel)
  cards.append(f'<figure><a href="../{rel}" target="_blank"><img loading="lazy" src="../{rel}"></a><figcaption><b>{title}: {caption}</b><br>Captura real Unity; RTS corto, no se declara victoria.</figcaption></figure>')
if 'Selección y kit de partida' not in s:s=s.replace('</div></html>',''.join(cards)+'</div></html>')
p.write_text(s,encoding='utf-8')
print(json.dumps({'verified_results':expected,'state_lines':len(state.splitlines()),'gallery_images':len(re.findall(r'<img ',s))},ensure_ascii=False))
