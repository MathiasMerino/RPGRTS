# Aethernia 2.1 — entrega local
2026-11-25. Implementación técnica disponible; ampliación Tripo y evaluación humana pendientes.
## Abrir y probar
Unity: **Tools > Aethernia > Open Chapter I Gameplay > Play**.
Escena: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
WASD/E/I/C/J; CONSTRUIR o B al habilitar el territorio; K gestión; M mapa. Ayuda permite repetir el tutorial.
La construcción sigue reservada al territorio y a los requisitos de misiones. No se eliminó esa protección.
## Implementado
- Dos viviendas reutilizadas con escala1/.97, seis decoraciones y dos senderos texturados; prefab ResidentialCourts en Assets/Art/Environments/Aethernia/Aethernia21.
- Colliders de vivienda5.6×6.4×2.5m y NavMesh privado Village21Collision. El acceso de la casa girada sigue una rutaNav completa16.5m.
- Cuatro aldeanos humanos anteriores con tono por instancia, sin materiales duplicados; funciones, nombres y posiciones conservados.
- Skeleton_Warrior existente en el primer RPG. Visual independiente del agente comprobado por malla real y animación que avanza; IA, vida y recompensas conservadas.
- CONSTRUIR/B visible, siete tarjetas con miniaturas reales, cinco categorías, costes y acción. Bordes madera-bronce originales128px compartidos.
- Recursos desde el comienzo y minimapa esquemático sobre el botón del mapa anterior. Sin cámara extra, enemigos ocultos revelados ni viaje nuevo.
- Tutorial de cinco acciones reales, omisión sin coste, repetición desde Ayuda y hechos tutorial21:* compatibles con el guardado actual.
- Recortes de nombres/acción/Omitir corregidos y Ayuda se cierra mediante el controlador existente al repetir.
## Causas y correcciones
RTS buscaba y=0 con radio.35m, pero seis posiciones enemigas estaban sobre terrazaNav a1.45–1.50m.
RtsDeployment proyecta al suelo físico antes del muestreo corto; mantiene cápsula, obstáculos, ruta completa y preflight atómico.
Un cubo real rechaza el inicio sin mover al héroe; al retirarlo, ambos equipos se despliegan sobreNav.
«Terreno no navegable» sigue indicando un destino inválido. RPG: suelo elevado alcanzable, destino fueraNav rechazado y consumo de movimiento comprobados; no se ocultó el aviso.
Las viviendas importadas no tenían colliders: corregidos antes de guardar MAIN. No se desactivó seguridad.
## Archivos y conservación
Modificados: RtsBattleController.cs, DemoSettlementPanel.cs, GameSession.cs, UxExperienceView.cs y RegionalMapView.cs.
Nuevos: RtsDeployment.cs, DemoSettlementPanel.Catalog.cs, GuidedIntroduction.cs, Aethernia21Skin.cs, RegionalMiniMap.cs y VillagerAppearance.cs.
Recursos: un prefab compuesto, dos mallas de sendero, Nav propios, siete miniaturas y una texturaUI; originales referenciados.
754 de756MonoBehaviours anteriores idénticos; solo referenciasNav y visualenemigo cambiaron. Ninguno eliminado; .meta/GUID idénticos.
Tres Tripo humanos, clases/razas/IDs, equipos, guardado, economía, construcción, RPG/RTS y AudioDirector/OGG conservados.
Respaldos con.meta: 402651, b707cd, e77575, 29dccb, 277eac y d17013 bajo LocalBackups/20261126T*.
Git: solo status de lectura autorizado,458entradas previas conservadas; sin commits, ramas, limpieza ni publicaciones.
## Pruebas reales
| Alcance | Resultado |
|---|---|
| MAIN abierta/parada/limpia | Compilación sin errores,0scripts ausentes; final-state.json |
| BuildingPlacementTests | 1/1; repetida1/1 trasUI: cursor/preview, rechazo, costes, cancelación, Granja/Cuartel, misión, producción y cargar |
| TacticalCombatIntegrationTests | 3/3; regresión de sus escenas existentes, fases, tres clases, animaciones/PCM/URP |
| Play en MAIN por Pipeline | RTS libre/bloqueado, agentesNav y llegada real PASS |
| RPG en MAIN | Skeleton real/rig animado, movimiento elevado, presupuesto y destino inválido PASS; tres rigs humanos válidos |
| Tutorial en MAIN | Caminar, hablar, recoger, colocar/gestionar y ordenarRTS PASS; cinco hechos sobreviven guardar/cargar |
| Vivienda nueva | Colisión y recorrido físico alrededor de su huella PASS; materialesURP disponibles |
| UI final | Botones reales Ayuda/Repetir/Omitir; filtros3económicos/2militares/7total y texto sin overflow PASS |
| Recursos nuevos, alcance estático | 50entradas/25GUID sin incidencias;8importadores de textura, importación/render comprobados enUnity |
Son cuatro pruebas NUnit distintas; la repetición no suma una quinta. Comprobaciones adicionales: automatización en Play, no revisión humana.
El tutorial preparó requisitos de capítulo para aislar acciones; no equivale a repetir toda la campaña. Ensayos fallidos conservados en logs.
Fixtures corregidos: faltaban campamento habilitado/arribo, se buscó collider en el padre y visual bajo el agente en lugar del presentador independiente. Ayuda se probó finalmente desde su botón.
No nueva regresión general: histórico56/57 y balanceMonje abiertos. Sin modelos raciales nuevos, buildWindows, escucha humana o sesión larga.
## Capturas y rendimiento
[Galería real](GALERIA_AETHERNIA_21.html): HUD/tutorial, construcción, Ayuda, RPG/esqueleto, patios y A/B; PNG1920×1080/1366×768 en Logs/Aethernia21.
A/B: misma escena/cámara dentro1mm, sector nuevo oculto/visible en Play. No es una reconstrucción ni captura de Tripo.
45muestras por pasada, Editor con mundo pausado: CPU mediana8.4126→8.4246ms; GPU2.6696→2.7382ms.
Llamadas1034→1646; triángulos1440292→1652240. Arte agrega coste; no se afirma optimización ni FPSWindows.
Cámara: diferencia máxima0.00001330m, tamaño ortográficoΔ0.000001; rotación/calidad iguales. GPU usa muestras válidas>0.
Primeras village-before/after: zoom diferente, conservar como proceso, no comparar su rendimiento.
## Bloqueo Tripo / siguiente
Confirmado: elfo/enano×Guerrero/Mago/Monje. Aldea inicial mayormente humana; aldeanos de otras razas para bases propias después.
Generados0modelos; gasto por acciones de esta tarea0créditos. SaldoStudio no verificado; ~1580 es dato del usuario.
Bridge instalado/servidor activo, sin clienteStudio al inspeccionar. Control nativo falló y @oai/sky no disponible. No se simularon operaciones.
Acción manual: abrir Studio en Edge, reconectar únicamente Unity y revisar saldo/coste total del primer modelo. Reservar10%; no comprar.
[Seis prompts y preparación](TRIPO_AETHERNIA21.md). Humanos intactos; escalados provisionales no se presentan como modelos raciales finales.
Revisión humana artística/usabilidad, rendimientoWindows y campaña completos pendientes antes de ampliar más la aldea.
Skills: unity-validator, character-pipeline, ui/ui-ugui, initialize-ai-navigation, unity-cli/pipeline.
Referencias leídas: common-workflows.md, integration-advanced.md, playmode-verification-loop.md, navigation-system.md y NavMeshSurface.md local.
