using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace Aethernia
{
    public sealed partial class PartyWorld : MonoBehaviour
    {
        public DemoFlow Flow;
        public ExpeditionRules Rules;
        public CombatFeedbackPresenter Feedback;
        private readonly Dictionary<string,ExplorationUnit> units=new Dictionary<string,ExplorationUnit>();
        private PrototypeState observed;private float nextFollow;
        public IReadOnlyDictionary<string,ExplorationUnit> Units=>units;
        public RtsDemoRules Roles=>Flow.Director.Rts.DemoRules;
        public bool AtCamp=>Flow.IsPlaying&&Flow.Session.Mode==PrototypeMode.Exploration&&
            (Flow.Session.SettlementTravel!=null?Flow.Session.State.InPlayerSettlement&&SettlementOperations.Has(Flow.Session.State,"townhall"):
            Vector3.Distance(Flow.Director.Hero.transform.position,new Vector3(9,0,-10))<9);
        private void OnEnable(){if(Flow!=null)Flow.Started+=Reconcile;}
        private void OnDisable(){if(Flow!=null)Flow.Started-=Reconcile;Clear();}
        private void Clear(){foreach(var u in units.Values)if(u!=null){u.gameObject.SetActive(false);Destroy(u.gameObject);}units.Clear();equipmentSeen.Clear();}
        public bool Recruit(string role)
        {var ok=!KingdomOperations.Enabled(Flow.Session.State)&&AtCamp&&ExpeditionOperations.Recruit(Flow.Session.State,Rules,Roles,role);Flow.Session.Say(ok?"Compañero incorporado al grupo.":"No puedes incorporar: comprueba campamento, coste por rol, alimento2, rol único y máximo3.");if(ok)Reconcile();return ok;}
        public bool SetParty(string id,bool active)
        {var ok=AtCamp&&ExpeditionOperations.SetParty(Flow.Session.State,Rules,id,active,Flow.Session.Settlement?.Foundation.ActiveCompanions??2);if(ok)Reconcile();return ok;}
        public void Reconcile()
        {
            var state=Flow.Session.State;if(observed!=state){Clear();observed=state;}
            foreach(var id in units.Keys.ToArray())if(!state.Companions.Any(c=>c.Id==id&&c.InParty&&c.Health>0)){Destroy(units[id].gameObject);units.Remove(id);}
            var i=0;foreach(var c in state.Companions.Where(x=>x.InParty&&x.Health>0))
            {
                if(!units.ContainsKey(c.Id)&&TrySlot(Flow.Director.Hero.transform.position,i,out var at))
                {var role=Roles.Find(c.Role);var unit=Instantiate(Flow.Director.Rts.UnitTemplate,at,Quaternion.identity).GetComponent<ExplorationUnit>();unit.name=(!string.IsNullOrEmpty(c.DisplayName)?c.DisplayName:role.Title)+" · "+c.Id.Substring(0,4);unit.Agent.speed=role.Speed;unit.Agent.avoidancePriority=80+i*5;SupportVisualFactory.Attach(unit,role,Flow.Front.Catalog,Feedback.SharedEffectMaterial,Roles.Civilizations,c.RaceId);units.Add(c.Id,unit);}
                if(units.TryGetValue(c.Id,out var actor))ApplyCompanionGear(c,actor);
                i++;
            }
        }
        public static bool TrySlot(Vector3 anchor,int index,out Vector3 position)
        {
            for(var attempt=0;attempt<8;attempt++)
            {
                var angle=(index*110+attempt*45)*Mathf.Deg2Rad;var requested=anchor+new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*(1.25f+attempt*.15f);
                if(!NavMesh.SamplePosition(requested,out var hit,.5f,NavMesh.AllAreas))continue;
                if(Physics.OverlapCapsule(hit.position+Vector3.up*.35f,hit.position+Vector3.up*1.45f,.3f,~0,QueryTriggerInteraction.Ignore).Any(c=>c.GetComponentInParent<ExplorationUnit>()==null))continue;
                position=hit.position;return true;
            }
            position=default;return false;
        }
        public bool Regroup(Vector3 anchor)
        {
            var active=Flow.Session.State.Companions.Where(c=>c.InParty&&c.Health>0).ToArray();var positions=new List<Vector3>();
            for(var i=0;i<active.Length;i++){if(!TrySlot(anchor,i,out var p))return false;positions.Add(p);}
            foreach(var c in active){c.Order=CompanionOrder.Follow;c.OrderTarget="";}
            Reconcile();for(var i=0;i<active.Length;i++)if(units.TryGetValue(active[i].Id,out var u)){u.gameObject.SetActive(true);u.Stop();if(!u.Warp(positions[i]))return false;}return true;
        }
        private void Update()
        {
            if(Flow==null||!Flow.IsPlaying){if(units.Count>0)Clear();return;}
            if(Flow.Session.State!=observed)Reconcile();
            if(Flow.Session.Mode==PrototypeMode.TurnCombat)TickCompanionTurn();
            var show=Flow.Session.Mode!=PrototypeMode.Rts;foreach(var u in units.Values)if(u!=null&&u.gameObject.activeSelf!=show)u.gameObject.SetActive(show);
            if(!show||Flow.Session.Paused||Flow.Session.WorldUiOpen||Flow.Session.Mode==PrototypeMode.Construction)
            {foreach(var u in units.Values)u.Stop();return;}
            if(Flow.Session.Mode!=PrototypeMode.Exploration)return;
            if(Time.time<nextFollow)return;nextFollow=Time.time+.25f;Reconcile();
            var i=0;foreach(var u in units.Values)
            {
                var ordered=Flow.Session.State.Companions.Find(c=>units.TryGetValue(c.Id,out var actor)&&actor==u);
                if(HoldCompanion(ordered,u)){i++;continue;}
                var distance=Vector3.Distance(u.transform.position,Flow.Director.Hero.transform.position);
                if(distance>25){Regroup(Flow.Director.Hero.transform.position);break;}
                if(distance<1.2f){u.Stop();i++;continue;}
                var hero=Flow.Director.Hero.transform;var rank=i++;var member=Flow.Session.State.Companions.Find(c=>units.TryGetValue(c.Id,out var candidate)&&candidate==u);
                var distanceBehind=KingdomOperations.Enabled(Flow.Session.State)?(member?.Order==CompanionOrder.Defend||member?.CompanionTactic==0?-.8f:member?.CompanionTactic==2?3f:1.6f+rank*.5f):1.6f+rank*.5f;
                var desired=hero.position-hero.forward*distanceBehind+hero.right*((rank%2==0?1:-1)*.8f);
                if((!u.Agent.hasPath||Vector3.Distance(u.Agent.destination,desired)>.8f)&&NavMesh.SamplePosition(desired,out var behind,.8f,NavMesh.AllAreas))u.TryMoveTo(behind.position);
            }
        }
    }
}
