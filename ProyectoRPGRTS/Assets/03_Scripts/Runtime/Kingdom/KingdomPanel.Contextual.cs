using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
namespace Aethernia
{
    // Presentation over existing operations. No second economy, roster or persistent selection.
    public sealed partial class KingdomPanel
    {
        private GameObject contextDock,contextActions,strategicRoot;
        private TMP_Text contextName,contextBody,contextHeading,strategicGoal,contextFeedback,defenseRequirements;
        private UnityEngine.UI.Image contextIcon;
        private readonly UnityEngine.UI.Button[] contextButtons=new UnityEngine.UI.Button[7];
        private readonly HudHoverHint[] contextHints=new HudHoverHint[7];
        private readonly Dictionary<string,UnityEngine.UI.Button> contextControls=new();
        private readonly TMP_Text[] strategicValues=new TMP_Text[4];
        private RtsRoleProfile[] contextRoles;
        private float contextNoticeUntil;private int recruitmentPage;private readonly bool[] contextUsed=new bool[7];
        private bool ContextualEnabled=>Rules?.Management08==true&&flow.GetComponent<Chapter01Flow>()!=null;
        public bool ContextualOpen=>contextDock!=null&&contextDock.activeSelf;
        public string ContextDescription=>contextBody!=null?contextBody.text:"";
        public IReadOnlyDictionary<string,UnityEngine.UI.Button> ContextControls=>contextControls;
        private void SetupContextual(DemoWidgets ui,Transform host)
        {
            if(!ContextualEnabled)return;
            var rect=DemoWidgets.Rect(host,"Building selection",0,0,300,156);
            rect.anchorMin=rect.anchorMax=rect.pivot=Vector2.zero;rect.anchoredPosition=new Vector2(16,80);
            contextDock=rect.gameObject;ui.Surface(rect,new Color(.06f,.08f,.09f));
            contextIcon=ProductionUiSkin.Icon(rect,"Building portrait",null,12,14,64);
            contextName=ui.Text(rect,"Selected building name","",88,12,180,52,20,TypographyRole.Heading);
            contextName.color=ProductionUiSkin.Gold;contextName.enableAutoSizing=true;contextName.fontSizeMin=15;contextName.fontSizeMax=20;
            contextBody=ui.Text(rect,"Selected building status","",14,82,272,64,15);
            contextBody.enableAutoSizing=true;contextBody.fontSizeMin=13;contextBody.fontSizeMax=15;
            ui.Button(rect,"Clear building selection","×",270,6,24,24,CloseContextual).GetComponentInChildren<TMP_Text>().fontSize=14;
            var actionRect=DemoWidgets.Rect(host,"Building context actions",0,0,680,156);
            actionRect.anchorMin=actionRect.anchorMax=actionRect.pivot=Vector2.zero;actionRect.anchoredPosition=new Vector2(328,80);
            contextActions=actionRect.gameObject;ui.Surface(actionRect,new Color(.06f,.08f,.09f));
            contextHeading=ui.Text(actionRect,"Context action heading","",12,8,656,24,16);contextHeading.color=ProductionUiSkin.Gold;
            contextFeedback=ui.Text(actionRect,"Context action feedback","",12,138,656,16,13);contextFeedback.color=ProductionUiSkin.Gold;contextFeedback.enableAutoSizing=true;contextFeedback.fontSizeMin=12;contextFeedback.fontSizeMax=13;var feedbackHint=contextFeedback.gameObject.AddComponent<HudHoverHint>();feedbackHint.Flow=flow;contextFeedback.raycastTarget=true;
            defenseRequirements=ui.Text(actionRect,"Defense requirements","",12,98,656,142,15);defenseRequirements.color=ProductionUiSkin.Text;defenseRequirements.gameObject.SetActive(false);
            for(int i=0;i<contextButtons.Length;i++)
            {
                var b=ui.Button(actionRect,"Context action "+i,"",12+(i%3)*222,38+(i/3)*54,212,46,null);
                var t=b.GetComponentInChildren<TMP_Text>();t.enableAutoSizing=true;t.fontSizeMin=12;t.fontSizeMax=16;
                contextButtons[i]=b;contextHints[i]=HudHoverHint.Attach(b,flow);
            }
            contextRoles=Rules.Units.Roles.Concat(Rules.Civilizations.Units.Where(u=>u.Enabled).Select(u=>u.Profile))
                .GroupBy(r=>r.Id).Select(g=>g.First()).ToArray();
            var strategic=DemoWidgets.Rect(window.transform,"Strategic overview",16,60,528,316);strategicRoot=strategic.gameObject;
            var headings=new[]{"POBLACIÓN","PRODUCCIÓN","EJÉRCITO","RESERVAS"};
            for(int i=0;i<4;i++)
            {
                var card=DemoWidgets.Rect(strategic,"Strategic card "+i,(i%2)*270,(i/2)*90,258,80);ui.Surface(card,new Color(.06f,.08f,.09f));
                ui.Text(card,"Strategic label",headings[i],12,8,234,18,13).color=ProductionUiSkin.Gold;
                strategicValues[i]=ui.Text(card,"Strategic amount","",12,29,234,45,17);strategicValues[i].enableAutoSizing=true;strategicValues[i].fontSizeMin=14;strategicValues[i].fontSizeMax=17;
            }
            strategicGoal=ui.Text(strategic,"Strategic objective","",0,190,528,78,17);strategicGoal.enableAutoSizing=true;strategicGoal.fontSizeMin=14;strategicGoal.fontSizeMax=17;
            ui.Text(strategic,"Strategic navigation","Clic: seleccionar · B: construir · Esc: cerrar",0,280,528,25,15).color=ProductionUiSkin.Muted;
            SetupPreparation(ui,host);CloseContextual();strategicRoot.SetActive(false);
        }
        private bool CanManageContext()=>flow.IsPlaying&&State.InPlayerSettlement&&!flow.Session.Paused&&!flow.Director.IsBusy&&
            flow.Session.Mode==PrototypeMode.Exploration&&KingdomOperations.Enabled(State);
        private void OpenBuildingContext(int index)
        {
            if(index<0||index>=State.Buildings.Count)return;
            if(flow.Session.Mode==PrototypeMode.Construction&&!flow.Director.Construction.IsPlacing)flow.Director.Execute("explore");
            if(!CanManageContext())return;
            if(selected!=index){page=0;recruitmentPage=0;actionMessage="";}selected=index;
            if(window.activeSelf){window.SetActive(false);flow.Session.WorldUiOpen=false;}
            flow.ExistingHud.ClosePanels();flow.Director.Hero.Stop();
            contextDock.SetActive(true);contextActions.SetActive(true);DrawBuildingContext();
            if(Building?.Id=="townhall"&&State.Facts.Contains(KingdomEvolutionOps.Brief)&&!State.Facts.Contains(KingdomEvolutionOps.Consult))
            {State.Facts.Add(KingdomEvolutionOps.Consult);flow.Director.Save(flow.SlotPath);}
        }
        public void CloseContextual()
        {
            if(contextDock!=null)contextDock.SetActive(false);if(contextActions!=null)contextActions.SetActive(false);
            
        }
        private void TickContextual()
        {
            if(!ContextualOpen)return;
            if(!CanManageContext()||flow.Session.WorldUiOpen||flow.ExistingHud.CompactView.WindowOpen||flow.ExistingHud.CompactView.HelpOpen)CloseContextual();
        }
        private void ContextAction(int at,string id,string title,Action execute,string hint=null,bool available=true)
        {
            contextUsed[at]=true;var b=contextButtons[at];if(!b.gameObject.activeSelf)b.gameObject.SetActive(true);b.name="Context "+id;b.GetComponentInChildren<TMP_Text>().text=title;
            ProductionUiSkin.Button(b);b.GetComponentInChildren<TMP_Text>().color=ProductionUiSkin.Text;b.interactable=available;b.onClick.RemoveAllListeners();b.onClick.AddListener(()=>{
                if(!ContextualOpen||!CanManageContext())return;execute();
            });
            contextHints[at].Description=hint??title;contextControls[id]=b;
        }
        private void ContextNotice(){contextNoticeUntil=Time.unscaledTime+4;}
        private void DrawBuildingContext()
        {
            if(!ContextualOpen||Building==null)return;var b=Building;var p=Rules.Find(b.Id);if(p==null)return;
            bool defensePage=b.Id=="townhall"&&page==3;
            float dockHeight=defensePage?274:b.Id=="townhall"&&page==0&&b.Level==1?218:156;
            ((RectTransform)contextActions.transform).sizeDelta=new Vector2(680,dockHeight);
            contextFeedback.rectTransform.anchoredPosition=new Vector2(12,-(dockHeight-18));
            defenseRequirements.gameObject.SetActive(defensePage);
            if(defensePage)defenseRequirements.text=DefenseReadiness();
            Array.Clear(contextUsed,0,contextUsed.Length);contextControls.Clear();
            contextIcon.sprite=ProductionUiSkin.Art("Buildings/"+b.Id);contextIcon.enabled=contextIcon.sprite!=null;
            contextName.text=p.Title;contextFeedback.text=Time.unscaledTime<contextNoticeUntil?(actionMessage.Length<=90?actionMessage:"Consulta aquí los requisitos de la acción."): "";contextFeedback.GetComponent<HudHoverHint>().Description=actionMessage;var workers=KingdomOperations.WorkerLimit(b,Rules);var assigned=KingdomOperations.Assigned(State,Index);
            var free=State.Kingdom.Residents.Count(r=>r.Building<0);contextHeading.text="ACCIONES · NIVEL "+b.Level;
            contextBody.text="Nivel "+b.Level+" · "+ProductionAutomation.Status(State,b,Rules)+"\n"+
                (b.Id=="townhall"?"Administración · reino "+State.Kingdom.Level:workers>0?assigned+" / "+workers+" trabajadores · "+CampaignKingdomOperations.Delivery(State,b,Rules)+" / carga":
                 b.Id=="house"?"Vivienda · "+(b.Level==2?Rules.Foundation.ImprovedHousing:Rules.HousingPopulation)+" plazas":
                 b.Id=="warehouse"?SettlementOperations.Capacity(State,Rules)+" máx. por recurso":
                 b.Id=="barracks"?State.Army.Count+" / "+KingdomEvolutionOps.MilitaryLimit(State,Rules)+" soldados · "+State.Kingdom.Training.Count+" en cola":"Estructura del asentamiento");
            if(b.Id=="goldmine")contextBody.text+="\nOro restante: "+GoldMineOperations.Remaining(State,GoldMineOperations.Site(b.Position));
            if(page==1&&b.Id=="barracks")
            {
                int pages=(contextRoles.Length+2)/3;recruitmentPage%=pages;
                contextHeading.text="RECLUTAMIENTO · "+(recruitmentPage+1)+"/"+pages+" · COLA "+State.Kingdom.Training.Count+"/"+Rules.Foundation.MaximumQueue;
                for(int i=0;i<3;i++){int n=recruitmentPage*3+i;if(n>=contextRoles.Length)continue;var role=contextRoles[n];string error=KingdomManagementOperations.RecruitmentError(State,Rules,role.Id);
                    ContextAction(i,"recruit-"+role.Id,role.Title+"\n"+Rules.GoldCost(role.Id)+" oro · "+Rules.FoodCost(role.Id)+" alimento",()=>RecruitFromBuilding(role.Id),
                        error??role.Health+" PV · daño "+role.Damage+" · "+Rules.PopulationCost(role.Id)+" plaza · "+CampaignKingdomOperations.Training(State,Rules)+" s");
                    if(error!=null){var colors=contextButtons[i].colors;colors.normalColor=new Color(.52f,.55f,.55f);colors.highlightedColor=new Color(.72f,.66f,.52f);contextButtons[i].colors=colors;var caption=contextButtons[i].GetComponentInChildren<TMP_Text>();caption.color=ProductionUiSkin.Muted;caption.text="× "+caption.text;}}
                ContextAction(3,"roster-page","Otros perfiles",()=>{recruitmentPage++;Draw();});
                ContextAction(4,"army","Ejército / entrenar",()=>{Close();var group=FindAnyObjectByType<ExpeditionPanel>();group.Open();group.Controls["army-tab"].onClick.Invoke();});
                ContextAction(5,"back","Atrás",()=>{page=0;Draw();});HideUnusedContextActions();return;
            }
            if(page==2&&b.Id=="warehouse")
            {
                contextHeading.text="ALMACÉN · COMERCIO Y RESERVAS";
                if(flow.Front.Refinement11){ContextAction(0,"manual-market","Abrir mercado",OpenManualTrade,"Compra y venta manual; confirma cantidad y precio.");ContextAction(1,"depot","Localizar encargo",()=>{Close();StartCoroutine(LocateDepot());});ContextAction(2,"back","Volver",()=>{page=0;Draw();});HideUnusedContextActions();return;}
                ContextAction(0,"sell-wood","Vender 8 madera\n+6 oro",()=>Sell(true),KingdomManagementOperations.TradeError(State,Rules,true)??"Entrega 8 madera. Intervalo15s; no crea recursos.");
                ContextAction(1,"sell-food","Vender 6 alimento\n+4 oro",()=>Sell(false),KingdomManagementOperations.TradeError(State,Rules,false)??"Conserva la reserva militar; intervalo15s.");
                ContextAction(2,"depot","Localizar encargo",()=>{Close();StartCoroutine(LocateDepot());});
                ContextAction(3,"back","Atrás",()=>{page=0;Draw();});HideUnusedContextActions();return;
            }
            if(page==3&&b.Id=="townhall")
            {
                contextHeading.text="CENTRO · DEFENSA";
                ContextAction(0,"guards","Asignar guardia",()=>{Close();chapter.AssignGuards();},"Asigna tu selección de ejército; sin selección se asignan los soldados vivos. El asalto III exige tres.",State.Army.Count(a=>a.Health>0)>=2);
                ContextAction(1,"defend","Defender Centro",()=>{Close();chapter.BeginDefense();},State.Facts.Contains(WorldCampaignOperations.ConvoyClaimed)?CampaignKingdomOperations.AssaultNextStep(State):"Responde a las señales de invasión y conserva el Centro.",CampaignKingdomOperations.AssaultReady(State)||(State.Facts.Contains(KingdomEvolutionOps.Signals)&&!State.Facts.Contains(KingdomEvolutionOps.DefenseWon)&&KingdomEvolutionOps.Guards(State).Count>=2));
                ContextAction(2,"back","Atrás",()=>{page=0;Draw();});HideUnusedContextActions();return;
            }
            if(page==4&&b.Id=="townhall")
            {
                contextHeading.text="DOCTRINA · "+CampaignKingdomOperations.DoctrineTitle(State);
                ContextAction(0,"economic","Economía\n+1 entrega / +2s recluta",()=>Act(CampaignKingdomOperations.ChooseDoctrine(State,1),"Doctrina económica aplicada."),"Nivel3; primera elección gratis, cambio "+WorldExpansionRules.Shared.DoctrineChangeGold+" oro.");
                ContextAction(1,"military","Militar\n−1 entrega / −2s recluta",()=>Act(CampaignKingdomOperations.ChooseDoctrine(State,2),"Doctrina militar aplicada."),"Nivel3; conserva los costes y reglas actuales.");
                ContextAction(2,"back","Atrás",()=>{page=0;Draw();});HideUnusedContextActions();return;
            }
            if(b.Id=="townhall")
            {
                var cfg=Rules.Foundation;int gold=State.Kingdom.Level==1?cfg.PromotionGold:cfg.LevelThreeGold,wood=State.Kingdom.Level==1?cfg.PromotionWood:cfg.LevelThreeWood,food=State.Kingdom.Level==1?cfg.PromotionFood:cfg.LevelThreeFood;
                ContextAction(0,"promote","Ascender reino\n"+gold+" oro · "+wood+" madera",()=>PromoteRealm(),
                    "Coste: "+gold+" oro / "+wood+" madera / "+food+" alimento.\n"+(State.Kingdom.Level==1?"Centro, Vivienda, "+cfg.PromotionMinimumBuildings+" edificios y "+ProductionAutomation.PromotionRequirement(State,cfg.PromotionProduced)+".":"Defensa informada, Centro2, Cuartel2 y edificios mejorados."),State.Kingdom.Level<3);
                ContextAction(1,"companions","Compañeros",()=>{Close();FindAnyObjectByType<ExpeditionPanel>().Open();});
                ContextAction(2,"expedition","Preparar expedición",OpenPreparation,"Consulta coste, requisitos y grupo antes de confirmar.");
                ContextAction(3,"defense","Defensa",()=>{page=3;Draw();});
                ContextAction(4,"doctrine","Doctrina",()=>{page=4;Draw();});
                if(b.Level==1)ContextAction(6,"upgrade","Mejorar Centro a Nv 2\n"+Rules.UpgradeGold+" oro · "+Rules.UpgradeWood+" madera",()=>UpgradeSelected(),"Mejora el edificio existente; requiere reino nivel 2. Después podrás ascender el reino a nivel 3.");
                ContextAction(5,"administration","Resumen del reino",Open);HideUnusedContextActions();return;
            }
            if(workers>0)
            {
                if(!ProductionAutomation.Enabled(State))ContextAction(0,"production",b.ProductionPaused?"Activar producción":"Pausar producción",()=>Act(SettlementOperations.SetProduction(State,Rules,b,b.ProductionPaused),"Producción actualizada."),"Requiere trabajadores y entrega física. El taller consume alimento.");
                ContextAction(1,"assign","+ Trabajador",()=>Act(KingdomOperations.Assign(State,Rules,Index),"Trabajador asignado."),free+" disponibles · "+assigned+"/"+workers+" asignados",free>0&&assigned<workers&&!ProductionAutomation.Paused(State,b));
                ContextAction(2,"remove","− Trabajador",()=>Act(KingdomOperations.Unassign(State,Index),"Trabajador liberado."),"Libera el puesto, conservando al residente.",assigned>0);
            }
            if(b.Id=="house"&&flow.Front.Refinement11)ContextAction(0,"rest-base","Descansar\n2 alimentos",()=>{Close();flow.GetComponent<CampRestSystem>()?.OpenBase();},"Recuperación completa del grupo superviviente.");
            if(b.Id=="barracks")ContextAction(0,"recruitment","Reclutar",ShowRecruitment,"Oro, alimento y plaza se reservan únicamente al aceptar el entrenamiento.");
            if(b.Id=="warehouse")ContextAction(0,"economy","Comerciar",ShowEconomy,"Vende producción real y localiza contratos.");
            if(b.Id=="smithy")ContextAction(0,"forge","Forja y equipo",()=>{Close();flow.ExistingHud.SelectPage(ExplorationPage.Inventory);},"Usa las recetas existentes desde los servicios del inventario.");
            if(b.Id!="palisade")ContextAction(5,"upgrade","Mejorar edificio\n"+Rules.UpgradeGold+" oro · "+Rules.UpgradeWood+" madera",()=>UpgradeSelected(),"Reino2; mejora individual a nivel2. No sube el nivel del héroe.",b.Level==1);
            HideUnusedContextActions();
        }
        private void HideUnusedContextActions(){for(int i=0;i<contextUsed.Length;i++)if(!contextUsed[i])contextButtons[i].gameObject.SetActive(false);}
        private string DefenseReadiness()
        {
            if(!State.Facts.Contains(WorldCampaignOperations.ConvoyClaimed))
                return "DEFENSA DEL ASENTAMIENTO\nGuardias vivos asignados: "+KingdomEvolutionOps.Guards(State).Count+" / 2\n"+KingdomEvolutionOps.Objective(State);
            var cfg=Rules.Foundation;var centre=State.Buildings.Find(b=>b.Id=="townhall");var barracks=State.Buildings.Find(b=>b.Id=="barracks");
            var text="ASALTO III · DOS OLEADAS\nReino "+State.Kingdom.Level+" / 3 · Empalizada: "+(SettlementOperations.Has(State,"palisade")?"lista":"pendiente")+" · Guardias "+KingdomEvolutionOps.Guards(State).Count+" / 3\n";
            if(State.Kingdom.Level<3)text+="Para ascender: Centro "+(centre?.Level??0)+" / 2 · Cuartel "+(barracks?.Level??0)+" / 2 · Mejoras "+State.Buildings.Count(b=>b.Level>=2)+" / "+cfg.FortressImprovedBuildings+"\nCoste: "+cfg.LevelThreeGold+" oro / "+cfg.LevelThreeWood+" madera / "+cfg.LevelThreeFood+" alimento\n";
            return text+CampaignKingdomOperations.AssaultNextStep(State);
        }
        private void DrawStrategicSummary()
        {
            foreach(Transform child in window.transform)child.gameObject.SetActive(false);
            var rect=(RectTransform)window.transform;rect.sizeDelta=new Vector2(560,396);
            var title=window.transform.Find("Kingdom title");title.gameObject.SetActive(true);
            var titleRect=(RectTransform)title;titleRect.anchoredPosition=new Vector2(18,-12);titleRect.sizeDelta=new Vector2(478,36);
            var text=title.GetComponent<TMP_Text>();text.text="TU REINO · NIVEL "+State.Kingdom.Level;text.fontSize=22;
            var close=window.transform.Find("Close kingdom");close.gameObject.SetActive(true);((RectTransform)close).anchoredPosition=new Vector2(510,-12);((RectTransform)close).sizeDelta=new Vector2(34,30);var closeCaption=close.GetComponentInChildren<TMP_Text>();closeCaption.fontSize=14;closeCaption.rectTransform.offsetMin=new Vector2(2,2);closeCaption.rectTransform.offsetMax=new Vector2(-2,-2);
            strategicRoot.SetActive(true);int assigned=State.Kingdom.Residents.Count(r=>r.Building>=0);
            strategicValues[0].text=SettlementOperations.Population(State,Rules)+" / "+SettlementOperations.PopulationCapacity(State,Rules)+" plazas\n"+(State.Kingdom.Residents.Count-assigned)+" civiles libres";
            strategicValues[1].text=assigned+" trabajadores asignados\n"+State.Demo.Produced+" recursos entregados";
            strategicValues[2].text=State.Army.Count+" / "+KingdomEvolutionOps.MilitaryLimit(State,Rules)+" soldados\n"+State.Kingdom.Training.Count+" en entrenamiento";
            strategicValues[3].text=State.Wood+" madera · "+State.Food+" alimento\n"+SettlementOperations.Capacity(State,Rules)+" máx. por recurso";
            var cfg=Rules.Foundation;
            strategicGoal.text=State.Kingdom.Level==1?"Ascenso: Centro, Vivienda y "+cfg.PromotionMinimumBuildings+" edificios.\n"+ProductionAutomation.PromotionRequirement(State,cfg.PromotionProduced)+" · "+cfg.PromotionGold+" oro / "+cfg.PromotionWood+" madera / "+cfg.PromotionFood+" alimento.\nGestiona el ascenso seleccionando tu Centro.":State.Kingdom.Level==2&&!State.Facts.Contains(KingdomEvolutionOps.FinalReward)?KingdomEvolutionOps.Objective(State):WorldCampaignOperations.Objective(State);
        }
    }
}

