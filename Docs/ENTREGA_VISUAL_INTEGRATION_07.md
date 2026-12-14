# Integración visual y evolución del reino 07
2026-11-24 · copia local, sin Git. Evaluación artística humana pendiente.

Abrir **Tools > Aethernia > Open Chapter I Gameplay** y pulsar Play.
Principal: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
Comparación aislada: Assets/01_Scenes/02_SUPPORT/Aethernia_Visual_Integration_07.unity.
Galería auténtica: [GALERIA_VISUAL_INTEGRATION_07.html](GALERIA_VISUAL_INTEGRATION_07.html).
El ejecutable Windows Test 01 anterior no se reconstruye automáticamente; esta entrega se valida en Unity.

## Resultado y causa
- El suelo visible es Terrain Refinement 02, con mapas Earth de 512 px. El antiguo suelo horneado de WorldRebuild está desactivado y no explica el resultado visible.
- Se clonan el Terrain y sus capas de tierra: mapas Viking mudslide/wetmud de 2048 px, normales y repetición de 1,6–2,7 m. Se mantienen las rutas, hierba, piedra, alturas, huecos y colisión; mezcla variable dentro de la máscara previa, sin nuevas rutas.
- La primera copia perdió la pintura al crearse el asset Terrain y fue rechazada visualmente, aunque su recorrido funcional pasó. Se corrigió asignando los pesos después de crear el asset; se conserva la evidencia R1 rechazada.
- BuildingLevelMarker solo miraba BuildingRecord.Level para mostrar arquitectura mejorada. Ahora el Centro usa max(nivel individual, nivel del reino) para presentación, sin comprar mejoras ni alterar el registro.
- Centro 2: sede de dos plantas compuesta con VillageInn_55x6m, módulos ArtEnv01 y materiales existentes. Centro 3: empalizadas laterales/frontales y equipo defensivo; entrada visible conservada. No genera una ciudad prefijada.
- Vivienda y Cuartel se transforman solo después de comprar su mejora individual. Variantes propias reutilizan StoneCottage, con piedra, madera y pizarra; originales intactos.
- Se recuperan mallas precalculadas de tree01/tree03/bush01 de Nature. La auditoría anterior solo examinó MeshFilter: había geometría embebida sin enlazar. No se regenera Tree Creator.
- Dos árboles de 1620/948 triángulos, 44 instancias en anclajes existentes, alturas próximas a las anteriores; se descartan ubicaciones cuya copa interseca los techos detectados. Bush01 (632 triángulos) queda preparado, no se declara desplegado.
- Barriles/leñera/carretilla se sacan de paredes; tres accesorios sobre suelo transitable reciben caja de colisión y obstáculo de navegación. No se modifica la colisión de edificios ni de árboles.
- Accesorios estilizados de la capa VWE06 se ocultan cuando hay alternativa coherente; algunos sacos/cajas pertenecen a geometría combinada anterior y quedan pendientes.

## Qué está realmente disponible
Inventario reproducible: [CSV de importación](INVENTARIO_VISUAL_INTEGRATION_07.csv).
Prueba de origen y uso: [CSV de Play](USO_REAL_VISUAL_07.csv), con prefab, malla, materiales, jerarquía, instancias, frustum y contribución medida de píxeles.
La contribución incluye superficies y sombras a 640×360; no equivale a medir toda la visibilidad del mundo ni FPS.
- Medieval Fantasy Town Village Environment **Demo Scenes**: caché verificada, no arquitectura comercial importada. Hiedras demo con dependencias ausentes: no se fuerzan ni se cargan demos completas.
- Viking: selección nativa importada; materiales/prefabs adaptados URP, cuatro mapas de suelo adicionales con GUID originales. Casas completas demasiado grandes y poco modulares para parcelas de 3,1 m.
- Pagan: selección disponible, se limita a piezas compatibles. No se sustituye arquitectura de piedra por casas de paja de otra escala.
- Nature: diez prefabs importados contienen mallas precalculadas, aunque no modelos FBX separados. Dos árboles recuperados en uso; arbusto preparado.
- Tripo: personajes, CASA 1, aldea4k y aldea partes ya existentes conservados; no se regeneran ni se importan indiscriminadamente otros originales privados.
- Biblioteca 06: 18 prefabs preparados no significan 18 visibles. Tres casas grandes no se instanciaron; otras piezas estaban fuera de cámara, ocultas por paredes o demasiado pequeñas. El CSV distingue estos casos.
La nueva biblioteca comparte materiales y prefabs anteriores y añade tres alternativas Nature; originales, cachés y escenas históricas conservados.

