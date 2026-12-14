# Kingdom Management, RPG Progression & Gameplay Depth 08
2026-11-25 · trabajo local, sin Git ni instalaciones.
Escena: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
[Guía](GUIA_KINGDOM_MANAGEMENT_08.md) · [Galería real](GALERIA_KINGDOM_MANAGEMENT_08.html) · [Sistemas](SISTEMAS_KINGDOM_08.md).

## Implementado
- Administración contextual por E y clic: Centro, Vivienda, Granja, Taller, Almacén y Cuartel. K conservado; panel único con subpáginas, sin administradores duplicados.
- Costes, producción, trabajadores, plazas, cola, capacidad y requisitos del estado existente. Ascenso de reino y mejora individual muestran costes distintos.
- Recuperación económica: tres trabajos opcionales de recoger/entregar; pagos únicos y progreso guardado. Financian Centro + Granja + Almacén partiendo de cero en la prueba de transacciones.
- Ventas sostenibles: 8 madera → 6 oro; 6 alimento → 4 oro, intervalo guardado de 15 s y reserva militar protegida. Consumen producción real, sin oro gratuito ilimitado.
- Mantenimiento gradual y recuperable; entrenamiento normal/50 %/pausado según escasez, sin muerte automática.
- Mejorar vivienda amplía civiles dentro del límite. Habitantes ociosos pasean con NavMesh; trabajadores y entregas existentes conservados.
- Catálogo original: tres unidades comunes + dos culturales habilitadas, límite de ocho soldados. Tres perfiles culturales preparados habilitados en copias: ocho perfiles totales, modelos reutilizados.
- Unidades culturales integradas en cola, requisitos, población, pago e identidad; no incorporación instantánea por una ruta paralela.
- Carrera ×1,45 con motor/colisiones existentes; Shift + botón central conserva órbita. Movimiento táctico, clases, seis habilidades, IA, animaciones, equipo y órdenes conservados.
- Notificación de nivel del héroe/compañeros, XP/mejoras/puntos, fundido y sonido Quest existente; no repetición al cargar. C respeta rangos y umbrales extendidos.
- Encargos conectados al registro; campañas I/II/III, defensa, expediciones y conquista reutilizadas. Sin historia nueva ni generador general de escoltas/rescates.

## Pruebas reales
| Pasada | Resultado | Alcance |
|---|---|---|
| Preparación | PASS | Compilación; ocho perfiles y seis copias de reglas, originales conservados. |
| R1 | 5/6 | Transacciones pasan; E falla por buscar collider en raíz en vez de hijos. |
| R2 | Compilación fallida, corregida | Colisión de nombre local home en paseo de habitantes; log conservado. |
| R3 | 1/1 | Recorrido por API: edificios, entrega física, encargo, recluta, guardado/carga. |
| R4 | 13/14 | Construcción, reino, defensa, compañeros/RPG, compatibilidad y reglas pasan; E sintética no llega al Game View en lote. |
| R5 | 7/8 | Reglas, selección/carrera de tres clases y WGE final pasan; fallo de inyección E conservado. |
| R6 final | 1/1 | Inyección fiable reutilizada de BuildingPlacementTests: E sintética, clic en edificio/tejado, seis contextos, producción, encargo, cola y carga sin repetir nivel. Capturas 1366/1080. |
| R7 captura | 0/1 | Referencia local del fixture tras recarga de dominio; corregida separando iterador posterior a EnterPlayMode. Evidencia conservada. |
| R8 selección/cultura | 1/1 | Tres clases, carrera y panel cultural visibles en la base a 1366×768. Fixture separado de la recarga de dominio; captura revisada. |

XML/logs en Logs/KingdomManagement08. No sumar pasadas como una general única ni declarar una nueva general 57/57.
Incidencia histórica de balance del Monje conservada; combate no modificado para ocultarla.
El fixture habilita prerrequisitos del Capítulo I; no equivale a completar cada misión con cada clase.
Entrada sintética/API y capturas reales: no teclado físico, audición ni aprobación artística humana.
Protección: 52 registros históricos +102 HD2D intactos, solo escena principal autorizada modificada; arte Visual 07 conservado.

## Archivos y herramientas
Runtime: KingdomPanel/Management08, KingdomManagementOperations/World, KingdomOperations/Residents/State/Foundation; construcción, control, progresión, guardado y enlaces culturales existentes.
Datos: Assets/Art/Environments/Aethernia/KingdomManagement08; configuraciones acotadas a la principal.
KingdomManagement08Pipeline.Prepare ya ejecutado, no repetir. Build usa carpeta nueva y rechaza sobrescribir.
Report-KingdomManagement08.py crea galería/índice; Invoke-Kingdom08Windows.ps1 ejecuta QA opt-in con slot propio.

## Pendiente humano
Ritmo económico/mantenimiento, dificultad de clases, legibilidad, sonido y sesiones largas; cifras provisionales.
Sin modelos/campañas/animaciones nuevas, economía independiente ni contenido masivo de escolta/rescate.
Los ocho perfiles conservan requisitos culturales; no todos se desbloquean con un cuartel común.

## Windows verificado
Build final: Builds/Aethernia_Kingdom_08_R4/CronicasDeAethernia.exe. Succeeded, cero errores/dos avisos anteriores de AudioDirector, 782123459 bytes; SHA de ejecutable/runtime/config en build-r4-files.json. Perfil Windows y dos escenas conservados; Windows Test 01 y R1/R2/R3 intactos.
- R1/R2: menú y tres rigs pasan, WASD sintético falla sin foco. R3: WASD/I/C/J/M/ESC pasan, falla la exigencia de render continuo oculto. Fallos conservados.
- R4 primer arranque: sin resultado ni resumen de proceso, log durante ReloadAssembly; interrupción de causa no confirmada. No contado como PASS.
- R4 partida nueva: PASS, salida 0, 153,22 s. Tres clases/rigs; recorrido Guerrero por Capítulo I, E/atajos, construcción con cursor, pago/reclutamiento/producción, RPG, victoria RTS, ruinas, guardar y Continuar.
- R4 proceso separado: PASS, salida 0, 10,76 s. Continuar desde copia QA: identidad, recursos/XP, reino, inventario, edificios/mejoras, tropas, compañeros/equipo, misiones y región exactos.
Helper opt-in de QA restaura IgnoreFocus, modo manual y editorInputBehaviorInPlayMode tras cada tecla. El código instalado de InputSystem 1.20 consulta este último valor también en el player; no se cambiaron controles normales ni configuración global. R3 verifica entrada recibida, sin demostrar que el foco fuera la única causa previa.
Rendimiento R4 NOT_MEASURED: cero fotogramas continuos de cámara en ventana oculta; capturas offscreen no equivalen a FPS jugables. Memoria observada 868,6/821,5 MB, sin perfilado de sesión humana larga.
Evidencias: Logs/KingdomManagement08/Player-20261125-155851-f2c6bc y Player-20261125-160201-67b0af; ambos sin errores runtime registrados, seis PNG de ruta y uno de Continuar. player-index.json incluye fallos e interrupciones. Ranuras propias, sin tocar partidas personales. Teclado físico, audición, balance, arte humano y sesiones largas pendientes.
