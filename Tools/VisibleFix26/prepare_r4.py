from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r.resolve()
p=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Validation/WindowsPlayable01Route.cs';s=p.read_text(encoding='utf-8-sig')
helper='''        static IEnumerator InspectRacialPose(DemoFlow f)
        {
            if(f.Session.State.RaceId!="elf"&&f.Session.State.RaceId!="dwarf")yield break;
            var model=f.Director.Hero.GetComponent<CharacterVisualPresenter>().Model;
            var driver=model==null?null:model.GetComponent<HumanoidAnimationDriver>();
            Check(driver!=null&&driver.CanAnimate,"native racial driver can animate");
            var animator=driver.Rig.Animator;var oldCulling=animator.cullingMode;
            var skins=model.GetComponentsInChildren<SkinnedMeshRenderer>();
            var oldUpdates=skins.Select(s=>s.updateWhenOffscreen).ToArray();
            try
            {
                // Opt-in hidden QA has no normal camera renders. Do not measure an unanimated import pose.
                animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                foreach(var skin in skins)skin.updateWhenOffscreen=true;
                yield return UxExperienceRoute.Wait(.3f);
                File.WriteAllText(Path.Combine(Folder,"racial-animation-diagnostic.txt"),$"enabled={animator.enabled}; initialized={animator.isInitialized}; canAnimate={driver.CanAnimate}; humanScale={animator.humanScale}; previousCulling={oldCulling}; frames={Time.frameCount}");
                Check(animator.enabled&&animator.isInitialized,"native racial animator running");
                CheckRacialVisual(f);
                yield return Capture("racial-verified");
            }
            finally
            {
                animator.cullingMode=oldCulling;
                for(int i=0;i<skins.Length;i++)skins[i].updateWhenOffscreen=oldUpdates[i];
            }
        }
'''
if 'IEnumerator InspectRacialPose' not in s:s=s.replace('        public static IEnumerator Resume(DemoFlow f)',helper+'        public static IEnumerator Resume(DemoFlow f)')
s=s.replace('yield return UxExperienceRoute.Wait(.25f);CheckRacialVisual(f);','yield return InspectRacialPose(f);')
p.write_text(s,encoding='utf-8')
p=r/'Tools/VisibleFix26/Build.cs';s=p.read_text(encoding='utf-8')
if 'object R4()' not in s:s=s.replace('static object Build(string folder){','public static object R4()=>Build("Aethernia_FullPower26_R4");\n static object Build(string folder){')
s=s.replace('(folder.EndsWith("_R3")?"build-r3":folder.EndsWith("_R2")?"build-r2":"build")','(folder.Contains("_R")?"build-"+folder.Substring(folder.LastIndexOf("_")+1).ToLowerInvariant():"build")')
s=s.replace('(folder.EndsWith("_R3")?"build-r3-messages":folder.EndsWith("_R2")?"build-r2-messages":"build-messages")','(folder.Contains("_R")?"build-"+folder.Substring(folder.LastIndexOf("_")+1).ToLowerInvariant()+"-messages":"build-messages")')
p.write_text(s,encoding='utf-8')
for name in ['StartWindowsQa.ps1','RunResumeQa.ps1']:
 p=r/'Tools/VisibleFix26'/name;s=p.read_text(encoding='utf-8').replace('_R3','_R4').replace('WindowsR3','WindowsR4').replace('build-r3','build-r4').replace('R3 build','R4 build').replace('Windows R3','Windows R4');p.write_text(s,encoding='utf-8')
print('Native racial pose inspection now explicitly bypasses culling only during opt-in QA, restores settings; R4 isolated outputs')
