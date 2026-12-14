using System;
using System.Linq;
namespace Aethernia
{
    public static class WorldCampaignRewards
    {
        public static int Experience(PrototypeState s,string fact)
        {
            if(!WorldCampaignState.Growth(s))return 0;var rules=WorldExpansionRules.Shared;if(rules==null)return 0;
            if(fact==MasterCampaignRules.FourDone||fact==MasterCampaignRules.Victory)return rules.MissionExperience;
            if(fact=="wge03:scout-reward"||fact=="wge03:convoy-claimed"||fact=="wge03:assault-report"||fact=="wge03:chapter-done")return rules.MissionExperience;
            foreach(var prefix in new[]{"wge03:side-delivery:","wge03:side-threat:"})
                if(fact.StartsWith(prefix,StringComparison.Ordinal)&&int.TryParse(fact.Substring(prefix.Length),out var index)&&index>=1&&index<=3&&fact==prefix+index)return rules.SideExperience;
            return 0;
        }
    }
    public static partial class ProgressionOperations
    {
        private static int[] Thresholds(PrototypeState s,ProgressionRules rules)=>WorldCampaignState.Growth(s)&&WorldExpansionRules.Shared!=null?WorldExpansionRules.Shared.ExtendedExperience:rules.ExperienceThresholds;
        public static int MaximumExperienceFor(PrototypeState s,ProgressionRules rules){var levels=Thresholds(s,rules);return levels[levels.Length-1];}
        public static int MaximumSkillRankFor(PrototypeState s,ProgressionRules rules)=>WorldCampaignState.Growth(s)?3:rules.MaximumSkillRank;
        public static int LevelForExperience(PrototypeState s,ProgressionRules rules)
        {var levels=Thresholds(s,rules);var level=1;for(var i=1;i<levels.Length;i++)if(s.Experience>=levels[i])level=i+1;return level;}
        public static bool ReconcileExtendedCap(PrototypeState s,ProgressionRules rules)
        {
            if(!WorldCampaignState.Growth(s)||s.ProgressionRevision!=1||rules==null)return false;
            var sum=0;
            foreach(var fact in s.Facts.Where(f=>f.StartsWith(LedgerPrefix,StringComparison.Ordinal)))
            {var source=fact.Substring(LedgerPrefix.Length);var reward=Reward(s,rules,source);if(reward==null||!s.Facts.Contains(source))return false;sum+=reward.Amount;}
            s.Experience=Math.Min(MaximumExperienceFor(s,rules),sum);s.HeroLevel=LevelForExperience(s,rules);
            TroopProgression.ReconcileLedger(s);return true;
        }
    }
    public static partial class EquipmentOperations
    {
        public static bool CanForgeSigil(PrototypeState s)=>s.ProgressionRevision==1&&s.Gold>=6&&WorldOperations.CanAdd(s,"warden-sigil",1)&&Owns(s,"umbral-shard")&&s.Buildings.Any(b=>b.Id=="workshop"&&b.Level==2);
        public static bool ForgeSigil(PrototypeState s)
        {
            if(!CanForgeSigil(s))return false;
            Remove(s,"umbral-shard");WorldOperations.AddItem(s,"warden-sigil",1);s.Gold-=6;return true;
        }
    }
}
