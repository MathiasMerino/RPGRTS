using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace Aethernia.Editor.Environment
{
    // One local authoring pass on the existing P2 scene. Kit pieces are visual only.
    public static class RefinementVillageAuthor
    {
        private const string Library="Assets/23_Production2/Environment/RefinementVillage";
        private static readonly Vector3[] Trail={
            new(-7.5f,0,-3.8f),new(-8.7f,0,-.4f),new(-10,0,2),
            new(-12.7f,0,6.8f),new(-15,0,8.8f)
        };
        public static void Author()
        {
            var scene=EditorSceneManager.OpenScene("Assets/01_Scenes/00_MAIN/AetherniaProduction2.unity");
            var cottage=GameObject.Find("StoneCottage_45x45m");
            var shed=GameObject.Find("E07 Medieval Village")?.transform.Find("Architecture/OpenWoodshed_3x3m")?.gameObject;
            var oldTrail=GameObject.Find("Lost cargo trail");
            var flow=Object.FindAnyObjectByType<DemoFlow>();
            if(cottage==null||shed==null||oldTrail==null||flow==null)
                throw new InvalidOperationException("No se encontraron los puntos de autoría de Production 2.0.");
            if(cottage.transform.Find("Cottage_MasonryAndJoinery")!=null)throw new InvalidOperationException("El piloto ya está instalado en la escena.");
            var before=EnvironmentPhysicsSnapshot.Capture(scene);
            foreach(var folder in new[]{"","/Meshes","/Prefabs","/Materials"})EnvironmentMaterials.Folder(Library+folder);
            Material Base(string name)=>VillageE07Materials.Load(name);
            var slate=Tone(Base("Slate"),"Pizarra húmeda",new Color(.76f,.79f,.80f),.24f);
            var slateEdge=Tone(Base("Slate"),"Pizarra gastada",new Color(.96f,.90f,.82f),.13f);
            var stone=Tone(Base("GreyStone"),"Piedra erosionada",new Color(.82f,.83f,.80f),.11f);
            var lime=Tone(Base("WarmStone"),"Piedra caliza",new Color(.90f,.86f,.76f),.10f);
            var oak=Base("AgedOak");var dark=Base("DarkOak");var iron=Base("Iron");
            var plinth=Save("Cottage_MasonryAndJoinery",mesh=>Cottage(mesh,stone,lime,oak,dark,iron));
            var roof=Save("Cottage_SlateWeathering",mesh=>CottageRoof(mesh,slate,slateEdge,oak,dark));
            var wood=Save("Shed_JoineryAndLogs",mesh=>Shed(mesh,oak,dark,lime,iron));
            var cottageDetails=Place(plinth,cottage.transform);
            var roofDetails=Place(roof,cottage.transform);
            var shedDetails=Place(wood,shed.transform);
            ExtendCutaway(cottage,flow,cottageDetails,roofDetails);
            ExtendCutaway(shed,flow,shedDetails);
            var trail=SaveTrail(Base("Earth"),Tone(Base("Earth"),"Tierra con limo",new Color(.82f,.81f,.74f),.12f),stone,lime);
            var dress=Place(trail,oldTrail.transform.parent);
            dress.transform.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
            foreach(var renderer in oldTrail.GetComponentsInChildren<Renderer>())
            {
                renderer.enabled=false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            }
            if(EnvironmentPhysicsSnapshot.Capture(scene)!=before)
                throw new InvalidOperationException("La autoría artística alteró la geometría física.");
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("No se pudo guardar el piloto.");
            AssetDatabase.SaveAssets();
            Debug.Log("REFINEMENT_VILLAGE: cottage relief, slate, joinery, woodpile and continuous trail. Physics snapshot unchanged.");
        }

        public static void DressTrailEdges()
        {
            var scene=EditorSceneManager.OpenScene("Assets/01_Scenes/00_MAIN/AetherniaProduction2.unity");
            var village=GameObject.Find("E07 Medieval Village");
            var grove=village?.transform.Find("Temperate woodland and ground cover");
            var trail=GameObject.Find("CargoTrail_WornRoad");
            var flow=Object.FindAnyObjectByType<DemoFlow>();
            if(grove==null||trail==null||flow==null)
                throw new InvalidOperationException("No está instalada la zona piloto.");
            if(trail.transform.Find("Trail_EdgeUnderstory")!=null)
                throw new InvalidOperationException("El sotobosque del piloto ya existe.");
            var before=EnvironmentPhysicsSnapshot.Capture(scene);
            var light=VillageE07Materials.Load("LeafLight");
            var dark=VillageE07Materials.Load("LeafDark");
            var oak=VillageE07Materials.Load("DarkOak");
            var grey=VillageE07Materials.Load("GreyStone");
            var roots=Save("Woodland_ButtressAndTwigs",m=>SculptRoots(m,oak,dark,light));
            foreach(Transform tree in grove)
            {
                var at=tree.position;
                if(tree.GetComponent<RoofCutaway>()==null||at.x < -20||at.x > -17||at.z < .4f||at.z > 7)continue;
                var detail=Place(roots,tree);
                ExtendCutaway(tree.gameObject,flow,detail);
            }
            var plants=Save("Trail_EdgeUnderstory",m=>SculptUnderstory(m,oak,dark,light,grey));
            Place(plants,trail.transform);
            if(EnvironmentPhysicsSnapshot.Capture(scene)!=before)
                throw new InvalidOperationException("El sotobosque cambió un collider.");
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("No se guardó el sotobosque.");
            AssetDatabase.SaveAssets();
            Debug.Log("REFINEMENT_VEGETATION: root flares, branches and trail understory; physics unchanged.");
        }

        private static void SculptRoots(FrontierArtMesh mesh,Material bark,Material shade,Material highlight)
        {
            var random=new System.Random(1249);
            for(var i=0;i<7;i++)
            {
                var angle=i*2.39996f;
                var direction=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                var end=direction*Random(random,.39f,.72f)+Vector3.up*.025f;
                var mid=direction*.28f+Vector3.up*Random(random,.07f,.15f);
                mesh.Beam(bark,Vector3.up*Random(random,.27f,.49f),mid,.13f,.21f);
                mesh.Beam(bark,mid,end,.057f,.11f);
                if(i%2==0) continue;
                var join=Vector3.up*Random(random,1.8f,2.55f);
                var fork=join+direction*Random(random,.51f,.75f)+Vector3.up*.46f;
                mesh.Beam(bark,join,fork,.07f,.085f);
                for(var branch=0;branch<2;branch++)
                {
                    var bend=Quaternion.Euler(0,branch==0?-35:48,0)*direction;
                    var tip=fork+bend*.46f+Vector3.up*Random(random,.16f,.42f);
                    mesh.Beam(bark,fork,tip,.033f,.044f);
                    for(var k=0;k<8;k++)
                    {
                        var a=Vector3.Lerp(fork,tip,Random(random,.35f,1));
                        var spread=Quaternion.Euler(0,Random(random,-100,100),0)*bend;
                        mesh.Leaf(k%3==0?highlight:shade,a,a+spread*Random(random,.16f,.25f)+Vector3.up*.09f,.075f,.024f);
                    }
                }
            }
        }

        private static void SculptUnderstory(FrontierArtMesh mesh,Material bark,Material shade,Material highlight,Material rock)
        {
            var random=new System.Random(6124);
            for(var segment=0;segment<Trail.Length-1;segment++)
            {
                var forward=(Trail[segment+1]-Trail[segment]).normalized;
                var side=new Vector3(forward.z,0,-forward.x);
                for(var spot=0;spot<3;spot++)
                {
                    var centre=Vector3.Lerp(Trail[segment],Trail[segment+1],Random(random,.14f,.86f));
                    centre+=side*(spot%2==0?1:-1)*Random(random,1.30f,1.65f);
                    if(Physics.CheckSphere(centre+Vector3.up*.18f,.16f,~0,QueryTriggerInteraction.Ignore))continue;
                    var stemHeight=Random(random,.11f,.25f);
                    for(var blade=0;blade<12;blade++)
                    {
                        var a=blade*2.39996f+Random(random,-.1f,.1f);
                        var direction=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                        var baseAt=centre+direction*Random(random,.02f,.12f)+Vector3.up*.025f;
                        var tip=baseAt+direction*Random(random,.12f,.31f)+Vector3.up*stemHeight*Random(random,.4f,1.2f);
                        mesh.Leaf(blade%3==0?highlight:shade,baseAt,tip,Random(random,.023f,.046f),.032f);
                    }
                    if(spot==1)mesh.Block(rock,centre+Vector3.up*.035f,new Vector3(.19f,.12f,.27f),.06f,Quaternion.Euler(8,Random(random,0,360),12));
                    if(spot==2)mesh.Beam(bark,centre+Vector3.up*.025f,centre+forward*.26f+side*.09f+Vector3.up*.04f,.034f,.039f);
                }
            }
        }

        private static Material Tone(Material source,string name,Color tint,float smoothness)
        {
            var path=Library+"/Materials/"+name+".mat";
            var existing=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(existing!=null)return existing;
            var material=new Material(source){name=name};
            material.SetColor("_BaseColor",source.GetColor("_BaseColor")*tint);
            material.SetFloat("_Smoothness",smoothness);
            AssetDatabase.CreateAsset(material,path);
            return material;
        }

        private static GameObject Save(string name,Action<FrontierArtMesh> build)
        {
            var existing=AssetDatabase.LoadAssetAtPath<GameObject>(Library+"/Prefabs/"+name+".prefab");
            if(existing!=null)return existing;
            var root=new GameObject(name);
            try
            {
                var mesh=new FrontierArtMesh();build(mesh);
                mesh.Save(root.transform,name,Library+"/Meshes/"+name+".asset");
                return PrefabUtility.SaveAsPrefabAsset(root,Library+"/Prefabs/"+name+".prefab");
            }
            finally{Object.DestroyImmediate(root);}
        }

        private static GameObject Place(GameObject prefab,Transform parent)
        {
            var instance=(GameObject)PrefabUtility.InstantiatePrefab(prefab,parent);
            instance.transform.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
            return instance;
        }

        private static void ExtendCutaway(GameObject building,DemoFlow flow,params GameObject[] additions)
        {
            var cut=building.GetComponent<RoofCutaway>();
            if(cut==null)cut=building.AddComponent<RoofCutaway>();
            using var data=new SerializedObject(cut);
            var list=data.FindProperty("roof");var renderers=new List<Renderer>();
            for(var i=0;i<list.arraySize;i++)
                if(list.GetArrayElementAtIndex(i).objectReferenceValue is Renderer renderer)renderers.Add(renderer);
            foreach(var go in additions)renderers.AddRange(go.GetComponentsInChildren<Renderer>());
            cut.Configure(flow.CameraRig.GetComponent<Camera>(),flow.Director.Hero.transform,renderers.ToArray());
            PrefabUtility.RecordPrefabInstancePropertyModifications(cut);
            EditorUtility.SetDirty(cut);
        }

        private static float Random(System.Random r,float a,float b)=>Mathf.Lerp(a,b,(float)r.NextDouble());
        private static void Cottage(FrontierArtMesh m,Material stone,Material lime,Material oak,Material dark,Material iron)
        {
            var r=new System.Random(162);
            for(var side=0;side<4;side++)
            {
                var rot=Quaternion.Euler(0,side*90,0);
                for(var course=0;course<4;course++)
                {
                    var y=.103f+course*.20f;
                    for(var x=-2.22f;x<2.18f;)
                    {
                        var w=Mathf.Min(Random(r,.28f,.57f),2.22f-x);
                        var middle=x+w*.5f;
                        if(w>.09f&&(side!=0||Mathf.Abs(middle)>.82f+w*.5f))
                            m.Block(r.Next(4)==0?lime:stone,rot*new Vector3(middle,y+Random(r,-.014f,.014f),-2.29f),
                                new Vector3(w-.022f,Random(r,.16f,.195f),Random(r,.10f,.17f)),.035f,rot*Quaternion.Euler(0,Random(r,-4,4),Random(r,-4,4)));
                        x+=w;
                    }
                }
                // Pegged rafters and end grain, inside the existing roof projection.
                if(side%2==1)
                    for(var x=-2.14f;x<2.2f;x+=.43f)
                    {
                        m.Beam(oak,rot*new Vector3(x,2.68f,-2.22f),rot*new Vector3(x,2.55f,-2.61f),.10f,.10f);
                        m.Block(dark,rot*new Vector3(x,2.57f,-2.606f),new Vector3(.067f,.08f,.032f),.012f,rot);
                    }
            }
            // Framed front shutters, wrought straps and stone threshold.
            foreach(var x in new[]{-1.44f,1.44f})
            {
                m.Block(lime,new Vector3(x,1.02f,-2.43f),new Vector3(1.18f,.16f,.36f),.048f,Quaternion.identity);
                foreach(var side in new[]{-1f,1f})
                {
                    var edge=x+side*.72f;
                    m.Beam(oak,new Vector3(edge,1.08f,-2.34f),new Vector3(edge,2.32f,-2.38f),.20f,.10f);
                    m.Block(iron,new Vector3(edge,1.39f,-2.45f),new Vector3(.16f,.044f,.035f),.01f,Quaternion.identity);
                    m.Block(iron,new Vector3(edge,2.06f,-2.45f),new Vector3(.16f,.044f,.035f),.01f,Quaternion.identity);
                }
            }
            m.Block(lime,new Vector3(0,.05f,-2.47f),new Vector3(1.41f,.10f,.30f),.07f,Quaternion.identity);
            foreach(var x in new[]{-.72f,.72f})
                m.Beam(dark,new Vector3(x,.15f,-2.45f),new Vector3(x,2.32f,-2.45f),.115f,.16f);
            m.Beam(oak,new Vector3(-.88f,2.31f,-2.46f),new Vector3(.88f,2.31f,-2.46f),.18f,.17f);
        }

        private static void CottageRoof(FrontierArtMesh m,Material slate,Material light,Material oak,Material dark)
        {
            const float half=2.55f;
            const float rise=1.65f;
            const float floor=2.73f;
            var random=new System.Random(821);
            foreach(var side in new[]{-1f,1f})
            {
                var cross=new Vector3(side*half,-rise,0);
                var across=cross.normalized;
                var norm=Vector3.Cross(Vector3.forward,across)*side;
                var rows=9;
                for(var row=0;row<rows;row++)
                {
                    var centerX=(row+.5f)/rows;
                    for(var z=-half+(row%2)*.19f;z<half-.04f;)
                    {
                        var w=Mathf.Min(Random(random,.25f,.46f),half-z);
                        if(w<.09f)break;
                        var thick=Random(random,.037f,.071f);
                        var center=new Vector3(0,floor,0)+new Vector3(side*half*centerX,rise*(1-centerX),z+w*.5f)+norm*thick;
                        var twist=Quaternion.FromToRotation(Vector3.up,norm);
                        m.Block(random.Next(5)==0?light:slate,center,new Vector3(cross.magnitude/rows*1.12f,thick,w-.02f),
                            Random(random,.022f,.047f),twist*Quaternion.Euler(0,Random(random,-4,4),0));
                        z+=w;
                    }
                }
                m.Beam(dark,new Vector3(side*half,2.62f,-half-.08f),new Vector3(side*half,2.62f,half+.08f),.14f,.20f);
                foreach(var z in new[]{-half-.04f,half+.04f})
                    m.Beam(oak,new Vector3(side*half,2.72f,z),new Vector3(0,4.41f,z),.103f,.13f);
            }
        }

        private static void Shed(FrontierArtMesh m,Material oak,Material dark,Material lime,Material iron)
        {
            var r=new System.Random(96);
            foreach(var z in new[]{-1.3f,1.3f})
                foreach(var x in new[]{-1.3f,1.3f})
                {
                    m.Block(lime,new Vector3(x,.115f,z),new Vector3(.27f,.23f,.28f),.034f,Quaternion.identity);
                    m.Beam(oak,new Vector3(x,1.86f,z),new Vector3(x*.68f,2.33f,z),.12f,.12f);
                    m.Block(iron,new Vector3(x,2.05f,z-.085f),new Vector3(.13f,.042f,.04f),.013f,Quaternion.identity);
                }
            for(var row=0;row<4;row++)
                for(var x=-1.07f+row*.10f;x<1.03f-row*.12f;x+=.23f)
                {
                    var z=.87f+Random(r,-.09f,.08f);
                    m.Beam(dark,new Vector3(x,.16f+row*.18f,z-.35f),new Vector3(x,.16f+row*.18f,z+.30f),
                        Random(r,.13f,.21f),Random(r,.15f,.21f));
                    m.Block(oak,new Vector3(x,.16f+row*.18f,z-.36f),new Vector3(.15f,.14f,.025f),.032f,Quaternion.identity);
                }
        }

        private static GameObject SaveTrail(Material earth,Material silt,Material stone,Material lime)
        {
            const string name="CargoTrail_WornRoad";
            var existing=AssetDatabase.LoadAssetAtPath<GameObject>(Library+"/Prefabs/"+name+".prefab");
            if(existing!=null)return existing;
            var root=new GameObject(name);
            try
            {
                var r=new System.Random(59);
                var centres=new List<Vector3>();
                for(var k=0;k<Trail.Length-1;k++)
                {
                    var from=Trail[k];var to=Trail[k+1];var count=Mathf.CeilToInt(Vector3.Distance(from,to)*3.2f);
                    for(var i=0;i<count;i++)centres.Add(Vector3.Lerp(from,to,i/(float)count));
                }
                centres.Add(Trail[^1]);
                var vertices=new List<Vector3>();
                var uv=new List<Vector2>();
                var roads=new List<int>[] {new(),new()};
                var details=new FrontierArtMesh();
                for(var i=0;i<centres.Count;i++)
                {
                    var p=centres[i];
                    var tangent=(centres[Mathf.Min(i+1,centres.Count-1)]-centres[Mathf.Max(0,i-1)]).normalized;
                    var side=new Vector3(tangent.z,0,-tangent.x);
                    var taper=Mathf.Clamp01(Mathf.Min(i,centres.Count-1-i)/4f);
                    var left=Random(r,.94f,1.32f)*(.09f+.91f*taper);
                    var right=Random(r,.92f,1.31f)*(.09f+.91f*taper);
                    var strip=new[]{p-side*left,p-side*left*.70f,p+side*right*.70f,p+side*right};
                    foreach(var v in strip){vertices.Add(v+Vector3.up*.017f);uv.Add(new Vector2(v.x,v.z)*.52f);}
                    if(i>0)
                        for(var j=0;j<3;j++)
                        {
                            var a=(i-1)*4+j;var b=i*4+j;
                            roads[j==1?0:1].AddRange(new[]{a,b,a+1,a+1,b,b+1});
                        }
                    if(i%2==0&&taper>.5f)
                    {
                        var q=p+side*(i%4==0?-left*.94f:right*.94f)+Vector3.up*.029f;
                        details.Block(i%6==0?lime:stone,q,new Vector3(Random(r,.08f,.21f),Random(r,.04f,.09f),Random(r,.10f,.28f)),.035f,Quaternion.Euler(0,Random(r,0,360),0));
                    }
                }
                var mesh=new Mesh{name=name};mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.subMeshCount=2;
                for(var i=0;i<2;i++)mesh.SetTriangles(roads[i],i);
                mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
                AssetDatabase.CreateAsset(mesh,Library+"/Meshes/"+name+".asset");
                root.AddComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=root.AddComponent<MeshRenderer>();renderer.sharedMaterials=new[]{earth,silt};renderer.shadowCastingMode=ShadowCastingMode.Off;
                var pebbles=new GameObject("Fragmentos del borde");pebbles.transform.SetParent(root.transform,false);
                details.Save(pebbles.transform,name+"_Pebbles",Library+"/Meshes/"+name+"_Pebbles.asset",false);
                return PrefabUtility.SaveAsPrefabAsset(root,Library+"/Prefabs/"+name+".prefab");
            }
            finally{Object.DestroyImmediate(root);}
        }
    }
}



