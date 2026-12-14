# Visual World Evolution 06
Copia local, Unity 6000.5.8f1 / URP 17.5.0. Sin Git, compras, descargas, paquetes nuevos ni cambios de ProjectSettings.

## Abrir y comparar
- Juego: **Tools > Aethernia > Open Chapter I Gameplay**, después Play y nueva partida o Continuar.
- Escena: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
- Comparación aislada: Assets/01_Scenes/02_SUPPORT/Aethernia_Visual_Comparison_06.unity; usa otro nombre de slot.
- Capturas reales: ProyectoRPGRTS/Logs/VisualWorld06. village-before/after-1080, kingdom-1/2/3-before/after-1080 y ruins-before/after-1080.
- Las comparaciones se capturaron antes de desplegar a la campaña, con encuadre equivalente. Después de desplegar, volver a ejecutar ComparisonTests toma la campaña ya mejorada como “before”; conservar las imágenes R4.
- kingdom-1/2/3 indica **nivel del reino**. El HUD muestra el nivel del héroe, que es independiente.
- Revisión humana: WASD/E, cámara, B para construir en Tierra Prometida, K para administrar; comprobar legibilidad y preferencias artísticas con teclado/ratón físicos.

## Cambios y selección real
Aldea: arquitectura de entramado y casa Tripo existentes conservadas, madera con detalle de textura compartida y color base preservado; barriles, leña, carretilla, sacos, cajón y sotobosque. Se mantienen calles, terreno y NPC.
Tierra Prometida: pradera y alturas originales; vegetación pasable retirada de las parcelas ocupadas al construir/cargar. Accesorios pequeños por nivel, ligados a los registros reales. Las variantes y fortificaciones anteriores siguen siendo las representaciones principales.
Ruinas: helechos, hierba y piedras periféricas fuera del NavMesh. Vegetación discreta a escala real, visible en foliage-normal.png; no se sustituyen los muros, columnas, lajas ni el suelo físico corregido.
Iluminación cálida de escena, sombras suaves y ambiente equilibrado; sin modificar pipeline, renderers o ajustes globales. Fuego, humo y luces previos conservados. No se añadió viento/agua nuevo ni SSAO global.
La mejora es incremental. **No constituye todavía el acabado comercial de la referencia**; faltan viviendas compactas y árboles compatibles de mayor calidad.

## Biblioteca y fuentes
Assets/Art/Environments/Aethernia/VisualWorld06 contiene Library.asset, 18 prefabs, materiales compartidos y datos visuales. Los modelos fuente permanecen en Assets/ThirdParty/VisualWorld06; archivos originales y caché intactos.
Los prefabs adaptados son visuales, sin física o scripts del proveedor. Para construir, usar los prefabs y el sistema autoritativo existentes; no sustituirlos por estos accesorios.
Dimensiones y triángulos medidos por prefab: INVENTARIO_VISUAL_WORLD_06.csv (x ancho, y altura, z fondo; suma de todos los LOD, no triángulos visibles por fotograma).
33 de 43 prefabs inspeccionados tienen geometría; diez árboles/arbustos Tree Creator antiguos de Nature no tienen malla utilizable en esta importación. Una antorcha de proveedor tiene un script ausente y no se desplegó.
Las casas Viking miden aproximadamente 10–13 m de ancho y no caben en parcelas de colisión de 3,1 m: no se encogieron ni se alteraron reglas. La vivienda Pagan queda como alternativa de biblioteca, sin sustituir el entramado principal.
Tripo CASA 1/A01 y piezas ya segmentadas se conservan; no se superpuso la aldea completa ni se modificaron originales privados.
La demo de la referencia principal en caché no aporta viviendas independientes utilizables: contiene escenas/lightmaps e hiedra con dependencias externas. No se importó como arquitectura completa.
- [Referencia principal y dependencia del paquete de entorno](https://assetstore.unity.com/packages/3d/environments/fantasy/medieval-fantasy-town-village-environment-demo-scenes-280621).
- [Viking Village, edición URP para Unity 6](https://assetstore.unity.com/packages/3d/environments/viking-village-3d-sample-project-29140).
- [Pagan Village Demo](https://assetstore.unity.com/packages/3d/environments/fantasy/stylized-fantasy-pagan-village-demo-302012).
- [Nature Starter Kit 2](https://assetstore.unity.com/packages/3d/environments/nature-starter-kit-2-52977), cuyo contenido local se evaluó sin asumir compatibilidad actual.
Modelos que faltan, con diez campos solicitados: RECURSOS_FALTANTES_VISUAL_06.csv. No se generaron modelos nuevos.

## Correcciones descartadas
R1 cambió el aspecto del suelo y ocultó los caminos: revertido.
R2 aclaraba la madera y afectaba al follaje: revertido.
R3 también cambiaba Oak Bark, base de los tejados: excluido en R4.
El césped Nature oscurecía demasiado el reino: revertido a sus capas y pesos originales.
La comprobación cercana confirmó que los helechos sí se renderizan; no se cambiaron LOD, capas o shaders por una hipótesis.
Estas iteraciones tuvieron pruebas técnicas aprobadas, pero se rechazaron visualmente; compilar no se usó como aceptación artística.

## Protección y herramientas
Respaldos con .meta en LocalBackups, incluidos 20261123T163513Z-manual-b645ff y 20261123T182002Z-manual-1d8a89.
Verify-VisualWorld06.py comprueba 52 registros históricos intactos y una modificación de escena autorizada, 102 registros HD2D intactos y colisiones idénticas.
VisualWorld06Context/Library presentan arte sin cambiar economía, misiones, guardado o navegación. BuildingLevelMarker incorpora una llamada opcional al contexto visual.
Autorías VisualWorld06Author ya ejecutadas; **no repetir DeployAccepted, BuildLibrary o CreateComparison sobre los recursos guardados**.
Pruebas dirigidas: Invoke-Production2.ps1 -Method Tests -Graphics -TestFilter 'Aethernia.Tests.Editor.VisualWorld06ProductionTests;Aethernia.Tests.Editor.BuildingPlacementTests;Aethernia.Tests.Editor.KingdomEvolutionPlayTests'.
Resultados y limitaciones finales: ESTADO_VISUAL_WORLD_06.md. FPS interactivos, audición y aprobación artística permanecen pendientes.
