using System;using System.IO;using System.Linq;using System.Collections;using System.Threading.Tasks;using UnityEngine;using Aethernia;using Object=UnityEngine.Object;
public static class PF27PlayChecks{
 static void Check(bool b,string s){File.AppendAllText("Logs/PresentationFix27/checks.txt",(b?"PASS ":"FAIL ")+s+"\n");if(!b)throw new Exception(s);}
 static async Task Wait(Func<bool> ready,string s,float timeout=12){var end=Time.realtimeSinceStartup+timeout;while(!ready()&&Time.realtimeSinceStartup<end)await Task.Delay(40);Check(ready(),s);}
 public static async Task Shot(DemoFlow f,string name){foreach(var w in new[]{1920,1366}){bool done=false;IEnumerator Save(){yield return DemoPlayerCapture.Save("Logs/PresentationFix27/"+name+"-"+w+".png",w,w==1920?1080:768);done=true;}f.StartCoroutine(Save());await Wait(()=>done,"capture "+name+" "+w);}}
 public static async Task<object> Run(){
 var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/PresentationFix27/qa-main.json");f.Director.SavePathOverride=f.SlotPath;
 Check(f.StartNew("QA limpieza","warrior","human"),"new private warrior");f.CompleteIntro();await Task.Delay(300);f.GetComponent<GuidedIntroduction>().Skip();
 var model=f.Director.Hero.GetComponent<CharacterVisualPresenter>().Model;
 Check(model.ContextualEquipment&&!model.SwordVisible,"base sword hidden despite real inventory");Check(f.Session.State.Weapon=="training-sword","weapon inventory unchanged");
 var shields=model.GetComponentsInChildren<Transform>(true).Where(t=>t.name.IndexOf("shield",StringComparison.OrdinalIgnoreCase)>=0).ToArray();Check(shields.Length>0&&shields.All(t=>!t.gameObject.activeInHierarchy),"cosmetic shield preserved inactive");
 var chapter=f.Session.Chapter01;foreach(var objective in Chapter01Log.Missions[0].Objectives)typeof(Chapter01Flow).GetMethod("Record",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(chapter,new object[]{objective.Key,true});
 var milestone=f.GetComponent<KingdomManagementWorld>();await Wait(()=>milestone.NoticeVisible,"existing kingdom level notice");Check(!chapter.NoticeVisible,"duplicate chapter notice absent");Check(milestone.LevelNotices==1,"one real level event");
 await Shot(f,"single-level");
 var npcData=new System.Collections.Generic.List<object>();
 foreach(var point in Object.FindObjectsByType<InteractionPoint>().Where(p=>p.GetComponentInChildren<HumanoidVisualRig>()!=null)){
 var active=point.GetComponentInChildren<CharacterVisualModel>();var a=active.GetComponent<HumanoidVisualRig>().Animator;var old=a.cullingMode;a.cullingMode=AnimatorCullingMode.AlwaysAnimate;await Task.Delay(120);
 try{var hands=new[]{HumanBodyBones.LeftHand,HumanBodyBones.RightHand}.Select(b=>active.transform.InverseTransformPoint(a.GetBoneTransform(b).position)).ToArray();
 Check(hands.All(v=>Mathf.Abs(v.x)>.15f&&v.y>.4f&&v.y<1.4f),"hands outside torso "+point.FactId);npcData.Add(new{point.FactId,model=active.name,hands=hands.Select(v=>v.ToString()).ToArray()});
 }finally{a.cullingMode=old;}
 }
 File.WriteAllText("Logs/PresentationFix27/hands-after.json",Newtonsoft.Json.JsonConvert.SerializeObject(npcData,Newtonsoft.Json.Formatting.Indented));
 f.ShowMain();f.CreateCharacter();await Task.Delay(120);
 foreach(var race in new[]{"human","elf","dwarf","orc"}){
 f.Front.Controls["race-"+race].onClick.Invoke();f.Front.Controls["class-warrior"].onClick.Invoke();await Task.Delay(200);
 var preview=Object.FindObjectsByType<RuntimeClassPreview>().First(x=>x.IsShowing&&x.Model?.GetComponent<RacialVisualIdentity>()?.ProvisionalFallback==true);
 Check(!preview.Model.SwordVisible&&preview.Model.transform.localScale==Vector3.one,"clean unarmed native-scale preview "+race);
 if(race!="human")Check(preview.GetComponentInParent<DemoFrontEnd>().GetComponentsInChildren<TMPro.TMP_Text>().Any(t=>t.text.Contains("Cuerpo humano provisional")),"honest provisional label "+race);
 await Shot(f,"selection-"+race);
 }
 return "PASS single level banner, visible hands for all7NPC, four clean unarmed warrior previews. Racial artwork explicitly pending; no four distinct racial models claimed.";
 }
}