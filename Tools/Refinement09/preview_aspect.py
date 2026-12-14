from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Presentation/RuntimeClassPreview.cs';s=p.read_text(encoding='utf-8')
s=s.replace('))),256,2048);','))),visibilityRoot!=null?64:256,2048);')
s=s.replace('light.cullingMask=1<<31;}','light.cullingMask=1<<31;if(visibilityRoot!=null){light.type=LightType.Directional;light.intensity=name=="Key"?1.3f:.6f;light.transform.LookAt(studio.transform.position+Vector3.up*.95f);}}')
p.write_text(s,encoding='utf-8')
p=root/'Tools/Refinement09/InventoryQA.cs';s=p.read_text(encoding='utf-8')
s=s.replace('    var panel=raw.transform.parent.parent;','    Check(Mathf.Abs((float)raw.texture.width/raw.texture.height-raw.rectTransform.rect.width/raw.rectTransform.rect.height)<.015f,"figure render aspect matches panel");\n    var panel=raw.transform.parent.parent;')
p.write_text(s,encoding='utf-8')
s=(root/'Tools/MasterV8/PublishedGameplayQA.cs').read_text(encoding='utf-8').replace('MasterV8PublishedQA','Refine09PublishedQA').replace('Logs/MasterV8','Logs/Refinement09')
s=s.replace(' Check(CharacterVisualContract.CanUse(model.gameObject',' if(race=="elf")Check(AssetDatabase.GetAssetPath(cat.Find(cls,race)).Contains("/Refinement09/"),"new published elf "+cls);\n Check(CharacterVisualContract.CanUse(model.gameObject')
(root/'Tools/Refinement09/PublishedGameplayQA.cs').write_text(s,encoding='utf-8')
s=(root/'Tools/MasterV8/UiCaptureQA.cs').read_text(encoding='utf-8').replace('MasterV8UiQA','Refine09SelectionQA').replace('Logs/MasterV8','Logs/Refinement09')
start=s.index(' f.CreateCharacter();');end=s.index(' var texts=',start)
s=s[:start]+''' f.CreateCharacter();f.Front.ChooseRace("elf");foreach(var cls in new[]{"warrior","mage","monk"}){f.Front.ChooseClass(cls);await Task.Delay(600);Check(ProductionUiSkin.Head("elf",cls)!=null,"new elf head "+cls);await Shot(f,"creation-elf-"+cls,1366,768);}
 await Shot(f,"creation-elf-monk",1920,1080);
'''+s[end:]
(root/'Tools/Refinement09/SelectionQA.cs').write_text(s,encoding='utf-8')
print('Corrected preview aspect/lighting; prepared published-catalog and selection QA.')
