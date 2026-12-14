using System;
using System.IO;
using System.Linq;
using Object=UnityEngine.Object;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
public static class ArtAutonomyInspect
{
    public static object Run()
    {
        var packages=UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages()
            .Where(p=>new[]{"pipeline","agent","tripo","bridge"}.Any(s=>p.name.ToLowerInvariant().Contains(s)))
            .Select(p=>new{p.name,p.version,path=p.resolvedPath}).ToArray();
        var camera=Camera.main;var data=camera==null?null:camera.GetComponent<UniversalAdditionalCameraData>();
        var volumes=Object.FindObjectsByType<Volume>()
            .Select(v=>new {v.name,v.enabled,v.isGlobal,v.weight,v.priority,layer=v.gameObject.layer,profile=AssetDatabase.GetAssetPath(v.sharedProfile),
            effects=v.sharedProfile==null?null:v.sharedProfile.components.Select(c=>new {type=c.GetType().Name,c.active}).ToArray()}).ToArray();
        var urp=UniversalRenderPipeline.asset;
        var scene=SceneManager.GetActiveScene();
        var textures=Object.FindObjectsByType<Renderer>().SelectMany(r=>r.sharedMaterials).Where(m=>m!=null)
            .SelectMany(m=>m.GetTexturePropertyNames().Select(m.GetTexture)).OfType<Texture2D>().Distinct()
            .Select(t=>new{t.name,t.width,t.height,t.mipmapCount,t.filterMode,t.anisoLevel,path=AssetDatabase.GetAssetPath(t)}).ToArray();
        var info=new {scene=scene.path,scene.isDirty,playing=EditorApplication.isPlaying,packages,
            pipeline=urp==null?null:new {urp.name,urp.renderScale,urp.supportsHDR,urp.msaaSampleCount,urp.shadowDistance,path=AssetDatabase.GetAssetPath(urp)},
            camera=camera==null?null:new {camera.name,camera.orthographic,camera.orthographicSize,camera.farClipPlane,post=data!=null&&data.renderPostProcessing,mask=data==null?0:data.volumeLayerMask.value,aa=data==null?"missing":data.antialiasing.ToString()},
            volumes,textures};
        Directory.CreateDirectory("Logs/ArtAutonomy");
        File.WriteAllText("Logs/ArtAutonomy/inspect.txt",Newtonsoft.Json.JsonConvert.SerializeObject(info,Newtonsoft.Json.Formatting.Indented));
        return info;
    }
}