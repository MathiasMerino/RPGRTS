# Presentación27 — 2026-11-26
Local Desktop; sin Git. Originales, escenas previas y guardado normal conservados.

| Tarea | Resultado comprobado / límite |
|---|---|
| Guerreros raciales | Parcial: dos derivados rechazados desactivados en catálogo privado nuevo. Elfo/enano/orco usan humano limpio y etiqueta explícita. Identidad racial artística distinta PENDIENTE; atributos/IDs intactos. Otros cuatro derivados mago/monje conservados. |
| NPC sin manos | Guardias derivados tenían manos dentro del torso y accesorios defectuosos. Tres guardias usan copia limpia del Guerrero original; derivados desactivados/conservados. Aldeanos originales sí tienen manos y pesos. Siete NPC medidos en juego; guardia/campesino/Mara fotografiados desde ambos lados. |
| Equipo | Política opcional, activada solo en copia limpia: espada según inventario + contexto RPG/RTS; oculta en selección/exploración. Escudo cosmético sin item asociado desactivado y conservado. No se inventó un sistema de escudos. |
| Nivel | Dos presentadores, un evento. Chapter01Flow cede el aviso de nivel a KingdomManagementWorld si está disponible. Otros avisos y fallback antiguo se conservan. |
| Esqueleto | EnemyCombatVisual escribía Locomotion pero el BlendTree usa Speed. Ahora ambos parámetros y GaitRate usan velocidad real; clips/controlador existentes reutilizados, sin nueva IA. |

## Archivos
- Runtime/Chapter01/Chapter01Flow.cs; Tests/Editor/Chapter01Tests.cs.
- Runtime/Presentation/CharacterVisualModel.cs, CharacterVisualPresenter.cs, CharacterCombatAnimationPresenter.cs, SupportVisualFactory.cs, RacialVisualIdentity.cs y EnemyCombatVisual.cs.
- Runtime/Civilizations/RaceVisualVariant.cs; Runtime/Demo/DemoFrontEnd.Alpha.cs.
- MAIN: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity; GUID conservado.
- Nuevos: Assets/LocalOnly/Tripo/PresentationFix27/{Warrior_Clean_Base.prefab,ClassVisualsClean.asset,DemoContentClean.asset}.
- Tools/PresentationFix27 contiene diagnóstico y QA reproducible; AuthorClean YA APLICADO: NO repetir.
- Respaldos con .meta: LocalBackups/20261126T192509Z-manual-b6b7d1, 194034Z-manual-18fec6 y 195319Z-manual-73e13b.

## Pruebas reales
- Compilación Unity sin errores; Play automatizado sobre MAIN, no una demo aparte.
- Cuatro selecciones de Guerrero sin armas, escala nativa, etiqueta provisional; capturas 1920×1080 y 1366×768.
- Siete NPC con ambas manos fuera del torso; fotografías de tres NPC reales aislados temporalmente con cámara/capas restauradas. Inspección visual de PNG realizada; no sesión manual con teclado/ratón.
- Un aviso de nivel; progresión natural y persistencia: Chapter01Tests.ArrivalAndLevel 1/1.
- Esqueleto real: aproximación IA; muestreo de pies/velocidad/clips, 191 muestras. Walk y Run comprobados mediante rutas QA del agente, no afirmación de nuevas reglas de patrulla/persecución. Fotos Idle/Walk/Run sin desarme visible.
- Ataque RPG aceptado; espada visible durante combate, oculta después; inventario y guardado/carga conservados.
- RTS: rechazo atómico de obstáculo, despliegue libre, agentesNav y espada equipada en combate PASS.
- Production2Tests: 17/18; fallo MainSceneMenuOpensTheFirstWindowsScene exige perfil antiguo Aethernia Windows, pero está activo Aethernia_Windows_Test_01 de la campaña. Se conserva resultado fallido; no se cambia perfil para ocultarlo.
- Intentos de QA fallidos conservados: primera ArrivalAndLevel sin ejecución en segundo plano; filtro OR no soportado (0 pruebas); primera muestra de esqueleto sin ceder turno a IA. Fixtures corregidos y repetidos, no bugs de producto declarados resueltos por esos intentos.
- Sin regresión general nueva, build Windows ni medida FPS. R4 anterior NO incorpora estas correcciones.

## Revisión humana pendiente
1. Tools > Aethernia > Open Chapter I Gameplay > Play > Nueva partida. Revisar cuatro linajes/Guerrero; humano provisional para razas indicado.
2. Recorrer Mara, Tarek, comerciante, reclutador y tres guardias; observar manos frontal/trasera.
3. Selección/exploración sin espada/escudo; combatir con espada realmente equipada. Revisar ataques, posturas e inventario.
4. Hablar con Mara, alcanzar plaza y hablar con Tarek: un aviso de nivel.
5. Primer RPG contra esqueleto: ceder turno desde distancia, comprobar pasos/ataque y volver a explorar. Probar RTS, guardar y Continuar.
6. Aprobación de calidad, casos de equipo adicionales y juego largo siguen pendientes.

## Tripo / sustitución preparada
Acceso gráfico bloqueado: módulos @oai/sky y @oai/cua/tinyskyAlt ausentes. Sin cookies/tokens extraídos, generaciones ni créditos gastados; saldo de captura no verificado.
Bridge Unity instalado: servidor activo, sin cliente Studio conectado a ESTE Editor. Es receptor/importador, no API de generación.
Prompts preparados en TRIPO_PRESENTATION27.json: seis elfo/enano×clase y un orco Guerrero. No se han producido esos modelos.
Conservar ZIP/FBX originales fuera de Assets. Importar copias nuevas en LocalOnly; base sin espada/escudo/báculo fusionados, Humanoid válido, escala 1m, PBR URP, Walk/Run y manos revisadas.
Usar character-pipeline existente y sockets/equipo actuales. Sustituir entrada RaceId+ClassId de ClassVisualsClean.RacialVariants al aprobar cada prefab; desactivar ProvisionalFallback únicamente cuando exista modelo racial adecuado. No regenerar MAIN ni sobreescribir humanos.

Cierre: MAIN limpia/parada,0scripts ausentes,0errores Console nuevos; perfil campaña conserva ambas escenas. Metadatos dirigidos10entradas/5GUID PASS_STATIC,46referencias fuera de alcance no equivalen a ausentes. autoTick y background restaurados a false.
