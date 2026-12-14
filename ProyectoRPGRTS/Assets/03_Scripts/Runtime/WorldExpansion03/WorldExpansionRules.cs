using System;
using UnityEngine;
namespace Aethernia
{
    public enum CampaignSkillEffect { Guard,Rally,Root,Blast,Step,Recovery }
    [Serializable]public sealed class CampaignSkillDefinition
    {
        public string Id,Title,ClassId;public CampaignSkillEffect Effect;
        public int Focus,CooldownRounds,MinimumLevel,Magnitude;public float Range,Radius;
        public CampaignSkillDefinition(string id,string title,string owner,CampaignSkillEffect effect,int focus,int cooldown,int level,int magnitude,float range=0,float radius=0)
        {Id=id;Title=title;ClassId=owner;Effect=effect;Focus=focus;CooldownRounds=cooldown;MinimumLevel=level;Magnitude=magnitude;Range=range;Radius=radius;}
    }
    [CreateAssetMenu(menuName="Aethernia/World Expansion 03")]
    public sealed class WorldExpansionRules:ScriptableObject
    {
        public TerrainData EasternTerrain,RuinsOpeningTerrain;
        public GameObject SkeletonMelee,SkeletonArcher,SkeletonMage;
        public int[] ExtendedExperience={0,12,32,60,100,150};
        public int MissionExperience=12,SideExperience=4,BossHealth=52,BossDamage=5,BossArmour=2;
        public float BossRadius=2.8f,RegionalCycle=15,ThreatDecisionInterval=.5f,ThreatLeash=12,ThreatDetection=6;
        public int DoctrineChangeGold=5,EconomicYield=1,EconomicTrainingPenalty=2,MilitaryTrainingBonus=2,MilitaryYieldPenalty=1;
        public int SideLimit=3,SideCooldown=120;
        public CampaignSkillDefinition[] Skills={
            new("iron-guard","Guardia defensiva","warrior",CampaignSkillEffect.Guard,1,2,3,2),
            new("war-cry","Grito de guerra","warrior",CampaignSkillEffect.Rally,1,3,4,2,5),
            new("binding-rune","Runa de inmovilización","mage",CampaignSkillEffect.Root,1,3,3,2,6),
            new("elemental-burst","Explosión elemental","mage",CampaignSkillEffect.Blast,2,3,4,3,7,2),
            new("swift-step","Paso veloz","monk",CampaignSkillEffect.Step,1,2,3,2),
            new("inner-discipline","Disciplina interior","monk",CampaignSkillEffect.Recovery,1,3,4,4,4)};
        public CampaignEnemyDefinition[] Enemies=CampaignEnemyDefinition.Defaults();
        private static readonly CampaignEnemyDefinition[] fallbackEnemies=CampaignEnemyDefinition.Defaults();
        public CampaignEnemyDefinition Enemy(string id)=>Array.Find(Enemies??fallbackEnemies,e=>e.Id==id)??Array.Find(fallbackEnemies,e=>e.Id==id);
        private static WorldExpansionRules shared;
        public static WorldExpansionRules Shared=>shared!=null?shared:(shared=Resources.Load<WorldExpansionRules>("AetherniaWorldExpansion03"));
        public CampaignSkillDefinition Skill(string id)=>Array.Find(Skills,s=>s.Id==id);
    }
}
