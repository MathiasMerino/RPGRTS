using System;
using UnityEngine;
using UnityEngine.AI;

namespace Aethernia.Editor.Environment
{
    public static partial class WorldRebuildAuthor
    {
        private static void BuildDistrict(Transform root, Transform village)
        {
            var architecture=village.Find("Architecture");
            House(root,architecture.Find("TimberHouse_6x8m"),"Casa de entramado",6,8,2.9f,2.05f,terracotta,true);
            House(root,architecture.Find("VillageInn_55x6m"),"Posada del Umbral",5.5f,6,4.35f,1.95f,slate,false);
            House(root,architecture.Find("Storehouse_42x5m"),"Almacén de la plaza",4.2f,5,2.75f,1.65f,terracotta,false);
            var shed = architecture.Find("OpenWoodshed_3x3m");
            var shedMesh=new FrontierArtMesh();
            Shelter(shedMesh,Vector3.zero,3,3,1.15f,slate);
            var shelter=Save(root,"Cobertizo de tablones",shedMesh,true,shed.position);
            Cut(shed,shelter);
            var square=new FrontierArtMesh();
            Well(square,P(-.5f,0,-.4f));
            Stall(square,P(1.2f,0,-8.85f));
            Bench(square,P(-5.4f,0,-2.3f));
            Bench(square,P(-2.95f,0,1.8f));
            Bench(square,P(-16.5f,0,-10.8f));
            Barrel(square,P(-14.1f,0,-8.55f),.34f,.72f);
            Barrel(square,P(-16.6f,0,-9.35f),.31f,.64f);
            Barrel(square,P(2.7f,0,-8.9f),.36f,.78f);
            Barrel(square,P(2.25f,0,-9.15f),.24f,.53f);
            Barrel(square,P(-2.8f,0,5.85f),.32f,.78f);
            Barrel(square,P(15.5f,0,1.15f),.38f,.86f);
            Fence(square,P(-17.4f,0,-10.85f),P(-15.4f,0,-10.85f));
            Fence(square,P(-14.1f,0,-10.85f),P(-12.85f,0,-10.85f));
            Fence(square,P(-17.4f,0,-10.85f),P(-18.15f,0,-9.5f));
            Fence(square,P(4,0,-8.8f),P(8.8f,0,-8.8f));
            Garden(square,P(-17.65f,0,-9.60f),1.2f,.58f);
            Garden(square,P(-13.15f,0,-7.9f),.67f,1.5f);
            Garden(square,P(5.5f,0,-9.0f),1.45f,.60f);
            Garden(square,P(7.3f,0,-9.0f),1.45f,.60f);
            Waymarker(square,P(-8.7f,0,.6f));
            Waymarker(square,P(-19.8f,0,2.9f));
            Waymarker(square,P(-13.8f,0,-13.9f));
            Crate(square,P(1.58f,0,-8.09f),.55f);
            Crate(square,P(14.8f,0,1.6f),.62f);
            Crate(square,P(-10,0,3),.72f);
            Lamp(square,root,P(-5.1f,0,-3.3f),2.1f);
            Lamp(square,root,P(-13.65f,0,-9.2f),1.8f);
            Lamp(square,root,P(3.0f,0,-9.12f),1.9f);
            Save(root,"Pozo, mercado y vida de la plaza",square);
            Point(root,P(-15.65f,1.25f,-9.28f),3.1f,6f);
            Point(root,P(-1.05f,2.02f,8.85f),5f,12f);
        }

