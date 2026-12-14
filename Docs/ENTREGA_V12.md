# V12 — Alfa 0.5: El Despertar (candidata técnica para revisión humana)

MAIN conservada: `Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity`.
Abrir con Tools > Aethernia > Open Main Scene. No hace falta abrir una demo nueva.

## Implementado
- Una guía sobre GuidedIntroduction existente: 30 lecciones, progreso separado de la historia, omisión, repaso y preferencias guardadas.
- Ayuda > Guía del aventurero permite configurar modo, sendero, brillo y rapidez del dado.
- Sendero dorado con partículas reutilizadas sobre rutas NavMesh completas, ajustadas al suelo, sin descubrir secretos.
- D20 geométrico de veinte caras numeradas. Orienta el resultado nativo, muestra bonificación/defensa y no vuelve a tirar.
- Casillas, iniciativa, acciones, técnicas, formación, reclutamiento y construcción usan los controladores existentes.
- Producción automática MAIN: construir, asignar trabajadores, disponer de insumos y capacidad. Desaparece Activar/Pausar del flujo normal.
- El aprendizaje del campamento, ascenso y suministros IV no obligan a esperar entregas extra. Los recursos, tiempos, trayectos y mantenimiento siguen siendo reales.
- Cargar un guardado antiguo desde MAIN crea primero una copia exacta en `Backups/BeforeV12`. Los menús de consulta no migran archivos.
- Versiones auxiliares antiguas conservan su compatibilidad manual. Sin cambios de modelos, escenas, Git ni créditos Tripo.

## Evidencia real
- NUnit: 4 tutorial + 7 economía + 6 fundación + 7 evolución, sin fallos.
- Editor: recorrido inicial/casillas/dado; seis misiones del Capítulo I completas, costes reales, tres reclutas, victoria RTS, molino y save/load.
- Editor: partida avanzada III, nueva Granja, inválido/cancelación sin coste, asignación desde UI, entrega física y save/load.
- Recibos y PNG auténticos: `ProyectoRPGRTS/Logs/Tutorial12`.
- Los números de comprobaciones incluyen transiciones y sondeos; no representan igual número de escenarios independientes.
- Los fallos previos se conservan: constructor NavMeshPath, ocultación/tamaño de texto 3D y adaptadores QA de inventario/costes/mantenimiento fueron corregidos y comprobados de nuevo.
- Compilación/ZIP/Windows: consultar los recibos nuevos de la misma carpeta; no presentar un archivo ausente como resultado aprobado.

## Revisión humana pendiente
1. Crear una aventura: caminar, hablar con Mara, abrir Registro/Mapa/Inventario; omitir y repasar desde Ayuda.
2. Comprobar legibilidad a 1920×1080 y 1366×768, sonido del dado y comodidad del sendero; variar brillo/desactivarlo.
3. En combate: Mover, elegir casilla, atacar, observar tirada, usar una técnica y terminar turno.
4. En territorio: B, plano, Esc sin gasto; colocar, E junto al productor y + Trabajador. Continuar explorando mientras trabaja.
5. Reclutar, seleccionar tropas, formar y defender el paso; comprobar salud, costes y guardado/carga.
6. Cargar una partida antigua elegida por ti y comprobar el respaldo BeforeV12. Las pruebas automáticas usan copias aisladas.

No se certifica revisión humana, rendimiento FPS ni un recorrido nuevo completo de los capítulos II–V. Se conserva la incidencia histórica del relevo tras la muerte de Ilan en una copia QA de III; no se ha resucitado ni alterado ese personaje.

## Distribución verificada
- Carpeta: `PARA_COMPARTIR/Aethernia_0.5.0_Windows`; ZIP `Aethernia_Alfa_0.5_El_Despertar_Windows.zip`, 940.265.684 bytes.
- R2: 0 errores y 2 avisos heredados de AudioDirector. Windows 109/142/34; portátil 193 comprobaciones, 24 NUnit dirigidas.
- CRC y SHA de los 184 archivos extraídos, x64 y 18 partidas/selector originales: PASS.
- Los fallos previos no se borraron. R2 distingue el dado del rival y acredita la presentación del golpe letal tras volver a exploración.
- [D20 real a 1366×768](../ProyectoRPGRTS/Logs/Tutorial12/Windows-r2-20261210-211628/Logs/Tutorial12/refined-native-d20-1366.png) · [Cuadrícula](../ProyectoRPGRTS/Logs/Tutorial12/Windows-r2-20261210-211628/Logs/Tutorial12/refined-movement-grid.png).
- [Producción automática](../ProyectoRPGRTS/Logs/Tutorial12/Windows-r2-20261210-211628/Logs/Tutorial12/automatic-production.png) · [Capítulo I terminado](../ProyectoRPGRTS/Logs/Tutorial12/Windows-r2-20261210-211628/Logs/Tutorial12/chapter-completed.png).
- Antes: [guía que tapaba inventario](../ProyectoRPGRTS/Logs/Tutorial12/inventory-lesson.png); después: [inventario actual](../ProyectoRPGRTS/Logs/Tutorial12/Windows-r2-20261210-211628/Logs/Tutorial12/refined-inventory-lesson.png).
- La regresión del portátil comprueba doce combinaciones y la persistencia de un guardado final V; no demuestra un recorrido nuevo completo de II–V.
