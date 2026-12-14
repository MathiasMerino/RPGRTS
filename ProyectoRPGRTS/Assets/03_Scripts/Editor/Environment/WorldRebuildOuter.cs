using UnityEngine;

namespace Aethernia.Editor.Environment
{
    public static partial class WorldRebuildAuthor
    {
        private static void BuildOuter(Transform root)
        {
            var camp = new FrontierArtMesh();
            Tent(camp,P(-50,0,-8.0f),4.3f,3.0f,2.05f,cloth);
            Tent(camp,P(-48,0,7.1f),3.5f,2.65f,1.8f,blue);
            Tent(camp,P(-26.6f,0,10.5f),3.8f,2.75f,1.85f,cloth);
            Fence(camp,P(-51.8f,0,-10.2f),P(-44,0,-10.2f));
            Fence(camp,P(-52.1f,0,7.1f),P(-52.1f,0,3.1f));
            Fence(camp,P(-29.5f,0,11.9f),P(-23.4f,0,11.9f));
            Bench(camp,P(-50.6f,0,4));
            Barrel(camp,P(-50.7f,0,-5.6f),.33f,.68f);
            Crate(camp,P(-50.1f,0,-5.6f),.62f);
            Standard(camp,P(-46.2f,0,-7.4f),cloth);
            Standard(camp,P(-35.5f,0,4.25f),blue);
            Lamp(camp,root,P(-46.9f,0,-7.3f),1.9f);
            Save(root,"Campamento de la patrulla",camp);
            var campfire = new FrontierArtMesh();
            var at = P(10.5f,.02f,-12.5f);
            for (var i=0;i<12;i++)
            {
                var a=i*6.283185f/12;
                Rock(campfire,at+P(Mathf.Cos(a)*.70f,0,Mathf.Sin(a)*.70f),P(.22f,.19f,.20f),i%3==0?lime:grey,false);
            }
            for(var i=0;i<5;i++)
            {
                var r=Quaternion.Euler(0,i*72,0)*Vector3.right*.50f;
                campfire.Beam(bark,at+r,at+Vector3.up*.26f,.12f,.13f);
                campfire.Leaf(glass,at+r*.38f+Vector3.up*.15f,at+r*.13f+Vector3.up*R(.52f,.75f),.12f,.11f);
            }
            Bench(campfire,at+P(-1.45f,0,.68f));
            Save(root,"Fogata del camino",campfire);
            Point(root,at+Vector3.up*.53f,4.8f,8.5f);
            var entrance = new FrontierArtMesh();
            RuinDoor(entrance,P(-16,0,-16.6f));
            RuinWall(entrance,P(-18.1f,0,-16.6f),P(-20.2f,0,-17.2f),.8f);
            RuinWall(entrance,P(-13.9f,0,-16.6f),P(-12.55f,0,-17.2f),.7f);
            RuinWall(entrance,P(-14.2f,0,-19.4f),P(-17.6f,0,-19.7f),1.35f);
            var arch=Save(root,"Portada y muros del Umbral",entrance);
            Cut(arch.transform,arch);
            Point(root,P(-17.45f,1.4f,-16.62f),3.9f,9);
            var outpost = new FrontierArtMesh();
            Standard(outpost,P(-12.9f,0,-13.6f),cloth);
            Standard(outpost,P(9.6f,0,13.9f),cloth);
            Standard(outpost,P(13.8f,0,13.4f),cloth);
            Tent(outpost,P(12.8f,0,15.7f),4.0f,2.8f,1.92f,slate);
            Fence(outpost,P(10,0,16.8f),P(15.5f,0,17.2f));
            Save(root,"Hitos y puesto fronterizo",outpost);
            BuildDungeon(root);
        }

