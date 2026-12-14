from pathlib import Path
s=Path('Tools/Tutorial12/package_release.py').read_text(encoding='utf-8-sig').replace('Logs/Tutorial12','Logs/Tutorial121').replace('windows-build-r2.json','windows-build.json').replace('windows-r2-process.json','windows-raw-process.json').replace('0.5.0','0.5.1').replace('Aethernia_Alfa_0.5_El_Despertar_Windows.zip','Aethernia_Alfa_0.5.1_Tutorial_Contextual_Windows.zip').replace('LEEME-ALFA-0.5.txt','LEEME-ALFA-0.5.1.txt')
a=s.index("readme='''");z=s.index("'''",a+10)
s=s[:a]+'''readme=\'\'\'CRÓNICAS DE AETHERNIA — ALFA 0.5.1: TUTORIAL CONTEXTUAL
Candidata local V12.1 / Windows x64. Ejecuta Aethernia.exe conservando los archivos de esta carpeta.
Unity MAIN: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity
Para revisar el tutorial completo, crea una partida nueva. Las partidas avanzadas conservan su progreso.
WASD: caminar; clic derecho: destino; E: interactuar; I: inventario; C: personaje; M: mapa.
La primera indicación conduce a Mara. Las lecciones aparecen según el estado real y pueden omitirse o repasarse desde Ayuda.
Mostrar/Ocultar camino controla el sendero; continúa aunque la tarjeta de tutorial esté desactivada. Solo muestra rutas completas por NavMesh.
Combate: selecciona tu retrato, Mover y casilla con clic derecho, rival y Atacar; luego Fin de turno. Rechazar un destino no completa la lección.
El D20 lateral presenta la tirada nativa, con modificador y defensa. Acelerar cambia solo la presentación.
Curación: con PV incompletos y ración disponible, Inventario > Ración > Consumir. Solo una curación real con consumo completa la lección.
Construcción: B > Administración > Centro; después Producción > Granja/Taller. Vista verde/roja; clic izquierdo confirma y Esc cancela sin coste.
Selecciona el edificio construido y usa su botón real + Trabajador. La producción es automática con habitantes, insumos y espacio; puedes seguir explorando.
Espadas, báculos y escudos con montaje no validado se ocultan visualmente; equipo lógico, costes, daño y guardados se conservan. Los assets originales no se eliminan.
Pruebas automatizadas: entrada y movimiento corto, D20 real, CapítuloI/defensaRTS, Granja/cancelación/trabajador/entrega/save-load y12identidades.
No incluye guardados privados. La versión0.5.0 anterior se conserva por separado.
Límites: candidata para revisión humana del tutorial, legibilidad, mezcla de audio y comodidad. Sin certificación FPS ni recorrido nuevo completo II–V.
\'\'\''''+s[z+3:]
Path('Tools/Tutorial121/package_release.py').write_text(s,encoding='utf-8')
