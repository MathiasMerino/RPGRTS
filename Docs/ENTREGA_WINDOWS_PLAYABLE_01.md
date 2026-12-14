# Windows Playable Build 01 — entrega local
2026-11-23. Ejecutable Windows generado y probado fuera de Unity. Sin Git, regeneración de escenas, nuevos capítulos ni cambios de estética.

## Ejecutar
Doble clic en **Crónicas de Aethernia**, acceso directo creado en el escritorio, o en:
C:\Users\Mathy\Desktop\PROYECTO GAME\Builds\Aethernia_Windows_Test_01\CronicasDeAethernia.exe

Conservar la carpeta completa: CronicasDeAethernia_Data, UnityPlayer.dll, MonoBleedingEdge y demás dependencias. No necesitas abrir Unity ni extraer el ZIP para usar esta copia local.
Copia portable opcional: Builds/Aethernia_Windows_Test_01.zip, con la carpeta completa. LEEME.txt y SHA256SUMS.txt incluidos.

## Configuración y escenas
| Elemento | Resultado |
|---|---|
| Editor/plataforma | Unity 6000.5.8f1, Windows x86_64, Mono, build sin Development. URP y calidades anteriores conservados. |
| Perfil | ProyectoRPGRTS/Assets/Settings/Build Profiles/Aethernia_Windows_Test_01.asset |
| Entrada, índice 0 | Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity |
| Aditiva, índice 1 | Assets/01_Scenes/01_GAMEPLAY/Aethernia_Player_Settlement_01.unity |
| Menú/selección | Menú existente integrado en Chapter I. Nueva partida, Guerrero/Mago/Monje y Continuar comprobados en el player. |
| Capítulos II/III y Ruinas | Sistemas y zonas del mundo principal; no son escenas adicionales. Persistencia avanzada comprobada; no se repitieron todos sus recorridos narrativos en Windows. |
| Experimentos | HD2D, comparaciones y escenas antiguas conservadas en el proyecto, excluidas de este perfil. |
| Pantalla | Ventana 1920×1080 como valor inicial nuevo, redimensionable; Configuración conserva opciones de resolución/pantalla completa. Preferencias anteriores respetadas. |
| Resultado final | Build Succeeded, 0 errores, 2 advertencias CS0618 existentes en AudioDirector.FindFirstObjectByType; no bloquean esta build y no se reconstruyó el audio. |

Primera build: 2179,30 s, con compilación inicial de shaders. La primera ejecución detectó que el perfil no había persistido su lista de escenas y arrancaba en Production 2.0; falló la aserción de campaña. Se corrigió con SetDirty/SaveAssetIfDirty y una precondición de escenas antes del build.
Build corregida: 85,55 s, aprovechando caché; 757.246.755 bytes según Unity. Fallo y build anteriores preservados, no presentados como aprobados: LocalBackups/WindowsPlayable01-r1-wrong-start y Logs/WindowsPlayable01/Player-20261123-200359-a69471.

## Pruebas independientes reales
Tres procesos del exe final, **3/3 aprobados**, cada uno con log, pasos, entorno y exit code 0:
1. Player-20261123-201245-99ea74: menú, tres clases con rigs válidos, entrada W del sistema WASD, E/I/C/J/M/B/K/ESC mediante Input System inyectado; foco tras paneles. Recorrido real del Capítulo I, decisiones, XP, vista previa 3D, confirmación con coordenadas de cursor mediante la API existente, costes únicos/rechazo, selección/activación de Taller, entrega física, Cuartel, entrenamiento y órdenes, victoria RTS, combate RPG del molino, cierre del capítulo, Ruinas, regreso, guardado y Continuar. Sin sembrar hechos de misión para saltar el capítulo.
2. Player-20261123-201607-d7d3a5: Continuar desde un **proceso nuevo**, usando copia de la partida anterior. Identidad, recursos/XP sin duplicados, inventario, edificios/mejoras, tropas, reino, hechos y región aditiva conservados.
3. Player-20261123-201748-931d6e: copia de una partida QA avanzada del Editor, reino 3, seis edificios y dos compañeros. Persistencia de compañeros/equipo, inventario, misiones y reino comprobada. Es una prueba de compatibilidad/carga, no un nuevo recorrido completo de capítulos II/III.

