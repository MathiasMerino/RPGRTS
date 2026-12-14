# World & Gameplay Expansion 03 — revisión en Unity
Candidata técnica local validada el 2026-11-23. No iniciar otra fase automáticamente. Evaluación humana pendiente.
## Abrir y jugar
Tools → Aethernia → Open Chapter I Gameplay → Play.
Escena: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
Slot habitual: chapter01-frontier-v1.json. Las pruebas utilizan archivos distintos bajo Logs/WorldExpansion03.
Carga tu partida o completa los Capítulos I y II. El Capítulo III aparece tras entregar el informe final de «Los ecos del Umbral»; no se desbloquea artificialmente al iniciar.
## Recorrido del Capítulo III
1. **El mensaje del explorador:** habla con el explorador junto al acceso a Ruinas, en la aldea; abre M; selecciona compañía; prepara 3 alimentos; examina el campamento abandonado al este y vuelve con el mensaje. Recibes un arco útil para Ilan.
2. **El convoy perdido:** acepta el encargo, entra en Ruinas por el acceso existente, investiga y combate contra resistente/arquero. Ayudar o guardar parte son opciones excluyentes y persistentes, con recursos/reputación distintos y un fragmento para forja.
3. **El asalto a la frontera:** regresa al reino, construye empalizada, alcanza reino 3 y asigna al menos tres guardias con Cuartel/Centro. K → Defender Centro. Ordena que dos aliados lleguen al punto para iniciar. Dos oleadas reales; protege integridad 6. Informa en el enlace occidental.
4. **El guardián del Umbral:** prepara 4 alimentos en el enlace, equipa/descansa al grupo, investiga el santuario oriental de Ruinas y vence al Guardián. Sal del círculo anunciado antes de su siguiente turno. A media salud cambia de fase. Regresa al enlace: recompensa única y cierre; hacen falta dos espacios libres en la bolsa.
## Controles y reglas
WASD/movimiento y E/interacción existentes. I inventario, J registro, B construir, K reino y M mapa.
El mapa presenta únicamente Aldea, Tierra Prometida y Ruinas. Requiere estar junto al acceso físico; no teletransporta desde cualquier posición.
Compañeros: activa hasta dos, transfiere un objeto seleccionado en I, elige asistencia o control manual. Órdenes Seguir/Esperar/Atacar/Defender/Reagrupar; no controlan el ejército RTS.
Reúne compañeros vivos a menos de 10 m antes de los combates de misión. Las órdenes de espera pueden dejarlos atrás.
Habilidades: técnica anterior + dos nuevas por clase; comparten foco y acción. Coste, rango y reutilización aparecen en sus botones. Se conservan cuadrícula de 1 m, Destrabarse y ataques de oportunidad.
RTS: selecciona aliados, clic derecho para mover/atacar; línea/compacta se aplica a la siguiente orden. Patrulla, defensa y seguimiento reutilizan tropas reales.
K: doctrina económica (+1 por entrega, +2 s entrenamiento) o militar (−1 entrega, mínimo 1; −2 s entrenamiento, mínimo 3). Primera elección gratis; cambiar cuesta 5 oro. Las órdenes ya pagadas no cambian de duración.
La producción/min es estimación regional: dentro de la base depende del recorrido físico. No hay progreso offline.
Dos actividades opcionales: entregas con el explorador y amenazas rastreables en Ruinas. Tres de cada tipo; 120 s de juego entre repeticiones. No se pueden volver a cobrar tras cargar.
Tras recibir el mensaje se reconoce el XP previamente ganado: héroe máximo 6/rangos 3, compañeros máximo 3 por participación. Reino máximo 3. No se reemplaza el ledger anterior.
## Cambios y evidencias
| Área | Resultado |
|---|---|
| Reutilizado | GameSession, TurnEncounter/GroupTurnSequence, PartyWorld, RTS, economía, viaje, audio y guardado. |
| Nuevo | Datos de capítulo, seis habilidades, arquetipos/jefe, órdenes/equipo, doctrinas, mapa y puntos interactivos. |
| Escenas | Conservadas; integración desde KingdomFoundation al arrancar la campaña existente. |
| Misiones | Las cuatro anteriores, decisión de convoy y actividades limitadas conectadas a la misma partida. |
| RPG | Resistente anuncia golpes, arquero conserva distancia, Guardián señala zona y cambia de fase. |
| RTS | Formaciones, patrulla, dos oleadas y reintento con pérdidas/costes. |
| Compañeros | Equipo transferido sin duplicarlo, stats efectivos, órdenes, asistencia y XP por participación. |
| Visual | Abertura del terreno oriental y fondo continuo de Ruinas; cámara, modelos, colisiones y NavMesh conservados. |
| Pruebas | EF final 7/7: tres clases con dos compañeros actuando, elecciones/cierre/carga; reglas, partida antigua, UI y amenaza real. Regresión inicial 56/57; Monje original repitió 0/1. Preparación QA con raciones existentes y mismas aserciones: Capítulo I final 4/4; 57 casos cubiertos entre tandas, sin nueva global 57/57. Brann tardío/mapa final 1/1. |
| Límites | QA parte de un fixture explícito posterior al Capítulo II; no equivale a recorrido humano continuo desde cero. Asistencia automática puede dejar compañeros dentro del ritual: control manual y descanso siguen siendo útiles. |
| Arte pendiente | Explorador, acompañantes y marcadores reutilizan representaciones existentes; no son nuevos diseños definitivos. |
| Siguiente objetivo | Revisión humana de ritmo, balance, claridad del grupo y señales; ajustar con observaciones antes de ampliar el mundo. |
Evidencia: ProyectoRPGRTS/Logs/WorldExpansion03/block-EF-team-results.xml y capturas campaign-{warrior,mage,monk}/{convoy-choice,guardian-telegraph,chapter-complete}.png.
Otros XML: block-A/B/C/D, regression-initial-results.xml, regression-monk-original-repeat-results.xml, regression-chapter01-prepared-results.xml y late-recruitment-final-results.xml. Fallos y solo-baseline conservados.
UI a 1920×1080 y 1366×768: carpeta final. Compatibilidad: final/compatibility.txt.
Rendimiento: final/offscreen-render.csv; render URP a 1366×768 con lectura de GPU, no FPS interactivos. RTX 3050 Laptop; últimas medianas 7,90–14,38 ms, p95 12,13–16,65 ms.
Conservación: preservation.json y python Tools/Verify-WorldExpansion03.py; 53 registros de escenas/metas y 102 de HD2D sin cambios.
Reglas ajustables: Assets/Art/Environments/Aethernia/WorldExpansion03/Resources/AetherniaWorldExpansion03.asset.
Respaldos puntuales: LocalBackups. No repetir generadores de autoría. Los 26 parches de un solo uso están archivados en LocalBackups/WorldExpansion03-authoring-patches-20261123.

Código: Runtime/WorldExpansion03 y modificaciones acotadas en Combat, Rts, Kingdom, World, UI, Chapter01 y Demo. Editor/Environment/WorldExpansion03Author crea la copia visual; pruebas WorldExpansion03* y Chapter01Tests.
Preparación del Capítulo I: el Monje de QA perdió dos veces empezando con 16 PV y sin curarse. Consumir sus dos raciones (16→24) permitió terminar las cinco misiones con 8 PV. Se añadió un aviso de salud a Darien; no se modificaron PV, daño ni enemigos. No demuestra balance humano definitivo.
Tarek conserva el reclutamiento opcional de Brann después del Capítulo II; la nueva conversación no lo oculta.
