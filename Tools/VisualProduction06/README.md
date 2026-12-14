# VisualProduction06
Solo Desktop/ProyectoRPGRTS. Sin Git. Unity6/URP existentes.
YA EJECUTADOS: AuthorAssets.Run, AuthorScene.Run, NormalizeCharm.Run y scripts patch*/attach*/finish*/fit*. Son autoría/migraciones puntuales, NO arranque. No repetir sobre recursos editados.
Prefab final: raíz1, hijo FBX rotado270X/escala importada; no volver a girar la raíz.
AuthorAssets.Refine/FixCharm son renders explícitos; respaldar antes. ImportCharm no debe repetirse.
process_charm.py revisa FBX. Blender4.5 no abrió GLB comprimido meshopt; originales retenidos. build_icon_props.py produjo10fuentes.
QA Play mediante Unity Pipeline: InventoryQA/VP6InventoryQA.Run(26), CombatUiQA/VP6CombatUiQA.Run(33), CharactersQA/VP6CharactersQA.Run(145), JournalQA/VP6JournalQA.Run(19), ConstructionQA/VP6ConstructionQA.Run(69).
Ejemplo: unity command script run --project-path ".../ProyectoRPGRTS" --timeout 120 --format json -- --file "RUTA_ABSOLUTA/Tools/VisualProduction06/InventoryQA.cs" --entry VP6InventoryQA.Run
Ejecutar secuencialmente, Editor listo después de entrar en Play; nunca durante Test Runner. Algunos arneses requieren partida nueva o retorno a exploración. Solo slots Logs/VisualProduction06.
AssetQA.Run requiere EditMode y comprueba el alcance nuevo/catalogo/main.
Regresión: unity command test run ... -- --mode editor --filter Aethernia.Tests.Editor.Chapter01Tests.WarriorCompletesFiveMissions --async-tests true
Recibo privado LocalProduction/VisualProduction06/tripo-receipt.json.
Python: read_text(encoding="utf-8") y write_text(...,encoding="utf-8"). Primeros scripts sin encoding causaron un archivo mixto, ya normalizado.
No sumar reintentos como pruebas nuevas ni repetir pruebas costosas sin cambios/fallos que lo justifiquen.