Evidencias bajo ProyectoRPGRTS/Logs/WindowsPlayable01. Ninguna prueba escribió en el slot habitual del jugador.
La ejecución inicial fallida se conserva aparte. No sumar estas pruebas como una regresión completa del videojuego.

## Capturas y rendimiento
[Galería Editor / Windows y capturas del player](GALERIA_WINDOWS_PLAYABLE_01.html).
Se revisaron capturas reales 1920×1080 de menú, aldea, Tierra Prometida, construcciones y Ruinas. La comparación de aldea usa el mismo encuadre que VWE06; poses, HUD y avisos pueden diferir. Materiales, iluminación y sombras se conservan, sin rosados observados en las capturas examinadas.
Las imágenes son renders de la cámara real del ejecutable con todos sus Canvas; no imágenes generadas ni capturas del Editor presentadas como Windows.

Medición de la ventana normal del player, sin batchmode ni lectura de píxeles durante la muestra:
- GPU: NVIDIA GeForce RTX 3050 Laptop GPU; resolución efectiva 1920×1080.
- 521 renders de cámara principal en 5,016 s: **103,86 FPS** en la vista estática de la aldea.
- Mediana de intervalo 8,22 ms; p95 21,31 ms; Unity asignada aproximadamente 330 MB.
- Pico de working set observado en el recorrido completo: 1053,8 MB; no incluye una medición de VRAM.
- Menú capturado a los 21,51 s del primer lanzamiento de la build corregida: incluye splash/carga y coste de la captura/sondeo, no una medición pura de carga de escena.
- Procesos de Continuar posteriores: aproximadamente 7,33 s cada uno para abrir, validar y cerrar; caché caliente.

No son FPS de un recorrido humano, una garantía para otros equipos ni un tiempo exclusivamente de GPU. El benchmark anterior del Editor era offscreen con readback y no permite afirmar una mejora porcentual de FPS.

## Guardados, controles y límites
El slot normal de esta versión se guarda en:
C:\Users\Mathy\AppData\LocalLow\DefaultCompany\Crónicas de Aethernia\AetherniaPrototype\chapter01-frontier-v1.json

Las pruebas usan -aetherniaSave en directorios QA únicos y opciones aisladas. No se migraron ni sobrescribieron partidas anteriores del producto ProyectoRPGRTS; permanecen en su ubicación previa.
WASD mueve; E interactúa; I/C/J abren inventario/personaje/diario; B construye en territorio; M mapa; K reino; ESC cierra/cancela. Shift + botón central orbita: no existe sprint nuevo.
Pendiente de revisión humana: teclado/ratón físicos y todas las direcciones, clics/arrastre reales, pantalla completa, audición, sesiones largas y recorridos completos de II/III con las tres clases. La automatización de ventanas computer-use no estuvo disponible (runtime Node ausente y servicio CUA sin respuesta); no se declara esa revisión como realizada.
El menú conserva textos históricos como “E19”; no se rediseñó ni se reemplazó durante esta entrega.

## Archivos y protección
WindowsPlayableBuild01.cs y perfil dedicado; defaults nuevos de DemoPreferences a 1080p; DemoPlayerCapture admite tamaño opcional conservando sus llamadas anteriores. WindowsPlayable01Probe/Route solo se activan con argumento QA; no se instalan en el juego normal.
Tools/Invoke-WindowsPlayable01.ps1 y Package-WindowsPlayable01.py reutilizables; AI_STATE/CHECKLIST/REGISTRO actualizados. Respaldos puntuales con .meta en LocalBackups.
Las escenas/modelos/animaciones, economía, misiones, guardado y URP no se reconstruyeron. Verify-VisualWorld06 conserva 52 registros históricos + una modificación autorizada anterior de escena, 102 registros HD2D y la física idéntica.
ZIP: 194 archivos, CRC PASS; SHA256 8be2e9548eb68e3103a8d8e06949ac0983285aedb2fc41908581ee81b4186d1a. Tamaño ZIP 471.918.136 bytes. Binario PE AMD64 verificado.
