from pathlib import Path
r=Path.cwd();p=r/'Tools/Tutorial121/EconomyQA.cs';s=(r/'Tools/Tutorial12/EconomyQA.cs').read_text(encoding='utf-8-sig').replace('V12EconomyQA','V121EconomyQA').replace('Logs/Tutorial12','Logs/Tutorial121');p.write_text(s,encoding='utf-8')
# Prepare the small verified visual fixes; apply only after the active QA finishes.
