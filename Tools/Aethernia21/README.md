# Aethernia 2.1 — herramientas locales
Unity ya abierto: usar siempre --project-path C:/Users/Mathy/Desktop/PROYECTO GAME/ProyectoRPGRTS.
No Git; slots de QA fuera de las partidas normales. Scripts viven fuera de Assets y no son componentes de producción.
- Inspect / Population / FloorAudit: inspección dirigida.
- RtsCheck.Run en Play: rechazo atómico de obstáculo, despliegue libre elevado, agentesNav; inicia partida privada.
- GameplayCheck.Tutorial / Combat en Play: acciones reales con prerrequisitos de capítulo preparados; QA no equivale a recorrido narrativo completo.
- WorldCheck.Run en Play: recorrido físico alrededor de vivienda, rig/animación Skeleton y Ayuda.
- FinalUi.Run en Play: botones reales, categorías, textos y capturas; GalleryCombined.Run: galería A/B y medición Editor.
- FinalState.Run parado: MAIN limpia, sin scripts ausentes y sin errores de compilación.
Invocar con unity command script run --project-path ... -- --file RUTA_ABSOLUTA.cs --entry Clase.Método.
World.Run, WorldFinish.Run, PathsRefine.Run, OrchardAccess.Run y patch_*.py son autoría ya aplicada: NO REPETIR. Reproduce.cs conserva el fallo anterior: NO repetir ni sobrescribir evidencia.
Las pruebas fallidas de preparación/selección se conservan en Logs; ver entrega para distinguir fixtures y defectos corregidos. Los lectores de métricas deben usar tolerancia de cámara1mm; las primeras village-before/after usaban zoom diferente.
