using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static Aethernia.WindowsPlayable01Probe;
namespace Aethernia
{
    public static class WindowsPlayable01Route
    {
        static IEnumerator Until(Func<bool> done,float seconds,string name)
        {var end=Time.realtimeSinceStartup+seconds;while(!done()&&Time.realtimeSinceStartup<end)yield return null;Check(done(),name);}
        static IEnumerator KeyInput(Key key,float hold=.1f)
        {
            var bg=InputSystem.settings.backgroundBehavior;var mode=InputSystem.settings.updateMode;var focus=InputSystem.settings.editorInputBehaviorInPlayMode;
            Keyboard keyboard=null;
            void BeforeUpdate(){if(keyboard!=null&&keyboard.added)InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));}
            void AfterUpdate(){if(keyboard!=null&&keyboard.added)keyboard.MakeCurrent();}
            try
            {
                // QA only: configure background handling BEFORE adding the virtual keyboard.
                InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
                keyboard=InputSystem.AddDevice<Keyboard>();InputSystem.EnableDevice(keyboard);keyboard.MakeCurrent();
                InputSystem.onBeforeUpdate+=BeforeUpdate;InputSystem.onAfterUpdate+=AfterUpdate;
                InputSystem.Update();
                var until=Time.realtimeSinceStartup+hold;
                while(Time.realtimeSinceStartup<until){yield return null;InputSystem.Update();}
                var motor=UnityEngine.Object.FindAnyObjectByType<DemoHeroMotor>();
                File.AppendAllText(Path.Combine(Folder,"input-diagnostic.txt"),$"{key}|focused={Application.isFocused}|enabled={keyboard.enabled}|virtual={keyboard.deviceId}|current={Keyboard.current?.deviceId}|pressed={keyboard[key].isPressed}|ticks={motor?.UpdateTicks}|read={motor?.LastReadInput}|blocked={motor?.LastBlocked}|canControl={motor?.CanControl}\n");
                InputSystem.onBeforeUpdate-=BeforeUpdate;InputSystem.onAfterUpdate-=AfterUpdate;
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());InputSystem.Update();yield return null;
            }
            finally
            {
                InputSystem.onBeforeUpdate-=BeforeUpdate;InputSystem.onAfterUpdate-=AfterUpdate;
                if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.backgroundBehavior=bg;InputSystem.settings.updateMode=mode;InputSystem.settings.editorInputBehaviorInPlayMode=focus;
            }
        }
        static IEnumerator Walk(DemoFlow f,Vector3 at)
        {Check(f.Director.Hero.TryMoveTo(at),"walk accepted "+at);yield return UxExperienceRoute.Arrive(f.Director.Hero);Check(Vector3.Distance(f.Director.Hero.transform.position,at)<.75f,"walk arrived");}
        static IEnumerator Talk(DemoFlow f,string id,bool alternative=false)
        {
            var point=UnityEngine.Object.FindObjectsByType<InteractionPoint>().Single(p=>p.FactId==id);
            var commands=UnityEngine.Object.FindAnyObjectByType<PlayerCommands>();var world=f.GetComponent<WorldExploration>();var reached=false;
            foreach(var axis in new[]{Vector3.back,Vector3.left,Vector3.forward,Vector3.right})
            {
                if(!NavMesh.SamplePosition(point.transform.position+axis,out var nav,.55f,NavMesh.AllAreas)||!f.Director.Hero.TryMoveTo(nav.position))continue;
                yield return UxExperienceRoute.Arrive(f.Director.Hero);
                if(commands.RefreshNearby()!=point)continue;
                yield return KeyInput(Key.E);
                if(world.DialogueOpen){reached=true;break;}
            }
            Check(reached,"E dialogue "+id);
            var button=alternative?world.AlternativeButton:world.ConfirmButton;Check(button.gameObject.activeInHierarchy,"dialogue choice "+id);
            button.onClick.Invoke();yield return null;
        }
        static IEnumerator Travel(DemoFlow f,bool enter)
        {
            if(enter){yield return Walk(f,f.Session.SettlementTravel.VillageGatePosition);yield return Until(()=>f.Session.HasFact(PlayerSettlementTravel.Discovered),3,"route discovered");}
            yield return Talk(f,enter?PlayerSettlementTravel.Gate:PlayerSettlementTravel.ExitGate);
            yield return Until(()=>!f.Session.SettlementTravel.Pending&&f.Session.State.InPlayerSettlement==enter,25,"standalone additive travel "+enter);
        }
        static IEnumerator Build(DemoFlow f,string id,Vector3 local)
        {
            var construction=f.Director.Construction;var panel=f.GetComponent<DemoSettlementPanel>();var at=PlayerSettlementTravel.Origin+local;
            Check(panel.SelectBlueprint(id),"select blueprint "+id);
            if(!construction.CanPlace(at))
            {
                var alternatives=from x in new[]{5f,9f,12f,15f} from z in new[]{-7f,-10f,-13f,-16f} select PlayerSettlementTravel.Origin+new Vector3(x,0,z);
                at=alternatives.First(p=>construction.CanPlace(p));
            }
            var gold=f.Session.State.Gold;var spec=f.Session.Settlement.Find(id);
            f.CameraRig.FollowTarget=null;f.CameraRig.SetRegion(PlayerSettlementTravel.Origin);f.CameraRig.SetZoom(10);f.CameraRig.FocusOn(at);
            yield return UxExperienceRoute.Wait(.6f);
            var camera=Camera.main;var cursor=(Vector2)camera.WorldToScreenPoint(at);
            construction.UpdatePlacementPointer(camera,cursor,false);
            Check(GameObject.Find("Vista previa de construcción")!=null,"3D preview "+id);
            Check(UnityEngine.Object.FindAnyObjectByType<PlayerCommands>().IssuePointer(cursor,true,false),"cursor confirmation "+id);
            Check(f.Session.State.Gold==gold-spec.Gold,"charge once "+id);
            Check(!construction.Place(at),"reject overlapping/duplicate "+id);yield return null;
        }
        static IEnumerator Fight(DemoFlow f)
        {
            var d=f.Director;var s=f.Session;var e=d.Encounter;
            Check(s.Mode==PrototypeMode.TurnCombat,"real RPG begins");
            Check(e.TrySelect(e.Enemy.GetComponentInChildren<Collider>()),"RPG target selection");
            var end=Time.realtimeSinceStartup+90;
            while(s.Mode==PrototypeMode.TurnCombat&&!s.Paused&&Time.realtimeSinceStartup<end)
            {
                if(e.Battle.Phase==TurnPhase.Player)
                {
                    e.Approach();yield return UxExperienceRoute.Arrive(d.Hero);
                    if(e.Battle.HeroHealth<=7&&!e.Battle.RecoveryUsed)e.Recover();
                    else if(!e.Technique())e.Attack();
                    if(s.Mode==PrototypeMode.TurnCombat)d.Execute("end");
                }
                yield return UxExperienceRoute.Wait(.22f);
            }
            Check(s.Mode==PrototypeMode.Exploration&&s.State.Health>0,"RPG survived");
        }
        public static IEnumerator Run(DemoFlow f)
        {
            var d=f.Director;var s=f.Session;var chapter=s.Chapter01;
            Check(!Application.isEditor&&chapter!=null,"standalone campaign scene initialized");
            Check(f.Front.Screen==DemoScreen.Main,"existing main menu");
            yield return Capture("00-menu");
            foreach(var id in new[]{"mage","monk","warrior"})
            {
                f.Front.Controls["new"].onClick.Invoke();f.Front.Controls["class-"+id].onClick.Invoke();f.Front.Controls["begin"].onClick.Invoke();
                Check(s.State.ClassId==id,"new class "+id);
                f.Front.Controls["skip"].onClick.Invoke();yield return UxExperienceRoute.Wait(.3f);
                var rig=d.Hero.GetComponentInChildren<HumanoidVisualRig>();Check(rig!=null&&rig.IsUsable,"Tripo rig "+id);
                if(id!="warrior")f.ShowMain();
            }
            var start=d.Hero.transform.position;yield return KeyInput(Key.W,.35f);
            Check(Vector3.Distance(start,d.Hero.transform.position)>.2f,"WASD native input system");
            foreach(var key in new[]{Key.I,Key.C,Key.J,Key.M})
            {
                yield return KeyInput(key);yield return UxExperienceRoute.Wait(.1f);
                if(key==Key.M)Check(f.GetComponent<RegionalMapView>().IsOpen,"map key M");
                else Check(f.ExistingHud.CompactView.WindowOpen,"panel "+key);
                yield return KeyInput(Key.Escape);
            }
            Check(!f.ExistingHud.CompactView.WindowOpen,"Escape closes panel/focus returns");
            Check(d.Hero.Warp(new Vector3(1.5f,0,-1.8f)),"village viewpoint");
            f.CameraRig.FollowTarget=null;f.CameraRig.SetRegion(Vector3.zero);f.CameraRig.SetZoom(9.5f);f.CameraRig.FocusOn(new Vector3(5,0,4.5f));
            yield return UxExperienceRoute.Wait(.5f);yield return Capture("01-village");yield return Measure(f);
            f.CameraRig.FollowTarget=d.Hero;f.CameraRig.SetZoom(6);
            yield return Talk(f,Chapter01Log.Resident);yield return Walk(f,chapter.TargetPosition);
            yield return Until(()=>s.HasFact("ch01:square"),3,"chapter plaza");
            yield return Talk(f,Chapter01Log.Camp);
            Check(s.State.Experience==12,"mission XP from real interactions");Check(s.LearnSkill("warrior-impact"),"progression skill");
            yield return Talk(f,Chapter01Log.Merchant);yield return Walk(f,chapter.TargetPosition);
            yield return Until(()=>s.HasFact("ch01:wagon-arrival"),3,"mission wagon arrival");
            yield return Talk(f,Chapter01Log.Wagon);yield return Talk(f,Chapter01Log.Wagon,true);
            Check(s.HasFact("ch01:wagon-threat"),"negotiated quest consequence");
            yield return Talk(f,Chapter01Log.Wagon);yield return Talk(f,Chapter01Log.Merchant);yield return Talk(f,Chapter01Log.Camp);
            yield return Travel(f,true);yield return Capture("02-territory");
            yield return KeyInput(Key.B);Check(s.Mode==PrototypeMode.Construction,"construction key B");
            yield return Build(f,"townhall",new Vector3(12,0,-8));yield return Build(f,"workshop",new Vector3(8,0,-13));
            var panel=f.GetComponent<DemoSettlementPanel>();Check(panel.SelectBuilding(1)&&panel.ToggleProduction(),"building selection / production");
            yield return Until(()=>s.HasFact("ch01:cycle"),45,"physical worker delivery");
            d.Execute("explore");yield return KeyInput(Key.K);Check(f.GetComponent<KingdomPanel>().IsOpen,"kingdom key K");yield return KeyInput(Key.Escape);
            f.CameraRig.FollowTarget=null;f.CameraRig.SetZoom(10);f.CameraRig.FocusOn(PlayerSettlementTravel.Origin+new Vector3(11,0,-10));yield return UxExperienceRoute.Wait(.5f);
            yield return Capture("03-buildings");f.CameraRig.FollowTarget=d.Hero;yield return Travel(f,false);yield return Talk(f,Chapter01Log.Commander);yield return Travel(f,true);
            yield return Build(f,"barracks",new Vector3(15,0,-13));Check(panel.Recruit("swordsman")&&panel.Recruit("archer"),"paid recruitment");
            yield return Until(()=>s.HasFact("ch01:recruits"),35,"troops trained");
            d.Execute("explore");
            while(s.State.Health<s.HeroProfile.Health&&s.State.Items.Any(i=>i.Id=="ration"&&i.Count>0))Check(d.Execute("ration"),"pre-defense ration");
            yield return Travel(f,false);yield return Talk(f,Chapter01Log.Commander);
            var war=d.Rts;Check(war.Active&&war.Preparing&&war.ChapterDefense,"RTS defense prepared");war.SelectAll();Check(war.Command(war.DefensePost,null,false),"troop order");
            yield return Until(()=>!war.Preparing,30,"troops reach defense post");
            var units=new List<RtsUnitStatus>();var limit=Time.realtimeSinceStartup+60;
            while(war.Active&&Time.realtimeSinceStartup<limit)
            {
                war.CopyStatus(units);var enemy=units.Where(u=>u.Team==1&&u.Health>0).OrderBy(u=>Vector3.Distance(u.Unit.transform.position,war.DefensePost)).FirstOrDefault();
                if(enemy.Unit!=null){war.SelectAll();war.Command(enemy.Unit.transform.position,enemy.Unit.GetComponentInChildren<Collider>(),false);war.HeroAction("technique");}
                yield return UxExperienceRoute.Wait(.55f);
            }
            Check(war.LastResolvedVictory==true,"real RTS victory");yield return Talk(f,Chapter01Log.Camp);
            yield return Walk(f,chapter.TargetPosition);yield return Until(()=>s.HasFact("ch01:mill-arrival"),3,"mill arrival");
            yield return Talk(f,Chapter01Log.Mill);yield return Talk(f,Chapter01Log.Mill);yield return Fight(f);
            yield return Talk(f,Chapter01Log.Camp);Check(chapter.IsComplete,"Chapter I complete through missions");
            var dungeon=UnityEngine.Object.FindAnyObjectByType<DungeonExpedition>();Check(dungeon.Travel(true),"unlocked Ruins travel");
            f.CameraRig.FollowTarget=null;f.CameraRig.SetZoom(8.5f);f.CameraRig.FocusOn(new Vector3(80,0,0));yield return UxExperienceRoute.Wait(.4f);yield return Capture("04-mission-ruins");
            Check(dungeon.Travel(false),"return from Ruins");yield return Travel(f,true);
            foreach(var b in s.State.Buildings.Where(b=>!b.ProductionPaused).ToArray())SettlementOperations.SetProduction(s.State,s.Settlement,b,false);
            Check(d.Save(f.SlotPath),"final standalone save");File.WriteAllText(Path.Combine(Folder,"save-path.txt"),f.SlotPath);
            f.ShowMain();Check(f.Front.Controls["continue"].interactable,"Continue enabled");
            yield return Resume(f);
        }
        static void CheckRacialVisual(DemoFlow f)
        {
            var state=f.Session.State;if(state.RaceId!="elf"&&state.RaceId!="dwarf")return;
            var model=f.Director.Hero.GetComponent<CharacterVisualPresenter>().Model;
            var id=model==null?null:model.GetComponent<RacialVisualIdentity>();
            Check(id!=null&&id.RaceId==state.RaceId&&id.ClassId==state.ClassId,"native racial FBX candidate "+state.RaceId+" "+state.ClassId);
            var rig=model.GetComponent<HumanoidVisualRig>();Check(rig!=null&&rig.IsUsable&&rig.Animator.avatar.isHuman,"native racial Humanoid");
            Check(model.GetComponentsInChildren<Renderer>().All(r=>r.sharedMaterials.All(m=>m!=null&&m.shader.isSupported)),"native racial materials supported");
            var bounds=new Bounds();var first=true;
            foreach(var renderer in model.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                var mesh=new Mesh();renderer.BakeMesh(mesh);
                foreach(var vertex in mesh.vertices){var point=renderer.transform.TransformPoint(vertex);if(first){bounds=new Bounds(point,Vector3.zero);first=false;}else bounds.Encapsulate(point);}
                UnityEngine.Object.Destroy(mesh);
            }
            Check(!first&&bounds.size.y>id.HeightMeters*.9f&&bounds.size.y<id.HeightMeters*1.12f,"native animated racial height "+bounds.size.y.ToString("F3")+"m");
        }
        static IEnumerator InspectRacialPose(DemoFlow f)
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
        public static IEnumerator Resume(DemoFlow f)
        {
            Check(PrototypeSaveStore.Load(f.SlotPath,f.Session.Rules,out var expected),"read isolated save");
            f.Front.Controls["continue"].onClick.Invoke();
            yield return Until(()=>f.IsPlaying&&!f.Session.SettlementTravel.Pending,30,"Continue from standalone menu");
            f.Session.Paused=true;
            var actual=f.Session.State;
            yield return InspectRacialPose(f);
            Check(actual.ClassId==expected.ClassId&&actual.RaceId==expected.RaceId,"persistent identity");
            Check(actual.Gold==expected.Gold&&actual.Wood==expected.Wood&&actual.Food==expected.Food&&actual.Experience==expected.Experience,"no duplicate resources / XP");
            Check(actual.Kingdom.Level==expected.Kingdom.Level,"persistent kingdom level");
            Check(JsonUtility.ToJson(new Items{Values=actual.Items.ToArray()})==JsonUtility.ToJson(new Items{Values=expected.Items.ToArray()}),"persistent inventory");
            Check(actual.Buildings.Count==expected.Buildings.Count&&actual.Buildings.Select(b=>b.Id+":"+b.Level+":"+b.Position).SequenceEqual(expected.Buildings.Select(b=>b.Id+":"+b.Level+":"+b.Position)),"persistent buildings and improvements");
            Check(actual.Army.Select(a=>a.Id+":"+a.Role+":"+a.Health).SequenceEqual(expected.Army.Select(a=>a.Id+":"+a.Role+":"+a.Health)),"persistent troops");
            Check(actual.Companions.Select(c=>JsonUtility.ToJson(c)).SequenceEqual(expected.Companions.Select(c=>JsonUtility.ToJson(c))),"persistent companions and equipment");
            Check(expected.Facts.All(actual.Facts.Contains),"persistent missions");
            Check(actual.InPlayerSettlement==expected.InPlayerSettlement,"persistent additive region");
            yield return Capture("05-continue");
        }
        [Serializable]sealed class Items {public ItemStack[] Values;}
    }
}
