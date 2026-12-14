# Registro de cambios de Crónicas de Aethernia

Conservar entradas anteriores; añadir fecha, tareas, alcance, archivos y validación al terminar cada actividad.

## 2026-10-28 — Diagnóstico y preparación inicial

Tareas: PRE-01, PRE-02 y PRE-03. Alcance autorizado: analizar y preparar el proyecto, sin programar mecánicas.

Se localizó el proyecto real `ProyectoRPGRTS/` y se leyó íntegramente el GDD 0.2. Se revisaron escena, assets, scripts, prefabs, paquetes, ajustes e instalación del IDE. Resultado: plantilla URP organizada, una escena y ninguna mecánica propia implementada. Se distinguieron definiciones conceptuales, propuestas experimentales y decisiones pendientes.

Se crearon `AGENTS.md`, `CHECKLIST.md`, `PLAN_DESARROLLO.md` y este registro en la raíz de trabajo, fuera de Assets para no generar importaciones documentales. Se añadieron `.gitignore` y `.rgignore` para excluir cachés/archivos locales y acotar búsquedas. Se prepara `Docs/GDD_LECTURA.md` como copia textual consultable, conservando el Word original y las tablas.

Se verificaron Visual Studio Community 2026, la carga de trabajo ManagedGame, Visual Studio Tools for Unity y el paquete de integración Unity 2.0.26. No se instalaron extensiones adicionales: la integración necesaria ya está presente. No se modificó configuración global del equipo ni se añadieron servicios externos.

Validación realizada: inspección estática de archivos; versiones cotejadas con manifest/lock; lectura de todo el contenido del GDD y sus partes complementarias; revisión de escena y ausencia de código propio. Se capturaron hashes SHA-256 de los 60 archivos originales relevantes para comprobar que no se alteren. La búsqueda de errores C# en el log histórico no encontró coincidencias; hay avisos históricos de licencia/puerto cuya vigencia no está confirmada.

Validación documental completada: 303 párrafos con texto y dos tablas cubiertos en la copia de lectura; hashes SHA-256 de los 60 archivos originales idénticos; 26 tareas con todos sus campos, estados y dependencias válidos; documentos UTF-8 y exclusiones comprobados. PRE-03 completada. No se abrió Unity, no se compiló ni se probó Play Mode/build; no se declara verificada ninguna funcionalidad jugable.

Git local inicializado en esta raíz con identidad existente y sin cambiar configuración global; PRE-04 en curso hasta registrar y comprobar el commit inicial. Siguiente paso: completar Git y presentar el plan para su aprobación antes de BAS-01 y de cualquier implementación.

## 2026-10-28 — Cierre de preparación y verificación Git

Tarea PRE-04 completada: commit base `7e009d8` con 64 archivos fuente/documentales. Se verificaron exclusiones de Library, Logs, UserSettings y proyectos C# generados; estado limpio después del commit y ningún remoto configurado. Se utilizó la identidad Git existente. La escritura del índice y del commit requirió autorización del entorno, concedida para las operaciones locales.

La revisión de whitespace del estado inicial señala espacios ya existentes en YAML de Unity; se conservaron para respetar los originales. La revisión limitada a los siete documentos/filtros nuevos no detectó problemas. La copia textual del GDD incluye 303 párrafos con texto y dos tablas; los 60 archivos originales inventariados conservan sus hashes.

Se actualiza el checklist a 4 tareas verificadas y 22 pendientes. Se registrará este cierre en un segundo commit documental. No se cambió ningún asset, escena, paquete, script ni configuración Unity, y no se añadieron extensiones. Compilación, Play Mode y build siguen pendientes.

Siguiente actividad: PRE-05, aprobación del plan por el usuario según su prompt; después BAS-01. Ninguna mecánica está autorizada todavía.

## 2026-10-28 — Aprobación del plan e inicio de validación Unity

El usuario indicó «continua con el prompt» tras recibir el diagnóstico y el plan; PRE-05 queda aprobada. Se inicia BAS-01: importación, compilación, revisión de paquetes/referencias y entrada/salida de Play Mode con Unity 6000.5.8f1. La aprobación permite avanzar de forma incremental con la base técnica; no fija las reglas RPG, las tres clases ni otros diseños pendientes del GDD.

Archivos actualizados: checklist, plan y este registro. Resultado de ejecución Unity pendiente; no se marca BAS-01 como completada todavía.

## 2026-10-28 — BAS-01 verificada sin control de ventana

El usuario solicitó priorizar pruebas automáticas en segundo plano y autorizó continuar. Se incorporaron un lanzador PowerShell y un conjunto de pruebas de editor con EnterPlayMode/ExitPlayMode. El lanzador comprueba la versión instalada, el bloqueo real del proyecto, el código de salida y un XML nuevo con pruebas ejecutadas; no considera una ejecución sin resultados como válida.

Resultado: 3/3 pruebas aprobadas, sin omisiones, con Unity 6000.5.8f1 y salida 0. Se verificaron paquetes declarados frente a registrados, URP configurado, ausencia de scripts/referencias serializadas perdidos en SampleScene y entrada/salida real de Play Mode. Evidencia local: `ProyectoRPGRTS/Logs/Baseline-results.xml` y `Baseline.log`. No se utilizó la ventana de Unity en esta ejecución.

Durante la preparación se corrigieron referencias duplicadas en el asmdef, un nombre PackageInfo ambiguo y una API InstanceID retirada en Unity 6.5. Se adoptó EntityId y se repitió hasta compilar y pasar las pruebas. No se modificaron los paquetes para resolverlo.

Se inicia BAS-02 y la preparación de BAS-03 con una guía métrica, un generador de prefabs/escena que rechaza sobrescrituras y pruebas de dimensiones, colisiones y render. Todavía pendientes de generar y verificar. La escena original se conserva.

## 2026-10-28 — BAS-02 y BAS-03 completadas y verificadas

Unity generó seis prefabs con raíces a escala 1: cubo de 1 m, humano de 1,80 m, puerta con hueco 1,20 × 2,20 m, ventana con hueco 1 × 1,20 m, casa de 6 × 8 m y suelo de 40 × 40 m. Se crearon siete materiales URP compartidos y la escena independiente TechnicalSandbox, con calle marcada, obstáculo, paso estrecho, iluminación y cámara fija de inspección. Todos los GUID y `.meta` fueron generados por Unity. Se conserva también SceneTemplateSettings.json, añadido automáticamente por el editor al crear la escena.

El conjunto final aprobó 12/12 pruebas con salida 0 y ninguna omisión: regresión del entorno original, tamaños importados, colisiones de paso, referencias, materiales, suelo y Play Mode con render GPU. Se corrigió el SetUp de la prueba gráfica para soportar su reinvocación durante Play Mode antes de repetir el conjunto completo. La captura 1280×720 se revisó visualmente y se conservó en `Docs/Images/TechnicalSandbox.png`.

Documentación: `Docs/ESCALA_REFERENCIA.md` y `Docs/Historial/Validaciones/VALIDACION_BASE_TECNICA.md`, además del plan y checklist actualizados. Se registró en AGENTS.md la preferencia de validación en segundo plano y el requisito EntityId de Unity 6.5. La comparación Git no detectó cambios de contenido en SampleScene, el GDD, los paquetes ni los ajustes preexistentes.

Resultado acumulado: 8/26 tareas verificadas y 18 pendientes. La escena es un entorno técnico; no incorpora controles de cámara, selección/movimiento, navegación horneada, interacción, UI ni sistemas RPG/RTS completos. La build de integración se realizará en BAS-09. Siguiente tarea autorizada: BAS-04, cámara isométrica con desplazamiento y zoom.

## 2026-10-29 — Autorización del prototipo completo e implementación de la base

El usuario solicitó completar el prompt en segundo plano, eligió Guerrero/Mago/Monje y aprobó expresamente las reglas provisionales de `Docs/ESPECIFICACION_PROTOTIPO.md`. Se autoriza trabajar de forma incremental en todos los sistemas del prototipo descrito, conservando su carácter provisional y sin escribir historia definitiva.

Se generó PlayablePrototype.unity a partir de una copia de TechnicalSandbox, con cámara ortográfica controlable, héroe reutilizable, selección por ratón, movimiento por NavMesh, un objeto interactuable y HUD uGUI mediante prefabs/tema compartidos. El agente y el horneado usan radio 0,30 m y altura 1,80 m; se actualizó NavMeshAreas.asset de forma explícita. La escena de arranque de la build es la nueva escena; las anteriores se conservan en el proyecto.

Pruebas automáticas en curso para BAS-04–BAS-08. Todavía no se declaran verificadas ni se da la build por terminada.

## 2026-10-29 — Base jugable y prototipo vertical completados

Se cerraron BAS-04–BAS-09 con cámara controlable, selección, rutas completas de navegación, interacción por alcance y HUD medieval reutilizable. La base pasó 15/15 pruebas y su primera build arrancó sin ventana, caminó e interactuó con salida 0. Se resolvió la restauración de variables capturadas del test de UI después del cambio de dominio de Play Mode; no era un defecto del recorrido del player.

Con las reglas provisionales aprobadas se incorporaron estado compartido, JSON versionado, inventario/equipo, nombre y tres clases, turnos con iniciativa/d20/alcance/guardia, región y mazmorra, dos facciones, objetivo persistente, comercio, producción, taller con carving y una batalla RTS de seis contra seis. La escalada opcional transporta una victoria RPG como +4 de salud a los aliados; el calendario económico se pausa durante ambos combates.

La suite final aprobó 23/23, sin fallos ni omisiones. Incluye rechazo de cargas corruptas/no finitas, límites de inventario/acciones/movimiento, costes, persistencia, navegación modificada por taller, bloqueo de clics y escritura sobre la UI y todas las referencias serializadas de la escena. Se revisaron capturas en dos resoluciones y de los modos; los muros delanteros de la mazmorra se bajaron a parapetos para revelar el portal de salida sin cambiar su huella ni hacerlo transitable.

La build definitiva de Windows compiló (170.913.663 bytes, 37,42 s de compilación incremental) y su sonda independiente terminó con salida 0 en 7,40 s. El player comprobó recorrido, equipo, construcción, mazmorra/consecuencia, guardar/cargar, victoria RPG, orden de grupo y victoria RTS. El estado final contiene los cuatro hechos esperados, clase Mago y un taller. Las mediciones de frames/memoria pertenecen al modo de automatización y no se presentan como requisitos comerciales ni FPS con render.

Se entregó un ZIP portable de 71.065.469 bytes excluyendo símbolos Burst DoNotShip. Ejecutable, paquete y comprobantes permanecen en Builds/Logs excluidos de Git; el código, assets, pruebas, informes y capturas se registran. Unity reserializó perfiles/ajustes URP y batching al construir; se revisaron esas diferencias. No se modificó el GDD ni las escenas SampleScene/TechnicalSandbox y no se actualizaron paquetes.

El usuario aprobó también la hoja de ruta posterior. FUT-01 se cierra como planificación aprobada, con presupuesto/calendario comercial explícitamente diferidos antes de iniciar producción. EXP-01 se cierra como experimento mecánico/visual verificado y conservado opt-in; la evaluación humana de diversión y equilibrio sigue en esa hoja de ruta. No se afirma haber producido el juego comercial completo.

Documentos entregados: COMO_JUGAR.md, ESPECIFICACION_PROTOTIPO.md, ARQUITECTURA.md, VALIDACION_PROTOTIPO.md y PLAN_EXPANSION.md, junto con checklist/plan/historial actualizados. Resultado: 26/26 tareas del alcance aprobado cerradas y verificadas. Siguiente actividad futura: evaluación del prototipo con jugadores y elección de una fase de expansión concreta.

## 2026-10-30 — Inicio de fase 2 y auditoría

Tarea F2-01. El usuario autorizó auditoría de los doce sistemas, integración y mejoras pequeñas verificables, con propuestas previas para cambios grandes. Se conservan las 26 tareas anteriores. Se releyó el GDD íntegro mediante copia cuyo hash coincide con el Word, plan, registro, reglas/hoja de ruta y todos los scripts; Git limpio en c2da95a. Revisados XML 23/23, informe Build y comprobante smoke previos. Nueva repetición de base en curso.

Se abre Docs/Historial/Validaciones/AUDITORIA_FASE_2.md y siete tareas secuenciales. Hallazgos a reproducir: participantes RTS residuales y órdenes del héroe al cambiar modo; movimiento enemigo RPG sin ruta; ataques sin bloqueo geométrico; fallos de carga sin explicación y validación de cantidades/ciclos. No se implementan sistemas nuevos ni se considera realizada una sesión humana por ejecutar pruebas automáticas.

La repetición F2-01 produjo XML nuevo con 23/23 Passed (8,17 s de casos). El log confirma fin de pruebas, pero el proceso Unity devolvió -1073741819 durante el cierre nativo. Se conserva Phase2-baseline.log/XML; no se registra como ejecución integral con salida 0. Se añaden nueve regresiones de fase 2 antes de corregir, para reproducir modos, participantes residuales, geometría táctica, carga y validación extrema. Se prepara guion manual explícitamente pendiente.

F2-01: reproducción inicial ampliada 23/32 Passed, 9 fallos, salida 2. Ocho señalan fallos del producto; uno pertenece al test por una variable capturada por LINQ restaurada tras EnterPlayMode. Se corrigió el test con un foreach sin captura y se sustituyeron sobrecargas obsoletas por FindObjectsByType<T>() de Unity 6.5. Se conserva el XML/log de reproducción. El rival RPG saltó una barrera: ruta equivalente de 6,129754 m frente a 3 m permitidos. Se añade además comprobación de despliegue RTS bloqueado por taller persistente; verificación dirigida en curso antes de implementar F2-02.

F2-02: las dos pruebas RTS dirigidas fallaron antes de la corrección: supervivientes con rutas activas y batalla iniciada pese a taller en despliegue. Se conserva Phase2-rts-reproduction-results.xml/log. Implementado cierre de participantes transitorios al salir/cargar, Stop del héroe al entrar en gestión/RTS y parada de supervivientes. El RTS comprueba terreno, cápsula libre y conectividad de los doce puntos antes de crear agentes/cambiar modo; rechaza con mensaje sin alterar el mundo si hay un taller. No reserva terrenos ni elimina edificios del jugador. La victoria pasa a describirse como hecho guardado, sin afirmar conquista de un mapa inexistente. Pruebas dirigidas de aceptación en curso.

F2-02 verificada: 3/3 pruebas dirigidas, salida 0. F2-03 en desarrollo: se conserva el desplazamiento instantáneo del rival entre turnos, pero recorre hasta 3 m siguiendo esquinas de ruta completa; héroe no puede reponer turno ni encadenar órdenes mientras está en tránsito. Ataques de ambos participantes requieren línea física libre; la acción inicial por iniciativa también respeta alcance/obstáculo. No se añaden hechizos, animación o reglas RPG nuevas. Aceptación dirigida y regresión RPG/escalada en curso.

F2-03 verificada: 8/8 dirigidas aprobadas, salida 0, evidencia Phase2-tactical-results.xml/log. Se conservó la victoria RPG/escalada/RTS y se eliminaron el salto de barrera y la reposición de turno durante tránsito. F2-04 en desarrollo: cantidades acotadas y suma larga, ProductionCycle igual al ciclo del reloj guardado, mensajes de carga por causa sin reemplazar estado al fallar; interacción guardada por modo e IDs reconocidos. El HUD conserva motivos específicos (distancia/repetición) y muestra arma/armadura, estados de combate y modos indisponibles. Regresión de persistencia/UI/integración en curso.

F2-04 verificada: 8/8 dirigidas, salida 0 (Phase2-persistence-ui-results.xml/log). Se amplían los casos extremos para pasar también por JSON real. F2-05 inicia suite completa de 33 casos; F2-06 prepara sonda del player con aserciones de equipo, restauración efectiva de oro, un único edificio, pausa del reloj y retirada de participantes. La sonda ahora falla si falta el director; antes podía terminar anticipadamente sin comprobar el recorrido completo. Se conserva el GDD, todos los assets/escenas existentes y las 26 tareas anteriores byte a byte en su sección histórica. Verificación de .meta/GUID sin faltantes, huérfanos ni duplicados.

F2-05 aprobó inicialmente 33/33, cero omisiones, salida 0, y se inspeccionaron cinco capturas nativas. F2-06: primera build correcta (170.919.346 bytes, 65,52 s), smoke PASS/salida 0 en 7,12 s, pero log con aviso nativo de agente sin NavMesh. Se conserva la primera evidencia y no se acepta como cierre. Una repetición con stack completo confirmó aviso en arranque nativo; se leyó OnEnable/AddData del NavMeshSurface instalado, sin modificar paquetes/caché. Se difiere a Start la activación del agente de la instancia de escena mediante modificación puntual serializada (justificación técnica para tocar PlayablePrototype). Se añade regresión y rechazo del aviso/excepciones al lanzador del player. F2-05 reabierta hasta repetir suite/build.

F2-05 cerrada tras la corrección de arranque: 34/34, cero fallos/omisiones, salida 0, 8,66 s de casos excluyendo arranque/importación. Phase2-final-results.xml/log actualizados. Las cinco capturas se conservaron; 720p/mazmorra idénticas por hash y tres variantes revisadas nuevamente. Medición RTS editor GPU batch: 6,32 s, 6.278 frames de automatización, 687.901.244 bytes asignados en una muestra; no FPS ni memoria máxima de juego. Segunda build en curso; se comprobará player sin gráficos y con GPU sin interacción humana.

La segunda build compiló (170.919.383 bytes, 53,99 s, salida 0). El player corregido pasó sin gráficos (7,47 s) y con dispositivo GPU en segundo plano (7,22 s), ambos salida 0 y sin aviso de agente inválido/excepciones según el lanzador reforzado. Se conserva Phase2-final-player-smoke/log y Phase2-graphics-smoke/log. Se confirmó arranque en Intel UHD DX12 del player y capturas de editor en RTX 3050 Laptop; métricas batch no se presentan como FPS o requisitos mínimos. El guardado final tiene Mago, arma/armadura, un taller y cuatro hechos; limpieza de participantes y pausa del calendario verificadas. Paquete portable de fase 2 en verificación; F2-07 permanece pendiente.

## 2026-10-30 — Entrega técnica de fase 2

F2-01 a F2-06 completadas y verificadas; F2-07 continúa pendiente, con guion y doce comprobaciones humanas sin marcar realizadas. Se entregan checklist secuencial, auditoría con matriz real/propuestas, arquitectura/inventario/instrucciones actualizados y cinco capturas propias. Propuesta siguiente: sesión humana, después iteración acotada de feedback/ayuda/colocación y una muestra artística; no iniciar sistemas grandes ni transición compleja automáticamente.

ZIP portable Aethernia-Fase2-Windows.zip: 69.566.729 bytes, 305 entradas, CRC correcto, SHA-256 630b2c144c1f044d34bcf3395ab0bf03bdf68b1ef2ef21b66e934db9cfec22f2. Ejecutable comprobado contra el contenido del ZIP; paquete histórico conserva su hash. Pruebas finales 34/34, dos players salida 0, sin fallos NavMesh/excepciones. Se verificaron campos/estados de todas las tareas, 26 tareas históricas intactas, .meta/GUID sin problemas, runtime sin referencias UnityEditor/APIs retiradas, sintaxis PowerShell y diff sin errores de whitespace en fuentes/docs/scripts. GDD, escenas de referencia, prefabs, paquetes y ajustes conservados; PlayablePrototype solo añade override de habilitación inicial del agente por la incidencia reproducida.

La entrega se registra en un commit local de fuentes/documentación/evidencia visual. Builds/Logs/cachés siguen excluidos; no se publica a remotos ni se cambia configuración global. La incidencia aislada de cierre nativo del primer editor queda documentada y no se reprodujo en las verificaciones posteriores; no se afirma haber determinado su causa. Evaluación humana, tipografía con ventana/escalado real, equilibrio y diversión permanecen abiertos.

## 2026-10-30 — Fase 3, bloques A/B

Se leyó el prompt adjunto y se verificaron base Git cc9691d limpia, evidencia 34/34 y dos players de fase 2, hash GDD y herramientas locales. CLI Unity 6000.5.8f1 presente; sin herramienta Unity/MCP expuesta ni paquete MCP en manifest; sin instalaciones. Inspeccionados UI/escena/prefabs/materiales/referencias métricas y captura antes. Punto de control local codex/fase3-base-cc9691d.

F3-A01 y F3-B01 verificadas documentalmente. Se crea Documentacion/DIRECCION_ARTISTICA.md por ruta expresa del usuario, con paletas/materiales/iluminación/arquitectura, conceptos Guerrero/Mago/Monje/Pícaro y contrato futuro de hijo VisualRoot. Medidas aplicadas centralizadas en Docs/ESCALA_REFERENCIA.md; propuestas distinguidas. Checklist secuencial de ocho tareas, histórico conservado y F2-07 pendiente. Se mantiene uGUI; continúa primera mejora C1 de UI contextual, sin modificar mundo/reglas. D/E/C2 no se declaran implementadas.

F3-C01: aplicada UI contextual mediante ContextUiBuilder, con cuatro entradas sobre panel existente y acciones reutilizadas. Tema ampliado con tipografía/espaciado. Prueba dirigida 1/1, salida 0; catorce comprobaciones de layout, cambio de clase/equipo/comercio y listeners. Revisadas ocho capturas (siete contextos y Resumen 1080p). Se detectó el botón Interactuar deshabilitado pero aún visible fuera de exploración; ajuste pendiente antes de cierre. Regresión completa en curso; comparación de 76 bloques YAML no UI idénticos al punto de control. No se modifican modelos, colisiones, reglas o paquetes.

La primera regresión completa de C1 aprobó 35/35, salida 0. Se conserva Phase3-before-final-polish-results.xml/log. La inspección de capturas llevó a ocultar también Interactuar en RPG/construcción/RTS (antes solo estaba deshabilitado), sin cambiar el guardado o las reglas; nueva aserción verifica esa visibilidad en cada contexto. Repetición final completa en curso antes de build y commit funcional. F2-07 conserva su estado pendiente.

F3-C01/F3-F01 completadas y verificadas: cierre 35/35, sin fallos/omisiones, salida 0 y 8,33 s de casos. Interactuar ahora está oculto fuera de exploración y la aserción se repite en cada modo. Se conservaron ocho capturas representativas; las tres afectadas se revisaron nuevamente. La UI mantiene los mismos comandos y guardado, nombre/clase en Personaje y ayuda específica; 34 casos anteriores conservados con una adaptación de acceso al campo de nombre. F3-G01 inicia build y recorrido independiente. D/E/C2 y F2-07 pendientes; no se declara toda la fase 3 completada.

Revisión de diff C1: fuentes/docs/PowerShell sin errores de whitespace; seis campos m_Name vacíos nuevos conservan el espacio que escribe Unity en YAML. Se mantiene la serialización nativa, igual que en entregas anteriores; no es un fallo funcional. Commit de C1 preparado tras suite 35/35; sin cambios en paquetes/prefabs/escala del mundo.

## 2026-10-30 — Entrega A/B/C1 de fase 3

F3-G01 completada: build 170.931.692 bytes, 55,46 s, salida 0. Recorridos independientes sin gráficos (7,37 s) y con GPU RTX 3050 Laptop/DX12 (7,24 s) aprobados, sin excepciones/agentes inválidos. El slot de ensayo en Logs confirma Mago, espada/túnica, taller, reputación +10/-5 y hechos persistentes. No hay evaluación humana ni métricas comerciales de FPS.

ZIP Aethernia-Fase3-UI-C1-Windows.zip: 69.570.489 bytes, 305 entradas, CRC correcto, SHA-256 db2d6a04acb149d24635e05e85cd656d4875a4b2627f93a5ee1e0a693a800d48. Exe, DLL runtime y level0 coinciden con la build. Históricos preservados, cachés/builds/logs excluidos de Git. Ocho capturas reales de Play Mode revisadas y documentadas; layouts 7×2 resoluciones aprobados. Commits A/B 9f5f409 y C1 2316506; cierre documental/evidencia visual en commit local separado.

Estado de fase 3: 5/8 tareas verificadas; D/E/C2 pendientes. F2-07 continúa pendiente. La dirección estética y cuatro clases están documentadas como confirmaciones/propuestas; no se afirma creación de modelos definitivos ni muestra de escenario medieval. Siguiente actividad recomendada: D01, suelo/camino/fachada/decorados sobre una zona pequeña, respetando medidas/rutas, seguida de E01 y C02.

Verificación final G: GDD y capítulos históricos del checklist (26 iniciales + fase 2) intactos; F2-07 pendiente; fase 3 5/8 con todos los campos. Metadatos/GUID sin faltantes/huérfanos/duplicados, runtime sin UnityEditor/APIs retiradas, scripts PowerShell válidos. ZIP actual y dos históricos comprobados por hash; contenido actual exe/DLL/escena coincide con build. Diff confirma escenas de referencia, prefabs, reglas, NavMesh, sistemas no UI, paquetes y ProjectSettings sin cambios. Fuentes/docs/scripts sin problemas de whitespace; se preservan seis espacios nativos de YAML de Unity ya revisados. Se registra cierre local de documentación/capturas, sin publicación remota ni configuración global.

## 2026-10-30 — Inicio D01

El usuario autoriza únicamente escenario medieval y biblioteca visual, sin personajes definitivos ni mecánicas nuevas. Git limpio en 8197b5f; checkpoint codex/d01-base-8197b5f. GDD intacto por SHA-256; consultados AGENTS/checklist/dirección artística/medidas y autoría de escena. No hay herramienta Unity/MCP expuesta; se usa Unity CLI 6000.5.8f1 existente sin instalar dependencias.

Plan acotado: materiales URP y texturas procedurales propias, piezas modulares de fachada/techo/vanos, barril/cofre/caja/vegetación y superficies; presentación sobre colliders/NavMesh anteriores. Ajuste de luz/encuadre inicial con controles de cámara conservados. Comparar firmas de física, navegación real por puerta y snapshots a encuadre común; suite previa más verificaciones D01, build y smoke. No se marca completado hasta verificar.

## 2026-10-30 — Autoría y revisión D01

Recorrido previo 1/1 aprobado antes de alterar la presentación; registros D01-before-results.xml/log conservados. Creación única mediante MedievalQuarter: once prefabs visuales, ocho materiales URP Lit compartidos, dieciséis mapas procedurales propios de 512² y mallas métricas. Sin descargas ni dependencias nuevas. Source renderers ocultos, GameObjects lógicos/colliders conservados; firmas físicas y SHA-256 del NavMesh idénticos antes/después. Casa, cubierta y módulos anidados; barril/cofre/cajas y plantas bajas; suelo/camino/luz renovados. Escenas/prefabs técnicos originales intactos.

