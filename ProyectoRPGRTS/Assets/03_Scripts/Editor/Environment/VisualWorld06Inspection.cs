using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;
namespace Aethernia.Editor.Environment
{
    public static class VisualWorld06Inspection
    {
        public const string Evidence="Logs/VisualWorld06";
        [Serializable]public sealed class ModelInfo
        {public string Path,Name;public Vector3 Size,Min;public int Renderers,Materials,MissingScripts;public long Triangles;public string[] Shaders,Textures;}
        [Serializable]private sealed class Models {public ModelInfo[] Items;}
        [Serializable]public sealed class WorldInfo {public string Path,Name,Prefab;public Vector3 Position,Size;}
        [Serializable]private sealed class Worlds {public WorldInfo[] Items;}
        public static Bounds BoundsOf(GameObject root)
        {
            var renderers=root.GetComponentsInChildren<Renderer>(true).Where(r=>!(r is ParticleSystemRenderer)&&!(r is TrailRenderer)&&!(r is LineRenderer)).ToArray();
            if(renderers.Length==0)return new Bounds(root.transform.position,Vector3.zero);
            var b=renderers[0].bounds;foreach(var r in renderers.Skip(1))b.Encapsulate(r.bounds);return b;
        }
        public static void Scan()
        {
            Directory.CreateDirectory(Evidence);AssetDatabase.Refresh();
            var preview=EditorSceneManager.NewPreviewScene();var models=new List<ModelInfo>();
            foreach(var guid in AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/ThirdParty/VisualWorld06"}))
            {
                var path=AssetDatabase.GUIDToAssetPath(guid);var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if(prefab==null)continue;
                var go=Object.Instantiate(prefab);UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go,preview);
                var bounds=BoundsOf(go);var renderers=go.GetComponentsInChildren<Renderer>(true);
                var mats=renderers.SelectMany(r=>r.sharedMaterials).Where(m=>m!=null).Distinct().ToArray();
                var textures=mats.SelectMany(m=>m.GetTexturePropertyNames().Select(p=>new{p,t=m.GetTexture(p)}).Where(x=>x.t!=null)
                    .Select(x=>m.name+"|"+x.p+"|"+AssetDatabase.GetAssetPath(x.t)+"|"+x.t.width+"x"+x.t.height)).ToArray();
                long triangles=0;
                foreach(var f in go.GetComponentsInChildren<MeshFilter>(true))if(f.sharedMesh!=null)for(var i=0;i<f.sharedMesh.subMeshCount;i++)triangles+=(long)f.sharedMesh.GetIndexCount(i)/3;
                var missing=go.GetComponentsInChildren<Transform>(true).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));
                models.Add(new ModelInfo{Path=path,Name=prefab.name,Size=bounds.size,Min=bounds.min,Renderers=renderers.Length,Materials=mats.Length,Triangles=triangles,MissingScripts=missing,
                    Shaders=mats.Select(m=>m.shader==null?"MISSING":m.shader.name).Distinct().ToArray(),Textures=textures});
                Object.DestroyImmediate(go);
            }
            EditorSceneManager.ClosePreviewScene(preview);
            File.WriteAllText(Evidence+"/prefab-inspection.json",JsonUtility.ToJson(new Models{Items=models.ToArray()},true));
            var scene=EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);var objects=new HashSet<GameObject>();
            foreach(var renderer in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include))
            {
                var root=PrefabUtility.GetNearestPrefabInstanceRoot(renderer.gameObject);
                if(root!=null)objects.Add(root);
            }
            var world=objects.Select(go=>new WorldInfo{Path=Hierarchy(go.transform),Name=go.name,Prefab=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(go),Position=go.transform.position,Size=BoundsOf(go).size}).ToArray();
            File.WriteAllText(Evidence+"/world-prefabs.json",JsonUtility.ToJson(new Worlds{Items=world},true));
            File.WriteAllText(Evidence+"/physics-before.txt",EnvironmentPhysicsSnapshot.Capture(scene));
            File.WriteAllLines(Evidence+"/world-roots.txt",scene.GetRootGameObjects().Select(go=>go.name));
            File.WriteAllLines(Evidence+"/lighting-before.txt",Object.FindObjectsByType<Light>().Select(l=>Hierarchy(l.transform)+"|"+l.type+"|"+l.intensity+"|"+l.color+"|"+l.transform.eulerAngles));
            Debug.Log("P2_VWE06_SCAN prefabs="+models.Count+" scene_prefabs="+world.Length+" pipeline="+GraphicsSettings.currentRenderPipeline?.name);
        }
        public static string Hierarchy(Transform t)
        {var value=t.name;while(t.parent!=null){t=t.parent;value=t.name+"/"+value;}return value;}
    }
}
