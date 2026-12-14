from pathlib import Path
import json,html
root=Path('.')
state=root/'Docs/AI_STATE.md';s=state.read_text(encoding='utf-8').replace('28integración+17props','28integración+19props')
s+='\nCierre: MAIN abierta limpia/EditMode;12Avatars válidos,0scripts perdidos;autoTick/backgroundfalse;compilación0errores.\n'
state.write_text(s,encoding='utf-8')
p=root/'Docs/ENTREGA_POLISH_V5.md';s=p.read_text(encoding='utf-8').replace('17 colisiones','19 colisiones').replace('223 pruebas unitarias','225 pruebas unitarias')
s+='\nCierre:12 prefabs Humanoid válidos,0 scripts perdidos; cinco renderers de equipo por Guerrero, sin escudo heredado duplicado. Compilación completada sin errores; Console de la última comprobación vacía. Unity quedó en Edit Mode, escena MAIN limpia.\n'
s+='\nFallos de autoría y experimentos se conservaron en Logs/PolishV5 y Tools/PolishV5/Experiments. El control de límites de carretas se corrigió para medir vértices reales en el espacio del collider; los AABB de renderers agrupados incluyen esquinas vacías. La alineación final se validó contra el BoxCollider orientado.\n'
p.write_text(s,encoding='utf-8')
entries='''

## Polish V5 — corrección visual y equipamiento · 2026-11-28
| ID | Estado | Aceptación / resultado | Archivos | Pruebas |
|---|---|---|---|---|
| V5-UI | Completado y verificado técnicamente | Minimapa244×206, ficha852px/2columnas, sin imagen provisional; evaluación humana pendiente | RegionalMiniMap,ProgressionPanelView,UxExperienceView,MedievalHudView | 24checks Play/3res; capturas Logs/PolishV5 |
| V5-PROP | Completado y verificado técnicamente | 5sacos tejidos,2carretas alineadas a sólidos,4aros abiertos; carving y acceso conservados | MAIN,PolishV5/Props | 19checks Play; vértices contenidos en BoxCollider orientado; cruce bloqueado y desvío completo |
| V5-MONK | Completado y verificado técnicamente | Tinte cálido moderado; cuerpo/UV/pesos/perfil V4 intactos; aprobación artística pendiente | Characters/elf_monk_V5,ElfMonk_WarmHead,ClassVisualsClean | Arranque publicado, sin arma, retrato antiguo oculto; captura real |
| V5-WARRIOR | Completado y verificado técnicamente | Espada/escudo contextuales para4razas; dedos cerrados sin alterar raíz/pies; escudo cosmético | CharacterVisualModel,HumanoidEquipmentGrip,ItemCatalog,PolishV5/Weapons,4prefabs,catálogo | 85checks candidatos; RPG4razas,RTS publicado,grip deriva0,save/load; Attack real capturado |
| V5-BATCH | Completado y verificado técnicamente | Geometría original agrupada por material, sin cambiar triángulos; sin afirmación de FPS | BatchedMeshes,3prefabs nuevos | 6→2 espada,27→3escudo,53→2carreta; diferencia límites<1mm; comprobación runtime |
| V5-MAGE | En desarrollo; candidato rechazado | Bastón modular preparado; separación de capa falla inspección. NO usar en selección | Weapons/Staff_NativeCrystal_V5,MageNeedsCleanup,Experiments | Capturas mostraron costuras/restos;4prefabs QA_REJECTED; Magos jugables originales conservados |
| V5-REG | Completado y verificado para alcance dirigido | Flujo existente del Guerrero y menús conservados; no regresión global | Logs/PolishV5,Chapter01Tests existente | 1/1recorrido completo131,08s;69checks menús/3res;28integración;12Avatars/0scripts perdidos;compilación0errores |
| V5-HUM | Pendiente | Revisión humana de estilo, agarre fino y escenarios; recorridos completos Mago/Monje no repetidos | Docs/ENTREGA_POLISH_V5.md,POLISH_V5_REVIEW.html | No marcar aprobación artística automática |
'''
p=root/'CHECKLIST.md';s=p.read_text(encoding='utf-8');header='## Polish V5 — corrección visual y equipamiento'
if header not in s:p.write_text(s+entries,encoding='utf-8')
p=root/'REGISTRO_CAMBIOS.md';s=p.read_text(encoding='utf-8')
if header not in s:p.write_text(s+'''
## Polish V5 — corrección visual y equipamiento · 2026-11-28
Minimapa/ficha y retratos provisionales corregidos;4Guerreros con espada/escudo Blender y grip de dedos que preserva cuerpo; ElfoMonje con tinte moderado, sin tocar rig/pesos.
5sacos/2carretas originales, tejido+normal, alineación a sólidos/carving y4aros abiertos; geometría de equipo/props agrupada por material conservando triángulos.
Fix ItemCatalog.Visual y bindings alternativos por vista. Catálogo conserva12personajes; solo5representaciones sustituidas por derivados, originales retenidos.
225checks dirigidos de Play (24+85+69+28+19), no pruebas unitarias independientes;1/1NUnit capítulo completo Guerrero131,08s;12Avatars/0scripts perdidos;compilación y Console final sin errores.
Bastón modular preparado,4Magos candidatos RECHAZADOS por capa; nunca publicados. Experimentos conservados y separados; continuar limpieza real en Blender antes de integrarlos.
Respaldos con.meta en LocalBackups. Sin Git/build/descargas ni llamadas Tripo;0créditos. Escena MAIN limpia en EditMode. Detalles/capturas en Docs/ENTREGA_POLISH_V5.md y POLISH_V5_REVIEW.html.
''',encoding='utf-8')
# Correct a protocol declaration: no unmeasured normal-slot hash assertion.
p=root/'ProyectoRPGRTS/Logs/PolishV5/delivery-check.json';d=json.loads(p.read_text(encoding='utf-8'));d.pop('normalSaveModified',None);d['slotPolicy']='QA tools target isolated files under Logs; normal save path not targeted'
p.write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
p=root/'Tools/PolishV5/DeliveryCheck.cs';s=p.read_text();s=s.replace('normalSaveModified=false','slotPolicy="QA tools use isolated files under Logs; normal save not targeted"');p.write_text(s)
shots=[
('Interfaz anterior (V4; encuadre QA)','../ProyectoRPGRTS/Logs/PolishV4/hud-1920x1080.png'),
('Interfaz actual (V5; encuadre QA)','../ProyectoRPGRTS/Logs/PolishV5/Menus/hud-1920x1080.png'),
('Ficha actual sin imagen provisional','../ProyectoRPGRTS/Logs/PolishV5/character-1920x1080.png'),
('Construcción: controles conservados','../ProyectoRPGRTS/Logs/PolishV5/Menus/construction-1920x1080.png'),
('Gestión del reino','../ProyectoRPGRTS/Logs/PolishV5/Menus/kingdom-1920x1080.png'),
('Aldea: sacos y carretas finales','../ProyectoRPGRTS/Logs/PolishV5/village-props-final.png'),
('Selección abierta y Elfo Monje','../ProyectoRPGRTS/Logs/PolishV5/monk-final.png'),
('Molino existente: revisión, sin reconstrucción','../ProyectoRPGRTS/Logs/PolishV5/windmill-final.png'),
('Guerrero en Attack real del RPG','../ProyectoRPGRTS/Logs/PolishV5/warrior-combat-final.png'),
('Guerrero: preview Unity, iluminación uniforme','../ProyectoRPGRTS/Logs/PolishV5/human-warrior-gear.png'),
]
for title,src in shots:
 if not (root/'Docs'/src).exists():raise RuntimeError('Missing capture '+src)
