# V11 — candidata local, 2026-12-04
Escena principal: `Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity`.
Abrir mediante `Tools > Aethernia > Open Main Scene` y pulsar Play.

Implementado: menú/pausa/preview; campamento físico y descanso; Mover, derribos y Auxiliar;
árboles pasivos; mercado manual, mina finita con trabajadores, Elia; botín señalizado;
compañeros con retratos; casa defectuosa sustituida visualmente conservando su original.
RPG/RTS, personajes, animaciones, cripta, misiones y guardado anteriores reutilizados.

Pruebas dirigidas separadas (no sumar como regresión global): `{"front": 35, "camp": 30, "group": 21, "integration": 23, "visual": 38, "mine": 24, "shop": 22, "companions": 28, "notice": 15}`.
NUnit rescate/economía18/18. Cadena nueva I–V Guerrero enano PASS; IV/V1/1 nativa.
`continuous-final.json` enlaza los guardados con SHA. Warps QA, semillas y órdenes automatizadas;
sin recursos, hechos, salud ni victorias fabricadas en esa ruta.
Los fixtures de descanso/auxilio/botín/notices están expresamente descritos en sus reportes.
Metadatos del alcance:30entradas/15GUID,sin problemas; importación real comprobada en Editor.

Build: `Succeeded`, errores `0`,
avisos `2`. Ejecutable `Builds/AetherniaAlpha04Windows/Aethernia.exe`.
Prueba nativa Windows: `193` comprobaciones aprobadas.
Prueba del ZIP extraído en otra carpeta: `193` comprobaciones aprobadas.
ZIP: `PASS`. Detalle, SHA y manifiesto: `Logs/Refinement11/release-package.json`.
V10 y sus ZIP conservados. Históricos QA prestados para IV/V restaurados byte a byte.

Revisión: ver galería `V11_REVIEW.html`. Probar Esc real, crear/girar personaje, acampar desde I,
colocar y cancelar, descansar, Mover/Auxiliar, reserva y rol de Ilan, Taller/Cuartel,
mina/trabajador/entrega y persistencia, compras en Elia, comercio y talentos.
Pendientes: teclado físico/foco, rendimiento interactivo, balance de otras clases y rutas,
aceptación artística, iconos y profundidad de talentos/acciones propias de aliados.
No presentar esta candidata como toda V11 terminada ni calidad artística final.
Sin Git, nuevas generaciones Tripo, compras, modelos sustituidos o escenas originales regeneradas.
