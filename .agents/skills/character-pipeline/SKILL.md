---
name: character-pipeline
description: Trabajar con personajes y animaciones de Production 2.0 de Aethernia conservando el Guerrero Tripo y el controlador existentes.
---

# Personajes de Production 2.0
Leer AGENTS.md y AI_STATE. Acotar el personaje y conservar lógica, equipo y visual desacoplados.
Guerrero privado en Assets/LocalOnly/Tripo/WarriorHuman. Clips y WarriorHumanoid.controller en Assets/23_Production2/Characters/Animation.
Reutilizar TripoWarriorPipeline.cs y WarriorAnimationAuthor.cs en Assets/03_Scripts/Editor/Characters/Production2. Leer solo el método pertinente antes de autorizar una regeneración.
Antes de sustituir modelos, .anim, controller, prefab o importador, respaldar archivos y .meta con `python Tools/aeth-local.py backup RUTA...`.
Escala 1 unidad = 1 metro. Preservar Avatar Humanoid, sockets, parámetros de Animator y vínculos de equipo existentes.
Comprobar metadatos con `assets RUTA...`. Verificar importación y animación con pruebas pertinentes de Production2Tests mediante `unity test --filter NOMBRE`.
No publicar ni copiar recursos privados. Actualizar AI_STATE separando presencia, importación y comportamiento probado.
