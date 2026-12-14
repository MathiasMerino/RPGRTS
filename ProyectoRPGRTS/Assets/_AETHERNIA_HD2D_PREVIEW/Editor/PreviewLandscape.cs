using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Random = System.Random;

namespace Aethernia.Hd2d.Editor
{
    public static partial class PreviewAuthor
    {
        const float Floor = 36;
        static float PathX(float z) => 1.15f + 1.65f * Mathf.Sin((z - .8f) * .245f);
        static float Bend(float x, float z) => Mathf.Min(Mathf.Abs(x-PathX(z)), z<.9f ? 30f : Mathf.Abs(z-1.43f-.22f*x)+ Mathf.Max(0,x-PathX(z))*.68f + Mathf.Max(0,-6.25f-x));
        static float Range(Random rng, float a, float b) => Mathf.Lerp(a,b,(float)rng.NextDouble());
        static Vector3 At(float x,float y,float z) => new(x,y,z);

        static Material Lit(string name, Color color, float smoothness = 0)
        {
            var m = NewMaterial(name,"Universal Render Pipeline/Lit");
            m.SetColor("_BaseColor",color);
            m.SetFloat("_Smoothness",smoothness);
            return m;
        }
        static void Dress(Transform root)
        {
            var rng = new Random(17803);
            var ground = Lit("Tierra y pradera",Color.white);
            const int size = 1024;
            var shades = new Color32[size*size];
            var meadow = Color32From(72,86,39);
            var grassHigh = Color32From(120,122,60);
            var dry = Color32From(153,112,69);
            var darkSoil = Color32From(103,74,48);
            for (var row=0;row<size;row++) for(var col=0;col<size;col++)
            {
                var x = Floor * (col+.5f)/size-Floor/2;
                var z = Floor * (row+.5f)/size-Floor/2;
                var n = Mathf.PerlinNoise(x*.95f+30,z*.97f+30);
                var fine = Mathf.PerlinNoise(x*11+80,z*11+80);
                var grain = Mathf.Clamp01(n*.53f + fine*.32f + (float)rng.NextDouble()*.15f);
                var grass = Color32.Lerp(meadow,grassHigh,grain);
                var soil = Color32.Lerp(darkSoil,dry,grain);
                var w = 1 - Mathf.SmoothStep(0,1,Mathf.InverseLerp(.62f,1.35f,Bend(x,z)+(n-.52f)*.72f));
                shades[row*size+col] = Color32.Lerp(grass,soil,w);
            }
            var tex = new Texture2D(size,size,TextureFormat.RGBA32,true) { name="Pradera y camino",filterMode=FilterMode.Trilinear,anisoLevel=4,wrapMode=TextureWrapMode.Clamp };
            tex.SetPixels32(shades);
            tex.Apply(true);
            AssetDatabase.CreateAsset(tex,Art+"Ground texture.asset");
            ground.SetTexture("_BaseMap",tex);
            var baseMesh = new Mesh { name="Suelo 3D",vertices=new[]{At(-18,0,-18),At(-18,0,18),At(18,0,18),At(18,0,-18)}, uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right},triangles=new[]{0,1,2,0,2,3} };
            baseMesh.RecalculateNormals();
            new GameObject("Suelo").transform.SetParent(root,false);
            var floor = root.Find("Suelo").gameObject;
            AssetDatabase.CreateAsset(baseMesh,Art+"Ground mesh.asset");
            floor.AddComponent<MeshFilter>().sharedMesh=baseMesh;
            floor.AddComponent<MeshRenderer>().sharedMaterial=ground;
            var collider=floor.AddComponent<BoxCollider>();
            collider.center=Vector3.down*.125f;
            collider.size=new Vector3(Floor,.25f,Floor);
            for(var i=0;i<4;i++)
            {
                var edge = new GameObject("Límite del claro").AddComponent<BoxCollider>();
                edge.transform.SetParent(root,false);
                edge.transform.position = Quaternion.Euler(0,i*90,0)*new Vector3(0,.95f,7.55f);
                edge.size = i%2==0 ? new Vector3(15.3f,1.9f,.1f) : new Vector3(.1f,1.9f,15.3f);
            }

