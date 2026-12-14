# Character V6 — piloto Orco y corrección de calidad
2026-11-29. Hito técnico local; **tandas pausadas y aprobación artística humana pendiente**. Sin Git ni compras.
## Resultado
- Una sola generación corporal nueva tras la directiva: ORC_Warrior desde la referencia más reciente, sin armas.
- Original:950.724tri; candidato:70.000tri/34.978vértices en Blender,1,98m. Original/ZIP y fuentes preservados.
- Blender: reducción triangular conservando UV, shrinkwrap y baking seleccionado→activo de BaseColor/Metallic/Roughness/Normal4K y AO2K mediante CUDA. No se declara retopología quad.
- 8491muestras de superficie: errorp95=0,787mm, máximo1,477mm; no es una medición exhaustiva de Hausdorff ni sustituye la revisión visual.
- Rig:67huesos,54correspondencias Humanoid,0vértices sin pesos y máximo4influencias. UV restauradas en70.000caras después de cuantización de exportación; firma igual a fuente redondeada a4decimales.
- Espada y escudo existentes reutilizados como objetos independientes. El cuerpo no contiene armas. Arte definitivo del equipo no se generó en esta tanda.
- Materiales URP compartidos:mapas preservados; multiplicador de smoothness0,65 y AO0,35 reducen brillo excesivo sin pintar la textura. Mapas/materiales originales disponibles para comparar.
## Dónde se perdía detalle
| Etapa | Evidencia y corrección |
|---|---|
| Referencia | Se conservó el original del Orco sin editar; nueve referencias identificadas, PM-3 es Elfo Guerrero. |
| Generación anterior | Elfo96.052tri, calidad estándar; nuevo Orco H3.1 detailed con1Msolicitados. La generación limita el detalle antes de cualquier optimización. |
| Reducción anterior | Elfo pasó a35k(-63,56%) sin bake geométrico. El nuevo piloto conserva high y transfiere detalle antes de riggear. |
| Texturas | Elfo2K; nuevo piloto4K, UV y colores de datos comprobados. La normal nueva proviene del high, además de las normales originales del material. |
| Rig/export | Se corrigieron MIME de subida, cuantizaciónUV y eje del bind que producía brazos elevados. Ninguno exigió otra generación. |
| Visualización | Preview anterior recortaba por DPI125% y estaba sobreiluminado. Se usa EndStaticPreview completo; iluminación y cámara comunes. |
- [H3.5 está disponible en Studio Web](https://www.tripo3d.ai/product-doc/ai-3d-models/h-series-hd-model), pero no figura en el enum del MCP conectado. Este sí admite H3.1 detailed, imagen/multivista, PBR y2K/4K. Contrato guardado en Tools/CharacterV6/mcp-capabilities-snapshot.json; no se usó API comercial.
- Solo había una vista consistente del Orco; no se mezclaron imágenes de otras clases ni se inventaron vistas como evidencia real.
## Pruebas ejecutadas
- 113comprobaciones dirigidas finales:contrato visual, Avatar, equipo y13muestras de siete clips; nueve renders Unity. No son113pruebas NUnit ni aprobación artística.
- 28comprobaciones Play en MAIN con catálogo clonado y slot privado:nueva partida Orco/Guerrero, Idle con manos bajo hombros, navegación/gait, selección y acción RPG aceptada, RTS iniciado, equipo único, guardar/cargar y AudioDirector único. No victoria ni campaña completa.
- 7comprobaciones de la escena de revisión en Play, con tres capturas reales Idle/carrera/ataque, cámara y rótulos corregidos.
- 12contratos de personajes activos anteriores válidos, sin publicar el candidato. MAIN/Production2/catálogo iguales por SHA256 antes/después de staging/QA; cero scripts perdidos en revisión.
- Metadatos por alcance:58entradas/29GUID/4ModelImporter/11TextureImporter,0problemas;15referencias externas al alcance no son ausencias. No auditoría global.
- Compilación actual Unity sin errores; scripts de la última validación compilaron sin diagnósticos. Sin suite global, build Windows ni FPS de una batalla larga.
- Historial preservado:Quadriflow detenido tras>15min; error de slicing del arnés corregido; importación rechazada por MIME corregida; UV y bind rechazados antes de la variante final; primeras capturas recortadas/rótulos superpuestos. Los113checks iniciales de finitud NO validaban la postura incorrecta.
## Créditos
- Este Orco:≈55generación detallada4K/PBR +20rig=75créditos documentales. Una generación y cero regeneraciones.
- Antes de la pausa:Elfo Mago y su bastón≈85documentales. Total V6≈160; separado del MasterV5anterior.15registros:14tareas exitosas y1rechazo de argumentos conservado.
- Importación/exportación se registran según reglas documentales de no-crédito; cuotas y cargos reales no consultables. Saldo1240comunicado por el usuario era previo, no saldo vivo. Ninguna compra.
## Para revisar
- Escena:Assets/LocalOnly/Tripo/CharacterV6/QualityPilot/CharacterV6_QualityReview.unity. Abrir y Play a16:9: originalhigh / optimizado+bake / HumanoidIdle. Scene View permite orbitar y acercar; no es una escena RPG.
- Prefab candidato:OrcWarrior/ORC_Warrior_Equipped_Forward_Candidate.prefab. El bind anterior está marcado QA_REJECTED, conservado.
- Juego original:Tools > Aethernia > Open Chapter I Gameplay. No se cambió su selección normal, guardado ni escenas.
- [Galería auténtica y comparación deslizante](CHARACTER_V6_QUALITY_REVIEW.html). JSON detallados en ProyectoRPGRTS/Logs/CharacterV6.
## Pendientes
- Agacharse no verificado: la biblioteca reutilizada contiene Idle/Walk/Run/Attack/Block/Hit/Defeat y giros, pero no un clip de agacharse. Caer se comprobó con Defeat; no se presenta como una caída física ni se inventó una animación.
- Cierre confirmado: escena de revisión abierta, sin cambios sin guardar y fuera de Play; autoTick y ejecución en segundo plano restaurados a false.
- Revisión humana de parecido facial, barba/cabello, dedos, cuero/fur, penetraciones y calidad isométrica. La referencia 2D tiene microdetalle que todavía no se declara reproducido por completo.
- Quadriflow no produjo una salida verificable; el candidato utiliza reducción triangular, no loops quad reconstruidos. Revisar topología/pesos y LOD/perfilado antes de escalar la producción.
- No reemplazar personajes ni reanudar tandas hasta aceptar el piloto. Las mejoras de mundo/NPC y magos antiguos del MasterV5 siguen fuera de este hito.
