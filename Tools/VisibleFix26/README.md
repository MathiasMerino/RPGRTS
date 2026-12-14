# FullPower26 — herramientas y checkpoint
Copia exclusiva Desktop/PROYECTO GAME; sin Git.
Autoría aplicada: FixBase, Mill, MillRefine, FixRoof, IntegrateCharacters, WagonApproach. No repetir.
MillApproach/RoofMaterial: autorías ya aplicadas; camino y cubierta PBR propia. No repetir.
Blender oficial portable verificado: LocalTools/Blender/verified.json.
derive_characters.py: deriva malla y esqueleto de reposo juntos, conserva pesos/UV; originales solo lectura.
Sin argumentos no sobrescribe. --refresh-pilot es un permiso explícito de regenerar copias; respaldar FBX/.meta antes.
CorrectCharacters: reconstruye Humanoid de las seis copias y orienta siete cuerpos; no modifica originales.
ImportCharacters: autoría de prefabs, NO regenerar lo existente para arrancar el juego.
PlayCheck: prueba real de colisión, Nav, NPC, órdenes/formación y guardado; screenshots1920/1366.
CharacterCheck: seis selecciones raciales reales, desplazamiento y guardar/cargar; previews por raza.
AnimationCheck:147 muestras de deformación en siete Humanoid; no demuestra calidad artística final.
FinalState: main limpia/parada,0scripts ausentes, catálogo/triángulos/materiales, perfilWindows.
Build.Run: perfil Windows existente; carpeta nueva Aethernia_FullPower26; rechaza sobrescribir.
QA emplea Logs/VisibleFix26/qa-*.json; nunca chapter01-frontier-v1.json normal.
Invocar C# externo con unity command script run --project-path RUTA_UNITY -- --file RUTA_CS --entry CLASE.Run.
Esperar recompile_status completed antes de ejecutar autoría que use campos recién añadidos.
Pruebas fallidas iniciales:1/4 CapítuloI, destino de misión dentro de carreta corregido con wagonApproach.
Fixtures previos: AABB mundial usada como caja girada; destino dentro del pozo. Logs conservados.
No anunciar fin hasta cerrar las pruebas y actualizar Docs/AI_STATE.md.

Cierre: build final R4; Resume QA usa fixtures reales por raza/clase y nunca el slot normal. FixAvatarScale aplicado7; conservar metadatos del importador de destino al copiar mapeoHumanoid. Fallos antiguos se mantienen. Ver delivery-proof.json.
