using System;
using System.IO;
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Environment
{
    public static partial class VillaTripoAuthor
    {
        public const string WorldName = "Villa Tripo · sector jugable";
        private const string Library = "Assets/23_Production2/Environment/WorldRebuild";
        private static readonly Vector2[] MainRoad = { new(-31,2), new(-23,1), new(-17,2.4f), new(-11,1.4f), new(-5,1), new(0,-1.6f), new(6,-2.9f), new(13,-2), new(20,-4.5f), new(28,-6.0f) };
        private static readonly Vector2[] Residence = { new(-16,-13), new(-15,-9.7f), new(-12,-6.5f), new(-8,-4), new(-5,1) };
        private static readonly Vector2[] MarketRoad = { new(-5,1), new(-3,-3), new(1,-8), new(5,-12), new(12,-15) };
        private static readonly Vector2[] ChapelRoad = { new(-5,1), new(-3,5), new(-2,9), new(2,12.1f), new(3.7f,14.1f), new(5,24) };
        private static readonly Vector2[] FarmRoad = { new(13,-2), new(16,-7), new(18,-11), new(22,-14), new(27,-17) };
        private static readonly Vector2[] StoneCircle = { new(-5.8f,-3.2f),new(-2.3f,-4.3f),new(1.4f,-3),new(2.2f,-.6f),new(.6f,1.6f),new(-3.2f,2.3f),new(-6.7f,1.6f) };
        private static readonly Vector2Int Minimum = new(-67,-34), Maximum = new(31,32);

        [MenuItem("Tools/Aethernia/Open Villa Tripo Test")]
        private static void Open()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(Scene);
        }

        public static void BuildPlayable()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Scene) != null) throw new InvalidOperationException("La escena de prueba ya existe.");
            var reference = AssetDatabase.LoadAssetAtPath<GameObject>(Reference);
            if (reference == null) throw new InvalidOperationException("Falta el prefab Tripo con materiales.");
            using var sha = System.Security.Cryptography.SHA256.Create();
            var mainHash = sha.ComputeHash(File.ReadAllBytes(Main));
            var scene = EditorSceneManager.OpenScene(Main);
            // Save as a separate scene before any visual or navigation changes.
            if (!EditorSceneManager.SaveScene(scene,Scene)) throw new InvalidOperationException("No se pudo crear la escena de prueba.");
            var flow = Object.FindAnyObjectByType<DemoFlow>();
            flow.SetLocalSaveFile("villa-tripo-test-v1.json");
            flow.CameraRig.ConfigureComposition(40,45,7.35f,15);
            flow.GetComponent<UxExperienceView>().EnableClassPortrait();
            EditorUtility.SetDirty(flow);
            EditorUtility.SetDirty(flow.CameraRig);
            EditorUtility.SetDirty(flow.GetComponent<UxExperienceView>());
            var world = Group(null,WorldName);
            var legacy = GameObject.Find(WorldRebuildAuthor.RootName).transform;
            legacy.Find("Terreno, caminos y plaza").gameObject.SetActive(false);
            legacy.Find("Horizonte del valle/Laderas exteriores").gameObject.SetActive(false);
            legacy.Find("Horizonte del valle/Adoquín de tránsito en la plaza").gameObject.SetActive(false);
            // Keep the authored district and tactical regions at their existing anchors.
            var terrain = Ground(Group(world,"Terreno y caminos"));
            Furnish(world, terrain);
            PlaceReference(world, reference, terrain);
            PlaceLandmarks(world, terrain);
            ProtectEdges(world);
            Bake(world);
            Grade(world,legacy);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("No se pudo guardar la villa jugable.");
            AssetDatabase.SaveAssets();
            if (!mainHash.SequenceEqual(sha.ComputeHash(File.ReadAllBytes(Main))))
                throw new InvalidOperationException("El archivo original cambió durante la autoría.");
            Debug.Log("VILLA_PLAYABLE: independent scene with native terrain, local NavMesh and isolated save.");
        }

        private static Transform Group(Transform parent,string name,Vector3 position=default)
        {
            var node=new GameObject(name).transform;
            node.SetParent(parent,false);node.localPosition=position;
            return node;
        }

        private static float CentreHeight(float x,float z)
        {
            // Existing RPG and RTS anchors stay at y=0; rounded hills are outside the authored routes.
            var edge = Mathf.Max(Mathf.InverseLerp(21,31,Mathf.Abs(z)), Mathf.InverseLerp(22,31,x));
            return edge * edge * (.33f + Mathf.PerlinNoise(x*.13f+11,z*.12f+21)*1.25f);
        }

        private static Terrain Ground(Transform root)
        {
            var path=Root+"/World";
            EnvironmentMaterials.Folder(path);
            var data=new TerrainData { heightmapResolution=129, alphamapResolution=512, baseMapResolution=1024 };
            data.size=new Vector3(Maximum.x-Minimum.x,2.8f,Maximum.y-Minimum.y);
            var heights=new float[129,129];
            for(var z=0;z<129;z++)for(var x=0;x<129;x++)
            {
                var px=Mathf.Lerp(Minimum.x,Maximum.x,x/128f);var pz=Mathf.Lerp(Minimum.y,Maximum.y,z/128f);
                heights[z,x]=(CentreHeight(px,pz)+.025f)/data.size.y;
            }
            data.SetHeights(0,0,heights);
            data.terrainLayers=new[]{
                Layer("Pradera", "VillageE07/Textures/Grass_Albedo.png","Medieval/Textures/Ground_Normal.png",2.6f,.07f,new Color(.74f,.79f,.62f)),
                Layer("Tierra pisada", "Medieval/Textures/Earth_Albedo.png","Medieval/Textures/Earth_Normal.png",2.8f,.11f,new Color(.76f,.67f,.55f)),
                Layer("Piedra de plaza", "Medieval/Textures/Stone_Albedo.png","Medieval/Textures/Stone_Normal.png",1.8f,.15f,new Color(.71f,.65f,.55f)),
                Layer("Pradera seca", "VillageE07/Textures/Grass_Albedo.png","Medieval/Textures/Ground_Normal.png",2.1f,.08f,new Color(.89f,.81f,.58f))
            };
            PaintPaths(data);
            AssetDatabase.CreateAsset(data,path+"/Villa Terrain.asset");
            var node=Terrain.CreateTerrainGameObject(data);
            node.name="Superficie física de la villa";
            node.transform.SetParent(root,false); node.transform.localPosition=new Vector3(Minimum.x,-.025f,Minimum.y);
            var terrain=node.GetComponent<Terrain>();
            terrain.heightmapPixelError=8;
            terrain.basemapDistance=72;
            terrain.materialTemplate=new Material(Shader.Find("Universal Render Pipeline/Terrain/Lit"));
            AssetDatabase.CreateAsset(terrain.materialTemplate,path+"/Villa Terrain URP.mat");
            foreach(var name in new[]{"ReferenceGround_40m/Surface at Y=0","UX01 Western muster ground/Muster soil 40x34m","UX02 connected frontier world/Forest physical floor"})
            {
                var old=GameObject.Find(name);
                if(old!=null&&old.TryGetComponent<BoxCollider>(out var floor))floor.enabled=false;
            }
            return terrain;
        }

        private static void PaintPaths(TerrainData data)
        {
            var colors=new float[512,512,4];
            var routes=new[] {MainRoad,Residence,MarketRoad,ChapelRoad,FarmRoad};
            for(var z=0;z<512;z++)for(var x=0;x<512;x++)
            {
                var p=new Vector2(Mathf.Lerp(Minimum.x,Maximum.x,x/511f),Mathf.Lerp(Minimum.y,Maximum.y,z/511f));
                var noise=Mathf.PerlinNoise(p.x*.41f+19,p.y*.43f+36)-.5f;
                var track=float.PositiveInfinity;
                for(var i=0;i<routes.Length;i++)track=Mathf.Min(track,Distance(p,routes[i])-(i==0?2.20f:1.07f));
                var earth=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.2f,.68f,track+noise*.86f));
                var plaza=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.65f,1.08f,new Vector2((p.x+2.6f)/5.4f,(p.y+.6f)/4.10f).sqrMagnitude+noise*.10f));
                var market=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.51f,1.16f,new Vector2((p.x-1.3f)/3.3f,(p.y+8.2f)/2.03f).sqrMagnitude));
                var paving=Mathf.Max(plaza,market)*.92f;
                var dry=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.38f,.75f,Mathf.PerlinNoise(p.x*.17f+34,p.y*.14f+42)));
                colors[z,x,0]=(1-earth)*(1-paving)*(1-dry);
                colors[z,x,1]=earth*(1-paving);
                colors[z,x,2]=paving;
                colors[z,x,3]=(1-earth)*(1-paving)*dry;
            }
            data.SetAlphamaps(0,0,colors);
        }

        private static TerrainLayer Layer(string name,string color,string normal,float tile,float smoothness,Color tint)
        {
            var layer=new TerrainLayer { name=name,tileSize=Vector2.one*tile,smoothness=smoothness,metallic=0,normalScale=.66f,
                diffuseTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/06_Environment/"+color),
                normalMapTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/06_Environment/"+normal),diffuseRemapMax=(Vector4)tint };
            AssetDatabase.CreateAsset(layer,Root+"/World/"+name+".terrainlayer");
            return layer;
        }

        private static float Distance(Vector2 p,Vector2[] path)
        {
            var best=float.MaxValue;
            for(var i=1;i<path.Length;i++)
            {
                var a=path[i-1];var d=path[i]-a;
                var t=Mathf.Clamp01(Vector2.Dot(p-a,d)/d.sqrMagnitude);
                best=Mathf.Min(best,(p-a-d*t).sqrMagnitude);
            }
            return Mathf.Sqrt(best);
        }

        private static void Bake(Transform world)
        {
            var surface=GameObject.Find("Baked Navigation").GetComponent<NavMeshSurface>();
            surface.RemoveData();surface.navMeshData=null;
            surface.collectObjects=CollectObjects.Volume;
            surface.center=new Vector3(-18,0,-1);
            surface.size=new Vector3(100,10,67);
            surface.useGeometry=NavMeshCollectGeometry.PhysicsColliders;
            surface.BuildNavMesh();
            if(surface.navMeshData==null)throw new InvalidOperationException("El terreno no produjo NavMesh.");
            const string path=Root+"/World/Villa Navigation.asset";
            var previous=AssetDatabase.LoadAssetAtPath<NavMeshData>(path);
            if(previous==null)AssetDatabase.CreateAsset(surface.navMeshData,path);
            else
            {
                var baked=surface.navMeshData;
                surface.RemoveData();
                EditorUtility.CopySerialized(baked,previous);
                Object.DestroyImmediate(baked);
                surface.navMeshData=previous;
                surface.AddData();
                EditorUtility.SetDirty(previous);
            }
            if(!NavMesh.SamplePosition(new Vector3(-10,0,1.4f),out _,.25f,NavMesh.AllAreas))
                throw new InvalidOperationException("La entrada del jugador quedó fuera de la navegación.");
        }

        public static void RefineFootprints()
        {
            var scene=EditorSceneManager.OpenScene(Scene);
            var root=GameObject.Find(WorldName).transform;
            foreach(Transform lot in root.Find("Casas Tripo · lotes de muestra"))
                KeepOnlyGroundOutside(lot.GetComponent<BoxCollider>());
            Bake(root);
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("No se guardaron las huellas de navegación.");
            AssetDatabase.SaveAssets();
        }

        public static void FinalizeLayout()
        {
            var scene=EditorSceneManager.OpenScene(Scene);
            var world=GameObject.Find(WorldName).transform;
            var terrain=world.GetComponentInChildren<Terrain>();
            var chapel=world.Find("Casas Tripo · lotes de muestra/Vivienda del cruce");
            if(chapel==null)throw new InvalidOperationException("Falta la capilla por reubicar.");
            chapel.name="Capilla del cruce";
            chapel.position=new Vector3(3.7f,Y(terrain,3.7f,16f),16f);
            var marker=world.Find("Anclajes RPG y RTS/Capilla · reserva");
            marker.name="Capilla";
            marker.position=new Vector3(2f,Y(terrain,2f,12.1f),12.1f);
            PaintPaths(terrain.terrainData);
            EditorUtility.SetDirty(terrain.terrainData);
            Bake(world);
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("No se guardó la distribución final.");
            AssetDatabase.SaveAssets();
        }

        private static void KeepOnlyGroundOutside(BoxCollider box)
        {
            var volume=box.GetComponent<NavMeshModifierVolume>();
            if(volume==null)volume=box.gameObject.AddComponent<NavMeshModifierVolume>();
            volume.area=NavMesh.GetAreaFromName("Not Walkable");
            volume.center=new Vector3(box.center.x,.7f,box.center.z);
            volume.size=new Vector3(box.size.x,3.4f,box.size.z);
        }

        private static void ProtectEdges(Transform parent)
        {
            var group=Group(parent,"Límites físicos del sector");
            void Wall(Vector3 point,Vector3 size)
            {
                var collider=Group(group,"Borde",point).gameObject.AddComponent<BoxCollider>();collider.size=size;
            }
            Wall(new Vector3(-65,1.2f,0),new Vector3(.9f,3.8f,66));
            Wall(new Vector3(29,1.2f,0),new Vector3(.9f,3.8f,66));
            Wall(new Vector3(-18,1.2f,-32),new Vector3(95,3.8f,.9f));
            Wall(new Vector3(-18,1.2f,30),new Vector3(95,3.8f,.9f));
        }

        private static void Grade(Transform world,Transform old)
        {
            var source=old.GetComponentInChildren<Volume>().sharedProfile;
            var profile=ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile,Root+"/World/Villa Tarde.asset");
            foreach(var component in source.components)
            {
                var copy=Object.Instantiate(component);profile.components.Add(copy);AssetDatabase.AddObjectToAsset(copy,profile);
            }
            profile.TryGet<ColorAdjustments>(out var grade);grade.postExposure.Override(.44f);grade.contrast.Override(3);
            profile.TryGet<Bloom>(out var bloom);bloom.intensity.Override(.17f);
            var volume=Group(world,"Atardecer · URP").gameObject.AddComponent<Volume>();volume.isGlobal=true;volume.priority=46;volume.sharedProfile=profile;
            EditorUtility.SetDirty(profile);EditorUtility.SetDirty(grade);EditorUtility.SetDirty(bloom);
        }
    }
}
