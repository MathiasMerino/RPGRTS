using System;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aethernia.Editor.Environment
{
    public static partial class WorldRebuildAuthor
    {
        public static void MatchPhysicalLandmarks()
        {
            var scene = EditorSceneManager.OpenScene(Casa1Author.ScenePath);
            var world = GameObject.Find(RootName);
            if (world == null || world.transform.Find("Hitos sobre colisiones existentes") != null)
                throw new InvalidOperationException("Se requiere el valle instalado sin los hitos de colisión.");
            var before = EnvironmentPhysicsSnapshot.Capture(scene);
            random = new System.Random(2801);
            MaterialsForLandmarks();
            var root = Group(world.transform, "Hitos sobre colisiones existentes");
            var village = GameObject.Find("E07 Medieval Village").transform;
            var frontier = GameObject.Find("UX02 connected frontier world").transform;
            var groups = new[] { village.Find("Village activity and quest dressing"), village.Find("Temperate woodland and ground cover"),
                frontier.Find("Woodland edge and landmarks"), frontier.Find("Ruins entrance framing") };
            var objects = new FrontierArtMesh();
            var rocks = new FrontierArtMesh();
            var count = 0;
            foreach (var group in groups.Where(g => g != null))
            foreach (var collider in group.GetComponentsInChildren<BoxCollider>())
            {
                if (!collider.enabled || collider.isTrigger) continue;
                var bounds = collider.bounds;
                var at = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                var name = collider.name;
                switch (name.Split('_')[0])
                {
                    case "VillageWell":
                    case "Fence":
                        continue;
                    case "Boulder":
                        Rock(rocks, at, Vector3.Scale(bounds.size, P(.57f,.86f,.55f)), stone);
                        Fern(rocks,at+P(bounds.extents.x*.75f,0,.12f),.30f);
                        break;
                    case "FallenLog":
                    case "Woodpile":
                        WoodStack(objects,at,bounds.size,collider.transform.rotation);
                        break;
                    case "Handcart":
                        Cart(objects,at,collider.transform.rotation);
                        break;
                    case "Bench":
                        Bench(objects,at);
                        break;
                    case "Table":
                        Table(objects,at);
                        break;
                    case "SupplySack":
                    case "WickerBasket":
                        Rock(objects,at,Vector3.Scale(bounds.size,P(.62f,.95f,.61f)),blue,false,8);
                        break;
                    case "Crate":
                        Crate(objects,at,Mathf.Max(bounds.size.x,bounds.size.z));
                        break;
                    case "Barrel":
                        Barrel(objects,at,Mathf.Max(bounds.extents.x,bounds.extents.z),bounds.size.y);
                        break;
                    case "VillageLantern":
                        Lamp(objects,root,at,2.10f);
                        root.GetChild(root.childCount-1).GetComponent<Light>().intensity=3.8f;
                        break;
                    case "WayfindingSign":
                        Waymarker(objects,at);
                        break;
                    case "ToolRack":
                        WoodStack(objects,at,bounds.size,collider.transform.rotation);
                        break;
                    default:
                        continue;
                }
                count++;
            }
            Fence(objects,P(-15.55f,0,-10.88f),P(-13.65f,0,-10.88f));
            Save(root,"Carreta, mobiliario y suministros",objects);
            Save(root,"Rocas del linde y la ruina",rocks);
            if (before != EnvironmentPhysicsSnapshot.Capture(scene)) throw new InvalidOperationException("Cambió la geometría física.");
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("No se guardaron los hitos visibles.");
            UnityEditor.AssetDatabase.SaveAssets();
            Debug.Log($"WORLD_REBUILD: {count} existing solid anchors now have replacement visuals.");
        }

        private static void MaterialsForLandmarks()
        {
            Material M(string name) => UnityEditor.AssetDatabase.LoadAssetAtPath<Material>($"{Library}/Materials/{name}.mat");
            stone=M("Weathered Paving");grey=M("Cliff Stone");lime=M("Warm Stone");moss=M("Lichen");
            bark=M("Oak Bark");oak=M("Cured Oak");sage=M("Fern");blue=M("Natural Linen");iron=M("Forged Iron");glass=M("Window Amber");
        }

        private static void WoodStack(FrontierArtMesh mesh,Vector3 at,Vector3 size,Quaternion rotation)
        {
            for(var i=0;i<8;i++)
            {
                var side=(i%4-1.5f)*size.z*.19f;
                var y=(i/4+.5f)*Mathf.Min(.27f,size.y*.5f);
                var a=at+rotation*P(-size.x*.49f,y,side); var b=at+rotation*P(size.x*.49f,y+.034f,side);
                Limb(mesh,new[]{a,Vector3.Lerp(a,b,.51f)+Vector3.up*.035f,b},new[]{.122f,.118f,.098f},7);
            }
        }

        private static void Table(FrontierArtMesh mesh,Vector3 at)
        {
            foreach(var x in new[]{-.69f,.69f})foreach(var z in new[]{-.29f,.29f})
                mesh.Block(bark,at+P(x,.38f,z),P(.15f,.76f,.15f),.034f,Quaternion.identity);
            for(var i=0;i<5;i++)mesh.Block(oak,at+P(0,.78f,-.36f+i*.18f),P(1.74f,.102f,.168f),.029f,Quaternion.identity);
        }

        private static void Cart(FrontierArtMesh m,Vector3 at,Quaternion rotation)
        {
            Vector3 Pos(float x,float y,float z)=>at+rotation*P(x,y,z);
            for(var i=0;i<6;i++)m.Block(oak,Pos(0,.58f,-.56f+i*.224f),P(1.7f,.10f,.204f),.036f,rotation);
            foreach(var side in new[]{-1,1})
            {
                m.Beam(oak,Pos(-.90f,.69f,side*.63f),Pos(1.68f,.58f,side*.51f),.11f,.13f);
                m.Beam(bark,Pos(-.90f,1.03f,side*.63f),Pos(.88f,1.03f,side*.63f),.16f,.13f);
                var center=Pos(-.14f,.49f,side*.77f);
                for(var i=0;i<12;i++)
                {
                    Vector3 Rim(int index)=>center+rotation*P(Mathf.Cos(index*.523599f)*.46f,Mathf.Sin(index*.523599f)*.46f,0);
                    m.Beam(i%4==0?iron:bark,Rim(i),Rim(i+1),.079f,.095f);
                    if(i%2==0)m.Beam(oak,center,Rim(i),.051f,.053f);
                }
            }
            Crate(m,Pos(-.31f,.64f,0),.52f);
        }
    }
}
