from pathlib import Path
p=Path('Tools/MasterV5/CreationRtsQA.cs');s=p.read_text(encoding='utf-8')
old='Object.FindObjectsByType<CharacterVisualModel>(FindObjectsInactive.Include).Any(m=>m.name.Contains("Elf"+char.ToUpper(cls[0])+cls.Substring(1))&&m.name.Contains("Equipped_Candidate"))'
new='Object.FindObjectsByType<RuntimeClassPreview>(FindObjectsInactive.Include).Any(p=>p.Model!=null&&p.Model.name.Contains("Elf"+char.ToUpper(cls[0])+cls.Substring(1))&&p.Model.name.Contains("Equipped_Candidate"))'
assert old in s;s=s.replace(old,new);p.write_text(s,encoding='utf-8')
