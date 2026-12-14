from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
p=root/'Tools/CharacterV6/optimize_orc_fallback.py';s=p.read_text(encoding='utf-8')
s=s.replace("ORC_Warrior_Optimized_Decimate'","ORC_Warrior_Optimized_DecimateV2'")
s=s.replace('low.data.vertices[::max(1,len(low.data.vertices)//4000)]','list(low.data.vertices)[::max(1,len(low.data.vertices)//4000)]').replace('low.data.polygons[::max(1,len(low.data.polygons)//4000)]','list(low.data.polygons)[::max(1,len(low.data.polygons)//4000)]')
s=s.replace("# Real high-surface deviation samples include centroids and vertices, in metres.","bpy.ops.wm.save_as_mainfile(filepath=str(out/'PostReduction_BakeInput.blend'))\n# Real high-surface deviation samples include centroids and vertices, in metres.")
(root/'Tools/CharacterV6/optimize_orc_fallback_v2.py').write_text(s,encoding='utf-8')
