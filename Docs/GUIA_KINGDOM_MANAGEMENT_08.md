# Kingdom Management 08 — guía local
2026-11-25 · implementación sobre la campaña existente, sin Git.

**Abrir:** Tools > Aethernia > Open Chapter I Gameplay > Play.
Escena: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
Los capítulos, modelos Tripo, caminos y 44 árboles de Visual 07 se conservan.

1. Crea Guerrero, Mago o Monje. WASD mueve; Shift acelera ×1,45 en exploración. Shift + botón central mantiene la órbita y no activa carrera simultáneamente.
2. Sigue el Capítulo I hasta obtener tu territorio. No se sustituyeron sus misiones.
3. En el territorio, acércate a un edificio y pulsa E o haz clic sobre su cuerpo/tejado. K conserva la administración general; Esc cierra.
4. Centro: consulta población, recursos, capacidad militar y requisitos/costes de ascenso. El nivel del reino y la mejora individual son distintos.
5. Granja/taller: activa producción y asigna habitantes. La granja entrega alimento; el taller consume alimento para producir madera. Dentro, deben caminar y entregar; fuera, se conserva la producción regional existente.
6. Vivienda: su mejora amplía capacidad y permite dos habitantes adicionales, respetando el máximo. Los habitantes sin trabajo pasean; no sustituyen a los trabajadores asignados.
7. Almacén: “Economía y contratos”. Vende 8 madera por 6 oro o 6 alimento por 4 oro; exige almacén, producción real e intervalo de 15 s de reloj de juego. Se protege la siguiente ración militar.
8. Si falta oro, visita el depósito junto al acceso occidental de tu territorio. E acepta un encargo; recoge el lote del lindero oriental y vuelve a entregarlo. Cada trabajo paga una sola vez: 12 oro, hasta 8 madera y 4 alimento; máximo tres. El progreso se guarda.
9. Cuartel: “Reclutar unidades” muestra ocho perfiles con PV, daño, alcance, velocidad, costes, población y tiempo. Los botones explican requisitos y déficits concretos. Usa la rueda para ver toda la lista.
10. Las unidades culturales requieren edificios de su cultura. “Compañeros > Culturas” permite preferir Frontera/Forja para nuevas construcciones; no convierte edificios ya construidos. Los perfiles de Forja conservan sus requisitos de acceso/pacto.
11. Cuartel > “Ejército / entrenar” abre la selección y las mejoras existentes del ejército. Mejorar soldados sigue requiriendo cuartel, taller 2 y el coste anterior. La cola admite tres; capacidad militar 6, ampliable a 8 con reino 3.
12. Compañeros: recluta a Ilan y Brann mediante sus misiones; selecciona activos/reserva, equipo y órdenes existentes. Sus identidades no se duplican al viajar.
13. Completa expediciones, preparación y defensa para avanzar hacia reino 3 y la campaña posterior. Mapa M y registro J conservan las rutas y consecuencias existentes.
14. El ejército consume un alimento por cada dos soldados vivos cada 60 s de reloj estratégico. Falta 1: aviso; falta 2: entrenamiento al 50 %; falta 3: pausa de entrenamiento. Recuperar alimento elimina la penalización. No hay muerte automática ni progreso offline.
15. Al ganar nivel se muestra nivel anterior/nuevo, XP, PV máximos y puntos. Se usa el sonido Quest existente y un pulso/fundido breve; no se repite al cargar. C muestra los rangos ya existentes, incluido rango 3 cuando está desbloqueado.
16. Guarda y carga desde el menú/F5–F9. La partida normal conserva su ruta; las pruebas usan exclusivamente ranuras bajo Logs.

**Configuración:** Assets/Art/Environments/Aethernia/KingdomManagement08.
Prepare ya se ejecutó: no repetir autorías ni regenerar escenas.
El catálogo original tenía cinco perfiles habilitados y límite de ocho soldados. Esta fase habilita tres perfiles culturales que ya estaban definidos, mediante copias de reglas; ahora hay ocho perfiles disponibles, con requisitos propios. Se reutilizan sus representaciones provisionales.

**Límites:** evaluación humana de dificultad/ritmo/sonido y sesiones largas pendiente. No se añadieron una campaña IV, modelos definitivos, un simulador económico paralelo ni un generador general de escoltas/rescates. La variedad reutiliza las misiones de exploración, suministro, negociación, convoy, defensa y combate existentes y añade trabajos económicos opcionales.

**Windows opcional:** Builds/Aethernia_Kingdom_08_R4/CronicasDeAethernia.exe. Carpeta independiente, sin ZIP; misma campaña actual que la escena Unity indicada arriba.
**QA local:** powershell -NoProfile -File Tools/Invoke-Kingdom08Windows.ps1 desde la raíz; ranura aislada en Logs. -ResumeFrom RUTA_QA comprueba Continuar. No mide FPS ni teclado físico. Galería/índices: python Tools/Report-KingdomManagement08.py.