        private static void House(Transform root,Transform anchor,string name,float w,float d,float h,float rise,Material roof,bool open)
        {
            if(anchor==null)throw new InvalidOperationException("Falta anclaje de " + name);
            var node=Group(root,name,anchor.position);
            var baseMesh=new FrontierArtMesh();
            var top=new FrontierArtMesh();
            var box=new Vector3(w,.30f,d);
            if (!open) baseMesh.Block(grey,Vector3.up*.14f,box,.075f,Quaternion.identity);
            for(var side=-1;side<=1;side+=2)
            {
                Walls(top,w,h,-d*.5f,side==1,open&&side==-1);
                var angle=Quaternion.Euler(0,side*90,0);
                top.Block(plaster,P(side*w*.5f,h*.56f,0),P(.15f,h*.84f,d),.06f,Quaternion.identity);
                top.Block(stone,P(side*w*.5f,h*.12f,0),P(.24f,h*.26f,d+.06f),.035f,Quaternion.identity);
                for(var k=-1;k<=1;k++)
                {
                    var z=k*(d-.55f)*.47f;
                    top.Block(oak,P(side*w*.5f,h*.56f,z),P(.23f,h*.92f,.16f),.045f,Quaternion.identity);
                    top.Block(oak,P(side*w*.5f,h*.91f,z),P(.24f,.17f,.43f),.04f,Quaternion.identity);
                }
                for(var row=0;row<2;row++)
                    top.Beam(oak,P(side*w*.5f,h*(.19f+row*.44f),-d*.5f),P(side*w*.5f,h*(.19f+row*.44f),d*.5f),.16f,.20f);
                Window(top,P(side*(w*.5f+.10f),h*.43f,d*.19f),angle, .8f, .76f);
                Window(top,P(side*(w*.5f+.10f),h*.49f,-d*.23f),angle, .76f, .71f);
            }
            Roof(top,w+.7f,d+.76f,h,rise,roof);
            for(var side=-1;side<=1;side+=2)
            {
                var z=side*d*.50f;
                top.Face(plaster,P(-w*.5f,h,z),P(0,h+rise,z),P(w*.5f,h,z));
                top.Face(plaster,P(w*.5f,h,z-.016f),P(0,h+rise,z-.016f),P(-w*.5f,h,z-.016f));
                top.Beam(oak,P(-w*.54f,h-.08f,z),P(0,h+rise,z),.17f,.22f);
                top.Beam(oak,P(w*.54f,h-.08f,z),P(0,h+rise,z),.17f,.22f);
                top.Beam(oak,P(0,h,z),P(0,h+rise-.10f,z),.13f,.19f);
            }
            Chimney(top,P(w*.27f,h+rise*.40f,d*.14f),rise*.85f);
            if(!open)
            {
                for(var i=0;i<3;i++) baseMesh.Block(i%2==0?stone:lime,P(0,.045f+i*.058f,-d*.5f-.48f+i*.12f),P(1.55f,.12f,.55f),.045f,Quaternion.identity);
                Save(node,name+" · base",baseMesh);
            }
            var facade=Save(node,name+" · tejas, vigas y vidrio",top);
            Cut(anchor,facade);
        }

        private static void Walls(FrontierArtMesh m,float w,float h,float front,bool rear,bool open)
        {
            var z=rear?-front:front;
            var outZ=rear?1:-1;
            var frontRotation=rear?Quaternion.Euler(0,180,0):Quaternion.identity;
            for(var side=-1;side<=1;side+=2)
            {
                m.Block(plaster,P(side*(w*.25f+.35f),h*.61f,z),P(w*.5f-.63f,h*.78f,.16f),.025f,Quaternion.identity);
                m.Block(stone,P(side*(w*.25f+.35f),h*.14f,z),P(w*.5f-.59f,h*.28f,.25f),.045f,Quaternion.identity);
                m.Beam(oak,P(side*(w*.5f-.08f),.12f,z+outZ*.09f),P(side*(w*.5f-.08f),h+.03f,z+outZ*.09f),.18f,.18f);
                m.Beam(oak,P(side*.70f,.33f,z+outZ*.10f),P(side*.70f,h+.03f,z+outZ*.10f),.17f,.17f);
                m.Beam(oak,P(side*(w*.5f-.1f),h*.23f,z+outZ*.11f),P(side*.75f,h*.93f,z+outZ*.11f),.13f,.14f);
                Window(m,P(side*w*.32f,h*.43f,z+outZ*.14f),frontRotation,.78f,.79f);
                if(h>3.5f) Window(m,P(side*w*.29f,h*.77f,z+outZ*.14f),frontRotation,.73f,.70f);
            }
            for(var row=0;row<3;row++)
                m.Block(oak,P(0,h*(.28f+row*.35f),z+outZ*.11f),P(w+.07f,.16f,.23f),.05f,Quaternion.identity);
            if(!open)
            {
                m.Block(bark,P(0,h*.39f,z),P(1.40f,h*.74f,.17f),.04f,Quaternion.identity);
                for(var i=-2;i<=2;i++) m.Block(oak,P(i*.249f,1.01f,z+outZ*.12f),P(.228f,1.95f,.075f),.028f,Quaternion.identity);
                m.Block(iron,P(.40f,1.07f,z+outZ*.17f),P(.12f,.075f,.07f),.018f,Quaternion.identity);
            }
        }

