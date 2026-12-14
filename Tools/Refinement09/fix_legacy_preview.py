from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Presentation/RuntimeClassPreview.cs'
s=p.read_text(encoding='utf-8')
assert 'a.Play("Locomotion",0,0);' in s
s=s.replace('a.Play("Locomotion",0,0);','if(a.HasState(0,Animator.StringToHash("Locomotion")))a.Play("Locomotion",0,0);')
p.write_text(s,encoding='utf-8');print('Preserved legacy controller default state when Locomotion is absent.')
