from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Presentation/RuntimeClassPreview.cs';s=p.read_text(encoding='utf-8')
s=s.replace('view=camera.AddComponent<Camera>();','view=camera.AddComponent<Camera>();view.enabled=false;')
s=s.replace('private void OnDisable(){if(studio!=null)studio.SetActive(false);}','private void OnDisable(){if(studio!=null)studio.SetActive(false);if(view!=null)view.enabled=false;poseReady=false;}')
p.write_text(s,encoding='utf-8')
