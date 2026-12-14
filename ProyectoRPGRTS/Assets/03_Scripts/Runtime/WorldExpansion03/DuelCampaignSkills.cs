using System;
namespace Aethernia
{
    public sealed partial class TurnBattle
    {
        private readonly CampaignSkillBudget campaignBudget=new();
        private int campaignShield,campaignRally,campaignRallyUntil;
        public bool CampaignEnemyRooted{get;private set;}
        public int CampaignAccuracy=>Round<=campaignRallyUntil?campaignRally:0;
        public int CampaignCooldown(string id)=>campaignBudget.Remaining(id,Round);
        public bool CanCampaignSkill(CampaignSkillDefinition d,int level)=>Phase==TurnPhase.Player&&!Finished&&ActionAvailable&&
            campaignBudget.Ready(d,profile.Id,level,TechniqueFocus,Round);
        public bool UseCampaignSkill(CampaignSkillDefinition d,int level,float distance,bool clear)
        {
            if(!CanCampaignSkill(d,level))return false;
            var offensive=d.Effect==CampaignSkillEffect.Root||d.Effect==CampaignSkillEffect.Blast;
            if(offensive&&(!clear||float.IsNaN(distance)||float.IsInfinity(distance)||distance<0||distance>d.Range))return false;
            if(d.Effect==CampaignSkillEffect.Recovery&&HeroHealth>=profile.Health)return false;
            switch(d.Effect)
            {
                case CampaignSkillEffect.Guard:
                    campaignShield=d.Magnitude;guarding=true;
                    LastHeroResolution=new CombatResolution(++sequence,CombatSide.Player,CombatActionKind.Guard);break;
                case CampaignSkillEffect.Rally:
                    campaignRally=d.Magnitude;campaignRallyUntil=Round+1;
                    LastHeroResolution=new CombatResolution(++sequence,CombatSide.Player,CombatActionKind.Guard);break;
                case CampaignSkillEffect.Step:
                    MovementRemaining+=d.Magnitude;HeroDisengaged=true;
                    LastHeroResolution=new CombatResolution(++sequence,CombatSide.Player,CombatActionKind.Move);break;
                case CampaignSkillEffect.Recovery:
                    var beforeHealth=HeroHealth;HeroHealth=Math.Min(profile.Health,HeroHealth+d.Magnitude);
                    LastHeroResolution=new CombatResolution(++sequence,CombatSide.Player,CombatActionKind.Recover,healing:HeroHealth-beforeHealth,before:beforeHealth,after:HeroHealth);break;
                case CampaignSkillEffect.Root:
                case CampaignSkillEffect.Blast:
                    var roll=random.Next(1,21);var modifier=HeroActionRules.Accuracy(profile)+CampaignAccuracy;
                    var before=EnemyHealth;var hit=roll+modifier>=12;
                    if(hit)EnemyHealth=Math.Max(0,before-HeroActionRules.AttackDamage(profile,weaponBonus)-d.Magnitude);
                    if(hit&&d.Effect==CampaignSkillEffect.Root)CampaignEnemyRooted=true;
                    LastHeroResolution=new CombatResolution(++sequence,CombatSide.Player,CombatActionKind.Attack,roll,hit,before-EnemyHealth,0,before,EnemyHealth,modifier:modifier,defense:12);break;
                default:return false;
            }
            TechniqueFocus-=d.Focus;ActionAvailable=false;LastAbilityId=d.Id;campaignBudget.Spend(d,Round);
            if(Finished)Phase=TurnPhase.Finished;Message=d.Title+" · foco "+TechniqueFocus;return true;
        }
    }
}
