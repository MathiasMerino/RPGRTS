from pathlib import Path
p=Path('Tools/MasterV5/LootQA.cs');s=p.read_text(encoding='utf-8').replace('commands.RefreshNearby().Id==','commands.RefreshNearby().FactId==');p.write_text(s,encoding='utf-8')
