using System;
namespace Aethernia
{
    public static partial class ProgressionOperations
    {
        public const string ActiveTreeRevision="v111:active-tree";
        private const string LegacyTechnique="v111:known-technique:";
        public static string ActiveTalentId(CampaignSkillDefinition skill)=>skill.ClassId+"-active-"+skill.Id;
        public static string ActiveEffectDescription(CampaignSkillDefinition skill)=>skill.Effect switch
        {CampaignSkillEffect.Guard=>"Mejora tu defensa",CampaignSkillEffect.Rally=>"Refuerza ataques aliados",CampaignSkillEffect.Root=>"Inmoviliza al objetivo",CampaignSkillEffect.Blast=>"Daño en área",CampaignSkillEffect.Step=>"Movimiento adicional",CampaignSkillEffect.Recovery=>"Recuperación del grupo",_=>"Técnica de clase"};
        public static CampaignSkillDefinition ActiveDefinition(PrototypeState s,string id)
        {
            if(s==null||id==null||!s.Facts.Contains(ActiveTreeRevision))return null;var prefix=s.ClassId+"-active-";
            if(!id.StartsWith(prefix,StringComparison.Ordinal))return null;var skill=WorldExpansionRules.Shared?.Skill(id.Substring(prefix.Length));return skill?.ClassId==s.ClassId?skill:null;
        }
        public static bool HasCampaignTalent(PrototypeState s,string id)
        {
            if(!s.Facts.Contains(ActiveTreeRevision))return true;
            return s.Facts.Contains(LegacyTechnique+id)||s.Skills.Exists(x=>x.Id==s.ClassId+"-active-"+id&&x.Rank==1);
        }
        public static bool CanLearnCampaignTalent(PrototypeState s,CampaignSkillDefinition skill)=>skill!=null&&skill.ClassId==s.ClassId&&s.HeroLevel>=skill.MinimumLevel&&AvailablePoints(s)>0&&!HasCampaignTalent(s,skill.Id)&&s.Facts.Contains(ActiveTreeRevision);
        public static bool ValidActiveTalent(PrototypeState s,SkillRank rank)
        {
            if(!rank.Id.StartsWith(s.ClassId+"-active-",StringComparison.Ordinal))return true;var skill=ActiveDefinition(s,rank.Id);return skill!=null&&rank.Rank==1&&s.HeroLevel>=skill.MinimumLevel;
        }
        public static bool MigrateActiveTalents(PrototypeState s)
        {
            if(s.ProgressionRevision!=1||s.Facts.Contains(ActiveTreeRevision)||WorldExpansionRules.Shared==null)return false;
            // Existing characters retain every technique that their previous level already allowed.
            // No ranks, attributes, points, inventory, currency or narrative rewards are granted here.
            foreach(var skill in WorldExpansionRules.Shared.Skills)if(skill.ClassId==s.ClassId&&skill.MinimumLevel<=s.HeroLevel&&!s.Facts.Contains(LegacyTechnique+skill.Id))s.Facts.Add(LegacyTechnique+skill.Id);
            s.Facts.Add(ActiveTreeRevision);return true;
        }
    }
}
