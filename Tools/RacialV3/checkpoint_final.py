import json,html
from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
assert Path.cwd().resolve()==r
e=r/'ProyectoRPGRTS/Logs/RacialV3'
result=json.loads((e/'BuildingsFinal/buildings-gameplay-result.json').read_text(encoding='utf8'))
assert result['passed']==124 and result['buildingTypes']==6
assert not any(l.startswith('FAIL') for l in (e/'BuildingsFinal/buildings-checks.txt').read_text().splitlines())
p=r/'Docs/AI_STATE.md'
s=p.read_text(encoding='utf8')
s=s.replace('Guerreros elfo/enano/orco: humano provisional explícito; no publicar candidatos incompletos.','Guerreros raciales sustituidos por candidatos básicos validados; humanos originales conservados.')
s=s.replace('RTS suelo físico/preflight atómico; barra inferior,7tarjetas construcción/minimapa/tutorial.','RTS suelo físico/preflight atómico; barra inferior,8tarjetas construcción/minimapa/tutorial.')
s=s.split('## Siguiente bloque')[0]
s+='''## Estructuras — hito básico integrado (27/11)
6roles: Ayuntamiento,Cuartel,Granja,Aserradero(workshop),Herrería(smithy),Almacén; vivienda/empalizada conservadas.
ProductionFastRacialV3:Smithy/base-mejorada,yunque original,módulos piedra/estandartes reutilizados.
Settlement.asset y KingdomVisualLibrary compartidos;8scripts acotados y test de biblioteca actualizado.
Herrería usa recetas/costes existentes; taller sigue válido. Forja ahora disponible también en territorio propio.
Ayuntamiento/Cuartel:3niveles VISUALES; BuildingRecord1–2 y Kingdom.Level3 existentes, sin nuevo schema.
124/124 checks Play finales:colocación/coste/cancelación/colisión/NavMesh,carga física,forjaUI,reclutas,tiers,save/load.
15/15 NUnit dirigidas (4Evolution+6Foundation+5Settlement); no regresión completa.
Logs/RacialV3/BuildingsFinal conserva pasada limpia/capturas; intentos previos/fixture incompleto y runner interrumpido preservados.
Galería:Docs/RACIAL_V3_FAST_REVIEW.html; AI_STATE/ledger/checklist/registro actualizados. Sin Git/nueva build.
Siguiente: revisión humana de9personajes/arquitectura básica; pulido avanzado pendiente, no más generaciones automáticas.
'''
assert len(s.splitlines())<=65
p.write_text(s,encoding='utf8')
p=r/'Docs/RACIAL_V3_PRODUCTION.json'
j=json.loads(p.read_text(encoding='utf8'))
j.update(status='Hito básico integrado:9combinaciones jugables,3rigs y6edificios; revisión humana/pulido pendientes',next='Revisión humana y pulido visual avanzado; no nuevas generaciones automáticas')
j['buildings']={'roles':['townhall','barracks','farm','workshop','smithy','warehouse'],'existingHouseAndPalisadePreserved':True,'townhallAndBarracksVisualTiers':3,'persistedBuildingLevels':[1,2],'kingdomLevel3Existing':True,'newMaterialsOrTextures':False,'newPaidGenerations':0,'source':'Production2/ArtEnv01/VisualIntegration07, existing models/materials reused; original modular anvil','mainSceneRewritten':False}
j['tests'].update(buildingsFinalPlayChecks=124,nunitDirectedPassed=15,nunitDirectedFailed=0,metadataScope='ProductionFastRacialV3 PASS_STATIC;13externalGUIDs outside scope not judged missing',buildingEvidence='ProyectoRPGRTS/Logs/RacialV3/BuildingsFinal',historicalFailures='Old QA used wrong button hierarchy then incomplete campaign fixture (arrival fact); corrected final clean run124/124. Overlapping NUnit launch interrupted; logs retained,15small directed tests subsequently PASS. Not a full campaign regression.')
j['validation']='36final basic pose samples;166character Play checks;124final building Play checks;15directed NUnit. Separate scopes, not305unit tests or campaign certification.'
p.write_text(json.dumps(j,ensure_ascii=False,indent=2)+'\n',encoding='utf8')
p=r/'CHECKLIST.md'
s=p.read_text(encoding='utf8').replace('|RV3-FAST-05|Pendiente|6edificios y niveles visuales Ayuntamiento/Cuartel; preservar reglas/guardado.|','|RV3-FAST-05|Completado y verificado básico|6roles conectados: smithy nuevo reutilizado, workshop=Aserradero. ProductionFastRacialV3/Settlement/KingdomVisualLibrary y8scripts;3tiers visuales Ayuntamiento/Cuartel sin nuevo schema.124/124checks Play finales y15/15NUnit dirigidas. Capturas/guía en RACIAL_V3_FAST_REVIEW.html; revisión artística humana pendiente.|')
p.write_text(s,encoding='utf8')
with (r/'REGISTRO_CAMBIOS.md').open('a',encoding='utf8') as f:
 f.write('''
### Racial V3 acelerado — estructuras integradas y cierre básico
- Se conserva el catálogo9/9 ya publicado y los humanos. Nueva Herrería reutiliza ArtEnv01/materiales y recetas existentes; Aserradero mantiene ID workshop, economía y compatibilidad antigua.
- Smithy/base-mejorada/yunque, icono real y módulos piedra/estandartes compartidos en ProductionFastRacialV3. Originales/escenas no reescritos; respaldos.meta locales.
- Ayuntamiento/Cuartel muestran3tiers usando BuildingRecord1–2 y nivel3 existente del reino; detalles nuevos sin colisiones adicionales. Costes/reclutamiento/población/guardado existentes.
- Bug comprobado: panel de forja solo admitía coordenadas del campamento antiguo. Ahora admite territorio propio con Centro; inventario reconoce Herrería y conserva taller.
- Archivos: SettlementRules,WorldConstruction,EquipmentOperations,KingdomVisualLibrary,BuildingLevelMarker,KingdomPanel.Management08,DemoSettlementPanel,ProgressionInventoryView;2assets y KingdomEvolutionTests.
- Unity6000.5.8f1:124/124comprobaciones finales Play de edificios,15/15NUnit dirigidas;36poses/166checks de personajes del hito previo, no regresión global.
- Intentos previos preservados: búsqueda de botón en jerarquía errónea y fixture sin llegada (guardado rechazado correctamente); pasada nueva corregida limpia. Lanzamiento de tests solapado interrumpido, sustituido por ejecuciones dirigidas secuenciales.
- Capturas auténticas/slotQA privado Logs/RacialV3/BuildingsFinal; revisión visual humana, costuras y animaciones avanzadas pendientes. Sin Git/build nueva/créditos adicionales de estructuras. Cargo real Tripo no consultable;≈120 solo referencia autorizada.
''')
title={'elf':'Elfo','dwarf':'Enano','orc':'Orco','warrior':'Guerrero','mage':'Mago','monk':'Monje'}
cards=[]
for race in ['elf','dwarf','orc']:
 for cls in ['warrior','mage','monk']:
  file=f'../ProyectoRPGRTS/Logs/RacialV3/select-{race}-{cls}.png'
  assert (e/f'select-{race}-{cls}.png').is_file()
  cards.append(f'<figure><a href="{file}"><img loading="lazy" src="{file}" alt="{title[race]} {title[cls]}"></a><figcaption>{title[race]} · {title[cls]} — captura de selección real</figcaption></figure>')
