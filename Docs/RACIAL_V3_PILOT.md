# Racial V3 — piloto en desarrollo, NO fase terminada
2026-11-27 · copia Desktop · sin Git · ningún personaje humano ni escena principal sobrescrito.

## Resultado real
- Un Elfo Guerrero generado mediante Tripo Studio MCP P2, desde una guía 2D derivada de capturas reales de Guerrero/Mago/Monje. La guía no es prueba de modelo terminado.
- Generación, retopología, textura, PBR y rig remotos completados; siete tareas aceptadas contando una corrección dirigida de textura/PBR del mismo piloto. No nueve personajes.
- La retopología remota perdió rostro/orejas: resultado rechazado/conservado. Se recuperó la geometría inicial mediante reducción conservadora Blender, UV/materiales y pesos transferidos.
- Importación FBX/Humanoid válida, 67 huesos/54 asignaciones Humanoid, 4 influencias máximas y cero vértices sin peso en la base reparada.
- Avatar válido inicialmente cruzaba brazos: corregida pose T con herramienta equivalente del Editor. Su validez no constituía aprobación.
- 4.022 vértices corregidos por contaminación de pierna contraria; transferencia inicial centrada incorrectamente se corrigió antes de uso.
- Cuerpo base reparado49.713 triángulos; última prueba de cuatro paneles de cuero con grosor2,83mm54.824 triángulos. Conserva UV/PBR, pero NO supera la aceptación visual del faldón.
- Base Color4K; normales y máscara metal/smoothness importadas2K, mismos criterios URP/Lit y texturas compartidas de los humanos.
- Estilo/rostro/orejas y materiales más coherentes; faldón/cadera muestran intersecciones y mala deformación al correr y caer, peores que referencia humana. Piloto RECHAZADO para producción por ahora.
- Ocho personajes restantes y guardia adicional pendientes. No se agregó entrada al catálogo jugable ni se alteraron reglas/IDs/guardados.

## Archivos y revisión
- Escena comparativa: Assets/LocalOnly/Tripo/RacialV3/RacialV3_Review.unity. Abrir y Play para ver las cuatro referencias, no es campaña ni nueva mecánica.
- Candidato actual: Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior_Repair/ELF_Warrior_Visual.prefab.
- Primeros candidatos en Staging/ELF_Warrior quedan rechazados, conservados para diagnóstico.
- Originales/intermedios/Blender: LocalProduction/RacialV3; ledger privado de tareas y claves idempotentes en Private. No publicar URLs firmadas ni claves de carga.
- Tools/RacialV3: transporte MCP local sin turnos de agente, inspección, capturas, importación y correcciones. Las autorías con guardas YA se aplicaron: no reenviar tareas ni reejecutar generadores.
- Cola de nueve diseños: Docs/RACIAL_V3_QUEUE.json. Estado resumido: RACIAL_V3_PRODUCTION.json.
- Galería: RACIAL_V3_REVIEW.html, comparador de siete poses y captura conjunta auténtica.

## Pruebas ejecutadas y límites
- Inspección Blender de geometría/UV/pesos; FBX nativo identificado por cabecera, aunque la URL sugería GLB. Descarga Python403, transferenciaHTTP2 correcta; sin regeneración por ese fallo.
- 42 muestras de malla horneada: humano y piloto×7clips×3tiempos, finitas/escala acotada. Avance Animator0 corregido a0,02 para evaluar realmente el grafo. Esto NO aprueba la ropa.
- Poses capturadas con BakeMesh real del Animator, renderizadas en Unity para evitar desfase de GPU en PreviewRenderUtility.
- Play Mode aislado: cuatro modelos, Idle y seis estados de movimiento activos; PNG1920×1080. Fallo inicial de inicialización de fixture corregido asignando el controlador existente/estado de equipo explícitamente.
- Un fallo de conexión durante recarga Play se comprobó antes de repetir; no hubo generación duplicada.
- Production2Tests.PrivateWarriorPrefabHonoursContractSocketsAndEquipment1/1; compila sin errores.
- Metadatos del candidato/escena:22entradas/11GUID, sin incidencias estáticas. No es prueba de gameplay.
- No se ejecutó nueva regresión de navegación/RPG/RTS/guardar: el piloto no está integrado. No nueva build Windows ni FPS, ni aprobación artística humana.
- La incidencia histórica de perfil activo de Production2 y balance del Monje sigue abierta.

## Créditos y siguiente paso
El MCP no devuelve saldo ni cargos: consumo real NO VERIFICADO; no afirmar cero ni descontar estimaciones de900.
Una generación de personaje, sin regeneraciones de personaje: tareas siguientes trabajan sobre él. Una corrección de textura/PBR estuvo justificada por pérdida de identidad.
Tu instrucción limita producción al piloto si saldo/costes no son verificables. No lanzar las otras ocho generaciones; validar primero el piloto y después obtener autorización de tanda.
Siguiente trabajo: reconstruir/ajustar faldón y su skinning con topología limpia, conservando rostro, texturas y rig actuales; repetir siete poses y revisión Play. Solo entonces habilitar selección y probar RPG/RTS/persistencia.
