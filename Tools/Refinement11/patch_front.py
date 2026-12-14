from pathlib import Path
root=Path.cwd()
assert str(root).lower()==r"C:\Users\Mathy\Desktop\PROYECTO GAME".lower()
base=root/"ProyectoRPGRTS/Assets/03_Scripts/Runtime"
def patch(p,a,b):
 p=base/p
 s=p.read_text(encoding="utf-8-sig")
 assert a in s,(str(p),a[:60])
 p.write_text(s.replace(a,b,1),encoding="utf-8")
patch(Path("Demo/DemoFrontEnd.Alpha.cs"),'private void BuildAlphaMain()\n        {','private void BuildAlphaMain()\n        {\n            if(Refinement11){BuildRefinementMain();return;}')
patch(Path("Demo/DemoFrontEnd.cs"),'Options, Credits, Retry }','Options, Credits, Retry, Pause, Controls }')
patch(Path("Demo/DemoFrontEnd.cs"),'BuildCharacter();BuildIntro();BuildOptions();','BuildCharacter();BuildIntro();BuildOptions();if(Refinement11)BuildRefinementPause();')
patch(Path("Demo/DemoFrontEnd.cs"),'Notify(valid?"Partida disponible. Nueva partida creará un respaldo antes de reemplazarla.":"No hay una partida válida. Puedes comenzar una aventura.");','if(Refinement11){notice.text="";saveIndicator.text=valid?"● Guardada":"";Flow.CameraRig.SetZoom(9);Flow.CameraRig.FocusOn(new Vector3(2,0,2));}else Notify(valid?"Partida disponible. Nueva partida creará un respaldo antes de reemplazarla.":"No hay una partida válida. Puedes comenzar una aventura.");')
patch(Path("Demo/DemoFrontEnd.cs"),'notice.transform.SetAsLastSibling();if(transition!=null)','notice.transform.SetAsLastSibling();if(Refinement11){EventSystemSelection(next);notice.rectTransform.anchoredPosition=new Vector2(380,-666);notice.rectTransform.sizeDelta=new Vector2(520,48);notice.fontSize=17;}if(transition!=null)')
patch(Path("Demo/DemoFlow.cs"),'else{Pause();Front.ShowOptions();}','else{Pause();if(Front.Refinement11)Front.ShowPause();else Front.ShowOptions();}')
patch(Path("UI/VerticalSliceHud.cs"),'else if (id == "page-session") SelectPage(ExplorationPage.Session);','else if (id == "page-session"){var flow=director.GetComponent<DemoFlow>();if(flow!=null&&flow.Front.Refinement11)flow.Front.ShowPause();else SelectPage(ExplorationPage.Session);}')
patch(Path("UI/VerticalSliceHud.cs"),'private void ClosePerformed(UnityEngine.InputSystem.InputAction.CallbackContext context) { ClosePanels(); }','''private void ClosePerformed(UnityEngine.InputSystem.InputAction.CallbackContext context)
        {
            var flow=director.GetComponent<DemoFlow>();
            if(flow==null||!flow.Front.Refinement11){ClosePanels();return;}
            if(compactView.WindowOpen||compactView.HelpOpen){ClosePanels();return;}
            if(session.WorldUiOpen||session.Mode==PrototypeMode.Construction||session.Mode==PrototypeMode.TurnCombat)return;
            if(flow.IsPlaying&&!session.Paused&&!UiInputGuard.IsTyping)flow.Front.ShowPause();
        }''')
patch(Path("Presentation/RuntimeClassPreview.cs"),'output.raycastTarget=false;','output.raycastTarget=allowOrbit;') if False else None
patch(Path("Demo/DemoFrontEnd.Alpha.cs"),'output.raycastTarget=false;','output.raycastTarget=interactive;')
patch(Path("Presentation/RuntimeClassPreview.cs"),'view.backgroundColor=new Color(.045f,.055f,.063f);','view.backgroundColor=new Color(.12f,.14f,.14f);')
patch(Path("Presentation/RuntimeClassPreview.cs"),'Weapon=id=="warrior"?"training-sword":"",Armour=id=="warrior"?"cloth":""','Weapon=id=="warrior"?"training-sword":id=="mage"?"apprentice-staff":"novice-wraps",Armour="cloth"')
patch(Path("Presentation/RuntimeClassPreview.cs"),'Mathf.Clamp(zoom-eventData.scrollDelta.y*.09f,.97f,1.55f)','Mathf.Clamp(zoom-eventData.scrollDelta.y*.09f,Mathf.Clamp((Model?.GetComponent<RacialVisualIdentity>()?.HeightMeters??1.8f)*.48f,.65f,1.15f),1.8f)')
print("Front-end integration patched")
