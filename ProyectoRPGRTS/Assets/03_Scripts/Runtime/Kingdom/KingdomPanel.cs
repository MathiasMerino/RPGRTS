using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Aethernia
{
    public sealed partial class KingdomPanel : MonoBehaviour
    {
        private DemoFlow flow;
        private KingdomFoundation foundation;
        private GameObject window;
        private Button open,assign,remove,upgrade,promote,prepare;
        private TMP_Text summary,details,status;
        private int selected;
        private float nextDraw;
        private KingdomEvolutionChapter chapter;
        private Button defend,guards;
        private TMP_Text doctrine;
        public bool PromoteRealm()
        {
            var ok=State.Kingdom.Level==1?KingdomOperations.Promote(State,Rules):KingdomEvolutionOps.Fortify(State,Rules);
            if(ok){flow.Session.Chapter01.NotifyKingdom("¡TU REINO HA PROGRESADO!",State.Kingdom.Level==3?"REINO NIVEL 3 — FORTIFICACIÓN\nEmpalizadas, mando y mayor capacidad militar.":"REINO NIVEL 2 — ASENTAMIENTO");Act(true,"Reino mejorado.");}
            else if(Rules.Management08)
            {
                var cfg=Rules.Foundation;var deficit=State.Kingdom.Level==1?KingdomManagementOperations.Missing(State,cfg.PromotionGold,cfg.PromotionWood,cfg.PromotionFood):KingdomManagementOperations.Missing(State,cfg.LevelThreeGold,cfg.LevelThreeWood,cfg.LevelThreeFood);
                actionMessage=deficit.Length>0?deficit:State.Kingdom.Level==1?$"Requiere Centro, Vivienda, {cfg.PromotionMinimumBuildings} edificios y {ProductionAutomation.PromotionRequirement(State,cfg.PromotionProduced)}.":$"Requiere defensa informada, Centro 2, Cuartel 2 y {cfg.FortressImprovedBuildings} edificios mejorados.";
                flow.Session.Say(actionMessage);ContextNotice();Draw();
            }
            return ok;
        }
        public bool IsOpen => window!=null&&window.activeSelf||ContextualOpen;
        public void Configure(DemoFlow demo,KingdomFoundation owner){flow=demo;foundation=owner;}
        private PrototypeState State=>flow.Session.State;
        private SettlementRules Rules=>flow.Session.Settlement;
        private void Start()
        {
            chapter=GetComponent<KingdomEvolutionChapter>();
            var ui=flow.Front.CreateWidgets();
            var host=flow.ExistingHud.transform;
            open=ui.Button(host,"Open kingdom","Reino · K",0,0,218,38,Open);
            var access=(RectTransform)open.transform;
            access.anchorMin=access.anchorMax=access.pivot=new Vector2(1,0);
            access.anchoredPosition=new Vector2(-16,62);
            Aethernia21Skin.Apply(access);
            var rect=DemoWidgets.Rect(host,"Kingdom administration",0,0,760,690);
            rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,.5f);
            rect.anchoredPosition=Vector2.zero;
            window=rect.gameObject;
            ui.Surface(rect,new Color(.035f,.038f,.033f,.99f));
            ui.Text(rect,"Kingdom title","TU REINO · LA TIERRA PROMETIDA",18,12,660,36,25,TypographyRole.Heading).color=ui.Gold;
            ui.Button(rect,"Close kingdom","×",692,10,50,34,Close);
            summary=ui.Text(rect,"Kingdom resources","",18,58,724,100,18);
            details=ui.Text(rect,"Building details","",18,165,724,123,18);
            status=ui.Text(rect,"Kingdom mission","",18,466,724,118,16);
            ui.Button(rect,"Previous building","<",18,298,52,36,()=>{selected--;Draw();});
            ui.Button(rect,"Next kingdom building","Siguiente",82,298,130,36,()=>{selected++;Draw();});
            assign=ui.Button(rect,"Assign resident","+ Trabajador",226,298,150,36,()=>{Act(KingdomOperations.Assign(State,Rules,Index),"Trabajador asignado.");});
            remove=ui.Button(rect,"Remove resident","− Trabajador",390,298,150,36,()=>{Act(KingdomOperations.Unassign(State,Index),"Trabajador disponible.");});
            upgrade=ui.Button(rect,"Upgrade kingdom building","Mejorar a Nv 2",554,298,188,36,()=>{if(Rules.Management08)UpgradeSelected();else Act(SettlementOperations.Upgrade(State,Rules,Building),"Edificio mejorado a nivel 2.");});
            promote=ui.Button(rect,"Promote kingdom","Ascender reino · Nv 2",18,350,238,42,()=>{
                PromoteRealm();
            });
            ui.Button(rect,"Kingdom companions","Compañeros",272,350,210,42,()=>{var army=Rules.Management08&&Building?.Id=="barracks";Close();var group=FindAnyObjectByType<ExpeditionPanel>();group.Open();if(army)group.Controls["army-tab"].onClick.Invoke();});
            prepare=ui.Button(rect,"Prepare expedition","Preparar expedición",498,350,244,42,OpenPreparation);
            guards=ui.Button(rect,"Assign kingdom guards","Asignar guardia",18,412,238,36,()=>{Close();chapter.AssignGuards();});
            defend=ui.Button(rect,"Defend kingdom centre","Defender Centro",272,412,210,36,()=>{Close();chapter.BeginDefense();});
            ui.Button(rect,"Chapter II log","Registro de campaña",498,412,244,36,()=>{Close();flow.ExistingHud.FindControl("page-overview").onClick.Invoke();});
            doctrine=ui.Text(rect,"Kingdom doctrine","",18,580,724,50,16);doctrine.enableAutoSizing=true;doctrine.fontSizeMin=13;doctrine.fontSizeMax=16;
            ui.Button(rect,"Economic doctrine","Economía: +1 entrega / +2 s recluta",18,636,350,34,()=>Act(CampaignKingdomOperations.ChooseDoctrine(State,1),"Doctrina económica aplicada."));
            ui.Button(rect,"Military doctrine","Militar: -1 entrega / -2 s recluta",382,636,360,34,()=>Act(CampaignKingdomOperations.ChooseDoctrine(State,2),"Doctrina militar aplicada."));
            flow.Director.Construction.BuildingSelected+=SelectWorldBuilding;
            window.SetActive(false);SetupManagement(ui,rect);SetupContextual(ui,host);
        }
        private void SelectWorldBuilding(int index){if(ContextualEnabled){OpenBuildingContext(index);return;}selected=index;page=0;Open();}
        private void OnDestroy(){if(flow!=null&&flow.Director!=null)flow.Director.Construction.BuildingSelected-=SelectWorldBuilding;}
        private int Index=>State.Buildings.Count==0?-1:((selected%State.Buildings.Count)+State.Buildings.Count)%State.Buildings.Count;
        private BuildingRecord Building=>Index<0?null:State.Buildings[Index];
        public void Open()
        {
            if(flow==null||!flow.IsPlaying||!State.InPlayerSettlement||flow.Session.Paused||flow.Director.IsBusy||
                flow.Session.WorldUiOpen||!KingdomOperations.Enabled(State))return;
            if(flow.Session.Mode==PrototypeMode.Construction)flow.Director.Execute("explore");
            if(flow.Session.Mode!=PrototypeMode.Exploration)return;
            CloseContextual();flow.ExistingHud.ClosePanels();flow.Director.Hero.Stop();flow.Session.WorldUiOpen=true;
            if(State.Facts.Contains(KingdomEvolutionOps.Brief)&&!State.Facts.Contains(KingdomEvolutionOps.Consult)){State.Facts.Add(KingdomEvolutionOps.Consult);flow.Director.Save(flow.SlotPath);}
            window.SetActive(true);Draw();
        }
        public void Close()
        {
            ClosePreparation();if(TradeOpen)CloseManualTrade();CloseContextual();if(window==null||!window.activeSelf)return;
            window.SetActive(false);flow.Session.WorldUiOpen=false;
        }
        private void OnDisable(){if(flow!=null)Close();}
        private void Act(bool ok,string message)
        {
            if(!IsOpen||flow.Session.Paused)return;
            flow.Session.Say(ok?message:"Faltan requisitos, plazas o recursos.");
            if(Rules.Management08){actionMessage=flow.Session.LastMessage;ContextNotice();}
            if(ok)flow.Director.Save(flow.SlotPath);
            Draw();
        }
        private void Update()
        {
            if(PreparationOpen){if(UiEscapeRouter.LegacyPressed||!CanManageContext())ClosePreparation();else DrawPreparation();return;}
            if(TradeOpen){if(UiEscapeRouter.LegacyPressed)CloseManualTrade();return;}
            if(window==null)return;
            if(UiEscapeRouter.LegacyPressed)Close();
            if(Keyboard.current?.kKey.wasPressedThisFrame==true&&!UiInputGuard.IsTyping){if(IsOpen)Close();else Open();}
            var available=flow.IsPlaying&&KingdomOperations.Enabled(State)&&State.InPlayerSettlement&&!flow.Session.Paused&&
                !flow.Director.IsBusy&&flow.Session.Mode is PrototypeMode.Exploration or PrototypeMode.Construction;
            open.gameObject.SetActive(available&&!flow.Session.WorldUiOpen&&!flow.Director.Construction.IsPlacing&&
                !flow.ExistingHud.CompactView.WindowOpen&&!flow.ExistingHud.CompactView.HelpOpen);
            if(!available){Close();return;}
            TickContextual();
            if(!IsOpen||Time.unscaledTime<nextDraw)return;
            nextDraw=Time.unscaledTime+.25f;Draw();
        }
        private void Draw()
        {
            if(!IsOpen)return;
            if(ContextualOpen){DrawBuildingContext();return;}
            if(ContextualEnabled){DrawStrategicSummary();return;}
            if(DrawManagement())return;
            var k=State.Kingdom;var cfg=Rules.Foundation;
            doctrine.text=$"Doctrina: {CampaignKingdomOperations.DoctrineTitle(State)} · Nv 3 · primera gratis / cambio {WorldExpansionRules.Shared.DoctrineChangeGold} oro\n"+
                $"Estimación fuera de la base/min: madera {CampaignKingdomOperations.RemotePerMinute(State,Rules,"wood"):0} · alimento {CampaignKingdomOperations.RemotePerMinute(State,Rules,"food"):0}. Dentro depende del trayecto.";
            var working=k.Residents.Count(r=>r.Building>=0);
            summary.text=$"Reino {k.Level} · Héroe Nv {State.HeroLevel} · Oro {State.Gold} · Madera {State.Wood} · Alimento {State.Food}\n"+
                $"Población {SettlementOperations.Population(State,Rules)}/{SettlementOperations.PopulationCapacity(State,Rules)} · Civiles {k.Residents.Count} · Disponibles {k.Residents.Count-working} · Asignados {working}\n"+
                $"Almacén {SettlementOperations.Capacity(State,Rules)} por recurso · Ejército {State.Army.Count}/{KingdomEvolutionOps.MilitaryLimit(State,Rules)} · Entrenamiento {k.Training.Count}/{cfg.MaximumQueue}"+
                (k.Training.Count>0?$" · {k.Training[0].Role} {k.Training[0].Remaining:0}s":"");
            var b=Building;var profile=b==null?null:Rules.Find(b.Id);
            var workers=b==null?0:KingdomOperations.WorkerLimit(b,Rules);
            details.text=b==null?"Construye el Centro del campamento con B para fundar tu reino.":$"{profile.Title} · nivel {b.Level} · {ProductionAutomation.Status(State,b,Rules)}\n"+
                (workers>0?$"Trabajadores {KingdomOperations.Assigned(State,Index)}/{workers} · {(profile.GoldPerCycle>0?"oro":profile.FoodPerCycle>0?"alimento":"madera")} por entrega y trabajador: {CampaignKingdomOperations.Delivery(State,b,Rules)}\n":"")+
                (b.Id=="house"?$"Vivienda: +{(b.Level==2?cfg.ImprovedHousing:Rules.HousingPopulation)} plazas. Nivel 2: +{cfg.ImprovedHousing} plazas.\n":"")+
                (b.Id=="townhall"?$"Centro: +{(k.Level>=3?cfg.FortressCenterPopulation:b.Level==2?cfg.ImprovedCenter:Rules.CenterPopulation)} plazas.\n":"")+
                (profile.Storage>0?$"Almacenamiento adicional: {profile.Storage*b.Level}; nivel 2: {profile.Storage*2}.\n":"")+
                (b.Id=="barracks"?$"Entrenamiento: {CampaignKingdomOperations.Training(State,Rules)} s. Nivel 2: {cfg.ImprovedTrainingSeconds} s.\n":"")+
                (b.Id=="palisade"?"Empalizada defensiva · sin mejora adicional en esta etapa.":b.Level==1?$"Mejora: reino 2 · {Rules.UpgradeGold} oro / {Rules.UpgradeWood} madera.":"Mejora aplicada · módulos medievales reutilizados.");
            assign.interactable=b!=null&&workers>KingdomOperations.Assigned(State,Index)&&!ProductionAutomation.Paused(State,b)&&k.Residents.Any(r=>r.Building<0);
            remove.interactable=b!=null&&KingdomOperations.Assigned(State,Index)>0;
            upgrade.interactable=KingdomOperations.CanUpgrade(State,Rules,b);
            promote.interactable=KingdomOperations.CanPromote(State,Rules)||KingdomEvolutionOps.CanFortify(State,Rules);
            promote.GetComponentInChildren<TMP_Text>().text=State.Kingdom.Level<3?"Ascender reino · Nv "+(State.Kingdom.Level+1):"Fortificación fundada";
            guards.interactable=State.Army.Count(a=>a.Health>0)>=2;
            defend.interactable=CampaignKingdomOperations.AssaultReady(State)||(State.Facts.Contains(KingdomEvolutionOps.Signals)&&!State.Facts.Contains(KingdomEvolutionOps.DefenseWon)&&KingdomEvolutionOps.Guards(State).Count>=2);
            prepare.interactable=flow.Session.Chapter01.IsComplete&&(!State.Facts.Contains(KingdomOperations.Supplies)||State.Facts.Contains(KingdomOperations.Reward)&&!State.Facts.Contains(State.Facts.Contains(KingdomEvolutionOps.DefenseReported)?KingdomEvolutionOps.EchoSupplies:KingdomEvolutionOps.Supplies));
            status.text=(k.Level==1?$"Ascenso: Centro + Vivienda + {cfg.PromotionMinimumBuildings} edificios + {ProductionAutomation.PromotionRequirement(State,cfg.PromotionProduced)}.\nCoste: {cfg.PromotionGold} oro / {cfg.PromotionWood} madera / {cfg.PromotionFood} alimento.\n":
                $"Fortificación: defensa informada, Centro 2, Cuartel 2 y {cfg.FortressImprovedBuildings} edificios mejorados. Coste {cfg.LevelThreeGold} oro / {cfg.LevelThreeWood} madera / {cfg.LevelThreeFood} alimento.\n")+
                foundation.Journal()+"\nB: construir y activar producción · K: administración · Esc: cerrar.";
            DecorateManagement();
        }
    }
}
