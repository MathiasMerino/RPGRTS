# Refinamiento 09 — 2026-11-30

Escena: `Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity`.
Abrir desde Tools > Aethernia > Open Main Scene y pulsar Play. Nueva partida: Elfo y clase; los guardados existentes conservan su identidad.
Comparación visual: [REFINE09_REVIEW.html](REFINE09_REVIEW.html).

- Tres elfos rehechos desde sus referencias correctas, sin armas fusionadas; originales HD y versiones anteriores conservados. PBR4K, Humanoid54 huesos, 1.88m, 70k/64999/60k triángulos.
- Blender: reducción triangular UV+shrinkwrap+bake CUDA, normales/PBR4K y AO2K; restauración UV después de rigging. No se declara retopología quad.
- Visibilidad RPG/RTS: retirada reversible de vegetación/tejados que bloquean actores; conserva GameObjects, físicas, NavMesh y reglas de línea de ataque.
- Recursos: placa medieval, divisores y cinco contadores. Inventario: ocho slots simétricos y figura3D activa con equipo, iluminación propia y relación de aspecto correcta.
- Guía/diario/marcador continúan después de I mediante hechos existentes; II conserva el título Ecos del Umbral. Misiones anteriores siguen accesibles.
- Sin Git, reautoría de escenas, compras, API comercial ni modificaciones de otros personajes/enemigos.

| Comprobación ejecutada | Resultado y límite |
|---|---|
| Poses Humanoid | 174 checks por elfo; 11 clips, 13 muestras por clip; capturas Idle/Run/Attack/Crouch/Defeat |
| Gameplay candidatos / catálogo publicado | 85 checks/3 candidatos; 305 checks/12 identidades publicadas. Movimiento, ataque RPG, inicio RTS, equipo, guardado/carga; no victorias completas por combinación |
| UI | Recursos7, inventario36, selección17; capturas1920/1366. Drops reales de8slots y persistencia |
| Visibilidad | 16 checks; comparación con cámara fija, restauración y colisiones/nav intactas; ≈0.67ms/refresh en20 llamadas de Editor, no FPS Windows |
| Guía | 40 checks: guardado real I→Tarek/Ilan/suministros/coste/save; III/IV desde rutas reales previas; V retira marcador |
| Regresión | Production2 18/18; EquipmentLoot 9/9. Primer8/9 retenido: controlador antiguo sin estado Locomotion; corregido mediante HasState |
| Metadatos dirigidos | 80 entradas,40GUID,0problemas; 17 referencias compartidas fuera del alcance, verificadas además por importación y build |

Tripo:15 tareas SUCCESS en `Tools/Refinement09/production-ledger.json`; tres generaciones y tres rigs. Estimación ≈225 créditos documentales, cargo y saldo real no consultables. No se regeneraron enanos, orcos ni humanos.
Respaldos puntuales con .meta en LocalBackups; recursos privados permanecen locales.
Pendientes: aceptación artística humana de caras/manos/faldones en poses extremas, revisión de visibilidad en más ubicaciones y edificios nuevos, balance de12combinaciones y una partida nueva continua I–V.
Los faldones usan skinning y presentan pliegues rígidos en algunas poses; no se ha implementado simulación de tela ni se declara acabado final.
Evidencias y recibos: `ProyectoRPGRTS/Logs/Refinement09/`. La build final y su prueba nativa se registran en `windows-build.json` y `windows-smoke-process.json`.

Build recomendada: Builds/Refinement09WindowsR2/Aethernia.exe,1513891820bytes,0errores/2avisos AudioDirector heredados;193checks nativos PASS/exit0. R1 y MasterV8R3 conservadas. EditorMAIN limpio sin Play. No necesita descargar ZIP para probar en Unity.
