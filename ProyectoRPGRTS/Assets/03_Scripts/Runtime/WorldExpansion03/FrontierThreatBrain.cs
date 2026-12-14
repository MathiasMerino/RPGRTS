using System;
using UnityEngine;
using UnityEngine.AI;
namespace Aethernia
{
    // Exploration projection only. All damage and victory are resolved by the existing tactical encounter.
    public sealed class FrontierThreatBrain:MonoBehaviour
    {
        private DemoFlow flow;private PartyWorld party;private CampaignEncounterKind kind;private Vector3 home,lastSeen;
        private Func<bool> enabledHere,cleared,begin;private ExplorationUnit actor;
        private float nextDecision,lastSeenAt=-100;private int patrolSide;
        public FrontierThreatState State{get;private set;}
        public ExplorationUnit Actor=>actor;
        public void Configure(DemoFlow demo,CampaignEncounterKind archetype,Vector3 origin,Func<bool> allowed,Func<bool> finished,Func<bool> startEncounter)
        {flow=demo;party=FindAnyObjectByType<PartyWorld>();kind=archetype;home=origin;enabledHere=allowed;cleared=finished;begin=startEncounter;}
        private void OnDestroy(){if(actor!=null)Destroy(actor.gameObject);}
        private void Update()
        {
            if(flow==null||Time.time<nextDecision)return;
            var rules=WorldExpansionRules.Shared;nextDecision=Time.time+Mathf.Clamp(rules?.ThreatDecisionInterval??.5f,.25f,1);
            if(!flow.IsPlaying||enabledHere?.Invoke()!=true||cleared?.Invoke()==true)
            {State=cleared?.Invoke()==true?FrontierThreatState.Dead:FrontierThreatState.Idle;if(actor!=null)actor.gameObject.SetActive(false);return;}
            var game=flow.Session;var exploring=game.Mode==PrototypeMode.Exploration&&game.State.Health>0;
            if(actor!=null)actor.gameObject.SetActive(exploring);
            if(!exploring||game.Paused||game.WorldUiOpen){if(actor!=null&&actor.gameObject.activeSelf)actor.Stop();return;}
            if(actor==null&&!Spawn())return;
            var target=flow.Director.Hero.transform.position;
            if(party!=null)foreach(var unit in party.Units.Values)
                if(unit!=null&&unit.gameObject.activeInHierarchy&&(unit.transform.position-actor.transform.position).sqrMagnitude<(target-actor.transform.position).sqrMagnitude)target=unit.transform.position;
            var delta=target-actor.transform.position;var distance=delta.magnitude;
            var visible=ClearSight(actor.transform.position+Vector3.up,target+Vector3.up);
            var detection=rules?.ThreatDetection??6;var leash=rules?.ThreatLeash??12;
            var outside=Vector3.Distance(actor.transform.position,home)>leash||
                (State==FrontierThreatState.Pursue||State==FrontierThreatState.Attack||State==FrontierThreatState.Investigate)&&Vector3.Distance(target,home)>leash;
            if(outside){lastSeenAt=-100;lastSeen=home;}
            if(visible&&distance<=detection&&!outside){lastSeen=target;lastSeenAt=Time.time;}
            var attackRange=kind==CampaignEncounterKind.Mixed?4:1.8f;
            State=FrontierThreatPolicy.Decide(new FrontierThreatSituation(true,true,visible,distance<=detection,distance<=attackRange,outside,
                Time.time-lastSeenAt<3,Vector3.Distance(actor.transform.position,home)<1));
            switch(State)
            {
                case FrontierThreatState.Attack:
                    actor.Stop();if(begin?.Invoke()==true)actor.gameObject.SetActive(false);break;
                case FrontierThreatState.Pursue:
                    var offset=delta.sqrMagnitude>.01f?delta.normalized*(kind==CampaignEncounterKind.Mixed?3:1.2f):Vector3.zero;
                    actor.TryMoveTo(target-offset);break;
                case FrontierThreatState.Investigate:actor.TryMoveTo(lastSeen);break;
                case FrontierThreatState.Return:actor.TryMoveTo(home);break;
                case FrontierThreatState.Patrol:
                    if(!actor.IsMoving){patrolSide^=1;actor.TryMoveTo(home+new Vector3(patrolSide==0?-1.7f:1.7f,0,patrolSide==0?.7f:-.7f));}break;
            }
        }
        private bool Spawn()
        {
            if(!NavMesh.SamplePosition(home,out var at,.8f,NavMesh.AllAreas))return false;
            actor=Instantiate(flow.Director.Rts.UnitTemplate,at.position,Quaternion.identity).GetComponent<ExplorationUnit>();
            var rules=WorldExpansionRules.Shared;var profile=rules.Enemy(kind==CampaignEncounterKind.Resistant?"resistant":kind==CampaignEncounterKind.Mixed?"ranged":"melee");
            actor.name=profile.Title+" · patrulla";actor.Agent.speed=profile.Speed;actor.Agent.avoidancePriority=70;
            var role=flow.Director.Rts.DemoRules.Find(kind==CampaignEncounterKind.Mixed?"archer":"swordsman");
            var preferred=kind==CampaignEncounterKind.Mixed?rules.SkeletonArcher:rules.SkeletonMelee;
            var feedback=flow.GetComponent<PartyWorld>()?.Feedback??FindAnyObjectByType<CombatFeedbackPresenter>();
            SupportVisualFactory.Attach(actor,role,flow.Front.Catalog,feedback?.SharedEffectMaterial,preferred,out _);
            return true;
        }
        private static bool ClearSight(Vector3 start,Vector3 end)
        {
            foreach(var hit in Physics.RaycastAll(start,(end-start).normalized,Vector3.Distance(start,end),~0,QueryTriggerInteraction.Ignore))
                if(hit.collider.GetComponentInParent<ExplorationUnit>()==null)return false;
            return true;
        }
    }
}
