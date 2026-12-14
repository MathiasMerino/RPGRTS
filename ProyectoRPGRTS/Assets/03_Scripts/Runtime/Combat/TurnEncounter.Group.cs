using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace Aethernia
{
    public enum GuardianStyle { None, Archer, Arcane }

    [Serializable]
    public struct RangedGuardian
    {
        public GameObject Visual;
        public string Title;
        public GuardianStyle Style;
    }

    public sealed partial class TurnEncounter
    {
        [SerializeField] private PartyWorld partyWorld;
        [SerializeField] private CombatFeedbackPresenter groupFeedback;
        private TurnBattle groupBattle;private Coroutine groupRoutine,groupMovement;private bool groupReported;
        private readonly Dictionary<string,ExplorationUnit> groupUnits=new Dictionary<string,ExplorationUnit>();
        private readonly List<ExplorationUnit> groupEnemies=new List<ExplorationUnit>();
        private string groupTarget;
        public bool InGroup=>groupBattle!=null;
        public bool GroupConfigured=>partyWorld!=null;
        public bool GroupActive=>Group!=null&&!Group.Finished;
        public GroupTurnSequence Group=>groupBattle?.Group;
        public string GroupTarget=>groupTarget;
        public event Action<bool> GroupResolved;
        public event Action<CombatFeedback> GroupActionResolved;
        public void ConfigureGroup(PartyWorld party,CombatFeedbackPresenter feedback){partyWorld=party;groupFeedback=feedback;}
        private void ClearGroup()
        {
            if(groupRoutine!=null){StopCoroutine(groupRoutine);groupRoutine=null;}
            if(groupMovement!=null){StopCoroutine(groupMovement);groupMovement=null;}
            foreach(var u in groupUnits.Values)if(u!=null){var a=u.GetComponentInChildren<HumanoidAnimationDriver>();a?.SetGuarding(false);}
            foreach(var u in groupEnemies)if(u!=null){u.gameObject.SetActive(false);Destroy(u.gameObject);}groupEnemies.Clear();groupUnits.Clear();groupBattle=null;
            if(bossSignal!=null)bossSignal.enabled=false;
            if(hero!=null){hero.Agent.avoidancePriority=50;var p=hero.GetComponent<CharacterCombatAnimationPresenter>();if(p!=null)p.ExternallyControlled=false;}
        }
        public ExplorationUnit GroupUnit(string id)=>id!=null&&groupUnits.TryGetValue(id,out var u)?u:null;
        public bool BeginGroup(Vector3 centre,int seed=0,bool loneSentry=false,GameObject meleeVisual=null,string meleeTitle=null,RangedGuardian ranged=default)
        {
            if(partyWorld==null||session.State.Health<=0||(Battle!=null&&!Battle.Finished)||GroupActive||session.Mode!=PrototypeMode.Exploration)return false;
            var places=new List<Vector3>();
            for(var i=0;i<(loneSentry?1:2);i++)
            {
                var desired=centre+new Vector3(i*2-1,0,1.5f);
                if(!NavMesh.SamplePosition(desired,out var at,.6f,NavMesh.AllAreas)||Physics.OverlapCapsule(at.position+Vector3.up*.35f,at.position+Vector3.up*1.45f,.29f,~0,QueryTriggerInteraction.Ignore).Any(c=>c.GetComponentInParent<ExplorationUnit>()==null))return false;places.Add(at.position);
            }
            Clear();partyWorld.Reconcile();hero.Stop();groupUnits.Add("hero",hero);
            var members=new List<TacticalCombatant>{new TacticalCombatant{Id="hero",Title=session.State.Name,Hero=true,Profile=session.HeroProfile,ReadHealth=()=>session.State.Health,WriteHealth=value=>session.State.Health=value,Weapon=HeroActionRules.WeaponBonus(session.State,session.Rules.Progression?.Items),Armour=EquipmentOperations.ArmourBonus(session.State,session.Rules.Progression?.Items)}};
            foreach(var c in session.State.Companions.Where(x=>x.InParty&&x.Health>0))
            {
                if(!partyWorld.Units.TryGetValue(c.Id,out var unit)||Vector3.Distance(unit.transform.position,hero.transform.position)>12)continue;
                unit.Stop();groupUnits.Add(c.Id,unit);members.Add(new TacticalCombatant{Id=c.Id,Armour=CompanionEquipment.Protection(c),Title=string.IsNullOrEmpty(c.DisplayName)?partyWorld.Roles.Find(c.Role).Title:c.DisplayName,Profile=TroopProgression.Profile(c,partyWorld.Roles.Find(c.Role)),ReadHealth=()=>c.Health,WriteHealth=value=>c.Health=value});
            }
            for(var i=0;i<places.Count;i++)
            {
                var role=partyWorld.Roles.Find(i==0?"swordsman":"archer");var enemyProfile=ExpeditionRules.RoleProfile(role);if(session.Rules.Progression!=null){enemyProfile.Health+=session.Rules.Progression.DungeonHealthBonus;enemyProfile.Damage+=session.Rules.Progression.DungeonDamageBonus;}var record=new RecruitRecord{Health=enemyProfile.Health};var unit=Instantiate(enemyPrefab,places[i],Quaternion.identity).GetComponent<ExplorationUnit>();unit.name="Guardián del Umbral "+(i+1);
                if(loneSentry)unit.name="Centinela rezagado";
                unit.Agent.speed=role.Speed;
                var title=i==0?meleeTitle:ranged.Title;
                SupportVisualFactory.Attach(unit,role,partyWorld.Flow.Front.Catalog,groupFeedback.SharedEffectMaterial,i==0?meleeVisual:ranged.Visual,out var usedPreferred);
                var style=i==1&&usedPreferred?ranged.Style:GuardianStyle.None;
                if(usedPreferred&&!string.IsNullOrWhiteSpace(title))unit.name=title;
                groupEnemies.Add(unit);var id="enemy-"+i;groupUnits.Add(id,unit);
                members.Add(new TacticalCombatant{Id=id,Title=unit.name,Hostile=true,GuardianStyle=style,Profile=enemyProfile,ReadHealth=()=>record.Health,WriteHealth=value=>record.Health=value});
            }
            groupTarget=session.Rules.CoreRefine?null:"enemy-0";groupReported=false;groupBattle=TurnBattle.CreateGroup(members,seed==0?Environment.TickCount:seed,WorldV10.Instance!=null);hero.GetComponent<CharacterCombatAnimationPresenter>().ExternallyControlled=true;
            session.SetMode(PrototypeMode.TurnCombat);GroupRefresh();return true;
        }
        private bool GroupReady()=>GroupActive&&!Group.Current.Hostile&&!session.Paused&&Group.Current.Health>0&&!GridMoving&&!GroupUnit(Group.Current.Id).IsMoving;
        public bool GroupSelect(Collider hit)
        {if(!GroupActive||hit==null)return false;var target=Group.Members.FirstOrDefault(a=>a.Hostile&&a.Health>0&&hit.transform.IsChildOf(GroupUnit(a.Id).transform));if(target==null)return false;groupTarget=target.Id;session.NotifyLearning("enemy-select");return true;}
        public void SelectGroupTarget(string id){if(Group!=null&&Group.Members.Any(a=>a.Id==id&&a.Hostile&&a.Health>0)){groupTarget=id;session.NotifyLearning("enemy-select");}}
        public bool GroupAttack()
        {
            if(!GroupReady())return false;var source=GroupUnit(Group.Current.Id);var target=Group.Members.FirstOrDefault(x=>x.Id==groupTarget&&x.Health>0);
            if(target==null)return false;var victim=GroupUnit(target.Id);
            if(!Group.Attack(target,Vector3.Distance(source.transform.position,victim.transform.position),HasClearAttackLine(source,victim),FlankBonus(Group.Current,target)))return false;
            GroupPresent(Group.Current,target);GroupRefresh();return true;
        }
        public bool GroupGuard(){if(!GroupReady()||!Group.Guard())return false;GroupPresent(Group.Current,Group.Current);GroupRefresh();return true;}
        public bool GroupRecover(){if(!GroupReady()||!Group.Recover())return false;GroupPresent(Group.Current,Group.Current);GroupRefresh();return true;}
        public bool GroupMove(Vector3 at)
        {
            if(!GroupReady()||Group.MovementRemaining<.05f)return false;
            var u=GroupUnit(Group.Current.Id);
            if(session.RecoveryRules)return CommitContinuousMovement(u,at);
            if(!u.TryMoveTo(at,Group.MovementRemaining)){if(session.Rules.CoreRefine)session.Say("Destino inaccesible o fuera del movimiento disponible.");return false;}
            if(!Group.Move(u.LastPathLength)){u.Stop();return false;}
            groupMovement=StartCoroutine(WatchGroupMovement(u));return true;
        }
        private IEnumerator WatchGroupMovement(ExplorationUnit unit)
        {
            var tutorialStart=unit.transform.position;yield return null;var position=unit.transform.position;var progressAt=Time.time;var started=Time.time;
            while(GroupActive&&unit.IsMoving)
            {
                if(Vector3.Distance(position,unit.transform.position)>.08f){position=unit.transform.position;progressAt=Time.time;}
                if(Time.time-progressAt>1.5f||Time.time-started>8){unit.Stop();session.Say("Paso bloqueado. Elige otra posición o termina el turno.");break;}
                yield return null;
            }
            ReportTutorialMovement(unit,tutorialStart);groupMovement=null;
        }
        public void GroupApproach()
        {
            if(!GroupReady())return;var u=GroupUnit(Group.Current.Id);var target=GroupUnit(groupTarget);if(target==null)return;
            if(TryApproachDestination(u,target,Group.Current.Profile.Range,Group.MovementRemaining,out var point))GroupMove(point);
        }
        public bool GroupEnd()
        {
            if(!GroupActive||Group.Current.Hostile||session.Paused||GridMoving)return false;
            GroupUnit(Group.Current.Id).Stop();if(groupMovement!=null){StopCoroutine(groupMovement);groupMovement=null;}
            bool heroTurn=Group.Current.Hero;var advanced=Group.EndTurn();if(heroTurn&&(advanced||Group.Finished))session.NotifyLearning("end-turn");GroupRefresh();return advanced||Group.Finished;
        }
        private void GroupPresent(TacticalCombatant source,TacticalCombatant target,bool secondaryHit=false)
        {
            var a=GroupUnit(source.Id);var b=GroupUnit(target.Id);var driver=a.GetComponentInChildren<HumanoidAnimationDriver>();var victim=b.GetComponentInChildren<HumanoidAnimationDriver>();var result=Group.LastResolution;
            if(result.Kind==CombatActionKind.Attack){if(!secondaryHit)driver?.TryPlay(CharacterMotion.Attack);if(result.Hit)victim?.TryPlay(target.Health<=0?CharacterMotion.Defeat:CharacterMotion.Hit);}
            if(result.Kind==CombatActionKind.Guard)driver?.SetGuarding(true);
            var feedback=new CombatFeedback(-20,result,source.Profile.Id,a.transform.position,b.transform.position);
            if(source.GuardianStyle!=GuardianStyle.None&&result.Kind==CombatActionKind.Attack)
                groupFeedback.PresentGuardianAttack(feedback,source.GuardianStyle,secondaryHit);
            else groupFeedback.PresentRealtime(feedback);
            if(session.Rules.CoreRefine)GroupActionResolved?.Invoke(feedback);
        }
        private void GroupRefresh()
        {
            InvalidateGrid();
            if(Group==null)return;Group.ObserveDowned();
            foreach(var pair in groupUnits){if(WorldV10.Instance!=null)pair.Value.Select(pair.Key==Group.Current.Id&&!Group.Current.Hostile);pair.Value.Agent.avoidancePriority=pair.Key==Group.Current.Id?10:80;if(pair.Key!=Group.Current.Id)pair.Value.Stop();}
            foreach(var a in Group.Members)
            {var u=GroupUnit(a.Id);var driver=u.GetComponentInChildren<HumanoidAnimationDriver>();driver?.SetGuarding(a.Guarding);if(Group.RescueRules&&!a.Hostile)driver?.SetDefeated(a.Health<=0);if(a.Health<=0){u.Stop();driver?.SetDefeated(true);foreach(var c in u.GetComponentsInChildren<Collider>())if(!a.Hero&&(!Group.RescueRules||a.Hostile))c.enabled=false;}}
            if(Group.Finished)
            {
                PreserveRescueOutcome();
                foreach(var u in groupUnits.Values)u.Stop();session.Say(Group.Won?"Victoria de la expedición; objetivo despejado.":"Derrota de la expedición. Los compañeros no desaparecen; puedes retirarte al campamento.");
                if(!groupReported){groupReported=true;GroupResolved?.Invoke(Group.Won);}return;
            }
            session.Say("Ronda "+Group.Round+" · turno de "+Group.Current.Title);
            if(Group.Current.Hostile&&groupRoutine==null)groupRoutine=StartCoroutine(GroupEnemyTurn());
        }
        private static bool CanAttackFrom(ExplorationUnit source,ExplorationUnit target,float range)
        {
            return Vector3.Distance(source.transform.position,target.transform.position)<=range&&HasClearAttackLine(source,target);
        }

        private IEnumerator GroupEnemyTurn()
        {
            yield return new WaitForSeconds(.55f);
            if(!GroupActive){groupRoutine=null;yield break;}
            var source=Group.Current;var u=GroupUnit(source.Id);
            if(HandleCampaignEnemyTurn()){yield return new WaitForSeconds(.6f);groupRoutine=null;if(GroupActive)Group.EndTurn();GroupRefresh();yield break;}
            if(Group.CampaignBoss!=source&&!Group.IsHeavy(source)&&Group.TryEnemyRecovery(session.Rules.Progression!=null)){GroupPresent(source,source);yield return new WaitForSeconds(.45f);groupRoutine=null;if(GroupActive)Group.EndTurn();GroupRefresh();yield break;}
            var targets=Group.Members.Where(a=>a.Hostile!=source.Hostile&&a.Health>0)
                .OrderBy(a=>Vector3.Distance(u.transform.position,GroupUnit(a.Id).transform.position));
            var target=session.Rules.CoreRefine?targets.FirstOrDefault(a=>CanAttackFrom(u,GroupUnit(a.Id),source.Profile.Range)):null;
            target??=targets.First();
            var v=GroupUnit(target.Id);
            var delta=v.transform.position-u.transform.position;delta.y=0;
            var ranged=source.GuardianStyle!=GuardianStyle.None;
            var clear=HasClearAttackLine(u,v);
            var moving=!Group.CampaignRooted(source)&&ranged&&delta.magnitude<2.25f&&TryGuardianStep(u,-delta.normalized,1.7f);
            if(!Group.CampaignRooted(source)&&!moving&&(Vector3.Distance(u.transform.position,v.transform.position)>source.Profile.Range||!clear))
            {
                moving=TryApproachDestination(u,v,source.Profile.Range,3,out var desired)&&u.TryMoveTo(desired,3);
                if(ranged&&(!moving||u.LastPathLength<.15f))
                    moving=TryGuardianStep(u,Vector3.Cross(Vector3.up,delta).normalized,1.7f);
            }
            if(moving)
            {
                var until=Time.time+4;
                var previous=u.transform.position;
                while(u.IsMoving&&Time.time<until)
                {
                    yield return null;
                    if(!GroupActive)break;
                    var next=u.transform.position;
                    ExitsThreat(u,previous,next,true);
                    if(!GroupActive||source.Health<=0)break;
                    previous=next;
                }
                u.Stop();
            }
            if(!GroupActive||source.Health<=0)
            {
                groupRoutine=null;
                if(GroupActive)Group.EndTurn();
                GroupRefresh();
                yield break;
            }
            if(ranged)
            {
                var aim=Vector3.ProjectOnPlane(v.transform.position-u.transform.position,Vector3.up);
                if(aim.sqrMagnitude>.01f)u.transform.rotation=Quaternion.LookRotation(aim);
            }
            if(Group.Attack(target,Vector3.Distance(u.transform.position,v.transform.position),HasClearAttackLine(u,v),FlankBonus(source,target)))
            {
                GroupPresent(source,target);
                if(source.GuardianStyle==GuardianStyle.Arcane&&Group.LastResolution.Hit&&!Group.Finished)
                {
                    var nearby=targets.FirstOrDefault(a=>a!=target&&a.Health>0
                        && CanAttackFrom(v,GroupUnit(a.Id),1.8f));
                    if(nearby!=null&&Group.GuardianSplash(nearby))GroupPresent(source,nearby,true);
                }
            }
            else if(session.Rules.Progression!=null&&Group.Guard())GroupPresent(source,source);
            yield return new WaitForSeconds(.45f);groupRoutine=null;
            if(GroupActive)Group.EndTurn();GroupRefresh();
        }

        private static bool TryGuardianStep(ExplorationUnit unit,Vector3 direction,float metres)
        {
            if(direction.sqrMagnitude<.01f)return false;
            foreach(var yaw in new[]{0f,65f,-65f})
            {
                var step=Quaternion.Euler(0,yaw,0)*direction*metres;
                if(unit.TryMoveTo(unit.transform.position+step,3)&&unit.LastPathLength>=.15f)return true;
            }
            unit.Stop();
            return false;
        }
    }
}
