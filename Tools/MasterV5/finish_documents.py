from pathlib import Path
import html,json
root=Path.cwd();assert str(root).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
logs=root/'ProyectoRPGRTS/Logs/MasterV5'
blocks=[('context-result.json','Gestión contextual'),('tutorial-result.json','Tutorial'),('map-result.json','Minimapa'),('inventory-extended-result.json','Inventario'),('enemy-loot-result.json','Botín'),('elf-final-studio-result.json','Poses de elfos'),('elf-three-gameplay-result.json','Gameplay de elfos'),('final-review-result.json','Revisión RPG/RTS')]
rows=[]
for f,title in blocks:
 d=json.loads((logs/f).read_text(encoding='utf-8'));rows.append((title,d['passed'],f))
report="""# Master V5.0 — hito de interfaz, botín y nuevos elfos
Fecha: 2026-11-29. Trabajo local Desktop, sin Git. **El megaprompt completo sigue en desarrollo.**
Escena: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
Abrir Tools > Aethernia > Open Chapter I Gameplay y pulsar Play. K: resumen; clic en edificio propio: gestión; I: inventario; E: botín.
## Implementado
- Tutorial de seis pasos: cofres ya no dan progreso; recursos, construcción, combate y selección de edificio se verifican con eventos reales.
- Reino compacto; gestión contextual no modal de Centro, producción, trabajadores, reclutas, comercio y servicios. Conserva los costes y las restricciones.
- Cabecera de cinco indicadores, minimapa con terreno URP en caché, foco de cámara sin órdenes RTS, iniciativa separada, descanso y avisos compactos.
- Ocho ranuras reales: arma, armadura, accesorio, talismán, escudo, casco, guantes y botas. Arrastre, rechazo, atributos, venta protegida y guardado aditivo; capacidad original de ocho unidades incluye el equipo.
- Cinco objetos iniciales añadidos; cuatro iconos originales de Blender y seis retratos de los modelos nuevos. Armaduras/casco/guantes/botas todavía no sustituyen la geometría vestida del personaje.
- Cuatro encuentros RPG finitos con probabilidades y pesos configurables. Bolsa física, E para recoger, rechazo por falta de espacio, posición y recogida persistidas. Un solo objeto por encuentro; el resultado vacío también se guarda.
- Tres elfos completamente nuevos de Studio, integrados tras QA. Otras razas y modelos anteriores se conservan; las variantes descartadas no están en el catálogo activo.
## Producción 3D comprobada
- Guerrero: 28.000 triángulos; Mago: 24.115; Monje: 25.998. Escala de bind 1,86 m, UV, mapas PBR 2K y Avatar Humanoid con 54 correspondencias sobre 67 huesos.
- Blender: transforms aplicados/unidades FBX, cuatro influencias normalizadas; poses T reales de Mago/Monje, soldadura de coincidencias y UV conservadas. El GLB declara tela de doble cara: configuración recuperada en URP.
- El Mago salió con bastón fusionado pese al prompt. Se retiraron 826 vértices del prop; su mano se reparó desde la mano opuesta del mismo modelo, conservando UV/pesos. Bastón modular existente y HumanoidStaffGrip evitan inversión de la vara durante lanzamiento.
- Guerrero usa espada/escudo contextuales y Monje permanece desarmado. Las animaciones existentes se reutilizan; no se generaron movimientos de pago. No existe un nuevo clip dedicado de agacharse.
- Tripo: 18 operaciones exitosas, tres por cada etapa generación/remesh/textura/PBR/rig/export. Estimación documental ≈180 créditos; cargo real y saldo posterior no consultables. Saldo inicial 1240 comunicado por el usuario. No compras, API comercial ni regeneraciones.
- Recibos sin URLs firmadas: Tools/MasterV5/elf-production-plan.json. Originales/ZIP/.blend en LocalProduction/MasterV5; candidatos Unity en Assets/LocalOnly/Tripo/MasterV5.
## Pruebas reales
"""
for title,n,file in rows:report+=f"- {title}: {n} aserciones dirigidas aprobadas; [evidencia](../ProyectoRPGRTS/Logs/MasterV5/{file}).\n"
report+="""- Las poses son renders nativos de Unity con 13 muestras por cada uno de siete clips y comparación con humanos bajo igual cámara, iluminación y escala. No equivalen a una aprobación artística humana.
- Las rutas privadas preparan hechos/recursos cuando corresponde: los informes JSON detallan sus fixtures. La prueba de botín utiliza victoria real, enemigo de prueba y configuración clonada de probabilidad 1; no demuestra la distribución estadística predeterminada.
- Pruebas históricas V6 y pasadas fallidas/iniciales se conservan sin sumarlas. El recorte de ayuda del inventario fue detectado al corregir el alcance de la auditoría y verificado después.
- Regresión NUnit final del Capítulo I: en curso al crear este documento; consultar cierre inferior y AI_STATE. EquipmentLootTests: 9/9, 2,95 s.
- Console no se borró. Desde cursor327, última pasada de UI/inventario/botín/RPG/RTS: cero errores nuevos. Hay errores históricos de QA y una llamada CLI inválida conservados.
## Pendientes
- Bastón modular de los magos humano/enano/orco: conservar originales; no publicar los antiguos candidatos con capa dañada.
- Mejoras arquitectónicas y revisión específica de NPC/enanos/orcos del bloque D. No se han regenerado esos recursos.
- Aceptación artística humana, inspección de todas las penetraciones de tela y perfilado de una batalla larga. No se declara la calidad comercial final ni una regresión global.
- La integración nueva no modifica el archivo de la escena principal, las escenas Production2, misiones, controladores RPG/RTS ni los originales Tripo.
## Revisión visual
Abrir [galería local](MASTER_V5_REVIEW.html). Imágenes de Unity; los iconos de inventario se renderizaron en Blender.
Respaldo con .meta en LocalBackups, incluidos catálogo activo, código y documentación. Sin nueva build Windows al no haberse solicitado en esta fase.
"""
(root/'Docs/ENTREGA_MASTER_V5.md').write_text(report,encoding='utf-8')
cards=[]
def card(title,relative,note=''):
 path=root/relative
 if path.exists():cards.append(f'<figure><a href="../{html.escape(relative)}" target="_blank"><img loading="lazy" src="../{html.escape(relative)}"></a><figcaption><b>{html.escape(title)}</b><br>{html.escape(note)}</figcaption></figure>')
