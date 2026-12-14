from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME')
assert Path.cwd().resolve()==root.resolve()
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Presentation/RuntimeClassPreview.cs'
s=p.read_text(encoding='utf-8')
s=s.replace('private bool interactive;','private bool poseReady;private bool interactive;')
s=s.replace('Model=model;current=id;currentRace=raceId;','Model=model;current=id;currentRace=raceId;poseReady=false;')
s=s.replace('if(!visible)return;EnsureTarget();','if(!visible){poseReady=false;return;}EnsureTarget();\n            if(visibilityRoot!=null&&!poseReady){var driver=Model.GetComponent<HumanoidAnimationDriver>();if(driver!=null&&driver.CanAnimate){var a=driver.Rig.Animator;a.cullingMode=AnimatorCullingMode.AlwaysAnimate;a.enabled=true;a.Rebind();a.Update(0);driver.Profile.Idle.SampleAnimation(a.gameObject,.3f);a.Play("Locomotion",0,0);a.Update(.01f);}poseReady=true;}')
p.write_text(s,encoding='utf-8')
print('Inventory-only live preview initializes its Humanoid idle and avoids off-screen animator culling.')
