# V12.1 — Tutorial contextual
Estado: candidata técnica Windows0.5.1R2 validada; revisión humana pendiente.
MAIN: `Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity`.
Abrir con Tools > Aethernia > Open Main Scene y Play. Para revisar el tutorial completo, crear una partida nueva.

Cambios:37IDs estables(34automáticos), estados/prerrequisitos, retiro de la cuota abstracta de3m; primera orientación hacia Mara.
La curación se ofrece con lesión/raciones/contexto legal y se confirma por consumo y ganancia reales. Usar la última ración hasta PV máximos no bloquea la lección.
Movimiento confirmado por el actor y su desplazamiento aceptado; destinos rechazados no dan crédito. Se probó un recorrido menor de0.5m.
Espadas/báculos/escudos sin agarre validado ocultos en modelos y previews; assets/equipo lógico/daño/guardado conservados.
D20 lateral bajo el minimapa, resultado nativo; prueba de golpe letal cara17/Sequence12 enExploration.
Sendero independiente de la tarjeta, interruptor Mostrar/Ocultar, rutas completas NavMesh, llegada yfallback al marcador/mapa.
Categoría Producción, selección física de Granja/Taller y borde/flecha sobre el botón real +Trabajador. Producción automática existente conservada.

Pruebas Editor:21NUnit dirigidas; entrada130, CapítuloI161,12identidades184 y economía avanzada34. Son comprobaciones/transiciones, no ese número de escenarios independientes.
Recorrido real: seis misiones delCapítuloI, construcciones con costes existentes,3reclutas pagados, defensaRTS, molino yguardado/carga.
Economía: preview, sitio inválido, cancelación sincoste, nuevaGranja, trabajador físico, entrega y mantenimiento reales, migración de copia avanzada.
12combinaciones: modelo correcto, Humanoid, materiales, creación/inventario sin montajes defectuosos, movimiento ysave-load.
Capturas reales1080/768 yrecibos: `ProyectoRPGRTS/Logs/Tutorial121`. La captura UI-final usa Repaso sobre una copia QA completada y no modifica narrativa/recompensas.
Fallos del adaptador y el primer resaltado opaco se conservan; el borde fino posterior está verificado. No contar fallos como aprobados.
18partidas originales/selector protegidos por SHA; ninguna restauración sobre laspartidas privadas.

Revisión humana: orientación aMara; Movimiento/selección/Atacar/Fin de turno; dado lateral; consumir ración lesionado; Centro/Producción/Granja; seleccionar edificio y+Trabajador; defensa y cierreI.
Pendientes: comodidad de lecciones, audio, rendimiento interactivo, derrota/relevo y recorrido nuevoII–V. Incidencia heredadaP1 conIlan muerto sigue abierta; no se revivió a nadie.
No Git, Tripo, compras ni nuevas dependencias. Modelos/escenas originales yversión0.5.0 conservados.

Entrega final: `PARA_COMPARTIR/Aethernia_0.5.1_Windows/Aethernia.exe`; conservar la carpeta completa.
ZIP: `PARA_COMPARTIR/Aethernia_Alfa_0.5.1_Tutorial_Contextual_Windows.zip`,940274927bytes.
SHA256: `bdac83dfddb739adf379c4804ca24ad3722bbcbbd99b5abacee884a578cd7c8c`.
BuildR2:0errores/2avisos heredadosAudioDirector. Windows129/162/34/184; portátil205 PASS.
CRC/x64/184SHA,18partidas originales y18fuentes SHA PASS. MAINlimpia yMAIN_SCENE verificados.
15capturas auténticas sin edición: `Docs/Validacion/V121/Capturas`; índice de origen/SHA: `Docs/Validacion/V121/capturas.json`.
R2 oculta/pausa elD20 bajo ventanas yreanuda su tirada original; rótuloConsumir legible ycontador solo automático.
Cierre reproducible: `ProyectoRPGRTS/Logs/Tutorial121/final-result.json`. Versiones anteriores conservadas; sinGit/Tripo/compras.
