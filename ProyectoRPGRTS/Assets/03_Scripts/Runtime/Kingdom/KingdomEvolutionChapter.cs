using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace Aethernia
{
    public sealed class KingdomEvolutionChapter : MonoBehaviour
    {
        public const string SignalsId="ke02-signals", LinkId="ke02-link", ClueId="ke02-clue";
        private DemoFlow flow;
        private WorldExploration world;
        private DungeonExpedition dungeon;
        private PartyWorld party;
        private InteractionPoint signals,link,clue;
        private Vector3 returnPoint;
        private float nextTick;
        public bool EchoParticipant { get; private set; }
        public DemoFlow Flow=>flow;
        private PrototypeState State=>flow.Session.State;
        public void Configure(DemoFlow demo)
        {
            flow=demo;world=demo.GetComponent<WorldExploration>();party=FindAnyObjectByType<PartyWorld>();dungeon=FindAnyObjectByType<DungeonExpedition>();
            flow.Session.AdditionalInteraction+=Interact;
            flow.Director.Rts.Resolved+=DefenseResolved;
            flow.Director.Encounter.GroupActionResolved+=ObserveParty;
            gameObject.AddComponent<KingdomDefenseHud>().Configure(flow);
        }
        private void OnDestroy()
        {
            if(flow==null)return;
            flow.Session.AdditionalInteraction-=Interact;flow.Director.Rts.Resolved-=DefenseResolved;
            flow.Director.Encounter.GroupActionResolved-=ObserveParty;
        }
        private void ObserveParty(CombatFeedback f)
        {
            if(State.Facts.Contains(KingdomEvolutionOps.Clue)&&dungeon.Inside&&flow.Director.Encounter.Group!=null)
                EchoParticipant=flow.Director.Encounter.Group.Members.Any(m=>!m.Hero&&!m.Hostile);
        }
        public bool Talk(InteractionPoint npc)
        {
            if(!State.Facts.Contains(KingdomEvolutionOps.Brief))
                return world.Show(npc,"Tarek · Ecos del Umbral","Los vigías han visto señales al este de tu territorio. Consulta el reino, prepara suministros y asigna guardias antes de investigar.",
                    "La frontera despierta",()=>{KingdomEvolutionOps.Start(State);SaveNotice();},"");
            if(!State.Companions.Any(c=>c.SpecialId==KingdomEvolutionOps.Brann))
                return world.Show(npc,"Tarek · guardia de frontera","Brann se ofrece como defensor. Reutiliza un guerrero de la guarnición; su identidad y arte son provisionales. Acompañará al héroe, separado del ejército.",
                    "Incorporar a Brann",()=>{if(KingdomEvolutionOps.RecruitDefender(State,flow.Session.Settlement,party.Roles)){party.Reconcile();SaveNotice();}},"",
                    "Consultar noticias",()=>flow.Session.Say(KingdomEvolutionOps.Objective(State)));
            return world.Show(npc,"Tarek · Ecos del Umbral",KingdomEvolutionOps.Objective(State),null,null,"");
        }
        public bool PrepareNext()
        {
            if(!Usable())return false;
            var echo=State.Facts.Contains(KingdomEvolutionOps.DefenseReported);
            var ok=KingdomEvolutionOps.Prepare(State,flow.Session.Settlement,echo);
            if(ok)SaveNotice();else flow.Session.Say(KingdomEvolutionOps.PreparationError(State,flow.Session.Settlement,echo)??"No se pudo preparar la expedición.");
            return ok;
        }
        public bool AssignGuards()
        {
            if(!Usable()||!State.InPlayerSettlement)return false;
            var ok=KingdomEvolutionOps.AssignGuards(State,flow.Session.Settlement);
            if(ok)SaveNotice();else flow.Session.Say("Cuartel y dos soldados vivos. Si hay selección de ejército, se asigna esa selección.");
            return ok;
        }
        public bool BeginDefense()
        {
            if(!Usable()||!State.InPlayerSettlement)return false;
            returnPoint=flow.Director.Hero.transform.position;
            if(!flow.Director.Save(flow.SlotPath)||!flow.Director.Rts.BeginKingdomDefense(flow.Director.Hero,CampaignKingdomOperations.AssaultReady(State)))return false;
            flow.ExistingHud.ClosePanels();flow.CameraRig.SetRegion(PlayerSettlementTravel.Origin);
            flow.CameraRig.FocusOn(flow.Director.Rts.DefensePost);flow.CameraRig.SetZoom(10);
            return true;
        }
        private void DefenseResolved(bool won)
        {
            if(!flow.Director.Rts.KingdomDefense||flow.Director.Rts.MasterDefense)return;
            KingdomEvolutionOps.Prune(State);
            if(flow.Director.Rts.FrontierAssault)
            {
                var fact=won?"wge03:assault-won":"wge03:assault-failed";
                if(!State.Facts.Contains(fact))State.Facts.Add(fact);
                if(won)State.Facts.Remove("wge03:assault-failed");
                else{WorldCampaignState.Ensure(State);State.Campaign03.AssaultLosses=Mathf.Min(1000,State.Campaign03.AssaultLosses+1);}
            }
            else if(won)
            {
                if(!State.Facts.Contains(KingdomEvolutionOps.DefenseWon))State.Facts.Add(KingdomEvolutionOps.DefenseWon);
                State.Facts.Remove(KingdomEvolutionOps.Failed);
            }
            else
            {
                State.Kingdom.Evolution.DefenseLosses=Mathf.Min(1000,State.Kingdom.Evolution.DefenseLosses+1);
                if(!State.Facts.Contains(KingdomEvolutionOps.Failed))State.Facts.Add(KingdomEvolutionOps.Failed);
                
            }
            if(!won){State.Wood=Mathf.Max(0,State.Wood-5);State.Food=Mathf.Max(0,State.Food-2);}
            if(State.Health<=0)return; // Existing death/retry screen restores the pre-battle checkpoint.
            flow.Director.Execute("explore");
            flow.Director.Hero.Warp(returnPoint);party.Regroup(flow.Director.Hero.transform.position);
            flow.Session.Say(won?"Centro protegido. Informa en el puesto de enlace.":"Defensa perdida: −5 madera y −2 alimento; las bajas y la salud se conservan. Reorganiza la guardia y vuelve a intentarlo.");
            flow.Director.Save(flow.SlotPath);
        }
        private bool Usable()=>flow.IsPlaying&&!flow.Session.Paused&&!flow.Director.IsBusy&&flow.Session.Mode==PrototypeMode.Exploration;
        private bool? Interact(string id,string title)
        {
            if(id!=SignalsId&&id!=LinkId&&id!=ClueId)return null;
            if(!Usable())return false;
            var point=id==SignalsId?signals:id==LinkId?link:clue;
            if(point==null||Vector3.Distance(flow.Director.Hero.transform.position,point.transform.position)>point.Reach+.6f)return false;
            if(id==SignalsId)
                return world.Show(point,"Señales de incursión","Hay huellas y marcas recientes. Dos guardias asignados y suministros permitirán organizar la defensa.",
                    "Investigar señales",()=>{if(KingdomEvolutionOps.Investigate(State,flow.Session.Settlement)){flow.Session.AwardForFact(KingdomEvolutionOps.FirstReward);SaveNotice();}},"");
            if(id==LinkId)
            {
                if(State.Facts.Contains(WorldCampaignOperations.Intro))return GetComponent<WorldExpansionChapter>().TalkLink(point);
                if(State.Facts.Contains(KingdomEvolutionOps.DefenseWon)&&!State.Facts.Contains(KingdomEvolutionOps.DefenseReported))
                    return world.Show(point,"Puesto de enlace","Los guardias confirman que el Centro sigue en pie. Las marcas parecen proceder de las ruinas.",
                        "Informar de la defensa",()=>{if(KingdomEvolutionOps.ReportDefense(State,flow.Session.Settlement)){flow.Session.AwardForFact(KingdomEvolutionOps.DefenseReported);SaveNotice();}},"");
                if(State.Facts.Contains(KingdomEvolutionOps.Returned)&&!State.Facts.Contains(KingdomEvolutionOps.FinalReward))
                    return world.Show(point,"Los ecos del Umbral","La pista y el encuentro han sido registrados. Los suministros recuperados servirán para fortificar.",
                        "Entregar informe",()=>{if(KingdomEvolutionOps.ReportEcho(State,flow.Session.Settlement)){flow.Session.AwardForFact(KingdomEvolutionOps.FinalReward);SaveNotice();}},"");
                return world.Show(point,"Enlace de frontera",KingdomEvolutionOps.Objective(State),null,null,"");
            }
            if(!dungeon.Inside||!State.Facts.Contains(KingdomEvolutionOps.RuinsVisit))return false;
            if(!State.Facts.Contains(KingdomEvolutionOps.Clue))
                return world.Show(point,"Cajón sellado","Marcas iguales a las halladas en la frontera. La caja contiene una señal que atrae a los guardianes.",
                    "Investigar la pista",()=>{State.Facts.Add(KingdomEvolutionOps.Clue);SaveNotice();},"");
            if(!State.Facts.Contains(KingdomEvolutionOps.Fight))
                return world.Show(point,"Guardián de la pista","La ruta está bloqueada. Reúne a tus compañeros y resuelve el encuentro.",
                    "Resolver encuentro",()=>dungeon.BeginEvolutionEncounter(),"");
            return world.Show(point,"Pista asegurada","Regresa al puesto de enlace de tu territorio.",null,null,"");
        }
        private void SaveNotice(){flow.Director.Save(flow.SlotPath);flow.Session.Say(KingdomEvolutionOps.Objective(State));}
        private InteractionPoint Marker(string id,string name,Vector3 requested)
        {
            if(!NavMesh.SamplePosition(requested,out var at,1,NavMesh.AllAreas))return null;
            var root=new GameObject(name);root.transform.SetParent(transform,false);root.transform.position=at.position;
            var visual=KingdomVisualLibrary.Shared?.Clue;
            if(visual!=null)Instantiate(visual,root.transform,false);
            var collider=root.AddComponent<SphereCollider>();collider.isTrigger=true;collider.radius=.5f;collider.center=Vector3.up*.6f;
            var point=root.AddComponent<InteractionPoint>();point.Configure(id,name);
            return point;
        }
        private void Update()
        {
            if(flow==null||Time.unscaledTime<nextTick)return;nextTick=Time.unscaledTime+.5f;
            if(!flow.IsPlaying||!KingdomOperations.Enabled(State))return;
            KingdomEvolutionOps.Ensure(State);
            if(signals==null&&State.InPlayerSettlement)signals=Marker(SignalsId,"Huellas del Umbral · E",PlayerSettlementTravel.Origin+new Vector3(20,0,8));
            if(link==null&&State.InPlayerSettlement)link=Marker(LinkId,"Puesto de enlace · E",PlayerSettlementTravel.Origin+new Vector3(-18,0,-5));
            if(clue==null)clue=Marker(ClueId,"Cajón sellado · E",new Vector3(72,0,2));
            if(signals!=null)signals.gameObject.SetActive(State.InPlayerSettlement&&State.Facts.Contains(KingdomEvolutionOps.Brief));
            if(link!=null)link.gameObject.SetActive(State.InPlayerSettlement&&State.Facts.Contains(KingdomEvolutionOps.Brief));
            if(clue!=null)clue.gameObject.SetActive(!State.InPlayerSettlement&&dungeon.Inside&&State.Facts.Contains(KingdomEvolutionOps.EchoSupplies));
            if(State.InPlayerSettlement&&State.Facts.Contains(KingdomEvolutionOps.Fight)&&!State.Facts.Contains(KingdomEvolutionOps.Returned))
            {State.Facts.Add(KingdomEvolutionOps.Returned);SaveNotice();}
        }
    }
}
