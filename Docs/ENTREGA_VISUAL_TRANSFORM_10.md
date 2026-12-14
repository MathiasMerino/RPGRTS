# Transformación visual 1.0 — sector de revisión
2026-11-25 · Unity 6000.5.8f1 / URP 17.5.0 · local, sin Git, descargas ni créditos Tripo.

## Abrir
Tools > Aethernia > Open Visual Transformation 10, después Play.
Escena: Assets/01_Scenes/02_SUPPORT/Aethernia_Visual_Transformation_10.unity.
El acceso de Editor inicia un Guerrero y una ranura separada en Logs/VisualTransform10/Interactive-preview.json.
WASD, Shift, cámara y paneles son los existentes. El acceso solo actúa en esta escena y no se incluye en builds.
La campaña sigue en Aethernia_Chapter01_Gameplay; Windows Kingdom 08 no incorpora automáticamente este ensayo.

## Sector
Intervención de 28 × 28 m, x -30..-2 / z -19..9, junto a CASA 1.
La escena de validación copia la campaña para conservar sus sistemas; el trabajo ambiental está limitado a ese sector.
Terreno y capas propios: terraza de aproximadamente 0,9 m, rampa, talud y drenaje; resto de alturas conservadas fuera del rectángulo.
Dos bancales con 56 plantas 3D, muro modular, pasarela, agua somera, cercas/accesorios y masas de vegetación.
Casa original despejada de oclusión por copas; iluminación cálida y niebla lineal ajustadas solo en esta copia.
Diez robles volumétricos existentes y dos árboles de otra especie; alturas objetivo 5,4–6,8 m. Troncos con colisión simple.
Los árboles de la primera pasada y parte de los originales se desactivan solamente en la copia, sin borrar assets.
La puerta pintada de CASA 1 sigue siendo decorativa; no se modelaron interiores ni se reparó su proporción original.

## Recursos
Reutilizados: CASA 1 presente en la campaña, Roble de ribera de VillaTripo, tree03/bush01 de VisualIntegration07, barril/leñera/carretilla/cerca y sotobosque de VisualWorld06, mapas y sistemas existentes.
Nuevos modelos originales generados con Python, no Blender ni Tripo:
- RetainingWall_2m: mampostería biselada y coronación, aproximadamente 2 × 0,94 × 0,50 m.
- TimberFootbridge_3m: tablero curvado y barandillas, aproximadamente 1,4 × 0,87 × 3,15 m.
- PathBorder_1m: borde modular preparado; no se declara desplegado.
- LeafCrop_45cm: hojas tridimensionales; se combinan 56 instancias por dos materiales después de medir el coste.
- RaisedCropBed_4x3m: bancal con surcos y relieve.
Son 3.352 triángulos en los cinco modelos originales, comprobados contra caras degeneradas e índices inválidos.
Recursos Unity: Assets/Art/Environments/Aethernia/PictorialSlice10, con cinco prefabs, once materiales, terreno/capas y navegación propios; mallas combinadas y canal adicionales.
El inventario exacto y los SHA están en Logs/VisualTransform10/summary.json y Tools/VisualTransform10/Staging/geometry-audit.json.

## Verificación real
Compilación del nuevo acceso Editor completada sin errores; autorías C# también compilaron sin diagnósticos.
Baseline: movimiento y captura reales. La primera espera fija de 500 ms falló; se corrigió esperando diez frames hasta 15 s.
El primer contador geométrico emitió 135 errores al consultar mallas no legibles; ese conteo se descarta. Se corrigió usando GetIndexCount, sin cambiar importadores originales.
Primera versión después: recorrido sobre puente y terraza aprobado, pero rechazada visualmente por oclusión y exceso de llamadas.
Refinamiento: 56 objetos de cultivo combinados en dos grupos de material, copas revisadas y navegación privada reconstruida.
Después final: recorrido real puente/terraza/retorno y captura 1920×1080 aprobados, frames avanzando y ranuras QA propias.
Validación adicional PASS: acceso Play automático, relieve >55 cm, colisión de la casa/exclusión NavMesh, materiales URP, tres clases Tripo con movimiento real y guardado/carga sin duplicar recursos. functional-final.txt y final-checks.txt; no una regresión completa RPG/RTS.
No se repitió la campaña RPG/RTS completa ni se probó teclado físico/audición en esta fase. La escena fuente permanece idéntica por SHA-256.

## Medición
30 muestras / 30 frames distintos por pasada, del Editor con auto-tick; no benchmark de FPS Windows.
Medianas antes → después: CPU 32,224 → 26,399 ms; GPU 3,173 → 2,905 ms; llamadas 755 → 954; triángulos renderizados 1.046.906 → 1.139.976.
Primera versión descartada: 1.195 llamadas y GPU 3,94 ms; la combinación y revisión reducen llamadas respecto a esa versión.
El Editor se reinició entre las pasadas. Hay cachés, escenas de Editor y actividad de herramientas: las cifras no prueban aceleración causal ni garantizan 60 FPS.
Sin nuevo build Windows: perfilado interactivo Windows, sesiones RTS extensas y optimización adicional quedan pendientes.

## Entrega y límites
Comparativa auténtica: GALERIA_VISUAL_TRANSFORM_10.html, imágenes en Logs/VisualTransform10.
Scripts reproducibles de autoría/validación/reporte en Tools/VisualTransform10; Author.CreateBaseline/Apply y Refine.Apply YA ejecutados: NO repetir.
Único script nuevo bajo Assets: Editor/Environment/VisualTransformation10Menu.cs; ningún script Runtime del gameplay modificado.
Respaldos puntuales con .meta en LocalBackups, incluidos 60785e/24ab22/d62187/bbd51a.
No se eliminan originales, no se sustituye la campaña ni se modifica su Build Profile.
Candidata para revisión artística humana: todavía no equivale al acabado comercial de la ilustración. No extender al resto del mundo sin esa revisión.

Verificación estática final: 45 GUID / cinco ModelImporter, cero problemas en el alcance nuevo. Ocho referencias externas esperadas, verificadas también durante Play. Historial: 52 escenas y 102 registros HD2D intactos; hash exacto de la campaña conservado. Errores del ensayo de contador y búsqueda de terreno por nombre se archivaron y corrigieron; el último utiliza ruta estable del asset. Cero errores de compilación; las comprobaciones funcionales finales pasan; las entradas históricas no se borraron.
Skills consultadas: unity-cli/SKILL.md, unity-pipeline/SKILL.md, unity-cli/references/common-workflows.md, playmode-verification-loop.md e integration-advanced.md; unity-validator local. El Editor tuvo bloqueos/reinicio durante la sesión, comunicados; nunca se ejecutaron dos instancias sobre el proyecto. Overrides de segundo plano y auto-tick restaurados al terminar.

Consola al cierre: la caché Pipeline registra dos UnityConnectWebRequestException de intercambio de token/red de UnityCloud (final-console.json); la consulta nativa reporta compilationFailed=false y consoleErrors=0. Se distinguen de compilación y gameplay; no se modificaron cuenta, credenciales o red ni se borró la consola.
