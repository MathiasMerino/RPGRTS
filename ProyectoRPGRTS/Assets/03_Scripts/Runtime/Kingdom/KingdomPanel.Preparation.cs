using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Aethernia
{
    public sealed partial class KingdomPanel
    {
        private GameObject preparation;
        private TMP_Text preparationSummary,preparationProblem;
        public Button PreparationConfirm {get;private set;}
        public bool PreparationOpen=>preparation!=null&&preparation.activeSelf;
        private bool LaterExpedition=>State.Facts.Contains(KingdomOperations.Reward);
        private int PreparationCost=>LaterExpedition?Rules.Foundation.ChapterSupplies:Rules.Foundation.ExpeditionFood;
        public string PreparationError
        {
            get
            {
                if(!State.InPlayerSettlement||!SettlementOperations.Has(State,"townhall"))return "Visita el Centro de tu campamento.";
                if(!flow.Session.Chapter01.IsComplete)return "Completa el Capítulo I y reabre el molino.";
                if(LaterExpedition)return KingdomEvolutionOps.PreparationError(State,Rules,State.Facts.Contains(KingdomEvolutionOps.DefenseReported));
                if(State.Facts.Contains(KingdomOperations.Supplies))return "Esta expedición ya tiene suministros.";
                if(!State.Companions.Any(c=>c.SpecialId==KingdomOperations.CompanionId&&c.InParty&&c.Health>0))return "Selecciona a Ilan vivo en Compañeros; descansa antes si está herido de gravedad.";
                return State.Food<PreparationCost?"Faltan alimentos: necesitas "+PreparationCost+" y tienes "+State.Food+".":null;
            }
        }
        private void SetupPreparation(DemoWidgets ui,Transform host)
        {
            var rect=DemoWidgets.Rect(host,"Expedition preparation",320,130,640,440);preparation=rect.gameObject;
            ui.Surface(rect,new Color(.045f,.055f,.055f));
            ui.Text(rect,"Preparation title","PREPARAR EXPEDICIÓN",24,22,592,44,27,TypographyRole.Heading).color=ProductionUiSkin.Gold;
            preparationSummary=ui.Text(rect,"Preparation summary","",24,84,592,114,20);
            preparationProblem=ui.Text(rect,"Preparation requirements","",24,212,592,82,19);
            PreparationConfirm=ui.Button(rect,"Confirm supplies","Confirmar suministros",24,312,284,46,()=>ConfirmPreparation());
            ui.Button(rect,"Choose expedition group","Elegir compañeros",332,312,284,46,ChoosePreparationParty);
            ui.Button(rect,"Cancel supplies","Cancelar · Esc",24,380,592,40,ClosePreparation);preparation.SetActive(false);
        }
        private void ChoosePreparationParty(){var party=UnityEngine.Object.FindAnyObjectByType<ExpeditionPanel>();if(party==null)return;ClosePreparation();party.Closed-=ReturnToPreparation;party.Closed+=ReturnToPreparation;party.Open();}
        private void ReturnToPreparation(){var party=UnityEngine.Object.FindAnyObjectByType<ExpeditionPanel>();if(party!=null)party.Closed-=ReturnToPreparation;if(flow.IsPlaying&&flow.Front.Screen==DemoScreen.None&&CanManageContext())OpenPreparation();}
        public void OpenPreparation()
        {
            // Earlier scenes have no contextual dock or confirmation view; keep their native action.
            if(!ContextualEnabled)
            {Close();if(LaterExpedition)chapter.PrepareNext();else foundation.Prepare();return;}
            if(preparation==null||!CanManageContext())return;
            Close();flow.ExistingHud.ClosePanels();flow.Director.Hero.Stop();flow.Session.WorldUiOpen=true;
            preparation.SetActive(true);preparation.transform.SetAsLastSibling();DrawPreparation();
        }
        private void DrawPreparation()
        {
            var group=State.Companions.Where(c=>c.InParty).ToArray();
            preparationSummary.text="CENTRO DEL CAMPAMENTO\nCoste: "+PreparationCost+" alimentos · Disponibles: "+State.Food+
                "\nGrupo: "+(group.Length==0?"sin compañeros":string.Join(", ",group.Select(c=>c.DisplayName+(c.Health>0?" · "+c.Health+" PV":" · incapacitado"))));
            var error=PreparationError;preparationProblem.text=error??"Requisitos completos. Solo se descontará el alimento al confirmar; cancelar no tiene coste.";
            preparationProblem.color=error==null?ProductionUiSkin.Text:new Color(.95f,.69f,.4f);
            PreparationConfirm.interactable=error==null;
        }
        public bool ConfirmPreparation()
        {
            if(!PreparationOpen||!CanManageContext())return false;
            var error=PreparationError;if(error!=null){flow.Session.Say(error);DrawPreparation();return false;}
            bool later=LaterExpedition;ClosePreparation();
            return later?chapter.PrepareNext():foundation.Prepare();
        }
        public void ClosePreparation()
        {if(!PreparationOpen)return;preparation.SetActive(false);flow.Session.WorldUiOpen=false;}
    }
}
