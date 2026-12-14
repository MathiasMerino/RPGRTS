using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Aethernia
{
    public sealed partial class KingdomPanel
    {
        GameObject managementPage;int page;string actionMessage="";TMP_Text serviceText,rosterNote;
        Button productionAction,recruitAction,economyAction,sellWood,sellFood;
        Transform[] administrationChildren;readonly Dictionary<string,Button> recruitment=new();
        public int SelectedBuildingIndex=>Index;
        public string ContextDetails=>ContextualOpen?ContextDescription:details!=null?details.text:"";
        public IReadOnlyDictionary<string,Button> RecruitmentControls=>recruitment;
        public bool UpgradeSelected()
        {
            if(!IsOpen||flow.Session.Paused)return false;
            var ok=SettlementOperations.Upgrade(State,Rules,Building);Act(ok,"Edificio mejorado.");
            if(!ok){actionMessage=State.Kingdom.Level<2?"Requiere reino nivel 2.":KingdomManagementOperations.Missing(State,Rules.UpgradeGold,Rules.UpgradeWood);if(actionMessage.Length==0)actionMessage="Selecciona un edificio de nivel 1 que admita mejora.";flow.Session.Say(actionMessage);Draw();}return ok;
        }
        public void ShowRecruitment(){if(ContextualEnabled&&!ContextualOpen){var index=State.Buildings.FindIndex(b=>b.Id=="barracks");if(index>=0)OpenBuildingContext(index);}page=1;Draw();}
        public void ShowEconomy(){if(ContextualEnabled&&!ContextualOpen){var index=State.Buildings.FindIndex(b=>b.Id=="warehouse");if(index>=0)OpenBuildingContext(index);}page=2;Draw();}
        public bool RecruitFromBuilding(string role)
        {
            if(!IsOpen||!State.InPlayerSettlement||flow.Session.Paused||page!=1)return false;
            var error=KingdomManagementOperations.RecruitmentError(State,Rules,role);
            var ok=error==null&&SettlementOperations.Recruit(State,Rules,role);
            flow.Session.Say(ok?"Entrenamiento iniciado. Oro, alimento y plaza reservados.":error??"Reclutamiento no disponible.");
            actionMessage=flow.Session.LastMessage;ContextNotice();if(ok)flow.Director.Save(flow.SlotPath);Draw();return ok;
        }
        void SetupManagement(DemoWidgets ui,RectTransform rect)
        {
            if(!Rules.Management08)return;
            void Position(Transform t,float y,float h=-1)
            {var r=(RectTransform)t;r.anchoredPosition=new Vector2(r.anchoredPosition.x,-y);if(h>0)r.sizeDelta=new Vector2(r.sizeDelta.x,h);}
            Position(details.transform,156,178);details.fontSize=16;
            foreach(var name in new[]{"Previous building","Next kingdom building","Assign resident","Remove resident","Upgrade kingdom building"})
                Position(rect.Find(name),344);
            foreach(var name in new[]{"Promote kingdom","Kingdom companions","Prepare expedition"})Position(rect.Find(name),392);
            foreach(var name in new[]{"Assign kingdom guards","Defend kingdom centre","Chapter II log"})Position(rect.Find(name),442);
            Position(status.transform,486,107);status.fontSize=14;
            Position(doctrine.transform,602,40);doctrine.fontSize=13;
            Position(rect.Find("Economic doctrine"),650,30);Position(rect.Find("Military doctrine"),650,30);
            foreach(var name in new[]{"Economic doctrine","Military doctrine"})
            {var label=rect.Find(name).GetComponentInChildren<TMP_Text>();label.text=name=="Economic doctrine"?"Economía · +1 entrega / +2 s recluta":"Militar · −1 entrega / −2 s recluta";label.enableAutoSizing=true;label.fontSizeMin=11;label.fontSizeMax=15;label.textWrappingMode=TextWrappingModes.NoWrap;}
            productionAction=ui.Button(rect,"Building production","Activar producción",18,392,238,42,()=>{
                var b=Building;var ok=SettlementOperations.SetProduction(State,Rules,b,b!=null&&b.ProductionPaused);
                Act(ok,b!=null&&b.ProductionPaused?"Producción pausada.":"Producción activa; usa + Trabajador.");
            });
            recruitAction=ui.Button(rect,"Building recruitment","Reclutar unidades",18,392,238,42,ShowRecruitment);
            economyAction=ui.Button(rect,"Building economy","Economía y contratos",18,392,238,42,ShowEconomy);
            administrationChildren=rect.Cast<Transform>().Where(t=>t.name!="Kingdom title"&&t.name!="Close kingdom"&&t!=summary.transform).ToArray();
            var area=DemoWidgets.Rect(rect,"Kingdom services",18,156,724,514);managementPage=area.gameObject;ui.Surface(area,new Color(.035f,.038f,.033f,1));
            ui.Button(area,"Back to building","← Edificio",0,0,150,36,()=>{page=0;Draw();});
            serviceText=ui.Text(area,"Service title","",168,0,550,38,23,TypographyRole.Heading);
            var viewport=DemoWidgets.Rect(area,"Recruitment viewport",0,48,724,365);viewport.gameObject.AddComponent<RectMask2D>();
            var content=DemoWidgets.Rect(viewport,"Recruitment content",0,0,708,760);
            var scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.viewport=viewport;scroll.content=content;scroll.horizontal=false;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=32;
            var roles=Rules.Units.Roles.Concat(Rules.Civilizations.Units.Where(u=>u.Enabled).Select(u=>u.Profile)).GroupBy(r=>r.Id).Select(g=>g.First()).ToArray();
            content.sizeDelta=new Vector2(708,roles.Length*98);
            for(var i=0;i<roles.Length;i++)
            {
                var role=roles[i];var row=DemoWidgets.Rect(content,"Unit "+role.Id,0,i*98,708,94);ui.Surface(row,new Color(.06f,.065f,.055f,1));
                var tactical=Rules.Civilizations.Unit(role.Id)?.TacticalRole??(role.Range>3?"Distancia":role.Id=="brawler"?"Asalto móvil":"Infantería");
                ui.Text(row,"Profile "+role.Id,$"{role.Title} · {tactical}\n{role.Health} PV · daño {role.Damage} · {role.Range:0.#} m · {role.Speed:0.#} m/s\n{Rules.GoldCost(role.Id)} oro / {Rules.FoodCost(role.Id)} alimento · {Rules.PopulationCost(role.Id)} plaza · {CampaignKingdomOperations.Training(State,Rules):0}s",10,5,493,82,16);
                var id=role.Id;recruitment[id]=ui.Button(row,"Recruit context "+id,"Reclutar",520,24,174,42,()=>RecruitFromBuilding(id));
            }
            rosterNote=ui.Text(area,"Recruitment status","",0,424,724,82,16);
            var economy=DemoWidgets.Rect(area,"Economic services",0,48,724,450);
            var text=ui.Text(economy,"Economy detail","",0,0,724,240,17);text.enableAutoSizing=true;text.fontSizeMin=13;text.fontSizeMax=17;
            sellWood=ui.Button(economy,"Sell wood","8 madera → 6 oro",0,256,350,42,()=>Sell(true));
            sellFood=ui.Button(economy,"Sell food","6 alimento → 4 oro",370,256,350,42,()=>Sell(false));
            ui.Button(economy,"Find work depot","Localizar encargo",0,314,350,42,()=>{
                Close();StartCoroutine(LocateDepot());
                flow.Session.Say("Depósito junto al acceso de tu territorio: acércate y pulsa E. "+KingdomManagementOperations.WorkStatus(State));
            });
            ui.Button(economy,"Economic campaign log","Ver misiones",370,314,350,42,()=>{Close();flow.ExistingHud.FindControl("page-overview").onClick.Invoke();});
            managementPage.SetActive(false);
        }
        System.Collections.IEnumerator LocateDepot()
        {
            var previous=flow.CameraRig.FollowTarget;flow.CameraRig.FollowTarget=null;flow.CameraRig.FocusOn(KingdomManagementWorld.DepotPosition);
            yield return new WaitForSecondsRealtime(2.5f);
            if(flow!=null&&flow.CameraRig.FollowTarget==null)flow.CameraRig.FollowTarget=previous;
        }
        void Sell(bool wood)
        {
            if(!IsOpen||flow.Session.Paused)return;
            var error=KingdomManagementOperations.TradeError(State,Rules,wood);
            Act(error==null&&KingdomManagementOperations.Sell(State,Rules,wood),wood?"Venta entregada: +6 oro.":"Venta entregada: +4 oro.");
            if(error!=null)flow.Session.Say(error);actionMessage=error??(wood?"Venta entregada: +6 oro.":"Venta entregada: +4 oro.");ContextNotice();Draw();
        }
        bool DrawManagement()
        {
            if(!Rules.Management08)return false;
            foreach(var t in administrationChildren)t.gameObject.SetActive(page==0);
            managementPage.SetActive(page!=0);if(page==0)return false;
            summary.text=$"Reino {State.Kingdom.Level} · Oro {State.Gold} · Madera {State.Wood} · Alimento {State.Food}\n"+
                $"Población {SettlementOperations.Population(State,Rules)}/{SettlementOperations.PopulationCapacity(State,Rules)} · Ejército {State.Army.Count}/{KingdomEvolutionOps.MilitaryLimit(State,Rules)}\n"+
                $"Cola {State.Kingdom.Training.Count}/{Rules.Foundation.MaximumQueue} · {KingdomManagementOperations.SupplyStatus(State)}";
            var area=managementPage.transform;area.Find("Recruitment viewport").gameObject.SetActive(page==1);area.Find("Economic services").gameObject.SetActive(page==2);rosterNote.gameObject.SetActive(page==1);
            serviceText.text=page==1?"CUARTEL · RECLUTAMIENTO":"ALMACÉN · ECONOMÍA";
            if(page==1)
            {
                var first=State.Kingdom.Training.FirstOrDefault();
                rosterNote.text=first==null?"Sin entrenamientos pendientes. Desplázate para ver los ocho perfiles.":"En curso: "+Rules.Units.Find(first.Role).Title+$" · {first.Remaining:0}s\n"+
                    string.Join(" · ",State.Kingdom.Training.Skip(1).Select(q=>Rules.Units.Find(q.Role).Title));
                rosterNote.text=(actionMessage.Length>0?actionMessage+"\n":"")+rosterNote.text;
                rosterNote.enableAutoSizing=true;rosterNote.fontSizeMin=13;rosterNote.fontSizeMax=16;
                foreach(var pair in recruitment)
                {
                    var error=KingdomManagementOperations.RecruitmentError(State,Rules,pair.Key);
                    // Rejected requests remain clickable so the exact missing resource/prerequisite is explained.
                    pair.Value.interactable=!flow.Session.Paused;
                    pair.Value.GetComponentInChildren<TMP_Text>().text=error==null?"Reclutar":error.StartsWith("Oro:")||error.StartsWith("Alimento:")?"Ver recursos":"Ver requisitos";
                }
            }
            else
            {
                area.Find("Economic services/Economy detail").GetComponent<TMP_Text>().text=
                    $"Capacidad: {SettlementOperations.Capacity(State,Rules)} por recurso · oro separado del almacén.\n"+
                    $"Reserva actual: {State.Wood} madera / {State.Food} alimento.\n"+
                    KingdomManagementOperations.SupplyStatus(State)+"\n"+
                    "Ventas: consumen producción real; intervalo 15 s y reserva de alimento militar protegida.\n"+
                    KingdomManagementOperations.WorkStatus(State)+
                    "\nEl taller consume alimento. Producción pausada o sin trabajadores no genera recursos.\n"+actionMessage;
                sellWood.interactable=sellFood.interactable=!flow.Session.Paused;
            }
            return true;
        }
        void DecorateManagement()
        {
            if(!Rules.Management08)return;
            details.enableAutoSizing=true;details.fontSizeMin=13;details.fontSizeMax=16;status.enableAutoSizing=true;status.fontSizeMin=12;status.fontSizeMax=14;
            var b=Building;var p=b==null?null:Rules.Find(b.Id);
            upgrade.interactable=b!=null&&b.Level==1&&b.Id!="palisade";
            promote.gameObject.SetActive(b?.Id=="townhall");promote.interactable=State.Kingdom.Level<3;
            window.transform.Find("Kingdom companions").GetComponentInChildren<TMP_Text>().text=b?.Id=="barracks"?"Ejército / entrenar":"Compañeros";
            productionAction.gameObject.SetActive(!ProductionAutomation.Enabled(State)&&(b?.Id is "farm" or "workshop"));
            recruitAction.gameObject.SetActive(b?.Id=="barracks");
            economyAction.gameObject.SetActive(b==null||b.Id is "house" or "warehouse" or "palisade");
            if(b==null){details.text="Aún no has construido tu Centro.\nB: coloca edificios. Depósito del acceso: encargos para financiar la fundación.\nEconomía y contratos explica cómo obtener recursos sin recompensas ilimitadas.";return;}
            var function=b.Id switch {"goldmine"=>"Extrae oro de una reserva finita con trabajadores y entrega física.","townhall"=>"Administración, población y ascenso del reino.","house"=>"Alojamiento: amplía plazas de población.","farm"=>"Produce alimento con entrega física al Centro o almacén.","workshop"=>"Produce madera; consume alimento por carga.","warehouse"=>"Almacenamiento, reservas y venta de producción.","barracks"=>"Convierte recursos y población en soldados entrenados.","smithy"=>"Permite comprar protección y, al mejorarla, usar las recetas de forja existentes.",_=>"Protección del asentamiento."};
            var active=State.Kingdom.Residents.Count(r=>r.Building>=0);
            details.text=$"{p.Title} · nivel individual {b.Level}"+(b.Id=="townhall"?$" · visual/reino {State.Kingdom.Level}":b.Id=="barracks"?$" · reino {State.Kingdom.Level}":"")+"\n"+
                function+"\n"+$"Estado: {ProductionAutomation.Status(State,b,Rules)} · habitantes disponibles {State.Kingdom.Residents.Count-active}\n"+
                (KingdomOperations.WorkerLimit(b,Rules)>0?$"Asignados {KingdomOperations.Assigned(State,Index)}/{KingdomOperations.WorkerLimit(b,Rules)} · {CampaignKingdomOperations.Delivery(State,b,Rules)} por entrega · trabajo {Rules.Foundation.WorkSeconds:0}s + trayecto\n":"")+
                (b.Id=="house"?$"Capacidad habitacional: {(b.Level==2?Rules.Foundation.ImprovedHousing:Rules.HousingPopulation)} plazas; residentes y soldados comparten el límite.\n":"")+
                (b.Id=="warehouse"?$"Almacenamiento: {SettlementOperations.Capacity(State,Rules)} por recurso. Usa Economía y contratos para vender excedentes.\n":"")+
                (b.Id=="barracks"?$"Ejército {State.Army.Count}/{KingdomEvolutionOps.MilitaryLimit(State,Rules)} · cola {State.Kingdom.Training.Count}/{Rules.Foundation.MaximumQueue} · {CampaignKingdomOperations.Training(State,Rules):0}s por recluta\n":"")+
                (b.Level==1&&b.Id!="palisade"?$"Mejora: reino 2 · {Rules.UpgradeGold} oro / {Rules.UpgradeWood} madera.":"Mejora individual aplicada o sin mejora adicional.");
            if(b.Id=="townhall")
            {
                var cfg=Rules.Foundation;
                details.text+=State.Kingdom.Level==1?$"\nAscenso del reino: {cfg.PromotionGold} oro / {cfg.PromotionWood} madera / {cfg.PromotionFood} alimento.\nCentro + Vivienda + {cfg.PromotionMinimumBuildings} edificios + {ProductionAutomation.PromotionRequirement(State,cfg.PromotionProduced)}.":State.Kingdom.Level==2?$"\nFortificar reino: {cfg.LevelThreeGold} oro / {cfg.LevelThreeWood} madera / {cfg.LevelThreeFood} alimento; defensa informada y edificios mejorados.":"\nReino fortificado; capacidad militar 8.";
            }
            productionAction.GetComponentInChildren<TMP_Text>().text=b.ProductionPaused?"Activar producción":"Pausar producción";
            status.text=(actionMessage.Length>0?actionMessage+"\n":"")+KingdomManagementOperations.SupplyStatus(State)+"\n"+KingdomManagementOperations.WorkStatus(State)+"\n"+foundation.Journal();
        }
    }
}
