from pathlib import Path
assert str(Path.cwd()).lower()==r"C:\Users\Mathy\Desktop\PROYECTO GAME".lower()
p=Path("Tools/Refinement11/CampQA.cs");s=p.read_text();s=s.replace('new KeyboardState(Key.Escape));await Task.Delay(150);','new KeyboardState(Key.Escape));InputSystem.Update();await Task.Delay(150);').replace('new KeyboardState());await Task.Delay(80);','new KeyboardState());InputSystem.Update();await Task.Delay(80);')
p.write_text(s,encoding="utf-8")
