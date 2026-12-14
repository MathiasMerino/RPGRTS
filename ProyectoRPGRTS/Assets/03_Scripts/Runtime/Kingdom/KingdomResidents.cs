using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace Aethernia
{
    // The saved task is advanced only by a resident who physically reached its destination.
    public sealed class KingdomResidents : MonoBehaviour
    {
        private DemoFlow flow;
        private GameObject model;
        private readonly Dictionary<string,ExplorationUnit> views = new();
        private readonly ResidentNavigationRecovery navigationRecovery = new();
        private PrototypeState observed;
        private float nextTick;
        public int VisibleCount => views.Values.Count(u=>u!=null&&u.gameObject.activeInHierarchy);
        public bool HasWorker => views.Count>0;
        public IReadOnlyDictionary<string,ExplorationUnit> Views => views;
        internal void Configure(DemoFlow demo,GameObject prefab){flow=demo;model=prefab;}
        private void Update()
        {
            if(flow==null||Time.time<nextTick)return;
            nextTick=Time.time+.25f;
            var s=flow.Session.State;
            if(observed!=s){Clear();observed=s;}
            var live=flow.IsPlaying&&KingdomOperations.Enabled(s)&&s.InPlayerSettlement;
            var simulate=live&&!flow.Session.Paused&&flow.Session.Mode is PrototypeMode.Exploration or PrototypeMode.Construction;
            foreach(var view in views.Values)
            {
                if(view.gameObject.activeSelf!=live)view.gameObject.SetActive(live);
                if(!simulate){navigationRecovery.Reset(view);view.Stop();}
            }
            if(!simulate||model==null)return;
            var rules=flow.Session.Settlement;
            KingdomOperations.Reconcile(s,rules);
            for(var i=0;i<s.Kingdom.Residents.Count;i++)
            {
                var r=s.Kingdom.Residents[i];
                if(!views.TryGetValue(r.Id,out var actor))
                {
                    var anchor = PlayerSettlementTravel.Origin + r.Position;
                    Vector3 position;
                    if(NavMesh.SamplePosition(anchor,out var saved,.3f,NavMesh.AllAreas)&&
                        !Physics.OverlapSphere(saved.position+Vector3.up*.75f,.22f,~0,QueryTriggerInteraction.Ignore).Any(c=>c.GetComponentInParent<ExplorationUnit>()==null))position=saved.position;
                    else if(!Point(anchor,i,out position))continue;
                    var node=new GameObject("Habitante "+(i+1));
                    node.transform.SetParent(transform,false);node.transform.position=position;
                    actor=node.AddComponent<ExplorationUnit>();
                    actor.Agent.speed=2.2f;actor.Agent.radius=.22f;actor.Agent.stoppingDistance=.12f;
                    actor.Agent.obstacleAvoidanceType=ObstacleAvoidanceType.HighQualityObstacleAvoidance;
                    actor.Agent.avoidancePriority=60+i%30;
                    var visual=Instantiate(model,actor.transform,false).GetComponent<CharacterVisualModel>();
                    visual.BindActor(actor);
                    views.Add(r.Id,actor);
                }
                r.RemoteSeconds=0;
                navigationRecovery.Tick(actor,views.Values);
                r.Position=actor.transform.position-PlayerSettlementTravel.Origin;
                if(r.Building<0)
                {
                    if(!rules.Management08){actor.Stop();continue;}
                    r.WorkRemaining=Mathf.Max(0,r.WorkRemaining-.25f);
                    if(r.WorkRemaining<=0&&!actor.IsMoving)
                    {
                        var idleHome=s.Buildings.FirstOrDefault(x=>x.Id=="house")??s.Buildings.FirstOrDefault(x=>x.Id=="townhall");
                        if(idleHome!=null&&Point(idleHome.Position+PlayerSettlementTravel.Origin,i+Mathf.FloorToInt(Time.time/7),out var idle))actor.TryMoveTo(idle);
                        r.WorkRemaining=5+i%4;
                    }
                    continue;
                }
                var b=s.Buildings[r.Building];
                var p=rules.Find(b.Id);
                if(p==null||ProductionAutomation.Paused(s,b)){actor.Stop();continue;}
                if(r.Task==ResidentTask.Available||r.Task==ResidentTask.NoTask||r.Task==ResidentTask.Resting)
                    r.Task=ResidentTask.GoingToWork;
                var carrying = r.Task==ResidentTask.Carrying;
                var home=s.Buildings.Find(x=>x.Id=="warehouse")??s.Buildings.Find(x=>x.Id=="townhall");
                if(home==null)continue;
                var destination=(carrying?home:b).Position+PlayerSettlementTravel.Origin;
                // Reach a safe approach outside the 3.1m building footprint.
                if(r.Task is ResidentTask.GoingToWork or ResidentTask.Carrying)
                {
                    var distance=Vector3.Distance(actor.transform.position,destination);
                    if(distance>3.05f)
                    {
                        if(!actor.IsMoving&&Point(destination,i,out var target))actor.TryMoveTo(target);
                        continue;
                    }
                    actor.Stop();
                    if(carrying)
                    {
                        var room=SettlementOperations.Capacity(s,rules)-GoldMineOperations.Stock(s,p);
                        var delivered=Mathf.Min(r.Cargo,Mathf.Max(0,room));
                        GoldMineOperations.Deliver(s,p,delivered);
                        s.Demo.Produced=Mathf.Min(1000000,s.Demo.Produced+delivered);
                        r.Cargo=0;r.Task=ResidentTask.GoingToWork;
                        continue;
                    }
                    r.Task=ResidentTask.Working;
                    r.WorkRemaining=rules.Foundation.WorkSeconds;
                }
                if(r.Task!=ResidentTask.Working)continue;
                if(Vector3.Distance(actor.transform.position,b.Position+PlayerSettlementTravel.Origin)>3.05f){r.Task=ResidentTask.GoingToWork;continue;}
                r.WorkRemaining=Mathf.Max(0,r.WorkRemaining-.25f);
                if(r.WorkRemaining>0)continue;
                var amount=CampaignKingdomOperations.Delivery(s,b,rules);
                var capacity=SettlementOperations.Capacity(s,rules);
                amount=Mathf.Min(amount,Mathf.Max(0,capacity-GoldMineOperations.Stock(s,p)));
                if(p.FoodConsumed>0)amount=Mathf.Min(amount,s.Food/p.FoodConsumed);
                if(amount<=0){r.WorkRemaining=rules.Foundation.WorkSeconds;continue;}
                if(p.GoldPerCycle>0)amount=GoldMineOperations.Extract(s,b,amount);
                s.Food-=amount*p.FoodConsumed;
                r.Cargo=amount;r.Task=ResidentTask.Carrying;
            }
        }
        private static bool Point(Vector3 anchor,int slot,out Vector3 result)
        {
            for(var i=0;i<12;i++)
            {
                var candidate=anchor+Quaternion.Euler(0,slot*70+i*30,0)*Vector3.forward*2.65f;
                if(!NavMesh.SamplePosition(candidate,out var hit,.35f,NavMesh.AllAreas))continue;
                if(Physics.OverlapSphere(hit.position+Vector3.up*.75f,.24f,~0,QueryTriggerInteraction.Ignore)
                    .Any(c=>c.GetComponentInParent<ExplorationUnit>()==null))continue;
                result=hit.position;return true;
            }
            result=default;return false;
        }
        private void Clear()
        {navigationRecovery.Clear();foreach(var v in views.Values)if(v!=null){v.gameObject.SetActive(false);Destroy(v.gameObject);}views.Clear();}
        private void OnDestroy()=>Clear();
    }
}
