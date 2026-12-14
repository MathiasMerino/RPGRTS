using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aethernia
{
    [Serializable] public sealed class ItemStack
    {
        public string Id;
        public int Count;
        public ItemStack(string id, int count) { Id = id; Count = count; }
    }
    [Serializable] public sealed class BuildingRecord
    {
        public string Id;
        public Vector3 Position;
        public int Level=1;
        public bool ProductionPaused;
        public string CultureId="";
        public BuildingRecord(string id, Vector3 position) { Id = id; Position = position; }
    }
    [Serializable] public sealed class RecruitRecord
    {
        public string Id,Role;
        public string DisplayName = "", SpecialId = "";
        public string RaceId="",CultureId="";
        public int Health=10;
        public int Level=1,Experience;
        public bool InParty;
        public int CompanionTactic;
        public bool Automatic;
        public string MainWeapon="",BodyArmour="",OrderTarget="";
        public CompanionOrder Order;
        public Vector3 LogicalPosition;
    }
    [Serializable] public sealed class PrototypeState
    {
        public int Version = 1;
        public string Name = "Aventurero";
        public string ClassId = "warrior";
        public string RaceId = "human";
        // JsonUtility serializa clases anidadas por valor y no conserva null: presencia explícita.
        public bool HasDemoProgress;
        public DemoProgress Demo;
        public bool InPlayerSettlement;
        public KingdomProgress Kingdom = new();
        public WorldCampaignProgress Campaign03 = new();
        public int ProgressionRevision;
        public int IdentityRevision;
        public int Experience;
        public int HeroLevel=1;
        public List<SkillRank> Skills=new List<SkillRank>();
        public string Accessory="";
        public string Offhand="",Helmet="",Gloves="",Boots="",Trinket="";
        public int Health = 24;
        public int Gold = 50;
        public int Wood = 20;
        public int Food = 10;
        public float WorldSeconds;
        public int ProductionCycle;
        public int ReputationA;
        public int ReputationB;
        public string Weapon = "";
        public string Armour = "";
        public Vector3 HeroPosition = new Vector3(-5, 0, -4);
        public List<string> Facts = new List<string>();
        public List<EnemyLootRecord> EnemyLoot = new List<EnemyLootRecord>();
        public List<ItemStack> Items = new List<ItemStack> { new ItemStack("ration", 2) };
        public List<BuildingRecord> Buildings = new List<BuildingRecord>();
        public List<RecruitRecord> Army = new List<RecruitRecord>();
        public List<RecruitRecord> Companions = new List<RecruitRecord>();
        public List<string> ArmySelection = new List<string>();
        public List<TerritoryRecord> Territories = new List<TerritoryRecord>();
        public string CultureId = "", FactionId = "player-company", KingdomId = "";
    }
}