## Validación
- Comparación R2 + medición: 2/2, XML comparison-r2-pass.xml.
- Regresión principal: **9/9**, XML production-regression-9-pass.xml: BuildingPlacementTests, KingdomEvolutionPlayTests, KingdomEvolutionTests y pruebas propias de producción/preservación. Construcción con cursor, recursos, cancelación, trabajadores, reclutamiento, derrota/reintento/defensa RTS, compañeros/RPG, viajes y carga.
- Refinamiento final de accesorios: **3/3**, XML final-props-3-pass.xml. Incluye movimiento real cerca de ellos, carga de reino 2 con Centro individual 1, promoción a reino 3, casa/cuartel individuales y restauración.
- 241 registros físicos originales conservados; tres nuevos colliders declarados. Pesos de camino antes 22504,98 / después 22505,59, diferencia máxima de cuantización 0,003922; alturas/huecos exactos y hierba/piedra conservadas.
- Protección: 52 registros históricos de escena/meta y 102 HD2D intactos; solo Chapter I autorizada modificada, 25 archivos de arte propios y 29 GUID sin duplicados ni .meta ausentes. Comparación nueva fuera de las escenas históricas.
- Compilación real completada en las ejecuciones del Editor y pruebas. Un fallo de instrumentación de autoría por usar ?? con un componente Unity destruido se corrigió con su comprobación de null; log fallido prop-refinement-r1-failed.log conservado, no se atribuye al gameplay previo.
- Medición R2 en la misma cámara 1080p, 30 muestras/38 renders por variante: mediana **13,67 → 14,06 ms**, p95 17,69 → 18,44 ms, memoria Unity 1098 → 1129 MB. Editor con GPU readback/caché, no FPS interactivos ni mejora de rendimiento demostrada; no equivale al ejecutable Windows.
- Uso visible medido desde cámara de aldea a 640×360: barriles 10→290 píxeles, leñera 0→201, carretilla 72→147, control de ruido 0. Árboles recuperados: dos especies/44 instancias; no todas están en ese encuadre. CSV conserva origen y mapas de textura.
- Evidencia: diez capturas finales y diez baseline de la cámara del juego, más comparación aislada; la galería selecciona las parejas relevantes. Zoom de vivienda y cuartel final idéntico 4,7 m entre niveles para evitar recortar sus tejados. Reino 1/2/3 usa 5,2 m. La revisión es técnica mediante capturas, no aceptación humana. Repetición final con encuadres ampliados 1/1: final-framing-1-pass.xml; capturas de vivienda/cuartel revisadas.
Baseline: 1/1, con diez capturas reales; primer intento falló por buscar «house» y coincidir con «warehouse», corregido en instrumentación.
Comparación R1: 1/1 funcional, rechazada visualmente por suelo sin pintura. No se presenta como aceptación artística.
Fixture de reino: se habilitan prerrequisitos de capítulos para concentrar la prueba; las promociones, costes, seis construcciones, producción y mejoras utilizan operaciones reales. No equivale a completar toda la campaña con entrada humana.
Sin nueva regresión global ni pruebas humanas de teclado, audición o sesiones largas. Shift conserva la órbita existente; no había sprint implementado.

## Recursos que faltan para el acabado de referencia
Conservar estos pendientes, sin sustituir por geometría peor ni generar modelos automáticamente:
1. Centro municipal 3×3 m / 2 plantas, puerta ≥0,9×2,1 m, tejado separado; módulos defensivos compatibles con 3,1 m de parcela.
2. Vivienda y cuartel 3×3 m, variantes nivel 1/2, mismo pivote y puerta, cubierta independiente.
3. Sacos de lino creíbles 0,4×0,6 m, cajas 0,8 m, carretilla 0,7×1,5 m, sin geometría incrustada en otros edificios.
4. Roble templado de 6–8 m con tronco y copa coherentes, atlas con mipmaps, 2 LOD opcionales y colisión de tronco independiente.
5. Kit de ruinas de piedra y arquitectura cultural posterior; no ampliar esta fase a un reemplazo integral.
Las mejoras son observables pero no alcanzan todavía un acabado comercial uniforme. La mezcla de construcciones procedurales anteriores y materiales disponibles requiere revisión artística humana.

Archivos: BuildingLevelMarker.cs, VisualWorld06Context.cs/Library.cs; datos KingdomVisualLibrary; VisualIntegration07Author/Inspection/Evidence y pruebas propias; Chapter I y Comparison07, recursos Art/Environments/Aethernia/VisualIntegration07, cuatro mapas nativos Viking. Estado/checklist/registro e índices locales actualizados.
Respaldos con .meta: manual-f63945, manual-33cae9, manual-a38963, manual-fb5857 (previo al despliegue principal) y manual-44fcba (antes del último ajuste), bajo LocalBackups; nombres completos en manifiestos.
Herramientas específicas: VisualIntegration07Author (autoría ya ejecutada; no repetir), pruebas VisualIntegration07*, Tools/Report-VisualIntegration07.py (regenera índices/galería desde evidencia existente).
