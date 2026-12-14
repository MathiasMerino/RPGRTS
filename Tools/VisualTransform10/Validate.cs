using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;
using UnityEditor;
using UnityEngine.SceneManagement;
using Aethernia;
using Object=UnityEngine.Object;
public static class VisualTransform10Validation
{
    const string Root="Assets/Art/Environments/Aethernia/PictorialSlice10";
    const string ScenePath="Assets/01_Scenes/02_SUPPORT/Aethernia_Visual_Transformation_10.unity";
    const string Log="Logs/VisualTransform10";
    static void Check(bool b,string reason){File.AppendAllText(Log+"/final-checks.txt",(b?"PASS ":"FAIL ")+reason+"\n");if(!b)throw new InvalidOperationException(reason);}
    public static async Task<object> Run()
    {
        Directory.CreateDirectory(Log);
        Check(Application.isPlaying&&SceneManager.GetActiveScene().path==ScenePath,"owned validation scene running");
        var f=Object.FindAnyObjectByType<DemoFlow>();Check(f!=null&&f.IsPlaying,"Editor review entry starts existing gameplay");
        Check(f.SlotPath.Replace('\\','/').Contains("Logs/VisualTransform10"),"review entry isolated save slot");
        Check(Vector3.Distance(f.Director.Hero.transform.position,new Vector3(-21.5f,f.Director.Hero.transform.position.y,-5.5f))<3,"Play starts inside sector");
        var sector=GameObject.Find("VT10 | authored 28 x 28 m | west cottage and farm");Check(sector!=null,"authored sector present");
        var terrain=Object.FindObjectsByType<Terrain>().First(t=>AssetDatabase.GetAssetPath(t.terrainData).StartsWith(Root+"/Terrain/"));
        Check(terrain.GetComponent<TerrainCollider>().terrainData==terrain.terrainData,"terrain geometry and collision share private data");
        float h=terrain.SampleHeight(new Vector3(-23,0,2));float low=terrain.SampleHeight(new Vector3(-18,0,2));
        Check(h-low>.55f,"visible agricultural terrace over 55 cm");
        Check(Physics.CheckBox(new Vector3(-15,1,-7),new Vector3(.2f,.4f,.2f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore),"existing house collision remains");
        Check(!NavMesh.SamplePosition(new Vector3(-15,0,-7),out var inside,.2f,NavMesh.AllAreas),"house interior is not a walking shortcut");
        Check(sector.GetComponentsInChildren<MeshCollider>().Any(c=>c.transform.name.Contains("Timber")||c.transform.root==sector.transform),"new physical mesh collision exists");
        foreach(var renderer in sector.GetComponentsInChildren<Renderer>())
            Check(renderer.sharedMaterials.All(m=>m!=null&&m.shader!=null&&m.shader.isSupported&&m.shader.name!="Hidden/InternalErrorShader"),"URP material "+renderer.name);
        var profiles=new[]{"warrior","mage","monk"};
        foreach(var id in profiles)
        {
            f.SlotPath=Path.GetFullPath(Log+"/class-"+id+"-qa.json");f.Director.SavePathOverride=f.SlotPath;
            Check(f.StartNew("Revisión "+id,id,"human"),"existing class selection "+id);f.CompleteIntro();await Task.Delay(200);
            var rig=f.Director.Hero.GetComponentInChildren<HumanoidVisualRig>();Check(rig!=null&&rig.IsUsable,"Tripo rig "+id);
            Check(NavMesh.SamplePosition(new Vector3(-12,0,-12),out var start,2,NavMesh.AllAreas)&&f.Director.Hero.Warp(start.position),"valid entry "+id);
            Check(NavMesh.SamplePosition(new Vector3(-13,0,-12),out var target,2,NavMesh.AllAreas),"walking target "+id);
            Check(f.Director.Hero.TryMoveTo(target.position),"existing motor accepts movement "+id);
            var end=Time.realtimeSinceStartup+12;
            while(Vector3.Distance(f.Director.Hero.transform.position,target.position)>.4f&&Time.realtimeSinceStartup<end)await Task.Delay(75);
            Check(Vector3.Distance(f.Director.Hero.transform.position,target.position)<.6f,"real movement "+id);
            var state=f.Session.State;var gold=state.Gold;var wood=state.Wood;var food=state.Food;
            Check(f.Director.Save(f.SlotPath)&&f.Director.Load(f.SlotPath),"existing save/load "+id);
            Check(f.Session.State.ClassId==id&&f.Session.State.Gold==gold&&f.Session.State.Wood==wood&&f.Session.State.Food==food,"class/resources persist "+id);
        }
        File.WriteAllText(Log+"/functional-final.txt","PASS review entry, terrain, house collision/nav exclusion, URP materials, three Tripo classes, real movement and existing save/load. No physical keyboard or full RPG/RTS campaign replay.");
        return new{result="PASS",classes=3,physicalKeyboard=false,rpgRtsCampaignReplayed=false};
    }
}