tiers=[]
for n in [1,2,3]:
 file=f'../ProyectoRPGRTS/Logs/RacialV3/BuildingsFinal/buildings-detail-tier{n}.png'
 tiers.append(f'<figure><a href="{file}"><img src="{file}" alt="Nivel visual {n}"></a><figcaption>Ayuntamiento y Cuartel · nivel visual {n}; cámara equivalente, HUD oculto solo para comparar.</figcaption></figure>')
page='''<!doctype html><html lang="es"><meta charset="utf-8"><title>Aethernia · Racial V3 · revisión básica</title><style>body{margin:2rem;background:#161715;color:#e7dfcc;font:16px system-ui;max-width:1400px}h1,h2{color:#d9b66e}.grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(320px,1fr));gap:1rem}figure{margin:0;background:#232620;padding:.5rem}img{width:100%;height:auto}figcaption{padding:.5rem}a{color:#e2c786}code{overflow-wrap:anywhere}</style><h1>Aethernia · hito básico Racial V3</h1><p>9/9 combinaciones seleccionables y3rigs; arte provisional. Humanos originales conservados. Capturas Unity1920×1080 auténticas, no renders de Tripo.</p><p>36muestras básicas de animación;166comprobaciones Play de personajes;124checks Play finales de edificios y15NUnit dirigidas. Son alcances separados: no equivalen a regresión completa ni revisión humana.</p><h2>Personajes</h2><div class="grid">'''+''.join(cards)+'''</div><h2>Construcción y evolución</h2><p>6roles: Ayuntamiento,Cuartel,Granja,Aserradero,Herrería,Almacén. Vivienda/empalizada conservadas. Tercer nivel visual usa el nivel3 del reino; mejorar edificios sigue usando niveles guardados1–2. Kit provisional reutilizado; no acabado comercial.</p><div class="grid">'''+''.join(tiers)+'''</div><p><a href="../ProyectoRPGRTS/Logs/RacialV3/BuildingsFinal/smithy-valid-preview.png">Vista previa válida</a> · <a href="../ProyectoRPGRTS/Logs/RacialV3/BuildingsFinal/smithy-inventory-forge.png">Forja real desde inventario</a> · <a href="../ProyectoRPGRTS/Logs/RacialV3/BuildingsFinal/settlement-restored.png">Restauración de edificios</a></p><h2>Cómo revisar</h2><p>Abrir <code>Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity</code> o Tools → Aethernia → Open Chapter I Gameplay. Play → Nueva partida → raza/clase. WASD,Shift,E;I inventario,B construcción,K reino. Las estructuras se desbloquean mediante el CapítuloI; esta revisión no altera tu partida normal ni añade un atajo de producción.</p><p>La ruta QA inyecta requisitos narrativos y recursos únicamente en slots privados. Verifica producción física, costes, colisiones/NavMesh, forjaUI,reclutamiento,tiers ysave/load; no completa la campaña desde cero.</p><p>Pendiente: revisión humana, costuras/intersecciones finas, cabeza élfica rígida y animaciones especiales. Enano más estilizado; escudo cosmético sin estadísticas. Báculo reutilizado permanece integrado en vestuario. Dos bases Tripo autorizadas≈120orientativos; saldo/cargo real desconocidos. Ninguna generación adicional para edificios.</p><p>Intentos fallidos anteriores y error de solapamiento del runner conservados; pasada final de edificios limpia124/124. Informes antiguos del piloto son históricos.</p></html>'''
(r/'Docs/RACIAL_V3_FAST_REVIEW.html').write_text(page,encoding='utf8')
print(json.dumps({'stateLines':len((r/'Docs/AI_STATE.md').read_text(encoding='utf8').splitlines()),'characters':9,'rigs':3,'buildingRoles':6,'finalBuildingChecks':124,'nunit':15,'gallery':'Docs/RACIAL_V3_FAST_REVIEW.html'},ensure_ascii=False))
