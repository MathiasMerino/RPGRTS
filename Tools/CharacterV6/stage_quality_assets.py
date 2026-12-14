from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
s=(root/'Tools/CharacterV6/copy_static_assets.py').read_text(encoding='utf-8').replace("ORC_Warrior_Optimized_Decimate'","ORC_Warrior_Optimized_DecimateV2'")
exec(compile(s,'copy_static_assets_v2','exec'))
