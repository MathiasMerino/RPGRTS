from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/WorldV10/WorldV10.cs';s=p.read_text(encoding='utf-8')
s=s.replace('public DemoFlow Flow;public AudioLibrary Library;','''public DemoFlow Flow;public AudioLibrary Library;
        public NavMeshData ForestNavigation;
        NavMeshDataInstance forestData;
        void Awake(){Instance=this;if(ForestNavigation!=null)forestData=NavMesh.AddNavMeshData(ForestNavigation);}
''')
s=s.replace('Region=value;foreach(var part in regions)part.SetVisible(part.Region==Region);','Region=value;foreach(var part in regions)part.SetVisible(part.Region==Region);\n            Flow.GetComponent<TacticalOcclusion>()?.Rebuild();')
s=s.replace('if(Instance==this)Instance=null;','if(forestData.valid)forestData.Remove();\n            if(Instance==this)Instance=null;')
p.write_text(s,encoding='utf-8')
p=root/'Tools/WorldV10/BuildWindows.cs';s=p.read_text(encoding='utf-8').replace('../Builds/AetherniaAlpha03Windows/Aethernia.exe','../Builds/AetherniaAlpha03WindowsR2/Aethernia.exe');p.write_text(s,encoding='utf-8')
