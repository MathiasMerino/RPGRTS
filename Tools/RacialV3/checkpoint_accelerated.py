import json,datetime
from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r
p=r/'Docs/AI_STATE.md';old=p.read_text(encoding='utf8');prefix=old.split('## Racial V3')[0]
p.write_text(prefix+'''## Racial V3 — producción acelerada (27/11)
Usuario aprobó arte del Elfo Guerrero y cambió a validación básica/variantes por raza.
Tres ELFO publicados en ClassVisualsClean.asset: warrior/mage/monk; humanos intactos.
Guerrero: faldón/pesos corregidos localmente; costuras/UV preservadas,49.849tri/1skin.
Limpiadas influencias de dedos en ropa y pierna contraria; 67huesos/Humanoid válido.
Mago/Monje: cuerpo/ropa y rig humano existentes + cabeza élfica original, prefabs nuevos.
Cabeza modular rígida sigue Head; sin animación facial. Costuras finas/pulido avanzado pendientes.
Prueba final básica:12/12 muestras reales (3modelos×Idle/Walk/Run/Attack).
Play MAIN con catálogo clon QA:54 comprobaciones PASS (UI/movimiento/guardado3clases).
Incluye ataque RPG aceptado y despliegue RTS reales del Guerrero; no campaña completa.
Dos fallos del fixture previos (catálogo cacheado/collider en raíz) corregidos; logs conservados.
Publicación posterior solo catálogo/prefabs, sin reescribir MAIN ni reglas/IDs/slot normal.
Capturas auténticas1920: ProyectoRPGRTS/Logs/RacialV3; comparación References fuera de Assets.
Tanda de2bases Enano/Orco autorizada explícitamente,≈120 créditos orientativos, cargo DESCONOCIDO.
Tripo:2generaciones HDv3.1 PBR4K +2rig Unity SUCCESS, sin reintentos/regeneraciones.
Bases24.302/24.040tri, UV+3mapas; GLB Meshopt no compatible con Blender4.5 directo.
Exportaciones FBX compatibles solicitadas, no modificar/reenviar intents; IDs en Private.
Otros seis prefabs raciales pendientes de importar/vestir/validar. Edificios aún sin cambios.
Ledger Docs/RACIAL_V3_PRODUCTION.json; cola/ruta siguiente Docs/RACIAL_V3_NEXT_BATCH.md.
No nuevas pruebas globales/build. Incidencia UnityConnect TokenExchange ajena a compilación.
## Siguiente tarea
Recuperar exportaciones FBX Enano/Orco, importar con originales/mapas y rigs conservados.
Crear tres clases por base con equipo existente; 4animaciones y selección/movimiento/guardado.
Después edificios6tipos y niveles1–3 de Ayuntamiento/Cuartel sobre sistemas existentes.
''',encoding='utf8')
p=r/'Docs/RACIAL_V3_PRODUCTION.json';j=json.loads(p.read_text(encoding='utf8'));j.update(status='3/9 elfos jugables básicos publicados; Enano/Orco generados y riggeados pendientes de importación',pilotApproved=True,pilotApprovalScope='Arte aprobado por usuario; técnico básico validado según nueva directiva acelerada, no calidad definitiva',playable=True,currentTriangles=49849,otherModelsGenerated=2,othersGenerated=2,playableCharacters=3,baseRigsUnityValidated=1,creditCharge='Cargo real NO consultable. Tanda dos bases autorizada explícitamente; referencia documental aproximada120, no cargo comprobado.',newBatch={'dwarfGeneration':'01a21d01-3a25-7c93-b9e5-cf016e1693e0','orcGeneration':'01a21d01-58d2-7de7-9ca7-71aabef5a7a6','dwarfRig':'01a21d0b-dd5b-708b-93e0-5954b822bab2','orcRig':'01a21d0b-f352-7072-9cee-715c9a110628','paidOperationsAccepted':4,'automaticRetries':0},validation='12/12 finales básicas y54 verificaciones Play reales; preservados fallos del fixture inicial; sin regresión global',next='Importar dos bases FBX y producir seis variantes sin más generaciones')
j['tests'].update(basicSamplesFinal=12,mainPlayChecks=54,visualClothing='Basic accepted, advanced fall/crouch polish deferred by latest directive',newGameplayRegression='Three elf classes selection/movement/private save+load, warrior actual RPG hit and RTS deployment')
p.write_text(json.dumps(j,indent=2,ensure_ascii=False)+'\n',encoding='utf8')
p=r/'Docs/RACIAL_V3_QUEUE.json';q=json.loads(p.read_text(encoding='utf8'))
for m in q['models']:m['status']='Jugable básico publicado, pulido pendiente' if m['race']=='elf' else 'Base generada y rig Unity remoto SUCCESS; FBX/importación/variantes pendientes'
q['budget']='Tanda dos bases aprobada explícitamente por usuario;≈120 orientativos, cargo/saldo no verificables; no más generaciones autorizadas por este archivo.'
p.write_text(json.dumps(q,indent=2,ensure_ascii=False)+'\n',encoding='utf8')
for name,text in [('CHECKLIST.md','''\n## RACIAL V3 — modo acelerado, checkpoint local27/11\n|ID|Estado|Aceptación / archivos / prueba|\n|---|---|---|\n|RV3-FAST-01|Completado y verificado básico|Elfo Guerrero: pesos no anatómicos y costuras corregidos; FBX/prefab conservan PBR/Humanoid. Básicas4poses y MAIN Play. Pulido caída/agachado diferido por nueva directiva.|\n|RV3-FAST-02|Completado y verificado básico|Elfo Mago/Monje: ElfClasses, cabeza existente y vestuario/rig humano reutilizado;12muestras finales/54checks Play. Cabeza rígida y costuras provisionales.|\n|RV3-FAST-03|Completado y verificado básico|ClassVisualsClean añade3elfos tras prueba con clon runtime; humanos/escena/IDs conservados;8capturas reales Logs/RacialV3.|\n|RV3-FAST-04|En desarrollo|Enano/Orco:2generaciones+2rigs remotos SUCCESS autorizados; UV/PBR presentes. Importación y6variantes pendientes; sin cargo real verificable.|\n|RV3-FAST-05|Pendiente|6edificios y niveles visuales Ayuntamiento/Cuartel; preservar reglas/guardado.|\n'''),('REGISTRO_CAMBIOS.md','''\n## 2026-11-27 — Racial V3, producción acelerada\n- Elfo Guerrero corregido sin regenerar: saneado de pesos, costuras centrales y malla de49.849tri, PBR/rig conservados.\n- Nuevos Elfo Mago/Monje mediante cuerpo/ropa/rig existentes y cabeza élfica modular; catálogo compartido publicado tras prueba real.\n-12muestras básicas finales y54checks MAIN: UI,3clases,movimiento,guardado/carga privados,RPG y RTS del Guerrero. Dos errores iniciales del fixture se conservan registrados; no eran regresiones del juego.\n- Usuario autorizó dos bases Enano/Orco≈120 orientativos: generación+PBR y rig SUCCESS para ambas, sin reintentos. GLB Meshopt incompatible con Blender directo: conversión FBX solicitada. Cargo real desconocido.\n- Sin Git, sin escena sobrescrita ni cambios de reglas, sin nueva build. Pulido avanzado y seis variantes restantes pendientes.\n''')]:
 p=r/name
 with p.open('a',encoding='utf8') as f:f.write(text)
print('Checkpoint:3/9,1/3 rigs Unity,2 bases awaiting FBX; no verified charge')