Primeros tres casos D01 aprobados. La revisión de imágenes detectó juntas de piedra/pizarra demasiado oscuras y una unión cruzada del camino: corregidos mediante refinado de assets propios, preservando GUID. Se añaden soportes visuales bajo la ventana de referencia y se ajusta encuadre inicial; no se introduce física nueva.

Prueba aislada de cámara primero falló (esperaba tamaño 12, obtuvo 7): Mathf.Sign(0) provocaba acercamiento cada frame. Corrección limitada en IsometricCameraRig.Update para conservar cero cuando no hay rueda. No se cambian controles ni reglas. Se conserva D01-idle-before-fix-results.xml/log. Cuatro casos dirigidos posteriores aprobados, salida 0; se reemplaza además una llamada de búsqueda obsoleta por la sobrecarga actual de Unity 6.5 antes de la regresión final.

Se inspeccionaron ocho vistas comparables reales de Play Mode (sector/fachada y UI 720p/1080p). «Antes» reconstruye temporalmente renderers/materiales/luz técnica conservados; «Después» activa D01, ambos con cámara corregida y encuadre idéntico por par. La comparación nunca guarda esos cambios temporales. La revisión detectó recorte de chimenea en la vista general; ampliado ese encuadre para la captura final. Firma física/nav y navegación de puerta/cofre/obstáculo verificadas. Regresión completa en curso; aún sin declarar validada la build final o sesión humana.

## 2026-10-30 — Cierre técnico D01

Regresión final 39/39 aprobadas, cero fallos/omisiones, salida 0, 8,13 s de casos; D01-final-results.xml/log conservados. Sin avisos C# de API obsoleta, excepciones ni agentes inválidos en esa ejecución. Ocho capturas finales copiadas a Docs/Images y revisadas; sector incluye la chimenea completa y UI comprobada a 720p/1080p. Once prefabs visuales con raíces métricas, ocho materiales compartidos, dieciséis mapas propios y veintitrés mallas usadas. Grupo D01: 9.312 triángulos/113 renderers; no se confunde con un perfil de FPS/draw calls. Casa modular anidada; materiales reutilizados por instancia, sin pooling/LOD preventivo.

Build Windows: 175.686.522 bytes, 258,73 s incluyendo shaders nuevos, salida 0. Recorrido independiente sin gráficos: PASS, 9,02 s; con GPU RTX 3050 Laptop: PASS, 7,16 s; ambos salida 0, sin excepciones ni agentes inválidos según lanzadores. Comprobantes y logs D01-headless/graphics preservados. ZIP Aethernia-Fase3-D01-Windows.zip: 72.545.489 bytes, 305 entradas, CRC correcto; SHA-256 8e2262f981164205e658476d594ad03526c5128d04d6fbe821fac33a1c736111. Exe, DLL runtime y level0 coinciden con build; tres ZIP históricos intactos por hash.

CHECKLIST F3-D01 completada y verificada: fase 3 pasa a 6/8, E01/C02 pendientes; F2-07 sigue sin sesión humana. Se entregan informe/límites, instrucciones, biblioteca, medidas centralizadas y registro de procedencia propia. No hay corte contextual de techo ni física incluida en nuevos prefabs; conservar proxies existentes en esta escena y validar física al reutilizar en otro mapa. No se declara arte definitivo ni validación humana de diversión/accesibilidad.

Revisión Git: punto previo codex/d01-base-8197b5f (8197b5f); rama de trabajo codex/d01-medieval-quarter. Los 245 bloques originales de escena sobreviven; 122 nuevos y cambios de presentación/luz/encuadre, sin cambios en scripts de reglas/sistemas salvo la corrección mínima de cámara. Escenas de referencia, prefabs técnicos, paquetes, ProjectSettings, NavMesh y GDD intactos. Metadatos sin faltantes/huérfanos/GUID duplicados y mallas sin assets sobrantes. Fuentes/docs/PowerShell sin errores de whitespace; se conserva la serialización YAML nativa de Unity. Se registra commit local de D01; sin publicación remota ni instalaciones nuevas.


## 2026-10-30 — Inicio E01

D01 limpio en ca5ba35, 39/39 y builds anteriores preservadas. GDD conserva su hash; revisadas dirección artística, contrato VisualRoot, estado/clases/controlador y criterios E01. Checkpoint codex/e01-base-ca5ba35 y rama codex/e01-character-visuals. Sin herramienta Unity/MCP expuesta; se usa CLI 6000.5.8f1 instalado, sin plugins nuevos. Plan: demostrar oclusión del techo y validar recorte visual reversible; luego catálogo de tres prefabs métricos, presentador por eventos y equipo visual ligado al estado real. No alterar reglas/controlador/guardado ni completar evaluación humana.


## 2026-10-30 — Implementación y regresión E01

Oclusión demostrada por intersección de un mesh real del techo con el rayo al héroe; render comparativo oculto/visible. RoofCutaway oculta solo renderers, restaura al salir/desactivar y no toca física, materiales o controles. Los primeros ensayos fallaron por una clausura con variables locales creada antes de EnterPlayMode que no sobrevivió a la recarga; sustituida por bucle explícito. El ensayo de diagnóstico posterior solo falló al rechazar sus propios Debug.Log; retirados. Se conservan logs inicial/diagnóstico. No se atribuyen esos fallos al juego o a la API de cámara.

Autoría única CharacterVisuals: tres modelos genéricos geométricos, catálogo compartido, ocho materiales con mapas D01 reutilizados, cinco prefabs (clases y dos equipos) y veintiuna mallas. Presentación por eventos en VisualRoot de la instancia de héroe; controlador/collider/agente y prefab técnico intactos. CharacterVisualModel refleja Weapon/Armour; bastón/escudo guardados solo son referencia de diseño sin estadísticas. Presentador reversible y fallback de configuración inválida sin acumular modelos. Consolidación de autoría reutilizada con parámetro de carpeta, sin reestructurar D01.

Tres casos dirigidos aprobados. Revisión de siete imágenes llevó a aclarar acero y corregir coronilla mediante assets propios, sin regenerar escena o cambiar GUID. Regresión final 42/42, 0 fallos/omisiones, salida 0; 7,83 s de casos, excluidas recargas/arranque. Sin avisos C# o excepciones en log final. Verificados pasos/colliders/selección, clases/equipo/carga, cámara/cubierta, UI y regresión de RPG/RTS/construcción/economía/guardado. Fichas e importación futura documentadas; no se afirman animaciones/modelos definitivos ni evaluación humana. Build independiente en curso.

## 2026-10-30 — Entrega E01

Build Windows aprobada: 178.001.257 bytes, 45,46 s, salida 0. Player independiente sin gráficos PASS 7,50 s; con GPU RTX 3050 Laptop PASS 7,33 s; ambos salida 0 y sin excepciones/agentes inválidos. Se preservan E01-build-summary/log, E01-final-results.xml/log y E01-headless/graphics-smoke/player.log. ZIP Aethernia-Fase3-E01-Windows.zip: 73.584.566 bytes, 305 entradas, CRC correcto; SHA-256 1fd5dd2ba203a288557f497c30ddea607e955b17f59fe3369bf0b8ae14f6e61c. Exe/DLL runtime/level0 coinciden con build; cuatro paquetes históricos intactos por hash.

F3-E01 completada y verificada: fase 3 pasa a 7/8 (C02 pendiente); F2-07 humana pendiente. Siete capturas reales preservadas en Docs/Images; fichas de clase, medidas, importación, fallback, equipo y límites en E01_PERSONAJES.md. La entrega conserva los 367 bloques D01 de escena y añade once; biblioteca D01, prefab técnico del héroe, reglas, NavMesh, paquetes/ProjectSettings y GDD intactos. Metadatos sin faltantes/huérfanos/GUID duplicados. Las figuras son geométricas y estáticas; no se declaran arte, razas, criaturas, rigs o animaciones definitivos. Siguiente actividad recomendada: revisión humana de legibilidad/oclusiones/equipo, seguida de un modelo piloto importado conforme al contrato, sin iniciar C02 automáticamente.

Se registra la entrega en un commit local de la rama codex/e01-character-visuals, con recuperación codex/e01-base-ca5ba35; sin remotos, herramientas nuevas ni cambios globales. Se conservan la serialización YAML nativa de Unity y todos los historiales del checklist; fuentes/docs/scripts revisados antes del commit.


## 2026-10-30 — Inicio E02

Base E01 limpia 2d95959, checkpoint codex/e02-base-2d95959 y rama codex/e02-humanoid-pipeline. GDD preservado por hash; consultados contrato E01, dirección, clases/equipo/controlador y criterios del prompt. Inventario Assets: cero FBX/modelos intercambiables, Avatars, clips o controllers de animación existentes. Sin herramienta Unity/MCP expuesta; se conserva Unity 6000.5.8f1/URP y la CLI instalada. Alcance: infraestructura nativa de importación y validación, candidato Monje vacío, siete estados sin movimientos ficticios y bindings visuales sobre Weapon/Armour existentes. Recurso y clips reales quedan pendientes separados; no se altera inventario/combate ni se inicia arte definitivo.


## 2026-10-30 — Preparación y pruebas dirigidas E02

Se crea una plantilla Monje vacía (sin Renderer/Avatar), perfil de siete clips nulos y grafo Idle/Walk/Run/Attack/Defend/Hit/Defeat. El catálogo conserva Prefab E01 y añade candidato Humanoid; plantilla inválida mantiene el Monje anterior. Driver solo observa agente y parámetros visuales, sin root motion/eventos de clips; no activa Animator sin rig/Idle aplicado. Bindings de ropa/armadura/arma/bastón/accesorio observan Weapon/Armour, sin nuevos ítems/slots persistentes; campos E01 siguen compatibles. Herramientas editor nativas configuran FBX, auditan y preparan candidatos sin activarlos ni sobrescribir prefabs. No se cambia ningún sistema de reglas.

Primera prueba FBX falló por la sintaxis/cabecera del archivo ASCII técnico, no por un recurso humanoide; corregidos cabecera y normales/UV del fixture. Se preserva E02-first-results.xml/log (3/4). Cierre dirigido posterior 4/4, salida 0: importación FBX nativa de cubo 1x1x1 m, flags Human comprobados sin fingir un rig humanoide, rechazo de candidato incompatible, limpieza del fixture, bindings/guardado v1, fallback y lectura de movimiento sin animaciones. Grafo/perfil rechazan clips vacíos/no humanos. E02-targeted-results.xml/log y comprobantes FBX/estructura conservados. Regresión completa en curso; modelo/Avatar/clips reales y UI manual del workbench pendientes de recursos/revisión.

## 2026-10-30 — Entrega de infraestructura E02

Regresión completa 46/46 aprobadas, cero fallos/omisiones, salida 0; 8,03 s de casos (arranque/recargas excluidos). E02-final-results.xml/log conservados. Sin errores/avisos C# ni excepciones en el log final. Build Windows 178.013.219 bytes, 64,97 s, salida 0. Recorridos independientes sin gráficos 7,40 s y con GPU RTX 3050 Laptop 7,38 s, ambos PASS/salida 0 sin excepciones/agentes inválidos; E02-build y E02-headless/graphics preservados.

ZIP Aethernia-Fase3-E02-Windows.zip: 73.589.346 bytes, 305 entradas, CRC correcto; SHA-256 23a51daced714b1fc4fe9e3e8b9202b5966dcb78f5c922b1b38ddf92b180a83c. Exe/DLL runtime/level0 coinciden con build; cinco ZIP anteriores conservan su hash. La build sigue usando E01; el flujo de importación es una herramienta de editor, no un personaje nuevo en la build.

F3-E02 infraestructura completada y verificada. F3-E02-M (modelo/rig real), F3-E02-A (siete clips, retargeting y adaptación de eventos de acciones) y F2-07 humana permanecen pendientes. No se afirma haber importado un personaje humanoide real, reproducido animaciones o usado manualmente el workbench con recursos ausentes. Manifiesto exacto, instrucciones y límites en Docs/E02_IMPORTACION_HUMANOID.md. No iniciar la siguiente fase automáticamente.

Escenas, prefabs/materiales/meshes E01/D01, física/NavMesh, reglas, GDD, paquetes y ProjectSettings intactos. El catálogo preserva GUID y alternativa; solo añade el candidato vacío. Todos los historiales previos del checklist preservados. Metadatos sin faltantes/huérfanos/duplicados; .gitkeep ignorados por Unity conservan carpetas de recursos vacías. Cambios locales en codex/e02-humanoid-pipeline con checkpoint codex/e02-base-2d95959; sin remotos, instalaciones ni configuración global.


## 2026-10-30 — Inicio E02-A artístico

Git limpio 69c78eb; checkpoint codex/e02-arte-base-69c78eb y rama codex/e02-a-monk-art. Leídos brief adjunto, dirección/contrato E02 y pasaje artístico del GDD con hash intacto. Captura del usuario preservada en Documentacion/Personajes/Referencias, solo como fuente de estudio fuera de Assets. Se distinguirán observaciones, requisitos del brief e interpretaciones. Se aplica skill imagegen para una hoja conceptual 2D original, pendiente de aprobación; no FBX ni animaciones. Se conserva el ID anterior F3-E02-A (clips) y se registra la actividad artística como F3-E02-ARTE-01 más aprobación pendiente F3-E02-ARTE-AP.


## 2026-10-30 — Entrega de propuesta artística E02-A

Ficha MONJE_DISENO_BASE.md con doce apartados, referencias visibles/directrices/interpretaciones distinguidas, talla de brief 1,78 m, paño sobre hombro izquierdo, paleta HEX, materiales, vistas, piezas modulares, requisitos Blender/FBX/Humanoid y riesgos de tela/manos en siete estados. Dorso, cierres, rostro/piel y calzado se señalan como propuesta original. No copiar emblemas/collares/bases. Dirección/fichas anteriores y protocolo E02 enlazados, sin reconstruir sistemas.

Herramienta integrada image_gen.imagegen mediante skill imagegen: generada una hoja raster 2D original de 1536x1024, seis vistas/poses y detalles; prompt exacto y PNG copiados al workspace fuera de Assets. Revisada continuidad de hombro/ropa/figura, pies completos, paleta general y ausencia de bases. La proyección y manos no certifican medidas, topología o skinning; discrepancias se resolverán en modelado futuro. No .blend, FBX, rig, texturas PBR o animaciones creados. Referencia PNG usuario SHA-256 75fee9b94d04919cbb0170c08e1b70d5345eb703c3cfb1733446c1d41c9e2a08; concepto SHA-256 6da0717d6f5682ce80e9d22992f4b92ad990404c6c695f078b1b659b814fbdb1.

F3-E02-ARTE-01 completada como entrega de documentación/concepto; F3-E02-ARTE-AP pendiente y todo el diseño sigue PROPUESTO. Se conserva F3-E02-A (animaciones) sin reutilizar ID. No se reemplaza el Monje E01 ni se modifica cápsula, catálogo, prefabs, mecánicas o guardado; 1,78 m no se aplica a Unity. El diff del proyecto está vacío y el GDD conserva su hash. No se ejecutan Unity/Blender, tests o build nuevos por una entrega exclusivamente documental y raster; se consultó evidencia E02 46/46 y build previa como historial. F2-07, modelo/Avatar/clips reales y aprobación artística siguen pendientes. Commit local de propuesta en codex/e02-a-monk-art; sin instalaciones ni publicación remota.


## 2026-10-30 — Inicio E02-B

Git limpio afa1e7e, checkpoint codex/e02-b-base-afa1e7e y rama codex/e02-b-monk-proxy. El nuevo prompt autoriza implementación provisional basada en el concepto; no se interpreta como aprobación de arte final o permiso para FBX/rig/animaciones definitivos. Revisados contrato E02, catálogo/modelo, HUD/autoría uGUI, ficha/concepto y GDD por hash. Sin herramienta Unity/MCP expuesta; Unity CLI existente. Plan acotado: proxy de mallas horneadas por material (sin primitivas runtime), dos materiales nuevos con texturas compartidas, equipo E01 reutilizado, alternativa original preservada, y tarjeta de clase dentro del panel existente con recorte UV de la hoja original (sin editar el PNG). Física/clases/guardado y Guerrero/Mago se conservan; validación antes de cierre.

## 2026-10-30 — Entrega E02-B: Monje provisional e ilustración de clase

Monk_ConceptProxy de 1,78 m, cabeza rapada/torso parcial, paño naranja asimétrico, faja/pantalón oscuros, vendas y calzado ligero. Seis mallas horneadas por material; 5.252 triángulos y 10 renderers incluyendo equipo inactivo. Dos materiales URP nuevos con mapas D01 compartidos; piel/vendas/cuero/detalles E01 reutilizados. Espada/sobrevestido E01 anidados y activados por CharacterVisualModel, sin reescribir inventario/controlador. Catálogo cambia solo Prefab del Monje y datos opcionales de ilustración/UV; candidato vacío E02 preservado. Variante E01, Guerrero y Mago intactos.

ClassReferenceCard reutiliza panel Personaje/MedievalTheme y muestra recorte frontal proporcionado, nombre y estadísticas base actuales. PNG original E02-A copiado sin alterar bytes (SHA 6da0717d6f5682ce80e9d22992f4b92ad990404c6c695f078b1b659b814fbdb1); recorte nativo RawImage.uvRect/AspectRatioFitter, sin nueva imagen generada o edición raster. Captura de referencias del usuario fuera de Assets. HUD mantiene selección y suscripciones; la tarjeta se oculta en otras clases/páginas/modos. Escena añade únicamente tarjeta/enlace; firma física y NavMesh iguales. Sin paquetes/herramientas instalados.

Unity exacto 6000.5.8f1: generación una sola vez salida 0; pruebas dirigidas 3/3 y regresión **49/49**, cero fallos/omisiones, salida 0 (casos 6,89 s, recargas excluidas). Verificados Monje/estadísticas, raycast y selección, ruta real/cofre/interacción, inventario/equipo, guardado aislado/carga, victoria RPG, URP/geometría y UI 720p/1080p. Siete capturas reales GPU revisadas, incluida comparación E01/E02-B con misma cámara/luz/posición; acercamiento 2,35 m solo durante captura, sin cambiar cámara guardada. Build 178.268.191 bytes, 53,44 s, salida 0; recorridos nativos sin gráficos 7,29 s y GPU RTX 3050 Laptop 7,87 s, ambos PASS/salida 0, sin excepciones/agente inválido. Sin errores/avisos C# en logs finales. Evidencia E02B-* conservada en Logs e imágenes en Docs/Images.

ZIP Aethernia-Fase3-E02B-Windows.zip: 73.710.653 bytes, 305 entradas, CRC correcto, SHA-256 fd91da79bf62154eb5569fbb90bf3863d667fd002bbc3dcdad0ea400b6ce956d. Exe/DLL runtime/level0 iguales por hash a build probada; seis archivos históricos conservados. Checklist F3-E02-B completado como identidad **provisional**; guías/escala/arquitectura/plan/inventario y COMO_JUGAR actualizados. Informe único Docs/Historial/Etapas/E02B_MONJE_PROVISIONAL.md con límites y sustitución futura.

No se afirma escultura/rig/animaciones o arte final. Manos, articulaciones y paños simplificados; armadura genérica con posibles intersecciones; equipo en postura estática. Pruebas automáticas/revisión de capturas no son sesión humana. F3-E02-M, F3-E02-A (clips), F3-E02-ARTE-AP, F2-07 y C02 siguen pendientes; no se inicia otra fase. GDD, reglas/guardado v1, D01/E01, recursos E02, paquetes y ProjectSettings preservados; 259 metadatos/GUID sin faltantes/huérfanos/duplicados e historial previo de checklist intacto. Cambios locales en rama codex/e02-b-monk-proxy; sin publicación remota o configuración global.


## 2026-10-30 — Inicio C02

Git limpio 25c1a10, checkpoint codex/c02-base-25c1a10 y rama codex/c02-medieval-ui. Brief C02 autoriza rediseño completo de presentación, no de mecánicas. GDD §12.5/hash, tema/controles/prefabs existentes e informes revisados. Tres referencias privadas fuera de Assets; no se tratan como capturas Unity. Skill imagegen integrada genera atlas original; prompt y PNG preservados. Plan secuencial C02.1..6 en informe; uGUI se conserva. HUD compacto/ventanas cerrables/ficha compartida/inventario seleccionable y contexto por modalidad reutilizan comandos. No minimapa, compañeros, niveles o habilidades nuevos. F2-07 sigue pendiente; generar y validar antes de cierre.


## 2026-10-30 — C02: autoría y correcciones de aceptación

Atlas original por imagegen integrada, prompt exacto y PNG íntegro preservados; cuatro sprites/nine-slice y dos retratos de modelos propios horneados en Unity. HUD compartido conserva suscripciones/acciones; vistas compacta/inventario solo presentan datos/selección. Primera compilación detectó método Image que ocultaba el tipo UI; renombrado. Generación posterior salida 0, sin cambios de física/NavMesh. Primeros ensayos detectaron overrides anidados con tamaño perdido, texto UTF-8 recodificado, etiquetas estrechas y orden de dibujo que ocultaba botones tras fondos. Afinación de UI desacopla instancias de esta escena conservando los prefabs fuente; corrige tamaños/captions y orden. Capturas de los ensayos y resultados fallidos quedan en Logs/C02-first/second/full-first/third.

Se amplía QA para comprobar raycast superior de cada botón a cuatro resoluciones: los rectángulos en pantalla por sí solos no detectaban oclusión. Ensayo dirigido posterior 2/3: layouts y estilo aprobados; fallo restante en prueba de inventario por cierre capturado en IEnumerator que no sobrevivía al domain reload. Trasladado a helper normal, sin modificar lógica del juego. Prueba histórica que buscaba por GameObject.Find un botón ahora oculto se adapta para comprobar ocultación y bloqueo, conservando aceptación de navegación/encuentro. Suite final en curso; F2-07 no realizada.


## 2026-10-30 — Entrega C02

Suite final 52/52 aprobadas, cero fallos/omisiones, salida 0; 7,57 s de casos, recargas/arranque excluidos. Tres pruebas C02 más 49 previas; 44 layouts nativos GPU (once estados por cuatro resoluciones), límites/tamaños/textos y raycast superior de cada botón. Comprobados nombre/tres clases/retratos, inventario seleccionado/equipo/ración/comercio, ausencia de duplicación de eventos y guardado aislado/carga. Regresión de mundo/navegación/mazmorra/economía/construcción/reputación/RPG/RTS conservada. Trece capturas representativas en Docs/Images (dos históricas E02-B y once actuales), revisadas. Fuente/arte/personajes siguen provisionales, sin sesión humana.

Build Windows Succeeded/salida 0, 183.099.535 bytes y 39,44 s; recorridos independientes sin gráficos 7,06 s y con GPU RTX 3050 Laptop/Direct3D 12 7,31 s, ambos PASS/salida 0. Sin errores/avisos C#, excepciones o fallos de agente en logs finales. Comprobantes C02-final/build/headless/graphics en Logs. ZIP Aethernia-Fase3-C02-Windows.zip: 77.005.206 bytes, 305 entradas, CRC correcto; SHA-256 2629012e4853500e12fbd495dbd1129452f2d80500f1c4b08d8ef2e00a8e734d. Exe/DLL runtime/level0 coinciden con build; siete ZIP históricos intactos.

Atlas compartido SHA-256 7ba8dda76e69a8c5abebc881c770e412103251f519e9564862d734111e404693; recurso nativo editor ~11,21 MB, 95 Graphic totales incluyendo inactivos, un Canvas/cámara de juego. Franjas permanentes 23,29 % de pantalla; métricas no equivalen a FPS/GC/draw calls ni a rendimiento mejorado demostrado. Contraste base calculado 12,15:1 texto/madera y 9,55:1 pergamino/tinta, sin certificar todos los píxeles. 278 metadatos/GUID sin faltantes/huérfanos/duplicados; GDD/hash, modelos/materiales, física/NavMesh, mundo/guardado v1, prefabs UI históricos, paquetes y ProjectSettings intactos; historial previo del checklist conservado.

C02.1..6 cerradas dentro del nuevo alcance autorizado. Informe único Docs/Historial/Etapas/C02_INTERFAZ_MEDIEVAL.md, checklist/guías/plan/arquitectura/inventario/AGENTS actualizados. F3-C02 histórico no certifica minimapa ausente; F2-07, aprobación artística, personajes/rig/clips definitivos siguen pendientes. Siguiente recomendación: revisión humana de C02, sin iniciar otra fase. Commit local en codex/c02-medieval-ui, sin remotos, instalaciones o configuración global.


## 2026-10-31 — Conexión de GitHub y ramas main/dev

Raíz Git C:/Users/Mathy/Desktop/PROYECTO GAME, estado inicial limpio en cacad54 y 14 commits en una cadena. Remoto https://github.com/MathiasMerino/RPGRTS.git vacío: cero referencias y tamaño 0 por API; público y main ya predeterminada. Autenticación existente mediante Git Credential Manager con cuenta autorizada; tokens solo en memoria, sin guardarlos en archivos/URL/logs ni solicitar nueva autenticación.

Revisión de los 757 blobs del historial, 682 versiones de texto por patrones: sin credenciales candidatas o rutas generadas/sensibles versionadas; mayor blob 3.003.405 bytes, ninguno supera 10 MiB. .gitignore Unity correcto para cachés/IDE/logs/builds/.env; se añaden extensiones de claves/certificados/keystores. No se precisa Git LFS, migración o reescritura del historial. La revisión es por patrones y no garantiza ausencia absoluta de secretos.

Se añade origin sin reinicializar Git, se crean solo main/dev y se publica la base cacad54 con push atómico normal y upstreams. HEAD remoto y origin/HEAD apuntan a main; dev queda activa. La API confirma ambas ramas idénticas y las 615 rutas/blob SHA de la base iguales al árbol local. Clonación independiente desde GitHub conserva los 14 IDs originales y supera git fsck --full --no-reflogs. Referencias históricas master/codex y checkpoints se conservan localmente, sin publicarlas en bloque o borrarlas.

