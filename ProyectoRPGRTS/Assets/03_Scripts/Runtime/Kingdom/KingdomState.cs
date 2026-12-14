using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aethernia
{
    // No faction/kingdom identity is reused as a numeric settlement level.
    [Serializable] public sealed class KingdomSettings
    {
        public int ActiveCompanions = 2, InitialResidents = 2, ResidentsPerHouse = 2, MaximumResidents = 16;
        public int FarmSlots = 3, WorkshopSlots = 2, ImprovedHousing = 6, ImprovedCenter = 6;
        public int PromotionGold = 20, PromotionWood = 12, PromotionFood = 8;
        public int PromotionMinimumBuildings = 4, PromotionProduced = 2;
        public int LevelThreeGold = 80, LevelThreeWood = 60, LevelThreeFood = 30;
        public float WorkSeconds = 5, TrainingSeconds = 10, ImprovedTrainingSeconds = 6;
        public int FortressMilitaryLimit=8, FortressImprovedBuildings=3, FortressCenterPopulation=8;
        public float RemoteCycleSeconds=15;
        public int ChapterSupplies=3;
        public int MaximumQueue = 3, ExpeditionFood = 2, ExpeditionGoldReward = 15, ExpeditionWoodReward = 10;
        public string CompanionName = "Ilan", CompanionRole = "archer";
    }
    public enum ResidentTask { Available, GoingToWork, Working, Carrying, Resting, NoTask }
    [Serializable] public sealed class ResidentRecord
    {
        public string Id;
        public int Building = -1, Cargo;
        public ResidentTask Task;
        public Vector3 Position;
        public float WorkRemaining,RemoteSeconds;
    }
    [Serializable] public sealed class TrainingOrder
    {
        public string Id, Role;
        public float Remaining;
    }
    [Serializable] public sealed class KingdomProgress
    {
        public int Revision, KingdomLevel;
        public int WorkCompleted,ShortageCycles;
        public bool WorkActive,WorkCollected;
        public float NextTradeAt,UpkeepSeconds;
        public int Level { get=>KingdomLevel; set=>KingdomLevel=value; }
        public KingdomEvolutionProgress Evolution=new();
        public List<ResidentRecord> Residents = new();
        public List<TrainingOrder> Training = new();
    }
}
