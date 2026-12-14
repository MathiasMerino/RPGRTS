from pathlib import Path
p=Path('Tools/Tutorial122/CoreQA.cs');s=p.read_text(encoding='utf-8-sig');a=s.index('var party=Object.FindAnyObjectByType<ExpeditionPanel>();');b=s.index('var entry=Object.FindObjectsByType<InteractionPoint>()',a);s=s[:a]+s[b:];p.write_text(s,encoding='utf-8')
