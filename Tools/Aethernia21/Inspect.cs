using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.AI;
using UnityEditor;
using UnityEngine.SceneManagement;
using Aethernia;
using Object=UnityEngine.Object;
public static class Aethernia21Inspect
{
    public static object Run()
    {
        if(Application.dataPath.Replace('\\','/')!="C:/Users/Mathy/Desktop/PROYECTO GAME/ProyectoRPGRTS/Assets")throw new Exception("Wrong project");
        var flow=Object.FindAnyObjectByType<DemoFlow>();var war=flow?.Director?.Rts;
        var positions=war==null?null:Enumerable.Range(0,12).Select(i=>{
            var requested=war.ArenaOffset+new Vector3(i<6?-12:6,0,11+(i%6)*.9f);
            var found=NavMesh.SamplePosition(requested,out var hit,.35f,NavMesh.AllAreas);
            var blockers=found?Physics.OverlapCapsule(hit.position+Vector3.up*.35f,hit.position+Vector3.up*1.45f,.29f,~0,QueryTriggerInteraction.Ignore).Where(c=>c.GetComponentInParent<ExplorationUnit>()==null).Select(c=>new{name=c.name,type=c.GetType().Name,layer=c.gameObject.layer,top=c.bounds.max.y}).ToArray():null;
            return new{index=i,requested,found,position=hit.position,blockers};
        }).ToArray();
        var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Tripo3D.UnityBridge.Editor.TripoWebSocketWindow")).FirstOrDefault(t=>t!=null);
        var window=type==null?null:Resources.FindObjectsOfTypeAll(type).FirstOrDefault();
        var field=BindingFlags.Instance|BindingFlags.NonPublic;
        var server=window==null?null:type.GetField("_server",field)?.GetValue(window);
        var data=new {scene=SceneManager.GetActiveScene().path,dirty=SceneManager.GetActiveScene().isDirty,playing=Application.isPlaying,arena=war?.ArenaOffset,positions,
            bridge=new{installed=type!=null,windowOpen=window!=null,running=server!=null&&(bool)server.GetType().GetProperty("IsRunning").GetValue(server),
            connected=window!=null&&(bool)type.GetField("_isConnected",field).GetValue(window)},
            models=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/LocalOnly/Tripo"}).Select(AssetDatabase.GUIDToAssetPath).Where(p=>p.Contains("Villager")||p.Contains("Skeleton")).ToArray()};
        Directory.CreateDirectory("Logs/Aethernia21");File.WriteAllText("Logs/Aethernia21/inspection.json",Newtonsoft.Json.JsonConvert.SerializeObject(data,Newtonsoft.Json.Formatting.Indented,new Newtonsoft.Json.JsonSerializerSettings{ReferenceLoopHandling=Newtonsoft.Json.ReferenceLoopHandling.Ignore}));
        return new{data.scene,data.dirty,data.playing,data.arena,data.bridge,models=data.models.Length,spawnFailures=positions?.Count(p=>!p.found||p.blockers.Length>0)};
    }
}