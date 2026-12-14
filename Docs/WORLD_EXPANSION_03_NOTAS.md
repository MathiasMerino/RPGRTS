# World Expansion 03 — decisiones verificables
## A · Ruinas
El diagnóstico detectó la reserva oriental visual de Tripo sobre las Ruinas: altura renderizada 0,92–1,07 m, collider desactivado. Suelo físico 0 m, NavMesh 0,05 m y pies del Guerrero 0,20 m.
No es una razón para elevar el personaje ni modificar su rig.
La copia corregida del terreno abre solamente el interior del suelo existente de las Ruinas. La instancia de campaña usa esa copia de forma reversible; alturas, terreno fuente, NavMesh y colisiones no cambian.
Se usa TerrainData.SetHoles, con superficie true y abertura false, según [Unity](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/TerrainData.SetHoles.html).
Datos y evidencia en Logs/WorldExpansion03. La inspección visual y pruebas posteriores determinan aceptación; todavía no declarar A cerrado.

A aprobado: Unity 2/2, tres clases caminan y cargan con pies visibles, terreno fuente/meta intactos y regresión de construcción. Capturas ground-before/after en Logs/WorldExpansion03; se inspeccionó la comparación. El estado anterior de KE02-VIS se conserva como historial de la incidencia resuelta.

## B · ampliación en curso
Seis habilidades adicionales usan las acciones/foco/daño originales: Guardia defensiva, Grito de guerra, Runa de inmovilización, Explosión elemental, Paso veloz y Disciplina interior. Coste por encuentro y reutilización por rondas; técnicas anteriores conservadas. B1: 7/7 (block-B-skills-results.xml); primera prueba de escena falló por cambiar clase con combate abierto y se corrigió su montaje.
Equipo de compañeros consume unidades reales de la bolsa, reserva el ejemplar equipado por el héroe y devuelve equipo al retirarlo. Arco solo para arquero, protección real, órdenes y categorías de inventario. B2: cinco pruebas de lógica aprobadas; recorrido completo aún en validación. Los fallos de reclutamiento sin Centro y cierre del encuentro se conservan; no declarar B terminado.
Siguientes decisiones de implementación: arquetipos y jefe sobre GroupTurnSequence/TurnEncounter y DungeonExpedition; formaciones y oleadas sobre RtsKingdomDefense; mapa de tres regiones reales, cinco puntos, cuatro misiones CIII con elección exclusiva. Recompensas por hechos y límite de tres repeticiones; estado numérico aditivo Campaign03. No reconstruir gestores.

B2 final: 5/5 puras y recorrido 1/1 (block-B-companions-final-results.xml). Arco/chaleco, mantener/seguir/reagrupar, viaje, carga y victoria con 22 acciones de compañeros; héroe terminó con 12 PV. El bot descansa de verdad y espera llegadas completas. No se cambiaron estadísticas para aprobar el encuentro. B3 implementado y en validación: percepción acotada, tres arquetipos, acorazado con preparación y guardián de dos fases con señal evitable. Pendiente integración narrativa CIII.

B3: 5/5, patrulla, resistente/arquero y jefe real con dos fases. Guerrero 1 PV sin esquivar: riesgo de balance abierto.
C: 3/3. Doctrinas modifican entregas y tiempos nuevos; formaciones/patrulla; asalto real de dos oleadas, pérdida/reintento. Victoria: 28 PV, Centro 6/6, tres guardias. XML block-C-results.xml. La segunda oleada permanece inactiva y no atacable hasta despejar la primera.

EF final: 7/7 con compañeros cercanos/acciones reales y tres clases. Regresión 57: 56 PASS, Monje defensa Capítulo I FAIL (PV 0, un enemigo, Centro 6/6; checkpoint previo 16 PV). Se conserva regression-initial-results.xml; aislado con código y aserciones iguales en curso. No declarar regresión global aprobada ni causa confirmada.

Cierre 2026-11-23: original Monje 0/1 repite la derrota con 16 PV. Preparación QA por inventario real (dos raciones, 24 PV) y mismo criterio de victoria; Capítulo I posterior 4/4, Monje final 8 PV/Nv4. Aviso de preparación añadido a Darien. No hubo nerf RTS ni causa de motor confirmada. Global inicial 56/57 y todos los fallos conservados. Reclutamiento de Brann tras cierre II reparado en el enrutado y verificado 1/1 junto a mapa/primera misión/carga. Guía compacta incluye límites, arte provisional y revisión humana pendiente.
