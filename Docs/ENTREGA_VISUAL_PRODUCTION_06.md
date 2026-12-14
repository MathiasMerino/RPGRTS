# VisualProduction06 — interfaz y equipo
2026-11-29 · Entrega local por bloques · sin Git ni build nueva.

La escena principal conserva RPG/RTS, personajes, misiones, economía, audio y guardado. Se añadió presentación, sin cambiar costes, daño, capacidad ni formato de partida.

| Área | Implementado | Límite |
|---|---|---|
| UI compartida | Paneles de carbón/bronce, botones y estados; fuentes existentes | Aceptación artística humana pendiente |
| Inventario | Retrato real, bolsa visual, detalle y arrastre; equipar/retirar/consumir/vender | 3ranuras reales: arma, armadura y talismán; carga8 incluye equipo |
| Exploración | 12retratos de cabeza y recursos con iconos | Accesos originales conservados |
| RPG | Iniciativa, presupuesto y6acciones separadas | Cuadrícula/reacciones originales |
| RTS | Selección/salud/roles, recursos y minimapa de batalla | Esquema de puntos; no nueva niebla de guerra |
| Construcción | 8miniaturas desde prefabs existentes, categorías y costes | No nuevos edificios en este bloque |
| Diario | Misiones/objetivos/estado/XP seleccionables | Lee Chapter01Log; consultar no concede progreso |
| Botín | Bolsa física del guardián, recogida y talismán equipable | Semilla de mazmorra; no drops generales por enemigo |

Producción: 1talismán Tripo PBR (5912tri,1UV,11cm) revisado en Blender,10props originales Blender para renders,16iconos RGBA,24retratos,8miniaturas y5sprites de UI. Se conservaron las12representaciones jugables. El accesorio usa huesos existentes y la superficie del torso.
Fuentes/ZIP/.blend: LocalProduction/VisualProduction06. Copias Unity: Assets/LocalOnly/Production06. Recursos locales privados, sin publicación.

Pruebas Unity: inventario26, combate/UI33, personajes145, diario19 y construcción69 comprobaciones dirigidas y revisión final12 (304aserciones, no304tests independientes). Slots/fixtures privados. Resoluciones720/768/1080 según resultado individual.
Diario:6páginas en estado inicial, no recorrido humano. Personajes: Avatar, accesorio, ataque solicitado y desplazamiento; no nueva certificación de todo su skinning.
Evidencias: ProyectoRPGRTS/Logs/VisualProduction06. [Galería local](VISUAL_PRODUCTION_06_REVIEW.html). Regresión actual:1/1 Chapter01Tests.WarriorCompletesFiveMissions PASS131,19s: misiones, RPG, territorio, construcción/producción/reclutamiento, RTS y save-load. campaign-test.json conserva el resultado.

Corregidos: renders lineales sin conversión sRGB, FBX horizontal/escala100, ranuras vacías invisibles, recortes en cuadrícula/selección RTS y tildes con codificación mixta. Los primeros arneses QA tenían errores de jerarquía Canvas, espera de refresco, texto legado y directorio de salida; se corrigieron sin cambiar reglas. Se conserva el rastro en logs.

Tripo: tarea01a224c5-2cd0-78c4-a9f3-9c15b2b4a3e3, modelo01a224c6-7971-7cae-ae9a-90490b10a8a6;1exportación FBX del mismo modelo. ≈30créditos documentales; cargo y saldo reales NO consultables. Recibo: LocalProduction/VisualProduction06/tripo-receipt.json. No se regeneraron personajes ni edificios.

Abrir Tools > Aethernia > Open Chapter I Gameplay > Play.
Ruta: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
WASD/E; I inventario: arrastra arma entre ranura y bolsa. C ficha, J registro, M mapa. Sigue CapítuloI para RPG, territorio/construcción y defensa RTS. La recompensa de mazmorra se recoge desde su bolsa con2espacios libres; después equipa el talismán. F5/F9 conservan los controles originales.

Pendientes: ranuras independientes de escudo/casco/guantes/botas, drops generales, ficha/compañeros más amplios, bastón del Mago separado con capa cerrada, arquitectura y perfilado Player Windows. Los candidatos MagoV5 siguen rechazados y los Magos originales jugables. No se declara acabado comercial ni aprobación humana.

Archivos principales: UI/ProductionUiSkin,ProgressionInventoryView,InventoryDragHandle,CoreTacticalHud,TacticalCommandBadge,ProductionJournalView,ProductionResourceView,ProductionRtsSelectionView; Presentation/ProductionPresentation; DemoWidgets,Aethernia21Skin,UxExperienceView,DemoSettlementPanel.Catalog; RegionalMiniMap/RegionalMapView e InteractionPoint. MAIN añade un adaptador de presentación conservando GUID. Carpeta Assets/LocalOnly/Production06 y herramientas Tools/VisualProduction06.

Cierre: MAIN limpia y seleccionada en Editor, autoTick/background desactivados. Compilación y Console actuales sin errores; Pipeline conserva el CS1503 corregido como entrada histórica. No se borró Console. GUID principal idéntico al respaldo y0.meta faltantes en recursos nuevos.
