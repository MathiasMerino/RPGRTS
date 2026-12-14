using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using Object=UnityEngine.Object;
namespace Aethernia.Editor.Environment
{
    // Scoped authoring, explicit one-time comparison before deployment. Never a runtime generator.
    public static class VisualIntegration07Author
    {
        public const string Root="Assets/Art/Environments/Aethernia/VisualIntegration07";
        public const string Comparison="Assets/01_Scenes/02_SUPPORT/Aethernia_Visual_Integration_07.unity";
        const string Old="Assets/Art/Environments/Aethernia/VisualWorld06";
        const string E07="Assets/02_Prefabs/Environment/VillageE07/";
        const string Art="Assets/06_Environment/ArtEnv01/Prefabs/";
        const string Ground="Assets/ThirdParty/VisualWorld06/Viking/Viking Village/Textures/Terrain/";
        static readonly List<string> report=new();
        static T Load<T>(string p) where T:Object=>AssetDatabase.LoadAssetAtPath<T>(p)??throw new InvalidOperationException(p);
        static void Folder(string p)=>EnvironmentMaterials.Folder(p);
        public static void CreateComparison()
        {
            if(File.Exists(Comparison)||AssetDatabase.LoadAssetAtPath<VisualWorld06Library>(Root+"/Library.asset")!=null)
                throw new InvalidOperationException("VAI07 comparison already authored; use a scoped revision, not regeneration.");
            Folder(Root+"/Prefabs");Folder(Root+"/Materials");Folder(Root+"/Terrain");Folder(Root+"/Meshes");
            foreach(var id in new[]{"tree01","tree03","bush01"})RecoverNature(id);
            var lib=Object.Instantiate(Load<VisualWorld06Library>(Old+"/Library.asset"));
            lib.name="VAI07 · coherent native library";lib.RusticContainer=lib.Find("barrel");
            var entries=lib.Pieces.ToList();
            foreach(var id in new[]{"tree01","tree03","bush01"})
            {
                var prefab=Load<GameObject>(Root+"/Prefabs/"+id+".prefab");
                entries.Add(new VisualArt06Entry{Id=id,Prefab=prefab,Size=VisualWorld06Inspection.BoundsOf(prefab).size});
            }
            lib.Pieces=entries.ToArray();
            lib.SettlementTerrain=GroundCopy(lib.SettlementTerrain,"Settlement");
            AssetDatabase.CreateAsset(lib,Root+"/Library.asset");
            var village=Load<TerrainData>("Assets/Art/Environments/Aethernia/VillaTripo/Refinement02/Terrain Refinement 02.asset");
            GroundCopy(village,"Village");
            BuildCommand();
            AssetDatabase.SaveAssets();
            if(!AssetDatabase.CopyAsset(Chapter01Flow.ScenePath,Comparison))throw new IOException("Comparison copy failed");
            Apply(Comparison);
            Directory.CreateDirectory(VisualIntegration07Evidence.Folder);
            File.WriteAllLines(VisualIntegration07Evidence.Folder+"/authoring.txt",report);
            Debug.Log("P2_VAI07_COMPARISON_PASS "+Comparison);
        }
        static TerrainData GroundCopy(TerrainData source,string id)
        {
            var copy=Object.Instantiate(source);copy.name="VAI07 "+id+" · same heights holes and routes";
            var layers=source.terrainLayers.ToArray();
            foreach(var index in new[]{1,6,7})
            {
                if(index>=layers.Length)continue;
                var layer=Object.Instantiate(layers[index]);layer.name="VAI07 "+id+" soil "+index;
                var wet=index==6;
                layer.diffuseTexture=Load<Texture2D>(Ground+(wet?"terrain_wetmud_01_a.tif":"terrain_mudslide_01_a.tif"));
                layer.normalMapTexture=Load<Texture2D>(Ground+(wet?"terrain_wetmud_01_n.tif":"terrain_mudslide_01_n.tif"));
                layer.tileSize=index==7?new Vector2(1.6f,1.47f):wet?new Vector2(2.3f,2.13f):new Vector2(2.7f,2.51f);
                layer.tileOffset=new Vector2(index*.37f,index*.19f);
                layer.diffuseRemapMin=Vector4.zero;layer.diffuseRemapMax=Vector4.one;
                layer.normalScale=.7f;layer.smoothness=.08f;layer.metallic=0;
                AssetDatabase.CreateAsset(layer,Root+"/Terrain/"+id+"-"+index+".terrainlayer");layers[index]=layer;
            }
            copy.terrainLayers=layers;
            AssetDatabase.CreateAsset(copy,Root+"/Terrain/"+id+".asset");
            PaintRoads(source,copy);
            report.Add("TERRAIN|"+AssetDatabase.GetAssetPath(source)+"|"+AssetDatabase.GetAssetPath(copy)+"|height/holes/topology unchanged; only original soil weights redistributed");
            return copy;
        }
        static void PaintRoads(TerrainData source,TerrainData copy)
        {
            // Restrict redistribution to the existing road weights. Grass, stone, heights and holes stay exact.
            var alpha=source.GetAlphamaps(0,0,source.alphamapWidth,source.alphamapHeight);
            if(copy.terrainLayers.Length>=8)for(int y=0;y<source.alphamapHeight;y++)for(int x=0;x<source.alphamapWidth;x++)
            {
                var road=alpha[y,x,1]+alpha[y,x,6]+alpha[y,x,7];
                if(road<.02f)continue;
                var wx=x/(float)source.alphamapWidth*source.size.x;
                var wz=y/(float)source.alphamapHeight*source.size.z;
                var patch=Mathf.PerlinNoise(wx*.61f+71,wz*.61f+19);
                var gravel=Mathf.Lerp(.12f,.42f,Mathf.SmoothStep(.15f,.85f,patch));
                var wet=.04f+.11f*Mathf.PerlinNoise(wx*.23f+31,wz*.29f+7);
                alpha[y,x,1]=road*(1-gravel-wet);alpha[y,x,6]=road*wet;alpha[y,x,7]=road*gravel;
            }
            copy.SetAlphamaps(0,0,alpha);EditorUtility.SetDirty(copy);
        }
        static void RecoverNature(string id)
        {
            var path="Assets/ThirdParty/VisualWorld06/Nature/NatureStarterKit2/Nature/"+id+".prefab";
            var all=AssetDatabase.LoadAllAssetsAtPath(path);var baked=all.OfType<Mesh>().Single();
            var mesh=Object.Instantiate(baked);mesh.name="VAI07 "+id+" · frozen original baked mesh";
            AssetDatabase.CreateAsset(mesh,Root+"/Meshes/"+id+".asset");
            var atlas=all.OfType<Material>().Select(m=>m.GetTexture("_MainTex")).First(t=>t!=null);
            var mat=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="VAI07 "+id+" atlas",enableInstancing=true};
            mat.SetTexture("_BaseMap",atlas);mat.SetColor("_BaseColor",Color.white);
            mat.SetFloat("_Metallic",0);mat.SetFloat("_Smoothness",.07f);mat.SetFloat("_AlphaClip",1);
            mat.SetFloat("_Cutoff",.35f);mat.SetFloat("_Cull",0);mat.EnableKeyword("_ALPHATEST_ON");mat.renderQueue=2450;
            AssetDatabase.CreateAsset(mat,Root+"/Materials/"+id+".mat");
            var go=new GameObject("VAI07 · "+id);var shape=new GameObject("Native baked geometry");shape.transform.SetParent(go.transform,false);
            shape.transform.localPosition=new Vector3(0,-mesh.bounds.min.y,0);
            shape.AddComponent<MeshFilter>().sharedMesh=mesh;
            shape.AddComponent<MeshRenderer>().sharedMaterials=Enumerable.Repeat(mat,mesh.subMeshCount).ToArray();
            PrefabUtility.SaveAsPrefabAsset(go,Root+"/Prefabs/"+id+".prefab");Object.DestroyImmediate(go);
            report.Add("RECOVERED|"+path+"|"+mesh.vertexCount+" vertices|"+mesh.triangles.Length/3+" triangles|"+AssetDatabase.GetAssetPath(atlas)+"|no Tree Creator regeneration; packed normal/spec not reinterpreted");
        }
        static GameObject Piece(string path,Transform parent,Vector3 at,Vector3 scale,float yaw=0)
        {
            var go=(GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(path),parent);
            go.transform.SetLocalPositionAndRotation(at,Quaternion.Euler(0,yaw,0));go.transform.localScale=scale;
            foreach(var c in go.GetComponentsInChildren<Collider>(true))c.enabled=false;
            foreach(var o in go.GetComponentsInChildren<NavMeshObstacle>(true))o.enabled=false;
            return go;
        }
        static void BuildCommand()
        {
            var root=new GameObject("VAI07 · sede de la frontera");
            var house=Piece(E07+"Architecture/VillageInn_55x6m.prefab",root.transform,Vector3.zero,new Vector3(.48f,.78f,.40f));
            var roof=house.transform.Find("Contextual cutaway/Pitched roof");
            if(roof==null)throw new InvalidOperationException("Inn roof module missing");
            Piece(Art+"VillageInn_55x6m_Tejas.prefab",roof,Vector3.zero,Vector3.one);
            Piece(Art+"VillageInn_55x6m_Fachada.prefab",roof,Vector3.zero,Vector3.one);
            foreach(var door in house.GetComponentsInChildren<Transform>(true).Where(t=>t.name.Contains("Door_140")))
                door.localScale=new Vector3(door.localScale.x*1.34f,door.localScale.y*1.12f,door.localScale.z);
            Piece(Old+"/Prefabs/barrel.prefab",root.transform,new Vector3(1.11f,0,-1.02f),Vector3.one*.55f);
            Piece(E07+"Props/VillageLantern_250cm.prefab",root.transform,new Vector3(-1.22f,0,-1.05f),Vector3.one*.65f);
            var command=PrefabUtility.SaveAsPrefabAsset(root,Root+"/Prefabs/Command_Realm2.prefab");
            report.Add("COMMAND2|"+VisualWorld06Inspection.BoundsOf(root)+"|source VillageInn + authored matching tiles/facade; existing authoritative 3.1m collision retained");
            Object.DestroyImmediate(root);
            root=new GameObject("VAI07 · defensas del mando");
            foreach(var x in new[]{-1.43f,1.43f})
                Piece(Art+"Campamento_Empalizada_Roble.prefab",root.transform,new Vector3(x,0,.06f),new Vector3(.52f,1.4f,.52f),90);
            foreach(var x in new[]{-1.02f,1.02f})
                Piece(Art+"Campamento_Empalizada_Roble.prefab",root.transform,new Vector3(x,0,-1.38f),new Vector3(.32f,1.4f,.52f));
            Piece(E07+"Props/ToolRack_140cm.prefab",root.transform,new Vector3(0,0,1.20f),new Vector3(.8f,1,.65f));
            var fort=PrefabUtility.SaveAsPrefabAsset(root,Root+"/Prefabs/Command_Realm3_Defenses.prefab");Object.DestroyImmediate(root);
            var lib=KingdomVisualLibrary.Shared;
            lib.Improved.First(b=>b.Id=="townhall").Prefab=command;lib.FortressDetails=fort;EditorUtility.SetDirty(lib);
        }
        static void Apply(string scenePath)
        {
            var scene=EditorSceneManager.OpenScene(scenePath);
            if(scene.GetRootGameObjects().Any(g=>g.name=="VAI07 · accepted visual integration"))
                throw new InvalidOperationException("VAI07 already applied");
            var root=new GameObject("VAI07 · accepted visual integration");
            var lib=Load<VisualWorld06Library>(Root+"/Library.asset");
            var context=Object.FindAnyObjectByType<VisualWorld06Context>();context.Library=lib;EditorUtility.SetDirty(context);
            var terrain=Object.FindObjectsByType<Terrain>().Single(t=>t.name=="Superficie física de la villa");
            terrain.terrainData=Load<TerrainData>(Root+"/Terrain/Village.asset");terrain.Flush();EditorUtility.SetDirty(terrain);
            // Collider keeps the original heights asset; only the render terrain's layer maps change.
            var oldTrees=Object.FindObjectsByType<Transform>().Where(t=>t.name.StartsWith("Roble ")).OrderBy(t=>t.name).ToArray();
            var roofs=Object.FindObjectsByType<Renderer>().Where(r=>r.enabled&&r.gameObject.activeInHierarchy)
                .Where(r=>VisualWorld06Inspection.Hierarchy(r.transform).Contains("Pitched roof")).Select(r=>r.bounds).ToArray();
            var replaced=0;
            foreach(var tree in oldTrees)
            {
                var renderers=tree.GetComponentsInChildren<Renderer>().Where(r=>r.enabled).ToArray();
                if(renderers.Length==0)continue;
                var bounds=renderers[0].bounds;foreach(var r in renderers.Skip(1))bounds.Encapsulate(r.bounds);
                var prefab=lib.Find(replaced%2==0?"tree01":"tree03");
                var go=Piece(AssetDatabase.GetAssetPath(prefab),root.transform,tree.position,Vector3.one,37*replaced);
                var native=VisualWorld06Inspection.BoundsOf(go);
                go.transform.localScale*=Mathf.Clamp(bounds.size.y/native.size.y,.5f,1.6f);
                native=VisualWorld06Inspection.BoundsOf(go);
                if(roofs.Any(b=>b.Intersects(native))){Object.DestroyImmediate(go);continue;}
                foreach(var r in renderers)r.enabled=false;
                report.Add("TREE|"+tree.position+"|"+prefab.name+"|height "+native.size.y);
                replaced++;
            }
            // Move existing props out of walls, keeping entrances and NPC routes clear.
            var old=scene.GetRootGameObjects().First(g=>g.name=="VWE06 · visual world");
            var placements=new Dictionary<string,Vector3[]>
            {
                {"barrel",new[]{new Vector3(8.25f,0,1.40f),new Vector3(15.55f,0,.90f),new Vector3(-17.15f,0,-8.45f)}},
                {"logpile",new[]{new Vector3(9.60f,0,1.40f)}},
                {"wheelbarrow",new[]{new Vector3(9.60f,0,-.40f)}}
            };
            foreach(var pair in placements)
            {
                var items=old.GetComponentsInChildren<Transform>().Where(t=>t.name==lib.Find(pair.Key).name).ToArray();
                for(var i=0;i<items.Length;i++)
                {
                    var go=items[i].gameObject;go.transform.position=pair.Value[Mathf.Min(i,pair.Value.Length-1)];
                    if(!NavMesh.SamplePosition(go.transform.position,out _,.12f,NavMesh.AllAreas))continue;
                    var b=VisualWorld06Inspection.BoundsOf(go);
                    var collider=go.AddComponent<BoxCollider>();
                    collider.center=go.transform.InverseTransformPoint(b.center);
                    var scale=go.transform.lossyScale;
                    collider.size=new Vector3(b.size.x/scale.x,b.size.y/scale.y,b.size.z/scale.z)*.88f;
                    var obstacle=go.AddComponent<NavMeshObstacle>();obstacle.shape=NavMeshObstacleShape.Box;
                    obstacle.center=collider.center;obstacle.size=collider.size;obstacle.carving=true;
                    report.Add("PROP_COLLISION|"+pair.Key+"|"+go.transform.position+"|"+b.size);
                }
            }
            // Remove two incompatible stylized crates only from this visual layer; sources are preserved.
            foreach(var t in old.GetComponentsInChildren<Transform>().Where(t=>t.name==lib.Find("sack").name||t.name==lib.Find("apples").name).ToArray())
                t.gameObject.SetActive(false);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            report.Add("SCENE|"+scenePath+"|native trees "+replaced);
        }
        public static void ReviseGroundAndRoofs()
        {
            PaintRoads(Load<TerrainData>("Assets/Art/Environments/Aethernia/VillaTripo/Refinement02/Terrain Refinement 02.asset"),Load<TerrainData>(Root+"/Terrain/Village.asset"));
            PaintRoads(Load<TerrainData>(Old+"/Settlement terrain.asset"),Load<TerrainData>(Root+"/Terrain/Settlement.asset"));
            foreach(var id in new[]{"tree01","tree03","bush01"})
            {var m=Load<Material>(Root+"/Materials/"+id+".mat");m.SetColor("_BaseColor",new Color(1.25f,1.3f,1.15f,1));EditorUtility.SetDirty(m);}
            var library=KingdomVisualLibrary.Shared;
            foreach(var prefab in library.Improved.Select(b=>b.Prefab))
            {
                // Own or original upgrade compositions: create variants, preserve originals and their GUIDs.
                var source=AssetDatabase.GetAssetPath(prefab);
                var own=source.StartsWith(Root)?source:Root+"/Prefabs/"+Path.GetFileName(source);
                if(source!=own&&!File.Exists(own))AssetDatabase.CopyAsset(source,own);
                var contents=PrefabUtility.LoadPrefabContents(own);
                try
                {
                    foreach(var r in contents.GetComponentsInChildren<Renderer>(true))
                    if(r.name.Contains("Tejas"))
                        r.sharedMaterials=Enumerable.Repeat(Load<Material>("Assets/06_Environment/VillageE07/Materials/Slate.mat"),r.sharedMaterials.Length).ToArray();
                    PrefabUtility.SaveAsPrefabAsset(contents,own);
                }finally{PrefabUtility.UnloadPrefabContents(contents);}
                library.Improved.First(b=>b.Prefab==prefab).Prefab=Load<GameObject>(own);
            }
            EditorUtility.SetDirty(library);AssetDatabase.SaveAssets();
            Debug.Log("P2_VAI07_GROUND_R2_PASS alpha assigned after terrain asset creation; source maps preserved");
        }
        public static void InspectAndRevise()
        {
            var log=new List<string>();
            foreach(var path in new[]{"Assets/Art/Environments/Aethernia/VillaTripo/Refinement02/Terrain Refinement 02.asset",Root+"/Terrain/Village.asset"})
            {
                var d=Load<TerrainData>(path);var a=d.GetAlphamaps(0,0,d.alphamapWidth,d.alphamapHeight);var sums=new double[d.alphamapLayers];
                for(var y=0;y<d.alphamapHeight;y++)for(var x=0;x<d.alphamapWidth;x++)for(var i=0;i<sums.Length;i++)sums[i]+=a[y,x,i];
                log.Add(path+"|alpha="+string.Join(",",sums.Select(v=>v.ToString("F1")))+"|tex="+string.Join(";",d.alphamapTextures.Select(t=>AssetDatabase.GetAssetPath(t)+":"+t.width)));
            }
            EditorSceneManager.OpenScene(Comparison);
            foreach(var t in Terrain.activeTerrains)log.Add("MATERIAL|"+t.name+"|"+t.materialTemplate.shader.name+"|"+AssetDatabase.GetAssetPath(t.materialTemplate));
            foreach(var name in new[]{"StoneCottage_45x45m","VillageInn_55x6m"})
            foreach(var r in Load<GameObject>(E07+"Architecture/"+name+".prefab").GetComponentsInChildren<Renderer>())
                if(r.name.ToLowerInvariant().Contains("roof"))log.Add("ROOF|"+name+"|"+string.Join(";",r.sharedMaterials.Select(m=>AssetDatabase.GetAssetPath(m))));
            BuildCommand();AssetDatabase.SaveAssets();
            File.WriteAllLines(VisualIntegration07Evidence.Folder+"/revision-diagnostic.txt",log);
            Debug.Log("P2_VAI07_REVISION_DIAGNOSTIC_PASS");
        }
        public static void RefinePropVisibility()
        {
            var lib=Load<VisualWorld06Library>(Root+"/Library.asset");lib.RusticContainer=lib.Find("barrel");EditorUtility.SetDirty(lib);
            foreach(var path in new[]{Comparison,Chapter01Flow.ScenePath})
            {
                var scene=EditorSceneManager.OpenScene(path);var old=scene.GetRootGameObjects().Single(g=>g.name=="VWE06 · visual world");
                foreach(var pair in new[]{("logpile",new Vector3(9.60f,0,1.40f)),("wheelbarrow",new Vector3(9.60f,0,-.40f))})
                {
                    var go=old.GetComponentsInChildren<Transform>().Single(t=>t.name==lib.Find(pair.Item1).name).gameObject;
                    go.transform.position=pair.Item2;
                    var b=VisualWorld06Inspection.BoundsOf(go);var scale=go.transform.lossyScale;
                    if(NavMesh.SamplePosition(go.transform.position,out _,.12f,NavMesh.AllAreas))
                    {
                        var box=go.GetComponent<BoxCollider>();if(box==null)box=go.AddComponent<BoxCollider>();box.center=go.transform.InverseTransformPoint(b.center);
                        box.size=new Vector3(b.size.x/scale.x,b.size.y/scale.y,b.size.z/scale.z)*.88f;
                        var obstacle=go.GetComponent<NavMeshObstacle>();if(obstacle==null)obstacle=go.AddComponent<NavMeshObstacle>();obstacle.shape=NavMeshObstacleShape.Box;
                        obstacle.center=box.center;obstacle.size=box.size;obstacle.carving=true;
                    }
                }
                EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
            var lines=new List<string>();
            foreach(var binding in KingdomVisualLibrary.Shared.Improved)
                lines.Add(binding.Id+"|"+AssetDatabase.GetAssetPath(binding.Prefab)+"|"+VisualWorld06Inspection.BoundsOf(binding.Prefab));
            lines.Add("Fortress|"+AssetDatabase.GetAssetPath(KingdomVisualLibrary.Shared.FortressDetails));
            AssetDatabase.SaveAssets();File.WriteAllLines(VisualIntegration07Evidence.Folder+"/final-building-library.txt",lines);
            Debug.Log("P2_VAI07_PROP_VISIBILITY_PASS");
        }
        public static void DeployAccepted()
        {
            if(!File.Exists(VisualIntegration07Evidence.Folder+"/comparison-approved.txt"))
                throw new InvalidOperationException("Review comparison captures first");
            Apply(Chapter01Flow.ScenePath);
            File.AppendAllLines(VisualIntegration07Evidence.Folder+"/authoring.txt",report);
            Debug.Log("P2_VAI07_DEPLOY_PASS");
        }
    }
}
