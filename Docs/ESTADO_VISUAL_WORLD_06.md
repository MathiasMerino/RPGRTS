# Estado real — Visual World Evolution 06
2026-11-23. Integración técnica aplicada a la campaña; acabado artístico comercial todavía parcial. Guía: GUIA_VISUAL_WORLD_06.md.

| Bloque | Resultado comprobado |
|---|---|
| A | Cuatro archivos .unitypackage inspeccionados desde caché; 43 prefabs en Unity, 33 con geometría. URP real Medio/17.5.0. Selección de arte sin código, demos ni ajustes externos. |
| B | Comparación separada 1080p. R1/R2/R3 descartadas visualmente; R4 1/1, madera con color original, cubiertas/follaje/caminos preservados. |
| C | Decoración y luz de escena aplicadas a Chapter I; casas actuales y Tripo conservadas. Distribución y colisiones idénticas. |
| D | Vegetación, retirada por parcela y accesorios por nivel real. No aldea prefijada ni cambios de economía, reglas o posiciones. Suelo Nature rechazado; capas originales conservadas. |
| E | Helechos/hierba de escala real y piedras periféricas. Mejora discreta, comprobada además en captura cercana. Contacto con suelo y navegación conservados. |
| F | Regresión final de producción 3/3, metadatos y protección PASS. Evaluación artística humana y FPS interactivos pendientes. |

Pruebas reales, no equivalentes a una regresión global:
- Comparación R4: 1/1 con render, movimiento y shaders; XML comparison-r4-results.xml.
- Territorio: dos tandas 1/1, capturas de niveles 1/2/3, producción física, costes/mejoras, parcelas, carga y viajes. Primera XML en territory-r1-results.xml; el XML compartido de la segunda tanda fue reemplazado por la prueba siguiente. La regresión final vuelve a cubrir construcción/niveles/guardado sobre la campaña definitiva.
- Diagnóstico cercano de vegetación: 1/1. Capturas normales y LOD0 muestran los helechos; no justifican cambiar LOD/capas ni regenerarlos.
- **Campaña final: 3/3**, XML production-regression-results.xml y log archivados: BuildingPlacementTests, KingdomEvolutionPlayTests y VisualWorld06ProductionTests.
- Construcción: cursor, vista previa, rechazo, cancelación sin coste, Granja/Cuartel, misión, selección y restauración.
- Reino: trabajadores/entregas, reclutamiento y movimiento RTS, derrota/reintento/defensa, fortificación, compañeros, combate grupal RPG, regiones y guardado.
- Tres clases Tripo con rig usable; materiales/shaders de los 18 prefabs; Shift + botón central orbitando con entrada sintética.
- Compilación final correcta. Dos errores transitorios del código de autoría/instrumentación fueron corregidos antes de la validación final; UnityStats.batches no existe en esta versión y se omitió ese contador. No atribuir esos errores al gameplay previo.
- No se probaron todas las misiones de los tres capítulos con las tres clases en esta fase. Se preserva la evidencia histórica de WGE03, sin sumar sus resultados como una nueva general.

Mediciones de la misma cámara R4, 1920×1080, 40 muestras con 48 renders URP por variante y GPU readback:
| Variante | Mediana | p95 | Memoria Unity asignada |
|---|---:|---:|---:|
| Antes | 13,90 ms | 20,46 ms | 1001 MB |
| R4 | 15,56 ms | 19,72 ms | 1090 MB |

Son tiempos offscreen del Editor con sincronización y caché; no FPS jugables. La integración añade aproximadamente 89 MB en esta pareja, sin evidencia de mejora de rendimiento.
Confirmación independiente de producción tras cargar tres clases: mediana 15,10 ms, p95 19,30 ms, 1112 MB; contadores globales Editor 884 draw calls, 64 SetPass, 1.254.385 triángulos (incluyen pases). No comparar directamente su memoria con la pareja R4.
Carga aditiva del territorio en la segunda pareja: 0,157 s antes / 0,139 s después, Editor caliente; no tiempo de arranque del juego ni demostración de una mejora estable.
Draw calls elevados merecen perfil interactivo antes de decidir batching u otras optimizaciones. No se aplicaron optimizaciones complejas o efectos globales.

Protección: 52 registros históricos de escena/meta intactos y una escena autorizada modificada, 102 registros HD2D intactos; snapshot físico idéntico. Estática: 774 entradas / 387 GUID, cero problemas; 14 referencias externas al alcance no significan recursos ausentes.
Respaldos recuperables con .meta en LocalBackups; principal inmediatamente anterior al despliegue: 20261123T182002Z-manual-1d8a89.
Sin Git, regeneración Tripo, cambios de ProjectSettings, descargas o build Windows.

Pendiente: acabado de arquitectura comercial, árboles modernos, mayor detalle de ruinas y revisión humana. Inventario dimensional y lista de modelos con diez campos en los CSV; se conservan alternativas incompatibles fuera de uso, sin presentar la demo principal como un paquete completo.
