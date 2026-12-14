using System;using System.IO;using System.Linq;using System.Collections;using System.Threading.Tasks;using UnityEngine;using UnityEngine.AI;using UnityEngine.UI;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class V26PlayCheck{
 static void Check(bool v,string m){File.AppendAllText("Logs/VisibleFix26/checks.txt",(v?"PASS ":"FAIL ")+m+"\n");if(!v)throw new Exception(m);}
 static async Task Wait(Func<bool> f,string m,float seconds=20){var end=Time.realtimeSinceStartup+seconds;while(!f()&&Time.realtimeSinceStartup<end)await Task.Delay(60);Check(f(),m);}
 public static async Task Shot(DemoFlow f,string name){foreach(var w in new[]{1920,1366}){bool done=false;IEnumerator Save(){yield return DemoPlayerCapture.Save("Logs/VisibleFix26/"+name+"-"+w+".png",w,w==1920?1080:768);done=true;}f.StartCoroutine(Save());await Wait(()=>done,"capture "+name+" "+w);}}
 public static async Task<object> Run(){
 Check(Application.isPlaying,"Play active");var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/VisibleFix26/qa-bugs.json");f.Director.SavePathOverride=f.SlotPath;
 Check(f.StartNew("Revisión","warrior","human"),"private new game");f.CompleteIntro();var frame=Time.frameCount;await Wait(()=>Time.frameCount>frame+10,"frames advance");f.GetComponent<GuidedIntroduction>().Skip();
 var wagon=Object.FindObjectsByType<InteractionPoint>().Single(p=>p.FactId==Chapter01Log.Wagon);var cart=wagon.transform.Find("Carreta de Elia");var box=cart.GetComponent<BoxCollider>();var hero=f.Director.Hero;
 var floor=box.bounds.center;floor.y=hero.transform.position.y;
 await Wait(()=>!NavMesh.SamplePosition(floor,out _,.12f,NavMesh.AllAreas),"cart floor excluded from nav");
 Check(box.enabled&&cart.GetComponent<NavMeshObstacle>().carving,"cart physical and nav protection enabled");
 Check(hero.Warp(cart.TransformPoint(new Vector3(-1.7f,0,-.4f))),"cart side accessible");
 var direction=cart.TransformDirection(Vector3.right);
 bool inside=false;
 for(int i=0;i<26;i++){hero.MoveDirect(direction*.12f,.04f);await Task.Delay(40);var local=box.transform.InverseTransformPoint(hero.transform.position+Vector3.up*.6f)-box.center;inside|=Mathf.Abs(local.x)<box.size.x*.5f-.01f&&Mathf.Abs(local.y)<box.size.y*.5f&&Mathf.Abs(local.z)<box.size.z*.5f-.01f;}
 hero.EndDirectControl();Check(!inside,"actual direct movement cannot enter cart");
 Check(!hero.TryMoveTo(floor),"click movement inside cart rejected");
 var commands=Object.FindAnyObjectByType<PlayerCommands>();Check(commands.HasInteractionSight(wagon),"cargo interaction line of sight remains");
 f.CameraRig.FollowTarget=null;f.CameraRig.SetZoom(6);f.CameraRig.FocusOn(wagon.transform.position);await Task.Delay(450);await Shot(f,"cart-fixed");
 var oldNpcs=Object.FindObjectsByType<InteractionPoint>().Where(p=>p.FactId=="ux02-guard"||p.FactId=="ux02-recruiter"||p.FactId=="demo-patrol").ToArray();
 Check(oldNpcs.All(p=>p.GetComponentInChildren<HumanoidVisualRig>()?.IsUsable==true),"three replacement NPC rigs valid");
 var guard=oldNpcs.Single(p=>p.FactId=="ux02-guard");f.CameraRig.FocusOn(guard.transform.position+Vector3.up*.8f);f.CameraRig.SetZoom(4);await Task.Delay(400);await Shot(f,"guard-fixed");
var mill=GameObject.Find("V26 | Windmill of the frontier");Check(mill!=null,"new measured mill in actual main");
 Check(!NavMesh.SamplePosition(mill.transform.position,out _,.2f,NavMesh.AllAreas),"mill collision excluded from nav");
 Check(mill.GetComponentsInChildren<Renderer>().All(r=>r.sharedMaterials.All(m=>m!=null&&m.shader.isSupported)),"mill materials supported");
 f.CameraRig.FocusOn(mill.transform.position+Vector3.up*2);f.CameraRig.SetZoom(8);await Task.Delay(500);await Shot(f,"mill-fixed");
 var war=f.Director.Rts;Check(war.BeginPreparation(hero),"RTS begins after scene collision fixes");war.SelectAll();Check(war.Command(war.PreparationTarget,null,false),"real RTS formation move");
 await Wait(()=>war.PreparationStep>=2,"troops reach first marker");
 var panel=f.ExistingHud.transform.Find("Campaign formation").GetComponent<RectTransform>();
 var overlay=f.GetComponent<DemoRtsOverlay>();var field=typeof(DemoRtsOverlay).GetField("panel",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);var other=(RectTransform)field.GetValue(overlay);
 Rect CanvasRect(RectTransform x){var points=new Vector3[4];x.GetWorldCorners(points);return new Rect(points[0],points[2]-points[0]);}
 Check(!CanvasRect(panel).Overlaps(CanvasRect(other)),"formation panel and hero actions do not overlap");
 panel.Find("Line formation").GetComponent<Button>().onClick.Invoke();Check(f.Session.State.Campaign03.Formation==1,"existing line formation action preserved");
 f.CameraRig.FollowTarget=hero;f.CameraRig.SetZoom(10);await Task.Delay(500);await Shot(f,"rts-toolbar-fixed");
 war.Clear();f.Session.SetMode(PrototypeMode.Exploration);Check(f.Director.Save(f.SlotPath)&&f.Director.Load(f.SlotPath),"save/load preserved");
 return "PASS cart direct/click movement, interaction, NPC rigs, mill/nav, RTS move/arrival/layout/formation and save/load";
 }
}