        private static void Window(FrontierArtMesh m,Vector3 at,Quaternion rotation,float w,float h)
        {
            void Box(Material mat,Vector3 p,Vector3 size,float edge) => m.Block(mat,at+rotation*p,size,edge,rotation);
            Box(bark,Vector3.zero,P(w+.22f,h+.20f,.10f),.028f);
            Box(glass,P(0,0,-.055f),P(w*.78f,h*.76f,.041f),.03f);
            Box(oak,P(0,0,-.095f),P(.065f,h,.095f),.019f);
            Box(oak,P(0,.025f,-.095f),P(w,.065f,.095f),.019f);
            Box(lime,P(0,-h*.5f,-.13f),P(w+.22f,.11f,.25f),.030f);
            for(var side=-1;side<=1;side+=2) Box(oak,P(side*w*.48f,0,-.08f),P(.11f,h+.09f,.16f),.025f);
        }

        private static void Roof(FrontierArtMesh m,float w,float d,float start,float height,Material tile)
        {
            var half=w*.5f;
            for(var side=-1;side<=1;side+=2)
            {
                Vector3 RoofAt(float x,float z,float y=0) => P(side*x,start+height*(1-x/half)+y,z);
                var a=RoofAt(0,-d*.5f); var b=RoofAt(half,-d*.5f);
                var c=RoofAt(half,d*.5f); var e=RoofAt(0,d*.5f);
                if(side==1)m.Face(bark,a,e,c,b);else m.Face(bark,a,b,c,e);
                for(var x=.08f;x<half;x+=.26f)
                for(var z=-d*.5f;z<d*.5f-.12f;z+=.26f)
                {
                    var xx=x+R(-.017f,.017f);
                    var zz=z+R(-.032f,.032f)+(Mathf.RoundToInt(x/.26f)%2)*.105f;
                    var y=R(.027f,.058f);
                    var aa=RoofAt(xx,zz,y); var bb=RoofAt(Mathf.Min(half+.045f,xx+.315f),zz,y+.027f);
                    var cc=bb+Vector3.forward*.24f; var dd=aa+Vector3.forward*.24f;
                    if(side==1)m.Face(tile,aa,dd,cc,bb);else m.Face(tile,aa,bb,cc,dd);
                    m.Face(tile,bb,cc,cc-Vector3.up*.048f,bb-Vector3.up*.048f);
                }
                m.Beam(oak,RoofAt(half,-d*.5f),RoofAt(half,d*.5f),.19f,.17f);
            }
            for(var z=-d*.5f;z<d*.5f;z+=.41f)
                m.Block(tile,P(0,start+height+.045f,z),P(.32f,.15f,.44f),.12f,Quaternion.identity);
        }

        private static void Chimney(FrontierArtMesh m,Vector3 at,float h)
        {
            for(var i=0;i<Mathf.CeilToInt(h/.19f);i++)
                m.Block(i%3==0?grey:stone,at+Vector3.up*(.09f+i*.19f),P(R(.52f,.56f),.185f,R(.48f,.51f)),.045f,Quaternion.identity);
            m.Block(lime,at+Vector3.up*(h+.12f),P(.69f,.18f,.63f),.059f,Quaternion.identity);
            m.Block(bark,at+Vector3.up*(h+.214f),P(.43f,.012f,.37f),.048f,Quaternion.identity);
        }

