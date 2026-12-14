from pathlib import Path
r=Path.cwd();assert str(r).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
p=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Presentation/RuntimeClassPreview.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('private bool interactive;','private bool interactive;private string currentRace;')
s=s.replace('public void ShowClass(string id)','public void ShowClass(string id,string raceId=null)')
s=s.replace('current==id&&Model!=null','current==id&&currentRace==raceId&&Model!=null')
s=s.replace('out var model,out _,out _);Model=model;current=id;','out var model,out _,out _,raceId);Model=model;current=id;currentRace=raceId;')
s=s.replace('yaw=shownYaw=0;zoom=1.08f;view.orthographicSize=zoom;','''yaw=shownYaw=0;var height=Model?.GetComponent<RacialVisualIdentity>()?.HeightMeters??1.8f;
            zoom=Mathf.Clamp(height*.6f,.85f,1.2f);view.orthographicSize=zoom;
            view.transform.localPosition=new Vector3(2.2f,height*.80f,4.5f);view.transform.LookAt(studio.transform.position+Vector3.up*height*.5f);''')
p.write_text(s,encoding='utf-8')
p=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Demo/DemoFrontEnd.Alpha.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('alphaPreview.ShowClass(ChosenClass);','alphaPreview.ShowClass(ChosenClass,ChosenLineage);')
p.write_text(s,encoding='utf-8')
print('Creation preview uses actual selected race, native height and existing orbit controls.')