card('Antes: inventario de tres ranuras','ProyectoRPGRTS/Logs/VisualProduction06/inventory-equipped-1366.png','Captura histórica V6; no prueba nueva.')
card('Después: ocho ranuras','ProyectoRPGRTS/Logs/MasterV5/inventory-eight-1366.png','Última pasada: 1366 × 768.')
card('Resumen estratégico compacto','ProyectoRPGRTS/Logs/MasterV5/strategic-1366.png','K conserva la información; las acciones están en el mundo.')
card('Granja: gestión contextual','ProyectoRPGRTS/Logs/MasterV5/context-farm-1366.png','Producción y trabajadores existentes.')
card('Cuartel: reclutamiento','ProyectoRPGRTS/Logs/MasterV5/context-barracks-1366.png','Costes y restricciones originales.')
card('Tutorial real de recursos','ProyectoRPGRTS/Logs/MasterV5/tutorial-resources-1366.png','Abrir cofres no avanza este paso.')
for cls,title in [('warrior','Guerrero'),('mage','Mago'),('monk','Monje')]:
 card(title+': humano y elfo nuevo','ProyectoRPGRTS/Logs/MasterV5/studio-final-compare-'+cls+'.png','Render nativo Unity con cámara y luces compartidas.')
 card(title+': pose de ataque','ProyectoRPGRTS/Logs/MasterV5/studio-final-elf-'+cls+'-Attack.png','Clip existente muestreado; no captura manual.')
 card(title+': correr','ProyectoRPGRTS/Logs/MasterV5/studio-final-elf-'+cls+'-Run.png','Rig real, pose T corregida donde correspondía.')
 card(title+': caída','ProyectoRPGRTS/Logs/MasterV5/studio-final-elf-'+cls+'-Defeat.png','Revisión humana aún pendiente.')
card('Botín físico tras una victoria','ProyectoRPGRTS/Logs/MasterV5/enemy-loot-physical.png','Escenario QA controlado; se prueba recogida mediante E.')
card('RPG y cuadrícula','ProyectoRPGRTS/Logs/MasterV5/rpg-ui-1366.png','Captura de Play; reglas existentes.')
card('RTS y minimapa','ProyectoRPGRTS/Logs/MasterV5/rts-ui-1366.png','Prueba de inicio y encuadre, no victoria.')
page='''<!doctype html><html lang="es"><meta charset="utf-8"><title>Aethernia · Master V5</title><style>body{background:#141918;color:#ded6be;font:16px system-ui;margin:30px auto;max-width:1400px;padding:0 18px}h1,h2{color:#cbaa6d}a{color:#d5b87a}.grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(390px,1fr));gap:22px}figure{margin:0;background:#202825;border:1px solid #695735;padding:10px}img{display:block;width:100%;height:380px;object-fit:contain;background:#111}figcaption{padding:12px;line-height:1.5}.notice{padding:18px;border:1px solid #8a7044;background:#242a24}</style><h1>Crónicas de Aethernia · Master V5</h1><p class="notice">Hito de interfaz y personajes nuevos. El megaprompt completo sigue en desarrollo. Aprobación artística humana pendiente. <a href="ENTREGA_MASTER_V5.md">Informe y límites de las pruebas</a>.</p><p>Las comparaciones de personajes son renders reales de Unity bajo cámara y luces compartidas. Las capturas de gameplay están identificadas por separado. Pulsa una imagen para verla completa.</p><div class="grid">'''+''.join(cards)+'</div></html>'
(root/'Docs/MASTER_V5_REVIEW.html').write_text(page,encoding='utf-8')
print(json.dumps({'document_lines':len(report.splitlines()),'gallery_images':len(cards),'blocks':rows},ensure_ascii=False))
