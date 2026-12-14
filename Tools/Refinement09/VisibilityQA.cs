using System;using System.IO;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Threading.Tasks;using System.Diagnostics;using UnityEngine;using UnityEngine.AI;using Aethernia;using Object=UnityEngine.Object;
public static class Refine09VisibilityQA
{
 static List<string> checks=new();static void Check(bool b,string s){if(!b)throw new Exception(s);checks.Add(s);}
 static async Task Shot(DemoFlow f,string name){bool done=false;IEnumerator Take(){yield return DemoPlayerCapture.Save("Logs/Refinement09/"+name+".png",1920,1080);done=true;}f.StartCoroutine(Take());float until=Time.realtimeSinceStartup+20;while(!done&&Time.realtimeSinceStartup<until)await Task.Delay(40);Check(done,"native capture "+name);}
 public static async Task<object> Run()
 {
    Check(Application.isPlaying,"real MAIN Play");var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/Refinement09/visibility-private.json");f.Director.SavePathOverride=f.SlotPath;
    Check(f.StartNew("Lectura tactica","warrior","human"),"private new game");f.CompleteIntro();f.Session.Paused=false;await Task.Delay(350);f.GetComponent<GuidedIntroduction>().Skip();
    var cut=f.GetComponent<TacticalOcclusion>();Check(cut!=null,"native visibility component");cut.enabled=false;
    var cam=f.CameraRig.GetComponent<Camera>();var trees=Object.FindObjectsByType<Renderer>().Where(r=>r.enabled&&r.bounds.size.y>2&&r.bounds.size.x<12&&((r.transform.parent?.name??"").StartsWith("tree")||r.name.Contains("Leaf"))).ToArray();
    Renderer chosen=null;
    foreach(var r in trees){var b=r.bounds;float d=(b.center.y-.95f)/-cam.transform.forward.y;Vector3 at=b.center+cam.transform.forward*d;at.y=0;
        if(!NavMesh.SamplePosition(at,out var hit,1,NavMesh.AllAreas)||!f.Director.Hero.Warp(hit.position))continue;
        if(!f.Director.Encounter.BeginAt(hit.position+Vector3.right*3,42))continue;chosen=r;break;}
    Check(chosen!=null,"actual tree and native RPG encounter");f.CameraRig.FocusOn(f.Director.Hero.transform.position);f.CameraRig.SetZoom(6);await Task.Delay(1200);bool rigEnabled=f.CameraRig.enabled;f.CameraRig.enabled=false;
    var colliders=Object.FindObjectsByType<Collider>();var flags=colliders.Select(c=>c.enabled).ToArray();var original=chosen.forceRenderingOff;
    await Shot(f,"rpg-occlusion-before");cut.enabled=true;cut.RefreshNow();await Task.Delay(150);
    Check(cut.HiddenCount>0&&cut.HiddenCount<=24,"only contextual blockers hidden");Check(chosen.forceRenderingOff,"actual foreground tree cut away");
    Check(colliders.Select((c,i)=>c!=null&&c.enabled==flags[i]).All(x=>x),"all collider states unchanged");Check(f.Director.Hero.Agent.isOnNavMesh,"navigation retained");
    await Shot(f,"rpg-occlusion-after");int rpgHidden=cut.HiddenCount;f.CameraRig.enabled=rigEnabled;
    f.Director.Encounter.Clear();f.Session.SetMode(PrototypeMode.Exploration);cut.RefreshNow();await Task.Delay(150);Check(cut.HiddenCount==0&&chosen.forceRenderingOff==original,"exploration restores actual tree");
    Check(f.Director.Hero.Warp(new Vector3(-48,0,4))&&f.Director.Rts.BeginWithHero(f.Director.Hero),"native RTS starts");
    f.CameraRig.FocusOn(f.Director.Hero.transform.position);await Task.Delay(150);cut.RefreshNow();Check(cut.CandidateCount>0,"cached world blockers");
    var watch=Stopwatch.StartNew();for(int i=0;i<20;i++)cut.RefreshNow();watch.Stop();
    await Shot(f,"rts-visibility");Check(cut.HiddenCount<=24,"RTS local cutaway limit");
    f.Director.Rts.Clear();f.Session.SetMode(PrototypeMode.Exploration);cut.RefreshNow();Check(cut.HiddenCount==0,"RTS exit restores environment");
    var result=new{passed=checks.Count,rpgHidden,candidates=cut.CandidateCount,averageRefreshMs=watch.Elapsed.TotalMilliseconds/20,checks,limits="Actual existing tree/native RPG and RTS start, real captures, collider and navigation checks. Cutaways affect rendering only; AABB visibility does not change attack sight or prove all map locations."};
    File.WriteAllText("Logs/Refinement09/visibility-result.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));return result;
 }
}