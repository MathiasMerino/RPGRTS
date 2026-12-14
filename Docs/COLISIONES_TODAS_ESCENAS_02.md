# Colisiones en todas las escenas — 2026-12-12
Se revisaron los 40 assets de escena; inventario y matriz por escena en `ProyectoRPGRTS/Logs/CollisionScenes02/scene-review.csv`.
## Cambios reales
- 175 colisiones/marcadores heredados corregidos en 22 escenas con DemoFlow, con NavMesh propio por escena; MAIN conserva la corrección anterior.
- Cripta, Fortaleza y Santuario reciben navegación propia y colisiones estáticas sobre la geometría visible. Los datos compartidos anteriores no se sobrescriben.
- WorldRegionScene activa únicamente la navegación del área visible y la libera al ocultarse/destruirse.
- WorldV10 desactiva reversiblemente los sólidos y la navegación de la cripta antigua cuando la nueva área los sustituye; conserva el suelo y las interacciones, y vuelve a vincular los agentes.
- Reproducción antes: en Santuario, muro inexistente frenaba al héroe en x73.38 al intentar llegar a x75. Después: recorre ese paso y llega. Los muros reales de Fortaleza/Cripta se conservan y se rodean.
- Dos scripts de runtime, 25 escenas y 25 assets nuevos de navegación. Cero cambios de GUID/meta existentes, modelos, texturas o mecánicas de progresión.
## Pruebas ejecutadas
- 23/23 escenas con flujo de juego: carga real y dos recorridos nativos por escena (46 llegadas).
- Áreas finales:129 comprobaciones/21 recorridos; acceso a sellos, registro e inscripciones, cambio repetido de área y regreso a aldea.
- MAIN:117 comprobaciones/32 recorridos de cuatro razas en aldea, bosque, campamento y cripta.
- Core55: teclado/ratón, pausa, diálogos, guardado/carga y movimiento táctico RPG; RTS: héroe y dos reclutas reciben orden y llegan.
- Total99 recorridos; son ensayos de movimiento, no campañas completas ni pruebas de cada polígono.
- Compilación final:0 errores/2 avisos AudioDirector heredados. NUnit1/1 existente con WASD contra muro físico y continuación al retirarlo.
- 21 partidas protegidas por SHA; respaldos fuera de Assets: LocalBackups/20261212T202420Z-manual-231386 y manifiesto protegido en Logs/CollisionScenes02.
## Alcance conservado
Recuperaciones, escenas técnicas deliberadas, dos prototipos sin DemoFlow, preview HD2D y escenas privadas de revisión fueron inspeccionados estructuralmente y conservados. No se presentan como probados en Play ni se eliminan sus obstáculos de prueba. Las cinco áreas aditivas y la escena de territorio se prueban desde MAIN.
Los ensayos fallidos de adaptadores se registran en qa-issues.json y standalone-r1.json; no se cuentan como aprobados.
MAIN: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity. Revisión humana pendiente.
Sin Git, paquetes, Tripo, compras ni build nueva: el ejecutable R4 anterior no incluye estas correcciones.
Herramientas: Tools/CollisionScenes02. No repetir SceneAuthor/RegionAuthor: son autoría puntual, no arranque.
