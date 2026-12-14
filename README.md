# Crónicas de Aethernia — Alfa 0.5.2 R7

RPG isométrico 3D de fantasía medieval con combate táctico por turnos, exploración, construcción de reino y estrategia RTS. Versión aprobada para publicar por el autor el 14 de diciembre de 2026. Unity **6000.5.8f1**, URP **17.5.0**.

## Jugar en Windows

[Descargar el juego 0.5.2 R7](https://github.com/MathiasMerino/RPGRTS/releases/tag/v0.5.2-r7). Extraer el ZIP completo y abrir `Aethernia.exe`; conservar `Aethernia_Data` y las demás carpetas junto al ejecutable. No requiere instalar Unity. No incluye partidas personales.

Esta revisión incorpora la mochila de **64 objetos**, espacio independiente para objetos de misión, cobro del convoy con mochila llena, corrección de la elección del convoy y mejoras de colisiones en las escenas. Mantiene personajes Tripo, campaña, audio, misiones, construcción, economía, RPG/RTS y guardado anteriores. Las partidas anteriores se pueden cargar con R7; las nuevas partidas con más de ocho objetos necesitan esta revisión.

## Abrir el proyecto en Unity

1. Clonar con Git y Git LFS: `git clone https://github.com/MathiasMerino/RPGRTS.git`; dentro de la carpeta ejecutar `git lfs pull`.
2. Seguir [Dependencias externas de la versión R7](Docs/DEPENDENCIAS_EXTERNAS_R7.md). El repositorio público conserva código, escenas, personajes Tripo, audio, materiales propios y GUID; los originales de Asset Store sujetos a licencia propia se recuperan por separado. **El clon por sí solo no incluye esos recursos de terceros.** El ejecutable sí contiene la experiencia jugable completa.
3. Ejecutar `python Tools/PublishR7/prepare_clone.py --apply` antes de abrir por primera vez. Solo elimina del manifiesto del clon la dependencia opcional del puente de Editor Tripo si su ruta local no existe; respalda ambos manifiestos. El puente no es necesario para jugar ni para los personajes ya importados.
4. Añadir **ProyectoRPGRTS/** a Unity Hub y abrir con la versión indicada. Esperar importación y restauración de paquetes.
5. Abrir **Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity** y pulsar Play; también está el menú **Tools > Aethernia > Open Main Scene**. Usar el perfil Windows de esta entrega si se va a compilar. No ejecutar generadores de escenas para abrirla.

La prueba HD-2D y las escenas históricas se conservan como auxiliares: el juego principal sigue siendo 3D. `main` contiene esta versión aprobada y `dev` queda sincronizada como base de desarrollo. Se conservó todo el historial sin forzar ni eliminar ramas anteriores.

## Validación registrada

Inventario R7: 48 comprobaciones en Editor con ambas decisiones del convoy mediante clic real, siete pruebas NUnit dirigidas, Windows Core55/Preparation49/guía y 205 comprobaciones del ejecutable portátil con inventario64 más misión. Compilación Windows: cero errores y dos avisos AudioDirector preexistentes. ZIP verificado mediante CRC y SHA de184 archivos. Las pruebas usan copias y conservan las partidas originales.

La aprobación del autor para publicación no sustituye pruebas de todo el recorrido II–V, revisión de FPS/audio ni corrección de todas las incidencias históricas. Consultar [Inventario64](Docs/INVENTARIO_64.md), [colisiones](Docs/COLISIONES_TODAS_ESCENAS_02.md), [entrega V12.2](Docs/ENTREGA_V122.md) y [estado operativo](Docs/AI_STATE.md).

[Documentación](Docs/README.md) · [Checklist](CHECKLIST.md) · [Historial de implementación](Docs/REGISTRO_V112.md) · [Guía de publicación R7](Docs/PUBLICACION_R7.md).

No se publican cachés Unity, credenciales, partidas personales, respaldos, instalaciones de herramientas, exportaciones originales duplicadas ni experimentos privados de Meshy. Estos archivos permanecen localmente. Los derechos de los recursos de terceros se mantienen bajo sus respectivas licencias; esta publicación no concede una licencia general de redistribución sobre ellos.
