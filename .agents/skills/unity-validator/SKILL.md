---
name: unity-validator
description: Validar compilación, importación y pruebas Unity de Aethernia mediante herramientas locales y filtros concretos.
---

# Validación local de Unity
Leer AGENTS.md y Docs/AI_STATE.md desde la raíz seleccionada.
Usar `python Tools/aeth-local.py info` para detectar el proyecto abierto.
Compilación bajo demanda con `python Tools/aeth-local.py unity compile`.
Pruebas con `python Tools/aeth-local.py unity test --filter NOMBRE`. Reutiliza Invoke-Production2.ps1 y comprueba XML nuevo, total y fallos.
Si Unity ocupa esta copia, usar su Test Runner o esperar su cierre. No iniciar otro editor ni forzar su cierre.
Para importación real, escoger la prueba pertinente de Production2Tests. `assets RUTA` solo comprueba archivos, importadores .meta y referencias del alcance.
Consultar `errors LOG` y `tests XML` para resúmenes acotados. Distinguir compilación, pruebas, omisiones y revisión visual.
Actualizar la sección pruebas de AI_STATE con comando, resultado y limitaciones.
