using UnityEngine;
using UnityEngine.UI;
namespace Aethernia
{
    // Original resolution-independent metalwork. Geometry only; no gameplay state.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class FantasyOrnamentGraphic:MaskableGraphic
    {
        public FantasyOrnamentGraphic(){useLegacyMeshGeneration=false;}
        public enum Shape { Frame, Medallion, Reward, Sparks, WarriorCrest, MageCrest, MonkCrest }
        public Shape Form;public Color Accent=new(.77f,.60f,.30f);public float Motion;
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();var r=GetPixelAdjustedRect();float w=r.width,h=r.height;
            Color C(Color c)=>c*color;
            void Quad(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color ca,Color cb,Color cc,Color cd){int i=vh.currentVertCount;vh.AddVert(a,C(ca),Vector2.zero);vh.AddVert(b,C(cb),Vector2.zero);vh.AddVert(c,C(cc),Vector2.zero);vh.AddVert(d,C(cd),Vector2.zero);vh.AddTriangle(i,i+1,i+2);vh.AddTriangle(i,i+2,i+3);}
            void Segment(Vector2 a,Vector2 b,float width,Color c){var n=new Vector2(-(b-a).y,(b-a).x).normalized*width*.5f;Quad(a-n,a+n,b+n,b-n,c,c,c,c);}
            void Diamond(Vector2 p,float size,Color c){Quad(p+Vector2.up*size,p+Vector2.right*size*.58f,p-Vector2.up*size,p-Vector2.right*size*.58f,c,c,c,c);}
            void Ring(Vector2 p,float radius,float thickness,Color c,int count=96){for(int i=0;i<count;i++){float a=i*Mathf.PI*2/count,b=(i+1)*Mathf.PI*2/count;var va=new Vector2(Mathf.Cos(a),Mathf.Sin(a));var vb=new Vector2(Mathf.Cos(b),Mathf.Sin(b));Quad(p+va*(radius-thickness),p+va*radius,p+vb*radius,p+vb*(radius-thickness),c,c,c,c);}}
            void Fill(Vector2[] points,Color lower,Color upper){var center=new Vector2(r.center.x,r.center.y);for(int n=0;n<points.Length;n++){int i=vh.currentVertCount;var a=points[n];var b=points[(n+1)%points.Length];vh.AddVert(center,C(Color.Lerp(lower,upper,.5f)),Vector2.zero);vh.AddVert(a,C(Color.Lerp(lower,upper,(a.y-r.yMin)/h)),Vector2.zero);vh.AddVert(b,C(Color.Lerp(lower,upper,(b.y-r.yMin)/h)),Vector2.zero);vh.AddTriangle(i,i+1,i+2);}}
            Vector2[] Border(float inset,float cut){float x=r.xMin+inset,y=r.yMin+inset,X=r.xMax-inset,Y=r.yMax-inset;return new[]{new Vector2(x+cut,y),new Vector2(X-cut,y),new Vector2(X,y+cut),new Vector2(X,Y-cut),new Vector2(X-cut,Y),new Vector2(x+cut,Y),new Vector2(x,Y-cut),new Vector2(x,y+cut)};}
            if(Form>=Shape.WarriorCrest)
            {
                var p=r.center;float s=Mathf.Min(w,h)*.38f;
                if(Form==Shape.WarriorCrest){foreach(var sign in new[]{-1,1}){var a=p+new Vector2(-sign,-1)*s*.85f;var b=p+new Vector2(sign,1)*s;Segment(a,b,3,Accent);var at=Vector2.Lerp(a,b,.27f);Segment(at+new Vector2(-sign,1)*6,at-new Vector2(-sign,1)*6,3,Accent);Diamond(b,4,Accent);}}
                else if(Form==Shape.MageCrest){Ring(p,s*.72f,1.3f,Accent,48);Diamond(p,s,new Color(.75f,.88f,1));Diamond(p,s*.48f,new Color(.2f,.39f,.5f));Segment(p-Vector2.up*s*1.4f,p-Vector2.up*s*.75f,2,Accent);}
                else{Diamond(p,s,Accent);Diamond(p+Vector2.left*s*.65f,s*.58f,Accent);Diamond(p+Vector2.right*s*.65f,s*.58f,Accent);Segment(p-new Vector2(s,s*.8f),p+new Vector2(s,-s*.8f),2,Accent);}return;
            }
            if(Form==Shape.Sparks){for(int n=0;n<18;n++){float phase=Mathf.Repeat(Motion*.14f+n*.137f,1);float x=r.xMin+w*(.15f+Mathf.Repeat(n*.618f,1)*.70f)+Mathf.Sin(Motion*.8f+n)*8;float y=r.yMin+h*phase;var tint=Accent;tint.a=Mathf.Sin(phase*Mathf.PI)*.45f;Diamond(new Vector2(x,y),1.3f+n%3,tint);}return;}
            if(Form==Shape.Medallion)
            {
                var center=r.center;float radius=Mathf.Min(w,h)*.46f;
                for(int i=0;i<96;i++){int j=vh.currentVertCount;var a=i*Mathf.PI*2/96;var b=(i+1)*Mathf.PI*2/96;vh.AddVert(center,C(new Color(.06f,.08f,.09f,.98f)),Vector2.zero);vh.AddVert(center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(radius-3),C(new Color(.025f,.033f,.04f,.98f)),Vector2.zero);vh.AddVert(center+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*(radius-3),C(new Color(.025f,.033f,.04f,.98f)),Vector2.zero);vh.AddTriangle(j,j+1,j+2);}
                Ring(center,radius,5,Color.Lerp(Accent,Color.black,.18f));Ring(center,radius-8,1,new Color(.94f,.83f,.57f,.8f));Ring(center,radius-14,2,new Color(.4f,.31f,.18f));Ring(center,radius+5,1,new Color(Accent.r,Accent.g,Accent.b,.25f));
                for(int n=0;n<32;n++){float a=n*Mathf.PI*2/32;var dir=new Vector2(Mathf.Cos(a),Mathf.Sin(a));Segment(center+dir*(radius+8),center+dir*(radius+(n%4==0?18:12)),n%4==0?2:1,Accent);}
                for(int n=0;n<4;n++){float a=n*Mathf.PI*.5f;Diamond(center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(radius-9),5,new Color(1,.88f,.57f));}return;
            }
            bool reward=Form==Shape.Reward;var points=Border(2,reward?8:26);Fill(points,new Color(.018f,.025f,.030f,.98f),new Color(.065f,.073f,.075f,.98f));
            for(int n=0;n<points.Length;n++)Segment(points[n],points[(n+1)%points.Length],reward?1:3,Color.Lerp(Accent,Color.black,.30f));
            var inner=Border(reward?5:10,reward?6:22);for(int n=0;n<inner.Length;n++)Segment(inner[n],inner[(n+1)%inner.Length],1,new Color(Accent.r,Accent.g,Accent.b,reward?.15f:.42f));
            if(reward){Segment(new Vector2(r.xMin+2,r.yMin+14),new Vector2(r.xMin+2,r.yMax-14),3,Accent);return;}
            foreach(var corner in new[]{new Vector2(r.xMin+30,r.yMin+30),new Vector2(r.xMax-30,r.yMin+30),new Vector2(r.xMin+30,r.yMax-30),new Vector2(r.xMax-30,r.yMax-30)})
            {
                var sx=corner.x<r.center.x?1:-1;var sy=corner.y<r.center.y?1:-1;Diamond(corner,8,Accent);
                for(int n=0;n<16;n++){float a=n*Mathf.PI*.5f/16,b=(n+1)*Mathf.PI*.5f/16;Vector2 At(float t)=>corner+new Vector2(Mathf.Cos(t)*sx,Mathf.Sin(t)*sy)*22;Segment(At(a),At(b),1.5f,Accent);}
                Segment(corner+new Vector2(sx*30,0),corner+new Vector2(sx*68,0),1,Accent);Segment(corner+new Vector2(0,sy*30),corner+new Vector2(0,sy*62),1,Accent);
            }
            Diamond(new Vector2(r.center.x,r.yMin+10),6,Accent);Diamond(new Vector2(r.center.x,r.yMax-10),6,Accent);
        }
        public void Animate(float t){Motion=t;if(Form==Shape.Sparks)SetVerticesDirty();}
    }
}
