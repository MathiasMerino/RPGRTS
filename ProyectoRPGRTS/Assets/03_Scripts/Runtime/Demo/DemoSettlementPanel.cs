using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Aethernia
{
    public sealed partial class DemoSettlementPanel : MonoBehaviour
    {
        public DemoFlow Flow;
        private RectTransform panel;
        private Button manage,activate,upgrade;
        private TMP_Text selectedLabel,resources,placementText;
        private RectTransform placementHint;
        private WorldConstruction Construction => Flow.Director.Construction;
        private bool AtTerritory => Flow.Session.SettlementTravel?.InTerritory != false;
        private readonly List<Button> recruits=new List<Button>();
        private int selected=-1,lastCount;
        private SettlementRules Rules=>Flow.Session.Settlement;
        private BuildingRecord Selected=>selected>=0&&selected<Flow.Session.State.Buildings.Count?Flow.Session.State.Buildings[selected]:null;
        public bool SelectBuilding(int index){if(index<0||index>=Flow.Session.State.Buildings.Count)return false;selected=index;lastCount=Flow.Session.State.Buildings.Count;return true;}
        private DemoWidgets ui;
        private void Start()
        {
            Construction.BuildingSelected+=OnBuildingSelected;
            ui=Flow.Front.CreateWidgets();var root=Flow.ExistingHud.transform;
            manage=Button(root,"Manage camp","CONSTRUIR · B",0,0,218,Open);
            var access=(RectTransform)manage.transform;
            access.anchorMin=access.anchorMax=access.pivot=new Vector2(1,0);
            access.anchoredPosition=new Vector2(-16,108);
            panel=DemoWidgets.Rect(root,"Settlement management",0,78,760,566);
            panel.anchorMin=panel.anchorMax=panel.pivot=new Vector2(.5f,1);
            panel.anchoredPosition=new Vector2(0,-78);ui.Surface(panel,new Color(.035f,.043f,.046f,.97f));Aethernia21Skin.Apply(panel);Aethernia21Skin.Apply(manage.transform);
            ui.Text(panel,"Camp title",Flow.Session.SettlementTravel != null ? "TU TERRITORIO · CONSTRUCCIÓN" : "CAMPAMENTO · CONSTRUCCIÓN",12,10,736,32,23,TypographyRole.Heading).color=ui.Gold;
            resources=ui.Text(panel,"Resources","",12,42,736,28,16);
            placementHint = DemoWidgets.Rect(root, "Building placement hint", 0, 0, 510, 66);
            placementHint.anchorMin = placementHint.anchorMax = placementHint.pivot = new Vector2(.5f, 1f);
            placementHint.anchoredPosition = new Vector2(0, -90);
            ui.Surface(placementHint, new Color(.035f, .043f, .046f, .95f)).raycastTarget = false;
            placementText = ui.Text(placementHint, "Building placement status", "", 12, 6, 486, 55, 16);
            placementText.alignment = TextAlignmentOptions.Center;
            placementHint.gameObject.SetActive(false);
            CreateCatalog();
            var row=0;
            selectedLabel=ui.Text(panel,"Selected building","",12,390,736,30,16);
            Button(panel,"Next building","Siguiente",12,428,174,()=>{if(Flow.Session.State.Buildings.Count>0)selected=(selected+1)%Flow.Session.State.Buildings.Count;});
            activate=Button(panel,"Toggle production","Activar",198,428,174,()=>ToggleProduction());
            upgrade=Button(panel,"Upgrade building","Mejorar",384,428,174,()=>Improve());
            Button(panel,"Explore","Explorar",570,428,174,()=>Flow.Director.Execute("explore"));
            row=0;foreach(var role in Flow.Director.Rts.DemoRules.Roles)
            {var id=role.Id;recruits.Add(Button(panel,"Recruit "+id,role.Title+(Rules.Units!=null?" "+Rules.GoldCost(id)+"o/2a":""),12+row++*248,476,236,()=>Recruit(id)));}
            ui.Text(panel,"Recruitment rules","Reclutamiento: requiere cuartel · E: gestionar edificio · Esc: cancelar plano",12,524,736,28,15);
        }
        private static string Category(string id)=>id=="townhall"?"ADMIN":id=="house"?"POBLACIÓN":id=="barracks"||id=="palisade"?"MILITAR":"ECONOMÍA";
        private void OnBuildingSelected(int index)=>SelectBuilding(index);
        private void OnDestroy(){if(Flow!=null&&Flow.Director!=null)Construction.BuildingSelected-=OnBuildingSelected;}
        private Button Button(Transform parent,string name,string caption,float x,float y,float width,Action action)
        {var b=ui.Button(parent,name,caption,x,y,width,38,()=>{Flow.Front.Audio?.Play(FeedbackSound.Select,Vector3.zero,true);action();});return b;}
        public void Open()
        {
            if(Flow.Session.Rules.CoreRefine&&Flow.Session.WorldUiOpen)return;
            if(Flow.Session.State.Demo==null||Flow.Session.State.Demo.Chapter<DemoChapter.Settlement)
            {Flow.Session.Say("Construcción: avanza hasta la fundación del campamento.");return;}
            Flow.ExistingHud.ClosePanels();
            if (!Flow.Director.Execute("construct")) return;
        }
        public bool SelectBlueprint(string id)
        {
            if (Flow.Session.Mode != PrototypeMode.Construction) Open();
            if (Flow.Session.Mode != PrototypeMode.Construction || !Construction.SelectBlueprint(id)) return false;
            Flow.Session.Say("Mueve el plano sobre el terreno. Clic izquierdo para construir, Esc para cancelar.");
            return true;
        }
        public bool ToggleProduction()
        {var b=Selected;var success=SettlementOperations.SetProduction(Flow.Session.State,Rules,b,b!=null&&b.ProductionPaused);Flow.Session.Say(success?(b.ProductionPaused?"Producción pausada.":(KingdomOperations.Enabled(Flow.Session.State)?"Instalación activa. Asigna habitantes con K; los recursos llegan tras su entrega.":"Instalación activa: produce en el siguiente ciclo de 10 s.")):"Selecciona una instalación productiva.");return success;}
        public bool Improve()
        {var result=SettlementOperations.Upgrade(Flow.Session.State,Rules,Selected);Flow.Session.Say(result?"Nivel 2: mayor rendimiento/capacidad, misma huella.":"No se puede mejorar: comprueba instalación, nivel y recursos.");return result;}
        public bool Recruit(string role)
        {if(!AtTerritory||Flow.Session.Chapter01?.MayRecruit==false)return false;if(!SettlementOperations.HasPopulationRoom(Flow.Session.State,Rules,role)){Flow.Session.Say("Población al límite. Construye una vivienda.");return false;}if(Rules.Civilizations!=null&&(!Flow.IsPlaying||Flow.Session.Paused||Flow.Director.IsBusy||(Flow.Session.Mode!=PrototypeMode.Exploration&&Flow.Session.Mode!=PrototypeMode.Construction)||(Flow.Session.SettlementTravel==null && Vector3.Distance(Flow.Director.Hero.transform.position,new Vector3(9,0,-10))>=9)))return false;var result=SettlementOperations.Recruit(Flow.Session.State,Rules,role);Flow.Session.Say(result?(KingdomOperations.Enabled(Flow.Session.State)?"Entrenamiento en cola. El cuartel completará la unidad con el tiempo de juego.":"Recluta añadido al ejército persistente. Visita al capitán para desplegarlo."):(Rules.Management08?KingdomManagementOperations.RecruitmentError(Flow.Session.State,Rules,role)??"Reclutamiento no disponible.":"Reclutamiento rechazado: requiere cuartel, recursos y espacio (6)."));return result;}
        private bool WorkbenchReady()=>Flow.IsPlaying&&Flow.Session.Mode==PrototypeMode.Exploration&&!Flow.Session.Paused&&!Flow.Director.IsBusy&&(Flow.Session.State.InPlayerSettlement&&SettlementOperations.Has(Flow.Session.State,"townhall")||Vector3.Distance(Flow.Director.Hero.transform.position,new Vector3(9,0,-10))<9);
        public bool Forge(){var ok=WorkbenchReady()&&EquipmentOperations.Forge(Flow.Session.State);Flow.Session.Say(ok?"Arma de clase forjada: equípala desde Inventario.":"Forja: territorio, taller2 o herrería2,8oro y mineral1.");return ok;}
        public bool BuyVest(){var ok=WorkbenchReady()&&EquipmentOperations.BuyVest(Flow.Session.State);Flow.Session.Say(ok?"Chaleco adquirido; puedes equiparlo.":"Chaleco: territorio, taller o herrería,8oro/4madera y espacio.");return ok;}
        public bool SellItem(string id){var ok=WorkbenchReady()&&EquipmentOperations.Sell(Flow.Session.State,id,Flow.Session.Rules);Flow.Session.Say(ok?"Objeto vendido. Recursos registrados.":"Venta: campamento y pieza sin equipar.");return ok;}
        public bool SellWood(){var ok=WorkbenchReady()&&EquipmentOperations.SellWood(Flow.Session.State);Flow.Session.Say(ok?"Vendiste5madera por5oro. Ingresos del asentamiento disponibles para mejoras.":"Venta de madera: campamento y al menos5madera.");return ok;}
        private void LateUpdate()
        {
            if(panel==null)return;var state=Flow.Session.State;var available=Flow.IsPlaying&&AtTerritory&&state.Demo!=null&&state.Demo.Chapter>=DemoChapter.Settlement&&!Flow.Session.Paused;
            var modal=Flow.Session.Rules.CoreRefine&&Flow.Session.WorldUiOpen||Flow.Front.Presentation!=null&&(Flow.ExistingHud.CompactView.WindowOpen||Flow.ExistingHud.CompactView.HelpOpen);
            manage.gameObject.SetActive(available && !modal && Flow.Session.Mode == PrototypeMode.Exploration);
            var constructing = available && !modal && Flow.Session.Mode == PrototypeMode.Construction;
            var placing = constructing && Construction.IsPlacing;
            panel.gameObject.SetActive(constructing && !placing);
            placementHint.gameObject.SetActive(placing);
            if (placing)
            {
                var selectedPlan = Rules.Find(Construction.SelectedBlueprint);
                placementText.text = $"{Construction.PlacementTitle} · {selectedPlan.Gold} oro / {selectedPlan.Wood} madera\n" +
                    $"{Construction.PlacementStatus} · Clic izq. confirma · Esc cancela";
            }
            if (!panel.gameObject.activeSelf) return;
            UpdateCatalog();
            if(lastCount!=state.Buildings.Count){lastCount=state.Buildings.Count;selected=lastCount-1;}
            resources.text="Oro "+state.Gold+" · Madera "+state.Wood+" · Alimento "+state.Food+" · Cap. "+SettlementOperations.Capacity(state,Rules)+" · Ejército "+state.Army.Count+"/6"+(Rules.Civilizations!=null?" · "+Rules.Civilizations.Culture(state.CultureId)?.Title:"");
            if(Rules.CenterPopulation>0) resources.text=$"Oro {state.Gold}  Madera {state.Wood}  Alimento {state.Food}  Población {SettlementOperations.Population(state,Rules)}/{SettlementOperations.PopulationCapacity(state,Rules)}";
            var b=Selected;selectedLabel.text=b==null?"Ningún edificio seleccionado.":Rules.Find(b.Id).Title+" · "+(Rules.Civilizations?.Culture(b.CultureId)?.Title??"común")+" · nivel "+b.Level+(" · "+ProductionAutomation.Status(state,b,Rules));
            activate.gameObject.SetActive(!ProductionAutomation.Enabled(state));
            activate.interactable=b!=null&&(Rules.Find(b.Id).FoodPerCycle>0||Rules.Find(b.Id).WoodPerCycle>0||Rules.Find(b.Id).GoldPerCycle>0);upgrade.interactable=KingdomOperations.Enabled(state)?KingdomOperations.CanUpgrade(state,Rules,b):b!=null&&Rules.Find(b.Id).Upgradeable&&b.Level==1&&state.Gold>=Rules.UpgradeGold&&state.Wood>=Rules.UpgradeWood;
            activate.GetComponentInChildren<TMP_Text>().text=b!=null&&!b.ProductionPaused?"Pausar":"Activar";
            for(var i=0;i<recruits.Count;i++){if(Flow.Front.Refinement11)recruits[i].gameObject.SetActive(b?.Id=="barracks");var role=Flow.Director.Rts.DemoRules.Roles[i].Id;recruits[i].interactable=(!KingdomOperations.Enabled(state)||KingdomOperations.CanQueue(state,Rules,role))&&Flow.Session.Chapter01?.MayRecruit!=false&&SettlementOperations.Has(state,"barracks")&&state.Gold>=Rules.GoldCost(role)&&state.Food>=Rules.FoodCost(role)&&state.Army.Count<KingdomEvolutionOps.MilitaryLimit(state,Rules)&&SettlementOperations.HasPopulationRoom(state,Rules,role);}
        }
    }
}
