from pathlib import Path
p=Path('Tools/MasterV5/ElfStudioQA.cs');s=p.read_text(encoding='utf-8');s=s.replace('orthographicSize=1.18f','orthographicSize=1.45f').replace('new Vector3(0,.92f,0)','new Vector3(0,1.02f,0)')
s=s.replace('model.SetCombatPresentation(equipment);Freeze(go);','model.SetCombatPresentation(equipment);a.enabled=true;go.GetComponent<HumanoidEquipmentGrip>()?.ApplyGrip();a.enabled=false;Freeze(go);')
p.write_text(s,encoding='utf-8')
