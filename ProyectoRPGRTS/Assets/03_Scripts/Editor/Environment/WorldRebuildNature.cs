using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Aethernia.Editor.Environment
{
    public static partial class WorldRebuildAuthor
    {
        private static readonly List<Vector3> Stands = new();

        private static void BuildNature(Transform root, Transform village, Transform frontier)
        {
            Stands.Clear();
            var i = 0;
            foreach (var area in new[] { village.Find("Temperate woodland and ground cover"), frontier != null ? frontier.Find("Woodland edge and landmarks") : null })
            {
                if (area == null) continue;
                foreach (Transform anchor in area)
                {
                    if (anchor.GetComponent<CapsuleCollider>() == null ||
                        !(anchor.name.Contains("Broadleaf") || anchor.name.Contains("Conifer") || anchor.name.Contains("Pine") || anchor.name.Contains("SlenderTree"))) continue;
                    var at = anchor.position;
                    if (at.x < -60 || at.x > 29 || Mathf.Abs(at.z) > 29) continue;
                    var landmark = (at - P(-18,0,-5)).sqrMagnitude < .04f;
                    Tree(root, at, i++, landmark ? 7.6f : R(4.7f,7.7f), landmark);
                }
            }
            foreach (var at in new[] {P(-19,0,-8.1f),P(-24,0,-12.6f),P(-20,0,-20),P(-29,0,-17),P(-34,0,-15),P(-41,0,-16),P(-49,0,-15),P(-55,0,11),P(-53,0,16),P(19,0,-17),P(24,0,-14),P(23,0,13),P(-19,0,18)})
            {
                // New trunks live on existing nonwalkable ground; walkable sites get only low cover.
                if (NavMesh.SamplePosition(at,out _,.44f,NavMesh.AllAreas)) continue;
                Tree(root,at,i++,R(5.3f,7.8f));
            }
            var ledges = new FrontierArtMesh();
            RockBank(ledges, P(-20,0,-10), P(-22,0,-15), 9, 1.1f);
            RockBank(ledges, P(-17,0,-14.8f), P(-12,0,-16.0f), 8, .67f);
            RockBank(ledges, P(-23,0,5.5f), P(-27,0,9.5f), 10, 1.05f);
            RockBank(ledges, P(-35,0,-9.5f), P(-42,0,-11), 9, 1.13f);
            RockBank(ledges, P(12,0,-17), P(19,0,-14), 13, 1.2f);
            RockBank(ledges, P(-18,0,18), P(-8,0,20), 12, 1.15f);
            Save(root,"Rocas estratificadas con musgo",ledges);
            for (var tile = 0; tile < 12; tile++)
            {
                var x = -54 + tile % 4 * 20;
                var z = -17 + tile / 4 * 18;
                var plants = new FrontierArtMesh();
                for (var n = 0; n < 830; n++)
                {
                    var at = P(x+R(-9.5f,9.5f),0,z+R(-9.2f,9.2f));
                    if (Hardscape(at.x,at.z) || Mathf.PerlinNoise(at.x*.36f+50,at.z*.31f+19)<R(.30f,.64f)) continue;
                    at.y = GroundY(at.x,at.z);
                    Tuft(plants,at,R(.08f,.29f),random.Next(3,7));
                    if (n%9==0) Flowers(plants,at,R(.18f,.43f), n%2==0?gold:flower);
                    if (n%28==0) Fern(plants,at,R(.20f,.48f));
                }
                Save(root,$"Prado y helechos {tile+1:00}",plants,false);
            }
        }

        private static bool Hardscape(float x, float z)
        {
            bool Near(float a,float b,float w,float d) => (x-a)*(x-a)/(w*w)+(z-b)*(z-b)/(d*d)<1;
            if (Near(-3,-1,5.7f,4.0f)||Near(-15,-7,3.15f,3.3f)||Near(1,-8,3.3f,2.25f)||Near(-16,-16,2.9f,2.5f)||
                Near(6,6,3.4f,4.45f)||Near(-1,12,3.4f,3.5f)||Near(14,4,2.9f,3.2f)||Near(-47,-4,7.5f,6.1f)||Near(9,-10,4.5f,3.7f)) return true;
            if (x>-55 && x<-7 && Mathf.Abs(z-(x<-19?1.8f:Mathf.Lerp(-1,2.2f,(-x-7)/12)))<1.45f) return true;
            if (x>-9 && x<18 && Mathf.Abs(z-Mathf.Lerp(-1,-3.7f,(x+9)/27))<1.55f) return true;
            return x>-16 && x<-7 && Mathf.Abs(z-(-10+(x+16)*.37f))<.85f || x>-25&&x<-17&&z<-5&&Mathf.Abs(x-(-22-(z+8)*.63f))<.85f;
        }

        private static void RockBank(FrontierArtMesh art,Vector3 a,Vector3 b,int count,float scale)
        {
            for (var i=0;i<count;i++)
            {
                var point=Vector3.Lerp(a,b,(i+.15f)/count)+P(R(-.42f,.42f),0,R(-.43f,.43f));
                if (Hardscape(point.x,point.z)) continue;
                var open=NavMesh.SamplePosition(point,out _,.31f,NavMesh.AllAreas);
                var height=open?.095f:R(.58f,1.55f)*scale;
                var size=open?.33f:R(.59f,1.04f)*scale;
                point.y=GroundY(point.x,point.z);
                Rock(art,point,P(size,height,size*R(.64f,1.24f)),i%3==0?lime:grey);
                for (var j=0;j<4;j++)
                {
                    var at=point+P(R(-size,size),0,R(-size,size));
                    Tuft(art,at,R(.1f,.25f),5);
                }
            }
        }

        private static void Tree(Transform parent, Vector3 at, int index, float height, bool landmark=false)
        {
            foreach(var place in Stands) if ((place-at).sqrMagnitude<5.9f) return;
            Stands.Add(at);
            at.y=GroundY(at.x,at.z)-.03f;
            var node=Group(parent,$"Roble {index+1:00}",at);
            var wood=new FrontierArtMesh();
            var crown=new FrontierArtMesh();
            var baseWidth=height*(landmark?.071f:.053f);
            var sway=P(R(-.4f,.4f),0,R(-.36f,.36f));
            var fork=P(0,height*.51f,0)+sway;
            Limb(wood,new[]{Vector3.zero,P(0,height*.22f,0)+sway*.24f,fork,P(0,height*.82f,0)+sway},new[]{baseWidth,baseWidth*.69f,baseWidth*.46f,baseWidth*.07f},8);
            for(var i=0;i<7;i++)
            {
                var angle=i*2.39996f+R(-.35f,.35f);
                var dir=P(Mathf.Cos(angle),0,Mathf.Sin(angle));
                var origin=Vector3.Lerp(P(0,height*.30f,0),fork,R(0,1));
                var middle=origin+dir*height*R(.105f,.19f)+Vector3.up*height*R(.12f,.23f);
                var tip=middle+dir*height*R(.11f,.18f)+Vector3.up*height*R(.12f,.23f);
                Limb(wood,new[]{origin,middle,tip},new[]{baseWidth*.47f,baseWidth*.25f,baseWidth*.04f},6);
                for(var j=0;j<4;j++)
                {
                    var point=Vector3.Lerp(middle,tip,R(.55f,1))+P(R(-.54f,.54f),R(-.10f,.50f),R(-.54f,.54f));
                    Leaves(crown,point,R(.67f,1.04f)*height*.31f,R(.54f,.94f)*height*.23f);
                }
                var root=dir*baseWidth*R(1.8f,3.5f);
                Limb(wood,new[]{P(0,baseWidth*.64f,0),root*.61f+Vector3.up*baseWidth*.12f,root-Vector3.up*.035f},
                    new[]{baseWidth*.43f,baseWidth*.29f,baseWidth*.04f},5);
            }
            for(var j=0;j<7;j++) Leaves(crown,P(R(-.85f,.85f),height*R(.78f,.94f),R(-.85f,.85f))+sway,height*R(.17f,.25f),height*.20f);
            var trunk=Save(node,$"Tronco y raíces {index+1:00}",wood);
            var canopy=Save(node,$"Copa de roble {index+1:00}",crown);
            Cut(node,canopy);
        }

        private static void Limb(FrontierArtMesh mesh,Vector3[] points,float[] widths,int sides)
        {
            var rings=new Vector3[points.Length,sides];
            for(var i=0;i<points.Length;i++)
            {
                var tangent=(points[Mathf.Min(i+1,points.Length-1)]-points[Mathf.Max(i-1,0)]).normalized;
                var u=Vector3.Cross(Mathf.Abs(tangent.y)>.85f?Vector3.forward:Vector3.up,tangent).normalized;
                var v=Vector3.Cross(u,tangent);
                for(var j=0;j<sides;j++)
                {
                    var a=j*6.283185f/sides;
                    rings[i,j]=points[i]+(Mathf.Cos(a)*u+Mathf.Sin(a)*v)*widths[i]*R(.83f,1.16f);
                }
            }
            for(var i=0;i<points.Length-1;i++) for(var j=0;j<sides;j++)
                mesh.Face(j%5==0?oak:bark,rings[i,j],rings[i+1,j],rings[i+1,(j+1)%sides],rings[i,(j+1)%sides]);
        }

        private static void Leaves(FrontierArtMesh mesh,Vector3 at,float width,float height)
        {
            for(var i=0;i<3;i++)
            {
                var rotation=Quaternion.Euler(R(-29,29),i*58+R(-24,24),R(-18,18));
                var u=rotation*Vector3.right*width*.51f;
                var v=rotation*Vector3.up*height*.52f;
                mesh.TexturedQuad(leaf,at-u-v,at-u+v,at+u+v,at+u-v);
            }
        }

        private static void Tuft(FrontierArtMesh mesh,Vector3 at,float height,int blades)
        {
            for(var j=0;j<blades;j++)
            {
                var a=R(0,6.28f);
                var d=P(Mathf.Cos(a),0,Mathf.Sin(a));
                var start=at+d*R(.01f,.08f);
                mesh.Leaf(j%3==0?wheat:meadow,start,start+d*height*R(.28f,.87f)+Vector3.up*height*R(.62f,1.08f),R(.012f,.024f),.009f);
            }
        }

        private static void Fern(FrontierArtMesh mesh,Vector3 at,float height)
        {
            for(var i=0;i<5;i++)
            {
                var a=i*1.2566f+R(-.25f,.25f);
                var d=P(Mathf.Cos(a),0,Mathf.Sin(a)); var side=Vector3.Cross(d,Vector3.up);
                for(var j=1;j<=5;j++)
                {
                    var s=j/6f;
                    var stem=at+d*height*s*.92f+Vector3.up*height*Mathf.Sin(s*1.95f);
                    foreach(var sign in new[]{-1,1})
                        mesh.Leaf(sage,stem,stem+(side*sign*.32f+d*.21f)*height*(1-.55f*s),.019f,.016f);
                }
            }
        }

        private static void Flowers(FrontierArtMesh mesh,Vector3 at,float height,Material petal)
        {
            for(var i=0;i<5;i++)
            {
                var baseAt=at+P(R(-.14f,.14f),0,R(-.14f,.14f));
                var tip=baseAt+P(R(-.05f,.05f),height*R(.56f,1),R(-.05f,.05f));
                mesh.Leaf(sage,baseAt,tip,.012f,.004f);
                for(var j=0;j<5;j++)
                {
                    var dir=Quaternion.Euler(0,j*72,0)*Vector3.right;
                    mesh.Leaf(petal,tip,tip+dir*.049f+Vector3.up*.012f,.021f,.009f);
                }
            }
        }
    }
}
