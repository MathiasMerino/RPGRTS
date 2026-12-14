using System.Linq;
using UnityEngine;
namespace Aethernia
{
    public sealed partial class TurnEncounter
    {
        public bool CampaignSkillsEnabled=>WorldExpansionRules.Shared!=null&&KingdomOperations.Enabled(session.State);
        public bool CanCampaignSkill(CampaignSkillDefinition skill)=>skill!=null&&CampaignSkillsEnabled&&ProgressionOperations.HasCampaignTalent(session.State,skill.Id)&&!session.WorldUiOpen&&
            (InGroup?GroupReady()&&Group.CanCampaignSkill(skill,session.State.HeroLevel):
            Ready()&&Battle.CanCampaignSkill(skill,session.State.HeroLevel));
        public int CampaignCooldown(string id)=>InGroup?Group.CampaignCooldown(id):Battle?.CampaignCooldown(id)??0;
        public bool CampaignSkill(string id)
        {
            var skill=WorldExpansionRules.Shared?.Skill(id);
            if(skill==null||!CanCampaignSkill(skill))return false;
            if(InGroup)
            {
                var source=GroupUnit(Group.Current.Id);var target=Group.Members.FirstOrDefault(m=>m.Id==groupTarget&&m.Health>0);
                var victim=target==null?null:GroupUnit(target.Id);
                var offensive=skill.Effect==CampaignSkillEffect.Root||skill.Effect==CampaignSkillEffect.Blast;
                var origin=offensive&&victim!=null?victim.transform.position:source.transform.position;
                float Proximity(TacticalCombatant member)
                {
                    var actor=GroupUnit(member.Id);
                    if(offensive&&member!=target&&victim!=null&&!HasClearAttackLine(victim,actor))return float.PositiveInfinity;
                    return Vector3.Distance(actor.transform.position,origin);
                }
                if(!Group.UseCampaignSkill(skill,session.State.HeroLevel,target,victim==null?0:Vector3.Distance(source.transform.position,victim.transform.position),
                    !offensive||victim!=null&&HasClearAttackLine(source,victim),Proximity))return false;
                for(var i=0;i<Group.CampaignHits.Count;i++)
                {Group.SelectCampaignResolution(i);GroupPresent(Group.Current,Group.CampaignHits[i].Target);}
                session.Say(skill.Title+" · foco "+TechniqueFocus+" · reutilización "+skill.CooldownRounds+" rondas.");
                GroupRefresh();return true;
            }
            if(!Battle.UseCampaignSkill(skill,session.State.HeroLevel,Vector3.Distance(hero.transform.position,EnemyPosition),
                !NeedsTarget(skill)||TargetSelected&&HasClearAttackLine(hero,enemy)))return false;
            var cue=skill.Effect==CampaignSkillEffect.Recovery?EncounterCue.Recover:
                NeedsTarget(skill)?EncounterCue.Attack:EncounterCue.Guard;
            Show(cue,Battle.LastHeroResolution);Publish(Battle.LastHeroResolution);Sync();return true;
        }
        private static bool NeedsTarget(CampaignSkillDefinition d)=>d.Effect==CampaignSkillEffect.Root||d.Effect==CampaignSkillEffect.Blast;
    }
}
