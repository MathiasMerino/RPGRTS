using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Environment
{
    public static partial class VillaTripoAuthor
    {
        public const string RefinementScene = "Assets/01_Scenes/01_GAMEPLAY/Aethernia_Environment_Refinement_02.unity";
        public const string RefinementName = "Entorno 02 · terreno y vegetación";
        private const string RefinementAssets = Root + "/Refinement02";
        private static readonly Vector2 PilotCentre = new(-7, 0);
        private static readonly (Vector2 Centre, Vector2 Radius)[] Paving = {
            (new(-2.6f, -.6f), new(5.4f, 4.1f)), (new(-14.9f,-10.08f), new(1.85f,.83f)),
            (new(1.25f,-8.24f), new(2.93f,1.58f)), (new(-1.1f,8.72f), new(1.8f,.87f))
        };

        [MenuItem("Tools/Aethernia/Open Environment Refinement 02")]
        private static void OpenRefinement()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(RefinementScene);
        }

        public static void RefineEnvironment02()
        {
            if (File.Exists(RefinementScene) || AssetDatabase.IsValidFolder(RefinementAssets))
                throw new InvalidOperationException("La escena o su biblioteca de refinamiento ya existen.");
            using var sha = System.Security.Cryptography.SHA256.Create();
            byte[] Hash(string path) => sha.ComputeHash(File.ReadAllBytes(path));
            var originals = new[] { Scene, Scene + ".meta", Main, Main + ".meta", Root + "/World/Villa Terrain.asset" };
            var originalHashes = originals.Select(Hash).ToArray();
            var scene = EditorSceneManager.OpenScene(Scene);
            var world = GameObject.Find(WorldName).transform;
            var terrain = world.GetComponentInChildren<Terrain>();
            var sourceData = terrain.terrainData;
            var physics = EnvironmentPhysicsSnapshot.Capture(scene);
            var flow = Object.FindAnyObjectByType<DemoFlow>();
            flow.SetLocalSaveFile("villa-refinement-02-v1.json");
            EditorUtility.SetDirty(flow);
            EnvironmentMaterials.Folder(RefinementAssets);
            var root = Group(world, RefinementName);
            var data = Object.Instantiate(sourceData);
            data.name = "Terrain Refinement 02";
            AssetDatabase.CreateAsset(data, RefinementAssets + "/Terrain Refinement 02.asset");
            terrain.terrainData = data;
            terrain.GetComponent<TerrainCollider>().terrainData = data;
            PaintNaturalTerrain(data, sourceData);
            var oldDetail = world.Find("Vegetación y pavimento de la villa");
            oldDetail.Find("Adoquines del sector").gameObject.SetActive(false);
            foreach (Transform child in oldDetail)
                if (child.name.StartsWith("Pradera agrupada", StringComparison.Ordinal)) child.gameObject.SetActive(false);
            var returnLoop = GameObject.Find("UX02 connected frontier world")?.transform.Find("Village return loop");
            if (returnLoop != null && returnLoop.TryGetComponent<MeshRenderer>(out var oldRoad))
            {
                oldRoad.enabled = false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(oldRoad);
            }
            DressNaturalTerrain(root, terrain);
            RefineAfternoon(world);
            if (physics != EnvironmentPhysicsSnapshot.Capture(scene))
                throw new InvalidOperationException("El refinamiento alteró el suelo físico o los colliders.");
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, RefinementScene)) throw new InvalidOperationException("No se guardó la copia de refinamiento.");
            AssetDatabase.SaveAssets();
            if (originals.Where((path, i) => !Hash(path).SequenceEqual(originalHashes[i])).Any())
                throw new InvalidOperationException("Cambió un archivo original.");
            Directory.CreateDirectory("Logs/EnvironmentRefinement02");
            File.WriteAllLines("Logs/EnvironmentRefinement02/source-hashes.txt", originals.Select((path,i) => $"{BitConverter.ToString(originalHashes[i]).Replace("-", "")}  {path}"));
            Debug.Log("REFINEMENT02: 60 m sector, terrain height and colliders preserved; original scenes, metadata and source terrain verified by SHA-256.");
        }

        public static void RefreshRefinementTerrain()
        {
            var data = AssetDatabase.LoadAssetAtPath<TerrainData>(RefinementAssets + "/Terrain Refinement 02.asset");
            var source = AssetDatabase.LoadAssetAtPath<TerrainData>(Root + "/World/Villa Terrain.asset");
            if (data == null || source == null || data == source)
                throw new InvalidOperationException("Falta la copia del terreno o su fuente.");
            PaintNaturalTerrain(data, source);
            AssetDatabase.SaveAssets();
            Debug.Log("REFINEMENT02: Ground paint refreshed.");
        }

        private static float Smooth(float start, float end, float value) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(start, end, value));

        private static void PaintNaturalTerrain(TerrainData data, TerrainData source)
        {
            var res = data.alphamapResolution;
            var existing = source.GetAlphamaps(0, 0, res, res);
            var layers = source.terrainLayers;
            var painted = new float[res,res,8];
            var moss = DetailLayer("Musgo de ribera",layers[0],1.9f,new Color(.58f,.69f,.43f));
            var rock = DetailLayer("Piedra integrada",layers[2],1.3f,new Color(.57f,.51f,.42f));
            var dark = DetailLayer("Tierra húmeda",layers[1],2.1f,new Color(.64f,.55f,.46f));
            var compact = DetailLayer("Tierra compactada",layers[1],3.2f,new Color(.85f,.72f,.56f));
            var loop = new[] { new Vector2(-16,-16),new(-14,-16.8f),new(-11,-14.6f),new(-8,-11.8f),new(-7.4f,-7.4f) };
            for (var z = 0; z < res; z++)
            for (var x = 0; x < res; x++)
            {
                var p=new Vector2(Mathf.Lerp(Minimum.x,Maximum.x,x/(res-1f)),Mathf.Lerp(Minimum.y,Maximum.y,z/(res-1f)));
                var fromCentre = p-PilotCentre;
                var blend=1-Smooth(25,30,Mathf.Max(Mathf.Abs(fromCentre.x),Mathf.Abs(fromCentre.y)));
                var earth = existing[z,x,1];
                var oldStone = existing[z,x,2];
                var oldGrass = existing[z,x,0] + existing[z,x,3];
                for (var i=0;i<4;i++) painted[z,x,i]=existing[z,x,i]*(1-blend);
                if (blend <= 0) continue;
                var coarse=Mathf.PerlinNoise(p.x*.18f+27,p.y*.16f+69);
                var fine=Mathf.PerlinNoise(p.x*.67f+7,p.y*.61f+16);
                var track=1-Smooth(.64f,1.46f,Distance(p,loop)+(fine-.5f)*.38f);
                var dirt=Mathf.Clamp01(earth+oldStone*.69f+track*.86f);
                var stones=oldStone*Mathf.Lerp(.14f,.26f,fine)+(1-dirt)*(1-oldStone)*Smooth(.69f,.87f,coarse)*Smooth(.48f,.73f,fine)*.32f;
                stones=Mathf.Min(stones,1-dirt);
                var damp=Mathf.Lerp(.18f,.58f,Smooth(.32f,.74f,coarse));
                var compactSurface=Mathf.Lerp(.68f,.86f,Smooth(.32f,.68f,fine));
                var remaining=Mathf.Max(0,1-dirt-stones);
                var mossAmount=remaining*Smooth(.40f,.73f,coarse)*Mathf.Lerp(.11f,.52f,fine);
                var dry=oldGrass>.02f?existing[z,x,3]/oldGrass:.25f;
                dry=Mathf.Lerp(dry,Smooth(.32f,.76f,coarse*.68f+fine*.32f),.66f)*.87f;
                painted[z,x,0]+=(remaining-mossAmount)*(1-dry)*blend;
                painted[z,x,3]+=(remaining-mossAmount)*dry*blend;
                painted[z,x,1]+=dirt*compactSurface*blend;
                painted[z,x,2]+=stones*.42f*blend;
                painted[z,x,4]=mossAmount*blend;
                painted[z,x,5]=stones*.58f*blend;
                painted[z,x,6]=dirt*(1-compactSurface)*damp*blend;
                painted[z,x,7]=dirt*(1-compactSurface)*(1-damp)*blend;
            }
            data.terrainLayers=layers.Concat(new[]{moss,rock,dark,compact}).ToArray();
            data.SetAlphamaps(0,0,painted);
            EditorUtility.SetDirty(data);
        }

        private static TerrainLayer DetailLayer(string name,TerrainLayer source,float metres,Color tint)
        {
            var path=RefinementAssets+"/"+name+".terrainlayer";
            var existing=AssetDatabase.LoadAssetAtPath<TerrainLayer>(path);
            if(existing!=null)return existing;
            var layer=Object.Instantiate(source);
            layer.name=name; layer.tileSize=new Vector2(metres,metres*.92f); layer.diffuseRemapMax=(Vector4)tint;
            AssetDatabase.CreateAsset(layer,path);
            return layer;
        }

        private static void DressNaturalTerrain(Transform root,Terrain terrain)
        {
            var random=new System.Random(48921);
            float Range(float min,float max) => Mathf.Lerp(min,max,(float)random.NextDouble());
            var grass=ValleyMaterial("Meadow");var dry=ValleyMaterial("Dry Grass");var fern=ValleyMaterial("Fern");
            var lilac=ValleyMaterial("Heather Flower");var gold=ValleyMaterial("Ochre Flower");
            var stone=new Material(ValleyMaterial("Weathered Paving")) {name="Adoquín húmedo"};
            stone.color=new Color(.66f,.60f,.49f); stone.SetFloat("_Smoothness",.13f);
            AssetDatabase.CreateAsset(stone,RefinementAssets+"/Adoquin humedo.mat");
            var lightStone=new Material(stone) {name="Adoquín gastado",color=new Color(.77f,.70f,.57f)};
            AssetDatabase.CreateAsset(lightStone,RefinementAssets+"/Adoquin gastado.mat");
            var cobbles=new FrontierArtMesh();
            foreach(var area in Paving)
            {
                var row=0;
                for(var z=-area.Radius.y;z<area.Radius.y;z+=.30f,row++)
                for(var x=-area.Radius.x;x<area.Radius.x;x+=.40f)
                {
                    var offset=new Vector2(x+(row%2)*.18f+Range(-.032f,.032f),z+Range(-.028f,.028f));
                    var oval=Vector2.Scale(offset,new Vector2(1/area.Radius.x,1/area.Radius.y)).sqrMagnitude;
                    if(oval>Range(.82f,1.20f)||Range(0,1)<Mathf.Lerp(.04f,.31f,oval))continue;
                    var point=area.Centre+offset;
                    var width=Range(.26f,.385f);var depth=Range(.19f,.282f);
                    var position=new Vector3(point.x,Y(terrain,point.x,point.y)-.013f,point.y);
                    cobbles.Block(Range(0,1)<.22f?lightStone:stone,position,new Vector3(width,Range(.050f,.084f),depth),Range(.028f,.061f),Quaternion.Euler(0,Range(-13,13),0));
                }
            }
            AddMesh("Empedrado irregular",cobbles);
            var paths=new[] {MainRoad,Residence,MarketRoad,ChapelRoad,FarmRoad};
            var sourceRoot=GameObject.Find(WorldName).transform;
            var foundations=sourceRoot.GetComponentsInChildren<BoxCollider>().Where(c=>c.enabled && c.size.y>.85f && c.size.x>1.1f && c.size.z>1.1f)
                .Select(c=>c.bounds).Concat(new[]{new Bounds(new Vector3(6,0,6),new Vector3(6,1,8)),new Bounds(new Vector3(-2,0,5),new Vector3(3,1,3))}).ToArray();
            for(var chunk=0;chunk<12;chunk++)
            {
                var mesh=new FrontierArtMesh();
                for(var i=0;i<380;i++)
                {
                    var p=new Vector2(-36+chunk%4*15+Range(0,14.8f),-28+chunk/4*19+Range(0,18.7f));
                    var at=new Vector3(p.x,Y(terrain,p.x,p.y),p.y);
                    if(foundations.Any(b=>b.SqrDistance(new Vector3(at.x,b.center.y,at.z))<.14f))continue;
                    if(Paving.Any(a=>Vector2.Scale(p-a.Centre,new Vector2(1/a.Radius.x,1/a.Radius.y)).sqrMagnitude<1.18f))continue;
                    var clearance=float.PositiveInfinity;
                    for(var j=0;j<paths.Length;j++)clearance=Mathf.Min(clearance,Distance(p,paths[j])-(j==0?2.28f:1.18f));
                    if(clearance<-.38f)continue;
                    var colony=Mathf.PerlinNoise(p.x*.49f+23,p.y*.39f+32);
                    if(colony<Range(.35f,.69f))continue;
                    if(clearance<.27f && Range(0,1)<.84f)
                    {
                        var size=Range(.07f,.19f);
                        mesh.Block(stone,at-Vector3.up*.008f,new Vector3(size,.036f,size*.75f),size*.26f,Quaternion.Euler(0,Range(0,180),0));
                        continue;
                    }
                    var h=Range(.075f,.21f)*(colony>.66f?1.65f:1);
                    var blades=random.Next(4,8);
                    for(var k=0;k<blades;k++)
                    {
                        var angle=Range(0,Mathf.PI*2);var outward=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                        var start=at+outward*Range(.025f,.085f);
                        mesh.Leaf(k%4==0?dry:grass,start,start+Vector3.up*h*Range(.54f,1.13f)+outward*h*Range(.26f,.91f),Range(.014f,.028f),.009f);
                    }
                    if(i%13==0 && clearance>.36f && colony>.57f)
                    {
                        var top=at+Vector3.up*(h+.085f);
                        mesh.Leaf(fern,at,top,.013f,.006f);
                        for(var k=0;k<5;k++)mesh.Leaf(i%2==0?lilac:gold,top,top+Quaternion.Euler(0,k*72,0)*Vector3.right*.044f,.017f,.008f);
                    }
                }
                AddMesh($"Pradera por grupos {chunk+1:00}",mesh);
            }
            var markers=Group(root,"Reservas de vegetación Tripo");
            foreach(var (name,x,z) in new[]{("Roble · ribera",-22f,-7f),("Rocas · linde",-19.8f,-12.2f),("Arbustos · jardín",-16.7f,-8.6f)})
                Group(markers,name,new Vector3(x,Y(terrain,x,z),z));

            void AddMesh(string name,FrontierArtMesh mesh) => mesh.Save(Group(root,name),name,RefinementAssets+"/"+name+".asset",false);
        }

        private static void RefineAfternoon(Transform world)
        {
            var volume=world.GetComponentsInChildren<Volume>().Single(v=>v.name=="Atardecer · URP");
            var profile=ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile,RefinementAssets+"/Atardecer refinado.asset");
            foreach(var component in volume.sharedProfile.components)
            {
                var copy=Object.Instantiate(component);profile.components.Add(copy);AssetDatabase.AddObjectToAsset(copy,profile);
            }
            volume.sharedProfile=profile;
            if(profile.TryGet<ColorAdjustments>(out var grade)) {grade.postExposure.Override(.31f);grade.contrast.Override(4);grade.saturation.Override(-3);EditorUtility.SetDirty(grade);}
            if(profile.TryGet<Bloom>(out var bloom)) {bloom.intensity.Override(.14f);EditorUtility.SetDirty(bloom);}
            if(profile.TryGet<WhiteBalance>(out var warmth)) {warmth.temperature.Override(3);EditorUtility.SetDirty(warmth);}
            var sun=RenderSettings.sun;
            if(sun!=null)
            {
                sun.color=new Color(1,.90f,.75f);sun.intensity=1.64f;sun.shadowStrength=.82f;sun.shadows=LightShadows.Soft;
                sun.transform.rotation=Quaternion.Euler(35,32,0);
            }
            RenderSettings.ambientSkyColor=new Color(.68f,.71f,.74f);
            RenderSettings.ambientEquatorColor=new Color(.51f,.51f,.45f);
            EditorUtility.SetDirty(profile);
        }
    }
}
