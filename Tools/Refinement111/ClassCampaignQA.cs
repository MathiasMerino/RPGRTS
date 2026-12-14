using System;using System.IO;using System.Linq;using System.Reflection;using System.Collections;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using UnityEngine.UI;using Aethernia;using Object=UnityEngine.Object;
public static class R111ClassCampaignQA{
static DemoFlow f;static bool done,resume;static Exception error;static List<object> learned=new(),cases=new();
static IEnumerator Drive(IEnumerator route){var stack=new Stack<IEnumerator>();stack.Push(route);while(stack.Count>0){bool more=false;object value=null;try{more=stack.Peek().MoveNext();if(more)value=stack.Peek().Current;}catch(Exception e){error=e;break;}if(!more){stack.Pop();continue;}if(value is IEnumerator sub)stack.Push(sub);else yield return value;}done=true;}
static IEnumerator ContinueLevels(){
 while(true){var view=Object.FindAnyObjectByType<LevelCelebrationView>();
 if(view!=null&&view.ReadyToConfirm&&f.Session.State.HeroLevel>=3){yield return new WaitForSecondsRealtime(.55f);if(view.ReadyToConfirm){view.ContinueButton.onClick.Invoke();var sheet=Object.FindAnyObjectByType<ProgressionPanelView>();for(int branch=1;branch<=2;branch++){int before=ProgressionOperations.AvailablePoints(f.Session.State);if(sheet.TryLearnActiveTalent(branch))learned.Add(new{cls=f.Session.State.ClassId,branch,level=f.Session.State.HeroLevel,pointsBefore=before,pointsAfter=ProgressionOperations.AvailablePoints(f.Session.State)});}}}yield return null;
 }}
public static Task<object> ResumeWarrior(){resume=true;return Run();}
public static async Task<object> Run(){
 f=Object.FindAnyObjectByType<DemoFlow>();cases.Clear();learned.Clear();Directory.CreateDirectory("Logs/Refinement111/classes");
 try{foreach(var cls in new[]{"warrior","mage","monk"}){
 bool reuse=resume&&cls=="warrior";
 if(reuse){if(!f.Session.Chapter01.IsComplete||f.Session.State.ClassId!="warrior"||f.Session.State.RaceId!="human"||!Path.GetFullPath(f.SlotPath).Contains(Path.Combine("Logs","Chapter01")))throw new Exception("Expected previous actual new-game warrior checkpoint");resume=false;}
 else{
 f.ShowMain();f.Front.ChooseRace("human");done=false;error=null;
 var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Aethernia.Tests.Editor.Chapter01Tests")).First(t=>t!=null);
 var watch=f.StartCoroutine(ContinueLevels());try{
 f.StartCoroutine(Drive((IEnumerator)type.GetMethod("Route",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{cls,true,cls=="mage"})));
 float end=Time.realtimeSinceStartup+550;while(!done&&Time.realtimeSinceStartup<end)await Task.Delay(100);
 if(!done)throw new TimeoutException("Native full class route "+cls);if(error!=null)throw error;
 while(f.Session.SettlementTravel.Pending)await Task.Delay(70);await Task.Delay(1700);
 }finally{f.StopCoroutine(watch);}
 }
 if(!f.Session.Chapter01.IsComplete)throw new Exception("Chapter I incomplete "+cls);
 var view=Object.FindAnyObjectByType<LevelCelebrationView>();if(view.Visible){while(!view.ReadyToConfirm)await Task.Delay(50);view.ContinueButton.onClick.Invoke();}
 f.ExistingHud.SelectPage(ExplorationPage.Character);await Task.Delay(100);
 f.ExistingHud.GetComponentsInChildren<Button>().Single(b=>b.name=="Character tab 1").onClick.Invoke();await Task.Delay(100);
 var state=f.Session.State;
 foreach(int branch in new[]{1,2}){
 var defs=WorldExpansionRules.Shared.Skills.Where(x=>x.ClassId==cls).ToArray();int idx=branch-1;if(cls=="mage")idx=1-idx;var def=defs[idx];
 if(!ProgressionOperations.CanLearnCampaignTalent(state,def))continue;
 int before=ProgressionOperations.AvailablePoints(state);
 f.ExistingHud.GetComponentsInChildren<Button>().Single(b=>b.name=="Active talent "+branch).onClick.Invoke();await Task.Delay(100);
 var confirm=f.ExistingHud.GetComponentsInChildren<Button>().Single(b=>b.name=="Confirm talent");if(!confirm.interactable)throw new Exception("Actual learn button disabled");
 confirm.onClick.Invoke();await Task.Delay(70);if(ProgressionOperations.AvailablePoints(state)!=before-1)throw new Exception("Active cost mismatch");
 learned.Add(new{cls,branch,level=state.HeroLevel,pointsBefore=before,pointsAfter=ProgressionOperations.AvailablePoints(state),via="actual tree button"});
 }
 var abilities=WorldExpansionRules.Shared.Skills.Where(s=>s.ClassId==cls&&s.MinimumLevel<=state.HeroLevel).ToArray();
 if(abilities.Any(s=>!ProgressionOperations.HasCampaignTalent(state,s.Id)))throw new Exception("Earned active acquisition missing "+cls);
 if(!ProgressionOperations.Valid(state,f.Session.Rules))throw new Exception("Native save validation failed "+cls);
 await Shot(cls+"-tree");f.ExistingHud.ClosePanels();
 string destination=Path.GetFullPath("Logs/Refinement111/classes/"+cls+"-chapter1.json");if(!f.Director.Save(destination))throw new Exception("Native class checkpoint");
 cases.Add(new{cls,chapter1=true,state.HeroLevel,state.Experience,state.Health,known=abilities.Select(a=>a.Id).ToArray(),points=ProgressionOperations.AvailablePoints(state),save=destination});Write(null);
 }return Write(null);}catch(Exception e){Write(e);throw;}
}
static object Write(Exception e){var result=new{success=e==null,cases,learned,error=e?.ToString(),limits="Three actual new-game Chapter I routes (mage negotiates). Level continuation uses actual button, active purchases use earned points; end-of-route purchase uses actual tree/confirmation UI. QA warps, seed and scripted native commands; no injected XP/resources/facts/victories. Not all I-V or every active-effect test."};var json=Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented);File.WriteAllText("Logs/Refinement111/classes-result.json",json);if(e!=null)File.WriteAllText("Logs/Refinement111/classes-failure-"+DateTime.UtcNow.ToString("HHmmss")+".json",json);return result;}
static async Task Shot(string name){bool finished=false;IEnumerator Take(){yield return DemoPlayerCapture.Save("Logs/Refinement111/"+name+".png",1920,1080);finished=true;}f.StartCoroutine(Take());while(!finished)await Task.Delay(60);}
}