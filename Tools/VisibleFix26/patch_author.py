from pathlib import Path
r=Path.cwd();assert str(r).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
p=r/'ProyectoRPGRTS/Assets/03_Scripts/Editor/Environment/Chapter01Author.cs'
s=p.read_text(encoding='utf-8-sig')
s=s.replace('foreach (var collider in cart.GetComponentsInChildren<Collider>()) collider.enabled = false;','foreach (var collider in cart.GetComponentsInChildren<Collider>()) collider.enabled = true;')
s=s.replace('foreach (var obstacle in cart.GetComponentsInChildren<NavMeshObstacle>()) obstacle.enabled = false;','foreach (var obstacle in cart.GetComponentsInChildren<NavMeshObstacle>()) { obstacle.enabled = true; obstacle.carving = true; }')
p.write_text(s,encoding='utf-8')
print('Cart authoring no longer disables its physical/nav protections; not rerun.')
