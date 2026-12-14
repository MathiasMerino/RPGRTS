from pathlib import Path
import json,hashlib
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd()==root
report=root/'ProyectoRPGRTS/Logs/VisualProduction06'
results={}
for key,path in [('inventory','inventory-result.json'),('combat','combat-ui-result.json'),('characters','characters-result.json'),('journal','journal-result.json'),('construction','Construction/hud-result.json'),('final','final-review-result.json')]:
 data=json.loads((report/path).read_text(encoding='utf-8'));results[key]=data['passed']
campaign=json.loads((report/'campaign-test.json').read_text(encoding='utf-8'))
assert campaign['status']=='completed' and campaign['summary']['failed']==0 and campaign['summary']['passed']==1
main='ProyectoRPGRTS/Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity'
prior=root/'LocalBackups/20261129T005937Z-manual-bf324d'/f'{main}.meta'
assert prior.read_bytes()==(root/f'{main}.meta').read_bytes()
base=root/'ProyectoRPGRTS/Assets/LocalOnly/Production06'
missing=[str(p.relative_to(root)) for p in base.rglob('*') if p.is_file() and p.suffix!='.meta' and not Path(str(p)+'.meta').exists()]
assert not missing,missing
summary={'checks':results,'total_directed_assertions':sum(results.values()),'nunit':campaign,'main_guid_meta_unchanged':True,'new_assets_missing_meta':missing,'human_review':'pending','windows_player_profile':'not_run'}
(report/'validation-summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')
p=root/'Docs/AI_STATE.md';s=p.read_text(encoding='utf-8')
s=s.replace('Regresión de campaña NUEVA aún pendiente; PASS131s de V5 es histórico.','NUnit actual:1/1 WarriorCompletesFiveMissions PASS131,19s; RPG/RTS/misiones/obra/recluta/save-load.')
s=s.replace('Siguiente: revisar frente anatómico del talismán, campaña Guerrero completa y cierre de assets/capturas.','Final12checks: cuadrícula por botón, foco real del minimapa sin órdenes, save-load y1AudioDirector.')
s=s.replace('Editor en Play de QA privado al checkpoint; devolver MAIN limpia/Edit y autoTick/backgroundfalse al cerrar.','Cierre en verificación: MAIN/Edit; devolver autoTick/backgroundfalse. Ver entrega y galería VisualProduction06.')
s=s.replace('Personajes145checks/12variantes: Avatar, accesorio, ataque solicitado, movimiento y guardado.','Personajes145checks/12variantes: Avatar, accesorio sobre torso anatómico, ataque solicitado/movimiento/save.')
s=s.replace('Evidencias Logs/VisualProduction06; scripts Tools/VisualProduction06. No sumar reintentos.','304aserciones dirigidas, sin sumar reintentos; Logs/VisualProduction06; Tools/VisualProduction06.')
s=s.replace('## Tripo / pendientes inmediatos','## Tripo / siguiente bloque')
s=s.replace('Pendientes: Mago modular, más ranuras, drops generales, arquitectura/LOD y perfilado Windows.','Siguiente: Mago modular y más equipo/drops; arquitectura/LOD/perfilado Windows y revisión humana pendientes.')
p.write_text(s,encoding='utf-8')
p=root/'Docs/ENTREGA_VISUAL_PRODUCTION_06.md';s=p.read_text(encoding='utf-8').replace('(292aserciones, no292tests independientes)','y revisión final12 (304aserciones, no304tests independientes)')
s=s.replace('La regresión de campaña se registra en campaign-test.json al finalizar.','Regresión actual:1/1 Chapter01Tests.WarriorCompletesFiveMissions PASS131,19s: misiones, RPG, territorio, construcción/producción/reclutamiento, RTS y save-load. campaign-test.json conserva el resultado.')
s+='\nArchivos principales: UI/ProductionUiSkin,ProgressionInventoryView,InventoryDragHandle,CoreTacticalHud,TacticalCommandBadge,ProductionJournalView,ProductionResourceView,ProductionRtsSelectionView; Presentation/ProductionPresentation; DemoWidgets,Aethernia21Skin,UxExperienceView,DemoSettlementPanel.Catalog; RegionalMiniMap/RegionalMapView e InteractionPoint. MAIN añade un adaptador de presentación conservando GUID. Carpeta Assets/LocalOnly/Production06 y herramientas Tools/VisualProduction06.\n'
p.write_text(s,encoding='utf-8')
checklist="""

## VisualProduction06 — interfaz y producción gráfica · 2026-11-29
| ID | Estado | Aceptación / archivos / evidencia |
|---|---|---|
| VP6-UI | Completado y verificado dirigido | Skin propio compartido; ProductionUiSkin/DemoWidgets/Aethernia21Skin;53sprites y revisión720/768/1080 según panel. No aceptación artística automática. |
| VP6-INV | Completado y verificado en3ranuras | ProgressionInventoryView/InventoryDragHandle: arrastre bolsa-equipo, rechazo, cancelación, stats y persistencia;26checks Play. Capacidad8 original incluye equipo. |
| VP6-ART | Completado y verificado técnico |1talismán Tripo PBR/Blender11cm5912tri;10props para renders;16iconos/24retratos/8miniaturas/5skin; Production06.12prefabs/19materiales URP/0scripts perdidos en prefabs nuevos,12Avatars válidos. |
| VP6-GEAR | Completado y verificado dirigido | ProductionPresentation: socket anatómico sobre torso, escala normalizada y materiales compartidos;145checks/12variantes con movimiento y ataque solicitado. No certifica nuevamente todos los pesos originales. |
| VP6-LOOT | Completado como semilla | Bolsa física de recompensa existente del guardián;2espacios, recogida única, UI/equipo y guardado.26checks de inventario incluyen rechazo sin coste. No drop general por cada enemigo. |
| VP6-HUD | Completado y verificado dirigido | CoreTacticalHud/TacticalCommandBadge/UxExperienceView, recursos/selección RTS, RegionalMiniMap/View;33checks UI+12finales, tres resoluciones. Minimap centra cámara sin órdenes ni viaje durante RTS. |
| VP6-JOURNAL | Completado y verificado dirigido | ProductionJournalView lee Chapter01Log:6páginas, no mutación, cambio de panel y guardado;19checks1080/768. No recorrido humano de todas las páginas activas. |
| VP6-BUILD | Completado y verificado dirigido | Miniaturas de8prefabs en DemoSettlementPanel.Catalog;69checks:2obras físicas, menús3res y save-load, fixture privado. |
| VP6-REG | Completado y verificado para alcance |304aserciones Play dirigidas únicas en última pasada por bloque;1/1NUnit capítulo completo Guerrero131,19s PASS. Compilación final sin errores; MAIN/GUID conservados; no suite global ni nuevas rutas completas Mago/Monje. |
| VP6-NEXT | Pendiente | Mago modular aprobado visualmente, ranuras adicionales/drops generales, arquitectura y perfilado Player Windows. Sin generar duplicados ni publicar candidatos rechazados. |
| VP6-HUM | Pendiente | Aceptación artística y recorrido humano; Docs/VISUAL_PRODUCTION_06_REVIEW.html e informe ENTREGA_VISUAL_PRODUCTION_06.md. |
"""
log="""

## VisualProduction06 — interfaz unificada y producción gráfica local · 2026-11-29
- Skin de carbón/bronce, inventario3ranuras con bolsa/arrastre y detalle, retratos reales, recursos, presupuesto de combate, selección RTS/minimapa y diario por misiones. Costes, estadísticas base, formato de guardado y reglas RPG/RTS conservados.
- Producción:1talismán Tripo PBR revisado en Blender/11cm5912tri;10props originales para renders;53sprites(16iconos,24retratos,8miniaturas,5skin). Prefabs/materiales en LocalOnly/Production06; fuentes originales/ZIP/.blend fuera de Assets. No regeneraciones de personajes/edificios.
- Accesorio sigue torso Humanoid y superficie de la ropa. Bolsa física conecta recompensa existente de mazmorra, espacio y recogida única. No nuevo drop general por enemigo.
- Correcciones verificadas: gamma de capturas RGBA, orientación/escala FBX, ranuras vacías, tildes mixtas y recortes RTS/cuadrícula. Errores iniciales de arneses y CS1503 de Window.transform corregidos; rastro retenido. No se borró Console.
-304aserciones dirigidas de Play:26inventario+33combate/UI+145personajes+19diario+69construcción+12finales.1/1NUnit actual WarriorCompletesFiveMissions PASS131,19s. No sumar reintentos ni presentar como regresión global/aprobación humana.
- MAIN/GUID conservados, un adaptador añadido;12Avatars válidos,12prefabs nuevos sin scripts perdidos,19materiales URP. Sin Git/build/instalaciones. Estimación Tripo≈30créditos, cargo/saldo real no consultables;1generación+1exportación del mismo modelo.
- Pendientes: Mago modular/capa, ranuras extra, drops generales, arquitectura/perfilado Windows y aprobación humana. Entrega/capturas en Docs/ENTREGA_VISUAL_PRODUCTION_06.md y galería local. AI_STATE actualizado, respaldos con.meta en LocalBackups.
"""
for name,addition,marker in [('CHECKLIST.md',checklist,'## VisualProduction06'),('REGISTRO_CAMBIOS.md',log,'## VisualProduction06')]:
 p=root/name;s=p.read_text(encoding='utf-8-sig')
 assert marker not in s,'Already recorded'
 with p.open('a',encoding='utf-8',newline='\n') as f:f.write(addition)
print(json.dumps({'checks':results,'total':sum(results.values()),'campaign_pass':1,'campaign_seconds':campaign['duration'],'missing_meta':len(missing),'main_meta_identical':True,'state_lines':len((root/'Docs/AI_STATE.md').read_text(encoding='utf-8').splitlines())}))
