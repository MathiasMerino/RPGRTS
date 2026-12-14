from pathlib import Path
root=Path.cwd();assert str(root).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
check="""

## Master V5.0 — interfaz y nuevos elfos · 2026-11-29
El megaprompt completo sigue **En desarrollo**. Historial anterior conservado.
| ID | Estado | Criterio de aceptación / archivos | Pruebas y límites |
|---|---|---|---|
| MV5-TUT | Completado y verificado dirigido | GuidedIntroduction: seis pasos; cofre no da progreso; madera/producción/entregas y acciones reales sí | 32 checks Play; no aprobación humana automática |
| MV5-KING | Completado y verificado dirigido | KingdomPanel.Contextual/Management08, WorldConstruction, PlayerCommands: selección lejana por clic, E cercano, gestión no modal; K560×396 | 101 checks, siete edificios, producción/recluta/comercio/save; fixture de progreso/recursos |
| MV5-HUD | Completado y verificado dirigido | ProductionResourceView, RegionalMiniMap/MiniMapTerrainSnapshot, CoreTacticalHud, HudHoverHint, UxExperienceView, KingdomManagementWorld | 23 mapa +12 revisión final; tres resoluciones; RTS iniciado, no victoria en estas comprobaciones |
| MV5-INV | Completado y verificado dirigido | ItemCatalog/PrototypeState/EquipmentOperations.Slots/ProgressionOperations/ProgressionInventoryView/ProductionUiSkin: ocho slots, campos aditivos, cinco objetos, cuatro iconos originales | 30 checks finales; arrastre/rechazo/cancelación/stats/persistencia/overflow real HUD720/768/1080; no nuevas mallas de armadura equipada |
| MV5-LOOT | Completado y verificado dirigido | EnemyLootRules/Operations/Presenter, ProductionPresentation/PrototypeSaveStore: cuatro encuentros finitos, probabilidades/pesos, bolsa física persistida | 29 checks finales: victoria real en fixture, E físico, bolsa llena, equipar y save-load; probabilidad garantizada solo en clon QA |
| MV5-ELF | Completado y verificado técnico | Tres elfos nuevos de Studio; prefabs MasterV5 y catálogo ClassVisualsClean; UV/PBR2K/Avatar54, escala1,86m | 321 checks de siete clips×13muestras +64 gameplay de tres clases; art y penetraciones humanas pendientes |
| MV5-BLENDER | Completado y verificado dirigido | Sources LocalProduction/MasterV5: unidades/transforms, pesos4, Tpose real, doubleSided fuente, mano Mago desde su original opuesta/UV; HumanoidStaffGrip | Renders Unity comparativos/poses; Guerrero28k/Mago24.115k/Monje25.998k; no nuevos clips de pago ni agacharse dedicado |
| MV5-CREDITS | Completado y registrado | Tools/MasterV5/elf-production-plan.json:18 tareas SUCCESS;3 generaciones/remesh/texturas/PBR/rig/export;0regeneraciones | ≈180créditos DOCUMENTALES de330orientativos; cargo real no consultable; saldo inicial1240 aportado por usuario, sin compras |
| MV5-REG | En desarrollo | Unity6000.5.8f1/URP17.5.0; validación final y escena principal conservada | EquipmentLootTests9/9; Chapter01Tests4/4; gestión final/creación/RTS de tres clases todavía en cierre al añadir esta fila |
| MV5-GEAR-REST | En desarrollo | Conservar magos humano/enano/orco y candidatos de capa rechazados; completar su arma modular antes de bloque D | Nuevo Mago elfo tiene bastón modular probado; no se declara la misma corrección en los antiguos |
| MV5-WORLD | Pendiente | Bloque D: arquitectura/NPC y revisión específica enanos/orcos; reutilizar sin regenerar lo funcional | Sin autorías nuevas de mundo en este hito |
| MV5-HUM | Pendiente | Revisión artística y de gameplay humana; Docs/ENTREGA_MASTER_V5.md y MASTER_V5_REVIEW.html | No marcar completada mediante compilación, muestras de animación o QA automática |
"""
log="""

## Master V5.0 — hito de interfaz, botín y tres elfos nuevos · 2026-11-29
- Guía de seis pasos con recursos reales; cofre ya no progresa. Reino compacto, gestión no modal por edificio y cinco indicadores. Minimap URP en caché y contexto de defensa corregido; iniciativa evita su área.
- Ocho ranuras mediante enum append-only/campos aditivos, conservando equipo anterior y bolsa8. Cinco objetos iniciales, cuatro iconos originales de Blender, arrastre/venta/stats/save. Botín finito configurable sobre victorias RPG reales, con E, validación de espacio y posición/recogida persistidas.
- Tres elfos de Studio totalmente nuevos, integrados en el catálogo tras321checks de poses y64de gameplay privado. Guerrero28k/Mago24.115k/Monje25.998k; UV/PBR2K/Humanoid54,1.86m. Seis retratos nuevos para selección/HUD.
- Blender recupera unidades/transforms/4pesos y Tpose real. El GLB exigía doubleSided; materiales URP corregidos. Bastón fusionado de Mago retirado, mano reparada con original opuesta y UV/pesos conservados; HumanoidStaffGrip impide inversión del bastón modular. No nuevos movimientos de pago.
- Tripo:18tareas SUCCESS,3modelos/3remesh/3texturas/3PBR/3rig/3export;≈180créditos DOCUMENTALES. Saldo1240 aportado por el usuario; cargo real/saldo posterior no consultables. No compras, API comercial ni regeneraciones.
- Pruebas finales al registrar:101contexto+32tutorial+23mapa+30inventario+29loot+321poses+64gameplay+12revisión RPG/RTS, separadas por bloque y fixture. NUnit9/9equipo y4/4capítulo; cierre gestión/creación/RTS aún en curso. No sumar reintentos ni datos históricos V6.
- Fallos de QA iniciales retenidos: escala de FBX, orientación, Apose, material de una cara, bastón fusionado y texto de ayuda recortado; corregidos antes de la publicación. ConstructionPreview.Dispose tolera objetos destruidos al cerrar Play. Fuentes/ZIP, gameplay y archivos de escenas originales preservados.
- Pendientes explícitos: magos humano/enano/orco con bastón de espalda, bloque D de mundo/NPC y aceptación humana. Hito entregable no equivale a terminar todo MasterV5. Evidencia/galería en Docs/ENTREGA_MASTER_V5.md y MASTER_V5_REVIEW.html.
- Backups puntuales con.meta; sin Git ni nueva build. Dependencia HTTP2 pequeña aislada en LocalTools/TripoHttp para descargar entregas oficiales; sin cambios globales de Python/Unity.
"""
for filename,text in [('CHECKLIST.md',check),('REGISTRO_CAMBIOS.md',log)]:
 p=root/filename
 if 'Master V5.0 —' in p.read_bytes()[-20000:].decode('utf-8',errors='ignore'):raise RuntimeError('Checkpoint already registered; targeted update only')
 with p.open('a',encoding='utf-8') as f:f.write(text)
p=root/'Docs/ENTREGA_MASTER_V5.md';s=p.read_text(encoding='utf-8').replace('Regresión NUnit final del Capítulo I: en curso al crear este documento; consultar cierre inferior y AI_STATE. EquipmentLootTests: 9/9, 2,95 s.','Regresión NUnit actual Chapter01Tests: 4/4 aprobadas (tres clases, ruta de negociación/reintento y llegada). EquipmentLootTests: 9/9, 2,95 s. No suite global.')
p.write_text(s,encoding='utf-8')
print('Checklist y registro anexados sin sustituir el historial')
