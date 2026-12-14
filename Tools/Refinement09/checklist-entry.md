
## REFINEMENT09 — elfos, visibilidad, UI y guía (2026-11-30)

| ID | Estado | Aceptación / archivos | Pruebas y límites |
|---|---|---|---|
| R09-ELF | Completado y verificado dirigido | Tres cuerpos élficos nuevos fieles a sus referencias; LocalOnly/Tripo/Refinement09, ClassVisualsClean, ProductionUiSkin; originales conservados | 174 checks de poses por modelo; 85 checks gameplay candidatos; 54 huesos Humanoid, armas modulares. Publicados tras estos filtros; evaluación artística humana pendiente |
| R09-TRIPO | Completado y verificado | 15 tareas SUCCESS; production-ledger.json. Solo tres elfos nuevos, sin compras/API comercial | ≈225 créditos documentales, cargo/saldo real no consultables; UV+bake y reducción triangular, no quad |
| R09-VIS | Completado y verificado dirigido | TacticalOcclusion, RoofCutaway, ProductionPresentation: ocultación local reversible durante RPG/RTS | 16 checks, capturas con cámara fija, colisiones/nav intactas, restauración exploración; no aceptación de todas las ubicaciones |
| R09-HUD | Completado y verificado dirigido | ProductionResourceView: placa medieval, 5 recursos, divisores/contraste | 7 checks y capturas 1920/1366 |
| R09-INV | En desarrollo | ProgressionInventoryView y RuntimeClassPreview: simetría8slots/figura3D/equipo | Drops/save-load PASS; se detectó Canvas nulo y distorsión de aspecto, corregidos; validar captura final |
| R09-GUIDE | Completado y verificado dirigido | CampaignGuidance, UxExperienceView, ProductionJournalView, Chapter01Log/Flow | 40 checks reales: I→II Tarek/Ilan/suministros/coste/save, III/IV desde partidas reales, V elimina marcador. No recorrido continuo I–V nuevo |
| R09-REG | En desarrollo | Validación catálogo publicado y regresión dirigida | Production2 18/18 actual; EquipmentLoot y selección final pendientes |
| R09-WIN | Pendiente | Destino separado Builds/Refinement09Windows | Conservar R3 anterior; no atribuir cambios nuevos a esa build |
| R09-HUM | Pendiente | REFINE09_REVIEW.html / escena MAIN | Jugador revisa parecido, caras/manos/ropa en movimiento, UI y balance; no sustituir por aserciones automáticas |