            var stones = new[]{new Draft(),new Draft(),new Draft(),new Draft()};
            var stoneColors = new[]{Color32From(115,109,89),Color32From(132,118,96),Color32From(151,133,104),Color32From(99,94,82)};
            for(var row=0;row<75;row++)
            {
                var z=-9 + .245f*row;
                var use = Mathf.Clamp01(Mathf.InverseLerp(-5,-1,z)+.13f);
                for (var col=-4;col<=4;col++)
                {
                    if(rng.NextDouble()>.98*use-.063*Mathf.Abs(col))continue;
                    Stone(stones,rng,At(PathX(z)+col*.243f+(row%2)*.095f+Range(rng,-.025f,.025f),-.008f,z+Range(rng,-.055f,.055f)),Range(rng,.10f,.135f),Range(rng,.083f,.121f),Range(rng,.025f,.059f));
                }
            }
            for(var row=0;row<14;row++) for (var col=0;col<23;col++)
                if(rng.NextDouble()<.76)
                {
                    var x = -5.1f+.245f*col;
                    var z = 1.43f+.22f*x+(row-6)*.171f;
                    if (Bend(x,z)<.95f && Mathf.Abs(x-PathX(z))>1.04f)
                        Stone(stones,rng,At(x+Range(rng,-.045f,.045f),-.008f,z+Range(rng,-.046f,.046f)),Range(rng,.10f,.145f),Range(rng,.083f,.11f),.036f);
                }
            for (var i=0;i<77;i++)
            {
                var x=Range(rng,-12,12);var z=Range(rng,-11,12);
                if(Bend(x,z)<1.05f)continue;
                var b = Range(rng,.07f,.42f);
                Stone(stones,rng,At(x,-.01f,z),b,b*Range(rng,.62f,1.25f),b*Range(rng,.36f,.76f));
            }
            for(var i=0;i<stones.Length;i++) stones[i].Finish(root,"Piedra "+i,Lit("Piedra "+i,stoneColors[i],.12f),true);

            var foliage = new[]{new Draft(),new Draft(),new Draft(),new Draft(),new Draft()};
            var colors = new[]{Color32From(69,93,44),Color32From(107,123,55),Color32From(141,139,69),Color32From(222,167,92),Color32From(160,99,127)};
            for (var i=0;i<2250;i++)
            {
                var x=Range(rng,-13,13);var z=Range(rng,-12,12);
                if(Mathf.Abs(x+3)<2.28f && Mathf.Abs(z-3.25f)<2.27f || Bend(x,z)<Range(rng,.85f,1.55f))continue;
                var f = Mathf.PerlinNoise(x*.84f+20,z*.84f+20);
                if(f < .42f && rng.NextDouble()>.22)continue;
                for(var j=0;j<5;j++)
                {
                    var px=x+Range(rng,-.15f,.15f);var pz=z+Range(rng,-.15f,.15f);
                    var angle=Range(rng,0,6.283f);
                    var side = new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                    var stem = At(px,0,pz);
                    var tip = stem + side*Range(rng,.04f,.15f) + Vector3.up*Range(rng,.09f,.27f);
                    var width=Range(rng,.016f,.031f);
                    var grass = foliage[rng.Next(3)];
                    grass.Triangle(stem+side*width,tip,stem-side*width,true);
                    if(j==4 && f>.62f && rng.NextDouble()<.43)
                    {
                        var flowers=foliage[3+rng.Next(2)];
                        var petal = Range(rng,.026f,.063f);
                        var other=Vector3.Cross(side,Vector3.up);
                        flowers.Triangle(tip+side*petal,tip+other*petal,tip-side*petal,true);
                        flowers.Triangle(tip-side*petal,tip-other*petal,tip+side*petal,true);
                        flowers.Triangle(tip-side*petal,tip+Vector3.up*petal,tip+side*petal,true);
                    }
                }
            }
            foreach (var a in new[]{At(-4.8f,0,.4f),At(3.3f,0,-2.9f),At(5.5f,0,-1.1f),At(-2.25f,0,-4.2f),At(-5.1f,0,5.4f),At(4.85f,0,3.25f),At(-5.75f,0,2),At(5f,0,6.4f)})
            for(var j=0;j<92;j++)
            {
                var angle=Range(rng,0,6.283f);
                var spread=Range(rng,0,.69f);
                var b=a+At(Mathf.Cos(angle)*spread, Range(rng,.14f,.49f)* (1-spread*.50f),Mathf.Sin(angle)*spread);
                var d=At(Mathf.Sin(angle),0,-Mathf.Cos(angle));
                var leaf=Range(rng,.10f,.23f);
                var ext=At(Mathf.Cos(angle)*leaf,leaf*.67f,Mathf.Sin(angle)*leaf);
                var f=foliage[rng.Next(3)];
                f.Triangle(b-d*leaf*.50f,b+ext,b+d*leaf*.50f,true);
                f.Triangle(b-d*leaf*.50f,b+d*leaf*.50f,b-ext,true);
            }
            for(var i=0;i<foliage.Length;i++) foliage[i].Finish(root,i<3?"Vegetación "+i:"Flores "+i,Lit("Vegetación y flores "+i,colors[i]),false);
        }

