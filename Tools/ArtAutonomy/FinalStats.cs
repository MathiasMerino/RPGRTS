using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Object=UnityEngine.Object;
public static class ArtFinalStats
{
    public static object Run()
    {
        if(Application.dataPath.Replace('\\','/')!="C:/Users/Mathy/Desktop/PROYECTO GAME/ProyectoRPGRTS/Assets")throw new Exception("Wrong project");
        var materials=Object.FindObjectsByType<Renderer>().Where(r=>r.enabled&&r.gameObject.activeInHierarchy).SelectMany(r=>r.sharedMaterials).Where(m=>m!=null).Distinct().ToArray();
        var pipeline=UniversalRenderPipeline.asset;
        var data=new{quality=QualitySettings.names[QualitySettings.GetQualityLevel()],pipeline.renderScale,pipeline.msaaSampleCount,pipeline.shadowDistance,
            occlusionEnabled=Camera.main.useOcclusionCulling,lodGroups=Object.FindObjectsByType<LODGroup>().Length,
            activeMaterials=materials.Length,instancingEnabledMaterials=materials.Count(m=>m.enableInstancing),
            unsupportedMaterials=materials.Where(m=>m.shader==null||!m.shader.isSupported||m.shader.name=="Hidden/InternalErrorShader").Select(m=>m.name).ToArray(),
            standaloneWindowsProfiled=false};
        File.WriteAllText("Logs/ArtAutonomy/final-render-stats.json",Newtonsoft.Json.JsonConvert.SerializeObject(data,Newtonsoft.Json.Formatting.Indented));return data;
    }
}