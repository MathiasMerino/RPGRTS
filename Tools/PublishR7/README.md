# Publicación R7

La autorización expresa del autor para esta entrega permite Git/publicación. No extiende esa autorización a compras, modelos nuevos, partidas personales, recursos externos sin licencia, force ni eliminación de ramas.

prepare.py es una preparación puntual ya ejecutada: no repetir sobre un índice avanzado. verify_local.py verifica los24 archivos fuente/meta deR7, las23 partidas protegidas, el ZIP renombrado y patrones de credenciales; escribe la documentación preparatoria, por lo que no debe repetirse tras cerrar la publicación.

prepare_clone.py prepara otro clon sin el puente opcional de Editor situado en Downloads del autor. Por defecto no escribe; --apply respalda manifiestos yquita la dependencia solo cuando falta. restore_external.py comprueba/copia únicamente recursos de una copia autorizada cuyoSHA coincide conel manifiesto; nunca sustituye archivos diferentes. La prueba de preparación se realizó enuna carpeta aislada deLocalBackups y no sobre el proyecto real.

github_release.py usa Git Credential Manager enmemoria, sin escribir credenciales. prepare requiere main/dev sincronizadas conHEAD, sube el ZIP ySHA256SUMS auna Release borrador ycompara digest/tamaño devueltos porGitHub. publish exige main/dev/tag enHEAD antes dehacer pública laRelease. verify comprueba elestado publicado. No sobrescribe assets ni tags diferentes. Recibos locales excluidos enProyectoRPGRTS/Logs/PublishR7.

La transferencia se inició mediante push atómico deHEAD a main/dev, conservando los padres anteriores. No se eliminan ramas/PR históricos ni se reescribe historia; losdosFBX grandes nuevos usanLFS. La actualización de documentación posterior conserva el mismo código aprobado yse etiqueta v0.5.2-r7. No ejecutar una build ni regenerar escenas para publicar elZIP existente.
