using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using Aethernia;using Object=UnityEngine.Object;
public static class PF27SkeletonCheck{
 static readonly string dir="Logs/PresentationFix27/";
 static void Check(bool b,string m){File.AppendAllText(dir+"skeleton-checks.txt",(b?"PASS ":"FAIL ")+m+"\n");if(!b)throw new Exception(m);}
 static async Task Wait(Func<bool> ready,string m,float seconds=10){var end=Time.realtimeSinceStartup+seconds;while(!ready()&&Time.realtimeSinceStartup<end)await Task.Delay(35);Check(ready(),m);}
 public static async Task<object> Run(){
 var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath(dir+"qa-skeleton.json");f.Director.SavePathOverride=f.SlotPath;
 Check(f.StartNew("QA animacion","warrior","human"),"private main game");f.CompleteIntro();f.GetComponent<GuidedIntroduction>().Skip();f.Session.Paused=false;
 var e=f.Director.Encounter;var hero=f.Director.Hero;Check(hero.Warp(new Vector3(-31,0,-12)),"safe hero ground");
 var model=hero.GetComponent<CharacterVisualPresenter>().Model;Check(!model.SwordVisible,"exploration weapon hidden");
 Check(e.BeginAt(new Vector3(-31,0,-6),42),"actual encounter begins");await Task.Delay(80);
 var v=Object.FindAnyObjectByType<EnemyCombatVisual>().Visual;Check(v!=null&&v.name.Contains("visual"),"actual enemy visual spawned");
 var a=v.GetComponent<HumanoidVisualRig>().Animator;var oldCull=a.cullingMode;a.cullingMode=AnimatorCullingMode.AlwaysAnimate;
 var rows=new List<object>();var feet=new List<Vector3>();var starts=v.transform.position;bool hasWalk=false,hasRun=false;float maxSpeed=0;var moved=0f;
 try{
 async Task Observe(string stage,float seconds){var until=Time.realtimeSinceStartup+seconds;while(Time.realtimeSinceStartup<until){
 var speed=a.GetFloat("Speed");maxSpeed=Mathf.Max(maxSpeed,speed);moved=Mathf.Max(moved,Vector3.Distance(starts,v.transform.position));
 var clips=a.GetCurrentAnimatorClipInfo(0);hasWalk|=clips.Any(c=>c.weight>.1f&&c.clip.name.Contains("Walk"));hasRun|=clips.Any(c=>c.weight>.1f&&c.clip.name.Contains("Run"));
 var foot=v.transform.InverseTransformPoint(a.GetBoneTransform(HumanBodyBones.LeftFoot).position);feet.Add(foot);
 rows.Add(new{stage,speed,position=v.transform.position.ToString(),foot=foot.ToString(),clips=clips.Select(c=>new{c.clip.name,c.weight}).ToArray()});await Task.Delay(35);
 }}
 if(e.Battle.Phase==TurnPhase.Player)Check(e.RequestEndTurn(),"yield actual turn to enemy"); await Observe("real enemy approach",4.8f); File.WriteAllText(dir+"skeleton-first-attempt.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));
 Check(moved>.3f&&maxSpeed>.1f,"AI physically approaches and drives Speed");Check(hasWalk||hasRun,"AI locomotion contains existing walk/run clip");
 await Wait(()=>e.Battle.Phase==TurnPhase.Player,"enemy turn completes");
 Check(model.SwordVisible&&f.Session.State.Weapon=="training-sword","real equipped sword shown in combat");
 Check(e.TrySelect(e.Enemy.GetComponentInChildren<Collider>()),"enemy selected");e.Approach();await Wait(()=>!hero.IsMoving,"hero approach ends");
 var seq=e.Battle.LastHeroResolution.Sequence;e.Attack();await Wait(()=>e.Battle.LastHeroResolution.Sequence>seq,"real hero attack resolves");Check(e.Battle.LastHeroResolution.Accepted,"attack accepted");
 f.CameraRig.FollowTarget=null;f.CameraRig.SetZoom(4);f.CameraRig.FocusOn((hero.transform.position+e.EnemyPosition)*.5f);await Task.Delay(250);
 bool done=false;System.Collections.IEnumerator Capture(){yield return DemoPlayerCapture.Save(dir+"rpg-equipment-1920.png",1920,1080);done=true;}f.StartCoroutine(Capture());await Wait(()=>done,"combat capture");
 // QA-only agent speed/route checks the existing visual's two gaits, not a new AI rule.
 e.Enemy.Stop();Check(e.Enemy.Warp(new Vector3(-31,0,-5)),"skeleton QA start");e.Enemy.Agent.speed=1.4f;
 Check(e.Enemy.TryMoveTo(new Vector3(-31,0,-8)),"existing agent walk route");await Observe("QA agent walk",1.6f);
 e.Enemy.Stop();e.Enemy.Agent.speed=4.8f;Check(e.Enemy.TryMoveTo(new Vector3(-31,0,-2)),"existing agent run route");await Observe("QA agent run",1.4f);
 Check(hasWalk&&hasRun,"both existing Walk and Run clips actually weighted");Check(feet.Any(x=>Vector3.Distance(x,feet[0])>.025f),"feet deform across sampled frames");
 File.WriteAllText(dir+"skeleton-samples.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));
 var oldWeapon=f.Session.State.Weapon;e.Clear();f.Session.SetMode(PrototypeMode.Exploration);await Task.Delay(550);Check(!model.SwordVisible&&f.Session.State.Weapon==oldWeapon,"exploration hides weapon without unequipping");
 Check(f.Director.Save(f.SlotPath)&&f.Continue(),"save and continue");await Task.Delay(200);
 Check(f.Session.State.Weapon==oldWeapon&&!hero.GetComponent<CharacterVisualPresenter>().Model.SwordVisible,"equipment persisted without floating sword");
 return new{result="PASS real AI approach, Walk/Run deformation, combat weapon context, accepted RPG attack and save/load",samples=rows.Count,moved,maxSpeed};
 }finally{if(a!=null)a.cullingMode=oldCull;e.Clear();f.Session.SetMode(PrototypeMode.Exploration);}
 }
}