        private static void Shelter(FrontierArtMesh m,Vector3 at,float w,float d,float rise,Material tiles)
        {
            foreach(var side in new[]{-1,1}) foreach(var end in new[]{-1,1})
                m.Block(oak,at+P(side*w*.42f,1.15f,end*d*.41f),P(.17f,2.3f,.17f),.05f,Quaternion.identity);
            for(var i=0;i<11;i++)
            {
                var z=-d*.5f+.095f+i*d/10;
                m.Beam(tiles,at+P(-w*.59f,2.09f,z),at+P(0,2.19f+rise,z),.31f,.25f);
                m.Beam(tiles,at+P(0,2.19f+rise,z),at+P(w*.59f,2.09f,z),.31f,.25f);
            }
            m.Beam(oak,at+P(0,2.19f+rise,-d*.62f),at+P(0,2.19f+rise,d*.62f),.13f,.17f);
        }

        private static void Well(FrontierArtMesh m,Vector3 at)
        {
            for(var row=0;row<5;row++)for(var i=0;i<13;i++)
            {
                var a=i*6.283185f/13+row*.21f;
                m.Block(i%4==0?lime:stone,at+P(Mathf.Cos(a)*.84f,.10f+row*.18f,Mathf.Sin(a)*.84f),P(.44f,.20f,.30f),.06f,Quaternion.Euler(0,-a*Mathf.Rad2Deg+90,0));
            }
            m.Block(bark,at+Vector3.up*.40f,P(1.48f,.08f,1.48f),.37f,Quaternion.identity);
            Shelter(m,at,1.97f,1.95f,.78f,slate);
            m.Beam(oak,at+P(-.9f,1.63f,0),at+P(.91f,1.63f,0),.14f,.14f);
            m.Beam(blue,at+P(.12f,1.63f,0),at+P(.12f,.71f,0),.028f,.029f);
            Barrel(m,at+P(.12f,.63f,0),.18f,.24f);
        }

        private static void Stall(FrontierArtMesh m,Vector3 at)
        {
            foreach(var x in new[]{-1.2f,1.2f}) foreach(var z in new[]{-.61f,.61f})
                m.Block(oak,at+P(x,1.17f,z),P(.12f,2.35f,.12f),.035f,Quaternion.identity);
            for(var i=0;i<8;i++)m.Block(i%3==0?bark:oak,at+P(-1.1f+i*.31f,.49f,0),P(.27f,.96f,1.12f),.029f,Quaternion.identity);
            m.Block(oak,at+P(0,1.0f,0),P(2.61f,.14f,1.38f),.041f,Quaternion.identity);
            for(var x=-1.32f;x<1.30f;x+=.23f)
            {
                var mat=Mathf.RoundToInt((x+1.32f)/.23f)%2==0?cloth:blue;
                for(var i=0;i<7;i++)
                {
                    var z=-.93f+i*.264f;
                    float Y(float a) => 2.11f+.55f*Mathf.Cos(a*1.59f);
                    var a=at+P(x,Y(z),z); var b=at+P(x,Y(z+.264f),z+.264f);
                    var c=b+Vector3.right*.235f; var d=a+Vector3.right*.235f;
                    m.Face(mat,a,b,c,d); m.Face(mat,d,c,b,a);
                }
            }
            for(var i=0;i<5;i++)Crate(m,at+P(-1.0f+i*.46f,1.08f,.12f),.29f);
            for(var i=0;i<30;i++)Rock(m,at+P(R(-1,1),1.28f,R(-.29f,.32f)),P(.064f,.07f,.059f),i%3==0?gold:cloth,false,5);
        }

        private static void Barrel(FrontierArtMesh m,Vector3 at,float radius,float h)
        {
            for(var i=0;i<12;i++)
            {
                var a=i*6.283185f/12;
                var dir=P(Mathf.Cos(a),0,Mathf.Sin(a));
                m.Beam(oak,at+dir*radius*.88f,at+dir*radius+Vector3.up*h*.53f,radius*.55f,radius*.16f);
                m.Beam(oak,at+dir*radius+Vector3.up*h*.53f,at+dir*radius*.87f+Vector3.up*h,radius*.55f,radius*.16f);
                foreach(var y in new[]{.22f,.77f})m.Block(iron,at+dir*radius*.945f+Vector3.up*h*y,P(radius*.56f,h*.079f,.046f),.018f,Quaternion.Euler(0,-a*Mathf.Rad2Deg+90,0));
            }
            m.Block(bark,at+Vector3.up*h*.94f,P(radius*1.71f,.045f,radius*1.71f),radius*.40f,Quaternion.identity);
        }

