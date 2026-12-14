from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
p=root/'Tools/Refinement10/PreviewDiagnosis.cs';s=p.read_text(encoding='utf-8').replace('mat=r.sharedMaterials.Select(m=>m?.name).ToArray()})','mat=r.sharedMaterials.Select(m=>m?.name).ToArray()}).ToArray()')
p.write_text(s,encoding='utf-8')
