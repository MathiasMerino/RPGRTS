using System;
using System.Collections.Generic;
using System.Linq;
namespace Aethernia
{
    public sealed partial class GroupTurnSequence
    {
        private readonly CampaignSkillBudget campaignBudget=new();
        private readonly Dictionary<string,int> campaignShields=new();
        private readonly Dictionary<string,(int Bonus,int UntilRound)> campaignRally=new();
        private readonly HashSet<string> campaignRoots=new();
        private readonly List<CampaignAbilityHit> campaignHits=new();
        public IReadOnlyList<CampaignAbilityHit> CampaignHits=>campaignHits;
        public int CampaignCooldown(string id)=>campaignBudget.Remaining(id,Round);
        public bool CampaignRooted(TacticalCombatant actor)=>actor!=null&&campaignRoots.Contains(actor.Id);
        public int CampaignDefense(TacticalCombatant actor)=>campaignShields.TryGetValue(actor.Id,out var value)?value:0;
        public int CampaignAccuracy(TacticalCombatant actor)=>campaignRally.TryGetValue(actor.Id,out var value)&&Round<=value.UntilRound?value.Bonus:0;
        private void CampaignStartTurn(){campaignShields.Remove(Current.Id);if(CampaignRooted(Current))MovementRemaining=0;}
        public void SelectCampaignResolution(int index)=>LastResolution=campaignHits[index].Resolution;
        public bool CanCampaignSkill(CampaignSkillDefinition d,int level)=>!Finished&&Current.Hero&&ActionAvailable&&
            campaignBudget.Ready(d,Current.Profile.Id,level,TechniqueFocus,Round);
        public bool UseCampaignSkill(CampaignSkillDefinition d,int level,TacticalCombatant target,float distance,bool clear,
            Func<TacticalCombatant,float> proximity)
        {
            if(!CanCampaignSkill(d,level))return false;
            var offensive=d.Effect==CampaignSkillEffect.Root||d.Effect==CampaignSkillEffect.Blast;
            if(offensive&&(target==null||!Contains(target)||!target.Hostile||target.Health<=0||!clear||
                float.IsNaN(distance)||float.IsInfinity(distance)||distance<0||distance>d.Range))return false;
            var friends=Members.Where(m=>!m.Hostile&&m.Health>0&&(m==Current||proximity!=null&&proximity(m)<=d.Range)).ToArray();
            if(d.Effect==CampaignSkillEffect.Recovery&&!friends.Any(m=>m.Health<m.Profile.Health))return false;
            campaignHits.Clear();
            switch(d.Effect)
            {
                case CampaignSkillEffect.Guard:
                    Current.Guarding=true;campaignShields[Current.Id]=d.Magnitude;
                    Add(Current,new CombatResolution(++sequence,CombatSide.Player,CombatActionKind.Guard));break;
                case CampaignSkillEffect.Rally:
                    foreach(var ally in friends){campaignRally[ally.Id]=(d.Magnitude,Round+1);Add(ally,new CombatResolution(++sequence,CombatSide.Player,CombatActionKind.Guard));}
                    break;
                case CampaignSkillEffect.Step:
                    MovementRemaining+=d.Magnitude;Current.Disengaged=true;
                    Add(Current,new CombatResolution(++sequence,CombatSide.Player,CombatActionKind.Move));break;
                case CampaignSkillEffect.Recovery:
                    foreach(var ally in friends.Where(m=>m.Health<m.Profile.Health))
                    {
                        var before=ally.Health;ally.Health=Math.Min(ally.Profile.Health,before+d.Magnitude);
                        Add(ally,new CombatResolution(++sequence,CombatSide.Player,CombatActionKind.Recover,healing:ally.Health-before,before:before,after:ally.Health));
                    }break;
                case CampaignSkillEffect.Root:
                case CampaignSkillEffect.Blast:
                    var victims=Members.Where(m=>m.Hostile&&m.Health>0&&(m==target||
                        d.Effect==CampaignSkillEffect.Blast&&proximity!=null&&proximity(m)<=d.Radius)).ToArray();
                    foreach(var victim in victims)
                    {
                        var roll=random.Next(1,21);var modifier=HeroActionRules.Accuracy(Current.Profile)+CampaignAccuracy(Current);
                        var defense=HeroActionRules.Defense(victim.Profile)+victim.Armour+CampaignDefense(victim);
                        var before=victim.Health;var hit=roll+modifier>=defense;
                        if(hit)victim.Health=Math.Max(0,before-HeroActionRules.GuardedDamage(
                            HeroActionRules.AttackDamage(Current.Profile,Current.Weapon)+d.Magnitude,victim.Guarding,HeroActionRules.GuardReduction(victim.Profile)));
                        if(hit&&victim.Health>0&&d.Effect==CampaignSkillEffect.Root)campaignRoots.Add(victim.Id);
                        Add(victim,new CombatResolution(++sequence,CombatSide.Player,CombatActionKind.Attack,roll,hit,before-victim.Health,0,before,victim.Health,victim.Guarding&&hit,modifier,defense));
                        victim.Guarding=false;
                    }break;
                default:return false;
            }
            TechniqueFocus-=d.Focus;ActionAvailable=false;campaignBudget.Spend(d,Round);return true;
        }
        private void Add(TacticalCombatant target,CombatResolution result){LastResolution=result;campaignHits.Add(new CampaignAbilityHit(target,result));}
    }
}
