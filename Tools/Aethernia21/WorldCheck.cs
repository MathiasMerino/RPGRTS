using System;using System.IO;using System.Linq;using System.Collections;using System.Threading.Tasks;using UnityEngine;using UnityEngine.AI;using UnityEngine.UI;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class A21WorldCheck{
 static void Check(bool b,string s){File.AppendAllText("Logs/Aethernia21/world-checks.txt",(b?"PASS ":"FAIL ")+s+"\n");if(!b)throw new Exception(s);}
 public static async Task<object> Run(){
 var f=Object.FindAnyObjectByType<DemoFlow>();f.Director.Encounter.Clear();f.Director.Rts.Clear();f.GetComponent<KingdomPanel>()?.Close();f.GetComponent<RegionalMapView>()?.Close();f.ExistingHud.ClosePanels();f.Session.SetMode(PrototypeMode.Exploration);
 f.SlotPath=Path.GetFullPath("Logs/Aethernia21/qa-world.json");f.Director.SavePathOverride=f.SlotPath;
 Check(f.StartNew("Revisión","warrior","human"),"isolated main game");f.CompleteIntro();await Task.Delay(200);f.GetComponent<GuidedIntroduction>().Skip();
 var root=GameObject.Find("Aethernia21 | residential courts");Check(root!=null&&root.activeInHierarchy,"new sector in main");
 Check(!NavMesh.SamplePosition(new Vector3(-8,0,16),out _,.3f,NavMesh.AllAreas),"house footprint not walkable");
 var box=root.GetComponentsInChildren<BoxCollider>().First(c=>c.name=="A21 physical footprint"&&c.bounds.Contains(new Vector3(-8,1,16)));
 Check(Physics.RaycastAll(new Vector3(-12,1,16),Vector3.right,8,~0,QueryTriggerInteraction.Ignore).Any(h=>h.collider==box),"physical collision hits house wall");
 var hero=f.Director.Hero;Check(hero.Warp(new Vector3(-8,0,10)),"approach new courtyard");
 Check(hero.TryMoveTo(new Vector3(-8,0,21)),"route around house accepted");
 Check(hero.LastPathLength>11,"route avoids footprint rather than crossing it");
 var end=Time.realtimeSinceStartup+20;bool crossed=false;
 while(Vector3.Distance(hero.transform.position,new Vector3(-8,hero.transform.position.y,21))>.5f&&Time.realtimeSinceStartup<end){
 crossed|=box.bounds.Contains(hero.transform.position+Vector3.up);await Task.Delay(50);
 }
 Check(Vector3.Distance(hero.transform.position,new Vector3(-8,hero.transform.position.y,21))<.6f&&!crossed,"hero actually walked around house without crossing wall");
 Check(root.GetComponentsInChildren<Renderer>().SelectMany(r=>r.sharedMaterials).All(m=>m!=null&&m.shader.isSupported&&m.shader.name!="Hidden/InternalErrorShader"),"new sector materials render");
 Check(Object.FindObjectsByType<VillagerAppearance>().Length==4,"four original human villagers varied");
 Check(hero.Warp(new Vector3(-28,1.45f,1)),"raised RPG start");var e=f.Director.Encounter;
 Check(e.BeginAt(new Vector3(-25,1.45f,4),17421),"RPG starts");
 Check(e.TrySelect(e.Enemy.GetComponentInChildren<Collider>()),"enemy selected");
 var view=Object.FindAnyObjectByType<EnemyCombatVisual>().Visual;Check(view!=null&&view.GetComponentsInChildren<SkinnedMeshRenderer>().Any(m=>AssetDatabase.GetAssetPath(m.sharedMesh).Contains("Skeleton_Base")),"rendered enemy is actual Skeleton mesh");
 var animator=view.GetComponent<HumanoidVisualRig>().Animator;var before=animator.GetCurrentAnimatorStateInfo(0).normalizedTime;await Task.Delay(350);
 Check(animator.isInitialized&&animator.enabled&&animator.GetCurrentAnimatorStateInfo(0).length>0&&animator.GetCurrentAnimatorStateInfo(0).normalizedTime!=before,"enemy animation actually advances");
 f.CameraRig.FollowTarget=hero;f.CameraRig.SetZoom(9);await Task.Delay(350);
 foreach(var width in new[]{1920,1366}){bool done=false;IEnumerator Capture(){yield return DemoPlayerCapture.Save("Logs/Aethernia21/rpg-skeleton-"+width+".png",width,width==1920?1080:768);done=true;}f.StartCoroutine(Capture());end=Time.realtimeSinceStartup+15;while(!done&&Time.realtimeSinceStartup<end)await Task.Delay(75);Check(done,"actual RPG screenshot "+width);}
 e.Clear();f.Session.SetMode(PrototypeMode.Exploration);await Task.Delay(150);
 f.ExistingHud.ClosePanels();var hud=f.ExistingHud.CompactView;f.ExistingHud.GetComponentsInChildren<Button>(true).Single(b=>b.name=="Ayuda").onClick.Invoke();await Task.Delay(100);
 var button=hud.HelpPanel.GetComponentsInChildren<Button>(true).Single(b=>b.name=="Replay introduction");
 Check(button.gameObject.activeInHierarchy,"replay button available in existing help");button.onClick.Invoke();await Task.Delay(150);
 Check(!hud.HelpOpen&&f.GetComponent<GuidedIntroduction>().Visible&&f.GetComponent<GuidedIntroduction>().Step==0,"help button actually restarts tutorial");
 f.GetComponent<GuidedIntroduction>().Skip();
 return "PASS collisions / real courtyard navigation / URP / villagers / independent animated Skeleton / help replay; no human artistic approval";
 }
}