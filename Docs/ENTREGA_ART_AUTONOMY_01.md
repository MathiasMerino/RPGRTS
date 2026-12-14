# Aethernia — integración artística autónoma 01
2026-11-25 · copia local de Desktop · sin Git, compras, descargas o créditos consumidos.

## Dónde probar
Escena principal: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
Tools > Aethernia > Open Chapter I Gameplay > Play; elegir clase y comenzar normalmente.
La casa y el nuevo sector agrícola están al oeste/suroeste de la plaza, aproximadamente x -30..-2, z -19..9.
Candidata A/B conservada: Assets/01_Scenes/02_SUPPORT/Aethernia_Art_Autonomy_01.unity.
No se regeneraron escenas anteriores. El ejecutable Kingdom 08 anterior conserva su versión; esta entrega se prueba en Unity.

## Mejoras implementadas
- Integración real del sector validado de 28 m en la campaña: terreno con terraza/rampa, huertos, pasarela, drenaje y vegetación.
- Reutilización de casa Tripo, robles, sotobosque y accesorios; 15 árboles originales recompuestos/desactivados solo en la escena, assets conservados.
- Terrain y dos NavMeshData propios bajo ArtAutonomy01; se conservaron origen, GUID de escena y 528 componentes de gameplay con su configuración serializada.
- Prefab reutilizable WesternFarm28m; materiales/mallas anteriores enlazados sin regeneración.
- 47 ajustes de importación de texturas: anisotropía 8, trilineal y mipmaps, con respaldos .meta. No se subió resolución ni se desactivó compresión.
- Corrección a espacio lineal de dos mapas de oclusión Viking. Normal maps existentes ya estaban tipados correctamente.
- Gradación privada ClearWarm: contraste 10, saturación 4, exposición 0,24; bloom 0,055 y viñeta 0,065, sin desenfoque de movimiento/campo.
- Rango de sombras Medio 40→70 m y Alto 60→90 m. La cámara isométrica existente está a 45 m: el perfil Medio previo excluía suelo próximo al foco.
- Política gráfica conservada: MSAA del preset y antialiasing de postproceso None en Play. El FXAA observado en la escena no era el estado efectivo del juego. No se modificó AlphaGraphicsPolicy.
- Autoría histórica de perfiles y sus pruebas actualizadas al nuevo rango; NO ejecutar AlphaQualityBuilder.Apply ni otros generadores sobre assets guardados.

## Herramientas verificadas
Unity 6000.5.8f1 / URP 17.5.0, Pipeline 1.0.1 en puerto local 7800; una sola instancia.
Tripo Unity Bridge 1.0.14: servidor activo, sin cliente Studio conectado. Se dejó Unity como receptor, sin cambiar a Blender.
Tripo CLI instalado: balance disponible 0 / congelado 0. No implica que se haya comprobado el saldo de la sesión web de Studio.
Edge está abierto, pero no hay automatización gráfica nativa ni puerto CDP disponible; no se inspeccionaron cookies, contraseñas o perfiles.
Blender 5.3 está abierto con trabajo sin guardar. Su ejecutable de Microsoft Store negó lanzamiento directo; no se cerró, modificó ni se afirma haber modelado con Blender.
Unity Agent Plugin no identificado entre paquetes registrados; Pipeline permite completar el trabajo. No se reinstalaron plugins.
Las capturas del proyecto de bomberos no estaban disponibles en este encargo; no se accedió a otro proyecto para copiar recursos.

## Pruebas reales
- AlphaQualityTests: 3/3 PASS, incluyendo cobertura del foco, diferencias de perfiles y cambio real de opciones sin alterar partida.
- BuildingPlacementTests: 1/1 PASS, vista previa/clic/cancelar/producción/restaurar.
- KingdomEvolutionPlayTests: 1/1 PASS, Capítulo II con derrota/reintento, fortificaciones, roles, economía regional y recarga.
- Comprobación adicional en MAIN: selección/rig/movimiento/guardado-carga de Guerrero, Mago y Monje PASS.
- Recorrido real por pasarela, terraza y retorno, colisión de la casa y exclusión NavMesh PASS en MAIN.
- 528 componentes de gameplay conservaron su configuración serializada durante la integración.
- 10 GUID del nuevo conjunto sin problemas estáticos; 35 referencias externas esperadas y cargadas en Play.
- Cero errores de compilación/consola en el cierre. Los cinco tests dirigidos no son una nueva regresión general de todos los capítulos/clases.
Primer script de inspección tuvo un problema de comillas de terminal; se sustituyó por archivo C#. Un contador UnityStats.batches no existe en esta versión; se sustituyó por consulta opcional. No se modificaron tests para ocultar fallos del juego.
La consulta de renderer se ajustó a FindObjectsByType sin orden obsoleto. No se introdujo GetInstanceID.

## Medición y coste
45 muestras / 45 frames distintos por pasada en la misma sesión del Editor, mismo encuadre 1920×1080.
Antes → después, medianas: CPU 8,362→8,394 ms; GPU 2,693→2,732 ms; draw calls 951→1204; triángulos 1140282→1488813.
El aumento de envíos/triángulos acompaña la cobertura real de sombras. No demuestra optimización ni garantiza FPS Windows.
Memoria de las 50 texturas seleccionadas: 227716760 bytes, sin incremento. No es toda la VRAM de un player.
Batches: contador no disponible. 33 grupos LOD activos; 85/96 materiales activos permiten instancing. Estos flags no demuestran batching efectivo.
Occlusion Culling habilitado en cámara; no se afirma que se haya horneado ni validado un nuevo bake.
Pipeline efectivo Medio, renderScale 1, MSAA 2, sombras 70 m; ningún material activo incompatible detectado.
No se generó un nuevo build ni perfilado Windows, para conservar el alcance local y los ejecutables previos.

## Entrega y siguientes límites
Galería auténtica: GALERIA_ART_AUTONOMY_01.html; evidencia y pruebas en Logs/ArtAutonomy.
Scripts reutilizables: Tools/ArtAutonomy. Copy/Apply/Integrate.Run YA ejecutados, no repetir autorías.
Conservados modelos Tripo/animaciones, RPG/RTS, construcción, economía, interfaz y guardado; ningún script Runtime editado.
Archivos existentes modificados: escena principal; 47 .meta de texturas; Medio/Alto.asset; AlphaQualityBuilder.cs y AlphaQualityTests.cs.
Nuevos: escena candidata, Grade/Terrain/Navigation/WesternFarm28m bajo ArtAutonomy01, herramientas/evidencia/documentación.
Respaldos: LocalBackups/ArtAutonomy-*, ArtAutonomyMain-*, y manuales 553cfe/cb1950/5b17d9/8f88a3.
Arquitecturas singulares nuevas (molino/castillo) quedan pendientes: no se encontró un prefab listo y Tripo CLI informa saldo cero; Studio no conectado.
No se declara alcanzado el acabado comercial. Revisión artística, teclado/audio físicos, sesiones extensas y rendimiento Windows pendientes.
