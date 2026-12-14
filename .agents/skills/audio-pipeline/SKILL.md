---
name: audio-pipeline
description: Integrar y validar audio local de Aethernia reutilizando AudioDirector, la biblioteca OGG y el mixer de Production 2.0.
---

# Audio de Production 2.0
Leer AGENTS.md y AI_STATE. Reutilizar Assets/03_Scripts/Runtime/Audio/AudioDirector.cs y Assets/23_Production2/Audio.
Consultar AudioLibrary y el mixer existente solo según la modificación. Tools/Generate-P2Audio.py es autoría, no arranque.
Respaldar clips, biblioteca, mixer y .meta antes de reemplazarlos mediante `python Tools/aeth-local.py backup RUTA...`.
Mantener canales, mezcla, prioridades y suscripciones existentes. No generar o descargar sonidos sin necesidad del encargo.
Usar `assets RUTA...` para metadatos y las pruebas de audio pertinentes de Production2Tests para importación y referencias.
Audición y mezcla requieren comprobación real en Unity. No afirmar que suena bien por compilar o existir un OGG.
Registrar resultados y límites en AI_STATE. No iniciar otro Unity sobre el proyecto abierto.
