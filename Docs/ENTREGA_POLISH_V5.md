# Polish V5 — ronda aplicada y límites
2026-11-28 · Desktop local · sin Git, paquetes ni generación Tripo.
Escena: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
Abrir con Tools > Aethernia > Open Chapter I Gameplay y pulsar Play.

- UI: minimapa 244×206 con retícula y marcadores mayores; ficha de 852 px en dos columnas. Se retiraron imágenes provisionales de la ficha y retratos HUD sin arte racial específico.
- Elfo Monje: cabeza con tinte cálido moderado; texturas PBR, orejas, malla, rig y perfil V4 conservados.
- Guerrero humano/elfo/enano/orco: espada y escudo originales Blender, visibles al entrar en RPG/RTS. Agarres de dedos calibrados sin alterar raíz, cadera o pies. Escudo visual, sin nueva defensa.
- Equipamiento: IDs visuales sin alias ya no se pierden; una vista puede responder a dos IDs sin que el último binding la apague.
- Aldea: cinco sacos angulares parcialmente hundidos sustituidos por sacos de tela con albedo y normal originales. Carreta de misión y decorativa usan un modelo coherente; visuales centrados y contenidos en los sólidos existentes. Carving y funciones de misión preservados.
- Cuatro discos opacos de selección de escena pasan a aros finos. Select sigue ocultando/mostrando el mismo objeto.
- Geometría agrupada por material: espada 6→2 renderers/2398 tri; escudo 27→3/3300 tri; carreta 53→2/7308 tri. Conteos de triángulos iguales y diferencia de límites inferior a 1 mm. No es una medición de FPS.
- Se conservaron los tres humanos, las nueve variantes raciales, los originales de Tripo y las escenas anteriores.

## Verificación real
24 checks UI; 85 candidatos/combate/guardar; 69 menús y clics; 28 integración publicada; 19 colisiones/alineación/selección.
Son aserciones dirigidas de Play, algunas con fixtures privados; no 225 pruebas unitarias ni una regresión completa.
Resoluciones: 1280×720,1366×768,1920×1080.
NUnit Chapter01Tests.WarriorCompletesFiveMissions:1/1 PASS en131,08s.
Recorrido real: conversaciones/carreta/RPG, territorio aditivo, construcción y entrega productiva, reclutamiento pagado, defensa RTS, molino, cierre del capítulo, guardado/carga y acceso a ruinas.
Capturas Unity reales y resultados JSON: ProyectoRPGRTS/Logs/PolishV5. Las capturas finales esperan a que la cámara termine su interpolación.
La revisión humana de arte y el recorrido completo de Mago/Monje siguen pendientes.

## Trabajo que NO se publicó
El bastón modular conserva el cristal PBR original y añade un asta hecha en Blender.
Las cuatro variantes nuevas de Mago fallaron la revisión de la capa: costuras, recortes o restos del bastón fusionado.
Quedan en Assets/LocalOnly/Tripo/PolishV5/MageNeedsCleanup, QA_REJECTED/STAGING_ONLY; ningún Mago jugable apunta a ellas.
Las aproximaciones geométricas automáticas no sustituyen una separación limpia con cierre y UV en Blender.
La ronda no completa todavía toda la mejora de escenarios, personajes y animaciones solicitada.
No se añadieron misiones ni historia; se comprobó la continuidad de las existentes.

## Archivos y protección
Runtime: RegionalMiniMap,ProgressionPanelView,UxExperienceView,MedievalHudView,CharacterVisualModel,ItemCatalog,HumanoidEquipmentGrip.
Catálogo ClassVisualsClean.asset; escena MAIN y recursos nuevos LocalOnly/Tripo/PolishV5.
Fuentes Blender: LocalProduction/PolishV5. Herramientas de QA y autoría: Tools/PolishV5.
Respaldos puntuales con .meta en LocalBackups; originales/GUID conservados. Slots QA aislados.
Coste Tripo de esta ronda:0 llamadas,0 créditos; no se consultó ni presupuso un saldo.

Cierre:12 prefabs Humanoid válidos,0 scripts perdidos; cinco renderers de equipo por Guerrero, sin escudo heredado duplicado. Compilación completada sin errores; Console de la última comprobación vacía. Unity quedó en Edit Mode, escena MAIN limpia.

Fallos de autoría y experimentos se conservaron en Logs/PolishV5 y Tools/PolishV5/Experiments. El control de límites de carretas se corrigió para medir vértices reales en el espacio del collider; los AABB de renderers agrupados incluyen esquinas vacías. La alineación final se validó contra el BoxCollider orientado.
