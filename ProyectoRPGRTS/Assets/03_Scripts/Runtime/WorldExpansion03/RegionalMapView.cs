using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
namespace Aethernia
{
    public sealed class RegionalMapView:MonoBehaviour
    {
        private DemoFlow flow;private DungeonExpedition dungeon;private GameObject panel;private Button open;private TMP_Text status;
        public bool IsOpen=>panel!=null&&panel.activeSelf;
        public void Configure(DemoFlow value){flow=value;dungeon=FindAnyObjectByType<DungeonExpedition>();}
        private void Start()
        {
            var ui=flow.Front.CreateWidgets();var host=flow.ExistingHud.transform;
            open=ui.Button(host,"Open regional map","Mapa · M",990,610,132,38,Open);
            RegionalMiniMap.Attach(flow,ui,open);
            var r=DemoWidgets.Rect(host,"Regional map",0,0,680,360);r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=Vector2.zero;
            panel=r.gameObject;ui.Surface(r,new Color(.035f,.038f,.033f,.99f));
            ui.Text(r,"Regional map title","RUTAS DE LA FRONTERA",18,12,560,36,25,TypographyRole.Heading).color=ui.Gold;
            ui.Button(r,"Close map","×",612,12,50,34,Close);
            ui.Text(r,"Actual regions","Tres regiones existentes · viaja desde sus accesos físicos",18,58,642,30,17);
            var ids=new[]{"settlement","village","ruins"};var titles=new[]{"TIERRA PROMETIDA","ALDEA DE FRONTERA","RUINAS DEL UMBRAL"};
            var descriptions=new[]{"Tu reino · K y B\nProducción, tropas y defensa","Explorador y comercio\nCampamento abandonado","Convoy, santuario y guardián\nPeligro táctico · descanso"};
            for(var i=0;i<ids.Length;i++)
            {
                var id=ids[i];var x=18+i*220;
                ui.Text(r,"Region "+id,titles[i],x,112,202,30,18,TypographyRole.Heading);
                ui.Text(r,"Region description "+id,descriptions[i],x,152,202,84,16);
                ui.Button(r,"Travel "+id,"Acceso / viajar",x,246,202,38,()=>Travel(id));
            }
            status=ui.Text(r,"Map route status","",18,302,642,44,17);status.enableAutoSizing=true;status.fontSizeMin=13;status.fontSizeMax=17;
            panel.SetActive(false);
        }
        private bool Ready()=>flow!=null&&flow.IsPlaying&&!flow.Session.Paused&&!flow.Director.IsBusy&&
            flow.Session.Mode==PrototypeMode.Exploration&&KingdomOperations.Enabled(flow.Session.State);
        public void Open()
        {
            if(!Ready()||flow.Session.WorldUiOpen)return;
            flow.ExistingHud.ClosePanels();flow.Director.Hero.Stop();flow.Session.WorldUiOpen=true;panel.SetActive(true);panel.transform.SetAsLastSibling();
            if(WorldCampaignOperations.Has(flow.Session.State,WorldCampaignOperations.Intro)&&WorldCampaignOperations.Add(flow.Session.State,WorldCampaignOperations.Map))flow.Director.Save(flow.SlotPath);
            Draw();
        }
        public void Close(){if(!IsOpen)return;panel.SetActive(false);flow.Session.WorldUiOpen=false;}
        public bool Travel(string destination)
        {
            if(!IsOpen||!Ready())return false;
            var s=flow.Session.State;var p=flow.Director.Hero.transform.position;var land=flow.Session.SettlementTravel;
            var here=s.InPlayerSettlement?"settlement":dungeon.Inside?"ruins":"village";
            if(destination==here){status.text="Ya estás en esta región.";return false;}
            bool Near(Vector3 at)=>Vector3.Distance(p,at)<4;
            if(here=="settlement"&&destination=="village"&&Near(PlayerSettlementTravel.Entry))
            {Close();return land.BeginTravel(false);}
            if(here=="village"&&destination=="settlement"&&Near(land.VillageGatePosition))
            {Close();return land.BeginTravel(true);}
            if(here=="village"&&destination=="ruins"&&Near(dungeon.SurfaceReturn))
            {Close();return dungeon.Travel(true);}
            if(here=="ruins"&&destination=="village"&&Near(new Vector3(71,0,-4)))
            {Close();return dungeon.Travel(false);}
            status.text=here=="settlement"?"Camina al acceso occidental de tu reino. No hay viaje directo de reino a ruinas.":
                here=="ruins"?"Camina a la salida occidental de las Ruinas.":"Acércate al acceso del reino o a la entrada de las Ruinas junto al explorador.";
            return false;
        }
        private void Draw()
        {
            var s=flow.Session.State;status.text="Aquí: "+(s.InPlayerSettlement?"Tierra Prometida":dungeon.Inside?"Ruinas del Umbral":"Aldea de frontera")+
                (s.Facts.Contains(PlayerSettlementTravel.Discovered)?" · Reino descubierto":" · Reino bloqueado: completa el Capítulo I");
        }
        private void Update()
        {
            if(panel==null)return;
            if(UiEscapeRouter.LegacyPressed)Close();
            if(Keyboard.current?.mKey.wasPressedThisFrame==true&&!UiInputGuard.IsTyping){if(IsOpen)Close();else Open();}
            var tactical=flow.IsPlaying&&!flow.Session.Paused&&(flow.Session.Mode==PrototypeMode.Rts||flow.Session.Mode==PrototypeMode.TurnCombat);open.interactable=!tactical;
            open.gameObject.SetActive((Ready()||tactical)&&!flow.Session.WorldUiOpen&&!flow.ExistingHud.CompactView.WindowOpen&&!flow.ExistingHud.CompactView.HelpOpen);
            if(IsOpen&&!Ready())Close();
        }
        private void OnDisable(){if(flow!=null)Close();}
    }
}
