using System;using System.IO;using System.Linq;using System.Collections;using System.Threading.Tasks;using System.Collections.Generic;using UnityEngine;
namespace Aethernia
{
    // Instantiated only by an explicit standalone QA argument; never in normal gameplay.
    public sealed class MasterV8PlayerSmoke:MonoBehaviour
    {
        const string Flag="-aetherniaMasterV8Smoke";string folder;readonly List<string> checks=new();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Install()
        {if(!Application.isEditor&&Array.IndexOf(Environment.GetCommandLineArgs(),Flag)>=0)new GameObject("Explicit V8 player validation").AddComponent<MasterV8PlayerSmoke>();}
        void Check(bool b,string name){if(!b)throw new InvalidOperationException(name);checks.Add(name);}
        async Task Wait(Func<bool> f,string name,int seconds=15){float end=Time.realtimeSinceStartup+seconds;while(!f()&&Time.realtimeSinceStartup<end)await Task.Delay(30);Check(f(),name);}
        async void Start()
        {
            try{Application.runInBackground=true;var args=Environment.GetCommandLineArgs();folder=Path.GetFullPath(args[Array.IndexOf(args,Flag)+1]);Directory.CreateDirectory(folder);
                await Wait(()=>FindAnyObjectByType<DemoFlow>()?.Front!=null,"native main loaded");await Task.Delay(100);await Run();
                File.WriteAllText(Path.Combine(folder,"result.txt"),"PASS "+checks.Count+" checks\n"+string.Join("\n",checks));Application.Quit(0);}
            catch(Exception e){if(folder!=null)File.WriteAllText(Path.Combine(folder,"result.txt"),"FAIL "+e+"\n"+string.Join("\n",checks));Debug.LogError(e);Application.Quit(2);}
        }
        async Task Capture(DemoFlow f,string name)
        {if(f.Front.Screen!=DemoScreen.None)await Wait(()=>f.Front.GetComponent<CanvasGroup>().alpha>=.99f,"menu fade complete "+name);await Task.Delay(120);bool done=false;Exception error=null;IEnumerator Take(){var e=DemoPlayerCapture.Save(Path.Combine(folder,name+".png"),1920,1080);while(true){bool more;try{more=e.MoveNext();}catch(Exception ex){error=ex;break;}if(!more)break;yield return e.Current;}done=true;}f.StartCoroutine(Take());await Wait(()=>done,"native capture "+name);if(error!=null)throw error;}
        async Task Run()
        {
            var f=FindAnyObjectByType<DemoFlow>();Check(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path==Chapter01Flow.ScenePath,"correct MAIN scene");
            var final=Path.Combine(folder,"final-input.json");Check(File.Exists(final),"actual IV/V save supplied");
            f.SlotPath=Path.Combine(folder,"final-working.json");File.Copy(final,f.SlotPath);f.Director.SavePathOverride=f.SlotPath;Check(f.Continue(),"native final save loads");
            await Wait(()=>f.IsPlaying&&f.Session.SettlementTravel!=null&&!f.Session.SettlementTravel.Pending&&MasterCampaignRules.Has(f.Session.State,MasterCampaignRules.Victory),"chapter V persisted after native additive loading",45);
            Check(f.GetComponent<MasterCampaignArc>()!=null,"native IV/V component");await Capture(f,"continued-final");
            f.ShowMain();await Capture(f,"main");
            foreach(var race in new[]{"human","elf","dwarf","orc"})foreach(var cls in new[]{"warrior","mage","monk"})
            {
                string id=race+"-"+cls;f.Director.Encounter.Clear();f.Director.Rts.Clear();f.SlotPath=Path.Combine(folder,id+".json");f.Director.SavePathOverride=f.SlotPath;
                f.ShowMain();f.CreateCharacter();f.Front.ChooseRace(race);f.Front.ChooseClass(cls);Check(f.Front.ChosenClass==cls&&f.Front.ChosenLineage==race,id+" UI selection");
                if(race=="orc"&&cls=="warrior")await Capture(f,"creation-orc-warrior");
                Check(f.StartNew("Validación Windows",cls,race),id+" new game");f.CompleteIntro();f.Session.Paused=false;f.GetComponent<GuidedIntroduction>().Skip();await Task.Delay(180);
                var hero=f.Director.Hero;var p=hero.GetComponent<CharacterVisualPresenter>();var model=p.Model;var driver=model.GetComponent<HumanoidAnimationDriver>();
                Check(p.DisplayedClass==cls&&p.DisplayedRace==race,id+" correct identity");
                Check(driver.CanAnimate&&driver.Rig.Animator.avatar.isValid&&driver.Rig.Animator.avatar.isHuman,id+" live Humanoid");
                Check(model.GetComponentsInChildren<Renderer>().All(r=>r.sharedMaterials.All(m=>m!=null&&m.shader!=null&&m.shader.isSupported)),id+" supported materials");
                Check(ProductionUiSkin.Head(race,cls)!=null,id+" portrait included");
                Check(hero.Warp(new Vector3(-31,0,-12)),id+" NavMesh position");var start=hero.transform.position;
                Check(hero.TryMoveTo(start+Vector3.right*2),id+" move accepted");await Wait(()=>hero.IsMoving,id+" walking");
                await Wait(()=>!hero.IsMoving,id+" arrives");Check(Vector3.Distance(start,hero.transform.position)>1.3f,id+" real movement");
                Check(hero.Warp(new Vector3(-48,0,4))&&f.Director.Rts.BeginWithHero(hero),id+" native RTS");await Task.Delay(150);
                Check(!model.AnyWeaponVisible,id+" unsafe weapon presentation suppressed in RTS");Check(cls=="monk"||!string.IsNullOrEmpty(f.Session.State.Weapon),id+" logical equipment preserved");
                if(race=="orc"&&cls=="mage")await Capture(f,"rts-orc-mage");
                f.Director.Rts.Clear();f.Session.SetMode(PrototypeMode.Exploration);
                Check(f.Director.Save(f.SlotPath)&&f.Continue(),id+" save/load");
                Check(f.Session.State.RaceId==race&&f.Session.State.ClassId==cls,id+" persistent race/class");
            }
            Check(FindObjectsByType<AudioDirector>().Length==1,"one AudioDirector");
            File.WriteAllText(Path.Combine(folder,"environment.txt"),"Unity "+Application.unityVersion+"\n"+SystemInfo.graphicsDeviceName+"\nScreen "+Screen.width+"x"+Screen.height+
                "\nStandalone native checks; no FPS guarantee, no full I–V replay in this process. Final save came from actual Editor QA route.");
        }
    }
}