AGENTS.md define main estable con aprobación de PR dev → main, desarrollo en dev y ramas temporales feature/*, fix/* y test/* desde dev; PR hacia dev con alcance/evidencia, merges que conservan commits y sin push forzado. La primera base es autorizada por la petición de conexión, sin convertir F2-07/arte final en aprobados. Informe Docs/GITHUB_FLUJO.md y GH-01 en checklist; documentación/ignore se incorporan con commit normal y avance fast-forward de main, seguido de publicación y comprobación final de ambos árboles/remotos/limpieza. Evidencia GitHub-* en Logs. Sin jugabilidad, Unity, paquetes, ajustes, instalación, permisos/protecciones, visibilidad o configuración global modificados; no se vuelven a ejecutar tests/build por esta tarea.


## 2026-10-31 — Gitignore para evaluación docente

Estado inicial limpio en dev, 5a2e3ce. El usuario solicita excluir archivos innecesarios para evaluación posterior. Se adapta el .gitignore existente, con comentarios y rutas de Unity ancladas a ProyectoRPGRTS para no ocultar carpetas Library/Logs/Build legítimas dentro de Assets. Se excluyen cachés, temporales, ajustes locales, outputs, perfilado/grabaciones, estado de IDE, soluciones generadas, informes de fallos, credenciales/certificados y archivos auxiliares del sistema. No se ignoran globalmente .dll, .fbx, .png, .unity, .asset o .meta; se conservan Assets, Packages/manifest y lock, ProjectSettings, Tools, GDD y evidencias documentales.

README.md orienta al docente: abrir la subcarpeta Unity con 6000.5.8f1, esperar importación/restauración, cargar PlayablePrototype y Play; enlaces a controles, GDD, arquitectura, checklist e informe C02. Se distingue la evidencia histórica de 52 pruebas de una ejecución nueva. Validación git check-ignore --no-index: 18 casos correctamente excluidos, 19 conservados y los 616 archivos ya versionados no quedan ocultos; enlaces README y diff correctos. Comprobante local GitIgnore-docente-verification.json en Logs. Cambio pequeño de configuración/documentación en dev; sin modificar main, eliminar archivos/commits, cambiar jugabilidad o repetir tests/build Unity. F2-07 y recursos finales siguen pendientes.


## 2026-10-31 — Hoja conceptual Monje v02

Nueva solicitud artística: Monje adulto original, atlético/rapado, ropa asimétrica naranja/ocre, faja/pantalón oscuros, vendas beige, calzado ligero y accesorio monástico discreto. Skill imagegen/herramienta integrada genera hoja 2D 1536×1024: frente, perfil, espalda, 3/4, pose neutral y guardia; cuatro detalles de vendas/calzado/tejido/faja y paleta. Revisados coherencia de lado del hombro, cuerpo completo, silueta y materiales. PNG y prompt exacto guardados en Documentacion/Personajes/Conceptos/MONJE_HOJA_PROPUESTA_v02.*, sin sobrescribir v01. SHA-256 b0c0878974d4896414f614c6bc397221a46f96f18641aa7e4b4c12e3455b65a9.

F3-E02-ARTE-02 completa como entrega de imagen propuesta. No se modifica Unity, controlador, modelos, catálogo o UI, ni se afirma FBX/rig/animación o medidas calibradas; no se repiten pruebas/build por cambio exclusivamente documental/raster. La aprobación artística final y evaluación humana permanecen pendientes. Guardado local de la propuesta; esta solicitud no publica la imagen en GitHub ni sustituye el arte vigente.


## 2026-10-31 — Hoja conceptual Guerrero v01

Skill imagegen/herramienta integrada: generada hoja 2D original 1536×1024, Guerrero adulto robusto con rostro serio, acero/cuero funcionales, protección de torso/hombro/antebrazo, cinturón, botas resistentes, faldón corto y espada proporcionada. Presentación neutra y paleta sobria coherentes con el Monje; sin ornamentación fantástica excesiva. Incluye cuatro vistas, pose neutral, guardia de espada y grupos de detalle de armadura, cuero/cinturón, guante/brazal, bota/suela y arma/empuñadura. Revisada continuidad general de figura, silueta, mano de espada y encuadre completo. PNG/prompt exacto preservados en Documentacion/Personajes/Conceptos/GUERRERO_HOJA_PROPUESTA_v01.*; SHA-256 cf4a92e58101b073cdb12a7ef94cd734ba7d3ba5ae2e96c02c1327210f738705.

F3-ARTE-GUE-01 completa como entrega de propuesta 2D, sujeta a revisión artística. No se crea o integra modelo/rig/animaciones; no se modifican clases, UI, catálogo, controlador o arte vigente. La talla 1,86 m del prompt solo orienta proporciones de esta propuesta y no cambia las medidas E01 ni certifica escala de la lámina. No se repiten tests/build de Unity; F2-07 y aprobación de arte final siguen pendientes. Commit local, sin publicar en GitHub esta solicitud artística.


## 2026-10-31 — Hoja conceptual Mago v01

Skill imagegen/herramienta integrada: hoja 2D original 1536×1024, Mago masculino adulto de silueta vertical y complexión normal/delgada, expresión reservada, túnicas en capas azul grisáceo/púrpura apagado, cuero marrón, lino beige y metal discreto. Bastón fino, grimorio sujeto al cinturón, bolsas/contenedores de componentes y capucha bajada; efecto de conjuración leve sin ocultar cuerpo/mano. Incluye cuatro vistas, pose neutral con bastón separado, conjuración y cinco detalles de bastón, grimorio, cinturón, tejidos y accesorios. Revisadas figura completa, continuidad general del diseño y coherencia de presentación con las hojas Monje/Guerrero. PNG y prompt exacto en Documentacion/Personajes/Conceptos/MAGO_HOJA_PROPUESTA_v01.*; SHA-256 d11938b0d5125f2e11e698469173c3596956b7a8fa4d2a9150c7053b378ecb29.

F3-ARTE-MAG-01 completa como entrega artística propuesta, pendiente de revisión final. No se modifica Unity, clase, UI, catálogo, materiales o controlador vigente; no se produce FBX, rig, animación o turnaround calibrado. No se repiten tests/build por cambios únicamente raster/documentales; F2-07 sigue pendiente. Guardado/commit local, sin publicar esta solicitud en GitHub.


## 2026-10-31 — Inicio producción E03–E06

Brief adjunto autoriza provisionalmente las tres hojas originales y misión narrativa de ensayo. Git limpio, dev 742c04f sincronizado preservando tres commits artísticos, rama solicitada feature/e03-e06-personajes-vertical-slice. No hay rama F2-07 detectada; usuario informa 7/8 humanas, cierre X/ESC pendiente. GDD/hash intactos; inspección dirigida sin modelos humanoides ni herramientas de modelado expuestas. Plan/decisiones en Docs/Historial/Etapas/E03_E06_PRODUCCION.md. Preservar recursos/escenas originales, código modular existente, Facts v1 y gestor C02.


## 2026-10-31 — E03: tres representaciones provisionales

Nuevos prefabs métricos E03, mallas horneadas por material reutilizando MonkProxyGeometry (Box añadido), armadura/correas/faldón Guerrero, túnica/capucha/libro/bastón de identidad Mago y uniones/hombros/vendas/paño Monje. Equipo actual anidado sin colliders ni runtime primitives; fuentes originales copiadas íntegras. Originales y física preservados. Generación salida 0, prueba métrica inicial 1/1 y aceptación ampliada 2/2 (incluye Play Mode y tres capturas revisadas). Métricas/resultados en informe E03_E06; no se afirman rig, animaciones o escultura final. Paleta Mago oscura, ajuste reversible previsto E04.


## 2026-10-31 — E04: presentación y equipo compartidos

Se amplía catálogo existente con metadatos visuales/sprites/fuentes/recuperación/materiales, sin estadísticas duplicadas. Recortes nativos 180×240 desde las hojas originales, importadas Sprite/sRGB/NPOT None; no PNG editados ni nuevas imágenes. Anclajes y bindings v1 reutilizados; paleta del Mago moderadamente aclarada. Configuración salida 0 y 4/4 pruebas dirigidas: tres clases, retratos, equipo repetido sin duplicados, estado sin arma/tela y carga restaurada; seis capturas 720p/1080p con layouts/raycast correctos. Tests históricos adaptan las referencias activas manteniendo la recuperación E01/E02-B. No gestor C02 modificado, nuevos items o reglas.


## 2026-10-31 — E05: El cargamento perdido

Demo independiente reutiliza D01 y NavMesh, añade NPC y carga con componentes existentes, diálogo/objetivo C02 independientes y reglas específicas sobre Facts v1. Misión aceptada → combate real → recuperación → regreso/entrega única; 20 oro y ración opcional por espacio. GameSession amplía interacción por hook nullable, TurnEncounter permite punto de spawn y evento final sin cambiar reglas. OnEnable/Disable libera enlaces. Escena principal intacta. Cinco pruebas dirigidas aprobadas dos veces; tres clases completan rutas reales, batalla, recompensa y persistencia por etapa; inventario lleno/partida previa/victoria ajena comprobados. Primera generación falló por ruta D01 sin Props, corregida sin duplicar NPC. Capturas detectaron etiquetas sobre diálogo: sorting ajustado detrás del HUD. Semilla de reproducción solo en pruebas, aleatoriedad normal intacta. Evidencias E05-* e informe de misión; sin canon definitivo o aprobación humana.


## 2026-10-31 — E06: regresión y demo Windows

HUD difiere refrescos reentrantes, Rename omite eventos idénticos y ESC usa InputAction con liberación al desactivar. Prueba de puntero/teclado con nombre enfocado e inventario a 720p/1080p aprobada; arnés oculto fuerza update Manual y restaura ajustes. Primer cierre detectó recursión al desactivar InputField; intentos siguientes aislaron foco/editor y no se atribuyen como fallos del player. Primera regresión 61/62 por expectativa errónea del nombre de Monje, corregida: repetición completa 62/62, cero omisiones. BuildVillage Windows x64 185.241.263 bytes/64,86 s. Probe independiente amplía recorrido real con las tres clases y persistencia de misión: headless 34,56 s y GPU RTX3050 33,64 s, ambos PASS/salida 0; RequireCargo exige comprobante nuevo y escena correcta. ZIP 77.833.297 bytes/305 entradas, CRC/binarios verificados y ocho históricos intactos. Capturas finales inspeccionadas, instrucciones y evidencia resumida versionadas. GDD/escena original/paquetes/configuración conservados; humano/artes finales pendientes. Preparado para publicar PR de feature hacia dev, sin main ni release final.


## 2026-10-31 — Publicación E03–E06

Commits 136fb87/50e860b/e7bc6f4/0f86fa9 por etapa, rama feature/e03-e06-personajes-vertical-slice publicada y PR #1 en borrador hacia dev: https://github.com/MathiasMerino/RPGRTS/pull/1. Checklist técnico E06 cerrado con evidencia; confirmación humana F2-07 y arte final permanecen pendientes. No merge a main/dev, release, force push o nueva fase. Cierre documental posterior sin cambios al código validado.


## 2026-10-31 — Inicio E07

PR #1 consultado: abierto, borrador y sin fusionar; rama feature/e07-aldea-medieval creada desde dab39c2. Revisión dirigida de GDD/arte/checklist/escena/biblioteca/misión/versiones; plan secuencial registrado. Cuatro fuentes de textura originales generadas con imagegen para piedra/madera/tierra/pizarra; todavía no se atribuye integración o aprobación visual. main y dev conservadas.


## 2026-10-31 — E07-P0 verificado

Línea base capturada con cámara real: doce vistas 1080p (tres clases, arquitectura, plaza, bosque, NPC, misión y RPG), física original y NavMesh registrados. Prueba nueva 1/1 y compilación salida 0; arnés respeta fin de combate real. Fuente/historial anteriores preservados; cinco albedos originales disponibles, sin assets externos.


## 2026-10-31 — E07-P1: arquitectura y superficies

Biblioteca de siete módulos y cinco conjuntos métricos, cubiertas inclinadas/aleros/cumbreras/chimeneas, colisión de edificios cerrados y grupos de recorte contextual separados. Trece materiales URP nuevos, cinco albedos originales importados a 1024/mips; mapas/recursos D01 y cuero/lino/hierro reutilizados, sin modificar originales. Generación salida 0 y dirigida de integridad/métrica/materiales/referencias 1/1 aprobada. Integración/revisión visual pendientes de P3/P4.


## 2026-10-31 — E07-P2: terreno y biblioteca de ambientación

Añadidos 21 prefabs propios de suelo/vegetación/utilería (total E07 33), con superficies compartidas, troncos sólidos y plantas blandas. Terreno mantiene Y=0 en el área jugable y limita relieve al fondo exterior; no se cambia NavMesh. Generación/compilación salida 0 y 2/2 dirigidas aprobadas. Detectadas coordenadas fijas de despliegue RTS y enemigo de misión, reservadas para la integración.


## 2026-10-31 — E07-P3: integración, iluminación y visibilidad

Misma AetherniaVillageDemo transformada con cuatro edificios/cobertizo, plaza, rutas, bosque y utilería. Originales D01/E03, física previa, NavMesh y coordenadas de misión conservados. Volume exclusivo, tarde cálida/relleno frío, SSAO existente y faroles sin sombras. RoofCutaway reutilizado para muros/techos/troncos/copas con restauración; comprobado contra triángulos y en trayectos reales. Agrupado follaje bajo por celdas tras medir 1.292 draw calls; muestra final 1.079 (−16,49 %), sin afirmar FPS. Añadidos bordes vegetales irregulares, fondo sin afectar mazmorra y texto direccional sin recorte por geometría. 5/5 dirigidas y 67/67 regresión aprobadas, cero omisiones. Expectativa nueva de llegada ajustada al contrato NavMesh existente, sin tocar pruebas anteriores/controlador. BuildSmokeProbe amplía únicamente la ruta explícita de validación para comprobar E07 y solicitar una captura del framebuffer GPU; validación en player pendiente.


## 2026-10-31 — E07-P4: evidencia y regresión

67/67 pruebas aprobadas con las 62 anteriores intactas y cinco nuevas, cero omisiones. Doce pares antes/después de cámara real, dos capturas de recorte y comprobante resumido versionados; integridad por hash/GUID/meta sin incidencias. Dirección artística y escala actualizadas sin modificar el GDD. Fuente de textura generada diferenciada de render del juego, perfiles originales conservados. Confirmación humana y arte final siguen pendientes.


## 2026-10-31 — E07-P5: Windows y captura independiente

Build final x64 195.637.067 bytes/43,71 s; headless 36,05 s y GPU RTX3050 35,59 s, ambos PASS/salida 0 con tres clases, misión/persistencia y sistemas anteriores. Captura real de player 1280×720 inspeccionada. Captura estándar/automática oculta no útil: se descarta; SingleCameraRequest URP explícita y comprobación de píxeles resuelven el diagnóstico, sin modificar pausa normal. Regresión 67/67 anterior al ajuste aislado del capturador, no se afirma repetirla; binario final recompilado y recorridos nativos repetidos. ZIP 83.358.761 bytes/305 entradas, CRC/binarios verificados, nueve históricos intactos. PR dependiente pendiente de cierre.


## 2026-10-31 — E07 publicado para revisión

Rama feature/e07-aldea-medieval publicada y PR #2 en borrador apilado hacia E03–E06: https://github.com/MathiasMerino/RPGRTS/pull/2. PR #1 reconsultado: abierto/borrador/no fusionado, cabeza dab39c2. E07-P0..P5 cerradas técnicamente con evidencia; revisión humana/artística E07-H y confirmación F2-07 pendientes. No merge, force push, release o inicio de E08. Historial de objetivos en informe E07; este cierre solo actualiza documentación.


## 2026-10-31 — Inicio E08

PR #1/#2 abiertos/borrador/no fusionados; rama feature/e08-personajes-animados desde 8f0108b. Auditoría dirigida y conceptos revisados. No Blender/bpy/modelos riggeados locales o clips disponibles; se evaluará autoría nativa Unity de skins/rig Generic/curvas reales, conservando pipeline Humanoid/proxies y sin instalaciones. Plan secuencial registrado; no se declara capacidad validada todavía.


### E08 — Autoría e integración incremental
- Tres mallas corporales continuas con ropa, rigs Generic válidos de 24 huesos, pesos/bindposes y trece clips originales (cuatro compartidos, nueve específicos); grafo E02 conservado, nuevo grafo común y overrides por clase. Catálogo E08 solo en la demo; proxies/escena original recuperables.
- Equipamiento existente a huesos, presentación de comandos aceptados/impactos/derrota sin alterar reglas, daño o guardado v1. Root motion y eventos de clip desactivados. Sin instalaciones ni descargas.
- Primeras pruebas 5/6; se detectó velocidad residual de llegada que mantenía Walk y retenía cues. Driver/presentador consultan también finalización real del trayecto. Capturas detectaron prendas enterradas y encuadre ocluido; ajuste de malla/pesos/ropa/anclajes conservando GUID y física. Repetición y cierre pendientes.


### E08 — 2026-11-01, refinamiento y verificación
- Refinamiento mediante APIs de Mesh para actualizar buffers CPU/GPU conservando GUID; tela subdividida adaptada al pecho, vendas visibles, normales coherentes, poses Idle de clase y anclajes corregidos. Fuente y proxies previos intactos.
- Caso reproducible de final de victoria: la vuelta automática a explorar podía borrar el golpe aceptado del mismo frame. Cue Completed conserva el último golpe pendiente sin retrasar recompensa, cambio de modo ni estadísticas; carga/nueva actividad siguen cancelando la cola. Prueba de aceptación añadida.
- Pruebas focales de siete estados y resultados reales de tres clases pasan. Primera regresión 73/73 (wrapper alcanzó el límite de diez minutos); segunda 72/73 por escritura de guardado tras mazmorra, con temporal válido conservado. Recontrol de ese mismo recorrido y capturas 2/2. LastWriteFailure aporta tipo/HResult/mensaje sin cambiar la operación atómica/esquema; se mantiene diagnóstico de la incidencia y se repite la regresión con límite explícito de quince minutos.
- MP4 de muestras articuladas empaquetados con FFmpeg local ya existente y decodificados con OpenCV; sin instalar/descargar software. Capturas de poses con luz de inspección, acciones integradas sin luz añadida; no confundirlas con evaluación humana ni medición de FPS.


### E08 — Verificación final y entrega local (2026-11-01)
- Regresión final 73/73, cero fallos/omisiones y salida 0. La incidencia intermedia de guardado no se reprodujo en recontrol, pasada final o player; causa concreta no confirmada y evidencia conservada.
- Build Windows x64 203.270.570 bytes; recorridos headless 54,77 s/GPU 55,46 s PASS con misión y animación de las tres clases y sistemas previos. Cuatro tomas reales del ejecutable inspeccionadas; 49 PNG/tres MP4 seleccionados y verificados en total.
- ZIP E08 local 86.334.027 bytes/305 archivos, CRC y hashes de cada archivo comprobados; diez paquetes históricos conservan SHA/tamaño. GDD SHA original y escena anterior/versiones intactos. Informes/checklist/instrucciones/fichas actualizados; publicación del PR apilado en curso, revisión humana/artística pendiente, sin E09.


### E08 — Publicación para revisión (2026-11-01)
- Rama feature/e08-personajes-animados publicada conservando historial E07. Commits de implementación 6242116, correcciones 53ee6ea, validación/evidencia b8e3861 e informe 4ca2b8c; cierre documental posterior.
- PR #3 abierto en borrador sobre feature/e07-aldea-medieval: https://github.com/MathiasMerino/RPGRTS/pull/3. #1/#2 continúan abiertos/borrador/sin fusionar; main/dev se mantienen. No release estable ni E09. Técnica E08 verificada, revisión humana/artística independiente pendiente.


### E09 — Inicio (2026-11-01)
- Auditoría dirigida: GDD/hash, especificación autorizada y combate/E08/HUD revisados. Git limpio inicial; PR #1/#2/#3 abiertos sin fusionar. Rama feature/e09-combate-rpg-ia desde a7acaca. Plan secuencial documentado; conservar balance, Generic, aldea y misión, sin E10.


### E09 — Turnos y presentación incremental (2026-11-01)
- TurnBattle existente extendido con fases, rondas y resultados únicos; política melee local separada, distancias/dados/balance preservados. HUD bloquea entradas durante Enemy; movimiento legal y revalidación LOS, sin daño desde animación. Commit4b21d4f del núcleo.
- Enemigo reutiliza visual/rig Generic E08; selección, Attack/Hit/Defeat, cola temporal de impactos, fallback de clips/perfil y panel contextual C02. Sin sistemas paralelos de ventanas/magia ni retargeting Humanoid. Se corrigió la barra sin sprite que no representaba el porcentaje visual.
- 14 WAV DSP originales, banco compartido, UI2D/mundo3D seis voces; ParticleSystem URP/material compartido y hasta8efectos. Recursos originales con manifiesto; sin descargas ni instalaciones.
- Focales11/11 reglas y16/16 ampliadas pasan. Misión real con cada clase: NPC/aceptación/ruta/dados/victoria/recompensa única/save-load. 120frames y audio DSP nativo no silencioso grabados; se revisa el encuadre antes de empaquetar. Fixtures collider hijo/estado capturado tras EnterPlayMode y APIs Unity6.5 corregidos; no se falsean resultados de reglas.
- Regresión final y prueba LOS físico adicional en curso; pendientes build/ZIP/PR y evaluación humana. La incidencia E08 de escritura se vuelve a observar durante los recorridos, sin atribuir causa raíz.


### E09 — Primera regresión y corrección de interfaz (2026-11-01)
- 88/89 pruebas: el caso integrado Monje detectó el nuevo botón Select real enemy de26px bajo el mínimo32px exigido por MedievalHudTests. Se aumenta el área del botón/texto a32px mediante refinamiento puntual de escena; no se debilita la prueba. Los88 casos restantes, incluida LOS física, guardado y tres clases E09, pasaron. XML intermedio preservado.
- El lanzador alcanzó15min y Unity terminó después; resultado del runner conservado, no se tomó el timeout por PASS. Repetición final con límite20min.
- Inspección del vídeo inicial detectó oclusión/ataques bloqueados por el entorno. La toma y sonda específica se trasladan al claro legal junto al cargamento; la grabación exigirá daño real de ambos combatientes, sin forzar vida/dados. No se mueve ni elimina geometría de la aldea.


### E09 — Recontrol de UI y grabación (2026-11-01)
- Monje integrado pasa con área de selección32px. La toma adicional falló su nueva aserción de daño: el guion de captura intentaba atacar en frames fijos mientras Enemy aún estaba activo y saltaba acciones legalmente. Se corrige solo el guion para esperar fase/acción reales; no se alteran dados, plazos ni HP del juego. XML intermedio conservado.
- Grabación corregida1/1 PASS y salida0:120frames reales, rival11/18PV/héroe18/24 al final, audioDSP estéreo48kHz no silencioso (RMS0.005859, pico0.076390). MP4 H264/AAC decodificado120frames y audio;18PNG empaquetados provisionalmente hasta capturas finales.
- Fallback enemigo sin perfil conserva cápsula/reglas y se añade al caso integrado. Repetición89 con límite20min en curso; el lanzador adopta20min por defecto tras observar15min insuficientes para esta batería. No se fuerza cierre de Unity.


### E09 — Regresión final (2026-11-01)
- 89/89 PASS, cero fallos/omisiones, salida0; XML final E09_REGRESION.xml. Focales y errores intermedios conservados. Selección32px/mesh HP, IA/LOS/pasos/fases/daño único, clips ausentes y perfil enemigo nulo, misión legal con las tres clases, recompensa única, guardado y sistemas previos verificados.
- No reaparece la escritura transitoria E08 en esta pasada; no se declara causa raíz resuelta. Pendientes humanos/artísticos, retargeting Humanoid y restricciones de armas por clase conservados. Commit audiovisual c545386; build Windows y sondas en curso.

### E09 — Build, recorridos y evidencia final (2026-11-01)
- Windows x64 Development203799042bytes, compilación85.00s y salida0. Recorridos independientes sin gráficos90.81s/con RTX3050 90.60s PASS, salida0; NPC/misión/tres clases/recompensa/v1, animación/daño/derrota, inventario/construcción/RTS y nueva sonda por fases. Audio real pico0.076364 en ambos. Sin excepciones/avisos de agente inválido detectados.
- 19PNG originales y MP4 de120frames/diez segundos con DSP estéreo48kHz empaquetados y decodificados. Barras/turnos/cámara/poses y captura nativa inspeccionados. Sin pose sampling ni métricas FPS inventadas; memoria nativa y working set muestreado documentados, GC por frame no perfilado.
- ZIP86756445bytes/306archivos, SHA11d3db3e940f286ef79ff7c2f52dcee3919f2a9accee4a7226b68d9cf2c17a79, CRC/hashes de cada archivo PASS; once ZIP previos intactos. GDD/escena original/recursos E07/E08/versiones/guardado preservados. Informe/checklist/guía/AGENTS actualizados; publicación en borrador pendiente, sin aprobación humana ni E10.

### E09 — Publicación y cierre técnico (2026-11-01)
- Rama feature/e09-combate-rpg-ia publicada. PR#4 abierto en borrador sobre feature/e08-personajes-animados: https://github.com/MathiasMerino/RPGRTS/pull/4. Main/dev conservan sus SHA iniciales; PR#1/#2/#3 abiertos/borrador/sin fusionar. Sin release estable, force push ni E10.
- Commits4b21d4f (turnos/reglas/IA),c545386 (presentación/recursos),a07dbd5 (pruebas/sondas),04a4799 (entrega/evidencia), más cierre documental. Seis tareas técnicas E09 completadas y verificadas; E09-H/F2-07/E07-H/E08-H y recursos finales pendientes. Sincronía HEAD/origin/PR y estado limpio comprobados al concluir.


### E10–E13 — Inicio autorizado
- Auditoría dirigida del nuevo prompt completo, GDD/convenciones y sistemas reutilizables; E09 real89/89, PR#1–#4 abiertos/borrador, main/dev intactas, base66cf80f limpia. Rama feature/e10-e13-demo-jugable creada sin merges.
- Plan secuencial y criterios añadidos; núcleo E10–E13 prioritario, E14/E15 condicionales, sin aprobar automáticamente lore/bonos/arte/humanos.


### E10 — Menú y tipografía, checkpoint editor
- Nueva escena AetherniaFirstDemo derivada de E09, originales intactos; prefab reutilizable de front-end, TMP SDF2048 y LiberationSans/OFL incorporada desde el paquete instalado. Ajustes reales persistentes, créditos, Continue/carga válida, salida segura en editor; datos de raza/intro y slot separado con respaldo.
- 3/3 focales y compilación exacta PASS; capturas reales720p/1080p/1440p/4K, creación/prólogo/créditos, textos y raycasts comprobados. Corregidos errores iniciales de firma C#/API TMP y recuperación de importación asíncrona de esenciales antes de -quit. Editor validado; ejecutable/flujo integral y humanos pendientes.


### E11 — Prólogo, combate y control directo verificados
- Primer encuentro E09 conectado a prólogo omisible; mismo estado/clase/linaje y equipo, victoria real activa exploración y guarda progreso; Continuar omite introducción completada. WASD relativo al agente, diagonal/cápsula/NavMesh y animación/cámara; E próximo, pausa y foco de UI. Escenas/modelos anteriores intactos.
- Focal2/2 PASS con las tres clases y teclado InputSystem. Primeras pasadas detectaron en QA el buffer Editor sin foco: fixture temporal AllDeviceInputAlwaysGoesToGameView/IgnoreFocus, restaurada en finally; ninguna aserción debilitada ni HP/victoria forzados. XML intermedio conservado; capturas de exploración reales. Siguiente RTS/héroe y economía; Windows/regresión global/humanos pendientes.


### E12 — Patrulla y héroe compartido verificados
- RtsBattleController existente ampliado opt-in;6v6 clásico y escalada preservados. Misma unidad/modelo/estado del héroe, tres roles militares, rangos/LOS, selección/cajas/Shift/grupos, órdenes y acciones con restricciones. Datos SO/controles/UI/feedback separados; helpers de daño/guardia conservan reglas RPG. NPC Capitán activa batalla; victoria real habilita campamento y guarda progreso, derrota ofrece reintento.
-12 reglas E09 PASS; patrulla1/1 final con Guerrero/Monje/Mago desde RPG legal hasta victoria RTS/save/continue. Fallo intermedio del Mago conservado: al guardar distancia/guardia se detienen unidades en rango incluso durante cooldown; se usan ración y recuperación legales. Sin HP/victoria forzados. Seis capturas reales, barras compactas y Generic/arco piloto. Próximo E13, limpieza de widgets de batalla y QA integral/Windows.


### E13 — Economía y asentamiento verificados
- Cinco tipos funcionales con catálogo SO, colisión/NavMeshObstacle3x3 y presentación modular E07; centro/requisitos, producción activable10s online, almacén/capacidad, mejoras, cuartel/reclutas pagados6máximo. Version1 aditiva para nivel/producción/ejército/linaje; no offline/duplicación al cargar, legado migrado. Reclutas se despliegan y conservan salud/bajas; práctica no genera otra recompensa. Liberación de widgets/grupos RTS entre encuentros.
-6/6 editor PASS, cinco casos de reglas y fixture económica real de colocación/producción/free/upgrade/recluta/deploy/continuar. Primera5/6 por observación del progreso antes del Update siguiente, condición conservada y espera finita corregida. XML/capturas guardados. Pendiente QA integral desde menú, Windows/reinicio/regresión global/evidencia/PR; humanos no aprobados.
- Nuevo MonkMeshy FBX/meta ajeno preservado fuera de estos commits e integración; no sobrescribir ni publicar procedencia no auditada.


## 2026-11-01 — QA E10–E13: colisión, opciones y primera build

- Focal de colisión1/1 PASS: teclado real, muro físico/retirada y opciones720p–4K; primer fallo de preparación (encuentro activo) preservado en XML, sin marcarlo como fallo del producto.
- Revisión de captura detectó relleno/tirador Slider fuera del rectángulo: corregidos anclajes compartidos y añadida aceptación geométrica, evento de volumen aplicado/persistido con clave aislada. Pausa oculta/restituye HUD.
- Primera BuildFirstDemo PASS; smoke Windows inicial pasa menús/prólogo/RPG/movimiento y falla observación de animación solo al detenerse ante obstáculo. Ajuste de ventana de observación pendiente, comprobante preservado; no se declara end-to-end aprobado.
- Lanzada regresión102. Nueva guía humana y controles documentados; original GDD/hash y escenas anteriores sin cambios. Doce ZIP históricos inventariados con SHA. GitHub main/dev y PR#1–#4 sin cambios; modelo MonkMeshy ajeno preservado fuera de commits.


## 2026-11-01 — Compatibilidad v1, reemplazo atómico y opciones nativas

- Regresión102:91/102. Reproducido JsonUtility convirtiendo Demo nulo en objeto; marcador HasDemoProgress derivado al guardar y normalización legada antes de validar. Sin cambiar Version1 ni GDD. Focal de carga/progreso y misión aprobadas; XML intermedios conservados.
- Regresión103:101/103. Dos fallos de reemplazo de JSON antiguo; HRESULT1175 (0x80070497) documentado. AtomicFileReplacement repite File.Replace para32/33/1175 hasta4reintentos50/100/200/400ms, sin borrar destino ni fallback no atómico; permisos permanentes no se reintentan. Diagnóstico LastWriteRetries. Focal12PASS y bloqueo Windows real+derrota/reintento2PASS.
- Opciones verificadas en nuevos procesos: master.63/efectos.57/cámara14/resolución1920x1080 y cambio/restauración de calidad. NativeKey de prueba separada, borrada tras continuar. Pantalla guardada se aplica al arrancar el player; índice del selector se sincroniza con la resolución cargada.
- Prueba nativa detectó referencia Audio nula del prefab de menú: corregida como override en la escena nueva mediante Controls seguro y aceptación de referencia persistida. No se alteró la escena histórica. Los dos FAIL de resume anteriores se preservan.
- Build actual y12procesos Windows finales PASS con tres clases, fondos normales, producción/recluta, guardado y reinicio; omitir prólogo probado con Mago. Capturas/video DSP nativos renovados; revisión humana no realizada. Regresión110 en curso, no se declara cerrada todavía.


## 2026-11-01 — Regresión110 aprobada y visibilidad del campamento

- Regresión global110/110 PASS, cero fallos/omisiones. XML DEMO_REGRESION_110.xml. No sumar los focales superpuestos como si fuesen casos distintos.
- Captura real identificó edificio nuevo ocultando al avatar. WorldConstruction.Spawn reutiliza RoofCutaway para la campaña; oculta contextualmente el conjunto visual agrupado por materiales de E07 y lo restaura al dejar de interponerse. Física/colisiones/NavMeshObstacle quedan activos. Guardado legado conserva la ruta anterior equivalente.
- Focal posterior6/6 PASS: oclusión/retirada de hastiales y vigas, restauración, bounds físicos, producción, reclutas, despliegue y carga. Primeros intentos preservados (fixture de cierre del IEnumerator y nodo Roof sin malla); captura nativa posterior detectó hastial aún visible y se amplió aceptación a todo el conjunto, sin cambiar reglas.
- Build posterior correcta; repetición Windows final y actualización de paquete/evidencia en curso. Evaluación artística/humana sigue pendiente, al igual que E14/E15.


## 2026-11-01 — Entrega técnica E10–E13 preparada

110/110 global y6/6 posteriores al recorte final;12procesos Windows finales con/sinGPU y2desdeZIP extraído PASS. Captura confirma avatar visible con retiro contextual reversible del conjunto visual, física intacta.18PNG originales, MP4nativo33.917s con DSP real; sin simulación de poses ni benchmarkFPS. ZIP306archivos/87411924bytes/CRC y SHA individual PASS;12ZIP históricos conservados. GDD/hash, escenas históricas, paquetes y configuración de proyecto preservados tras finalizar Unity. Informe Docs/Historial/Etapas/ENTREGA_E10_E13.md, guía humana/COMO_JUGAR y fuentes de evidencia actualizados. Publicación/PR en cierre; E14/E15 y revisiones humanas no iniciadas/completadas automáticamente.


## 2026-11-01 — Publicación E10–E13

Rama feature/e10-e13-demo-jugable publicada mediante push normal; PR#5 abierto draft sobre feature/e09-combate-rpg-ia (PR#4 todavía draft abierto): https://github.com/MathiasMerino/RPGRTS/pull/5. Main5a2e3cef ydev742c04f6, predeterminadamain yPR#1–#4 contrastados sin cambios. Conservados los commits porfase ycorrecciones91d83b7/238d9e2; documentación de cierre en commitposterior. ChecklistQA técnica completada, revisiónhumana yE14/E15 pendientes. Git propio sin cambios; archivos ajenosMonkMeshy preservados sin seguimiento/no publicados. No merges, forcepush ni cambios globales.


## 2026-11-01 — Inicio E14–E15 autorizado

Auditoría acotada, GDD/hash yPR1..5 verificados (todosabiertos/draft). Rama nueva desdec33e34d, sin merges/main/dev. Plan/reglas provisionales y tareas dependientes en Docs/Historial/Etapas/E14_E15_EXPEDICIONES.md yCHECKLIST. Eliminaciones locales ajenas de3texturas yFBXMeshy preservados; consulta pendiente, sin sobrescrituras. Se inicia estado/reclutamiento antes de sistemas dependientes.

### E14 — grupo y combate verificados (2026-11-02 UTC)
- Restauradas por autorización expresa las tres texturas E07; FBX Meshy ajeno intacto. Estado aditivo de compañeros, roles existentes, reserva e identidades persistentes.
- Iniciativa individual y acciones legales enlazadas a salud compartida; seguimiento y dos encuentros reales en nueva escena, originales preservados.
- QA:23/23 pruebas relacionadas;8/8 reglas nuevas;1/1 integración completa tras reproducir y corregir bloqueo por destinos ocupados. XML intermedios conservados; no se ocultan fallos. Cancelar movimiento/terminar turno no reembolsa metros. Validación Windows/E15 pendiente.

### E14 — mazmorra e integración económica
- Nueva escena AetherniaExpeditions, originales preservados; ruinas24×16m, dos encuentros, alijo, recompensa única y salida. Materiales/colisiones/roles existentes; suelo con UV por metro y recorte visual frontal sin cambiar barreras físicas.
- Tres recorridos Windows con partidas E13 reales, más tres reinicios independientes, PASS. Recursos del cofre pagan compañeros; recompensa de ruinas paga granja/ejército. Sin salud o fondos añadidos por el probe. Focales de composición reducida y derrota2/2 PASS.
- Seguimiento/representación compartida, controlador RPG ampliado y despliegue RTS seleccionable; patrulla anterior distingue ContextId y conserva sus reglas. Pausa/carga cancelan descanso del estado anterior. La revisión de capturas detectó recortes de etiquetas/orden visual del panel: corrección local pendiente, registrada sin aprobar visualmente la entrega.

### E14–E15 — pulido visual verificable
- Panel de grupo lateral; textos compactos completos, capa encima del HUD, cierre al abrir ficha/inventario/ayuda y adaptación4:3. Propietarios usan nombres de facción, marcadores actualizan propietario e instrucciones distinguen conquista/patrulla.
- Cámara de combate centra al héroe; recorte de paredes frontales/divisiones cercanas evita ocultarlo. Colliders originales3m y SHA del NavMesh conservados. Nueva escena únicamente; no se regeneraron autorías históricas.
- Regresión121/121 PASS; tras cambios de presentación11/11 focales PASS y1/1UI final con ocho vistas a1280×720/1024×768, límites/raycast/textos, ventanas históricas y héroe fuera del HUD. Build exacta recompilada; recorrido GPU final y portable en ejecución. Evaluación humana no realizada.

### E14–E15 — build, evidencias y portable finales
-20procesos Windows PASS:6headless,6GPU previos al pulido,6GPU finales y2desde ZIP extraído; Guerrero/Monje/Mago, economía pagada, dos victorias RPG, conquista real, producción y reinicio conservados. Los8procesos finales no presentan excepciones, agentes inválidos ni avisos JobTempAlloc observados en algunas ejecuciones anteriores.
-22PNG nativos+2PNG Play Mode para geometríaUI;2clips continuos23.8s/8.1s conaudioDSP real y decodificación/SHA verificados. Captura12Hz no implica FPS medidos. NavMesh/GDD/escenas originales/paquetes intactos; escalas y colliders conservados.
-ZIP nuevo87,458,324bytes, SHA256958df84773407fe81274c366588ba60e97b4fe19feca69763c37be38912baf36; CRC/extracción/SHA individual PASS,13ZIP anteriores intactos. Guía, partidas E13 reales y lanzadores separados incluidos. No autoriza arte final, balance o E16. Meshy ajeno sin incorporar.

### E14–E15 — publicación y cierre técnico
- PR#6 abierto en borrador sobre feature/e10-e13-demo-jugable: https://github.com/MathiasMerino/RPGRTS/pull/6. Main/dev/default y PR1..5 conservados; sin merges ni push forzado. Historial desde c33e34d preservado.
- E14-A/B/C, E15-A/B y EXP-QA completados técnicamente; EXP-H humano/arte/balance permanece pendiente. Cambios propios confirmados; Meshy ajeno sin versionar y excluido del PR. README/guía/entrega/recuperación actualizados.

### E16 — auditoría mínima y autorización
- Encargo visual leído; se revisaron dirección artística, resumen/checklist, UI/TMP/catálogos y autoría de expediciones. PR1..6 abiertos/borrador; snapshot y hash Meshy conservados. Rama nueva desde4efcd00, sin merges.
- Plan acotado en Docs/Historial/Etapas/E16_PULIDO_VISUAL.md: reutilizar tres hojas, pulir presentación modular en escena nueva y validar; no alterar reglas/guardar/rigs ni iniciar otra fase. No plugins necesarios.

### E16 — menú, clases y presentación integrada
- Perfil opcional, tres tarjetas/retratos de hojas existentes, atlas320×64 y9prefabs compartidos; UI histórica conserva bindings. HDR/URP regional, FXAA,3variantes de material y decoración sin colisiones nuevas.
-6/6base y3/3focales PASS tras corregir recorte «Personaje», pivote, aviso y botones sobre ficha; firma física intacta.26capturasPlayMode en3resoluciones. Se corrigió iluminación demasiado oscura con relleno local moderado; no altera reglas o tiempo. BuildWindows en ejecución, aún no se declara validada.


## 2026-11-02 — E16: correcciones observadas en QA

- Captions del prefab adaptables al ancho real (botones grupales de 88–148 px), SDF legado sin doble dibujo, selección centrada y aviso de menú separado.
- Barras de salud conservan su color sin el sprite oscuro de fondo. Separadores RTS restaurados en UTF-8; etiquetas del mundo E16 se dibujan detrás del HUD para no tapar órdenes.
- Pase intermedio global: 124/125 por redondeo de altura 31.999939 frente a 32 px. Tolerancia explícita de 0.001 px en el test, sin reducir el botón. Se conservó el XML del fallo; comprobación dirigida posterior 7/7 y regresión repetida 125/125 PASS.
- Doce procesos nativos GPU r2 PASS para tres clases, menús/RPG/RTS y expediciones/conquista/reinicio. Revisión final del orden de dibujo en curso; no confundir estos comprobantes intermedios con la aprobación humana o arte definitivo.

- Tras el ajuste de capas: 9/10 dirigidas; el Mago perdió una patrulla del test histórico. Repetición aislada 1/1 PASS con las tres clases y sin cambios de reglas/recursos. Ambos XML conservados; variación del recorrido automático RTS registrada como limitación pendiente de estabilizar, sin ocultarla mediante reintentos o estadísticas nuevas.


## 2026-11-02 — E16: build r3 y evidencia final

- Menú y tres tarjetas de clase con hojas existentes; nueve prefabs, atlas compartido y SDF. HUD/ventanas y captions corregidos. Nueva escena AetherniaVisualPolish, atmósfera regional, variantes URP y decoración sin modificar física/reglas/escenas previas.
- Build Unity6000.5.8f1 PASS (205,946,388bytes informados). Doce procesos GPU r3 PASS: tres clases, menú/creación/RPG/RTS/campamento y expedición/reclutamiento/ruinas/conquista, con reinicios. Dos procesos desde ZIP extraído PASS. Recibos, métricas y capturas exportados con origen/SHA:57PNG reales.
- ZIP r3 de87,478,209bytes; SHA2568c3b39c6b2747d9ba9649740c6f862a604c2666b5ff272d10cb428c46ac29737. CRC y314archivos extraídos verificados;16ZIP anteriores intactos. Build y ZIP excluidos de Git; código/assets/evidencia incluidos.
- Se revisaron capturas técnicamente; ninguna sesión manual humana nueva ni perfil FPS/GC. E16-HUM y variación RTS E16-QA-RTS siguen pendientes. GDD, originales PNG, Nav, versiones/paquetes, escenas anteriores y Meshy ajeno conservados. Guía/informe/checklist actualizados; publicación en borrador en preparación.

- Publicación E16: [PR #7](https://github.com/MathiasMerino/RPGRTS/pull/7) en borrador sobre feature/e14-e15-expediciones-conquista; push normal, historial conservado. Main/dev y PR1..6 sin cambios, sin merges. Checklist técnico/documental E16 cerrado; valoración humana y variación del test RTS permanecen pendientes.

## 2026-11-02 — Inicio E17 autorizado

PR7/base b0afdc2 comprobados; rama nueva desde E16 sin merges. Seis bloques secuenciales; prioridad diagnóstico RTS con trazas. Meshy experimental local intacto y excluido de publicación hasta aprobación; no iniciar E18.

## 2026-11-02 — E17-A diagnóstico y contrato de resolución

Cinco escenarios baseline4/5, derrota real por héroeHP0 con ejército vencedor. Trazas verifican recuperación aceptada, resolución y transición; no se ha probado evento perdido. Snapshot LastResolvedVictory conserva el resultado tras Clear y se reinicia al aceptar otra batalla. Contratos en cinco contextos verificados (4/5+luego1/1tras corregir limpieza de fixture), sin quitar aserciones históricas. Se conserva evidencia de errores de prueba propios y del fallo real. Expectativa de victoria automática pendiente; no se modifican reglas para forzarla. Continúa B.

## 2026-11-02 — E17-B pipeline y estudio local

Contrato visual y fábrica reutilizados por héroe/apoyos, validación de malla/material/escala/rig/clips y fallback antes de sustituir el modelo. Catálogo Alpha comparte prefabs/materiales E08.14/14+1/1 funcionales con tres clases y persistencia. Meshy inspeccionado solo mediante copia local:99.466tris/222.717vértices,1submesh/material,UV0ausente,sinrig/Avatar. Normalización de inspección1.78m; original/meta intactos. Arte experimental y derivados excluidos de Git; no activados en héroe. Guía de importación actualizada. Continúa C.

## 2026-11-02 — E17-C menú, clases y tipografía

Layout opcional Alpha y preview3D reutilizando catálogo/fábrica, sin modificar escenas previas ni estado de selección antes de confirmar. Persiste overrides de prefab; se verifica fuente dinámica/glifos españoles sin reemplazar fuente.2/2pruebas,20vistas reales720p–4K, proporciones/límites/raycast/overflow, física y dependencias conservadas; preview desactivado durante gameplay. Capturas originales inspeccionadas técnicamente; arte/rig y valoración humana pendientes. Continúa D.

## 2026-11-02 — E17-D superficies y mundo

Shader Graph Lit URP17.5 nativo, variación de terreno, mezcla de bordes, normales originales y viento leve en dos materiales de hojas;15variantes compartidas/377asignaciones. Volumen propio Neutral, bloom reducido y luz de apoyo existente ajustada. Los marcadores de viaje ya no ocupan el punto de aparición. Sin cambios en física/nav/escenas anteriores.3/3pruebas GPU/compilación/viaje y1/1 posterior al ajuste, capturas reales. Continúa E.

## 2026-11-02 — E17-E integración visual

Reproducidos y corregidos ocultamiento de indicadores RTS al cambiar modelo (7/7→0/7) y solapamiento construcción/ayuda. Panel RTS lateral solo Alpha. Decoración sobre HUD existente con avisos/fundido0.18s y suscripciones liberadas; sin estado nuevo de gameplay. Cierres reales de automatización por puntero/ESC: ficha, inventario, sesión y grupo. Pase final2/2, XML de reproducción preservado. Evaluación humana pendiente. Continúa F.

## 2026-11-02 — E17-F preparación de validación

Bajo/Medio/Alto sustituyen nombres históricos Mobile/PC mediante tres assets URP propios (originales conservados). Diferencias reales de escala interna, MSAA, sombras, luces, AO/post;2/2dirigidas PASS. Medidor nativo solo con argumento explícito, captura existente reutilizada y opciones/partida aisladas; métricas aún no recogidas. Herramientas de ZIP/evidencia reutilizadas con parámetro de fase conservando E16 por defecto. Regresión/build/recorridos/portable pendientes; no se declara alfa entregada todavía.

## 2026-11-02 — E17-F regresión y compatibilidad fallback

General142/143,0omitidas; XML conservado. Único fallo antes de movimiento: prueba E01 esperaba cápsula aunque E17-B conserva un modelo aprobado válido. Expectativa actualizada con comprobaciones más fuertes de identidad/estado y cápsula cuando también se invalida el modelo cargado; equipo/movimiento/guardar/cargar conservados. Dirigidas5/5PASS. No cambia runtime de gameplay ni pruebas RTS;14victorias trazadas no cierran el pendiente inicial. Medidor explícito ampliado aRTS pausado (18escenarios previstos); compilación/nativo pendientes.

## 2026-11-02 — E17-F build y perfilado nativo

Build final fuente0802286, Unity6000.5.8f1,206493085bytes,72.39s(incremental; primer build777.24s). Medición inicial inválida porque batch omitía render por cuadro; JSON conservado sin usarlo como FPS. Medidor opt-in corregido a peticionesURP explícitas de escena/UI/preview, targetMSAA1/2/4 y guardas de render real;18escenarios PASS con SetPass/triángulos/CPU/GC, DrawCalls/Batches no obtenidos con aliases consultados. RTX3050Laptop/i5-12450H, datos/limitaciones en PERFORMANCE.json. No FPS de presentación ni extrapolación a grandes ejércitos. Seis procesos demoGPU PASS, expediciones y portable en curso.

## 2026-11-02 — E17-F entrega técnica

14/14procesosWindows PASS,12demo/expedición por tres clases y2portable.82PNG reales con manifiesto, dosMP4 continuos con DSP/decodificación verificada. ZIP87.816.123bytes, SHA2564c16177bc696334549eebc942f21fc6ebcd63b151fafac79eb7d9910d4b6e87d; CRC/per-fileSHA/extracción y17ZIPanteriores intactos. Informe/guía/comparativa/artedocs/checklist actualizados. SourceRuntime0802286; metadatos de prefiltrado normalizados por Unity solo en assets URP propios. Arte humano, UX/balance y estrategia RTS pendientes; no E18. Publicación PRdraft final en preparación.

## 2026-11-02 — Publicación E17

[PR#8](https://github.com/MathiasMerino/RPGRTS/pull/8) abierto en borrador sobre feature/e16-pulido-visual-ui (PR7 todavía abierto). Push normal de feature/e17-art-pipeline-alpha-polish; main/dev y PR1..7 comprobados contra snapshot inicial, intactos. F técnico/documental cerrado con sus resultados reales, E17-A-RTS y E17-HUM siguen pendientes; sin merges/force, sin Meshy/derivados publicados y sin E18.

## 2026-11-02 — Inicio E18 autorizado

PR8 sigue abierto/draft en d7cacd7; main/dev/PR1..8 snapshot. Rama feature/e18-progresion-balance desde E17. GDDhash y Meshy originales comprobados intactos. Primero diagnóstico RTS: comparar carga histórica con órdenes legales de reserva del héroe, sin cambiar reglas/aserciones existentes. Resto secuencial con arte provisional; no E19.

## 2026-11-02 — E18-A diagnóstico RTS

Siete escenarios6/7; nuevo ensayo de retaguardia no garantiza victoria(Monje). CSV/terminales y XML preservados, contratos de resolución/reintento comprobados. Sin cambios de salud/daño/reglas ni aserciones históricas. E17-A-RTS permanece abierto; no asumir táctica universal ganadora ni repetir hasta verde. Continúa progresión optativa E18.

## 2026-11-02 — E18-BC experiencia y atributos

Progresión optativa en nueva escena/rules propios,4niveles, XP por hechos reales/ledger único y crédito migrado de completados antiguos. Derivados por clase/atributos/nivel y elecciones sin acumulación/curación por equipar/cargar; revisión aditiva del estadoVersion1. Primer RPG legal alcanza nivel2 en tres clases y conserva estado al Continuar. Primer pase18/19 por carpeta de captura ausente; corregido y7/7progresión PASS,12reglas tácticas anteriores aprobadas. Nulos/corrupción rechazados. Escenas/física/arte/versiones anteriores conservados. Continúan técnicas/UI/equipo y resto E18.

## 2026-11-02 — E18-DEF técnicas y elección

Tres técnicas con identificador/configuración, daño real,1acción/foco limitado por encuentro y cooldownRTS; misma progresión con adaptadores. Reusa ataque/animación/VFX y controles existentes. FichaPersonaje nueva vista dentro de ventana existente:6atributos, nivel/XP, requisitos, dos mejoras con puntos reales; sin gestorUI adicional, clases fijadas al progresar. Primer pase16/17 por fixture con referencia antigua, corregido yController1/1tresclasesRPG/RTS/save. UI1/1tresclasesa720/1080con6capturas; fallos auxiliares preservados. No nuevos modelos ni reglas definitivas. Continúa equipo/botín.

## 2026-11-02 — E18-GH equipo y botín

Nueve definiciones configurables compartidas, slots arma/armadura/accesorio, bonos reales separados y visuales E08 reutilizados. Botínruinas mineral+talismán pendiente/único seguro al llenarbolsa8. Forja8oro+mineral/taller2, chaleco8oro4madera y venta de excedentes colectivos5madera5oro en campamento; sin saldos negativos/arbitraje.14/14core+1/1venta+1/1UIpor3clases720/1080/save/Continue, seisPNGinspeccionadas. Fixtures reales E17 incluidas con origenSHA; no XP/recursos regalados. UIcaption desbordada y prueba sinfondos corregidas con transacción real. Continúan tropas/compañeros/balance/ciclo nuevo.

## 2026-11-02 — E18 IJK/LN en validación

Roles compartidos con costes distintos, progreso de participantes RPG y entrenamiento pagado del ejército; guardado aditivo. Cuatro pruebas puras militares y cuatro de balance PASS;720simulaciones separadas de jugabilidad. UI militar sigue fallando en auxiliar de localización, se conservanXML y no se cierra tarea. Ficha corregida para textoRTS3s, repeticiónUI tresclases720/1080PASS. Reintento tras derrota separado del bloqueo de cambio de clase, panelgrupo/XP integrados; validación nativa pendiente. Preparado compositorQA que reutiliza recorridos reales conXP/quest/forja/entrenamiento, sin premios artificiales.

## 2026-11-02 — E18 IJK/LN verificación dirigida

UI militar1/1PASS tras identificar por IL la closure de captura perdida al entrar en Play Mode; captura trasladada al bucle posterior. El fixture requería además1madera: se espera producción territorial real, sin alterar fondos/costes. Cuatro pruebas puras y entrenamiento/UI/guardado a720/1080 completan IJK. LNcuatrocasos/720semillas PASS, CSVy parámetros publicados como simulación sin geometría. BuildWindows nueva generada; recorrido nativoWarrior ya superó patrulla/misión/reclutamiento, todavía en curso. E17-A-RTS/humano abiertos.

## 2026-11-02 — E18 integración dirigida y primera build

MOQdirigida1/1PASS: reintento explícito recupera salud sin cambiar clase/XP, seleccionar misma clase no cura, grupo muestra un juego de órdenes/nombres y técnica solo en turno propio; avisoXP no reaparece por cargar. Dos capturasGroup. Primera buildWindows PASS, primera ejecuciónWarrior superó patrulla, misión,3compañeros,2guardianías,botín,forja,entrenamiento y conquista, pero falló al esperar producción: checkpoint200,08s/ciclo20, siguiente210s, grabación fija12Hz tardó más de12s reales del watchdog. Se amplía solo watchdogQA E18 a30s y se exige ciclo avanzado y exactamente2madera por ciclo real. Reglasdeproducción10s/intactas, sin modificar expectativas RTS históricas. Comprobante fallido conservado, todavía no recorrido completoPASS.

## 2026-11-02 — E18 ciclo nativo completo por tres clases

Seis procesos Windows GPU PASS en run221506: Nueva partida→prólogo→RPG/XP/nivel/elección→patrulla→campamento/misión→compañeros→dosguardianías/XP→botín→taller2/forja/equipo→ejército/entrenamiento→conquista/producción→guardar/título, seguido de reinicio exacto por clase sin duplicación. Niveles4/XP60,compañeros2 y territorios conservados; salud final distintaWarrior37/Monk13/Mage24. Dos clips reales con audioDSP exportados y decodificados. MOQcerrado técnicamente; RSTUVregresión/portable/ZIP/PR y humano siguen abiertos.

## 2026-11-02 — E18 regresión general y correcciones finales en validación

General174/176: reservaRTS falló conGuerrero (incidencia abierta) y FiveVisualSlots falló al ocultar una vinculación visual personalizada desconocida para inventario. Se conserva XML íntegro/FALLOS_GENERALES, sin excluir ni modificar aserciones históricas. ItemCatalog.Visual ahora conserva ID visual desconocido para bindings locales; inventario/guardado siguen rechazándolo como ítem. Ficha muestra solo atributo principal efectivo y derivados; otros atributosGDD quedan como referencias, sin cifras sin aplicación. Descanso campamentoE18 recupera también ejército superviviente, haciendo aprovechable+2PVmáximos del entrenamiento sin curación instantánea; regla10s previa. Validación dirigida cuatrocasos y nueva build/portable pendientes, no afirmar regresión completaverde.

## 2026-11-02 — E18 cierre dirigido4/4

LegacyFiveVisualSlots y equipoE18 PASS sin modificar aserciones; problema visual corregido. UIArmy comprueba entrenamiento sin curación, descanso real10s hasta máximo mejorado yHPpersistente trasContinue; ficha con atributo principal aplicado/derivados pasa3clases×720/1080. XML CIERRE_DIRIGIDO_4 conserva4/4. General174/176 previo se conserva, uno corregido por dirigida y RTS sin resolver; no afirmar nueva regresión totalmente verde. Se genera candidata final y resta verificar ZIP/portable/PR.

## 2026-11-02 — E18 paquete y portable verificados

Build finalae0051b,ZIP87.842.896bytes SHA bc6828e2fe78c0f3f1115aa020ab7a5cc4913cd81b15dcd71aef3a8963d5d72f,CRC/SHA por archivoPASS y18paquetes anteriores intactos. Dos procesos desde ZIP extraído completaronNueva partida→conquista yreinicioGuerrero; total8/8Windows con tresclases previas. Export49PNG/2MP4 reales, orígenes/revisiones separados(60d01b8coreNative/ae0051bfinalportable). General174/176 y4/4posteriores se comunican sin afirmar regresiónverde; RTSreserva/humano abiertos. PublicaciónPRdraft siguiente, sinmain/merges/arteprivado.

## 2026-11-02 — E18 publicada para revisión

Pushnormal de feature/e18-progresion-balance y PR#9draft https://github.com/MathiasMerino/RPGRTS/pull/9 sobre E17/PR8, sin merge/main/dev/configglobal. ChecklistRSTUV cerrado como entrega de candidata con incidenciaRTSabierta; humano pendiente. Informe,guía,49PNG/2MP4 yXML/manifiestos publicados; ZIPlocal disponible y18anteriores conservados. Se registra explícitamente general174/176 y4/4finales, no regresiónverde ni aprobación humana. NoE19.

## 2026-11-02 — ORG-01 organización conservadora

27informes/seguimientos/validaciones históricas agrupados en Docs/Historial, con referencias actualizadas e índices. AGENTSresumido y contexto completo archivado; filtros de búsqueda para evitar cargar medios/evidencia/historial sin necesidad. Dos archivos sueltos Unity movidos víaAssetDatabase con GUID/datos/meta idénticos: Readme→05_Docs/PlantillaUnity, InputSystem_Actions→Settings/Input. Inventario781assets públicos distingue dependencia actual y utilidad provisional/histórica, sin eliminación por antigüedad. Siete carpetas intermedias/verificaciones de Builds archivadas con huellas idénticas(2185archivos),19ZIP conservados y0archivos eliminados. ComprobaciónUnity578GUIDiguales/0scripts perdidos;3/3dirigidas de escena,física,movimiento,RPG,guardado/continuar y técnicasRPG/RTS por tresclasesPASS.9escenas/GDD/privados3 ycalidadlocalpreexistente permanecenidénticos. No se modifica gameplay ni publica remoto; incidenciaRTS/humanoE18 siguen pendientes.


## 2026-11-02 — E19: auditoría y punto de recuperación
- Rama feature/e19-razas-civilizaciones desde5507425; PR9 sigue abierto. Snapshot de ramas/PR y hashes en Docs/Validacion/E19. Cambio ajeno QualitySettings conservado aparte.
- GDD0.2 consultado, sin Biblia Artística aprobada localizada; alcance/rasgos/pilotos provisionales en Docs/PLAN_E19.md. Iniciadas pruebas RTS y regresión visual E18 sin cambiar sus aserciones.

- E19-A: repetición dirigida1/2. Visual histórica PASS; RTS pierde con Monje después de victoria Guerrero. Resultado y trazas conservados; incidencia táctica abierta, sin aserciones alteradas ni corrupción demostrada.


## 2026-11-02 — E19 BCD y pilotos culturales
- Catálogo SO opt-in: cuatro razas/todas las clases, rasgos pequeños calculados en perfil derivado; IdentityRevision y guardado aditivo, sin curación/reaplicación. UI Alpha ampliada con cuatro opciones y vista proporcional provisional.
- Dos pilotos sobre economía/RTS existentes: guardia y choque, variantes de almacén/taller, costes/requisitos/relaciones/pacto/control territorial. Grupo3 y ejército6 separados; nuevas identidades de reclutas, legados conservados. Cuatro culturas/doce planes militares, solo dos unidades activadas. Dos prefabs derivados E07, sin materiales nuevos ni recursos privados.
- Escena nueva AetherniaCivilizationsDemo, autoría única mediante CivilizationSceneBuilder: Unity exacto compila. Pruebas iniciales17/18 (glifo de selección no disponible), corregido; repetición18/18, doce combinaciones creación/Continuar y doce capturas reales. Combate real de pilotos y regresión completa pendientes.

- E19 pilotos: combate Unity real de ambas unidades y UI720/1080 PASS;21/21 dirigidas tras añadir simulación3600duelos y políticas/producción configurables. Error inicial CS1061 del test de simulación corregido a UseTechnique; intento no ejecutado registrado. No se modifican los tests históricos RTS.
- QA nativo reutiliza runners E18 y ventana cultural real para elección en campamento, sin fondos/HP inyectados. Compilación E19 en proceso; Unity genera temporalmente precarga InputSystem y metadatos PerformanceTestRun, que retira al terminar. Se excluyen esos metadatos regenerables del código fuente; ProjectSettings vuelve a su estado previo.

- Recorrido Windows inicial falló al reclutar desde Construcción: la nueva guardia del controlador aceptaba solo Exploración. Corregida para ambos modos en campamento, conservando rechazo fuera de alcance/combate/pausa; añadida comprobación real y21/21 dirigidas posteriores PASS. Fallo original conservado en NATIVO_INICIAL_RECLUTAMIENTO.txt.
- La guarnición E19 de Forja usa formación configurable con Choque de forja; patrulla tutorial y escenas anteriores mantienen su pool original. Nueva build Windows exacta compilada para el recorrido final.

## 2026-11-03 — E19, continuidad de QA nativo
- Recorrido GPU a10829a superó prólogo/RPG/patrulla/campamento/misión y se detuvo antes de reclutar: el runner heredado suponía pestaña Grupo, pero recordaba Culturas. Se añade navegación explícita a Grupo, conservando aserciones de fondos, tres compañeros, combate y guardado. No se modifica el comportamiento de las ventanas para acomodar la prueba. Fallo original NATIVO_TAB_CULTURAS.txt conservado; grabación fallida parcial no se presenta como recorrido completado.

- GPU805eff9 completó campaña, mazmorra, forja, conquista y patrulla cultural con victoria. Guardia dio4golpes y Forja1; Forja murió legítimamente. El runner exigía supervivencia de ambos perfiles para guardado. Se amplía con regreso al campamento, producción/venta existentes y reemplazo pagado de bajas (ID nuevo, muertos siguen ausentes), antes de exigir ambos perfiles vivos en guardado. No cambia vida/daño/IA ni elimina aserciones históricas. Fallo original NATIVO_BAJA_FORJA.txt conservado.

- Candidata1e67333:4/4procesos WindowsGPU desde Nueva hasta conquista/culturas y nuevo proceso/Continuar en Humano–Guerrero y Enano–Mago. Guardia/Forja atacan en ambos; ambos sobreviven en estos recorridos finales, rama de reposición no ejecutada aquí. Sin recursos/HP inyectados. Evidencia CICLO_NATIVO y partidas finales.
- ZIP E19 nuevo87858513bytes, SHA5ec0e6afeef3f5021c097f661a1e3f1b8c847ca81329212b5a5f36a9418a8c10; CRC/per-file SHA/extracción/19ZIPprevios PASS. Dos vídeos Windows con DSP original exportados y decodificados. General completa en ejecución, portable pendiente; no se declara cierre ni aprobación humana todavía.

- General completa1e67333:196/197,0omisiones,21casos E19PASS. Único fallo histórico ThreeClassesWithLegalBacklineOrdersAt30 con Guerrero; arquero8 termina con héroe0PV, recuperación única y resolución correcta. XML/resumen/CSV conservados; incidencia permanece abierta, no se repite para pintar verde. Tiempos agregados XML atraviesan recargas de dominio; no se presentan como duración real ni perfil de rendimiento.

- Portable1e67333 extraído:2/2procesosGPU Enano–Mago desde Nueva hasta culturas/RTS/guardar y nuevo proceso/Continuar exacto. Total6/6Windows finales,52PNG únicos y2MP4 originales. Se corrige el exportador para no repetir el índice de captura Creation de E19. Scripts Python compilan. Evidencia WINDOWS/CAPTURAS/BUILD_PROVENANCE y guía/checklist actualizados; sólo publicación de PR pendiente, sin nuevas mecánicas.

- E19 publicada en feature/e19-razas-civilizaciones; [PR#10draft](https://github.com/MathiasMerino/RPGRTS/pull/10) sobre E18/PR9, sin merges ni cambios main/dev. Informe26puntos, guía,52capturas/2vídeos,6comprobantes Windows, general196/197 y plan PR apilados disponibles. Cierre técnico de candidata; RTS-HIST y evaluación humana siguen abiertos. Calidad local ajena se conserva aparte.

- Verificación remota final:52PNG/2MP4, escena/catálogo/informe/guía/general presentes en GitHub; PR10draft abierto y no fusionado. main/dev/predeterminada main y nueve PR previos intactos. Árbol local sólo mantiene el ajuste QualitySettings previo con SHA idéntico, sin cambios propios pendientes. Metadatos de cierre añadidos por commit normal.

## 2026-11-03 — Directiva complementaria E19
- Contrastada con la candidata existente: selección/progresión/grupo/mazmorra/reclutamiento/RTS/construcción/economía/conquista/guardado conectados en la escena E19, con evidencia nativa previa. Arte provisional y privados preservados; cadena de PR e incidencia RTS conservadas.
- Control actual: SHA/CRC del ZIP y dos partidas incluidas con raza/clase, nivel4, ambos perfiles militares y puesto conquistado PASS; código/assets coinciden con1e67333, calidad previa intacta y rama sincronizada. No se ejecutaron pruebas Unity nuevas ni se reconstruyó la build: no hubo cambios funcionales. Resultados anteriores permanecen21/21dirigidas,196/197general y6/6Windows. E19-HUM/RTS-HIST pendientes; sin E20.


## 2026-11-03 — UX-01 / inicio
- Auditoría E19 y cadena PR1–10 confirmadas; rama feature/ux01-onboarding-camera-world desde3e53508. Cambio local QualitySettings preservado. Plan UX-A–H registrado; sin cambios main/dev ni modelos privados.

- UX-A–G: implementación inicial optativa en escena nueva; entrada segura/quest RPG, cámara suave y velocidad derivada de raza, E cercano, HUD contextual y preparación RTS con hitos físicos/persistencia aditiva. Unity creó escena y nav propios sin errores. Primera referencia de escena PASS; recorridos iniciales conservados (arnés corregido tras recarga de dominio, después desplazamiento WASD no verificado). Capturas iniciales reales a3res; quitadas sólo de UX las piezas diagnósticas puerta/ventana/paso estrecho y refinados marcador/rótulos. Aceptación jugable todavía en desarrollo.

- UX01 dirigido final8/8PASS (DIRIGIDA_08): tres clases con victoria real y raciones disponibles/Guardia/órdenes dirigidas, título/Continuar durante preparación con posiciones exactas, persistencia final, partida avanzada E19 y ejército cultural,12variantes visuales con rig válido y rechazo de escala accidental, bloqueo modal de motor/cámara/E. Pase previo6/7 y muerte legítima del Monje conservados; sin modificar vida/daño ni prueba histórica de reserva RTS. Compilación Windows en curso, teclado real y regresión general pendientes.

- Primer Windows UX01: WASD real PASS, E no abrió diálogo (comprobante NATIVO_01 conservado). Se elimina el retorno anticipado por ausencia de ratón en PlayerCommands: el teclado se procesa independientemente del dispositivo de puntero; se registran pulsación/bloqueo para diagnosticar la repetición. Build anterior no se declara validada.

- Windows preliminar4/4PASS en Humano–Guerrero/Enano–Mago, WASD/E reales y reinicios. QA visual detectó cuerpos ocultos por Grass E16 elevado en la nueva zona, ajeno al suelo físico. Aislamiento de renderers/skin conservado; copia WesternGround exclusiva UX aplanada localmente, fondo/collider separados y regresión de alturas incorporada. Falta validar/build final con esta corrección.

- UX superficie final: dos fondos Grass detectados y clonados (exterior e interior), suelo/caminos con UV en metros y materiales Alpha compartidos; cuerpos visibles en captura real. Campo físico40×30m y decorado de campamento con prefabs públicos. DIRIGIDA_10=9/9, Monje pierde primer encuentro y gana segundo mediante botón Reintentar (regla previa, ningún HP inyectado); ambos intentos registrados. DIRIGIDA_11=3/3 tras encuadre RTS y decorado: alturas/carga avanzada/bloqueo modal. Ayuda corregida, construcción se revela tras patrulla; cámara general añadida al recorrido. Build final/nativo/general pendientes.

- Build5468c38 final:4/4procesos WindowsGPU (dos clases/razas, crear/recorrer y nuevo proceso/Continuar), portable2/2;37PNG y2MP4 reales decodificados. ZIP87864571bytes, SHA689f162ecb1ebd24d7d9609beee3dea7a95bd17161ffb284d17fc7f0bf4c3483; CRC/per-fileSHA/extracción/20ZIPpreviosPASS. Source5468 publicado tras un408 resuelto con HTTP1.1 por comando, sin configuración global.
- General completa:202/206,0omisiones. Fallo RTS históricoGuerrero y3timeouts180s (fallbackHumanoid, rutaMagoUX y bloqueoModalUX). GENERAL.xml/json conservados; no se aumenta límite ni se declara todoverde. Se inicia una comprobación aislada única de esos3casos para separar repetición local de fallo funcional.

- Aislamiento final: los3timeouts generales pasan3/3 en editor nuevo con mismo código y límites (TIMEOUTS_AISLADOS). No se reproduce la interrupción ni se confirma causa; general202/206 permanece intacta y UX-GEN-TIMEOUT abierta. Sin otra regresión general repetida ni modificaciones adicionales al juego. Entrega técnica con37PNG/2vídeos,6procesos Windows yZIPverificado; revisión humana y RTS histórico pendientes.

## 2026-11-03 — UX2-A inicio

Rama UX02 desde d56fa59;11PR abiertos, main/dev intactas. Snapshot Docs/Validacion/UX02/BASE.json:21ZIP y hashes GDD/calidad previa. Plan secuencial Docs/UX02_MUNDO.md. Calidad local ajena conservada sin stage; evaluación humana e incidencias UX01 abiertas. Sin cambios de jugabilidad en este checkpoint.

## 2026-11-03 — UX2-B/C/D/E integración del mundo

Escena AetherniaUx02World sobre UX01 y datos propios Assets/17_UX02, originales conservados. Sendero principal, bifurcación a ruinas, bucle y campamento; mismos interiores y economía. Tres NPC de servicio con rig compartido, guardia en ruta corta y presentación única del habitante/capitán. Interacciones de señal/alijo/madera/puerta/almacén, hechos únicos persistentes y diálogos modales. Cámara y RTS se validan en bloques siguientes.

QA en desarrollo: DIRIGIDA_01(1/6) reveló EnterPlayMode anidado en arnés, corregido; DIRIGIDA_02(2/6) reveló árbol bloqueando camino y glifos inexistentes, corregidos sin ignorar logs; DIRIGIDA_03(5/7) y04(6/7) detectaron conflicto de propiedad WorldUiOpen, corregido en ExpeditionPanel/Motor. La interfaz de expediciones no libera diálogos ajenos. Carga directa distingue región80 de mazmorra. El caso de resolución/closures de pruebas se separa del gameplay. Todos los XML se conservan.

Inspección de PNG real detectó UV métricos incompatibles con máscara Alpha: nuevas cintas reutilizan Earth Lit, otros recursos nuevos reutilizan materiales Alpha/viento existentes. Corrección de codificación en cuatro fuentes tocadas y datos UX02 mediante autoría dirigida. No se declara aprobación humana ni toda la regresión verde.

## 2026-11-03 — UX2-C cámara verificada técnicamente

Perfil de exploración5.4m sobre el único rig UX01, límites ampliados sólo para la frontera UX02; RPG/RTS/construcción conservan perfiles. Bloqueo WorldUiOpen y corrección de región80 en carga directa de ruinas. DIRIGIDA_05:7/7, incluido seguimiento, tres resoluciones y recorte/restauración real de árbol sin editar física o materiales. Comodidad/oclusión humana sigue pendiente.

## 2026-11-03 — UX2-F órdenes RTS verificadas por API

El controlador existente valida toda la formación antes de aceptar una orden: sin seleccionados, NaN, aliado como objetivo o destino inaccesible se rechazan sin activar hostilidad. Separación1.2m y posiciones de aproximación según alcance, conservando daño/salud/roles. DemoRtsInput respeta ventanas modales. DIRIGIDA_05 verifica hitos/llegadas/ataque explícito. Entrada de dispositivo y resultado Windows todavía pendientes. Incidencia histórica de reserva sin cambios.

## 2026-11-03 — UX2-B/HUD refinamiento visual

Cintas continuas Catmull-Rom eliminan huecos triangulares en curvas, UV en metros y Earth Lit compartido; árboles/props nuevos reutilizan Alpha/ShaderGraph y viento0.035 existentes con bounds conservadores. Sin materiales/dependencias nuevos. HUD de exploración libre deja de pedir edificios ya terminados y RTS confirma órdenes aceptadas. DIRIGIDA_05 aprobó7/7 antes del ajuste puramente visual; regresión general y Windows finales comprobarán la candidata completa.

## 2026-11-03 — UX2-H primer Windows y corrección de arranque

Primera build0e96f06: Windows detecta tres agentes de NPC activos antes de registrar NavMesh y una comprobación de desplazamiento con ratón que falla. Recibo, errores y huella preservados en WindowsIntento01; no se declara aprobado. Las tres instancias UX02 se serializan deshabilitadas y se habilitan por ExplorationUnit.Start tras Awake de superficies, igual que el héroe. UI proyectada se calcula después de la cámara mediante órdenes100/550/600 para evitar barras desplazadas en transiciones. La prueba de ratón espera estabilización del encuadre y desplazamiento observado con límite, registra hit/UI/orden si falla; sin cambiar reglas ni simular victoria. Guardia se verifica por movimiento real, no sólo existencia. Se oculta la cinta visual UX01 superpuesta al sendero nuevo; física original conservada.

## 2026-11-03 — UX2-H Windows segundo intento

Build53a5704: cero errores de agente; pasan comprobaciones nativas de navegación/patrulla del guardia, selección simple y Shift. El destino sintético(767,90) queda sobre el panel RTS y se rechaza correctamente; recibo conservado WindowsIntento02. Se convierte ese rechazo en comprobación explícita y se elige suelo visible para el ensayo de desplazamiento; no se modifica el bloqueo de UI ni reglas del juego. Nueva build de validación necesaria.

## 2026-11-03 — UX2-H Windows tercer intento

Build5edd245 verifica WASD/E, guardia móvil, selección simple/Shift/rectángulo, bloqueo UI, movimiento y ataque por InputSystem real, RPG y victoria RTS al primer intento con14PV; también centro/taller/producción/cuartel/recluta militar, puerta y comercio. Falla después una expectativa del arnés: el compañero ya se incorpora activo por regla existente y SetParty(true) rechaza cambios redundantes. Ahora comprueba estado activo, reserva y reactivación con APIs reales. Evidencia parcial preservada WindowsIntento03; aún no es pase completo. Se compactan barras RTS ancladas a cada unidad, sin apilarlas varios metros arriba; sólo presentación UX02.

## 2026-11-03 — UX2-H circuito completo de tres clases

Buildeb79c33:6/6procesosWindows, humano/Guerrero, enano/Mago, elfo/Monje; circuito completo y nuevo proceso/Continuar. Incluye dispositivos sintéticos W/E/ratón simple/Shift/rectángulo/mover/atacar, NPC/patrulla, hallazgos únicos, RPG/RTS auténticos, construcción/producción/ejército, comercio, puerta, compañero/reserva/grupo, ruinas/regreso y persistencia. Recibos preservados WindowsPreHud. Capturas revelan aviso legado duplicado y selección grupal tapada parcialmente; la última corrección centraliza visibilidad del aviso y regreso de construcción, y coloca Seleccionar todo fuera del panel RTS. Prueba de layout a tres resoluciones añadida; todavía falta build final, regresión y portable.

## 2026-11-03 — UX2-ANIM detectado antes del cierre

Revisión de HumanoidAnimationDriver confirma que actor no está serializado: la llamada de autoría BindActor no basta en el player para mover la animación del guardia. Se registra corrección de arranque acotada y aserción de ObservedSpeed/IsMoving sobre agente real; se deja terminar el pase general activo antes de tocar scripts para evitar mezclar versiones dentro de una ejecución.

## 2026-11-03 — UX2-H general y corrección localizada UX2-ANIM

General a2b2b69:212/213,0omisiones,7/7UX02; único fallo RTS histórico, Guerrero0PV/FirstRts/recuperación1. Los tres timeouts previos pasan dentro de esta ejecución completa, sin cambiar límites; causa anterior sin confirmar. GENERAL.xml/json y traza conservados. VillageNpcActivity.Start vuelve a enlazar el driver al actor real y fija paso1.4m/s sólo en NPC nuevos. La ruta comprueba movimiento y parámetro Locomotion=Walk con rig válido. Por alcance local exclusivo de la escena nueva, la candidata posterior se verifica con toda su suite dirigida y Windows; la general se atribuye a a2b2b69, no se suman pases.

## 2026-11-03 — Entrega técnica UX‑02

La build `c5db7ff` pasó 7/7 dirigidas y 8/8 procesos Windows con gráficos. El ZIP extraído completó el recorrido y Continuar con Mago enano. Verificados el CRC, SHA por archivo, las 1 826 entradas de build y los 21 ZIP previos. La evidencia reúne 59 PNG y 2 MP4. La general de `a2b2b69` queda en 212/213. Los tres timeouts previos aprobaron en ese pase. Siguen abiertos el fallo histórico RTS y la evaluación humana. Se registra el recorte del HUD en la captura del cruce. El PR #12 se apila sobre UX‑01. Consulta Docs/ENTREGA_UX02.md para la guía y los comprobantes.


## 2026-11-04 — E20, base táctica y primer pase de pruebas

Tareas E20-00, AE, FL, OP. Rama `feature/e20-tactical-warfare` desde UX‑02/PR12 en ca95205. La candidata conserva la patrulla previa y activa el mando táctico en la conquista existente. Incorpora despliegue seguro, línea/columna/compacta, tres posturas, órdenes excluyentes, retirada, cámara y HUD contextual. La escena E20 usa cuatro muros de la biblioteca E07 como cobertura y un NavMesh propio. Se conservan la progresión, economía y guardado existentes.

Primera dirigida 3/6 por creación de NavMeshPath antes del ciclo de vida de Unity. Corregida la inicialización; segundo pase 5/6. La retirada pasó y la prueba de victoria se detuvo al reclutar con alimento insuficiente. El recorrido posterior usa granja, pausa del taller y descanso existentes. Se conservan los resultados intermedios como evidencia de diagnóstico.


## 2026-11-04 — E20, validación y entrega

Tareas E20-AE, FL, OP y QU verificadas técnicamente dentro del piloto. Regresión general en 8989762 con 220/221 y 8/8 de E20. Única falla histórica de Guerrero en reserva a 30 FPS, reproducida con traza. Prueba adicional 1/1 de seis reclutas y el héroe, incluida Guardia de frontera, con llegada real en línea, columna y compacta. Se conservó el primer fallo de esta prueba, causado por una captura del enumerador a través del recargado de dominio. Se corrigió el ciclo de vida del fixture.

Build Windows x64 y ZIP en `ProyectoRPGRTS/Builds`. Mago y Monje aprobaron inicio y Continuar. El Guerrero y dos inicios del ZIP terminaron en la patrulla previa. Continuar desde el ZIP con el guardado verificado del Mago aprobó. Se guardaron 21 PNG, un MP4 y los resultados con CRC/SHA de la extracción y de los 22 archivos previos. Pendientes evaluación humana, FPS interactivos e incidencia de patrulla. PR #13 en borrador sobre #12. Calidad local y GDD conservados.


## 2026-11-04 — E20.1, diagnóstico y primera corrección

E201-00, E201-RTS. Rama `fix/e20-1-alpha-stabilization` desde E20/c89801c. Reproducción dirigida histórica con Guerrero a 0 PV. La orden de reserva dejaba al héroe al alcance del arquero. En patrulla se ajustó la elección de objetivos visibles y la búsqueda de posiciones de ataque, conservando perfiles de clase, daño y reglas de victoria. Con la prueba original a 30 FPS, las tres clases llegaron a Settlement con 23, 19 y 10 PV respectivamente. La validación Windows de partidas nuevas sigue separada.


## 2026-11-04 — E20.1, candidata alfa y verificación

HUD UX con interacción centrada y clicable. El botón anterior queda desactivado en el propio componente que lo mostraba. Se validaron tres resoluciones y se comprobó el resultado de patrulla y conquista después del guardado. Regresión 223/223, dirigidas 17/17 y caso histórico 1/1 sin cambiar aserciones. Windows 8/8, incluidos 6 procesos desde el ZIP con Guerrero, Monje y Mago desde Nueva partida y Continuar. El ZIP y los 23 anteriores conservan su integridad. 33 capturas reales.

Perfilado aislado con 18 filas y render URP confirmado. En Alto 1080p, la aldea en pausa registró 3,33 ms de media, el menú 5,85 ms y el despliegue RTS en pausa 5,19 ms. FPS presentados y evaluación humana pendientes. Se mantuvo el balance numérico. El Mago terminó el primer RPG con 2/18 PV en el recorrido reproducible, pendiente de revisión con más estrategias.

Fuente Windows f9da1b3. PR #14 en borrador sobre #13, con la cadena y el orden de integración documentados. Calidad local y GDD conservados. Entrega y guía en Docs/ENTREGA_E201.md y Docs/GUIA_E201.md.


## 2026-11-04 — E21, base del capítulo

Base 4ab7b4f y rama `feature/e21-first-campaign`. La campaña reutiliza escena, navegación, controladores y guardado de E20.1. Dos acuerdos de abastecimiento con costes y recompensas distintos. El hallazgo de las ruinas habilita el puesto. Se puede cerrar el capítulo por cuenta propia y seguir explorando. Guía y diseño provisional en Docs. Primera build Windows x64 compilada. Pruebas del recorrido y evidencia en ejecución.


## 2026-11-04 — E21, entrega y verificación

General 226/226, caso histórico de patrulla incluido. Dirigidas 3/3 y 1/1 adicional de arranque de guardianía con 0–3 acompañantes. El fixture final carga el mismo campamento entre muestras. Se conservan dos intentos anteriores de esa prueba, por protección de combate activo y timeout de navegación durante los bucles.

Guerrero, Monje y Mago completaron ambos actos de mazmorra, conquista, cierre y Continuar desde el ZIP. Ocho procesos Windows aprobados, seis desde la extracción. Un proceso de grabación ganó el puesto pero falló el requisito de técnica. El vídeo registra esa batalla real. 32 PNG, un MP4 y 18 filas de perfilado URP. ZIP íntegro con 24 archivos históricos conservados. Fuente df03c7a, PR #15 en borrador sobre #14. Se mantienen pendientes el pacto completo, grupos pequeños de principio a fin, FPS interactivos y revisión humana.

## 2026-11-04 — E22, mundo vivo y actividades libres

Rama `feature/e22-living-world` desde E21 `78695c1`. Escena E22 con tablón, dos objetivos en el sendero, centinela opcional, catálogo de Elia, recursos para el asentamiento y contratos persistentes sobre la partida principal. Se separó el enfriamiento de la técnica RTS del intervalo de ataque básico en E22. La ranura E22 puede importar una partida previa sin escribir sobre el archivo E21. Los precios y los encargos son provisionales. Dirigidas iniciales 7/7.

## 2026-11-04 — E23, consolidación de la alfa

Se recuperó la regresión E22 con 230/230 y se abrió su PR #16 sobre #15. E23 parte de `df1b719` y reutiliza escenario, materiales, progreso y guardados. Se ajustaron cámara de ruinas, botones del centinela, guía de encargos, avisos contextuales y persistencia al cobrar el cargamento. Dirigidas 5/5, con un intento previo 4/5 por aplicar el validador de menús al menú oculto al comprobar el tablón. El segundo intento conserva las comprobaciones sobre los controles visibles.

Build Windows `79b0504`, CRC y SHA por archivo, 26 ZIP anteriores conservados y 8/8 procesos desde extracción externa. Los tres cierres y Continuar pasaron. General 232/232, dirigida posterior 1/1, 224 capturas de la ruta principal, vídeo RTS y 18 combinaciones de perfilado URP. El Guerrero ganó ambas guardianías con uno, dos y tres acompañantes y perdió la primera en solitario con semilla 42. El PR #17 se mantiene en borrador sobre #16. Revisión humana pendiente.

## 2026-11-04 — ART-ENV-01, pasada ambiental

Se trabajó desde E23 `eff3fdb` con respaldo de los cambios locales y una copia independiente de Unity. La candidata agrega cubiertas, fachadas, mercado, vegetación, portada, empalizada y variantes visuales de asentamiento. La biblioteca incluye módulos culturales de estudio y mapas originales. La verificación distingue comparativas de Unity, recorridos Windows y aprobación humana.

Build `1069136`, 21 prefabs y 18 mallas originales. ZIP con CRC/SHA y 27 previos conservados. Windows 8/8, vídeo de 142 fotogramas y dirigidas 4/4. General 235 aprobadas, 1 fallo de fin de línea LF/CRLF y 1 omitida de Meshy. El caso de física pasó al repetirlo con los bytes exactos del repositorio. PR #18 en borrador sobre #17.

## 2026-11-04 — CORE-REFINE-01, refinamiento táctico

Rama `feature/core-refine-01-rpg-rts-ux` desde ART-ENV-01 `3d21012`. Se añadió una escena candidata con diálogo de Mara corregido, una barra compartida por el duelo y el grupo, orden de iniciativa, control de alcance, registro de tiradas, técnica con confirmación y flanqueo de ataques básicos de cuerpo a cuerpo. El agente rival del duelo usa el NavMesh. La escena conserva el estado de campaña, la ranura v1 y los paneles específicos de RTS y construcción.

Se añadieron la marquesina y el pavimento modular de la posada con materiales URP existentes. La firma física, NavMesh y puntos de interacción coinciden con ART. Dirigidas 6/6, layout de Mara y duelo comprobado a tres resoluciones. Build Windows `b64b12a` con ZIP íntegro. El informe distingue el perfilado URP, los recorridos Windows, la regresión general y la aprobación humana.

La revisión R2 `f805fcc` oculta los datos repetidos en combate y construcción y distingue a ambos guardianes. Dirigidas 6/6 y Windows 6/6 desde el ZIP R2, con 224 capturas de la ruta automatizada. El perfilado R2 completó 18 combinaciones. La regresión R1 registró 242 aprobadas, cero fallos y una omitida de arte privado. PR #19 borrador sobre #18. La evaluación humana continúa pendiente.

## 2026-11-11 — Production 2.0, integración local

Se conservó la escena de Claude y se verificaron el Guerrero Tripo, su rig, materiales URP y las animaciones en Play Mode. El volumen de ambiente ya controla las fogatas. Se añadieron las zonas de aldea y mazmorra con bosque por defecto. La comparación del YAML confirmó un solo bloque de escena modificado, el de AudioDirector.

Se sustituyó la comprobación fija de cinco obstáculos por comprobaciones del tallado y las rutas reales. El recorrido largo previo registró 14/15 y agotó el tiempo de marcha tras completar RPG, patrulla RTS y mazmorra. La ejecución desde el checkpoint completó las dos marchas, ganó la conquista y mantuvo el dueño del puesto al cargar. Después del ajuste de la prueba de arranque de audio, la última ejecución pasó 2/2. Resultados y capturas enlazados desde `Docs/AI_STATE.md`.

## 2026-11-11 — Production 2.0, continuación local

El importador Humanoid mide la malla skinned y crea candidatos privados con anclajes para bastón, grimorio y accesorios. Se probó con el Guerrero real sin reemplazar su prefab ni el catálogo. La fogata que interfería con la obra quedó inactiva; se asentó la restante sobre la malla de terreno con suelo y luz refinados. NavMesh horneado y GUID de escena conservados.

AudioDirector conserva una voz que todavía se desvanece al volver a una zona y reintenta el loop si se detiene. Los dos OGG de combate mantienen sus muestras y GUID y ahora se cargan comprimidos en memoria. Dirigidas 5/5; recorrido completo de gameplay aprobado, con una aserción de audio negativa en el XML de lote. El capturador de Unity produjo señal en las cuatro transiciones, 1/1. Recibos, capturas y audición pendiente en `Docs/AI_STATE.md`.

## 2026-11-11 — Production 2.0, tres personajes Tripo

El Guerrero existente coincide con la carpeta TRIPO MONJE; el visual de TRIPO GUERRERO corresponde al Monje. Se importaron Monje y Mago en LocalOnly con mapas URP y el perfil Humanoid existente. Catálogo y selección activados con respaldo anterior. El báculo del Mago se mantiene en su malla para no abrir la capa ni duplicarlo. Dirigidas 14/14; capturas y XML en AI_STATE.

## 2026-11-11 — Production 3.0 — Primer guardián

Se añadió la directiva local a AGENTS. El Mago conserva el báculo unido a la capa y dispone de dos anclajes y un prefab alternativo. Se importó Skeleton_Base desde el ZIP local verificado, con mapas URP y el rig Humanoid compartido. Skeleton_Warrior añade una espada oxidada, un escudo y placas al prefab base.

Production3Authoring asigna la variante al primer encuentro de Ruinas del Umbral. Solo cambiaron dos propiedades del DungeonExpedition en la escena. El guardián usa la ficha, alcance y acciones existentes. La regresión de los tres héroes y el recorrido de conquista desde checkpoint aprobaron. Fuentes originales y GUID de escena comprobados.

Se integraron el Arquero óseo con arco, carcaj y protección de cuero y el Mago óseo con báculo modular y vestimenta provisional. Comparten la malla y el Avatar de Skeleton_Base. El arquero acompaña al guardián inicial y el mago ocupa el puesto a distancia del segundo encuentro. Usan la navegación y los turnos existentes, con pasos defensivos y un impacto secundario en el hechizo.

Regresión 19/19 con evidencia de persecución, flecha, proyectil arcano, impacto secundario, recompensa y recarga. También se probaron tres héroes y conquista RTS. Se diferenciaron los nombres en iniciativa y los sonidos de impacto, con 3/3 pruebas dirigidas después del ajuste. Resultados y capturas en AI_STATE.

## 2026-11-11 — Production 3.0, audio local

Seis pistas pasaron de Streaming en segundo plano a CompressedInMemory con precarga. AudioDirector conserva la voz anterior mientras espera que la pista solicitada alcance Loaded. Se mantuvieron los OGG, sus GUID, el mixer y la escena. Unity aprobó 6/6, incluidos diez ciclos de música, RMS de 0,030590–0,047819 al terminar los fundidos y conquista real. La audición humana sigue pendiente. XML y CSV en AI_STATE.

## 2026-11-11 — Organización local de escenas

Se reubicaron 20 escenas con AssetDatabase.MoveAsset en 00_MAIN, 01_GAMEPLAY y 02_SUPPORT. Se actualizaron rutas de autoría, pruebas, herramientas y guías. AetherniaProduction2 abre desde Tools → Aethernia → Open Main Scene y encabeza el perfil Aethernia Windows. Se conservaron el contenido y los GUID, incluido el respaldo de rutas originales. El estudio privado MeshyReview sigue en LocalOnly. Unity 36/36 tras el cambio.

## 2026-11-12 — Production 2.0 unificada

La escena principal usa Cinzel para títulos, Source Sans 3 para texto de interfaz y TMP 3D para el daño. Se corrigieron alturas de textos, marcador de orden, ajuste a píxel y superposición del aviso de derrota. Los recursos tipográficos antiguos siguen como respaldo. Se verificaron cinco fuentes estáticas, siete materiales y glifos españoles.

AudioDirector recibe los resultados de duelo, RTS y Ruinas y deja el sonido previo como respaldo. El ambiente de fogata se silencia en el menú. Puerta, obra y orden usan los efectos existentes. La ruta de campaña verificó 85 rótulos de impactos, recompensa, conquista y guardado. Pruebas, 18 capturas y pendientes en AI_STATE. Respaldo LocalBackups/20261112T040453Z-manual-c43e6f.

## 2026-11-12 — Refinamiento visual y jugable 2.0

AetherniaProduction2 incorpora navegación por modo, selección Tripo con ficha calculada desde la partida nueva y HUD de combate con información contextual. La victoria RTS queda fijada antes de volver a exploración y la preparación acepta seleccionar un grupo al inicio.

El piloto de la aldea toma de Tripo sus materiales mates, juntas visibles y variación de color. Se añadieron pizarra con relieve, mampostería, uniones de madera, un sendero de borde irregular y sotobosque con raíces, ramas y plantas de baja altura. El conjunto reutilizable está en `Assets/23_Production2/Environment/RefinementVillage`. Los dos FBX originales de aldeanos permanecen en la carpeta de fuentes, con copias privadas preparadas en Unity. El comerciante conserva su interacción y se mueve por el NavMesh. La aldeana conserva el diálogo del cargamento.

Comparación a 1920×1080 con el Guerrero y el mismo encuadre, rotación, zoom e iluminación. [Antes](ProyectoRPGRTS/Logs/PRODUCTION2/Integration/20261112-051149-f295e8/Refinement-Village.png) · [Después](ProyectoRPGRTS/Logs/PRODUCTION2/Integration/20261112-070213-3ffac0/Refinement-Village.png) · [Aldeana y acción contextual](ProyectoRPGRTS/Logs/PRODUCTION2/Integration/20261112-064245-e094cb/Refinement-Villagers.png). La comparación mide cambios del piloto, no de toda la aldea.

La cuadrícula RPG combina movimiento por casillas de D&D con lectura de movimiento y reacciones documentadas por Larian. La variante de Aethernia usa casillas ortogonales de 1 m y el presupuesto de movimiento existente. La reacción se resuelve al salir de alcance cuerpo a cuerpo. Destrabarse gasta la acción y protege hasta el final del turno. [Reglas de D&D](https://www.dndbeyond.com/sources/dnd/br-2024/playing-the-game) · [Alcance y reacciones en Larian](https://docs.baldursgate3.game/index.php?title=IsInDangerOfAttackOfOpportunity) · [Movimiento en las notas de Larian](https://baldursgate3.game/news/the-final-patch-new-subclasses-photo-mode-and-cross-play_138).

[Cuadrícula y HUD en Play Mode](ProyectoRPGRTS/Logs/PRODUCTION2/Integration/20261112-065929-f10ad9/UI-Cuadricula-1920x1080.png). El duelo y el combate de grupo comprobaron las reacciones y el coste. La prueba del dispositivo virtual no entregó la pulsación a PlayerCommands. Se comprobó la orden de puntero, el bloqueo de UI y la llegada al destino en Play Mode. Queda comprobar el clic físico.

La validación final de Unity aprobó las tres pruebas de la aldea y el recorrido completo desde una partida nueva. Incluye RPG, RTS, comercio, construcción, ruinas, audio, guardado y Continuar. [Resultados XML](ProyectoRPGRTS/Logs/LocalTools/20261112T070135Z-b9ddbd-results.xml) · [Recorrido](ProyectoRPGRTS/Logs/PRODUCTION2/Integration/20261112-070222-3824cb/PASS.txt).

## Combat & World Overhaul

Production 2.0 conserva su escena, audio y recursos Tripo. La derrota bloquea las órdenes y permite cargar el último guardado o volver al título. En RTS, la muerte del héroe termina la batalla; una victoria ya resuelta queda fijada. El descanso del campamento consume 2 alimentos, cura hasta el 35 % de la vida máxima y persiste los dos cambios. La configuración es provisional.

La iniciativa usa el estado real de duelo y grupo. Las rutas continuas del HUD muestran metros navegables y comparten plan con la orden; la cuadrícula opcional mantiene Destrabarse y las reacciones. RTS centraliza el clic derecho y sigue las órdenes de preparación aunque se deseleccionen los soldados. El escudo del Guerrero se ajustó sobre el montaje existente. El báculo unido a la capa se conserva.

[HUD 1366×768](ProyectoRPGRTS/Logs/PRODUCTION2/Integration/20261112-155922-fae493/UI-Iniciativa-Ruta-1366x768.png) · [HUD 1920×1080](ProyectoRPGRTS/Logs/PRODUCTION2/Integration/20261112-155922-fae493/UI-Iniciativa-Ruta-1920x1080.png) · [Escudo en ataque](ProyectoRPGRTS/Logs/PRODUCTION2/Integration/20261112-160834-c4b838/Warrior-Attack.png). La autoría de entorno se probó con una malla existente; el piloto Tripo espera originales. Ver `Docs/TRIPO_ENTORNO.md`.

[Regresión 7/7](ProyectoRPGRTS/Logs/LocalTools/20261112T160649Z-513159-results.xml): incluye ruta completa, conquista, muerte en duelo y RTS, música, descanso, orden del primer hito tras deseleccionar y cuatro animaciones del Guerrero. [Recorrido aprobado](ProyectoRPGRTS/Logs/PRODUCTION2/Integration/20261112-160906-4ee86a/PASS.txt). El clic físico, la audición y el rendimiento interactivo siguen pendientes.

La prueba adicional de derrota de grupo y recarga pasó (161600Z). La primera verificación del rótulo falló en la preparación del test tras el cambio a Play Mode; se reutilizó el capturador de tipografía que se inicia dentro de Play Mode. [Prueba final 1/1](ProyectoRPGRTS/Logs/LocalTools/20261112T162201Z-47c53f-results.xml): se comprobó el botón de descanso corto, consumo, progreso, persistencia, límites y el descanso normal conservado. Capturas [1366×768](ProyectoRPGRTS/Logs/PRODUCTION2/Integration/20261112-162236-766226/UI-Descanso-1366x768.png) y [1920×1080](ProyectoRPGRTS/Logs/PRODUCTION2/Integration/20261112-162236-766226/UI-Descanso-1920x1080.png).

## Environment Integration 01

Casa 1 reemplaza la vista de la parcela de piedra de la aldea. El prefab mantiene un solo material URP con los mapas Tripo y una caja reutilizable. En la escena se usan la caja y el obstáculo originales. El piloto combina tierra, césped y relieves con piedras, matas y flores. El ajuste de la base deja visibles las piedras de Tripo y mantiene el nivel de paso. Los dos aldeanos de la misión y comercio conservan su rig y sus interacciones.

[Antes](ProyectoRPGRTS/Logs/ENVIRONMENT01/20261112-202625-Before/Exploracion-1920x1080.png) · [Después](ProyectoRPGRTS/Logs/ENVIRONMENT01/20261112-203457-After/Exploracion-1920x1080.png) · [Guerrero y entrada](ProyectoRPGRTS/Logs/ENVIRONMENT01/20261112-203457-After/Guerrero-y-puerta-1920x1080.png) · [Vista RTS](ProyectoRPGRTS/Logs/ENVIRONMENT01/20261112-203457-After/RTS-1920x1080.png). Las carpetas contienen la segunda resolución, distancia media, encuadres y estadísticas de una muestra de 45 fotogramas en el Editor. Respaldos puntuales en `LocalBackups/20261112T202125Z-manual-401b0e` y `LocalBackups/20261112T203244Z-manual-9c8a54`.

La [regresión 4/5](ProyectoRPGRTS/Logs/LocalTools/20261112T203430Z-7d278d-results.xml) aprobó el [recorrido de campaña](ProyectoRPGRTS/Logs/PRODUCTION2/Integration/20261112-203553-8b44a5/PASS.txt), incluida la recarga. Una excepción al salir de Play Mode con el diálogo de la aldeana abierto motivó la corrección del orden de suscripción en `LostCargoView`. El [retest dirigido](ProyectoRPGRTS/Logs/LocalTools/20261112T204321Z-fe3b4d-results.xml) de aldeanos y misión aprobó 2/2. El ratón físico y el perfilado interactivo siguen pendientes.

## 2026-11-13 ? Gameplay Evolution 01

`Aethernia_Chapter01_Gameplay` reutiliza Tripo 03, personajes, NavMesh, Registro, diálogos, progresión, combate, economía y guardado. Cinco misiones con recompensas ligadas a hechos. Elia acepta recuperar la carga por combate o mediante un acuerdo de dos alimentos. Darien dirige la defensa RTS con una oleada y un hito vulnerable. Tarek abre las Ruinas del Umbral después del molino. Los edificios y las unidades conservan sus costes y persistencia. Se corrigió el guardado cerca de edificios y se eliminó un punto de interacción duplicado que ocultaba las acciones de los NPC nuevos.

Técnicas activas del capítulo: Golpe poderoso, Proyectil arcano y Palma impactante. Guardia usa la acción común y el Guerrero obtiene más reducción. Extensiones de diseño: Grito de guerra para apoyar a la tropa, Runa de inmovilización y Explosión elemental para control y área, Paso veloz y Disciplina interior para movilidad y apoyo. Las extensiones necesitan reglas y balance antes de implementarse.

[Prueba final 4/4](ProyectoRPGRTS/Logs/LocalTools/20261113T181931Z-54474b-results.xml). Guerrero, Mago y Monje completaron las cinco misiones, recargaron la partida y entraron en Ruinas del Umbral. El Mago probó pérdida del puesto y reintento. Se verificaron guarnición, trabajador y las interacciones por proximidad. [Ejecución anterior](ProyectoRPGRTS/Logs/LocalTools/20261113T174823Z-52d70a-results.xml): dos timeouts en el capítulo y dos regresiones anteriores aprobadas. La repetición completa del capítulo pasó. [Captura 1366×768](ProyectoRPGRTS/Logs/Chapter01/monk-20261113-182033/Nivel-1366x768.png) y [captura 1920×1080](ProyectoRPGRTS/Logs/Chapter01/warrior-20261113-182343/Capitulo-1920x1080.png).

## 2026-11-14 — Building System Fix 01

La colocación libre solo respondía al clic derecho. Seleccionar un edificio muestra el prefab 3D verde o rojo. Clic izquierdo construye y Esc cancela sin coste. Activar inicia la producción después de construir. `PlayerCommands` controla el puntero y Escape. `WorldConstruction` comparte la validación con `SettlementOperations` y `ConstructionPreview` muestra el prefab. `DemoSettlementPanel` despeja el terreno mientras se coloca. [Unity 8/8](ProyectoRPGRTS/Logs/LocalTools/20261115T031420Z-12a630-results.xml), incluido el recorrido completo del Guerrero y la economía de la primera demo.

## 2026-11-15 — Player Settlement 01

La salida de Construcción devuelve el control al héroe y E ignora la posición del ratón mientras no haya ventanas abiertas. I/C/J abren inventario, personaje y registro, B cambia a construcción en territorio propio y Esc cancela o vuelve a explorar. Tras Provisiones, Tarek concede una carta y 12 de oro, 14 de madera y 6 de alimento una sola vez. `PlayerSettlementTravel` carga el terreno como escena aditiva y conserva partida y héroe. Las parcelas se guardan en coordenadas locales. El Centro aporta 4 plazas y cada Vivienda otras 4. La Vivienda usa provisionalmente el prefab del Almacén. Se conserva el tope RTS de 6 soldados. [Unity 9/9](ProyectoRPGRTS/Logs/LocalTools/20261115T193404Z-4d174b-results.xml): flujo de entradas con dispositivos virtuales, viajes, construcción, producción, reclutamiento, recarga con la escena cerrada, primera demo y Capítulo I completo con Guerrero.

## 2026-11-19 — Kingdom Foundation 01
Se reutilizan Capítulo I, Tierra Prometida, los seis planos, roles RTS y expediciones. El reino tiene nivel independiente, ascenso con requisitos, mejoras de edificio y marcador II; civiles persistentes producen al trabajar y entregar, y el cuartel utiliza cola, reservas de población y tiempos configurables. K abre la administración; seleccionar una construcción abre sus datos. El NavMesh recorta las parcelas ocupadas. Ilan se incorpora hablando con Tarek y utiliza el seguimiento, reserva y combate grupal existentes. La primera expedición conserva las victorias antiguas y paga al regresar a la base; experiencia mediante el libro de hechos existente. No se utilizan Git, paquetes, nuevas escenas ni modelos.

Batería inicial de integración: 16/17; el fallo antiguo de carga identificó una colisión entre Level del reino y Level del edificio. El campo nuevo es KingdomLevel con migración del primer formato local. Comprobación final 9/9: Logs/LocalTools/20261120T012722Z-a3e280-results.xml. Los primeros fallos de compilación y montaje de prueba se conservan en los logs y no se cuentan como aprobados. Introducción/defensa/molino se probaron con tres clases; las pruebas del reino parten de una fixture posterior al capítulo. Capturas a 1080p y 768p en Logs/KingdomFoundation01. Producción civil pausada fuera del territorio; pendientes revisión humana, perfilado, arte de mejoras y nivel 3.

Revisión visual adicional 1/1: Logs/LocalTools/20261120T013245Z-dbc0d6-results.xml. Capturas finales a 1080p/768p en Logs/KingdomFoundation01/Play-20261120-013347; modelos y materiales originales reutilizados.


## Kingdom Evolution 02 — 2026-11-20
Se amplían Foundation y el mismo Capítulo I: nivel 3 configurable, Centro con ocho plazas, ejército hasta ocho, cola/costes/población y empalizada libre. Seis variantes arquitectónicas y detalles fortificados reutilizan prefabs/materiales existentes, conservando objetos y colisiones. Tácticas y asistencia opcional para dos compañeros; Brann reutiliza un espadachín provisional. La defensa del Centro usa el RTS existente, órdenes básicas, bajas, derrota recuperable y victoria. La producción regional usa intervalos de juego con comida, carga ya pagada, almacenamiento y fracciones persistentes, sin progreso offline.
Tres misiones posteriores a la primera expedición enlazan Tarek, administración, señales, defensa, pista en Ruinas, combate grupal, regreso e informe con recompensas únicas. HUD, J y K reflejan el progreso. Se corrigió un bloqueo de asistencia que reintentaba una ruta rechazada: ahora el compañero hace Guardia y termina el turno.
Unity: batería inicial 23/24 (Capítulo I 4/4, economía 6/6, Foundation 8/8, Evolution 5/5). El recorrido de Evolution parte explícitamente de un fixture posterior al Capítulo I y comprueba derrota/reintento/victoria, entrenamiento de ocho, dos compañeros, combate real, tres misiones, economía regional y carga sin duplicados. La prueba de construcción antigua usaba ahora un acceso protegido; se conserva el rechazo y se actualiza su parcela. Repetición dirigida final 1/1 (placement-final-results.xml): acceso rechazado sin coste, parcela válida, controles, producción, entrenamiento y recarga. La cancelación espera un fotograma del panel antes de seleccionar otro plano. Los 24 casos quedan comprobados en dos tandas; no se repitió la batería completa. Los fallos previos de montaje/aserciones permanecen en los XML.
Evidencias: Logs/KingdomEvolution02/regression-initial-results.xml y Play-20261120-024303, siete capturas auténticas a 1080p/768p y traza de turnos. Comprobación SHA-256: 50 archivos de escenas y 102 de HD-2D intactos. Respaldos puntuales LocalBackups/20261120T015112Z-manual-5431b8 y posteriores; parches de autoría únicos archivados en LocalBackups/KingdomEvolution02. Sin Git, nuevas escenas, paquetes ni modelos regenerados. Guía: Docs/GUIA_KINGDOM_EVOLUTION_02.md. Pendientes controles físicos, balance, perfilado y arte definitivo de módulos/Brann; máximo de nivel del héroe anterior conservado.

Revisión de capturas: antes/después arquitectónico, panel de compañeros y carga legibles. En Ruinas se observa ocultación parcial de piernas por el entorno; causa no confirmada, registrada como KE02-VIS pendiente. No se han modificado cotas, NavMesh ni modelos para ocultarla.

### 2026-11-22 · WORLD & GAMEPLAY EXPANSION 03 · A–C
Respaldos locales, sin Git. A: terreno oriental visual ocultaba Ruinas; copia con abertura y suelo continuo sin alterar NavMesh/colisión. B: seis habilidades compartidas, órdenes/equipo de compañeros, percepción acotada, arquetipos y Guardián anunciado. C: doctrinas, formación línea/compacta, patrulla y asalto de dos oleadas sobre RTS existente. Evidencias XML/PNG en ProyectoRPGRTS/Logs/WorldExpansion03. No equivalen a revisión humana ni cierre de D–F.

### 2026-11-22 · WORLD & GAMEPLAY EXPANSION 03 · D–E y validación F
Mapa de tres regiones y accesos físicos; cinco POIs, explorador provisional y cuatro misiones de Las cenizas de la frontera. Convoy con elección excluyente y efectos reales, dos oleadas del Centro, santuario/Guardián y cierre con equipo; entregas/amenazas acotadas. Crecimiento/XP y guardado aditivos, sin reautorizar escenas. Prevalidación de compañeros cercanos evita comenzar la misión dejando atrás el grupo. EF final 7/7 con tres clases y acciones reales de compañeros; fixture de Capítulo II explícito, tras baseline de recorrido solo conservada. Partida histórica, campo Campaign03 ausente, UI y amenaza real verificados. Medianas render/readback 7,90–14,38 ms, no FPS interactivos; 53 registros escenas/metas y 102 HD2D intactos. Regresión previa aún en curso y revisión humana pendiente.

### 2026-11-23 · WORLD & GAMEPLAY EXPANSION 03 · cierre técnico
Regresión inicial 56/57: el Monje perdió defensa con 16 PV, también en repetición aislada 0/1. Ambos XML conservados. Se prepara la ruta QA mediante dos raciones del inventario (16→24), sin tocar PV, daño, enemigos ni criterios de victoria; se añade aviso de salud a Darien. Capítulo I posterior 4/4: Monje termina cinco misiones con 8 PV. Son 57 casos cubiertos entre tandas, no una nueva global 57/57. Se conserva reclutamiento tardío de Brann tras Capítulo II; prueba de interacción/mapa 1/1. EF con equipo 7/7 permanece documentado. 53 registros de escenas/metas y 102 HD2D intactos; 29 GUID nuevos válidos. 26 parches únicos archivados fuera de Assets; herramientas reutilizables permanecen en Tools. CHECKLIST A–F técnicos cerrados, HUM pendiente; sin nueva macrofase, Git ni build Windows.


### 2026-11-23 · VISUAL WORLD EVOLUTION 06 · integración técnica local
Cuatro cachés inspeccionadas sin descargas; importación dirigida de arte, sin scripts/demos/settings. 43 prefabs medidos, 33 con malla; 18 adaptados y materiales compartidos URP. Se conservan casas/Tripo y árboles funcionales: Viking no cabe en parcelas de 3,1 m, Nature contiene diez prefabs sin malla y la demo principal no aporta viviendas utilizables. Comparación aislada con R1/R2/R3 descartadas visualmente; R4 1/1 y capturas revisadas. Revertidos cambio de suelo, sustitución amplia de madera/follaje y base de tejado; color original conservado.
Aldea con detalle de madera, accesorios, vegetación y luz de escena; territorio libre con suelo original, retirada de follaje por parcela y accesorios por nivel real; Ruinas con sotobosque periférico discreto. Presentación opcional mediante VisualWorld06Context/Library y hook BuildingLevelMarker, sin reemplazar economía, navegación o guardado. Respaldos .meta fuera de Assets, principal previo al despliegue 20261123T182002Z-manual-1d8a89.
Regresión final de campaña 3/3: construcción/cursor, trabajadores, niveles, reclutamiento, movimiento/combate RTS, RPG de Ruinas, tres rigs Tripo, carga/viajes y Shift/MMB sintético. Dos tandas de territorio 1/1 y diagnóstico cercano 1/1; evidencias en Logs/VisualWorld06. R4 equivalente 13,90→15,56 ms mediana y 1001→1090 MB; offscreen/readback, nunca FPS interactivos. 52 registros históricos y 102 HD2D intactos, una escena autorizada; física idéntica. Acabado comercial y revisión humana pendientes; modelos faltantes en CSV, guía/estado/checklist/AI_STATE actualizados. Sin Git, build Windows, regeneración o ProjectSettings globales.


### 2026-11-23 · WINDOWS PLAYABLE BUILD 01
Perfil Windows x64 Mono no Development, nombre Crónicas de Aethernia, referencia/valores nuevos 1920×1080 y ventana redimensionable. Chapter I como entrada con menú integrado y Tierra Prometida aditiva; escenas originales/HD2D conservadas. La primera prueba real falló: la lista de escenas del perfil no se había persistido. SetDirty/SaveAssetIfDirty y precondición de escenas corrigen el arranque; R1 recuperable en LocalBackups y resultado fallido conservado. Build final Succeeded, 0 errores/2 avisos CS0618 previos de AudioDirector; sin tocar shaders, arte o gameplay.
Tres procesos del ejecutable final aprobados: Nueva partida/tres clases, Capítulo I por misiones, preview/cursor/costes/producción/reclutamiento, defensa RTS, combate RPG y Ruinas; Continuar en proceso nuevo; compatibilidad de partida QA avanzada con reino 3/seis edificios/dos compañeros/equipo. Inputs inyectados y API de cursor, no revisión física. Guardados personales intactos, probes opt-in y evidencia en Logs/WindowsPlayable01. Muestra estática normal del player 103,86 FPS a 1080p/RTX3050, 330 MB Unity y pico proceso 1053,8 MB; límites en guía.
Carpeta completa Builds/Aethernia_Windows_Test_01, exe CronicasDeAethernia.exe, ZIP 194 archivos CRC/SHA PASS y acceso directo de escritorio. Exe normal abierto sin argumentos. Capturas auténticas y comparación Editor/Windows en galería; ENTREGA_WINDOWS_PLAYABLE_01/AI_STATE/CHECKLIST actualizados. Pendientes físicos/fullscreen/audio/sesiones largas y repetición completa II/III. Nombre nuevo usa ubicación persistente nueva; partidas anteriores no migradas ni sobrescritas. Sin Git ni nuevos capítulos.


### 2026-11-24 · VISUAL ASSET INTEGRATION & KINGDOM EVOLUTION 07
Suelo activo identificado como Terrain Refinement 02 (no el mesh antiguo desactivado). Copias propias con mapas Viking mudslide/wetmud 2048 px y normales, repetición métrica y mezcla dentro del trazado original; alturas/huecos y capas de hierba/piedra conservadas. Primera copia reinició alphamaps al crearse el asset: R1 funcional pasó pero se rechazó visualmente; creación antes de SetAlphamaps corrige la pintura, protegida por prueba de preservación.
BuildingLevelMarker usa el reino para la presentación del Centro sin cambiar BuildingRecord.Level, costes ni guardado. Sede de dos plantas y fortificación compuestas de prefabs existentes; viviendas/cuartel solo mejoran al comprarlos. Diez prefabs propios y materiales compartidos, 44 árboles con mallas Nature precalculadas recuperadas; la inspección 06 había omitido estos subassets. Fuente original, escenas históricas y HD2D preservados; no Git/descargas/regeneración Tripo/ProjectSettings/build Windows.
Baseline 1/1, comparación R2/render 2/2, producción 9/9. Median render Editor 1080p 13,67→14,06 ms, p95 17,69→18,44 y 1098→1129 MB, no FPS jugables. Corrigido en autoría un acceso a componente Unity nulo durante ajuste de accesorios; log fallido conservado. Último refinamiento 3/3: accesorios visibles, escala coherente y paso real junto a ellos; no fallo nuevo del gameplay anterior. 241 registros físicos originales conservados +3 accesorios declarados, 52 históricos y 102 HD2D intactos. Encuadres finales de vivienda/cuartel ampliados y comprobados 1/1. Inventarios de uso real, capturas/galería, entrega y AI_STATE actualizados; revisión artística humana/props anteriores pendientes.


### 2026-11-25 · MEGAPROMPT 08 — GESTIÓN, ECONOMÍA Y PROGRESIÓN
Integración local sobre Chapter I, sin Git ni reconstrucción de sistemas. Seis configuraciones copiadas; catálogo de cinco perfiles habilitados ampliado a ocho mediante tres perfiles culturales ya preparados. Catálogo histórico, modelos Tripo y arte 07 conservados. E/clic selecciona edificios desde exploración usando sus colliders hijos y render visible; panel Kingdom único con contexto, economía, cola y navegación cultural corregida.
Trabajos opcionales de recuperación/entrega con tres pagos únicos; ventas de producción con cooldown persistente y reservas protegidas. Mantenimiento militar ligero, advertencia/entrenamiento reducido/pausa gradual sin muertes; casas mejoradas permiten más habitantes y los ociosos pasean por NavMesh. Soldados culturales ahora usan cola, costes y población comunes, guardando raza/cultura. Progresión usa límites reales de XP/rangos; avisos de nivel de héroe/compañeros, efecto breve y sonido existente, sin repetición al cargar. Historia I/II/III, habilidades, combate, misiones y órdenes reutilizadas; trabajos conectados al registro.
Primera tanda 5/6 (E nueva buscaba collider raíz), compilación del paseo corregida por colisión de nombre local; recorrido API R3 1/1. Regresión R4 13/14 y R5 7/8, único fallo de inyección E en Game View; helper existente de entrada fiable reutilizado, R6 final 1/1. R8 selección/carrera/cultura 1/1 con captura real dentro del campamento; fallo previo del iterador de prueba al recargar dominio archivado. No nueva general 57/57 ni resolución del balance histórico del Monje. Capturas, guía/sistemas/AI_STATE/checklist locales; build Windows 08 cerrada abajo; revisión humana pendiente.

Cierre Windows 08: R1/R2 fallan en tecla sintética; R3 recibe entrada tras ajustar helper QA pero exige render continuo en ventana oculta. InputSystem 1.20 consulta editorInputBehaviorInPlayMode en player; QA lo restaura sin cambiar controles normales. R4 registra NOT_MEASURED si la ventana oculta no renderiza; aserción normal conservada. Primer R4 interrumpido sin resultado, causa no confirmada, no contado como aprobado.
Build independiente R4 con cero errores/dos avisos previos; Windows Test 01 intacto. Dos procesos PASS/salida 0: 153,22 s menú/clases/rigs/Capítulo I/entrada/construcción/producción/reclutas/RPG/victoria RTS/ruinas/guardar-Continuar; 10,76 s Continuar en proceso distinto con identidad, recursos, edificios, ejército, compañeros y misiones exactos. Seis capturas de ruta y una de Continuar, partidas QA aisladas. Galería/índices incluyen fallos e interrupciones; FPS, teclado físico, audición, balance y arte humano pendientes. Respaldos adicionales caf00b/68c396/ad2052 con .meta cuando corresponde.

### 2026-11-25 · TRANSFORMACIÓN VISUAL 1.0 — PRIMER SECTOR
Escena nueva Assets/01_Scenes/02_SUPPORT/Aethernia_Visual_Transformation_10, copia de campaña para revisar 28 m junto a CASA 1; main y su meta respaldados, hash de main idéntico final. Terrain/capas y NavMesh propios, terraza de ~0,9 m con rampa, cultivo 3D, muro, pasarela, drenaje, accesorios y borde forestal. Cinco modelos originales por Python (3352 triángulos), cinco prefabs/once materiales, recursos y robles existentes; sin Blender/Tripo nuevo, créditos, compras o descargas. Menú nuevo solo Editor abre el sector y prepara Play con Guerrero y slot propio; no cambios Runtime/Build Profile ni expansión del resto del mundo.
Primer probe falló por plazo fijo de frames; corregido con espera acotada. Conteo de triángulos provocó 135 errores en mallas no legibles: conteo descartado y sustituido por GetIndexCount sin tocar originales. Primer después navegaba pero se rechazó por oclusión/coste: 56 cultivos combinados en dos materiales; copas volumétricas y segunda especie, originales desactivados solo en copia. Búsqueda posterior por nombre de Terrain falló antes de modificarlo; corregida con ruta del asset. Logs conservados. Reinicio de Editor durante sesión, sin cerrar forzosamente ni crear segunda instancia.
Recorrido final puente/terraza/retorno PASS; comprobación final PASS de entrada Play, relieve, colisiones, materiales, tres rigs/clases, desplazamiento real y guardado/carga. Compilación del menú y autorías sin errores; dos errores de conexión/token de UnityCloud en caché Pipeline al cierre, separados de las pruebas locales y archivados en final-console.json. Treinta muestras por pasada, Editor: CPU mediana 32,224→26,399 ms, GPU 3,173→2,905 ms, envíos 755→954 y triángulos 1046906→1139976; primera versión descartada 1195 envíos. Reinicio/cachés/actividad del Editor impiden atribuir aceleración causal o afirmar FPS Windows. 52 históricos y 102 HD2D conservados; 45 GUID nuevos sin problemas estáticos. Galería/entrega, memoria y checklist actualizados. Aprobación humana y perfilado Windows pendientes; detenerse en este sector.

### 2026-11-25 · ART AUTONOMY 01 — CAMPAÑA Y NITIDEZ
Nuevo alcance autónomo: comprobación breve de herramientas y mejoras sobre recursos existentes. Pipeline1.0.1 operativo en7800, UnityBridge1.0.14 servidor activo sin clienteStudio; CLIbalance0, sin créditos ni compras. Automatización gráfica no disponible, Edge sinCDP; Blender5.3 abierto y ejecutableStore negó ejecución directa, sin tocar trabajo sin guardar ni elevar permisos. Agent independiente no identificado; no reinstalaciones.
Candidata Art_Autonomy_01 conservada para A/B. 47 .meta de entorno respaldadas/ajustadas a anisotropía8/trilineal/mips; dos mapasAO Viking corregidos a lineal, normales ya correctas, sin remuestrear ni descomprimir fuentes. Nuevo ClearWarm y menor bloom/viñeta, sin alterar políticaRuntime: el FXAA serializado no era efectivo; MSAA/AA None siguen vigentes. Cámara a45m y sombrasMedio40m explicaban falta de contacto: Medio70/Alto90, generador/aserciones actualizados con prueba de cobertura útil.
Sector validado de28m transferido realmente a Chapter01_Gameplay: prefab modular, Terrain/NavMeshData propios, recomposición de15árboles en escena y elementos agrícolas. GUID/meta del main conservado y528componentes lógicos con configuración idéntica. Ningún Runtime.cs editado, originales/escenas previas conservados. Integración y cambios reversibles con respaldos ArtAutonomy-* y ArtAutonomyMain-*.
Calidad3/3, construcción1/1, CapítuloII1/1 (derrota/reintento/fortificaciones/roles/economía/carga) PASS; adicionalMAIN con tresTripo/movimiento/guardar-cargar y puente/terraza/colisión/exclusiónNavMesh PASS. No nueva regresión global ni resolución del balance históricoMonje. Medianas45framesEditor: CPU8,362→8,394ms, GPU2,693→2,732ms, llamadas951→1204 y triángulos1140282→1488813; memoria de50texturas227716760bytes igual. Batches no disponible, flagsLOD/instancing no equivalen a optimización efectiva ni FPSWindows. Compilación/consola sin errores al cierre, capturas auténticas antes/después y deMAIN; incidencias de scripting inicial corregidas y no atribuidas al juego. Nuevas arquitecturas singulares, revisión humana y perfiladoWindows pendientes; no build nuevo ni gasto de créditos.

### 2026-11-25 · AETHERNIA 2.1 — ALDEA, NAVEGACIÓN Y UI
MAIN recibe2casas reutilizadas/6decoraciones/2senderos texturados y Nav privado, sin rehacer sistemas. Colliders ausentes detectados/corregidos antes de guardar.754/756componentes anteriores idénticos, solo referenciasNav/Skeleton_Warrior; .meta/GUID conservados. Cuatro aldeanos con tono por instancia y funciones intactas.
RTS buscaba y=0 sobre terraza1.45–1.50m: raycast físico antes del muestreo corto, obstáculos/ruta/preflight conservados. Libre/bloqueado, agentesNav/llegada PASS. Primer RPG con Skeleton real animado; movimiento elevado/presupuesto/destino inválido PASS; humanos Tripo intactos.
CONSTRUIR/B,7tarjetas con miniaturas,5categorías, recursos tempranos, skin128px compartida y minimapa esquemático reutilizando mapa. Tutorial5acciones, omitir/repetirAyuda y facts aditivos; costes, carga y botones comprobados. Recortes/etiquetaOmitir y cierreAyuda corregidos.
Cuatro NUnit distintas aprobadas(construcción1+tácticas3); construcción repetida1/1 trasUI. QAPlay por bloques/capturas1920/1366; fixtures fallidos conservados y corregidos, sin general nueva. MAIN abierta/limpia/parada, compilación sin errores y0scripts ausentes.
A/B45muestrasEditor/cámara dentro1mm: CPU8.4126→8.4246ms,GPU2.6696→2.7382ms,llamadas1034→1646,triángulos1440292→1652240. Arte agrega coste; sin afirmar FPSWindows/optimización. Mediciones iniciales de zoom distinto no comparables.
Tripo: elfo/enano×Guerrero/Mago/Monje; aldea humana predominante, otras bases después. Studio no operable y Bridge sin cliente al inspeccionar;0modelos/0créditos gastados por la tarea. Saldo~1580 del usuario/no verificado; CLI antiguo no usado como saldoStudio. Acción/prompts en Docs/TRIPO_AETHERNIA21.md. Sin compras/instalaciones/publicaciones/commits, solo statusGit de lectura autorizado.
Entrega/galería/memoria actualizadas. Revisión humana, seis modelos y rendimientoWindows pendientes. Autorías aplicadas no repetir; audio, originales y escenas anteriores conservados.

### 2026-11-26 · FULL POWER26 — COLISIONES, MOLINO, RTS Y RAZAS
Carreta antes sin collider/obstacle por autoría: ambos activos y generador corregido sin reejecutarlo. La regresión encontró marcador de misión dentro del carro: Chapter01Flow referencia ahora un acceso lateral serializado, sin cambiar objetivos/recompensas. Primer lote CapítuloI1/4; repetición4/4 tras corrección. Movimiento directo/clic, interacción y exclusiónNav comprobados.
Molino Tripo incorrecto conservado/desactivado. Prefab nuevo con torre3.4m, puerta1.05×2m, cubierta/velas, suelo de aproximación y Nav propios; recolocado para no solaparse visualmente con la casa. Caras invertidas de cubierta corregidas; material PBR de arcilla reutilizado sin modificarlo.
RTS: barra de formación inferior con skin común, estados/botones anteriores conservados; foco inicial del héroe y mensajes de despliegue específicos. Libre/bloqueado atómico, órdenes/llegada y layout1920/1366 PASS.
Siete derivados Blender locales sobre humanos Tripo: elfo/enano×Guerrero/Monje/Mago y guardia aldeano. Cambian proporciones/malla y reposo del esqueleto coherentemente, añaden orejas/barbas/casco/coleto/broquel, comparten PBR/UV/pesos/perfil y sockets. Catálogo privado26 solo MAIN, factory y preview consultan raza/clase con fallback previo. Tres guardias y reclutador sustituyen visuales antiguos desactivados; IDs/reglas/colisiones originales conservados.
Piloto élfico deformado y orientaciones incorrectas detectados en capturas y corregidos; orejas/barbas revisadas. Seis selecciones, desplazamiento, persistencia y ataques reales en MAIN PASS;105muestras de malla animada sin NaN/explosiones. Nuevas NUnit8/8: CapítuloI4, construcción1 y tácticas3, sin general nueva. Tácticas incluye escena heredada; los bloques Play raciales sí usan MAIN.
Blender portable4.5.17 oficial verificado SHA; Store5.3 deniega ejecución directa. No instalación global/plugins, Git, publicaciones ni consumoTripo. CUA no disponible por módulo ausente; saldoStudio del usuario no verificado. Privados/originales/ZIP y escenas anteriores conservados; respaldos puntuales con .meta. Build nueva en curso, QA Windows aún no declarada aprobada.

#### Cierre FULL POWER26 R4
Siete Avatars reconstruidos conservando los metadatos de escala del importador de destino; copiar HumanDescription del origen1.84 causaba miniaturización al animar.147muestras finales7×7×3 con alturaIdle/suelo PASS; seis variantes Walk/Run/ataques/guardar-cargar y capturas actualizadas.
BuildR4 Succeeded0errores/2avisos antiguos AudioDirector,797175391bytes/37.0s con caché; primerbuild2774.7s recuperado de BuildReport tras timeoutCLI15min. R1/R2/R3 conservadas.2avisos no se presentan como errores ni se modifica AudioDirector fuera de alcance.
R4 Windows8procesos funcionales PASS: campaña nueva, reapertura y6fixturesraciales; estos últimos compruebanFBX/Avatar/materiales/altura animada/persistencia, no campañas completas. Teclado virtual QA reforzado tras falloR1; inspección QA temporal AlwaysAnimate/offscreen tras medida inválidaR3Monje oculto. Culling/controles normales intactos, ajustes QA restaurados; fallos previos conservados.
Sin FPS nativos: jugador oculto0frames automáticos. MAIN limpia/parada,0scripts ausentes; autoTick/backgroundfalse.34archivos nuevos conmeta válido/sin GUID repetido en ese alcance. Retratos, animaciones específicas, aceptación artística y acabado BG3 pendientes.

### 2026-11-26 — PRESENTACIÓN27
Corrección visual acotada sobre MAIN. Guardias derivados human_guard tenían manos dentro del torso; tres instancias usan copia limpia del Guerrero original. Aldeanos originales sí contienen manos/pesos. SieteNPC comprobados en juego, fotos de guardia/campesino/Mara desde ambos lados.
Catálogo privado nuevo: guerreros raciales rechazados desactivados y conservados; elfo/enano/orco usan humano provisional explícito, sin afirmar identidad visual racial resuelta. Guerrero base sin escudo cosmético y espada ligada a inventario/contexto; los prefabs originales y sus políticas permanecen.
Un evento de nivel alimentaba dos presentadores: Chapter01Flow cede ese aviso al banner KingdomManagementWorld; otros avisos/fallback conservados. EnemyCombatVisual ahora alimenta Speed del BlendTree además de Locomotion/GaitRate, reutilizando clips y controlador.
Play sobre MAIN: cuatro selecciones, sieteNPC, un banner, ataqueRPG, equipo enRPG/RTS y guardar/Continuar PASS;191muestras esqueleto y fotosIdle/Walk/Run. RTS despliegue bloqueado/libre/Nav PASS. Compila sin errores; ChapterArrival1/1; Production2Tests17/18 con fallo de perfil antiguo frente a Windows_Test_01 actual, conservado abierto. Sin general nueva ni nueva build; R4 previa no incluye estos cambios.
Studio/Edge inaccesible por módulos de control ausentes; Bridge receptor activo, sin cliente conectado a este Editor.0generaciones/0créditos;7prompts preparados, modelos raciales y evaluación humana pendientes. Sin Git ni originales modificados; respaldos con.meta y guía/galería en Docs/ENTREGA_PRESENTATION_FIX27.md.
### 2026-11-27 — RACIAL V3, piloto en desarrollo
Inspección real de tres humanos, cámara/luz/escala común y guía élfica derivada mediante imagegen; guía diferenciada de capturas de modelos. Tripo Studio OAuth: una generación P2, remesh, textura/PBR/rig y una corrección de textura/PBR del mismo modelo; siete tareas aceptadas. Cargo/saldo no verificables, no inventar consumo ni reserva cumplida.
Retopo remota perdió rostro/orejas; resultado rechazado. Blender recupera malla inicial, reduce conservadoramente, conserva/proyecta UV y transfiere pesos; corrige centrado, poseT y fuga de pierna contraria. Prueba posterior de cuatro paneles de cuero con grosor comparte UV/material. Sigue fallando el faldón visualmente: NO APROBADO ni añadido al catálogo.
FBX/Humanoid67huesos, mapasPBR4Kfuente/2KsecundariosUnity, staging y escena comparativa aislada.42muestras numéricas y Play de cuatro modelos con siete movimientos, PNG auténticas; no equivalen a aprobación visual. Contrato humano1/1/compilación PASS. Descarga HTTP403 resuelta conHTTP2; cabecera identificóFBX pese al enlace. Fallos de fixtures/importación/pesos preservados y documentados, no generan personajes extra.
MAIN/humanos/reglas/slots conservados; sin Git, build ni instalación adicional. Ocho raciales/guardia pendientes. Ledger LocalProduction/RacialV3/Private y múltiples respaldos.meta. Informe Docs/RACIAL_V3_PILOT.md, cola y galería; siguiente paso corregir faldón existente antes de ampliar producción.
## 2026-11-27 — Racial V3, producción acelerada
- Elfo Guerrero corregido sin regenerar: saneado de pesos, costuras centrales y malla de49.849tri, PBR/rig conservados.
- Nuevos Elfo Mago/Monje mediante cuerpo/ropa/rig existentes y cabeza élfica modular; catálogo compartido publicado tras prueba real.
-12muestras básicas finales y54checks MAIN: UI,3clases,movimiento,guardado/carga privados,RPG y RTS del Guerrero. Dos errores iniciales del fixture se conservan registrados; no eran regresiones del juego.
- Usuario autorizó dos bases Enano/Orco≈120 orientativos: generación+PBR y rig SUCCESS para ambas, sin reintentos. GLB Meshopt incompatible con Blender directo: conversión FBX solicitada. Cargo real desconocido.
- Sin Git, sin escena sobrescrita ni cambios de reglas, sin nueva build. Pulido avanzado y seis variantes restantes pendientes.

### Racial V3 — hito nueve combinaciones
- Dos bases nativas Enano/Orco importadas PBR/Humanoid, seis vestuarios adaptados con pesos preservados y calzado/manos raciales; sin nuevas generaciones.
- Catálogo principal9/9 tras54+112checks Play dirigidos y12+24poses finales; humanos y MAIN sin reescritura. Guardados QA aislados.
- Costuras/cuffs/calzado corregidos; arte provisional y revisión humana pendientes. Dos exportaciones FBX oficiales compatibles; cargo real no consultable.

### Racial V3 acelerado — estructuras integradas y cierre básico
- Se conserva el catálogo9/9 ya publicado y los humanos. Nueva Herrería reutiliza ArtEnv01/materiales y recetas existentes; Aserradero mantiene ID workshop, economía y compatibilidad antigua.
- Smithy/base-mejorada/yunque, icono real y módulos piedra/estandartes compartidos en ProductionFastRacialV3. Originales/escenas no reescritos; respaldos.meta locales.
- Ayuntamiento/Cuartel muestran3tiers usando BuildingRecord1–2 y nivel3 existente del reino; detalles nuevos sin colisiones adicionales. Costes/reclutamiento/población/guardado existentes.
- Bug comprobado: panel de forja solo admitía coordenadas del campamento antiguo. Ahora admite territorio propio con Centro; inventario reconoce Herrería y conserva taller.
- Archivos: SettlementRules,WorldConstruction,EquipmentOperations,KingdomVisualLibrary,BuildingLevelMarker,KingdomPanel.Management08,DemoSettlementPanel,ProgressionInventoryView;2assets y KingdomEvolutionTests.
- Unity6000.5.8f1:124/124comprobaciones finales Play de edificios,15/15NUnit dirigidas;36poses/166checks de personajes del hito previo, no regresión global.
- Intentos previos preservados: búsqueda de botón en jerarquía errónea y fixture sin llegada (guardado rechazado correctamente); pasada nueva corregida limpia. Lanzamiento de tests solapado interrumpido, sustituido por ejecuciones dirigidas secuenciales.
- Capturas auténticas/slotQA privado Logs/RacialV3/BuildingsFinal; revisión visual humana, costuras y animaciones avanzadas pendientes. Sin Git/build nueva/créditos adicionales de estructuras. Cargo real Tripo no consultable;≈120 solo referencia autorizada.

### Corrección y pulido V4 — integración local
- Elia patrullaba sobre el mercado nuevo; antiguo collider cubría solo mostrador pequeño. MAIN guarda nueva posición lateral/rutas, mostrador sólido y carving. Interacción preferida del puesto apunta a Elia; se conserva Examinar mediante diálogo.
- Reino utilizaba coordenadas absolutas sobre Construir. Anclajes de esquina separan Construir/Reino/Descanso y mantienen accesibilidad según desbloqueo/territorio. Cabecera con raza y autoajuste TMP; estados de formación más claros.
- Monje V4 deriva de recursos existentes: cabeza/orejas más legibles, tela ámbar, PBR/UV/rig preservados; retrato real Unity opcional en catálogo. Originales y otras8variantes conservados.
- Revisión visual detectó intersección de faldón heredada durante ataque. Dos ensayos locales de vértices/pesos fueron rechazados y restaurados exactamente. Solución final: perfil/controller derivado y máscara de brazos/cabeza para Attack/Hit; locomoción/pelvis/piernas originales. Se volvió a probar antes de republicar.
- 161comprobaciones Play dirigidas,15poses candidato+15baseline y3NUnit únicas PASS. UI3resoluciones, RPG/RTS, construcción2edificios, comercio, carro, guardado/Continue y nueva apertura. No campaña completa ni aprobación artística humana.
- Scripts:InteractionPoint,PlayerCommands,WorldExploration,DemoSettlementPanel,KingdomPanel,MedievalHudView,CampaignFormationView,LegacySdfPresenter,CharacterVisualCatalog. MAIN yClassVisualsClean; nuevos recursos LocalOnly/Tripo/PolishV4/ElfMonk.
- Backups.meta locales; cierre previo del Editor sin causa confirmada, reabierto correctamente. Sin Git/build/Tripo;0generaciones/0créditos nuevos. Evidencias auténticas Logs/PolishV4; galería Docs/POLISH_V4_REVIEW.html.

## Polish V5 — corrección visual y equipamiento · 2026-11-28
Minimapa/ficha y retratos provisionales corregidos;4Guerreros con espada/escudo Blender y grip de dedos que preserva cuerpo; ElfoMonje con tinte moderado, sin tocar rig/pesos.
5sacos/2carretas originales, tejido+normal, alineación a sólidos/carving y4aros abiertos; geometría de equipo/props agrupada por material conservando triángulos.
Fix ItemCatalog.Visual y bindings alternativos por vista. Catálogo conserva12personajes; solo5representaciones sustituidas por derivados, originales retenidos.
225checks dirigidos de Play (24+85+69+28+19), no pruebas unitarias independientes;1/1NUnit capítulo completo Guerrero131,08s;12Avatars/0scripts perdidos;compilación y Console final sin errores.
Bastón modular preparado,4Magos candidatos RECHAZADOS por capa; nunca publicados. Experimentos conservados y separados; continuar limpieza real en Blender antes de integrarlos.
Respaldos con.meta en LocalBackups. Sin Git/build/descargas ni llamadas Tripo;0créditos. Escena MAIN limpia en EditMode. Detalles/capturas en Docs/ENTREGA_POLISH_V5.md y POLISH_V5_REVIEW.html.


## VisualProduction06 — interfaz unificada y producción gráfica local · 2026-11-29
- Skin de carbón/bronce, inventario3ranuras con bolsa/arrastre y detalle, retratos reales, recursos, presupuesto de combate, selección RTS/minimapa y diario por misiones. Costes, estadísticas base, formato de guardado y reglas RPG/RTS conservados.
- Producción:1talismán Tripo PBR revisado en Blender/11cm5912tri;10props originales para renders;53sprites(16iconos,24retratos,8miniaturas,5skin). Prefabs/materiales en LocalOnly/Production06; fuentes originales/ZIP/.blend fuera de Assets. No regeneraciones de personajes/edificios.
- Accesorio sigue torso Humanoid y superficie de la ropa. Bolsa física conecta recompensa existente de mazmorra, espacio y recogida única. No nuevo drop general por enemigo.
- Correcciones verificadas: gamma de capturas RGBA, orientación/escala FBX, ranuras vacías, tildes mixtas y recortes RTS/cuadrícula. Errores iniciales de arneses y CS1503 de Window.transform corregidos; rastro retenido. No se borró Console.
-304aserciones dirigidas de Play:26inventario+33combate/UI+145personajes+19diario+69construcción+12finales.1/1NUnit actual WarriorCompletesFiveMissions PASS131,19s. No sumar reintentos ni presentar como regresión global/aprobación humana.
- MAIN/GUID conservados, un adaptador añadido;12Avatars válidos,12prefabs nuevos sin scripts perdidos,19materiales URP. Sin Git/build/instalaciones. Estimación Tripo≈30créditos, cargo/saldo real no consultables;1generación+1exportación del mismo modelo.
- Pendientes: Mago modular/capa, ranuras extra, drops generales, arquitectura/perfilado Windows y aprobación humana. Entrega/capturas en Docs/ENTREGA_VISUAL_PRODUCTION_06.md y galería local. AI_STATE actualizado, respaldos con.meta en LocalBackups.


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

### Cierre del checkpoint Master V5 (no cierre del megaprompt)
- Kit inicial corregido: bastón Mago/vendas Monje en Chapter01, mismo +1daño; guardados viejos y otras escenas conservan IDs válidos. Icono de bastón renderizado en Unity;27checksPASS.
- Repetición posterior:64gameplay y33selector/RTS para las tres clases PASS. No se repitió campaña completa tras este ajuste; NUnit previo Chapter01 4/4 y equipo9/9 se distinguen.
- Gestión: último NUnit1/1PASS63,63s tras fallo callback E sintético; diagnóstico recibe E, causa intermitente abierta. No se modificaron controles para ocultar el fallo.
- MAIN abierta/limpia, GUID conservado;9variantes raciales válidas/3elfos MasterV5/0scripts perdidos en raíces. Estático124entradas/62GUID/0problemas, alcance limitado.
- Galería/informe/AI_STATE actualizados. Bloques C magos antiguos, D mundo/NPC y revisión humana continúan pendientes. Sin Git ni nueva build.


## Character V6 — corrección de calidad · 2026-11-29
- Producción masiva detenida. Ocho referencias iniciales y OrcoGuerrero añadido; PM-3 confirmado ElfoGuerrero. Copias de referencias sin tocar originales.
- Diagnóstico Elfo:96.052→35k(-63,56%)sinbake,2K y preview mal iluminado; recursos preservados/no publicados. Nuevo Orco único H3.1detailed/4KPBR,950.724tri.
- Candidato70ktri con UV nativas/shrinkwrap/bake real high→low;CUDA202,8s para reducción+bakes en la pasada final. Errorp95.787mm/max1.477mm en8491muestras, no Hausdorff global.
- Quadriflow no completó; se detuvo proceso propio>15min sin borrar checkpoint. Se conserva reducción triangular, no se declara quadretopo.
- ImportaciónMCP corregida al declarar application/octet-stream; mismo idempotency_key. Rig67/54Humanoid, cuatro pesos normalizados y UV restauradas en70kcaras tras cuantización; sin otra generación.
- Se rechazó el primer bind por brazos elevados pese a finitud113checks. Bindforward+Z y ModelFacing180 separados corrigen poses;113checks finales y28checks Play nativo con catálogo/slots privados.
- Materiales compartidos URP calibrados sin pintar mapas; espada/escudo existentes como objetos únicos independientes. Ningún recurso nuevo reemplaza selección jugable.
- PreviewDPI125% recortaba ReadPixels; EndStaticPreview lo resuelve. Rótulos revisión con Transformpadre evitan resetRectTransform;7checks/3capturas finales. Evidencia fallida previa conservada.
- MAIN/Production2/catálogo iguales por SHA;12contratos originales válidos,0scripts perdidos. Metadatos58entradas/29GUID/0problemas. Sin Git/build/cambios de gameplay.
- Solo Orco≈75créditos documentales después de directiva;V6 previoElfo+staff85,total160; cargos/saldo real no consultables. No compras/regeneraciones.
- Entrega Docs/ENTREGA_CHARACTER_V6_CALIDAD.md, galería interactiva CHARACTER_V6_QUALITY_REVIEW.html y escena aislada LocalOnly/Tripo/CharacterV6/QualityPilot. Aprobación humana/tandas siguen pendientes.


## Master V8 ? bloque personajes/equipo/UI ? 2026-11-30
- Publicadas doce combinaciones tras QA: cuerpos originales humanos/elfos conservados y cinco nuevos con PBR4K/baking/Humanoid. OrcoV6 reutilizado, sin nueva generaci?n.
- Cadencia por escala del Avatar, animaciones por clase y contextos opcionales; no modifica estad?sticas/velocidad. HumanMageV3 elimina b?culo fusionado y repara capa; dos intentos locales rechazados retenidos.
- Escudos ligados a Offhand, no a espada; ocho slots de presentaci?n.81 checks reales/4razas y9/9 NUnit de equipo.
-302 checks reales sobre cat?logo publicado/12combinaciones;2088 poses aprobadas; no equivalen a victoria ni revisi?n humana.
- Open Main Scene corregido al Cap?tuloI, MAIN_SCENE y prueba actualizada al perfil Windows vigente.17/18 anterior y fallo de etiqueta conservados;18/18 final.
- Men? limpia etiquetas E19 y usa retrato real V8.19 checks/capturas Unity1920/1366 antes/despu?s; selecci?n sin overflow final. Galer?a Docs/MASTER_V8_REVIEW.html.
- Lote autorizado:25tareas terminalSUCCESS, cinco cuerpos,375 cr?ditos documentales generaci?n+rig; saldo910 comunicado antes del lote, saldo/cargo actual no verificable.
- Backups puntuales con .meta; sin Git. Campa?a IV/V, evaluaci?n humana y Windows alfa siguen pendientes.


## Master V8 ? continuaci?n IV/V y candidata Windows ? 2026-11-30
- MasterCampaignRules/Arc a?aden objetivos persistentes IV/V, producci?n efectiva, patrulla/vig?as/jefe RPG, defensa RTS, recompensa ?nica y elecci?n final. Reutilizan servicios y ?reas; no escenas nuevas, cambios de modelos ni migraci?n destructiva de guardado.
- RtsKingdomDefense comparte su implementaci?n bajo contexto MasterDefense; KingdomEvolutionChapter omite este contexto para evitar doble resoluci?n. WorldExpansionChapter/Operations y CampaignGrowth enlazan objetivos y recompensas.
- Rutas dirigidas I,II,III aprobadas por separado;2/2 MasterCampaignV8Tests desde guardado III real. Primera0/2 retenida: error de fixture Demo nulo y producci?n sin asignaci?n; corregidas condiciones de prueba, sin debilitar el objetivo ni regalar recursos.
- Resoluci?n detect? t?tulo/bot?n cortados; textos acortados y nombres localizados.37checks finales: ocho ranuras v?a eventos Drop, retorno a bolsa y persistencia; capturas reales1920/1366.
- Candidata Windows iniciada en carpeta nueva MasterV8Alpha01Windows; no afirmar ?xito hasta build.json y prueba real del proceso. Probe solo se instala con argumento expl?cito.
- Revisi?n humana, iconos, balance12variantes y recorrido I?V desde partida nueva continuo siguen pendientes.

- Windows R3: Builds/MasterV8Alpha01WindowsR3/Aethernia.exe,0errores/2avisos AudioDirector obsoleto existente,1.33GB;193checks nativos/exit0. Sin excepciones administradas finales.
- R1/R2 conservadas. Solo corregidas esperas de carga aditiva, entrada normal por menu y fundido del verificador; gameplay no alterado para aprobarlo. Capturas finales revisadas.
- Editor MAIN limpio,Play parado,autoTick/backgroundfalse,0errores actuales; historicos retenidos. V8 sigue con revision humana, balance y recorrido continuo pendientes.

## 2026-11-30 — REFINEMENT09
- Tres elfos rehechos desde las referencias correctas: PBR4K, 70k/65k/60k triángulos, 1.88m, Humanoid54 huesos mapeados, armas independientes; fuentes originales preservadas. 15 tareas Tripo, ≈225 créditos documentales; cargo no verificable.
- Visibilidad táctica contextual sin alterar físicas, NavMesh ni línea de ataque; placa superior medieval y nueva distribución de inventario con vista3D reutilizada.
- Guía/diario/marcador continúan después de I mediante hechos existentes; 40 comprobaciones con guardados reales y reclutamiento/suministros nativos.
- Evidencias y límites: Logs/Refinement09; no declarar campaña continua I–V ni aceptación artística humana. Sin Git ni reautoría de escenas.

- R09-QA: 305 checks/12 identidades publicadas; UI inventario36 y selección17. EquipmentLoot primero8/9 por Animator.Play de estado inexistente en controlador antiguo; corregido con HasState, repetición9/9. Production2 18/18. Capturas finales con aspecto correcto y luz de estudio local, sin tocar cámaras jugables.

- R09-WINDOWS: R2 compilada0errores/2avisosAudioDirector previos;193checks nativos/exit0. R1 preservada, R2 incorpora corrección de glifos/títuloII. Main limpia sin Play; ENTREGA_REFINE09.md y REFINE09_REVIEW.html. Aceptación artística y campaña continua I–V pendientes.

## 2026-11-30 — REFINEMENT10
- Reproducida mezcla visual: el estudio oculto del inventario seguía activo, en el mismo espacio/layer de selección. Se veía un HUMAN_Warrior encima del MonjeEnano y del GuerreroElfo.
- RuntimeClassPreview ahora nace apagado, apaga cámara al ocultarse, usa ubicaciones aisladas liberables y luz/Idle/encuadre correctos. No se cambiaron cuerpos, rigs, estadísticas ni texturas; sin Tripo.
-128checks de previews/12,52gameplay/2 y19inventario/2. Comparación real antes/después y giro conservado.
- Continuación propia desde I: descanso/suministros pagados, Ilan y RPG, recompensa, II/defensaRTS/pista/cierre y primera misiónIII; guardado/carga sin premios repetidos. Fallos iniciales del driver conservados: descanso en aldea y turno manual de Ilan omitido.
- GuíaIV ahora explica el requisito existente de reinoNv3 y apunta al Centro; NPC aclara control manual/Asistencia del compañero. No se alteran condiciones ni recompensas. IV/V2/2 repetidas desde guardadoIII.
- Respaldos +meta en LocalBackups/20261130T164546Z-manual-479e48 y165725Z-manual-cbeef2; originales/escenas conservados. Entrega Unity local, sin nueva build solicitada.

- R10-FINAL: guía43 y reglas14PASS; Production2 18/18, EquipmentLoot9/9 y MasterCampaignV8 2/2. Previews128/12 repetidos tras ajuste final. MAIN limpia y sin Play; no nueva build. ENTREGA_REFINE10.md y REFINE10_REVIEW.html contienen resultados/límites; revisión humana pendiente.

## 2026-12-03 — V10 ambiental: recursos completos, integración bloqueada por disco
- Proyecto Desktop correcto, sin Git/subagentes. Unity6000.5.8f1 existente mantenido; no tocar proyecto Forestal paralelo.
- Blender background:7módulos originales/UV/FBX/.blend,8208tri. TripoPortal yStatueSUCCESS,PBR4096,LOD0/1/2 y renders auténticos conservados. Aproximación110créditos documentales,cargo real no verificable,saldo comunicado390. Ledger con IDs sinURLs firmadas.
- Preparados5archivosruntime yautoría de5regiones/5actividades persistentes. NO escenas creadas ni integración/Play/build validadas. Unity bloqueado por modal Low disk space:530MB al detectar,425MB al checkpoint. Usuario avisado de liberar≥10GB y cerrar aviso.
- Para no dejar integración parcial:AudioDirector,ProductionJournalView yRegionalMiniMap restaurados byte a byte;2clasesnuevas conservadas fuera deAssets junto a copiaspreparadas enTools/WorldV10/Staged. MAIN sin cambio porSHA. No se borró trabajo previo.
- offline_validate.py26checksPASS CRC,mapas4K,packing,kit,SHA ybaseline; NO pruebasUnity/FPS. apply_staged.py valida disco,SHAyrespalda antes de aplicar. Reanudación exacta enTools/WorldV10/RESUME.md yAI_STATE.
- Alfa0.3,recorrido nuevoI–V,20misiones ybuildWindows permanecen pendientes; buildR2anterior conservada. No declarar V10terminada.

## 2026-12-04 — V10 Alfa 0.3 R2 integrada y validada
- Trabajo exclusivamente Desktop, sin Git/subagentes ni nuevas generaciones Tripo. Respaldos puntuales preservados.
- Cinco regiones aditivas reales: bosque,frontera,cripta,fortaleza,santuario. Cinco actividades persistentes conectadas con campaña,23encargos en catálogo; personajes y sistemas anteriores conservados.
- Reutilizados 7 módulos Blender y 2 assets Tripo anteriores; roble curvo,pavimento biselado y decorados exclusivos. Ocultación reversible de arte remoto legado; físicas intactas.
- RTS: corregidas reservas fuera de NavMesh al construir Centro junto al borde. R2: navegación forestal en Awake antes de Continuar; Surface forestal desactivada deliberadamente para evitar duplicación.
- QA: actividades72,UI/audio67,Production2 18/18dirigidas; campaña nueva I–V GuerreroHumano y linaje SHA; WindowsR2 193checks/12identidades,exit0 desde guardado forestal real. R1falló ese arranque adicional y se conserva evidencia.
- Build R2 0errores/2avisos antiguos. ZIP R2 CRC/SHA PASS,942501982bytes; SHA396a97d7655238ff5a3141439141c2645bfd23bc19c5f06daa346aeb17a33e5b. R1ZIP histórico no distribuir.
- Eliminación de nuestra extracciónQA rechazada por revisión automática; no se borró ni se intentó eludir. Alternativa incremental con ZIPR1 previamente verificado completada.
- Unity con MAIN abierta/limpia,Play detenido. Docs/AI_STATE,ENTREGA_V10,V10_REVIEW yTools/WorldV10/RESUME actualizados. FPS interactivos,arte/balance humano y otras rutas/clases pendientes; no afirmar fase artística final.


## 2026-12-04 — V11-LOCAL-REFINEMENT (en desarrollo)
Implementación local en MAIN:menú/pausa,preview,kit y descanso,Mover/auxilio,talentos pasivos,mercado,mina,Elia,halo de botín,compañeros y casa reutilizada. Sin Git/Tripo/compras. Respaldos con SHA fuera de Assets; originales preservados.
Pruebas dirigidas reales: {"front": 35, "camp": 30, "group": 21, "integration": 23, "visual": 38, "mine": 24, "shop": 22, "companions": 28};NUnit18/18. No sumar como regresión global. I nuevo PASS;II–V/build pendientes.
Fallos QA conservados:icono SpriteMultiple y localización de PartyWorld corregidos;Escape virtual no certificado;consulta de reclutamiento incluía otro panel oculto, filtro acotado;texto de plazas vacías recortaba, abreviado y comprobado. Selección de edificio ya no se sustituye al refrescar contador.


## V11-CHECKPOINT-CAMPAIGN-VERIFIED — 2026-12-04
Cadena nueva I–V Guerrero enano PASS;II67/III104checks,IV–V1/1 nativa. SHA enlaza checkpointIII;inputs históricos restaurados. Notice15checks:retrato ydestino correctos héroe/compañero. Build/Windows/ZIP consultar Docs/ENTREGA_V11.md y reportes actuales;revisión humana y alcance V11 restante abiertos.


## V11-CANDIDATE-WINDOWS-VERIFIED — 2026-12-04
BuildAlfa0.4 candidata:Succeeded,0errores/2avisosCS0618preexistentesAudioDirector;7escenas.Windows original193PASS yZIPextraído193PASS,código0ambos.CRC/SHA/x64 verificados;V10conservada.MAINlimpia,Playdetenido,MAIN_SCENE y7escenas activas.
Cadena I–V nuevaGuerreroEnano verificada;alcance V11 completo yrevisión humana siguen abiertos:ESC real,FPS,balance otras clases/ramas,arte yprofundidad talentos/acciones propias de aliados.Ver Docs/ENTREGA_V11.md;AI_STATE actualizado.


## V111-PHASE0-USER-SAVE — 2026-12-04
15archivos originales respaldadosSHA;copiarealElfoGuerrero4 elegida por usuario yHumano2 conservan datos;baseline56PASS;partida nueva CapI nativoPASS.Cargar=Continuar era bug de acceso real,sin selector.BUILDV11confirmada porPlayer.log,no atribuira ejecutableantiguo.Diagnóstico Docs/DIAGNOSTICO_V111.md.Nuevacelebración3clases porXPnativo en pruebas;fallovisual deMeshLegacy/TMP retenido/corregido,renderpendienteverificación.No buildV11.1 todavía.

### 2026-12-04 — V111-INTEGRATION
Selector de aventuras seguro, LevelCelebrationView/FantasyOrnamentGraphic, progresión activa compatible, CampRestSystem recupera Ilan antiguo sin borrar muerte permanente, CampaignSkillsView respeta actor. Menú/preview medieval y versión0.4.1. Pruebas y límites en Docs/AI_STATE.md y Logs/Refinement111. Originales protegidos; sin Git/Tripo/compras.

### 2026-12-04 — V111-R2-WINDOWS
ResidentNavigationRecovery acota recuperación de bloqueo de evasión en trabajadores;no cambia tareas,carga,recursos ni NavMesh global. Caso real del elfo4 reproducido antes ycorregido después. Build0.4.2 separada yZIP verificados en procesos originales/extraídos. Conservadas pruebas fallidas previas ytodos los guardados originales. Matriz y33capturas registradas;V11.1 no se da porcompleto.

## V11.2 R3 · 2026-12-08
Estado: avances verificados; fase completa pendiente. Centro/Defensa/guíaK reparados; caminos visuales URP desde rutas nativas, sin física nueva. Archivos: KingdomPanel.Contextual, CampaignKingdomOperations, WorldCampaignOperations, WorldExpansionChapter, WorldConstruction, WorldV10, SettlementApproachPaths, shader/materialcopiado, AssaultGuidanceTests ydiagnósticosopt-in; Tools/Refinement112R3. Backups puntuales con .meta.
Pruebas: NUnit3/3;Editorasalto44/caminos41/Guardián50;Windows0.4.4asalto44/caminos41,pista39/UI30/nav31/driver62,regresión193raw+193portable;ZIPCRC/x64/211SHA;18originales yR2ZIP SHA intactos;MAINlimpia. Recibos/capturas Logs/Refinement112R3.
Incidencia abierta P1: Ilan murió permanentemente enGuardiánIII QA; IV briefing/producción/suministrosreales, pero patrulla exigeacompañantevivo yKingdom bloquea reclutamientoRPG alternativo. No modificar losoriginales ni resucitar. Reanudar enotra copia dechapter4-ready.json sinrepetir gastos; luegoIV/V ypulido restante.

## Instalador Aethernia044 — 2026-12-10
NSIS3.13portable oficial, español/perusuario/Inicio/escritorio opcional/desinstalador. Archivo PARA_COMPARTIR/Instalar_Aethernia_0.4.4_Windows.exe,934199260bytes;SHA256 E5D18DB0CD9FCDCD180E055255B1D95D017DE42B14BAAA5B0C0A019FBDDE49C5. Compresiónzlib,212archivos idénticos; sin partidas/proyectoUnity. Fallo inicial de normalización de rutas nuevas corregido mediante Win32 ypreflight7PASS; intentos fallidos retenidos. QA final19checks+193deljuego;18guardados originales ycanarios personales conservados al desinstalar. Sin Git/Unity/credenciales/compras. Recibo Logs/Installer044/result.json. Sin firma digital ni validación visual del asistente.

## V12 · primer bloque en desarrollo
GuidedIntroduction ampliado sin nuevo sistema narrativo; Tutorial12 añade28definiciones, guía/repaso/opciones, senderoPSpooled128/NavMeshcompleto yD20de20caras conrenderdela resoluciónreal. Hooksdeaprendizaje solo trasaccionesaceptadas. Compilación y4NUnit inicialesPASS; QArealruta/Mara pasó, ctorNavMeshPath temprano corregido; recortesbotones/VFX refinados, adapterinventario actualizado. Prueba completa aún pendiente; sinnewbuild ni cambiosmodelos/escenas. Backupfuentes+meta y18partidasactuales; Logs/Tutorial12/Tools/Tutorial12.
