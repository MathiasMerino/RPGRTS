from pathlib import Path
import json,hashlib
r=Path.cwd();l=r/'ProyectoRPGRTS/Logs/Inventory64'
def read(p):return json.loads(Path(p).read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
protected=read(l/'protected-inputs.json'); saves=read(protected['manifest'])
assert len(saves)==23 and all(Path(v['source']).exists() and sha(v['source'])==v['sha256'] for v in saves),'Protected saves changed'
qa=read(l/'result.json');assert qa['success'] and qa['checks']==48
build=read(l/'build-result.json');assert build['result']=='Succeeded' and build['errors']==0
release=read(l/'release-package.json');assert release['zipCRC']=='PASS' and release['extractedFilesSHA']=='PASS' and release['files']==184
portable=read(l/'portable-process.json');assert portable['exitCode']==0 and portable['inputUnchanged']
portable_result=(Path(portable['qa'])/'result.txt').read_text(encoding='utf-8-sig').splitlines()[0];assert portable_result=='PASS 205 checks'
wp=read(r/'ProyectoRPGRTS/Logs/Tutorial122/windows-inventory-r7-process.json');windows=read(Path(wp['qa'])/'Logs/Tutorial122/windows-result.json');assert windows['success'] and wp['exitCode']==0 and all(wp[k] for k in ['inputUnchanged','convoyUnchanged','chapterUnchanged'])
total=0
for name in ['nunit-loot.json','nunit-trade.json','nunit-convoy-r2.json','nunit-ForgePreflightsCostsAndUsesOreEvenAtCapacity.json','nunit-ArcherRoleAndFullBagAreValidatedWithoutDuplicatingObjects.json']:
 d=read(l/name)
 if 'summary' in d:assert d['summary']['failed']==0;total+=d['summary']['passed']
 else:assert d['status']=='Passed';total+=1
assert total==7
files=['World/WorldOperations.cs','Persistence/PrototypeSaveStore.cs','World/EquipmentOperations.cs','WorldExpansion03/CampaignGrowth.cs','WorldExpansion03/WorldCampaignOperations.cs','WorldExpansion03/WorldExpansionChapter.cs','UI/ProgressionInventoryView.cs']
paths=[r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'/x for x in files]
paths += [r/'ProyectoRPGRTS/Assets/03_Scripts/Tests/Editor'/x for x in ['EquipmentLootTests.cs','LivingWorldTests.cs','LostCargoTests.cs','WorldExpansion03CompanionTests.cs','WorldExpansion03ChapterTests.cs']]
rows=[]
for p in paths:
 for f in [p,Path(str(p)+'.meta')]:
  assert f.is_file();rows.append({'path':f.relative_to(r).as_posix(),'sha256':sha(f)})
(l/'source-hashes.json').write_text(json.dumps(rows,indent=2),encoding='utf-8')
result={'success':True,'editorChecks':48,'nunitPassed':7,'windowsCore':55,'windowsPreparation':49,'windowsGuidance':True,'portableChecks':205,'portableFixture':'64 ordinary units plus mission; native load/roundtrip','buildErrors':0,'buildWarnings':2,'zipCRC':'PASS','shippingFilesSHA':184,'protectedSavesSHA':23,'mainCleanStopped':True,'consoleErrors':0,'zip':release['zip'],'folder':release['extracted'],'zipBytes':release['bytes'],'zipSHA256':release['sha256'],'limits':'Focused regression, not a new full Chapters II-V campaign or FPS/human certification. Original failed QA/old capacity test fixture retained.'}
(l/'final-result.json').write_text(json.dumps(result,indent=2,ensure_ascii=False),encoding='utf-8')
state='''# AI_STATE — Inventario64 / Windows 0.5.2 R7
2026-12-13. Solo C:/Users/Mathy/Desktop/PROYECTO GAME; Unity: ProyectoRPGRTS.
Sin Git/subagentes/paquetes/Tripo; respaldos puntuales+.meta fuera de Assets; no repetir autorías.
Unity6000.5.8f1 URP17.5.0. Editor PID45240/Pipeline7800; no cerrar ni duplicar esta copia.
MAIN: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
Tools > Aethernia > Open Main Scene y Play; MAIN detenida/limpia; Console0errores.
## Entrega actual
Builds/AetherniaAlpha052WindowsR7/Aethernia.exe; x64/LZ4HC, siete escenas, versión0.5.2.
PARA_COMPARTIR/Aethernia_0.5.2_R7_Windows:184 archivos; compartir carpeta completa.
ZIP: PARA_COMPARTIR/Aethernia_Alfa_0.5.2_R7_Inventario_Windows.zip;939889274bytes.
SHA256: ea8655c707fb21e68c77255dc65d45625221bd735389092c193815749055f003.
CRC/x64/184SHA yarranque portátil comprobados. Sin partidas personales dentro del paquete.
R7 incluye inventario64, ConvoyClick01 yColisiones01/02; R6/R5/R4 conservadas.
## Inventario64 implementado
64 unidades normales, incluido equipo; misión conasignación independiente máxima64.
Quest y umbral-shard no consumen espacio normal; elfragmento conserva Material para fabricar.
Lista Items yguardado v1 existentes; antiguas partidas8 compatibles conR7.
Nuevas partidas conmás de8 requierenR7; noabrirlas conR6.
UI conserva8tipos porpágina conpaginación; cabecera64 ymisión, filtroMisión incluye fragmento.
Prevalidación atómica de loot mixto; comercio/forja/despacho/sello respetan capacidades.
Convoy cobrable con64normales sin regresar, vender ni consumir; elección única persistente.
7runtime/5tests modificados, fuentes+.meta SHA: Logs/Inventory64/source-hashes.json.
Backup: LocalBackups/20261214T024719Z-manual-5504b2 (UTC).
## Validación actual
Editor48checks: límites64/65, misión, cantidades inválidas, guardado66 yambas elecciones conclicreal.
NUnit7/7: botín, convoy/capítulo, comercio, forja, compañeros; ensayofallido anterior conservado.
WindowsR7: Core55/Preparation49/guía PASS; build0errores/2avisos AudioDirector heredados.
Portable205 PASS sobre fixture64normales+misión; incluyecarga nativa yregresión identidades/RTS/guardado.
Recibos: ProyectoRPGRTS/Logs/Inventory64/final-result.json ydirectorios referenciados.
Herramientas Tools/Inventory64; no repetir patch.py/tests-ui.py niempaquetado existente.
## Partidas protegidas
23archivos/selector originales SHA intactos; no restaurar ni seleccionarQA como aventura personal.
Manifiesto: ProyectoRPGRTS/Logs/Inventory64/protected-inputs.json; backup fuera deAssets.
Activo original EnanoMago4; ElfoGuerrero4 ypartida recuperada Mago5 delconvoy conservados.
## V12.2 conservado
Centro→Granja→Taller→Vivienda si falta población→Mina→Cuartel→Tarek→2soldados→RTS→molino.
Guía contextual, sendero, producción/contratos finitos, compañeros, preparación ycostes nativos.
ESC central, ranuras nuevas, sobrescritura respaldada, carga comocopia yelecciones persistentes.
ConvoyClick01 conserva guardas/mensaje; compañeros propios no bloquean visión, muros sí.
## Colisiones01/02 conservadas
DemoHeroMotor:3barridos, cápsula delagente, deslizamiento/pendientes transitables.
MAIN conserva13correcciones yChapter01CollisionSmooth.asset; datos compartidos originales intactos.
40escenas revisadas;175correcciones en22con DemoFlow;25escenas modificadas, GUID intactos.
Cripta/Fortaleza/Santuario: geometría sólida yNavMesh propios; WorldRegionScene libera suNavData.
WorldV10 suspende/restituye sólidos/navE14 yrevincula agentes. Sin cambiar modelos/reglas RPG/RTS.
Pruebas previas:23/23escenas,99recorridos;MAIN117/32,mundo129/21,Core55,RTS3,NUnit1PASS.
Detalle Docs/COLISIONES_TODAS_ESCENAS_02.md yLogs/CollisionScenes02; no repetir autorías.
## Límites ypróximo paso
Revisión humana de fluidez, legibilidad/audio/FPS ycampaña nuevaII–V pendiente.
P1histórica: Ilan murió enQA Mago4→6; patrullaIV exige compañero vivo. No revivir.
Checkpoint: Logs/Refinement112R3/chapter4-ready.json; conservar originales/no repetir gastos.
Siguiente: probar/compartirR7; recoger revisión humana del inventario ycontinuación del convoy.
'''
assert len(state.splitlines())<=60
(r/'Docs/AI_STATE.md').write_text(state,encoding='utf-8')
doc=f'''# Inventario64 — R7 (2026-12-13)
La mochila admite64 unidades normales, contando equipo. Los objetos de misión yfragmentos tienen supropio límite64 yno consumen esos espacios. Se mantiene Items, guardado v1 y8tipos visibles porpágina. R7 carga partidas anteriores; las nuevas demás de8 objetos necesitanR7.

El convoy entrega sufragmento conmochila normal llena, conserva laelección una sola vez yactualiza guardado. Se ajustaron validación, botín mixto, forja, comercio, despachos ysello sin cambiar recompensas. Originales yescenas conservados.

Validado:48checks deEditor (ambas elecciones conclicreal en copia deMago5 llena64);7NUnit;Windows55/49/guía;portátil205 sobre64normales+misión. Compila/build0errores;2avisos AudioDirector previos. Noes unrecorrido nuevocompletoII–V niunamediciónFPS. Fallo inicial dealturaTMP yfixture antiguo7/6 retenidos; corregidos yreprobados satisfactoriamente.

23partidas/selector originales SHA intactos. Backup puntual+.meta:LocalBackups/20261214T024719Z-manual-5504b2. Recibos:ProyectoRPGRTS/Logs/Inventory64/final-result.json;48checks enresult.json, fuentes ensource-hashes.json. Tools/Inventory64 conservaQA externa, build, empaquetado yregresión; no repetir scripts deparche.

ZIP:{release['zip']}
Carpeta:{release['extracted']}
Tamaño:{release['bytes']}bytes;SHA256:{release['sha256']};CRC y184archivos extraídos SHA PASS. No incluye partidas privadas. R6 yprevias conservadas. Compartir carpeta completa.

Skills aplicadas:unity-validator/unity-cli/unity-pipeline;referencias build-run-test.md yplaymode-verification-loop.md. MAIN queda limpia/detenida,Console0errores.
'''
(r/'Docs/INVENTARIO_64.md').write_text(doc,encoding='utf-8')
entry='\n- [x] INVENTARIO64 / R7 (2026-12-13):64normales+misión independiente; convoy cobrable lleno, guardado v1 compatible. Editor48/NUnit7/Windows55+49+guía/portable205 PASS, build0errores/2avisos;ZIPCRC/184SHA y23partidas intactas. Docs/INVENTARIO_64.md.\n'
with (r/'CHECKLIST.md').open('a',encoding='utf-8') as f:f.write(entry)
with (r/'Docs/REGISTRO_V112.md').open('a',encoding='utf-8') as f:f.write('\n## Inventario64 / Windows R7 — 2026-12-13\n64unidades normales ymisión independiente, misma lista/esquema v1. Prevalidación mixtaatómica, UI/paginación yguardas actualizadas; ambas decisiones delconvoy cobradas conclicreal sinvender/consumir ni volver alreino con64normales. Editor48, NUnit7, Windows55/49/guía,portable205 sobre64+misión;build0errores/2avisos previos. ZIP939889274bytes,CRC/184SHA;23partidas originales SHA intactos. Backup5504b2 yensayos fallidos conservados. Detalle Docs/INVENTARIO_64.md yLogs/Inventory64/final-result.json. MAIN limpia/detenida. Revisiónhumana/FPS/campaña nuevaII–V eincidenciaP1 anterior siguen abiertas.\n')
print(json.dumps(result,ensure_ascii=False));print('AI_STATE lines',len(state.splitlines()))
