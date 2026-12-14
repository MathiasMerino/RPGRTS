from pathlib import Path
import json,hashlib,re
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
project=root/'ProyectoRPGRTS';logs=project/'Logs/Refinement111'
def read(path):return json.loads(path.read_text(encoding='utf-8-sig'))
build=read(logs/'windows-build-r2.json');features=read(logs/'windows-features-r2-process.json');legacy=read(logs/'windows-smoke-r2-process.json');package=read(logs/'release-package-r2.json')
assert build['result']=='Succeeded' and build['version']=='0.4.2' and features['exitCode']==legacy['exitCode']==0
result=read(Path(features['folder'])/'player-v111-result.json');assert result['success'] and result['existing']['success']
portable=read(logs/'portable-result-r2.json');assert portable['passed']
rules=read(logs/'rules-result-r2.json');assert rules['summary']['failed']==0 and rules['summary']['passed']==18
protected=read(logs/'protected-inputs.json');manifest=read(Path(protected['backup'])/'manifest.json')
verified=[]
for item in manifest:
    for key in ('source','backup'):
        path=Path(item[key]);assert path.exists() and hashlib.sha256(path.read_bytes()).hexdigest()==item['sha256'],str(path)+' changed; never overwrite it'
    verified.append(item['source'])
for item in protected['inputs'].values():assert hashlib.sha256(Path(item['testInput']).read_bytes()).hexdigest()==item['sha256']
(logs/'originals-final-sha.json').write_text(json.dumps({'verifiedOriginals':len(verified),'sourceAndBackupByteIdentical':True,'inputsUnchanged':True,'files':verified},indent=2),encoding='utf-8')
def link(path,label=None):return '['+(label or path.name)+'](<'+path.as_posix()+'>)'
exe=Path(build['output']);feature_dir=Path(features['folder']);legacy_dir=Path(legacy['folder'])
rows=[
('Menú cinematográfico y creación12','Sí','37 comprobaciones;12 combinaciones','Identidad preservada','193 heredadas, materiales/rig/movimiento12','Verificado técnico;arte humano pendiente','front-result.json'),
('Cargar aventuras y respaldos','Sí','Selector/páginas/copias','Elfo4 real;originales intactos','Selector real, fila Elf4, Continuar ypointer aislado','Verificado;reapertura humana del proceso pendiente','slots-result.json'),
('Nueva partida sin pisar otras','Sí','Rutas nuevas separadas','Clones byteidénticos','Slots QA separados;no escritura en saves reales','Verificado técnico;QA no cambia el pointer del usuario','originals-final-sha.json'),
('Subida de nivel nueva','Sí','Guerrero/Mago/Monje:XP12 nativo','Cargar Elf4 no repite celebraciones','Tres niveles ganados;1920/1366;árbol,save/load','Verificado técnico;aprobación estética pendiente','level-result.json'),
('Árbol de técnicas activas','Sí','CapI3clases:costes/rangos reales','Guarda técnicas antiguas sin puntos extra','Compra pasiva/árbol;Guardia activa del elfo','Parcial:profundidad adicional yExplosiónMago4 pendientes','classes-result.json'),
('Ilan antiguo con0PV','Sí','Regla de rescate conserva ventanas','Descanso pagado recupera sin duplicar','Copia real ynegativo de muerte permanente','Verificado;no revive muertos registrados','advanced-gameplay-result.json'),
('Mover/cuadrícula','Sí','Rutas tácticas nativas','Elfo4 mueve y paga distancia','Acepta celda,paga distancia,oculta cuadrícula','Verificado;teclado/mouse humano pendiente','companion-combat-result.json'),
('Auxiliar yactorcompañero','Sí','Reglas18NUnit','Ilan seleccionado/Guardia;héroe conserva foco','Rescate1PV,bonus gastado,main intacta','Verificado confixtureHP0 aislado','companion-combat-result.json'),
('Ataques de oportunidad','Heredado','No repetido en esta ejecución','No repetido','No repetido','Pendiente prueba visual V11.1 específica','continuous-final.json'),
('Campamento desde inventario','Sí','Reglas existentes','Botón real Acampar,tienda,cancelar,save/load','No repetido vía inventario enR2','Editor27PASS;Windows específico pendiente','recruit-camp-result.json'),
('Descanso en casa','Sí','Sistema nativo','Casa6edificios,coste2,grupo recuperado','Descanso de héroe conmuerto explícito no revive compañero','Verificado técnico','advanced-gameplay-result.json'),
('Mina ytrabajador físico','Sí;R2corrige bloqueo','Reglas18;sin renta ficticia','24checks,entrega/cargo/reserva/recarga','Dos entregas alrededor delcuartel ytrayectoria observada','VerificadoR2;fallos previos retenidos','mine-result.json'),
('Mercado manual almacén','Sí','Reglas atomicidad/capacidad','Vender40madera/comprar6alimentos,costes exactos','No transacciones de mercado enR2','Editor40PASS;Windows específico pendiente','advanced-gameplay-result.json'),
('Elia compra yventa','Sí','Mismo sistema','22checks;bolsa llena,sin cargo,suministros','No repetido enR2','Editor verificado;Windows específico pendiente','shop-result.json'),
('Botín visible yrecogida','Sí','Sistema existente','Bolsa/halo/claim/reload confixture explícito','No drop nuevo verificado','Pendiente demostrar drop desde muerte real enV11.1','shop-result.json'),
('Cuartel/reclutamiento','Sí','CapI3clases','Población llena rechaza sincoste;mejoras pagadas;entrena+guarda','12clases comienzanRTS;no cola de reclutaR2','Editor27PASS;colaWindows pendiente','recruit-camp-result.json'),
('Órdenes RTS','Sí','CampañaI–V nativa','5soldados persistentes;orden/movimiento;12seleccionados enpatrulla','12combinaciones desplieganRTS','Patrulla añade6aliados de entrenamiento+héroe;no afirmar ejército exacto de5','rts-existing-result.json'),
('CampañaI–V','Sí','Ruta GuerreroHumano completa;costes/combates/guardados','No se fuerzaavance dela partida original','Carga victoriaI–V;no recorrido completoWindows','Verificada rutaEditor;adaptadorLogAssert sinscope NO es NUnitPASS','continuous-final.json'),
('Guardado de estructuras/equipo/XP','Sí','Tres clases ycampaña','56baseline;6edificios;sin reset ni duplicar puntos','Elfo4 ymina,3clases,193heredadas','Verificado enalcances indicados','phase0-result.json'),
('Audio','Conservado','AudioDirector/SFX existentes','No se alteró','Un AudioDirector,sonido de nivel invocado','Escucha humana/RMS/transiciones no repetidosV11.1','front-result.json'),
('Dos monedas','No ampliado','No','No','No','Pendiente evaluación eimplementación coherente;oro actual conservado','advanced-gameplay-result.json'),
('Rendimiento/teclado físico','No certificado','Render de capturas auténticas','Automatismos ywarps declarados','Batch con GPU real;sin garantíaFPS','Pendiente revisión interactiva','windows-build-r2.json'),
('Inventario y panel de compañeros','Conectados','Sistema existente','Capturas actuales sobre la copia del elfo','Equipo y guardado de12clases;no todas las permutaciones','Verificado en los casos indicados','showcase-result.json'),
('Acabado ambiental de referencia','Parcial','Escenarios existentes conservados','Varias construcciones aún son pabellones abiertos','Territorio y regiones cargan;su acabado no es final','Pendiente arquitectura,composición,terreno yvegetación;no calidadBG3','showcase-result.json'),
]
head='''# Matriz V11.1 — candidata 0.4.2, 4 de diciembre de 2026
Esta entrega no declara completado todo el megaprompt. A=partida nueva;B=copia delElfoGuerrero4 elegido. Las pruebas de escenarios aislados no sustituyen una partida humana. Las cifras cuentan comprobaciones, no una suite global.

'''
head+='Build actual: '+link(exe)+'. ZIP CRC/SHA/x64: '+link(Path(package['zip']))+'.\n\n'
head+=f"WindowsR2:193heredadas +{result['passed']}nuevas +{result['existing']['passed']}combate. ZIP extraído:validado por proceso real. NUnit:18/18 economía/rescate. Originales:15SHA preservados.\n\n"
head+='| Función | Implementación/conexión | A: nueva | B: existente | Windows0.4.2 | Estado/límite | Evidencia |\n|---|---|---|---|---|---|---|\n'
def cell(text):
    for before,after in [('GuerreroHumano','Guerrero humano'),('WindowsR2','Windows R2'),('Windows0.4.2','Windows 0.4.2'),('sinmonedas','sin monedas'),('sin puntos','sin puntos'),('R2corrige','R2 corrige'),('yactor','y actor'),('ywarps','y warps'),('yentrega','y entrega'),('yclase','y clase'),('yprofundidad','y profundidad'),('ymovimiento','y movimiento'),('foco,Mover','foco, Mover'),('HP0','HP 0'),('calidadBG3','calidad BG3'),('calidadFPS','calidad FPS'),('sin garantíaFPS','sin garantía de FPS'),('Clip','clip')]:text=text.replace(before,after)
    text=re.sub(r'(?<=\d)(?=[A-Za-zÁÉÍÓÚáéíóúñ])',' ',text)
    return re.sub(r'([,;:])(?=\S)',r'\1 ',text)
