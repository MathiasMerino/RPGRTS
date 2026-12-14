from pathlib import Path
p=Path('Tools/Tutorial122/Invoke-PortableRegression.ps1');p.write_text(Path('Tools/Tutorial121/Invoke-PortableRegression.ps1').read_text(encoding='utf-8-sig').replace('Tutorial121','Tutorial122').replace('0.5.1','0.5.2'),encoding='utf-8')
