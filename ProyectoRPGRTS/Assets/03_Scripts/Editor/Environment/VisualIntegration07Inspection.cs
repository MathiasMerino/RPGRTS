using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;
namespace Aethernia.Editor.Environment
{
    public static class VisualIntegration07Inspection
    {
        public const string Folder="Logs/VisualIntegration07";
        public static void Inspect()
        {
            Directory.CreateDirectory(Folder);var lines=new List<string>();
            foreach(var guid in AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/ThirdParty/VisualWorld06/Nature"}))
            {
                var p=AssetDatabase.GUIDToAssetPath(guid);var all=AssetDatabase.LoadAllAssetsAtPath(p);
                lines.Add(p+"|subassets="+string.Join(";",all.Select(o=>o.name+":"+o.GetType().Name)));
                foreach(var mesh in all.OfType<Mesh>())lines.Add("mesh|"+mesh.name+"|vertices="+mesh.vertexCount);
                var tree=AssetDatabase.LoadAssetAtPath<GameObject>(p)?.GetComponent<Tree>();
                if(tree?.data==null)continue;
                var it=new SerializedObject(tree.data).GetIterator();var count=0;
                while(count++<1500&&it.NextVisible(true))
                    if(it.propertyType==SerializedPropertyType.ObjectReference&&(it.objectReferenceValue is Mesh||it.objectReferenceValue is Material))
                        lines.Add("tree-ref|"+it.propertyPath+"|"+it.objectReferenceValue.name+"|"+AssetDatabase.GetAssetPath(it.objectReferenceValue));
            }
            File.WriteAllLines(Folder+"/nature-recovery.txt",lines);lines.Clear();
            foreach(var p in new[]{"Assets/Art/Environments/Aethernia/VisualWorld06/Prefabs/house-viking.prefab",
                "Assets/Art/Environments/Aethernia/VisualWorld06/Prefabs/house-pagan.prefab",
                "Assets/Art/Environments/Aethernia/KingdomEvolution02/Mejora_townhall.prefab"})
            {
                var go=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(p));
                lines.Add(p+"|size="+VisualWorld06Inspection.BoundsOf(go).size);
                foreach(var f in go.GetComponentsInChildren<MeshFilter>(true))
                    if(f.sharedMesh!=null)lines.Add(VisualWorld06Inspection.Hierarchy(f.transform)+"|"+f.sharedMesh.bounds.size+"|"+AssetDatabase.GetAssetPath(f.sharedMesh));
                Object.DestroyImmediate(go);
            }
            File.WriteAllLines(Folder+"/architecture-parts.txt",lines);
            var scene=EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);lines.Clear();
            foreach(var r in Object.FindObjectsByType<Renderer>().Where(r=>r.enabled&&r.gameObject.activeInHierarchy))
            {
                var h=VisualWorld06Inspection.Hierarchy(r.transform);
                if(h.Contains("Tierra, césped")||h.Contains("Adoquines")||h.Contains("Cantos y rodadas"))
                    lines.Add(h+"|"+string.Join(";",r.sharedMaterials.Select(m=>AssetDatabase.GetAssetPath(m)))+"|"+r.bounds);
            }
            foreach(var t in Terrain.activeTerrains)lines.Add("terrain|"+VisualWorld06Inspection.Hierarchy(t.transform)+"|"+AssetDatabase.GetAssetPath(t.terrainData));
            File.WriteAllLines(Folder+"/active-ground.txt",lines);
            File.WriteAllText(Folder+"/physics-before.txt",EnvironmentPhysicsSnapshot.Capture(scene));
            Debug.Log("P2_VAI07_INSPECT_PASS focused current ground, native tree data and architecture.");
        }
    }
}
