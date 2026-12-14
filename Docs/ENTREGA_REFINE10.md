# Refinamiento10 — 2026-11-30
Escena: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
Abrir Tools > Aethernia > Open Main Scene y pulsar Play.
Comparación auténtica: [REFINE10_REVIEW.html](REFINE10_REVIEW.html).

- Causa del MonjeEnano y del GuerreroElfo: el estudio del inventario nacía activo pese a estar oculta su UI. Compartía espacio y layer31 con selección; el cuerpo HUMAN_Warrior se mezclaba con ambas variantes.
- RuntimeClassPreview ahora nace apagado, desactiva su cámara al ocultarse, separa estudios40m y libera su ubicación al destruirse. Luz/Idle/encuadre coherentes. No se regeneraron ni modificaron modelos, rigs, texturas, estadísticas o habilidades. Sin Tripo.
- Los doce modelos se revisaron en selección real. Los dos personajes prioritarios también entraron al gameplay, se movieron, atacaron en RPG, iniciaron RTS y conservaron equipo/guardado. Inventario muestra la figura correcta.
- Continuación propia desde un guardado real de I: descanso pagado, Ilan, suministros, guardianía y recompensa; informeII, huellas, defensaRTS, pista/guardianía/cierreII, inicioIII y primera misión. Sin añadir recursos, salud, hechos o victorias al estado. Warps de QA para el alcance de NPC.
- KingdomFoundation aclara turnos manuales/Asistencia de Ilan. MasterCampaignRules y CampaignGuidance explican reinoNv3 antes de preparar IV y dirigen al Centro. HUD compacto; requisitos/costes se consultan en K. No se cambian reglas ni recompensas.

| Prueba ejecutada | Resultado |
|---|---|
| Preview |128checks/12: frustums sin cuerpos ajenos,1cuerpo,URP/Humanoid/Idle,encuadre,giro y ciclo de cámaras |
| Gameplay focal |52checks/2, movimiento/ataqueRPG/inicioRTS/guardado/carga; no victorias completas por cada raza |
| Inventario focal |19checks/2, figura/identidad/aspecto/equipo/persistencia/sin premios al cargar |
| Continuación |32checks iniciales y67 posteriores; II completo/primera misiónIII desde I. No nueva partida continua I–V |
| Guía final |43checks, incluidos3layouts de HUD para niveles1–3; reglas14checks aislados/lectura sin modificar estado |
| Regresión |Production2 18/18, EquipmentLoot9/9, MasterCampaignV8 2/2; IV/V se recorren desde otro guardado de III |
| Errores iniciales retenidos |Probe con LINQ diferido; cámara enabled en estudio inactivo; driver de descanso fuera de base y turno manual de Ilan; fixture de regla sin revisiónCampaign. Corregidos en código/herramientas pertinentes |

Evidencias: ProyectoRPGRTS/Logs/Refinement10; snapshots checkpoint-* conservan la ruta de QA, no son la partida personal del usuario.
Respaldos con .meta: LocalBackups/20261130T164546Z-manual-479e48 y165725Z-manual-cbeef2.
Pendientes: evaluación artística humana de manos/faldones/pliegues, balance y recorrido humano nuevo I–V.
Sin nueva build solicitada: Refinement09WindowsR2 se conserva, pero no incorpora estos cambios10.
