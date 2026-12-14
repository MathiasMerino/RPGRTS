using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Environment
{
    public static partial class VillaTripoAuthor
    {
        private static Material ValleyMaterial(string name) => AssetDatabase.LoadAssetAtPath<Material>($"{Library}/Materials/{name}.mat");
        private static Mesh ValleyMesh(string name) => AssetDatabase.LoadAssetAtPath<Mesh>($"{Library}/Meshes/{name}.asset");
        private static float Y(Terrain terrain,float x,float z) => terrain.SampleHeight(new Vector3(x,0,z))+terrain.transform.position.y;

        private static void PlaceReference(Transform world, GameObject reference, Terrain terrain)
        {
            var model = (GameObject)PrefabUtility.InstantiatePrefab(reference, world);
            model.name="Referencia Tripo completa · desactivada";
            model.transform.localScale=Vector3.one*Metres;
            model.SetActive(false);
            // Selected houses are detached by mesh identity. Their original placement remains visible in the reference prefab.
            var parts=model.GetComponentsInChildren<MeshFilter>(true).ToDictionary(Part);
            var examples=Group(world,"Casas Tripo · lotes de muestra");
            Place("Capilla del cruce",new Vector2(3.7f,16.0f),36,new[]{19,31,71,149});
            Place("Casa junto a los cultivos",new Vector2(23.5f,-14),-32,new[]{2});
            void Place(string name,Vector2 position,float yaw,int[] ids)
            {
                var lot=Group(examples,name,new Vector3(position.x,Y(terrain,position.x,position.y),position.y));
                lot.rotation=Quaternion.Euler(0,yaw,0);
                Bounds shape=default;
                for(var i=0;i<ids.Length;i++)
                {
                    var original=parts[ids[i]];
                    var mesh=original.sharedMesh;
                    var b=new Bounds(original.transform.TransformPoint(mesh.bounds.center),Vector3.Scale(mesh.bounds.size,original.transform.lossyScale));
                    if(i==0)shape=b;else shape.Encapsulate(b);
                }
                var pivot=new Vector3(shape.center.x,shape.min.y,shape.center.z);
                foreach(var id in ids)
                {
                    var source=parts[id];
                    var piece=Group(lot,$"Parte Tripo {id}",source.transform.position-pivot);
                    piece.localRotation=source.transform.rotation;
                    piece.localScale=source.transform.lossyScale;
                    piece.gameObject.AddComponent<MeshFilter>().sharedMesh=source.sharedMesh;
                    var renderer=piece.gameObject.AddComponent<MeshRenderer>();
                    renderer.sharedMaterials=source.GetComponent<MeshRenderer>().sharedMaterials;
                }
                var collider=lot.gameObject.AddComponent<BoxCollider>();
                collider.center=new Vector3(0,Mathf.Min(1.9f,shape.size.y*.38f),0);
                collider.size=new Vector3(shape.size.x*.72f,collider.center.y*2,shape.size.z*.71f);
                KeepOnlyGroundOutside(collider);
                var cut=lot.gameObject.AddComponent<RoofCutaway>();
                var flow=Object.FindAnyObjectByType<DemoFlow>();
                cut.Configure(flow.CameraRig.GetComponent<Camera>(),flow.Director.Hero.transform,lot.GetComponentsInChildren<Renderer>());
                File.AppendAllText(Evidence+"/playable-dimensions.txt",$"{name}: {shape.size:F2} m, collider {collider.size:F2} m, partes {string.Join(",",ids)}\n");
            }
            File.AppendAllText(Evidence+"/playable-dimensions.txt","Referencia completa: escala 65, 44.18 m de ancho y aproximadamente 63 m de largo. Caminos de juego: principal 4.4 m, secundarios 2.14 m.\n");
        }

        private static void Furnish(Transform world,Terrain terrain)
        {
            var parent=Group(world,"Vegetación y pavimento de la villa");
            var folder=Root+"/World";
            var stone=ValleyMaterial("Weathered Paving");var lime=ValleyMaterial("Warm Stone");var grass=ValleyMaterial("Meadow");
            var sage=ValleyMaterial("Fern");var wheat=ValleyMaterial("Dry Grass");var flower=ValleyMaterial("Heather Flower");var gold=ValleyMaterial("Ochre Flower");
            var r=new System.Random(337811);
            float Next(float min,float max)=>Mathf.Lerp(min,max,(float)r.NextDouble());
            var pavers=new FrontierArtMesh();
            Patch(new Vector2(-2.6f,-.6f),5.4f,4.10f);
            Patch(new Vector2(-14.9f,-10.08f),1.85f,.83f);
            Patch(new Vector2(1.25f,-8.24f),2.93f,1.58f);
            Patch(new Vector2(-1.1f,8.72f),1.8f,.87f);
            void Patch(Vector2 center,float sx,float sz)
            {
                var row=0;
                for(var z=-sz;z<sz;z+=.31f,row++)for(var x=-sx;x<sx;x+=.42f)
                {
                    var dx=x+row%2*.19f;
                    if(dx*dx/(sx*sx)+z*z/(sz*sz)>Next(.84f,1.17f))continue;
                    var wx=center.x+dx+Next(-.038f,.038f); var wz=center.y+z+Next(-.028f,.028f);
                    pavers.Block(r.Next(0,5)==0?lime:stone,new Vector3(wx,Y(terrain,wx,wz)+.006f,wz),
                        new Vector3(Next(.29f,.47f),Next(.04f,.063f),Next(.23f,.33f)),Next(.035f,.068f),Quaternion.Euler(0,Next(-13,13),0));
                }
            }
            Save(parent,"Adoquines del sector",pavers,false);
            for(var i=0;i<10;i++)
            {
                var cover=new FrontierArtMesh();
                for(var j=0;j<620;j++)
                {
                    var x=-26+i%5*11+Next(-5.2f,5.2f);var z=-11+i/5*21+Next(-10,10);
                    var at=new Vector2(x,z);
                    if(Distance(at,MainRoad)<2.65f||Distance(at,Residence)<1.5f||Distance(at,ChapelRoad)<1.45f||Distance(at,MarketRoad)<1.5f||Distance(at,FarmRoad)<1.5f||
                        Mathf.PerlinNoise(x*.49f+29,z*.48f+45)<Next(.24f,.71f)||((at-new Vector2(-2.6f,-.6f))/5f).sqrMagnitude<1||Vector2.Distance(at,new Vector2(-15,-7))<3.05f)continue;
                    var basePoint=new Vector3(x,Y(terrain,x,z),z);
                    var h=Next(.11f,.39f);
                    var count=r.Next(4,8);
                    for(var blade=0;blade<count;blade++)
                    {
                        var a=Next(0,Mathf.PI*2);var dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                        var start=basePoint+dir*Next(.012f,.12f);
                        cover.Leaf(blade%4==0?wheat:grass,start,start+Vector3.up*h+dir*h*Next(.22f,.69f),Next(.018f,.036f),.013f);
                    }
                    if(j%13==0)
                    {
                        var tip=basePoint+Vector3.up*(h+.065f);
                        cover.Leaf(sage,basePoint,tip,.012f,.005f);
                        for(var k=0;k<5;k++)cover.Leaf(j%2==0?flower:gold,tip,tip+Quaternion.Euler(0,k*72,0)*Vector3.right*.062f,.024f,.01f);
                    }
                    if(j%20==0)cover.Block(stone,basePoint,new Vector3(Next(.13f,.34f),Next(.08f,.15f),Next(.16f,.36f)),.047f,Quaternion.Euler(0,Next(0,180),0));
                }
                Save(parent,$"Pradera agrupada {i+1:00}",cover,false);
            }
            var trees = MakeTreePrefab(folder);
            var flow=Object.FindAnyObjectByType<DemoFlow>();
            foreach(var p in new[]{new Vector2(-19.5f,-8.4f),new Vector2(-20.8f,-12.3f),new Vector2(-8.3f,-15.9f),new Vector2(-4.5f,-17.3f),new Vector2(5.9f,-17.3f),new Vector2(24.5f,-19.4f),new Vector2(26.6f,7.5f),new Vector2(22.1f,12.1f),new Vector2(-19.2f,9.0f)})
            {
                var tree=(GameObject)PrefabUtility.InstantiatePrefab(trees,parent);
                tree.transform.SetPositionAndRotation(new Vector3(p.x,Y(terrain,p.x,p.y),p.y),Quaternion.Euler(0,Next(0,359),0));
                tree.transform.localScale=Vector3.one*Next(.72f,1.02f);
                var cut=tree.AddComponent<RoofCutaway>();
                cut.Configure(flow.CameraRig.GetComponent<Camera>(),flow.Director.Hero.transform,new[]{tree.transform.Find("Copa").GetComponent<MeshRenderer>()});
            }
        }

        private static GameObject MakeTreePrefab(string folder)
        {
            var path=folder+"/Roble de ribera.prefab";
            var saved=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if(saved!=null)return saved;
            var root=new GameObject("Roble de ribera");
            try
            {
                var trunk=Group(root.transform,"Raíces y tronco");
                trunk.gameObject.AddComponent<MeshFilter>().sharedMesh=ValleyMesh("Tronco y raíces 07");
                trunk.gameObject.AddComponent<MeshRenderer>().sharedMaterials=new[]{ValleyMaterial("Cured Oak"),ValleyMaterial("Oak Bark")};
                var canopy=Group(root.transform,"Copa");
                canopy.gameObject.AddComponent<MeshFilter>().sharedMesh=ValleyMesh("Copa de roble 07");
                canopy.gameObject.AddComponent<MeshRenderer>().sharedMaterial=ValleyMaterial("Oak Foliage");
                var collision=root.AddComponent<CapsuleCollider>();collision.center=Vector3.up*.91f;collision.radius=.26f;collision.height=1.82f;
                return PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally { Object.DestroyImmediate(root); }
        }

        private static void PlaceLandmarks(Transform world,Terrain terrain)
        {
            var group=Group(world,"Anclajes RPG y RTS");
            foreach(var (name,x,z) in new[]{("Aparición",-10f,1.4f),("Plaza",-3.8f,.8f),("Mercado",1.1f,-6.4f),("Capilla",2f,12.1f),
                ("Patrulla",-43f,-4f),("Residencias",-13.7f,-10.4f),("Cultivos",18.9f,-13f),("Acceso oeste",-59f,.2f),("Acceso este",25.5f,-6.5f),
                ("Reserva de construcción",15f,12.5f)})
                Group(group,name,new Vector3(x,Y(terrain,x,z),z));
            var ruler=GameObject.CreatePrimitive(PrimitiveType.Capsule);
            ruler.name="Referencia antropométrica · 1,80 m";
            ruler.transform.SetParent(group,false);ruler.transform.localPosition=new Vector3(-14.3f,.9f,-10.6f);
            ruler.transform.localScale=new Vector3(.57f,.9f,.57f);
            Object.DestroyImmediate(ruler.GetComponent<Collider>());ruler.SetActive(false);
            var fields=new FrontierArtMesh();
            var earth=ValleyMaterial("Cured Oak");var crop=ValleyMaterial("Dry Grass");
            for(var row=0;row<6;row++) for(var i=0;i<22;i++)
            {
                var x=17.8f+row*.60f;var z=-14.2f+i*.14f;var p=new Vector3(x,Y(terrain,x,z),z);
                if(i%3==0)fields.Block(earth,p,new Vector3(.29f,.042f,.37f),.06f,Quaternion.identity);
                var h=.25f+Mathf.PerlinNoise(x*4,z*4)*.28f;
                fields.Leaf(crop,p,p+Vector3.up*h+Vector3.right*.12f,.043f,.008f);
                fields.Leaf(crop,p,p+Vector3.up*(h*.85f)-Vector3.forward*.10f,.039f,.008f);
            }
            Save(group,"Hileras de cultivo",fields,false);
        }

        private static void Save(Transform parent,string name,FrontierArtMesh mesh,bool shadows)
        {
            var child=Group(parent,name);
            mesh.Save(child,name,AssetDatabase.GenerateUniqueAssetPath(Root+"/World/"+name+".asset"),shadows);
        }
    }
}