        static void Stone(Draft[] drafts, Random rng, Vector3 point,float x,float z,float h)
        {
            var ring=new Vector3[6];
            var top=new Vector3[6];
            var yaw=Range(rng,-.36f,.36f);
            for(var k=0;k<6;k++)
            {
                var q=(k+.25f)*Mathf.PI/3+yaw;
                var r=Range(rng,.87f,1.12f);
                var v=At(Mathf.Cos(q)*x*r,0,Mathf.Sin(q)*z*r);
                ring[k]=point+v;
                top[k]=point+v*.78f+Vector3.up*h*Range(rng,.84f,1.12f);
            }
            var mesh=drafts[rng.Next(drafts.Length)];
            for(var k=0;k<6;k++)
            {
                var m=(k+1)%6;
                mesh.Triangle(point+Vector3.up*h,top[m],top[k]);
                mesh.Triangle(ring[k],top[k],top[m]);
                mesh.Triangle(ring[k],top[m],ring[m]);
            }
        }
        sealed class Draft
        {
            readonly List<Vector3> vertices=new();
            readonly List<int> triangles=new();
            public void Triangle(Vector3 a,Vector3 b,Vector3 c,bool twoSided=false)
            {
                var start=vertices.Count;
                vertices.Add(a);vertices.Add(b);vertices.Add(c);
                triangles.Add(start);triangles.Add(start+1);triangles.Add(start+2);
                if(twoSided)
                {
                    vertices.Add(c);vertices.Add(b);vertices.Add(a);
                    triangles.Add(start+3);triangles.Add(start+4);triangles.Add(start+5);
                }
            }
            public void Finish(Transform parent,string name, Material material,bool castShadows)
            {
                var baked=new Mesh { name=name, indexFormat=vertices.Count>65535?UnityEngine.Rendering.IndexFormat.UInt32:UnityEngine.Rendering.IndexFormat.UInt16 };
                baked.SetVertices(vertices);baked.SetTriangles(triangles,0);baked.RecalculateNormals();baked.RecalculateBounds();
                AssetDatabase.CreateAsset(baked,Art+name+".asset");
                var go=new GameObject(name);
                go.transform.SetParent(parent,false);
                go.AddComponent<MeshFilter>().sharedMesh=baked;
                var renderer=go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial=material;
                renderer.shadowCastingMode=castShadows?UnityEngine.Rendering.ShadowCastingMode.On:UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }
    }
}
