using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
namespace Aethernia
{
    public sealed class WorldExpansionChapter:MonoBehaviour
    {
        public const string ScoutId="wge03-scout",CampId="wge03-camp",ConvoyId="wge03-convoy",ShrineId="wge03-shrine",
            CacheId="wge03-cache",ThreatId="wge03-threat";
        private DemoFlow flow;private WorldExploration world;private PartyWorld party;private DungeonExpedition dungeon;
        private readonly Dictionary<string,InteractionPoint> points=new();private float next;
        public IReadOnlyDictionary<string,InteractionPoint> Points=>points;
        private PrototypeState State=>flow.Session.State;
        public void Configure(DemoFlow value)
        {
            flow=value;world=flow.GetComponent<WorldExploration>();party=FindAnyObjectByType<PartyWorld>();dungeon=FindAnyObjectByType<DungeonExpedition>();
            flow.Session.AdditionalInteraction+=Interact;
            var brain=gameObject.AddComponent<FrontierThreatBrain>();
            brain.Configure(flow,CampaignEncounterKind.Mixed,new Vector3(87,0,-2),
                ()=>flow.IsPlaying&&dungeon.Inside&&WorldCampaignOperations.CanStartThreat(State)&&
                    State.Facts.Contains("wge03:threat-active:"+(State.Campaign03.ThreatRuns+1)),
                ()=>!flow.IsPlaying||!WorldCampaignOperations.CanStartThreat(State),
                ()=>Ready()&&dungeon.BeginCampaignEncounter(WorldCampaignOperations.ThreatFact(State),new Vector3(86,0,0),CampaignEncounterKind.Mixed));
        }
        private void OnDestroy(){if(flow!=null)flow.Session.AdditionalInteraction-=Interact;}
        private bool Ready()=>flow.IsPlaying&&KingdomOperations.Enabled(State)&&!flow.Session.Paused&&!flow.Director.IsBusy&&
            flow.Session.Mode==PrototypeMode.Exploration&&!flow.Session.WorldUiOpen;
        public Vector3 TargetPosition
        {
            get{
                if(WorldCampaignOperations.Has(State,WorldCampaignOperations.Done)&&GetComponent<MasterCampaignArc>() is MasterCampaignArc arc)return arc.TargetPosition;
                if(WorldCampaignOperations.Has(State,WorldCampaignOperations.ConvoyClaimed)&&!WorldCampaignOperations.Has(State,WorldCampaignOperations.AssaultWon))
                    return PlayerSettlementTravel.Origin+(State.Buildings.Find(b=>b.Id=="townhall")?.Position??Vector3.zero);
                var id=!WorldCampaignOperations.Has(State,WorldCampaignOperations.Intro)?ScoutId:
                    !WorldCampaignOperations.Has(State,WorldCampaignOperations.ScoutReward)?
                        WorldCampaignOperations.Has(State,WorldCampaignOperations.Supplies)&&!WorldCampaignOperations.Has(State,WorldCampaignOperations.Camp)?CampId:ScoutId:
                    !WorldCampaignOperations.Has(State,WorldCampaignOperations.Convoy)?ScoutId:
                    !WorldCampaignOperations.Has(State,WorldCampaignOperations.ConvoyClaimed)?ConvoyId:ShrineId;
                if(WorldCampaignOperations.Has(State,WorldCampaignOperations.ConvoyClaimed)&&
                    (!WorldCampaignOperations.Has(State,WorldCampaignOperations.BossSupplies)||WorldCampaignOperations.Has(State,WorldCampaignOperations.BossFight)))
                    return PlayerSettlementTravel.Origin+new Vector3(-18,0,-5);
                return points.TryGetValue(id,out var p)?p.transform.position:new Vector3(8,0,-12);
            }
        }
        private void Update()
        {
            if(flow==null||Time.unscaledTime<next)return;next=Time.unscaledTime+.5f;
            var visible=flow.IsPlaying&&KingdomOperations.Enabled(State)&&WorldCampaignOperations.Has(State,KingdomEvolutionOps.FinalReward);
            if(visible&&points.Count==0)CreatePoints();
            foreach(var p in points.Values)if(p!=null)
                p.gameObject.SetActive(visible&&(p.FactId==ScoutId||p.FactId==CampId?!State.InPlayerSettlement&&!dungeon.Inside:dungeon.Inside));
        }
        private void CreatePoints()
        {
            Create(ScoutId,"Explorador de frontera · E",new Vector3(8,0,-12),true);
            Create(CampId,"Campamento abandonado · E",new Vector3(14,0,7));
            Create(ConvoyId,"Restos del convoy · E",new Vector3(75,0,-3));
            Create(ShrineId,"Santuario del Umbral · E",new Vector3(85,0,3));
            Create(CacheId,"Reserva de exploración · E",new Vector3(73,0,4));
            Create(ThreatId,"Paso vigilado · E",new Vector3(88,0,-3));
        }
        private void Create(string id,string title,Vector3 request,bool npc=false)
        {
            if(!NavMesh.SamplePosition(request,out var at,1,NavMesh.AllAreas))return;
            var root=new GameObject(title);root.transform.SetParent(transform,false);root.transform.position=at.position;
            if(npc)
            {
                var actor=Instantiate(flow.Director.Rts.UnitTemplate,at.position,Quaternion.identity).GetComponent<ExplorationUnit>();
                actor.transform.SetParent(root.transform,true);actor.name="Explorador · representación reutilizada";actor.Stop();actor.Agent.enabled=false;
                SupportVisualFactory.Attach(actor,flow.Director.Rts.DemoRules.Find("archer"),flow.Front.Catalog,
                    FindAnyObjectByType<CombatFeedbackPresenter>()?.SharedEffectMaterial,null,out _);
                foreach(var c in actor.GetComponentsInChildren<Collider>())c.enabled=false;
            }
            else if(KingdomVisualLibrary.Shared?.Clue!=null)
            {
                var prop=Instantiate(KingdomVisualLibrary.Shared.Clue,root.transform,false);
                foreach(var c in prop.GetComponentsInChildren<Collider>())c.enabled=false;
            }
            var sphere=root.AddComponent<SphereCollider>();sphere.isTrigger=true;sphere.center=Vector3.up*.6f;sphere.radius=.55f;
            var point=root.AddComponent<InteractionPoint>();point.Configure(id,title);points.Add(id,point);
        }
        private bool? Interact(string id,string title)
        {
            if(!points.TryGetValue(id,out var point))return null;
            if(!Ready()||!point.gameObject.activeInHierarchy||Vector3.Distance(flow.Director.Hero.transform.position,point.transform.position)>point.Reach)return false;
            if(id==ScoutId)return TalkScout(point);
            if(id==CampId)return Show(point,"Huellas en el campamento","Las marcas se dirigen a las Ruinas. No hay supervivientes aquí. Registra el lugar y vuelve al explorador.",
                "Registrar campamento",()=>Apply(()=>WorldCampaignOperations.InvestigateCamp(State)));
            if(id==CacheId)return Show(point,"Reserva de exploración",WorldCampaignOperations.Has(State,"wge03:resource-cache")?"La reserva ya fue recogida.":"Unas provisiones protegidas de la lluvia. +5 madera y +2 alimento, una sola vez.",
                WorldCampaignOperations.Has(State,"wge03:resource-cache")?null:"Recuperar reserva",()=>Apply(()=>WorldCampaignOperations.Cache(State,flow.Session.Settlement)));
            if(id==ConvoyId)
            {
                if(!WorldCampaignOperations.Has(State,WorldCampaignOperations.Convoy))return Show(point,"Convoy perdido","Acepta el encargo con el explorador de la aldea.",null,null);
                if(!WorldCampaignOperations.Has(State,WorldCampaignOperations.Clue))return Show(point,"Restos del convoy","Huellas y flechas señalan una emboscada. Un resistente y un arquero vigilan el paso.",
                    "Investigar huellas",()=>Apply(()=>WorldCampaignOperations.InvestigateConvoy(State)));
                if(!WorldCampaignOperations.Has(State,WorldCampaignOperations.ConvoyFight))return Show(point,"Despejar el convoy","El resistente prepara sus golpes; el arquero trata de mantener distancia. Organiza a tus compañeros.",
                    "Entrar en combate",()=>BeginConvoy());
                if(!WorldCampaignOperations.Has(State,WorldCampaignOperations.ConvoyClaimed))return world.ShowConvoyChoice(point,
                    ()=>Apply(()=>WorldCampaignOperations.ChooseConvoy(State,flow.Session.Settlement,"aid"),WorldCampaignOperations.ConvoyClaimed),
                    ()=>Apply(()=>WorldCampaignOperations.ChooseConvoy(State,flow.Session.Settlement,"keep"),WorldCampaignOperations.ConvoyClaimed));
                return Show(point,"Convoy resuelto","Elección guardada: "+(State.Campaign03.ConvoyChoice=="aid"?"ayudar a todos.":"guardar parte de la carga.")+" Regresa a tu reino.",null,null);
            }
            if(id==ShrineId)
            {
                if(!WorldCampaignOperations.Has(State,WorldCampaignOperations.BossSupplies))return Show(point,"Santuario cerrado","Resuelve el asalto y prepara la expedición en el enlace de tu reino.",null,null);
                if(!WorldCampaignOperations.Has(State,WorldCampaignOperations.Shrine))return Show(point,"Señales del Guardián","La energía se concentra en círculos fijos. Cuando aparezca la señal, conserva movimiento para abandonarla.",
                    "Estudiar el santuario",()=>Apply(()=>WorldCampaignOperations.InvestigateShrine(State)));
                if(!WorldCampaignOperations.Has(State,WorldCampaignOperations.BossFight))return Show(point,"El Guardián del Umbral","Señala un área antes de descargar su golpe. A media salud cambia de fase. Usa vendas, guardia y tus nuevas habilidades.",
                    "Enfrentar al Guardián",()=>BeginGuardian());
                return Show(point,"Santuario despejado","Vuelve al enlace de tu reino para cerrar el capítulo y recoger el equipo.",null,null);
            }
            if(id==ThreatId)
            {
                if(WorldCampaignOperations.Has(State,WorldCampaignOperations.ThreatFact(State)))return Show(point,"Paso despejado","Recupera la recompensa por la amenaza localizada.",
                    "Recoger recompensa",()=>Apply(()=>WorldCampaignOperations.ClaimThreat(State,flow.Session.Settlement)));
                var available=WorldCampaignOperations.CanStartThreat(State);
                return Show(point,"Amenaza localizada",$"Actividad opcional: {State.Campaign03.ThreatRuns}/3 completadas. Espera restante: {Mathf.Max(0,State.Campaign03.NextThreatAt-State.WorldSeconds):0} s de juego.",
                    available?"Rastrear la amenaza":null,()=>Apply(()=>WorldCampaignOperations.Add(State,"wge03:threat-active:"+(State.Campaign03.ThreatRuns+1))));
            }
            return false;
        }
        public bool TalkScout(InteractionPoint point)
        {
            if(!Ready())return false;
            if(!WorldCampaignOperations.Has(State,WorldCampaignOperations.Intro))return Show(point,"El mensaje del explorador",
                "Un convoy no ha llegado. Revisa el mapa regional, elige compañía y prepara 3 alimentos. Primero registra el campamento abandonado al este. Conserva el mensaje hasta informar de lo que encuentres.\n\nEl mensaje usa la bolsa de misión. Objetos: "+WorldOperations.InventoryUsed(State)+" / "+WorldOperations.InventoryCapacity+".",
                WorldOperations.CanAdd(State,"frontier-dispatch",1)?"Recibir mensaje":"Bolsa llena · Inventario",()=>{if(!WorldOperations.CanAdd(State,"frontier-dispatch",1)){world.Close();flow.ExistingHud.SelectPage(ExplorationPage.Inventory);flow.Session.Say("Libera un espacio vendiendo una pieza sin equipar en el campamento o usando una ración si estás herido. Luego vuelve al explorador.");}else Apply(()=>WorldCampaignOperations.Start(State,flow.Session.Rules.Progression));});
            if(!WorldCampaignOperations.Has(State,WorldCampaignOperations.Supplies))return Show(point,"Preparar la investigación","Abre M para revisar las rutas, selecciona un compañero vivo y reserva 3 alimentos.",
                "Preparar · 3 alimento",()=>Apply(()=>WorldCampaignOperations.PrepareScout(State)));
            if(WorldCampaignOperations.Has(State,WorldCampaignOperations.Camp)&&!WorldCampaignOperations.Has(State,WorldCampaignOperations.ScoutReward))return Show(point,"Mensaje entregado","Las huellas conducen al convoy. Un arco de campaña servirá a tu arquero. Recompensa única: arco, recursos y experiencia.",
                "Entregar mensaje",()=>Apply(()=>WorldCampaignOperations.ClaimScout(State,flow.Session.Settlement),WorldCampaignOperations.ScoutReward));
            if(WorldCampaignOperations.Has(State,WorldCampaignOperations.ScoutReward)&&!WorldCampaignOperations.Has(State,WorldCampaignOperations.Convoy))return Show(point,"El convoy perdido","Busca sus restos en la entrada occidental de las Ruinas. Despeja el paso y decide cómo repartir sus suministros.",
                "Aceptar expedición",()=>Apply(()=>WorldCampaignOperations.AcceptConvoy(State)));
            if(WorldCampaignOperations.Has(State,WorldCampaignOperations.ScoutReward))return world.Show(point,"Explorador de frontera",WorldCampaignOperations.Objective(State)+
                $"\nEntrega opcional {State.Campaign03.SupplyRuns}/3: 5 alimento → 6 oro y +1 reputación. Espera {Mathf.Max(0,State.Campaign03.NextDeliveryAt-State.WorldSeconds):0} s.",
                "Entregar provisiones",()=>{var fact="wge03:side-delivery:"+(State.Campaign03.SupplyRuns+1);Apply(()=>WorldCampaignOperations.Delivery(State,flow.Session.Settlement),fact);},"");
            return Show(point,"Explorador de frontera",WorldCampaignOperations.Objective(State),null,null);
        }
        public bool TalkLink(InteractionPoint point)
        {
            if(WorldCampaignOperations.Has(State,WorldCampaignOperations.Done)&&GetComponent<MasterCampaignArc>() is MasterCampaignArc arc)return arc.TalkLink(point);
            if(!Ready())return false;
            if(WorldCampaignOperations.Has(State,WorldCampaignOperations.AssaultWon)&&!WorldCampaignOperations.Has(State,WorldCampaignOperations.AssaultReport))return Show(point,"El Centro resiste","Las dos oleadas han sido rechazadas. La pista del convoy señala al Guardián del Umbral.",
                "Informar del asalto",()=>Apply(()=>WorldCampaignOperations.ReportAssault(State,flow.Session.Settlement),WorldCampaignOperations.AssaultReport));
            if(WorldCampaignOperations.Has(State,WorldCampaignOperations.AssaultReport)&&!WorldCampaignOperations.Has(State,WorldCampaignOperations.BossSupplies))return Show(point,"Preparar al grupo","Equipa a tus acompañantes y al héroe. Reserva 4 alimentos para investigar el santuario de las Ruinas.",
                "Preparar · 4 alimento",()=>Apply(()=>WorldCampaignOperations.PrepareGuardian(State)));
            if(WorldCampaignOperations.Has(State,WorldCampaignOperations.BossFight)&&!WorldCampaignOperations.Has(State,WorldCampaignOperations.Done))return Show(point,"Las cenizas de la frontera","Has roto la amenaza sobre el paso. Recibe un sello protector y un arma avanzada de tu clase. Necesitas dos espacios en la bolsa.",
                "Cerrar capítulo",()=>Apply(()=>WorldCampaignOperations.ClaimGuardian(State,flow.Session.Settlement),WorldCampaignOperations.Done));
            return Show(point,"Enlace de frontera",WorldCampaignOperations.Objective(State),null,null);
        }
        public bool BeginConvoy()=>Ready()&&dungeon.Inside&&WorldCampaignOperations.Has(State,WorldCampaignOperations.Clue)&&
            PartyReady()&&dungeon.BeginCampaignEncounter(WorldCampaignOperations.ConvoyFight,new Vector3(78,0,0),CampaignEncounterKind.Resistant);
        public bool BeginGuardian()=>Ready()&&dungeon.Inside&&WorldCampaignOperations.Has(State,WorldCampaignOperations.Shrine)&&
            PartyReady()&&dungeon.BeginCampaignEncounter(WorldCampaignOperations.BossFight,new Vector3(86,0,0),CampaignEncounterKind.Boss);
        private bool PartyReady()
        {
            var selected=State.Companions.Where(c=>c.InParty&&c.Health>0).ToArray();
            if(selected.Length>0&&selected.All(c=>party.Units.TryGetValue(c.Id,out var unit)&&
                unit.gameObject.activeInHierarchy&&Vector3.Distance(unit.transform.position,flow.Director.Hero.transform.position)<=10))return true;
            flow.Session.Say("Reúne a tus compañeros vivos a menos de 10 m. Usa Seguir o Reagrupar antes de comenzar.");
            return false;
        }
        private bool Show(InteractionPoint p,string title,string text,string button,Action action)=>world.Show(p,title,text,button,action,"");
        private void Apply(Func<bool> action,string reward=null)
        {
            if(!Ready())return;
            if(!action()){flow.Session.Say("Faltan requisitos, alimento o espacio en la bolsa; no se ha cobrado la recompensa.");return;}
            if(reward!=null)flow.Session.AwardForFact(reward);
            party.Reconcile();flow.Director.Save(flow.SlotPath);flow.Session.Say(WorldCampaignOperations.Objective(State));
        }
    }
}
