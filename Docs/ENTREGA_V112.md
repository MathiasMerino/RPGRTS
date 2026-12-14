# V11.2 R2 — entrega candidata 0.4.3
La pista bloqueada queda corregida en la escena principal. V11.2 continúa en desarrollo.

## Cambios comprobados
- Guía/cajón/encuentro de Ecos: combate real, salida, premio único y continuidad al III.
- Acercarse y guardianes rodean obstáculos mediante NavMesh/LOS; coste y casillas conservados.
- Muros/pivotes de3escenas ajustados; pared oculta conserva base visible. Sin borrar física ni NavMesh.
- Centro: preparación con coste/grupo/confirmación/cancelar; botón antiguo conservado.
- Inventario: acciones por tipo, figura ampliada y estudio neutro; triángulo provisional sustituido por tienda real.
- Bolsa llena al recibir mensaje III: aviso y acceso a Inventario; no omite requisitos.

## Evidencia
| Alcance | Resultado real | Límite |
|---|---|---|
| Compilación R2 | 0errores/2avisos AudioDirector heredados | No se reconstruyó audio |
| NUnit suministros | 3/3 | Pruebas de reglas; no validación visual |
| Windows partida actual | pista39, UI30, navegación30; driver62 con3clases nuevas Lv2 | Comandos nativos automatizados |
| Regresión Windows R2 | 193/193 raw y193/193 extraído | Mismo conjunto en dos procesos |
| Compatibilidad botón antiguo | 5comprobaciones | Regla antigua clonada y vista ausente; no todas las escenas antiguas |
| Aventura nueva completa I | Guerrero humano Lv4,6misiones,2RPG,3edificios,producción,2reclutas,RTS,ruinas | Editor, semilla42; coroutine externa, no NUnitPASS |
| Continuación actual III | campamento/arco/convoy; victoria, decisión, botín y reload | Editor; asalto RTS III aún no repetido en esta copia |
| Protección |18originales/selector SHA yZIP0.4.2 SHA intactos | Ninguna copia QA seleccionada para el usuario |
| Paquete |x64,CRC y211archivos SHA; arranque extraído193PASS | Sin certificación humana/FPS |

## Abrir y revisar
Escena: `Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity`; menú Tools > Aethernia > Open Main Scene.
En Play: carga tu partida; vuelve al cajón sellado y pulsa Resolver encuentro. Mover muestra casillas; clic derecho elige destino.
Centro del campamento → Preparar expedición: revisar grupo/coste; cancelar no paga. Casa → Descansar para aliados estabilizados.
Bolsa llena: vende una pieza sin equipar en el campamento o usa una ración si estás herido; vuelve al explorador.
Build: `Builds/AetherniaAlpha043R2Windows/Aethernia.exe`.
ZIP: `Builds/Aethernia-Alfa-0.4.3-V11.2-R2-Windows-x64.zip` (942532926bytes).
SHA256: `7869dd2a23d4b09890fbb8d04115c86b4faf9cccac87b07aff38e1eebb9f380a`.
Capturas auténticas: [CAPTURAS_V112.md](CAPTURAS_V112.md). Recibos: `ProyectoRPGRTS/Logs/Refinement112`.

## Pendientes
Más acabado de asentamiento/entorno, revisión de otras salas, iconos/acciones avanzadas y profundidad de habilidades/misiones/monedas.
Hay23misiones existentes (18principales/5opcionales); el catálogo no demuestra un recorrido completo nuevo de las23.
Conservar los fallos iniciales: guía antigua,67rondas de Acercarse, bolsa llena y adaptadores. La causa del runner fue un diálogo enbatch por escena sucia.
La revisión humana, teclado físico, rendimiento interactivo y las ampliaciones pendientes de V11.1 siguen abiertos.

## R3 — 8 diciembre, candidata0.4.4
Corregido el bloqueo del Centro1: ahora ofrece Mejorar sin retirar sus6acciones; Defensa indica reino, edificios, guardias, empalizada y costes nativos. El resumen K orienta al capítuloIII.
Caminos de entrada a7accesos de base:1renderer/2880triángulos, material y normales existentes, bordes difuminados; sin colisiones, cambios de NavMesh ni campos de guardado. Primer acabado geométrico rechazado y conservado en capturas.
NUnit de orientación3/3. Editor:44checks del ascenso/asaltoreal/informe;41de caminos incluyendo20sondas de construcción;50del GuardiánIII, recompensa única yreload→IV. Semilla42 ystagingdeinteracciones porNavMesh; no concede hechos/PV/victorias artificiales.
0.4.4:build0errores/2avisos heredadosAudioDirector. Windows gráficos:asalto44,caminos41;pista39,UI30,navegación31,driver62con3clasesnuevas;regresión193/193. No sumar estos recorridos como pruebas distintas por repetirse en Editor/Player.
Build: Builds/AetherniaAlpha044Windows/Aethernia.exe. Recibos/capturas: ProyectoRPGRTS/Logs/Refinement112R3. ZIP yprueba extraída aún en curso; revisión humana/FPS/expansión completa pendientes.

Actualización finalR3:ZIP942553470bytes,SHAae48aaf86729d1cc248e14412ac249bcb1c6a3473504db880fe335c4c9830fd8;CRC/x64/211SHA yportable193PASS. MAINdetenida/limpia;18originales yR2ZIP intactos.
P1abierto: muerte permanente deIlan enGuardiánIIIcopiado impidepatrullaIV sinotrocompañero. IV briefing,producciónfísica,entrenamiento yentregasíprobados; combateIVnoactivado. Relevo RPGpendiente, sinresurrección ni modificación deloriginal.
