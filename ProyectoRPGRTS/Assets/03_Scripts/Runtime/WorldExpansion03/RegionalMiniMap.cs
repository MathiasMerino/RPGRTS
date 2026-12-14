using TMPro;
using UnityEngine;
namespace Aethernia
{
    // Lightweight schematic on the EXISTING map button: no camera, world simulation or travel logic.
    public sealed class RegionalMiniMap : MonoBehaviour,UnityEngine.EventSystems.IPointerClickHandler
    {
        DemoFlow flow;
        RectTransform map,heroDot,targetDot;
        TMP_Text label,caption;
        PrototypeState terrainState;int terrainRevision;MiniMapTerrainSnapshot terrain;RectTransform[] buildingDots;
        RectTransform[] tacticalDots;private readonly System.Collections.Generic.List<RtsUnitStatus> units=new(32);private Vector2 shownMin,shownMax;
        RectTransform[] points;
        InteractionPoint[] landmarks;
        float next;
        public static void Attach(DemoFlow flow,DemoWidgets ui,UnityEngine.UI.Button existing)
        {
            if(flow.GetComponent<Chapter01Flow>()==null)return;
            var view=existing.gameObject.AddComponent<RegionalMiniMap>();view.flow=flow;
            var r=(RectTransform)existing.transform;
            r.anchorMin=r.anchorMax=r.pivot=new Vector2(1,1);r.anchoredPosition=new Vector2(-16,-90);r.sizeDelta=new Vector2(280,242);
            Aethernia21Skin.Apply(r);
            var caption=existing.GetComponentInChildren<TMP_Text>();
            caption.rectTransform.anchorMin=caption.rectTransform.anchorMax=caption.rectTransform.pivot=new Vector2(0,1);
            caption.rectTransform.anchoredPosition=new Vector2(12,-214);caption.rectTransform.sizeDelta=new Vector2(256,23);
            view.caption=caption;caption.fontSize=16;caption.text=flow.Session.Mode==PrototypeMode.TurnCombat?"Encuentro táctico":"Mapa · M";
            view.label=ui.Text(r,"Local region","N · ALDEA",12,9,256,22,15);view.label.fontSize=15;view.label.color=ui.Gold;
            view.map=DemoWidgets.Rect(r,"Local orientation",12,38,256,168);
            DemoWidgets.Fill(view.map,new Color(.12f,.145f,.105f),false);
            for(int n=1;n<5;n++){DemoWidgets.Fill(DemoWidgets.Rect(view.map,"Map grid X "+n,n*51.2f,0,1,168),new Color(.22f,.25f,.18f,.5f),false);DemoWidgets.Fill(DemoWidgets.Rect(view.map,"Map grid Z "+n,0,n*33.6f,256,1),new Color(.22f,.25f,.18f,.5f),false);}
            view.terrain=existing.gameObject.AddComponent<MiniMapTerrainSnapshot>();view.terrain.Configure(view.map);
            view.buildingDots=new RectTransform[32];for(int n=0;n<32;n++){view.buildingDots[n]=Dot(view.map,"Owned building "+n,14,new Color(.92f,.71f,.36f));view.buildingDots[n].gameObject.SetActive(false);}
            view.landmarks=Object.FindObjectsByType<InteractionPoint>();
            view.points=new RectTransform[view.landmarks.Length];
            for(int i=0;i<view.points.Length;i++)view.points[i]=Dot(view.map,"Landmark "+i,6,new Color(.67f,.66f,.51f));
            view.targetDot=Dot(view.map,"Current objective",10,new Color(.84f,.69f,.34f));
            view.heroDot=Dot(view.map,"You are here",12,new Color(.96f,.92f,.80f));view.heroDot.GetComponent<UnityEngine.UI.Image>().sprite=TacticalCommandBadge.Icon("approach");view.tacticalDots=new RectTransform[32];for(int n=0;n<32;n++){view.tacticalDots[n]=Dot(view.map,"Tactical unit "+n,6,Color.white);view.tacticalDots[n].gameObject.SetActive(false);}
        }
        public void OnPointerClick(UnityEngine.EventSystems.PointerEventData data)
        {
            if(flow==null||!flow.Director.Rts.Active||data.button!=UnityEngine.EventSystems.PointerEventData.InputButton.Left)return;
            if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(map,data.position,data.pressEventCamera,out var local)||!map.rect.Contains(local))return;
            var at=new Vector3(Mathf.Lerp(shownMin.x,shownMax.x,Mathf.InverseLerp(6,map.rect.width-6,local.x)),0,Mathf.Lerp(shownMin.y,shownMax.y,Mathf.InverseLerp(-map.rect.height+6,-6,local.y)));
            flow.CameraRig.FollowTarget=null;flow.CameraRig.FocusOn(at);
        }
        static RectTransform Dot(Transform parent,string name,float size,Color color)
        {
            var r=DemoWidgets.Rect(parent,name,0,0,size,size);
            r.pivot=new Vector2(.5f,.5f);DemoWidgets.Fill(r,color,false);return r;
        }
        bool Plot(RectTransform dot,Vector3 p,Vector2 min,Vector2 max)
        {
            var x=(p.x-min.x)/(max.x-min.x);var z=(p.z-min.y)/(max.y-min.y);
            var visible=x>=0&&x<=1&&z>=0&&z<=1;
            dot.gameObject.SetActive(visible);
            if(visible)dot.anchoredPosition=new Vector2(Mathf.Lerp(6,map.rect.width-6,x),-Mathf.Lerp(map.rect.height-6,6,z));
            return visible;
        }
        void PlotBuildings(Vector2 min,Vector2 max){for(int i=0;i<flow.Session.State.Buildings.Count&&i<buildingDots.Length;i++){var b=flow.Session.State.Buildings[i];var image=buildingDots[i].GetComponent<UnityEngine.UI.Image>();image.sprite=ProductionUiSkin.Art("Buildings/"+b.Id);image.preserveAspect=true;image.color=image.sprite!=null?Color.white:new Color(.92f,.71f,.36f);Plot(buildingDots[i],b.Position+flow.Director.Construction.PlotOrigin,min,max);}}
        void RenderTerrain(Vector2 min,Vector2 max,string region){if(terrainState!=flow.Session.State){terrainState=flow.Session.State;terrainRevision++;}int levels=0;foreach(var b in flow.Session.State.Buildings)levels+=b.Level;terrain.Refresh(min,max,region+":"+terrainRevision+":"+flow.Session.State.Buildings.Count+":"+levels+":"+flow.Session.State.Kingdom.Level);}
        void LateUpdate()
        {
            if(flow==null||Time.unscaledTime<next)return;next=Time.unscaledTime+.15f;
            var p=flow.Director.Hero.transform.position;
            var land=flow.Session.State.InPlayerSettlement;
            var forest=!land&&p.z>45&&Mathf.Abs(p.x)<25;var ruins=!land&&p.x>45;
            var min=forest?new Vector2(-14,51):land?new Vector2(-226,-18):ruins?new Vector2(65,-12):new Vector2(-56,-24);
            var max=forest?new Vector2(14,79):land?new Vector2(-174,20):ruins?new Vector2(92,12):new Vector2(31,28);
            shownMin=min;shownMax=max;caption.text=flow.Session.Mode==PrototypeMode.TurnCombat?"Encuentro táctico":"Mapa · M";
            label.text="N · "+(forest?"BOSQUE":land?"TU TERRITORIO":ruins?(WorldV10.Instance?.RegionTitle??"RUINAS"):"ALDEA");
            Plot(heroDot,p,min,max);var forward=flow.Director.Hero.transform.forward;heroDot.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(forward.z,forward.x)*Mathf.Rad2Deg);
            var ux=flow.GetComponent<UxExperienceView>();
            if(ux!=null)Plot(targetDot,ux.ObjectivePosition,min,max);
            foreach(var dot in tacticalDots)dot.gameObject.SetActive(false);
            foreach(var dot in buildingDots)dot.gameObject.SetActive(false);
            if(flow.Director.Rts.Active)
            {
                var war=flow.Director.Rts;var centre=war.KingdomDefense?PlayerSettlementTravel.Origin:war.ArenaOffset;
                min=new Vector2(centre.x-23,centre.z-23);max=new Vector2(centre.x+23,centre.z+23);shownMin=min;shownMax=max;
                RenderTerrain(min,max,"rts");PlotBuildings(min,max);label.text="N · CAMPO DE BATALLA";caption.text="Clic para centrar";Plot(heroDot,p,min,max);targetDot.gameObject.SetActive(false);
                foreach(var landmark in points)landmark.gameObject.SetActive(false);
                war.CopyStatus(units);int at=0;
                foreach(var u in units){if(u.Unit==null||u.Health<=0||at>=tacticalDots.Length)continue;var screen=Camera.main.WorldToViewportPoint(u.Unit.transform.position);if(u.Team!=0&&(screen.z<=0||screen.x<0||screen.x>1||screen.y<0||screen.y>1))continue;var dot=tacticalDots[at++];dot.GetComponent<UnityEngine.UI.Image>().color=u.Team==0?(u.Unit.IsSelected?new Color(1,.81f,.4f):new Color(.35f,.73f,.67f)):new Color(.83f,.30f,.23f);Plot(dot,u.Unit.transform.position,min,max);}
                return;
            }
            RenderTerrain(min,max,forest?"forest":land?"land":ruins?"ruins":"village");
            PlotBuildings(min,max);
            for(int i=0;i<landmarks.Length;i++)
            {
                var point=landmarks[i];
                // No hidden loot or enemy positions are disclosed.
                var show=point!=null&&point.gameObject.activeInHierarchy&&
                    (point.ContextAction=="Hablar"||point.ContextAction=="Comerciar"||point.ContextAction=="Viajar");
                if(show)Plot(points[i],point.transform.position,min,max);
                else points[i].gameObject.SetActive(false);
            }
        }
    }
}