# V11.1 — diagnóstico dirigido, 2026-12-04
La última ejecución humana sí corresponde a Builds/AetherniaAlpha04Windows: Player.log identifica esa carpeta.
No se atribuye el problema a una build antigua. Application.version era0.1.0 en todas las builds; falta identificación fiable de versiones.
La escena MAIN contiene WorldV10,CampRestSystem,MineWorksites yEquipmentMerchant activos.

La partida elegida por el usuario es Guerrero elfo4,XP60,6edificios eIlan: respaldochapter01-frontier-v1.json.backup-20261204-144704394.
El archivo activo es otro Guerrero humano2,creado después;ambos originales y15archivos protegidos conSHA antes de cualquier prueba.
Prueba B:copia REAL del elfo4:carga nativa conserva identidad,XP,salud,recursos,equipo,edificios,compañero y77hechos narrativos.
Migración V11 agrega únicamente kit1 y2hechos técnicos. Ficha/árbol abren desde interfaz real. Recarga conserva kit sin duplicar.
La copia del humano2 también conserva sus datos. Evidencia56comprobaciones combinadas:Logs/Refinement111/phase0-result.json.
Prueba A:partida NUEVA termina CapI por ruta nativa;sin recursos/hechos/victorias fabricados. WarpsQA de interacción documentados.
Esto es una línea base de compatibilidad/acceso,NO validación total de V11.1.

| Función | Diagnóstico comprobado | Acción |
|---|---|---|
| Cargar partida | Su botón llama a Continue igual que Continuar:no hay selector de archivos ni acceso a respaldos | Implementar selector y copias de trabajo seguras |
| Menú/creación/pausa V11 | Conectados aMAIN ypresentes en buildV11;acabado aún rechazado por usuario | Rediseñar y probar presentación |
| Campamento | Kit migra correctamente en partida elegida;acceso mediante inventario,poco evidente | Mejorar acceso contextual y probar acciones reales |
| Árbol |9rangos pasivos conectados,no árbol profundo de técnicas activas | Integrar habilidades con comportamiento ycompatibilidad |
| Mina/mercado/Elia | Implementación V11 contextual;no se demuestra aquí cada acción sobre partida real | Pruebas B específicas pendientes |
| Subida de nivel | Cartel V11 no cumple dirección artística;reemplazo nuevo en pruebas | Medallón,recompensas,animación ycallbacks nativos |
| Guardado antiguo | La copia elegida es compatible;no se observó pérdida/reset enbaseline | Mantener originales ycomprobar resto del gameplay |

Los resultados V11 de193Windows eI–V son históricos de esa versión;no validan código nuevoV11.1.

## Actualización tras el hito 0.4.2
El archivo de aventuras ya permite abrir el respaldo del elfo4 como copia nueva. Ilan0sinmuerte explícita se recupera mediante descanso pagado;no se borra una muerte permanente. La mina presentó un atasco físico confirmado alrededor del cuartel:recuperación de evasión acotada ydos entregas verificadas enWindows. El fallo original quedó registrado. Los15guardados originales continúan byteidénticos. Versión actual0.4.2;alcances ypendientes en MATRIZ_V111.md.
