# Consolidación de sistemas — 08
2026-11-25. No existían los administradores con los nombres sugeridos; se reutilizan estas implementaciones.

| Responsabilidad | Implementación existente y conexión |
|---|---|
| Estado/guardado | PrototypeState.Kingdom + PrototypeSaveStore; campos opcionales de contratos, mantenimiento y cooldown. Sin segundo almacén de partida. |
| Reino/población | KingdomOperations, KingdomEvolutionOps, KingdomResidents. Mejorar vivienda amplía habitantes; se respetan plazas de civiles, soldados y cola. |
| Construcción | WorldConstruction y SettlementOperations. Mismos prefabs, costes, validación, colisiones, huellas y eventos de selección. E usa colisiones hijas; clic puede seleccionar el render del tejado sin añadir colisión. |
| Producción | KingdomResidents dentro, KingdomEvolutionOps.AdvanceAway fuera. Entregas/cargo existentes; no producción offline ni cobro doble. |
| Economía | Recursos existentes; KingdomManagementOperations añade transacciones, trabajo limitado y mantenimiento. Ventas consumen producción; cooldown y progreso persistentes. |
| Ejército | RtsDemoRules + CivilizationCatalog + KingdomOperations.Training. Ocho perfiles preparados; las unidades culturales entran en la misma cola y conservan identidad. |
| Grupo/RPG | PartyWorld, TroopProgression, órdenes/equipo y TurnEncounter. No se sustituyen las clases ni IA/animaciones. |
| Progresión | ProgressionOperations y GameSession.AwardForFact. Evento de nivel para notificación; ventana C usa el límite real de rangos/XP, no un máximo 2 fijo. |
| Misiones | Chapter01Log, KingdomFoundation/Evolution y WorldCampaignOperations. Historia anterior conservada; trabajos opcionales muestran objetivos, recursos y progreso. |
| Presentación | KingdomPanel parcial, ventana única; subpáginas de reclutamiento/economía. Pestaña cultural dirige al catálogo desplazable y conserva cultura/pactos. |

Reglas nuevas de economía y mantenimiento son parámetros provisionales de esta fase, no decisiones narrativas definitivas. Se puede ajustar KingdomManagementOperations sin reescribir el guardado o el controlador RTS.
Las configuraciones originales están conservadas. No repetir KingdomManagement08Pipeline.Prepare; falla expresamente si ya existe la configuración.
Respaldo inicial con .meta: LocalBackups/*-manual-e47d8c. Respaldos adicionales d94d2c/fcefc5/0f74e1.
Resultados: Logs/KingdomManagement08. Mantener fallos históricos y pruebas inconclusas separados de la última pasada.
