from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
assert Path.cwd().resolve()==root.resolve()
s=(root/'Tools/MasterV8/FinalUiQA.cs').read_text(encoding='utf-8')
start=s.index('    var manifest=');end=s.index('    Check(f.StartNew(',start)
s=s[:start]+'    f.SlotPath=dir+"/equipment.json";f.Director.SavePathOverride=f.SlotPath;\n'+s[end:]
s=s.replace('MasterV8FinalUiQA','Refine09InventoryQA').replace('Logs/MasterV8','Logs/Refinement09').replace('FinalUi-','Inventory-').replace('final-ui-qa.json','inventory-qa.json')
s=s.replace('await Task.Delay(200);','await Task.Delay(400);')
s=s.replace('await Task.Delay(120);await Shot(f,"inventory-eight"','await Task.Delay(1000);await Shot(f,"inventory-eight"')
needle='    var bag=Object.FindObjectsByType<InventoryBagDrop>'
idx=s.index(needle)
s=s[:idx]+'''    var preview=inv.GetComponentsInChildren<RuntimeClassPreview>(true).FirstOrDefault();
    var raw=Object.FindObjectsByType<UnityEngine.UI.RawImage>().FirstOrDefault(r=>r.name=="Live inventory model");
    Check(raw!=null&&raw.texture!=null,"native live inventory model rendered");
    var panel=raw.transform.parent.parent;var overflow=panel.GetComponentsInChildren<TMPro.TMP_Text>().Where(t=>t.gameObject.activeInHierarchy&&t.isTextOverflowing).Select(t=>t.name+":"+t.text).ToArray();
    Check(overflow.Length==0,"no inventory text overflow: "+string.Join(",",overflow));
'''+s[idx:]
(root/'Tools/Refinement09/InventoryQA.cs').write_text(s,encoding='utf-8')
s=(root/'Tools/MasterV8/NewCharactersGameplayQA.cs').read_text(encoding='utf-8')
s=s.replace('MasterV8NewGameplayQA','Refine09NewGameplayQA').replace('Assets/LocalOnly/Tripo/MasterV8/Characters/','Assets/LocalOnly/Tripo/Refinement09/Characters/').replace('Logs/MasterV8','Logs/Refinement09')
s=s.replace('new[]{"DWARF_Warrior","DWARF_Monk","DWARF_Mage","ORC_Mage","ORC_Monk"}','new[]{"ELF_Warrior","ELF_Monk","ELF_Mage"}')
s=s.replace('new[]{"dwarf","orc"}','new[]{"elf"}').replace('Five staged new bodies','Three staged elf bodies').replace('Validacion V8','Validacion elfos')
(root/'Tools/Refinement09/NewCharactersGameplayQA.cs').write_text(s,encoding='utf-8')
s=(root/'Tools/Refinement09/VisibilityQA.cs').read_text(encoding='utf-8')
s=s.replace('await Task.Delay(300);','await Task.Delay(1200);bool rigEnabled=f.CameraRig.enabled;f.CameraRig.enabled=false;')
s=s.replace('int rpgHidden=cut.HiddenCount;','int rpgHidden=cut.HiddenCount;f.CameraRig.enabled=rigEnabled;')
(root/'Tools/Refinement09/VisibilityQA.cs').write_text(s,encoding='utf-8')
print('QA tools adapted: inventory, 3 elf candidates, fixed-camera visibility')
