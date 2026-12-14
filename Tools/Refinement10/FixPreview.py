from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Presentation/RuntimeClassPreview.cs'
s=p.read_text(encoding='utf-8')
s=s.replace('using UnityEngine;','using UnityEngine;\nusing System.Collections.Generic;',1)
s=s.replace('private GameObject studio;','private static readonly HashSet<int> studioSlots=new();private int studioSlot=-1;\n        private GameObject studio;',1)
s=s.replace('public bool IsShowing=>Model!=null&&studio!=null&&studio.activeSelf&&view.enabled;','public bool IsShowing=>isActiveAndEnabled&&Model!=null&&studio!=null&&studio.activeSelf&&view.enabled;')
s=s.replace('studio=new GameObject("E17 isolated class preview");studio.transform.position=new Vector3(0,-10000,0);','while(!studioSlots.Add(++studioSlot)){}\n            studio=new GameObject("Isolated character preview");studio.transform.position=new Vector3(studioSlot*40,-10000,0);studio.SetActive(false);')
s=s.replace('if(visibilityRoot!=null){light.type=LightType.Directional;','{light.type=LightType.Directional;')
s=s.replace('if(visibilityRoot!=null&&!poseReady)','if(!poseReady)')
s=s.replace('private void OnEnable(){if(studio!=null)studio.SetActive(true);}','private void OnEnable(){poseReady=false;}')
s=s.replace('private void OnDestroy(){Release();if(studio!=null)Destroy(studio);}','private void OnDestroy(){Release();if(studio!=null)Destroy(studio);if(studioSlot>=0)studioSlots.Remove(studioSlot);}')
p.write_text(s,encoding='utf-8')
print('Preview studios start disabled; pooled isolated positions; clean lifecycle and shared presentation light.')
