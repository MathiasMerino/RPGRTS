import json
from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r
p=r/'Docs/AI_STATE.md';text=p.read_text(encoding='utf8');prefix=text.split('## Racial V3')[0]
p.write_text(prefix+'''## Racial V3 — nueve combinaciones básicas publicadas (27/11)
Main conserva ClassVisualsClean.asset:9entradas elfo/enano/orco×Guerrero/Mago/Monje.
Humanos/escena/reglas/IDs y slot normal conservados; no nueve generaciones independientes.
Elfo Guerrero aprobado artísticamente; faldón saneado localmente,49.849tri/67huesos/PBR.
Elfo Mago/Monje: ropa/rig existentes y cabeza élfica modular rígida, sin animación facial.
Enano1,35m/Orco1,98m:dos bases Tripo nuevas, UV/PBR4K,67huesos/54Humanoid,máximo4pesos.
Seis clases adaptan vestuario/equipo existente a sus rigs; cabeza/manos/calzado raciales.
Mallas fuente24.302/24.040tri; no remesh adicional necesario. Originales y FBX/Blender conservados.
Solo2generaciones+2rigs remotos y2exportacionesFBX, todas SUCCESS, sin reintentos.
Usuario autorizó≈120créditos orientativos; cargo/saldo real NO consultable ni inventado.
GLB Meshopt preservados; exportacionesFBX oficiales resolvieron incompatibilidad Blender.
Tres élficos:12muestras básicas finales/54checks Play; seis nuevos:24poses finales/112checks.
Play real MAIN:9selecciones/movimiento/guardado-carga privados; RPG aceptado/RTS de3Guerreros.
No campaña completa ni prueba humana; golpes aceptados pueden fallar por tirada.
Falsas alarmas del fixture/cota de estatura en carrera conservadas y corregidas, no ocultadas.
Catálogo persistente publicado tras prueba runtime-clone; Lookups9/9 y humanos intactos.
Capturas1920auténticas: ProyectoRPGRTS/Logs/RacialV3; poses en LocalProduction/RacialV3/References.
Prefabs: RacialV3/Staging/ELF_Warrior_Repair,ElfClasses,RaceClasses; fuentes en Bases.
Arte provisional: costuras/intersecciones finas, Enano más estilizado, piel/equipo pendientes de pulido.
Defensa/caída/agachado especiales y juicio artístico humano diferidos por modo acelerado.
Historial/IDs: Docs/RACIAL_V3_PRODUCTION.json; scripts reutilizables Tools/RacialV3.
## Siguiente bloque — estructuras
Existentes townhall,barracks,farm,workshop(aserradero),warehouse; incorporar smithy sin duplicar economía.
Tres niveles visuales Ayuntamiento/Cuartel mediante nivel de reino existente, sin cambiar save-schema.
Usar biblioteca/props existentes; respaldar antes de cambios. No más Tripo ni build solicitados.
''',encoding='utf8')
p=r/'Docs/RACIAL_V3_PRODUCTION.json';j=json.loads(p.read_text(encoding='utf8'));j.update(status='9/9 combinaciones raciales básicas jugables publicadas; arte provisional',playableCharacters=9,baseRigsUnityValidated=3,validation='36muestras básicas finales (12+24),166comprobaciones Play dirigidas (54+112); no regresión global ni prueba humana',next='Edificios reutilizados y tres niveles visuales de Ayuntamiento/Cuartel',currentTriangles=49849)
j['tests'].update(sixClassBasicSamples=24,sixClassPlayChecks=112,persistentCatalogueLookups='9/9',humanEntriesUnchanged=True)
j['newBatch'].update(dwarfExportTask='01a21d44-1ec8-7118-9d03-4cb708f9fc29',orcExportTask='01a21d44-45fe-7000-86e5-1bde76e19bac',dwarfExportId='01a21d44-ed6a-7adf-92ef-8a36d6496250',orcExportId='01a21d44-84c8-7376-b5cc-05f509fb4af3',successfulExports=2)
p.write_text(json.dumps(j,indent=2,ensure_ascii=False)+'\n',encoding='utf8')
p=r/'Docs/RACIAL_V3_QUEUE.json';q=json.loads(p.read_text(encoding='utf8'))
for m in q['models']:m['status']='Jugable básico publicado; revisión humana/pulido avanzado pendientes'
p.write_text(json.dumps(q,indent=2,ensure_ascii=False)+'\n',encoding='utf8')
p=r/'CHECKLIST.md';text=p.read_text(encoding='utf8');text=text.replace('|RV3-FAST-04|En desarrollo|Enano/Orco:2generaciones+2rigs remotos SUCCESS autorizados; UV/PBR presentes. Importación y6variantes pendientes; sin cargo real verificable.|','|RV3-FAST-04|Completado y verificado básico|Enano/Orco:2bases/2rigs/2export FBX SUCCESS;6variantes nativas,24poses y112checks MAIN PASS. Catálogo9/9, humanos conservados. Cargo real desconocido; arte provisional.|');p.write_text(text,encoding='utf8')
with (r/'REGISTRO_CAMBIOS.md').open('a',encoding='utf8') as f:f.write('\n### Racial V3 — hito nueve combinaciones\n- Dos bases nativas Enano/Orco importadas PBR/Humanoid, seis vestuarios adaptados con pesos preservados y calzado/manos raciales; sin nuevas generaciones.\n- Catálogo principal9/9 tras54+112checks Play dirigidos y12+24poses finales; humanos y MAIN sin reescritura. Guardados QA aislados.\n- Costuras/cuffs/calzado corregidos; arte provisional y revisión humana pendientes. Dos exportaciones FBX oficiales compatibles; cargo real no consultable.\n')
print('Checkpoint 9/9 basic playable,3 rigs,166 directed Play checks; buildings next')
