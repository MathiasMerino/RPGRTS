using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Aethernia
{
    public sealed partial class ExpeditionPanel
    {
        private GameObject companionCards;
        private readonly TMP_Text[] cardTitles=new TMP_Text[3],cardStats=new TMP_Text[3];
        private readonly UnityEngine.UI.Image[] cardFaces=new UnityEngine.UI.Image[3];
        private Button regroup;
        private void BuildRefinementCompanions(Transform parent)
        {
            if(!Flow.Front.Refinement11)return;
            var root=DemoWidgets.Rect(parent,"Companion cards",16,102,848,210);companionCards=root.gameObject;
            for(int i=0;i<3;i++)
            {
                var card=DemoWidgets.Rect(root,"Companion card "+i,i*284,0,272,210);
                ui.Surface(card,new Color(.07f,.08f,.075f,1));
                cardFaces[i]=ProductionUiSkin.Icon(card,"Portrait",null,10,12,52);
                cardTitles[i]=ui.Text(card,"Name","",72,10,190,54,19);cardTitles[i].color=ui.Gold;
                cardStats[i]=ui.Text(card,"Attributes","",12,74,248,126,16);
            }
            regroup=Add(parent,"regroup-v11","Reunir grupo",704,52,160,()=>
            {Close();Flow.Session.Say(Party.Regroup(Flow.Director.Hero.transform.position)?"Grupo reunido: siguiendo al héroe.":"Busca suelo libre para reunir al grupo.");});
        }
        private void RefreshRefinementCompanions()
        {
            if(companionCards==null)return;bool show=tab==0;var s=Flow.Session.State;
            companionCards.SetActive(show);regroup.gameObject.SetActive(show);
            if(!show)return;summary.gameObject.SetActive(false);controls["rest"].gameObject.SetActive(false);
            regroup.interactable=s.Companions.Any(c=>c.InParty&&c.Health>0)&&!Flow.Director.IsBusy;
            for(int i=0;i<3;i++)
            {
                var c=i<s.Companions.Count?s.Companions[i]:null;var toggle=controls["toggle-party-"+i];
                toggle.GetComponentInChildren<TMP_Text>().text=c==null?"Plaza libre":c.InParty?"Enviar a reserva":"Incorporar al grupo";
                if(c==null){cardFaces[i].enabled=false;cardTitles[i].text="Plaza libre";cardStats[i].text=s.Companions.Count==0?"Habla con Tarek tras el molino para incorporar a Ilan.\n\nOrganiza el grupo en tu territorio.":"Sin compañero asignado.\n\nBusca aliados en la campaña.\nGestiona reservas aquí.";continue;}
                var role=Party.Roles.Find(c.Role);var profile=TroopProgression.Profile(c,role);
                var art=ProductionUiSkin.Head(c.RaceId,role.VisualClass)??Flow.Front.Presentation?.Find(role.VisualClass)?.Portrait;
                cardFaces[i].sprite=art;cardFaces[i].enabled=art!=null;cardFaces[i].color=c.Health>0?Color.white:Color.gray;
                cardTitles[i].text=(string.IsNullOrEmpty(c.DisplayName)?profile.Title:c.DisplayName)+"\n"+profile.Title+" · Nv "+c.Level;
                var state=s.Facts.Contains("v11:dead:"+c.Id)?"Fallecido":c.Health<=0?"Necesita descanso":c.InParty?"En el grupo":"En reserva";
                cardStats[i].text=c.Health+" / "+profile.Health+" PV · "+state+"\nDaño "+profile.Damage+" · alcance "+profile.Range+" m\n"+PartyWorld.Tactic(c)+" · "+PartyWorld.Ability(c)+"\nArma: "+(ItemCatalog.Find(c.MainWeapon)?.Title??"de su clase")+"\nProtección: "+(ItemCatalog.Find(c.BodyArmour)?.Title??"de su clase");
            }
        }
    }
}