        private static void Crate(FrontierArtMesh m,Vector3 at,float s)
        {
            m.Block(bark,at+Vector3.up*s*.42f,P(s,s*.83f,s*.8f),.04f,Quaternion.identity);
            foreach(var x in new[]{-.4f,.4f})m.Block(oak,at+P(x*s,.45f*s,-.42f*s),P(.09f*s,.92f*s,.09f*s),.03f,Quaternion.identity);
            for(var y=0;y<4;y++)m.Block(oak,at+P(0,s*(.11f+.21f*y),-.42f*s),P(s,.16f*s,.07f*s),.022f,Quaternion.identity);
        }

        private static void Bench(FrontierArtMesh m,Vector3 at)
        {
            foreach(var x in new[]{-.59f,.59f})m.Block(bark,at+P(x,.19f,0),P(.17f,.38f,.33f),.035f,Quaternion.identity);
            m.Block(oak,at+P(0,.42f,0),P(1.58f,.13f,.38f),.05f,Quaternion.identity);
        }

        private static void Fence(FrontierArtMesh m,Vector3 a,Vector3 b)
        {
            var length=Vector3.Distance(a,b); var sections=Mathf.CeilToInt(length/1.36f);
            for(var i=0;i<=sections;i++)
            {
                var p=Vector3.Lerp(a,b,(float)i/sections);
                m.Block(oak,p+Vector3.up*.44f,P(.19f,.94f,.18f),.045f,Quaternion.identity);
            }
            foreach(var y in new[]{.28f,.59f})m.Beam(oak,a+Vector3.up*y,b+Vector3.up*(y+.03f),.10f,.12f);
        }

        private static void Garden(FrontierArtMesh m,Vector3 at,float w,float d)
        {
            m.Block(bark,at+Vector3.up*.07f,P(w,.13f,d),.08f,Quaternion.identity);
            foreach(var side in new[]{-1,1})
            {
                m.Block(oak,at+P(0,.15f,side*d*.5f),P(w+.12f,.25f,.12f),.048f,Quaternion.identity);
                m.Block(oak,at+P(side*w*.5f,.15f,0),P(.12f,.25f,d),.048f,Quaternion.identity);
            }
            for(var i=0;i<14;i++)
            {
                var p=at+P(R(-w*.42f,w*.42f),.15f,R(-d*.40f,d*.40f));
                Tuft(m,p,R(.12f,.26f),5);
                if(i%3==0) Flowers(m,p,.25f,i%2==0?gold:flower);
            }
        }

        private static void Waymarker(FrontierArtMesh m,Vector3 at)
        {
            Rock(m,at,P(.24f,.24f,.21f),grey);
            m.Block(bark,at+Vector3.up*.89f,P(.15f,1.8f,.15f),.04f,Quaternion.identity);
            m.Block(oak,at+P(.22f,1.55f,0),P(.73f,.21f,.11f),.04f,Quaternion.Euler(0,-19,0));
            m.Block(oak,at+P(-.23f,1.28f,0),P(.65f,.18f,.11f),.04f,Quaternion.Euler(0,16,0));
        }

        private static void Lamp(FrontierArtMesh m,Transform root,Vector3 at,float h)
        {
            m.Block(bark,at+Vector3.up*h*.48f,P(.16f,h,.17f),.045f,Quaternion.identity);
            m.Beam(oak,at+P(0,h,0),at+P(.36f,h,0),.10f,.09f);
            m.Block(iron,at+P(.36f,h-.10f,0),P(.27f,.11f,.27f),.04f,Quaternion.identity);
            m.Block(glass,at+P(.36f,h-.24f,0),P(.18f,.24f,.18f),.03f,Quaternion.identity);
            m.Block(iron,at+P(.36f,h-.37f,0),P(.25f,.07f,.25f),.035f,Quaternion.identity);
            Point(root,at+P(.36f,h-.25f,0),3.8f,9f);
        }

        private static void Point(Transform root,Vector3 at,float range,float intensity)
        {
            var light=Group(root,"Farol cálido",at).gameObject.AddComponent<Light>();
            light.type=LightType.Point; light.color=new Color(1,.61f,.28f); light.range=range; light.intensity=intensity; light.shadows=LightShadows.None;
        }
    }
}