for row in rows:head+='|'+'|'.join(cell(text) for text in row[:-1])+'|'+link(logs/row[-1])+'|\n'
head+='''
Incidencias conservadas:marcos de nivel invisibles/número recortado corregidos;automatismos viejos avanzaban durante modal nuevo y se reanudaron;LogAssert deladaptador carecía descope fueraNUnit;mina falló antes deR2 yel primer intento posterior arrancó antes de estar listoPlay. No se borraron esos resultados. Población8/8 bloqueaba correctamente reclutas:la ruta pagó mejoras deVivienda yCentro, sin saltarse límites.

NavegaciónR2:KingdomResidents usa ResidentNavigationRecovery para un atasco de evasión local de2s conruta completa. Sigue durante0.8s la misma ruta NavMesh solo sin otras unidades cercanas, restaurando la evasión. No teletransporta ni paga cargamentos. Documentación consultada:AI Navigation2.0.14 AboutObstacles.md yNavMeshObstacle.md.

Las leyendas antiguas «V10 copied» de MineQA/ShopQA provienen delrunner reutilizado:su código yentrada reales deesta ejecución apuntan aLogs/Refinement111/advanced-gameplay.json. Elbotín se añadió comofixture;no se presenta como recompensa obtenida deun combate nuevo.
'''
(root/'Docs/MATRIZ_V111.md').write_text(head,encoding='utf-8')
shots=[('Menú Windows',legacy_dir/'main.png'),('CreaciónOrcoGuerrero Windows',legacy_dir/'creation-orc-warrior.png'),('Archivo de aventuras Windows',feature_dir/'save-archive.png')]
for cls,title in [('warrior','Guerrero'),('mage','Mago'),('monk','Monje')]:shots.append(('Nivel '+title+' Windows',feature_dir/('level-'+cls+'.png')))
shots += [('ÁrbolGuerrero Editor',logs/'warrior-tree.png'),('ÁrbolMago Editor',logs/'mage-tree.png'),('ÁrbolMonje Editor',logs/'monk-tree.png'),('Pausa Editor',logs/'after-pause.png'),('Opciones Editor antes delhotfix',logs/'after-options.png'),('Descanso casa real Editor',logs/'advanced-base-rest.png'),('Campamento inventario real Editor',logs/'advanced-portable-camp.png'),('Mercado real Editor',logs/'advanced-manual-market.png'),('MercaderElia Editor',logs/'after-merchant.png'),('Mina dos entregas Windows',feature_dir/'mine-delivery.png'),('GuardiaIlan Windows',feature_dir/'companion-guard.png'),('Auxiliarfixture Windows',feature_dir/'companion-rescue.png'),('Cuartel Editor',logs/'advanced-barracks.png'),('OrdenRTS Editor:patrulla conaliados nativos',logs/'advanced-rts-order.png'),('RTSMago Windows',legacy_dir/'rts-orc-mage.png'),('DefensaCapII Editor',logs/'native2/campaign-chapter2-defense.png'),('EntradaCapIII Editor',logs/'native2/campaign-chapter3-first-mission.png'),('VictoriaCapV Editor',project/'Logs/MasterV8/arc45-20261204-165608/victory-1920.png')]
showcase=read(logs/'showcase-result.json');assert showcase['success']
for name in showcase['shots']:shots.append(('Editor actual · '+name+(' · salud de ensayo' if name=='downed-companion-fixture' else ''),logs/'showcase'/(name+'.png')))
for _,path in shots:assert path.exists(),path
gallery='# Capturas auténticas V11.1\nRender directo de Unity/Player;sin mockups. El título distingue Editor/Windows yfixtures. Aprobación estética humana pendiente.\n\n'
for i,(title,path) in enumerate(shots,1):gallery+=str(i)+'. '+link(path,title)+'\n'
(root/'Docs/CAPTURAS_V111.md').write_text(gallery,encoding='utf-8')
delivery=f'''# Revisión V11.1 — candidata 0.4.2
Escena para Play: {link(project/'Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity')}.
Menú del Editor: Tools > Aethernia > Open Main Scene. La instancia actual permanece en modo batch, detenida y sin cambios de escena pendientes; no se abrió otra instancia.
Ejecutable local: {link(exe)}. No necesitas descargar nada para probar desde Unity.
Recuperar el elfo nivel 4: Cargar partida → Mathias · Elfo · Guerrero · Nivel 4 · Respaldo. Se abre una copia nueva y Continuar usa esa aventura. Las pruebas conservaron los 15 originales y no cambiaron la selección persistente del usuario.
Revisar: celebración tras llegar a la plaza y hablar con Tarek en partida nueva; C → árbol; I → Equipo de campamento → Acampar; E junto a casa → Descansar; E junto a almacén → economía/mercado; cuartel → reclutar. La partida avanzada comienza con población 8/8: la prueba pagó mejoras de Vivienda y Centro antes de entrenar el quinto soldado.
La mina falló inicialmente por un atasco de evasión junto al cuartel; R2 lo corrige. Se verificaron dos entregas físicas y la reserva al guardar/cargar.
Windows real: 193 comprobaciones heredadas, {result['passed']} nuevas y {result['existing']['passed']} de combate. Se repitieron desde el ZIP extraído. Economía/rescate: NUnit 18/18. Build: 0 errores y 2 avisos heredados de AudioDirector.
SHA256 del ZIP: {package['sha256']}.
{link(root/'Docs/MATRIZ_V111.md','Matriz con pendientes y límites')} · {link(root/'Docs/CAPTURAS_V111.md',str(len(shots))+' capturas auténticas')}.
Pendientes: acabado ambiental, mayor profundidad de habilidades, monedas separadas, revisión humana del teclado/FPS, recorrido I–V completo dentro de Windows y los contextos específicos marcados en la matriz. La pose final de derribo requiere revisión: su captura se tomó al comienzo de la animación. Esta entrega no afirma que todo V11.1 esté terminado ni que se haya alcanzado la calidad artística de referencia.
'''
(root/'Docs/ENTREGA_V111.md').write_text(delivery,encoding='utf-8')
print(json.dumps({'version':'0.4.2','originalsSHA':len(verified),'screenshots':len(shots),'matrixRows':len(rows),'exe':str(exe),'zip':package['zip']}))
