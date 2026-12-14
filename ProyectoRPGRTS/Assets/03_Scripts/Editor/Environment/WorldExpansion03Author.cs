using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;
namespace Aethernia.Editor.Environment
{
    public static class WorldExpansion03Author
    {
        public const string Root="Assets/Art/Environments/Aethernia/WorldExpansion03";
        public static void CreateRulesAndGroundPatch()
        {
            var path=Root+"/Resources/AetherniaWorldExpansion03.asset";
            if(AssetDatabase.LoadAssetAtPath<WorldExpansionRules>(path)!=null){Debug.Log("P2_WGE03_LIBRARY_ALREADY_EXISTS");return;}
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            Terrain east=null;foreach(var t in Terrain.activeTerrains)if(t.name=="Tripo 03 · reserva oriental")east=t;
            if(east==null)throw new InvalidOperationException("Eastern visual tile is missing.");
            var c=east.GetComponent<TerrainCollider>();if(c!=null&&c.enabled)throw new InvalidOperationException("Expected visual-only terrain.");
            Directory.CreateDirectory(Root+"/Resources");
            var rules=ScriptableObject.CreateInstance<WorldExpansionRules>();
            rules.EasternTerrain=east.terrainData;
            var terrain=Object.Instantiate(east.terrainData);terrain.name="Eastern terrain - dungeon opening";
            terrain.enableHolesTextureCompression=false;
            var resolution=terrain.holesResolution;
            var holes=terrain.GetHoles(0,0,resolution,resolution);var changed=0;
            for(var z=0;z<resolution;z++)for(var x=0;x<resolution;x++)
            {
                var at=east.transform.position+new Vector3((x+.5f)*terrain.size.x/resolution,0,(z+.5f)*terrain.size.z/resolution);
                // Keep the existing stone floor covered at its outer rim; open its walkable interior.
                if(at.x<68.25f||at.x>91.75f||at.z< -7.75f||at.z>7.75f)continue;
                holes[z,x]=false;changed++;
            }
            if(changed==0)throw new InvalidOperationException("No overlap was found.");
            terrain.SetHoles(0,0,holes);
            AssetDatabase.CreateAsset(terrain,Root+"/Eastern terrain with Ruins opening.asset");
            rules.RuinsOpeningTerrain=terrain;
            const string skeleton="Assets/LocalOnly/Tripo/Skeleton_Base/";
            rules.SkeletonMelee=AssetDatabase.LoadAssetAtPath<GameObject>(skeleton+"Skeleton_Warrior.prefab");
            rules.SkeletonArcher=AssetDatabase.LoadAssetAtPath<GameObject>(skeleton+"Skeleton_Archer.prefab");
            rules.SkeletonMage=AssetDatabase.LoadAssetAtPath<GameObject>(skeleton+"Skeleton_Mage.prefab");
            AssetDatabase.CreateAsset(rules,path);AssetDatabase.SaveAssets();AssetDatabase.Refresh();
            Directory.CreateDirectory("Logs/WorldExpansion03");
            File.WriteAllText("Logs/WorldExpansion03/ground-patch.txt","Source="+AssetDatabase.GetAssetPath(east.terrainData)+"\nOpening cells="+changed+"\nOriginal scene not saved.\n");
            Debug.Log("P2_WGE03_GROUND_LIBRARY cells="+changed);
        }
    }
}
