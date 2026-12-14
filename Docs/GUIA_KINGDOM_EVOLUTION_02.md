# Kingdom Evolution 02 — revisión local
Abrir **Tools → Aethernia → Open Chapter I Gameplay**, pulsar Play y continuar la partida del Capítulo I.
Escena: `Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity`.
Se amplían los componentes existentes; las escenas originales y HD-2D se conservan.
## Recorrido
1. Completar el Capítulo I y la primera expedición con Ilan. Hablar otra vez con Tarek.
2. Tarek presenta **La frontera despierta** y después ofrece a Brann, defensor provisional.
3. En Tierra Prometida, **K** consulta el reino y prepara suministros (3 alimentos).
4. Entrenar dos soldados en el Cuartel con **B**; **K → Asignar guardias** usa la selección del ejército o todos los soldados vivos si está vacía.
5. Investigar con **E** las señales al este del territorio. Concede la primera recompensa una sola vez.
6. **K → Defender Centro**: posicionar tropas en el hito y defenderlo. Hay selección, mover, seguir, defender, atacar y reagrupar; el clic derecho existente conserva las órdenes del RTS.
7. Tras ganar, informar con **E** en el puesto de enlace junto al acceso occidental.
8. Con Centro 2, Cuartel 2 y tres edificios mejorados, **K → Ascender reino** permite nivel 3 por 80 oro, 60 madera y 30 alimentos.
9. Nivel 3: ocho plazas militares, Centro con ocho plazas de población y plano de empalizada. La población disponible también limita el entrenamiento.
10. En **Compañeros**, elegir hasta dos activos y su comportamiento. La asistencia automática es opcional; Manual conserva el control por turnos.
11. **K → Preparar expedición** reserva otros tres alimentos. Viajar a las Ruinas, investigar el cajón, reunir al grupo y volver a interactuar para combatir.
12. Volver al territorio y entregar el informe en el enlace. Los objetivos se consultan en **J** y **K**.
## Reglas y límites
- Mejora individual: conserva el objeto, posición, colisión y registro; añade una composición de modelos medievales existentes.
- La fortificación añade detalles al Centro y permite colocar segmentos de empalizada; no construye automáticamente una muralla completa.
- Derrota territorial: −5 madera y −2 alimentos; conserva bajas y salud. Se puede reorganizar y reintentar. Muerte del héroe usa el checkpoint previo.
- Producción fuera: intervalos de tiempo de juego (15 s por defecto), trabajadores asignados, consumo y almacenamiento. No hay producción con el juego cerrado.
- Dentro del territorio, los trabajadores entregan físicamente. La carga ya pagada no vuelve a consumir alimento al simularla fuera.
- Defensor protege la proximidad del héroe; Atacante prioriza daño; Apoyo conserva distancia y usa recuperación propia cuando procede. No hay nuevas habilidades ni animaciones finales.
- Brann, módulos de mejora y empalizada reutilizan arte actual; requieren revisión artística humana. El nivel máximo del héroe anterior se conserva.
- Guardado: mismo slot `chapter01-frontier-v1.json`; nivel del reino independiente del héroe, guardias por ID, cola y fracciones de producción persistentes.
## Evidencia
Capturas auténticas y XML dirigidos en `ProyectoRPGRTS/Logs/KingdomEvolution02/`.
La validación nueva parte de un fixture explícito posterior al Capítulo I; la campaña anterior se prueba por separado.
Revisión de balance, teclado/ratón físicos y rendimiento interactivo pendiente.

Validación final (20-11-2026): inicial 23/24; construcción actualizada y repetida 1/1. Los 24 casos se verificaron en dos tandas, sin repetir la batería completa. XML: regression-initial-results.xml y placement-final-results.xml.
Capítulo I 4/4 (tres clases); economía 6/6; Foundation 8/8; Evolution 5/5. El recorrido nuevo usa Guerrero desde un fixture posterior al capítulo; incluye derrota/reintento/victoria, ocho tropas, dos compañeros, RPG, retorno e informe, guardado y carga sin duplicados. Balance del nuevo arco con las tres clases pendiente.
Capturas finales: ProyectoRPGRTS/Logs/KingdomEvolution02/Play-20261120-024303. Incluyen antes/después, compañeros a 1366×768, defensa, combate RPG y reino 3 cargado a 1920×1080. Las capturas se inspeccionaron directamente.

Limitación visual observada: Encuentro-del-Umbral.png muestra piernas parcialmente ocultas por el entorno. Queda pendiente diagnosticar el encaje de suelo/modelos en Ruinas antes de aprobar su acabado; el combate automatizado sí completó el encuentro.
