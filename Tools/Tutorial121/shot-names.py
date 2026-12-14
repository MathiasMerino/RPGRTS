from pathlib import Path
p=Path('Tools/Tutorial121/ChapterQA.cs');s=p.read_text(encoding='utf-8-sig').replace('await Shot("wounded-ration");','await Shot(TutorialLessons.Done(s,"ration")?"wounded-ration":"first-wounded-ration");');p.write_text(s,encoding='utf-8')