        private static void Tent(FrontierArtMesh m,Vector3 at,float w,float d,float h,Material fabric)
        {
            var a=at+P(-w*.5f,.04f,-d*.5f); var b=a+Vector3.forward*d;
            var c=at+P(.12f,h,d*.5f); var e=at+P(-.09f,h,-d*.5f);
            m.Face(fabric,a,b,c,e);m.Face(fabric,e,c,b,a);
            a+=Vector3.right*w; b+=Vector3.right*w;
            m.Face(fabric,a,e,c,b);m.Face(fabric,b,c,e,a);
            m.Face(fabric,b,at+P(-w*.5f,.04f,d*.5f),c);
            m.Beam(oak,e-Vector3.up*h,e+Vector3.up*.09f,.12f,.12f);
            m.Beam(oak,c-Vector3.up*h,c+Vector3.up*.09f,.12f,.12f);
            m.Beam(oak,e-Vector3.forward*.28f,c+Vector3.forward*.28f,.095f,.11f);
            for(var side=-1;side<=1;side+=2)
            {
                var peg=at+P(side*w*.62f,.05f,-d*.57f);
                m.Beam(blue,peg,e+P(side*.55f,-.38f,0),.022f,.022f);
                m.Block(oak,peg,P(.06f,.17f,.07f),.012f,Quaternion.Euler(18,0,-side*14));
            }
        }

        private static void Standard(FrontierArtMesh m,Vector3 at,Material fabric)
        {
            m.Block(bark,at+Vector3.up*1.15f,P(.14f,2.31f,.15f),.045f,Quaternion.identity);
            m.Beam(iron,at+P(-.31f,2.17f,0),at+P(.79f,2.17f,0),.085f,.07f);
            for(var i=0;i<5;i++)
            {
                var x=.04f+i*.13f;
                var a=at+P(x,2.11f,.06f);var b=at+P(x,1.10f+(i%2)*.04f,.10f);
                var c=b+P(.13f,-.03f,R(-.025f,.025f));var d=a+P(.13f,0,0);
                m.Face(fabric,a,b,c,d);m.Face(fabric,d,c,b,a);
            }
            m.Block(gold,at+P(.35f,1.66f,-.012f),P(.16f,.20f,.014f),.038f,Quaternion.Euler(0,0,45));
        }

        private static void RuinDoor(FrontierArtMesh m,Vector3 at)
        {
            foreach(var side in new[]{-1,1})
                for(var i=0;i<7;i++)m.Block(i%3==0?grey:stone,at+P(side*1.21f,.15f+i*.28f,R(-.05f,.05f)),P(R(.56f,.74f),.29f,.62f),.045f,Quaternion.Euler(0,R(-5,5),R(-3,3)));
            m.Arch(lime,at+Vector3.up*2.01f,1.02f,.37f,.65f,10);
        }

        private static void RuinWall(FrontierArtMesh m,Vector3 a,Vector3 b,float h)
        {
            var length=Vector3.Distance(a,b); var rotation=Quaternion.LookRotation(Vector3.Cross((b-a).normalized,Vector3.up));
            var count=Mathf.CeilToInt(length/.42f);
            for(var i=0;i<count;i++) for(var row=0;row<h/.235f;row++)
            {
                if(row>1&&R(0,1)<.28f)break;
                var p=Vector3.Lerp(a,b,(i+.5f)/count)+Vector3.up*(.12f+row*.235f);
                m.Block(row%3==0?grey:stone,p,P(length/count*R(.91f,1.08f),.25f,R(.36f,.49f)),.053f,rotation);
            }
        }

        private static void BuildDungeon(Transform root)
        {
            var dungeon=GameObject.Find("E14 Ruinas del Umbral · provisional");
            if(dungeon==null)return;
            var floor=dungeon.transform.Find("Stone floor surface");
            Hide(floor);
            var stones=new FrontierArtMesh();
            for(var row=0;row<19;row++) for(var column=0;column<28;column++)
            {
                var x=68.36f+column*.838f+(row%2)*.27f;
                var z=-7.57f+row*.83f;
                if(x>91.6f)continue;
                var center=P(x+R(-.05f,.05f),-.010f,z+R(-.05f,.05f));
                Rock(stones,center,P(R(.38f,.49f),R(.04f,.068f),R(.38f,.45f)),column%4==0?grey:stone,false,6);
            }
            Save(root,"Lajas del interior del Umbral",stones,false);
            var walls=new FrontierArtMesh();
            RuinWall(walls,P(68.1f,0,7.73f),P(91.9f,0,7.73f),2.65f);
            RuinWall(walls,P(91.74f,0,-7.76f),P(91.74f,0,7.73f),2.55f);
            foreach(var x in new[]{74f,82f})
            foreach(var z in new[]{-5f,5f})
                RuinWall(walls,P(x,0,z-1.5f),P(x,0,z+1.5f),2.15f);
            Save(root,"Aparejo del interior del Umbral",walls);
        }
    }
}
