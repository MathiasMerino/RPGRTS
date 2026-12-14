using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aethernia.Editor.Environment
{
    public static partial class WorldRebuildAuthor
    {
        private static void BuildGround(Transform root)
        {
            const int nx = 92, nz = 60;
            var points = new List<Vector3>();
            var uv = new List<Vector2>();
            var triangles = new List<int>();
            for (var j = 0; j <= nz; j++)
            for (var i = 0; i <= nx; i++)
            {
                var x = -62 + i;
                var z = -30 + j;
                points.Add(P(x, GroundY(x, z), z));
                uv.Add(new Vector2((float)i / nx, (float)j / nz));
                if (i >= nx || j >= nz) continue;
                var a = j * (nx + 1) + i;
                var b = a + nx + 1;
                triangles.AddRange(new[] { a, b, b + 1, a, b + 1, a + 1 });
            }
            var mesh = new Mesh { name = "Superficie continua del valle" };
            mesh.SetVertices(points); mesh.SetUVs(0, uv); mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals(); mesh.RecalculateTangents(); mesh.RecalculateBounds();
            var node = Group(root, "Tierra, césped y rodadas");
            AssetDatabase.CreateAsset(mesh, AssetDatabase.GenerateUniqueAssetPath(Library + "/Meshes/Valley Floor.asset"));
            node.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = node.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = soil; renderer.shadowCastingMode = ShadowCastingMode.Off; renderer.receiveShadows = true;
            var plaza = new FrontierArtMesh();
            Cobbles(plaza, -3.1f, -.8f, 5.6f, 3.9f, .43f, .31f);
            Cobbles(plaza, -14.9f, -10.15f, 2.15f, .83f, .39f, .29f);
            Cobbles(plaza, 1.15f, -7.8f, 2.6f, 1.54f, .44f, .32f);
            Cobbles(plaza, -1.1f, 8.5f, 2.3f, 1.2f, .44f, .32f);
            Save(root, "Adoquines irregulares", plaza, false);
            var gravel = new FrontierArtMesh();
            Gravel(gravel, P(-15,0,-10), P(-7,0,-7), 107, 1.18f);
            Gravel(gravel, P(-17,0,-17), P(-23,0,-6), 139, 1.06f);
            Gravel(gravel, P(-21,0,2.5f), P(-42,0,.4f), 164, 1.54f);
            Gravel(gravel, P(-6,0,-1), P(12,0,-3), 151, 1.66f);
            Gravel(gravel, P(5,0,-9), P(8,0,-18), 86, .95f);
            Save(root, "Cantos y rodadas", gravel, false);
        }

        private static float GroundY(float x, float z)
        {
            // The walkable surface tracks the existing physical plane. Only the far silhouette rises.
            var edge = Mathf.SmoothStep(0, 1, Mathf.Max(Mathf.InverseLerp(23, 30, Mathf.Abs(z)), Mathf.InverseLerp(23, 30, x)));
            var noise = Mathf.PerlinNoise(x*.11f+21, z*.11f+32);
            return .026f + .019f*(noise-.5f) + edge*(noise*.64f + .12f);
        }

        private static void Cobbles(FrontierArtMesh mesh, float x, float z, float sx, float sz, float width, float depth)
        {
            var row = 0;
            for (var dz = -sz; dz <= sz; dz += depth, row++)
            for (var dx = -sx; dx <= sx; dx += width)
            {
                var px = dx + (row%2)*width*.49f + R(-.055f,.055f);
                var pz = dz + R(-.036f,.036f);
                var shape = px*px/(sx*sx)+pz*pz/(sz*sz);
                if (shape > R(.85f,1.26f) || shape > .65f && R(0,1)<.11f) continue;
                var y = GroundY(x+px,z+pz);
                Rock(mesh, P(x+px,y+.006f,z+pz), P(width*R(.42f,.56f), R(.035f,.063f), depth*R(.43f,.54f)),
                    R(0,1)<.22f ? lime : R(0,1)<.27f ? grey : stone, false, 5);
            }
        }

        private static void Gravel(FrontierArtMesh mesh, Vector3 start, Vector3 end, int count, float width)
        {
            var side = Vector3.Cross(Vector3.up, (end-start).normalized);
            for (var i = 0; i < count; i++)
            {
                var point = Vector3.Lerp(start,end,R(0,1)) + side*R(-width,width);
                point.y = GroundY(point.x,point.z);
                var size = R(.033f,.14f);
                Rock(mesh,point,P(size,size*.33f,size*R(.58f,1f)), i%5==0 ? lime : stone, false, 5);
            }
        }

        private static void Rock(FrontierArtMesh mesh, Vector3 at, Vector3 size, Material material, bool lichen = true, int sides = 7)
        {
            var rings = new Vector3[3,sides];
            var angle = R(0,6.28f);
            for (var i=0;i<sides;i++)
            {
                var a=angle+i*6.283185f/sides+R(-.16f,.16f);
                var x=Mathf.Cos(a)*size.x; var z=Mathf.Sin(a)*size.z;
                rings[0,i]=at+P(x*.74f,-size.y*.26f,z*.74f);
                rings[1,i]=at+P(x*R(.83f,1.09f),size.y*R(.19f,.53f),z*R(.83f,1.09f));
                rings[2,i]=at+P(x*R(.43f,.83f),size.y*R(.64f,1.06f),z*R(.43f,.83f));
            }
            var top=at+P(size.x*.1f,size.y*.95f,size.z*-.11f);
            for(var i=0;i<sides;i++)
            {
                var j=(i+1)%sides;
                mesh.Face(material,rings[0,i],rings[1,i],rings[1,j],rings[0,j]);
                var upper=lichen&&i%3==0?moss:material;
                mesh.Face(upper,rings[1,i],rings[2,i],rings[2,j],rings[1,j]);
                mesh.Face(upper,rings[2,i],top,rings[2,j]);
            }
        }
    }
}
