from pathlib import Path
p=Path('Tools/WorldV10/AuthorRegions.cs');s=p.read_text(encoding='utf-8')
s=s.replace('g.transform.localScale=Vector3.one*scale;return g;','''g.transform.localScale=Vector3.one*scale;
        if(id=="DeadTree_5m"){var c=g.AddComponent<CapsuleCollider>();c.radius=.3f;c.height=2.4f;c.center=new Vector3(0,1.2f,0);}
        else if(id=="Statue"||id=="Altar"||id=="Sarcophagus"||id=="Pillar_3m")
        {var c=g.AddComponent<BoxCollider>();var renderers=g.GetComponentsInChildren<Renderer>();var b=renderers[0].bounds;foreach(var r in renderers)b.Encapsulate(r.bounds);c.center=g.transform.InverseTransformPoint(b.center);c.size=new Vector3(Mathf.Min(1.2f,b.size.x/scale),b.size.y/scale,Mathf.Min(1.6f,b.size.z/scale));var obstacle=g.AddComponent<NavMeshObstacle>();obstacle.shape=NavMeshObstacleShape.Box;obstacle.center=c.center;obstacle.size=c.size;obstacle.carving=true;}
        return g;''')
# NavMeshObstacle does not affect author-time nav bake; colliders do.
s=s.replace('g.AddComponent<MeshRenderer>().sharedMaterial=earth','g.AddComponent<MeshRenderer>().sharedMaterial=current.name.Contains("Bosque")?earth:stone')
s=s.replace('current=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(current);','current=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);current.name=WorldV10.SceneNames[i];SceneManager.SetActiveScene(current);')
s=s.replace('static void Forest()\\n    {','''static void PathRibbon()
    {
        var mesh=new Mesh{name="Sendero serpenteante"};var v=new Vector3[22];var uv=new Vector2[22];var triangles=new int[60];
        for(int i=0;i<11;i++){float z=52+i*2.6f,x=Mathf.Sin(i*.55f)*.6f;v[i*2]=new Vector3(x-1.35f,.006f,z);v[i*2+1]=new Vector3(x+1.35f,.006f,z);uv[i*2]=new Vector2(0,i*.6f);uv[i*2+1]=new Vector2(1,i*.6f);if(i<10){int a=i*2,b=i*6;triangles[b]=a;triangles[b+1]=a+2;triangles[b+2]=a+1;triangles[b+3]=a+1;triangles[b+4]=a+2;triangles[b+5]=a+3;}}
        mesh.vertices=v;mesh.uv=uv;mesh.triangles=triangles;mesh.RecalculateNormals();AssetDatabase.CreateAsset(mesh,Root+"/Meshes/Sendero.asset");var g=Node("Sendero de tierra",parent);g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=Load<Material>("Assets/06_Environment/VillageE07/Materials/Earth.mat");
    }
    static void Forest()
    {''')
s=s.replace('Ground(new Vector3(0,0,65),28,28,true);','Ground(new Vector3(0,0,65),28,28,true);PathRibbon();')
# Phase-three-only sealed chamber, outside the original central combat aisle.
s=s.replace('var door=Piece("Wall_4m"', '''var chamber=Piece("Wall_4m",new Vector3(88,0,6.7f),90,.6f);
        var cc=chamber.AddComponent<BoxCollider>();cc.center=new Vector3(0,1.2f,0);cc.size=new Vector3(4,2.4f,.5f);
        var cn=chamber.AddComponent<NavMeshObstacle>();cn.shape=NavMeshObstacleShape.Box;cn.center=cc.center;cn.size=cc.size;cn.carving=true;
        var south=Piece("Wall_4m",new Vector3(90,0,2.5f),0,.8f);var sc=south.AddComponent<BoxCollider>();sc.center=new Vector3(0,1.2f,0);sc.size=new Vector3(4,2.4f,.5f);var sn=south.AddComponent<NavMeshObstacle>();sn.shape=NavMeshObstacleShape.Box;sn.center=sc.center;sn.size=sc.size;sn.carving=true;
        var door=Piece("Wall_4m"''')
p.write_text(s,encoding='utf-8')
# Preserve fog mode and reject paused/modal world interactions through public entry points as well.
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/WorldV10/WorldV10.cs');s=p.read_text(encoding='utf-8')
s=s.replace('bool oldFog;','FogMode oldFogMode;bool oldFog;').replace('oldFog=RenderSettings.fog;','oldFogMode=RenderSettings.fogMode;oldFog=RenderSettings.fog;')
s=s.replace('if(!Ready||Flow.Director.IsBusy)return false;', 'if(!Ready||Flow.Director.IsBusy||Flow.Session.Paused||Flow.Session.WorldUiOpen||!Flow.IsPlaying)return false;')
s=s.replace('RenderSettings.fog=oldFog;RenderSettings.fogColor=oldFogColor;RenderSettings.fogDensity=oldDensity;RenderSettings.ambientLight=oldAmbient;', 'RenderSettings.fog=oldFog;RenderSettings.fogMode=oldFogMode;RenderSettings.fogColor=oldFogColor;RenderSettings.fogDensity=oldDensity;RenderSettings.ambientLight=oldAmbient;')
p.write_text(s,encoding='utf-8')
