# Tripo — seis personajes Aethernia 2.1
Confirmación del usuario: elfo y enano × Guerrero/Mago/Monje. Aldea inicial mayormente humana; aldeanos élficos/enanos para bases propias, sin generar extras antes de validar estos seis.
## Bloqueo real y acción manual
El Editor tiene Bridge instalado y servidor abierto; al inspeccionarlo no había cliente Studio conectado. El control gráfico antiguo falló por pipe nativo y el nuevo no encontró @oai/sky. No se generaron modelos ni se gastaron créditos desde esta tarea.
En Edge, abre Tripo Studio con tu sesión y reconecta únicamente Unity en DCC Bridge. Comprueba el saldo visible y el precio TOTAL de cada modelo, incluyendo texturas, rig y exportación. El dato ~1580 procede del usuario; no está verificado. Reserva aproximadamente 10%; con 1580 serían 158 de reserva y 1422 como máximo para TODO el lote. No comprar créditos.
Genera primero una sola variante, valida la exportación riggeada y transfiérela a Unity antes de gastar en las otras cinco. Conservar originales y ZIP fuera de Assets; no sobrescribir los humanos actuales. No hay seis prefabs nuevos ni animaciones nuevas aprobadas.
## Texto común para las seis generaciones
Original male adult playable character, full body, neutral symmetric A-pose, arms clearly separated from torso, legs slightly apart, flat planted feet, visible joints, clean readable silhouette, stylized realistic medieval dark fantasy RPG, hand-painted detailed PBR fabrics/leather/metal, coherent with warm isometric 3D medieval village, restrained colors, believable anatomy, no anime, no huge cape, no long scarf, no particles, no base, no extra limbs, no intersecting equipment. Humanoid rig compatible with Unity retargeting; separate equipment where supported. Moderate mesh density suitable for several RTS units; avoid unnecessary 4K maps.
## Variante por generación
| Variante | Añadir al texto común |
|---|---|
| Elfo Guerrero | Tall elegant elf, pointed ears, practical fitted steel and dark brown leather armor, muted forest-green tabard, sword and compact shield separate from body, restrained leaf-shaped ornament. |
| Elfo Mago | Slender elf, pointed ears, layered charcoal and muted sage robes split for locomotion, short shoulder mantle, discreet bronze arcane fittings, separate simple wooden staff and belt spellbook, hands clear. |
| Elfo Monje | Athletic agile elf, pointed ears, asymmetric ochre and moss-green wraps across one shoulder, partial bare torso, wide functional trousers, forearm and calf wraps, light reinforced sandals, unarmed open hands. |
| Enano Guerrero | Stocky adult dwarf, broad chest, short powerful limbs, visible knees and elbows, compact beard away from torso, functional steel and worn leather armor, muted burgundy accents, separate sword and compact shield. |
| Enano Mago | Stocky dwarf with readable short legs, compact trimmed beard, charcoal and muted blue layered knee-length robes, broad belt with component pouches, bronze details, separate staff and grimoire, no robe covering feet. |
| Enano Monje | Compact muscular dwarf, shaved head and short beard, asymmetric burnt-orange and beige cloth, partial bare torso, loose cropped trousers, wrapped hands and calves, flexible footwear, unarmed hands, visible joints. |
## Control de recepción
Usar character-pipeline; validar FBX/texturas originales, escala en metros, huesos y Humanoid Avatar válido, materiales URP y deformaciones Idle/Walk/Run/Attack/Guard/Hit/Death. No forzar un Avatar inválido.
La selección actual conserva IDs elf/dwarf y las tres clases. Sus escalados visuales existentes siguen siendo provisionales: no equivalen a modelos élficos/enanos finales. Al integrar un modelo racial real se debe aplicar la escala racial una sola vez; no reducir dos veces el enano ni cambiar el collider/controlador del actor.
Crear prefabs independientes después de pasar el contrato visual, sin lógica/colisiones dentro del visual. Reutilizar controladores y sockets existentes. Inspeccionar accesorios antes de duplicarlos. Después, validar selección y guardar/cargar las seis combinaciones.
