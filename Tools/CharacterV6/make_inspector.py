from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
src=(root/'Tools/CharacterV6/inspect_glb.py').read_text(encoding='utf-8')
src=src.replace("bpy.ops.import_scene.gltf(filepath=str(src))","bpy.ops.import_scene.fbx(filepath=str(src)) if src.suffix.lower()=='.fbx' else bpy.ops.import_scene.gltf(filepath=str(src))")
(root/'Tools/CharacterV6/inspect_model.py').write_text(src,encoding='utf-8')
