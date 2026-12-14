# Kingdom Foundation 01
Abrir **Tools → Aethernia → Open Chapter I Gameplay → Play**. Escenas reutilizadas: `Aethernia_Chapter01_Gameplay.unity` y `Aethernia_Player_Settlement_01.unity`. Production 2.0 y HD-2D se conservan.

1. Completar llegada y provisiones; recibir la carta de Tarek y seguir el sendero. La defensa y el molino continúan después, porque necesitan la base.
2. En territorio propio, B coloca edificios; Activar asigna un habitante disponible al productor. K permite asignar/retirar trabajadores y consultar el reino. Esc cierra o cancela.
3. Centro: 4 plazas; Vivienda: +4. Dos civiles iniciales y dos por vivienda, hasta 16; civiles y militares comparten plazas. El ejército conserva su límite separado de seis; los compañeros no consumen estas plazas.
4. Para reino 2: Centro, Vivienda, cuatro edificios, dos recursos entregados y 20 oro/12 madera/8 alimento. Después, cada edificio puede mejorarse por los costes existentes. Centro/Vivienda 2 aportan seis plazas; Cuartel 2 reduce entrenamiento de diez a seis segundos.
5. Tras el molino, hablar con Tarek para incorporar a Ilan, identidad provisional con el rol de arquero existente. En Compañeros se seleccionan hasta dos activos; la selección se administra en la base.
6. Preparar dos alimentos, viajar a las Ruinas con Ilan, vencer un encuentro y volver al territorio. La recompensa y la experiencia usan hechos persistentes; no se repiten al cargar. Si las ruinas estaban despejadas, la misión dispone de una patrulla sin borrar sus victorias anteriores.
7. F5/F9 conservan el guardado del capítulo. Las partidas antiguas se migran sin reiniciar héroe, ejército o recursos.

Configuración: `SettlementRules.Foundation` en `Assets/Art/Environments/Aethernia/PlayerSettlement01/Settlement rules.asset`; costes originales en sus planos. Experiencia de expedición: `ProgressionRules.KingdomExpeditionExperience`. El nivel propio se serializa como `KingdomLevel`, independiente de héroe, edificios y cultura.

Límites: producción civil pausada fuera del territorio y durante combate; no hay ganancia fuera de la aplicación. Las mejoras conservan modelos y usan marcador II. La Vivienda mantiene su visual provisional del Almacén. Nivel 3 preparado únicamente como datos; Ilan comparte representación y acciones de su rol. Se conserva el límite de experiencia del héroe.

Validación: 9/9 dirigidas finales, incluyendo el formato de guardado anterior, producción real, asignaciones, entrenamiento, mejoras, compañero y las rutas de expedición nueva/antigua. XML: `Logs/LocalTools/20261120T012722Z-a3e280-results.xml`. En la batería anterior 16/17 pasaron: Capítulo I completo con las tres clases, defensa/reintento y controles; su único fallo de esquema antiguo está corregido y aprobado en las dirigidas. Los recorridos del reino utilizan una fixture posterior al molino; no representan una única partida humana completa.

Capturas auténticas y huellas de escenas: `Logs/KingdomFoundation01`. Pendiente revisión con teclado/ratón físicos, balance humano y perfilado interactivo; no hay cifras de FPS verificadas.

Revisión adicional de captura y recorrido: 1/1, Logs/LocalTools/20261120T013245Z-dbc0d6-results.xml. Capturas finales: Logs/KingdomFoundation01/Play-20261120-013347.
