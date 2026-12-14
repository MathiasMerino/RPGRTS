using System;
using System.Collections.Generic;
namespace Aethernia
{
    public sealed class CampaignSkillBudget
    {
        private readonly Dictionary<string,int> next=new();
        public int Remaining(string id,int round)=>next.TryGetValue(id,out var at)?Math.Max(0,at-round):0;
        public bool Ready(CampaignSkillDefinition d,string owner,int level,int focus,int round)=>
            d!=null&&d.ClassId==owner&&level>=d.MinimumLevel&&d.Focus>0&&d.CooldownRounds>0&&
            d.Magnitude>0&&focus>=d.Focus&&Remaining(d.Id,round)==0;
        public void Spend(CampaignSkillDefinition d,int round)=>next[d.Id]=round+d.CooldownRounds;
    }
    public readonly struct CampaignAbilityHit
    {
        public readonly TacticalCombatant Target;public readonly CombatResolution Resolution;
        public CampaignAbilityHit(TacticalCombatant target,CombatResolution result){Target=target;Resolution=result;}
    }
}
