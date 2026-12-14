from pathlib import Path
s=Path('Tools/Tutorial12/LateDieQA.cs').read_text(encoding='utf-8-sig').replace('V12LateDieQA','V121LateDieQA').replace('Logs/Tutorial12','Logs/Tutorial121').replace('return result;}finally','g.Skip();g.SetPreference("mode",0);return result;}finally');Path('Tools/Tutorial121/LateDieQA.cs').write_text(s,encoding='utf-8')
