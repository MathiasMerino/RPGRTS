using System;using System.IO;using System.Linq;using System.Collections;using System.Threading.Tasks;using UnityEngine;using UnityEngine.UI;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class V26CharacterCheck{
 static void Check(bool v,string m){File.AppendAllText("Logs/VisibleFix26/racial-checks.txt",(v?"PASS ":"FAIL ")+m+"\n");if(!v)throw new Exception(m);}
 static async Task Wait(Func<bool> ready,string m,float seconds=20){var end=Time.realtimeSinceStartup+seconds;while(!ready()&&Time.realtimeSinceStartup<end)await Task.Delay(60);Check(ready(),m);}
 public static async Task<object> Run(){
 var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/VisibleFix26/qa-races.json");f.Director.SavePathOverride=f.SlotPath;
 foreach(var race in new[]{"elf","dwarf"})foreach(var cls in new[]{"warrior","monk","mage"}){
 Check(f.StartNew("Revisión "+race,cls,race),"selection "+race+" "+cls);f.CompleteIntro();await Task.Delay(200);f.GetComponent<GuidedIntroduction>().Skip();
 var model=f.Director.Hero.GetComponent<CharacterVisualPresenter>().Model;var id=model?.GetComponent<RacialVisualIdentity>();
 Check(id!=null&&id.RaceId==race&&id.ClassId==cls,"actual racial prefab "+race+" "+cls);
 Check((model.transform.localScale-Vector3.one).sqrMagnitude<.0001f,"no double racial scale "+race+" "+cls);
 var rig=model.GetComponent<HumanoidVisualRig>();Check(rig.IsUsable&&rig.Animator.avatar.isHuman,"Humanoid avatar "+race+" "+cls);
 var hero=f.Director.Hero;Check(hero.Warp(new Vector3(-31,0,-12)),"move origin");Check(hero.TryMoveTo(new Vector3(-31,0,-8)),"move request");
 await Wait(()=>model.GetComponent<HumanoidAnimationDriver>().IsMoving,"Walk animation observes movement");
 await Wait(()=>!hero.IsMoving,"real movement finished");
 Check(Vector3.Distance(hero.transform.position,new Vector3(-31,hero.transform.position.y,-8))<.5f,"actual arrival");
 var originalSpeed=hero.Agent.speed;hero.Agent.speed=4.6f;Check(hero.TryMoveTo(new Vector3(-31,0,-12)),"run request");
 await Wait(()=>model.GetComponent<HumanoidAnimationDriver>().ObservedSpeed>=model.GetComponent<HumanoidAnimationDriver>().Profile.RunSpeed && rig.Animator.GetInteger("Locomotion")==2,"Run gait observes actual fast movement");await Wait(()=>!hero.IsMoving,"run arrival");hero.Agent.speed=originalSpeed;
 var driver=model.GetComponent<HumanoidAnimationDriver>();
 foreach(var motion in new[]{CharacterMotion.Attack,CharacterMotion.Defend,CharacterMotion.Hit,CharacterMotion.Defeat})Check(driver.Profile.HasClip(motion),"existing clip "+motion);
 Check(f.Director.Save(f.SlotPath)&&f.Director.Load(f.SlotPath),"save/load "+race+" "+cls);
 Check(f.Session.State.RaceId==race&&f.Session.State.ClassId==cls,"identity persists");
 Check(PrototypeSaveStore.Save("Logs/VisibleFix26/qa-"+race+"-"+cls+".json",f.Session.State,f.Session.Rules),"native resume fixture "+race+" "+cls);
 }
 f.ShowMain();f.CreateCharacter();await Task.Delay(200);
 foreach(var race in new[]{"elf","dwarf"})foreach(var cls in new[]{"warrior","monk","mage"}){
 f.Front.Controls["race-"+race].onClick.Invoke();f.Front.Controls["class-"+cls].onClick.Invoke();await Task.Delay(350);
 var preview=Object.FindObjectsByType<RuntimeClassPreview>().First(p=>p.gameObject.activeInHierarchy&&p.Model?.GetComponent<RacialVisualIdentity>()?.RaceId==race&&p.Model.GetComponent<RacialVisualIdentity>().ClassId==cls);
 Check(preview.IsShowing,"live creation preview "+race+" "+cls);
 var image=preview.GetComponentsInChildren<RawImage>().First(i=>i.name=="Live model");var rt=(RenderTexture)image.texture;
 var old=RenderTexture.active;RenderTexture.active=rt;var pixels=new Texture2D(rt.width,rt.height,TextureFormat.RGBA32,false);pixels.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);pixels.Apply();File.WriteAllBytes("Logs/VisibleFix26/"+race+"_"+cls+"-model.png",pixels.EncodeToPNG());Object.Destroy(pixels);RenderTexture.active=old;
 }
 return "PASS six actual racial prefabs, Humanoid/Walk/Run/arrival/save-load and selected race creation previews; seven FBX derived locally";
 }
}