using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace Aethernia
{
    public sealed partial class RtsBattleController
    {
        public bool MasterDefense=>IncludesHero&&ContextId=="master-v8-defense";
        public bool KingdomDefense=>IncludesHero&&(ContextId=="kingdom-defense"||FrontierAssault||MasterDefense);
        public bool BeginKingdomDefense(ExplorationUnit hero,bool frontierAssault=false)=>BeginKingdomDefenseCore(hero,frontierAssault,false);
        public bool BeginMasterDefense(ExplorationUnit hero)=>BeginKingdomDefenseCore(hero,false,true);
        private bool BeginKingdomDefenseCore(ExplorationUnit hero,bool frontierAssault,bool master)
        {
            var s=session.State;
            if(Active||!s.InPlayerSettlement||(master?!MasterCampaignRules.DefenseReady(s):frontierAssault?!CampaignKingdomOperations.AssaultReady(s):(!s.Facts.Contains(KingdomEvolutionOps.Signals)||s.Facts.Contains(KingdomEvolutionOps.DefenseWon)))||
                session.Paused||session.Mode!=PrototypeMode.Exploration)return false;
            var roster=KingdomEvolutionOps.Guards(s);
            var centre=s.Buildings.Find(b=>b.Id=="townhall");
            if(roster.Count<(frontierAssault?3:2)||centre==null)return false;
            var attackers=frontierAssault?6:3;
            var post=PlayerSettlementTravel.Origin+centre.Position+Vector3.back*3.4f;
            var positions=new List<Vector3>();
            for(var i=0;i<roster.Count+attackers;i++)
            {
                var anchor=i<roster.Count?post+Vector3.left*3:post+(frontierAssault&&i>=roster.Count+3?new Vector3(14,0,-13):new Vector3(9,0,-7));
                if(!KingdomPoint(anchor,i,positions,out var at)){session.Say("No hay espacio navegable para desplegar las tropas. Despeja el entorno del Centro.");return false;}
                positions.Add(at);
            }
            Clear();ContextId=master?"master-v8-defense":frontierAssault?"frontier-assault":"kingdom-defense";FrontierWave=frontierAssault?1:0;sharedHero=hero;hero.Stop();
            techniqueFocus=session.HeroProfile.Combat?.FocusCapacity??0;heroRecoveryUsed=false;sequence=0;
            for(var i=0;i<roster.Count+attackers;i++)
            {
                var record=i<roster.Count?roster[i]:null;
                var role=demoRules.Find(record?.Role??(frontierAssault?(i-roster.Count)%3==2?"archer":(i-roster.Count)%3==1?"brawler":"swordsman":"swordsman"));
                var actor=Instantiate(template,positions[i],Quaternion.identity).GetComponent<ExplorationUnit>();
                actor.name=record==null?"Incursor del Umbral":"Guardia del reino";
                actor.Agent.speed=role.Speed;
                var soldier=new Soldier{Unit=actor,Team=record==null?1:0,RecruitId=record?.Id,Role=role.Id,
                    Health=record?.Health??10,Maximum=record==null?10:TroopProgression.Profile(record,role).Health,
                    Damage=record==null?2:TroopProgression.Profile(record,role).Damage,Range=role.Range,Post=post};
                BuildVisual(soldier,role);soldiers.Add(soldier);
                if(frontierAssault&&i>=roster.Count+3)frontierReserve.Add(soldier);
            }
            var visual=hero.GetComponent<CharacterVisualPresenter>();
            soldiers.Add(new Soldier{Unit=hero,Team=0,Hero=true,Role="hero",Range=session.HeroProfile.Range,
                Animator=visual.Model?.GetComponent<HumanoidAnimationDriver>(),Post=post});
            hero.GetComponent<CharacterCombatAnimationPresenter>().ExternallyControlled=true;
            LastResolvedVictory=null;Active=true;nextTick=0;
            PrepareChapterDefense(post);session.SetMode(PrototypeMode.Rts);
            return true;
        }
        private static bool KingdomPoint(Vector3 anchor,int index,IReadOnlyList<Vector3> occupied,out Vector3 point)
        {
            bool Clear(Vector3 at)=>occupied.All(p=>(p-at).sqrMagnitude>.85f*.85f)&&
                !Physics.OverlapCapsule(at+Vector3.up*.35f,at+Vector3.up*1.45f,.28f,~0,QueryTriggerInteraction.Ignore)
                    .Any(c=>c.GetComponentInParent<ExplorationUnit>()==null);
            // Prefer the intended approach. A legal edge-built Center can put its reserve anchor off the NavMesh.
            for(var i=0;i<16;i++)
            {
                var request=anchor+Quaternion.Euler(0,index*57+i*23,0)*Vector3.forward*(1.1f+i*.14f);
                if(NavMesh.SamplePosition(request,out var hit,.4f,NavMesh.AllAreas)&&Clear(hit.position)){point=hit.position;return true;}
            }
            // Project onto this settlement's existing navigation, then search a bounded ring without overlapping troops.
            if(NavMesh.SamplePosition(anchor,out var nearest,14,NavMesh.AllAreas)&&
                Vector3.Distance(nearest.position,PlayerSettlementTravel.Origin)<42)
                for(var ring=0;ring<6;ring++)for(var n=0;n<16;n++)
                {
                    var request=nearest.position+Quaternion.Euler(0,index*57+n*22.5f,0)*Vector3.forward*(.7f+ring*.75f);
                    if(NavMesh.SamplePosition(request,out var hit,.6f,NavMesh.AllAreas)&&Clear(hit.position)){point=hit.position;return true;}
                }
            point=default;return false;
        }
        public bool KingdomOrder(string order)
        {
            if(!KingdomDefense||!Active||session.Paused||session.WorldUiOpen)return false;
            if(SelectedAllies==0)SelectAll();
            var chosen=soldiers.Where(s=>s.Team==0&&!s.Hero&&Health(s)>0&&s.Unit.IsSelected).ToArray();
            if(order=="attack")
            {
                var enemy=soldiers.FirstOrDefault(s=>s.Team==1&&Health(s)>0&&s.Unit.gameObject.activeInHierarchy);
                return enemy!=null&&WorldCommand(enemy.Unit.transform.position,enemy.Unit.GetComponentInChildren<Collider>());
            }
            var destination=order=="regroup"?sharedHero.transform.position:DefensePost;
            var accepted=WorldCommand(destination,null);
            foreach(var actor in chosen){actor.FollowHero=order=="follow";actor.Post=destination;actor.HoldPost=order=="defend";actor.PatrolPost=order=="patrol";}
            return accepted;
        }
        private bool TickKingdomOrder(Soldier s)
        {
            if(!KingdomDefense||s.Team!=0||s.Hero)return false;
            if(s.PatrolPost)
            {
                var nearby=soldiers.Any(e=>e.Team==1&&IsLive(e)&&Vector3.Distance(e.Unit.transform.position,s.Unit.transform.position)<6);
                if(!nearby)
                {
                    var at=s.Post+Vector3.right*(s.PatrolSide%2==0?3.5f:-3.5f);
                    if(Vector3.Distance(s.Unit.transform.position,at)<1)s.PatrolSide++;
                    if(Time.time>=s.RepathAt){s.RepathAt=Time.time+.7f;s.Unit.TryMoveTo(at);s.MoveOrder=true;}
                    return true;
                }
            }
            if(s.FollowHero)
            {
                var at=sharedHero.transform.position-sharedHero.transform.forward*1.8f;
                if(Vector3.Distance(s.Unit.transform.position,at)>2.5f&&Time.time>=s.RepathAt)
                {s.RepathAt=Time.time+.7f;s.Unit.TryMoveTo(at);s.MoveOrder=true;return true;}
            }
            if(s.HoldPost&&Vector3.Distance(s.Unit.transform.position,s.Post)>6&&Time.time>=s.RepathAt)
            {s.RepathAt=Time.time+.7f;s.Unit.TryMoveTo(s.Post);s.MoveOrder=true;return true;}
            return false;
        }
    }
}