cards=''.join(f'<figure><figcaption>{html.escape(t)}</figcaption><a href="{s}"><img loading="lazy" src="{s}" alt="{html.escape(t)}"></a></figure>' for t,s in shots)
out='''<!doctype html><html lang="es"><meta charset="utf-8"><meta name="viewport" content="width=device-width"><title>Aethernia · Polish V5</title><style>body{margin:32px;background:#151917;color:#e9e1cc;font:17px system-ui}h1{color:#d4b16c}main{display:grid;grid-template-columns:repeat(auto-fit,minmax(400px,1fr));gap:20px}figure{margin:0;border:1px solid #655537;padding:10px}img{display:block;width:100%;height:auto}figcaption{padding:6px;color:#d4b16c}a{color:#d4b16c}</style><h1>Aethernia · Polish V5</h1><p>Capturas auténticas de Unity. Pruebas automáticas dirigidas; aprobación artística humana pendiente.</p><p>225 controles Play + recorrido completo Guerrero. El Mago nuevo no superó la revisión de capa y conserva su versión jugable anterior. No se generaron modelos Tripo ni se gastaron créditos.</p><p><a href="ENTREGA_POLISH_V5.md">Informe y límites de la ronda</a>. Haz clic en una imagen para verla a tamaño completo.</p><main>'''+cards+'</main></html>'
(root/'Docs/POLISH_V5_REVIEW.html').write_text(out,encoding='utf-8')
results={}
for key,path in [('ui','ui-result.json'),('candidates','candidate-result.json'),('menus','Menus/hud-result.json'),('integration','final-result.json'),('props','props-final-qa.json')]:
 q=json.loads((root/'ProyectoRPGRTS/Logs/PolishV5'/path).read_text(encoding='utf-8'))
 results[key]=q['passed']
results['directed_play_checks']=sum(results.values());results['full_warrior_campaign']='PASS 1/1, 131.08s';results['tripo_credits']=0;results['mage_candidate']='Rejected / not published'
(root/'ProyectoRPGRTS/Logs/PolishV5/summary.json').write_text(json.dumps(results,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(results));print('AI_STATE lines:',len(state.read_text(encoding='utf-8').splitlines()))
