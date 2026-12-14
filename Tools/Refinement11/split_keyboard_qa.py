from pathlib import Path
assert str(Path.cwd()).lower()==r"C:\Users\Mathy\Desktop\PROYECTO GAME".lower()
p=Path("Tools/Refinement11/CampQA.cs");s=p.read_text();start=s.index('var editorInput=');end=s.index('var result=',start)
Path("Tools/Refinement11/KeyboardProbeHistorical.txt").write_text(s[start:end],encoding="utf-8")
s=s[:start]+s[end:];s=s.replace('Not continuous campaign or all races.','Not continuous campaign or all races. Virtual Escape input remained blocked in headless Editor and is not certified by these checks.')
p.write_text(s,encoding="utf-8")
