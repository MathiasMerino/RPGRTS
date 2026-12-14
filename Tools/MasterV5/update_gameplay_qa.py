from pathlib import Path
p=Path('Tools/MasterV5/ElfGameplayQA.cs');s=p.read_text(encoding='utf-8')
assert 'Contains("MasterV5")' in s
s=s.replace('Contains("MasterV5")','Contains("Equipped_Candidate")')
p.write_text(s,encoding='utf-8')
print('QA checks actual prefab stem rather than authoring root name')
