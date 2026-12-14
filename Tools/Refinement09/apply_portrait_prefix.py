from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
assert Path.cwd().resolve()==root.resolve()
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/UI/ProductionUiSkin.cs'
s=p.read_text(encoding='utf-8');assert 'AetherniaRefinement09/' not in s
s=s.replace('result=Resources.Load<Sprite>("AetherniaMasterV8/"+path)','result=Resources.Load<Sprite>("AetherniaRefinement09/"+path)??Resources.Load<Sprite>("AetherniaMasterV8/"+path)')
p.write_text(s,encoding='utf-8')
s=(root/'Tools/MasterV8/BuildWindows.cs').read_text(encoding='utf-8')
s=s.replace('MasterV8BuildWindows','Refine09BuildWindows').replace('MasterV8Alpha01WindowsR3','Refinement09Windows').replace('File.WriteAllText("Logs/MasterV8/windows-build.json"','File.WriteAllText("Logs/Refinement09/windows-build.json"')
s=s.replace('    var output=','    foreach(var file in new[]{"publish.json","guidance-qa.json","inventory-qa.json","visibility-result.json"})if(!File.Exists("Logs/Refinement09/"+file))throw new Exception("Missing QA "+file);\n    var output=')
(root/'Tools/Refinement09/BuildWindows.cs').write_text(s,encoding='utf-8')
print('New portraits preferred; all previous resources retained; fresh Windows output configured.')
