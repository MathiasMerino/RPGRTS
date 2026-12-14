using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Aethernia.Editor.Environment
{
    public static class KingdomEvolutionAuthor
    {
        const string Root="Assets/Art/Environments/Aethernia/KingdomEvolution02";
        const string E07="Assets/02_Prefabs/Environment/VillageE07/";
        const string Medieval="Assets/02_Prefabs/Environment/Medieval/Props/";
        const string Art="Assets/06_Environment/ArtEnv01/Prefabs/";
        static void Folder(string path)
        {if(AssetDatabase.IsValidFolder(path))return;var at=path.LastIndexOf('/');Folder(path.Substring(0,at));AssetDatabase.CreateFolder(path.Substring(0,at),path.Substring(at+1));}
        static GameObject Piece(string path,Transform parent,Vector3 at,float scale=1,float yaw=0)
        {
            var source=AssetDatabase.LoadAssetAtPath<GameObject>(path)??throw new InvalidOperationException(path);
            var go=(GameObject)PrefabUtility.InstantiatePrefab(source,parent);
            go.transform.SetLocalPositionAndRotation(at,Quaternion.Euler(0,yaw,0));go.transform.localScale=Vector3.one*scale;
            // Visual modules share the existing root's authoritative footprint and collision.
            foreach(var collider in go.GetComponentsInChildren<Collider>(true))collider.enabled=false;
            foreach(var obstacle in go.GetComponentsInChildren<UnityEngine.AI.NavMeshObstacle>(true))obstacle.enabled=false;
            return go;
        }
        static GameObject Save(string id,Action<Transform> dress)
        {
            var root=new GameObject("Evolución medieval · "+id);
            dress(root.transform);
            var saved=PrefabUtility.SaveAsPrefabAsset(root,Root+"/"+id+".prefab");
            UnityEngine.Object.DestroyImmediate(root);return saved;
        }
        static void House(Transform root,string name,float scale)
        {
            var house=Piece(E07+"Architecture/"+name+".prefab",root,Vector3.zero,scale);
            house.transform.localScale=new Vector3(scale,1,scale);
            var roof=house.transform.Find("Contextual cutaway/Pitched roof");
            if(roof!=null)
            {
                Piece(Art+name+"_Tejas.prefab",roof,Vector3.zero);
                Piece(Art+name+"_Fachada.prefab",roof,Vector3.zero);
            }
        }
        public static void Author()
        {
            var existing=AssetDatabase.LoadAssetAtPath<KingdomVisualLibrary>(Root+"/Resources/AetherniaKingdomEvolution.asset");
            if(existing!=null){Debug.Log("P2_KE02_LIBRARY already authored; resources preserved.");return;}
            Folder(Root+"/Resources");
            var records=new List<BuildingPrefabBinding>();
            foreach(var id in new[]{"townhall","house","farm","workshop","warehouse","barracks"})
            {
                var prefab=Save("Mejora_"+id,root=>{
                    if(id=="townhall"||id=="house"||id=="barracks")House(root,"StoneCottage_45x45m",.60f);
                    else if(id=="warehouse"){var store=Piece(E07+"Architecture/Storehouse_42x5m.prefab",root,Vector3.zero,.55f);store.transform.localScale=new Vector3(.55f,1,.55f);}
                    else
                    {
                        var shed=Piece(E07+"Architecture/OpenWoodshed_3x3m.prefab",root,new Vector3(0,0,.48f),.66f);shed.transform.localScale=new Vector3(.66f,1,.66f);
                        if(id=="farm")Piece(Art+"Asentamiento_Surcos_De_Granja.prefab",root,new Vector3(0,0,-.55f),.47f);
                        else Piece(Art+"Asentamiento_Banco_De_Taller.prefab",root,new Vector3(0,0,-.55f),.57f);
                    }
                    if(id=="barracks")
                    {
                        Piece(Medieval+"Crate_80cm.prefab",root,new Vector3(1.1f,0,-1.1f),.5f);
                        Piece(Medieval+"Barrel_100cm.prefab",root,new Vector3(-1.1f,0,-1.1f),.5f);
                    }
                    if(id=="house")Piece(E07+"Modules/Fence_2m.prefab",root,new Vector3(-1.25f,0,.1f),.65f,90);
                    Piece(Art+"Sendero_Adoquin_Desgastado.prefab",root,new Vector3(0,.006f,-1.8f),.40f);
                });
                records.Add(new BuildingPrefabBinding{Id=id,Prefab=prefab});
            }
            var fortress=Save("Mando_fortificado",root=>{
                var left=Piece(Art+"Campamento_Empalizada_Roble.prefab",root,new Vector3(-1.30f,0,0),.50f,90);left.transform.localScale=new Vector3(.5f,1.2f,.5f);
                var right=Piece(Art+"Campamento_Empalizada_Roble.prefab",root,new Vector3(1.30f,0,0),.50f,90);right.transform.localScale=new Vector3(.5f,1.2f,.5f);
                Piece(Medieval+"Crate_80cm.prefab",root,new Vector3(1.0f,0,1.05f),.55f);
                Piece(E07+"Props/VillageLantern_250cm.prefab",root,new Vector3(-1.05f,0,-1.05f),.6f);
            });
            var palisade=Save("Empalizada",root=>{var logs=Piece(Art+"Campamento_Empalizada_Roble.prefab",root,Vector3.zero,.90f);logs.transform.localScale=new Vector3(.9f,1.35f,1);});
            var clue=Save("Puesto_de_enlace_y_pista",root=>{
                Piece(Medieval+"Crate_80cm.prefab",root,Vector3.zero,.7f);
                Piece(E07+"Props/VillageLantern_250cm.prefab",root,new Vector3(.55f,0,0),.55f);
            });
            var library=ScriptableObject.CreateInstance<KingdomVisualLibrary>();
            library.Improved=records.ToArray();library.FortressDetails=fortress;library.Palisade=palisade;library.Clue=clue;
            AssetDatabase.CreateAsset(library,Root+"/Resources/AetherniaKingdomEvolution.asset");
            AssetDatabase.SaveAssets();
            Debug.Log("P2_KE02_LIBRARY 6 modular upgrades, command fortification, palisade and clue authored from existing prefabs.");
        }
    }
}
