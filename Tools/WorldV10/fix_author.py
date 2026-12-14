from pathlib import Path
p=Path('Tools/WorldV10/AuthorRegions.cs');s=p.read_text(encoding='utf-8')
assert 'static void PathRibbon()' not in s
needle='static void Forest()'
fn='''static void PathRibbon()
    {
        var mesh=new Mesh{name="Sendero serpenteante"};var v=new Vector3[22];var uv=new Vector2[22];var triangles=new int[60];
        for(int i=0;i<11;i++){float z=52+i*2.6f,x=Mathf.Sin(i*.55f)*.6f;v[i*2]=new Vector3(x-1.35f,.006f,z);v[i*2+1]=new Vector3(x+1.35f,.006f,z);uv[i*2]=new Vector2(0,i*.6f);uv[i*2+1]=new Vector2(1,i*.6f);if(i<10){int a=i*2,b=i*6;triangles[b]=a;triangles[b+1]=a+2;triangles[b+2]=a+1;triangles[b+3]=a+1;triangles[b+4]=a+2;triangles[b+5]=a+3;}}
        mesh.vertices=v;mesh.uv=uv;mesh.triangles=triangles;mesh.RecalculateNormals();AssetDatabase.CreateAsset(mesh,Root+"/Meshes/Sendero.asset");var g=Node("Sendero de tierra",parent);g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=Load<Material>("Assets/06_Environment/VillageE07/Materials/Earth.mat");
    }
    '''
s=s.replace(needle,fn+needle);p.write_text(s,encoding='utf-8')
