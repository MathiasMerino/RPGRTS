# Aethernia — FullPower26, 26 de noviembre de 2026
Trabajo local en Desktop/PROYECTO GAME. Sin Git ni publicaciones. Escenas anteriores, humanos Tripo, ZIP y sistemas conservados.

## Resultado implementado
- Carreta: el autor deshabilitaba explícitamente collider y obstacle. Activados en MAIN y corregido el autor sin regenerar la escena. La regresión descubrió además un marcador de misión interior: Chapter01Flow usa ahora un acceso lateral serializado, manteniendo condiciones/recompensas.
- Molino: pieza incorrecta conservada/desactivada; prefab original modular con torre3.4m, puerta1.05×2m, cubierta, velas y camino texturado. Reubicado en(14,0,-19), Nav privado y acceso de misión. Caras invertidas corregidas; cubierta de arcilla PBR compartida con UV propios.
- RTS: barra de formación inferior, selección visible y acciones anteriores conservadas; sin solapamiento con acciones del héroe a1920/1366. Foco inicial del héroe y mensajes que distinguen suelo ausente, obstáculo y ruta incompleta. Despliegue bloqueado conserva héroe/modo/mundo.
- NPC: tres guardias con derivado nuevo; reclutador con VillagerMan. Visuales anteriores desactivados/conservados; IDs, lógica, colliders y misiones permanecen.

## Personajes
Siete FBX y prefabs derivados mediante Blender: elfo/enano×Guerrero/Monje/Mago y guardia humano. No son generaciones nuevas de Tripo ni personajes finales aprobados.
Cambian proporciones y reposo del esqueleto junto con la malla; se añaden orejas cortas, barbas volumétricas, casco, coleto y broquel. Se reutilizan UV, pesos, materiales PBR y perfil Humanoid. No se duplica equipo.
Catálogo privado de MAIN, selección y factory consultan raza/clase; originales y fallback humano conservados. El marcador RacialVisualIdentity evita escalar dos veces. Colliders/reglas de personaje anteriores permanecen.
Elfos1.881–1.915m y18,559–19,809triángulos; enanos1.350m y19,375–20,625triángulos. Conteos por modelo/material/avatar en Logs/VisibleFix26/final-state.json.
Blender4.5.17 LTS portable oficial con SHA verificado en LocalTools/Blender/verified.json. Store5.3 denegó ejecución directa. Studio no automatizable por módulo CUA ausente;0créditos gastados, saldo del usuario sin verificar.

## Pruebas reales
- NUnit actual: CapítuloI4/4, construcción1/1 y TacticalCombatIntegration3/3. Esta última incluye escena heredada; no se presenta como una regresión global de MAIN.
- Primer lote de CapítuloI1/4: destino de misión dentro del carro bloqueado. Tras corregir wagonApproach,4/4, conservando el fallo inicial en el registro.
- MAIN en Play: carreta con movimiento directo y clic, interacción; molino/Nav/materiales; rigsNPC; preparaciónRTS/órdenes/llegada/formación; no solapamiento y guardar/cargar.
- Seis variantes raciales: selección real, Walk/Run/llegada, guardar/cargar, enemigo seleccionado, acercamiento táctico y ataque aceptado. No se probaron seis campañas completas con esas variantes.
- 147 muestras finales: siete modelos×siete mociones×tres tiempos, sin NaN/explosiones y con alturaIdle/suelo verificados. El piloto élfico deformado se detectó visualmente y se corrigió antes de integrar la entrega.
- Capturas auténticas1920×1080 y1366×768 y renders del selector en [galería local](FULLPOWER26_CAPTURAS.html). No equivalen a aprobación artística humana.
- Build final Builds/Aethernia_FullPower26_R4/CronicasDeAethernia.exe: Succeeded,0errores/2avisos antiguos AudioDirector.cs:64 por FindFirstObjectByType. Dos escenas correctas en perfil Windows,797,175,391bytes. Primer build2774.7s de shaders; R4 con caché37.0s; tiempo de build no es FPS.

## Revisar dentro de Unity
Abrir Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity, o Tools > Aethernia > Open Chapter I Gameplay, y pulsar Play.
Nueva partida permite elegir raza/clase; WASD/E para explorar/interactuar. Ver carro junto al cargamento, guardias y molino oriental; construir conB en el territorio propio. En RTS, barra de formación abajo a la izquierda.
Recursos nuevos: Assets/LocalOnly/Tripo/DerivedRaces26 y Assets/Art/Environments/Aethernia/VisibleFix26. QA/scripts en Tools/VisibleFix26; pruebas JSON/logs/partidas privadas en ProyectoRPGRTS/Logs/VisibleFix26.
Respaldos recuperables por etapas en LocalBackups/20261126T*-manual-*. Cada manifiesto conserva archivos afectados y.meta/SHA. No repetir las autorías que README marca como aplicadas.

## Pendientes y dirección artística
La referencia se traduce en identidad racial/siluetas y lectura de órdenes. Es una interpretación de los principios de [creación de personajes de Larian](https://baldursgate3.game/news/community-update-8-character-creation_9) y de [claridad y actualizaciones de AoEIV](https://www.ageofempires.com/news/age-of-empires-iv-winter2021-update/), sin copiar sus recursos o interfaces.
El resultado todavía no alcanza el acabado de BG3. Faltan rostros y retratos raciales propios, equipo y animaciones específicos por clase, transición fina de caminos/vegetación y aprobación humana. Los seis derivados quedan reemplazables.
Balance históricoMonje56/57, regresión general nueva, sesiones largas y rendimiento Windows siguen abiertos hasta evidencia específica. Los contadores geométricos no acreditan FPS ni optimización.

## Cierre Windows y correcciones de validación
R4:8procesos funcionales PASS: partida nueva con CapítuloI/construcción/producción/RPG/RTS/ruinas/guardado, reapertura en otro proceso y seis continuaciones raciales desde fixtures del Editor. Estas seis verifican candidatoFBX, AvatarHumanoid, shader soportado, altura animada e identidad/inventario/edificios/tropas/estado; no son seis campañas completas.
El Avatar derivado copiaba la escala interna1.84 del importador humano: el modelo se encogía al animar. Se reconstruyeron7Avatars con metadatos propios y mapeo público original; imágenes y muestras finales actualizadas. No se compensó con una escala artificial del actor.
NativeR1 falló en teclado virtual sin foco: QA ahora establece explícitamente teclado actual/estado por actualización y restaura configuración. R2/R3 completaron campaña Windows. R3Monje élfico falló al medir pose de importación en ventana oculta; R4 fuerza AlwaysAnimate/updateWhenOffscreen únicamente durante inspección, comprueba controlador real y restaura culling. Todos esos resultados anteriores permanecen en Logs/VisibleFix26.
No hay FPSWindows medidos: ventana oculta produjo0frames automáticos; capturas fuera de pantalla no se presentan como rendimiento. Galería y métricas son evidencia técnica; aprobación visual humana pendiente.
Resumen legible por herramientas y SHA del ejecutable en Logs/VisibleFix26/delivery-proof.json. Native Resume inicial con ExitCode no disponible se distingue del resultado propio PASS; las continuaciones raciales posteriores registran código0 cuando el manejador del proceso lo permite.
MAIN queda abierta, limpia, detenida, sin scripts ausentes; autoTick y overridebackground restaurados. Sin Git, sin compras ni publicación.
