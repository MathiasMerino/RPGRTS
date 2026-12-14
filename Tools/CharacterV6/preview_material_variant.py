from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
s=(root/'Tools/CharacterV6/RenderQualityComparisonV2.cs').read_text(encoding='utf-8')
s=s.replace('class CharacterV6RenderComparisonV2','class CharacterV6RenderMaterialReview')
s=s.replace('ORC_Warrior_Optimized_Apose','ORC_Warrior_Optimized_MaterialReview').replace('"_v2_"','"_material_"').replace('comparison-v2-result.json','material-review-result.json')
(root/'Tools/CharacterV6/RenderMaterialReview.cs').write_text(s,encoding='utf-8')
