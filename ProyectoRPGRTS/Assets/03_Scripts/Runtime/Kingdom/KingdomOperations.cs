using System;
using System.Linq;
using UnityEngine;

namespace Aethernia
{
    public static class KingdomOperations
    {
        public const string CompanionId = "kingdom-ilan", Supplies = "kingdom:expedition-supplies",
            Visited = "kingdom:expedition-visited", Encounter = "kingdom:expedition-encounter",
            Reward = "kingdom:expedition-reward", Promoted = "kingdom:level-two";

        public static bool Enabled(PrototypeState s) => s?.Kingdom?.Revision == 1;
        public static void Migrate(PrototypeState s, SettlementRules rules)
        {
            s.Kingdom ??= new KingdomProgress();
            s.Kingdom.Residents ??= new();s.Kingdom.Training ??= new();
            if (s.Kingdom.Revision == 0)
            {
                s.Kingdom.Revision = 1;
                s.Kingdom.Level = 1;
                // Migrate excess active companions into reserve, preserving every identity and all equipment/health.
                var active=0;
                foreach(var c in s.Companions.Where(c=>c.InParty))
                    if(active++>=rules.Foundation.ActiveCompanions)c.InParty=false;
            }
            KingdomEvolutionOps.Ensure(s);
            Reconcile(s,rules);
        }
        public static int CivilianCapacity(PrototypeState s, SettlementRules rules) =>
            s.Buildings.Sum(b => b.Id == "townhall" ? (s.Kingdom.Level>=3?rules.Foundation.FortressCenterPopulation:b.Level==2 ? rules.Foundation.ImprovedCenter : rules.CenterPopulation) :
                b.Id == "house" ? (b.Level==2 ? rules.Foundation.ImprovedHousing : rules.HousingPopulation) : 0);
        public static int Assigned(PrototypeState s, int index) => s.Kingdom.Residents.Count(r=>r.Building==index);
        public static int DeliveryAmount(BuildingRecord b,SettlementRules rules)
        {
            var profile=rules.Find(b.Id);
            if(profile==null)return 0;
            if(profile.GoldPerCycle>0)return profile.GoldPerCycle*b.Level;
            if(profile.FoodPerCycle>0)return profile.FoodPerCycle*b.Level;
            var culture=rules.Civilizations?.Culture(b.CultureId);
            return Math.Max(0,profile.WoodPerCycle+(culture?.Building==b.Id?culture.WoodBonus:0))*b.Level;
        }
        public static int WorkerLimit(BuildingRecord b, SettlementRules rules) =>
            b?.Id=="goldmine"?2:b?.Id == "farm" ? rules.Foundation.FarmSlots : b?.Id == "workshop" ? rules.Foundation.WorkshopSlots : 0;

        public static void Reconcile(PrototypeState s,SettlementRules rules)
        {
            if(!Enabled(s))return;
            var residents=s.Kingdom.Residents;
            foreach(var r in residents)
                if(r.Building>=s.Buildings.Count || r.Building>=0 && (ProductionAutomation.Paused(s,s.Buildings[r.Building]) || WorkerLimit(s.Buildings[r.Building],rules)==0))
                    Release(r);
            if(!SettlementOperations.Has(s,"townhall"))return;
            var desired=Math.Min(rules.Foundation.MaximumResidents,rules.Foundation.InitialResidents +
                s.Buildings.Where(b=>b.Id=="house").Sum(b=>rules.Foundation.ResidentsPerHouse+(rules.Management08&&b.Level==2?2:0)));
            desired=Math.Min(desired,Math.Max(residents.Count,CivilianCapacity(s,rules)-s.Army.Sum(a=>rules.PopulationCost(a.Role))-
                s.Kingdom.Training.Sum(q=>rules.PopulationCost(q.Role))));
            while(residents.Count<desired)
                residents.Add(new ResidentRecord{Id=Guid.NewGuid().ToString("N"),Position=new Vector3(-3,0,-3)});
        }
        private static void Release(ResidentRecord r)
        {r.Building=-1;r.Cargo=0;r.WorkRemaining=0;r.RemoteSeconds=0;r.Task=ResidentTask.Available;}
        public static bool Assign(PrototypeState s,SettlementRules rules,int index)
        {
            if(!Enabled(s)||index<0||index>=s.Buildings.Count)return false;
            Reconcile(s,rules);
            var b=s.Buildings[index];
            var available=s.Kingdom.Residents.FirstOrDefault(r=>r.Building<0);
            if(ProductionAutomation.Paused(s,b)||available==null||Assigned(s,index)>=WorkerLimit(b,rules))return false;
            available.Building=index;available.Task=ResidentTask.GoingToWork;
            return true;
        }
        public static bool Unassign(PrototypeState s,int index)
        {
            if(!Enabled(s))return false;
            var r=s.Kingdom.Residents.LastOrDefault(r=>r.Building==index);
            if(r==null)return false;
            Release(r);return true;
        }
        public static bool CanPromote(PrototypeState s,SettlementRules r) => Enabled(s) &&
            s.Kingdom.Level==1 && s.Facts.Contains("ch01:done-provisions") &&
            SettlementOperations.Has(s,"townhall") && SettlementOperations.Has(s,"house") &&
            s.Buildings.Count>=r.Foundation.PromotionMinimumBuildings && (ProductionAutomation.Enabled(s)?ProductionAutomation.Organized(s):s.Demo.Produced>=r.Foundation.PromotionProduced) &&
            s.Gold>=r.Foundation.PromotionGold && s.Wood>=r.Foundation.PromotionWood && s.Food>=r.Foundation.PromotionFood;
        public static bool Promote(PrototypeState s,SettlementRules rules)
        {
            if(!CanPromote(s,rules))return false;
            s.Gold-=rules.Foundation.PromotionGold;s.Wood-=rules.Foundation.PromotionWood;s.Food-=rules.Foundation.PromotionFood;
            s.Kingdom.Level=2;s.Facts.Add(Promoted);return true;
        }
        public static bool CanUpgrade(PrototypeState s,SettlementRules rules,BuildingRecord b) =>
            Enabled(s)&&s.Kingdom.Level>=2&&b!=null&&s.Buildings.Contains(b)&&b.Level==1&&
            b.Id!="palisade"&&rules.Find(b.Id)!=null&&s.Gold>=rules.UpgradeGold&&s.Wood>=rules.UpgradeWood;
        public static bool Upgrade(PrototypeState s,SettlementRules rules,BuildingRecord b)
        {
            if(!CanUpgrade(s,rules,b))return false;
            s.Gold-=rules.UpgradeGold;s.Wood-=rules.UpgradeWood;b.Level=2;if(rules.Management08)Reconcile(s,rules);return true;
        }

        public static bool CanQueue(PrototypeState s,SettlementRules rules,string role) => Enabled(s) &&
            (SettlementRules.KnownRole(role)||rules.Civilizations?.MilitaryRole(role)!=null)&&SettlementOperations.Has(s,"barracks")&&s.Facts.Contains("ch01:captain")&&
            s.Kingdom.Training.Count<rules.Foundation.MaximumQueue&&s.Army.Count+s.Kingdom.Training.Count<KingdomEvolutionOps.MilitaryLimit(s,rules)&&
            SettlementOperations.HasPopulationRoom(s,rules,role)&&s.Gold>=rules.GoldCost(role)&&s.Food>=rules.FoodCost(role);
        public static bool Queue(PrototypeState s,SettlementRules rules,string role)
        {
            if(!CanQueue(s,rules,role)||rules.Civilizations?.Unit(role)!=null&&KingdomManagementOperations.RecruitmentError(s,rules,role)!=null)return false;
            s.Gold-=rules.GoldCost(role);s.Food-=rules.FoodCost(role);
            s.Kingdom.Training.Add(new TrainingOrder{Id=Guid.NewGuid().ToString("N"),Role=role,
                Remaining=CampaignKingdomOperations.Training(s,rules)});
            return true;
        }
        public static void AdvanceTraining(PrototypeState s,SettlementRules rules,float seconds)
        {
            if(!Enabled(s)||!SettlementOperations.Has(s,"barracks")||s.Kingdom.Training.Count==0||seconds<=0)return;
            var remaining=seconds*KingdomManagementOperations.TrainingRate(s,rules);
            while(s.Kingdom.Training.Count>0&&remaining>0)
            {
                var q=s.Kingdom.Training[0];
                var used=Math.Min(remaining,q.Remaining);
                q.Remaining-=used;remaining-=used;
                if(q.Remaining>.0001f)break;
                var unit=new RecruitRecord{Id=q.Id,Role=q.Role,Health=rules.Units?.Find(q.Role)?.Health??10};
                var cultural=rules.Civilizations?.Unit(q.Role);
                if(cultural!=null){unit.RaceId=cultural.RaceId;unit.CultureId=cultural.CultureId;}else CivilizationOperations.IdentifyCompanion(unit,rules.Civilizations);
                s.Army.Add(unit);s.Kingdom.Training.RemoveAt(0);
            }
        }
        public static bool RecruitCompanion(PrototypeState s,SettlementRules rules,RtsDemoRules roles)
        {
            if(!Enabled(s)||!s.Facts.Contains("ch01:done-mill")||!SettlementOperations.Has(s,"townhall")||
                s.Companions.Any(c=>c.SpecialId==CompanionId))return false;
            var known=s.Companions.FirstOrDefault(c=>c.Role==rules.Foundation.CompanionRole);
            if(known!=null) {known.SpecialId=CompanionId;known.DisplayName=rules.Foundation.CompanionName;return true;}
            if(s.Companions.Count>=3)return false;
            var role=roles.Find(rules.Foundation.CompanionRole);
            if(role==null)return false;
            var recruit=new RecruitRecord{Id=Guid.NewGuid().ToString("N"),Role=role.Id,DisplayName=rules.Foundation.CompanionName,
                SpecialId=CompanionId,Health=role.Health,CompanionTactic=1,InParty=s.Companions.Count(c=>c.InParty)<rules.Foundation.ActiveCompanions};
            CivilizationOperations.IdentifyCompanion(recruit,roles.Civilizations);
            s.Companions.Add(recruit);return true;
        }
        public static bool PrepareExpedition(PrototypeState s,SettlementRules rules)
        {
            if(!Enabled(s)||!s.Facts.Contains("ch01:done-mill")||!SettlementOperations.Has(s,"townhall")||
                !s.Companions.Any(c=>c.SpecialId==CompanionId&&c.InParty&&c.Health>0)||
                s.Facts.Contains(Supplies)||s.Food<rules.Foundation.ExpeditionFood)return false;
            s.Food-=rules.Foundation.ExpeditionFood;s.Facts.Add(Supplies);return true;
        }
        public static bool RewardExpedition(PrototypeState s,SettlementRules rules)
        {
            if(!Enabled(s)||!s.InPlayerSettlement||!s.Facts.Contains(Encounter)||s.Facts.Contains(Reward))return false;
            s.Gold=Math.Min(1000000,s.Gold+rules.Foundation.ExpeditionGoldReward);
            s.Wood+=Math.Min(rules.Foundation.ExpeditionWoodReward,Math.Max(0,SettlementOperations.Capacity(s,rules)-s.Wood));
            s.Facts.Add(Reward);return true;
        }
        public static string ExpeditionObjective(PrototypeState s)
        {
            if(s.Facts.Contains(Reward))return "La primera expedición · completada. Recursos recibidos una sola vez.";
            if(s.Facts.Contains(Encounter))return "La primera expedición · regresa a la Tierra Prometida por tus recompensas.";
            if(s.Facts.Contains(Visited))return "La primera expedición · resuelve un encuentro con Ilan en las ruinas.";
            if(s.Facts.Contains(Supplies))return "La primera expedición · viaja a las ruinas con Ilan en tu grupo.";
            return "La primera expedición · completa el molino, habla con Tarek y prepara suministros.";
        }
        public static bool NeedsReplay(PrototypeState s)=>Enabled(s)&&s.Facts.Contains(Supplies)&&
            s.Facts.Contains(Visited)&&!s.Facts.Contains(Encounter)&&s.Facts.Contains("umbral-battle-1");

        public static bool Valid(PrototypeState s,CivilizationCatalog catalog=null)
        {
            var k=s.Kingdom;
            if(k==null||k.Revision==0)return true;
            bool Finite(float n)=>!float.IsNaN(n)&&!float.IsInfinity(n);
            bool Id(string id)=>id!=null&&id.Length==32&&id.All(Uri.IsHexDigit);
            if(k.Revision!=1||k.Level<1||k.Level>3||!s.Facts.Contains(PlayerSettlementTravel.Campaign)||k.Residents==null||k.Training==null||
                k.Residents.Count>64||k.Training.Count>6||k.Training.Count+s.Army.Count>KingdomEvolutionOps.SavedMilitaryLimit(s))return false;
            if(k.Level>=2&&!s.Facts.Contains(Promoted)||k.Level==1&&s.Facts.Contains(Promoted)||k.Level==3&&(!s.Facts.Contains(KingdomEvolutionOps.LevelThree)||!s.Facts.Contains(KingdomEvolutionOps.DefenseReported)))return false;
            if(k.Evolution!=null&&(k.Evolution.Guards==null||k.Evolution.Guards.Count>8||k.Evolution.Guards.Distinct().Count()!=k.Evolution.Guards.Count||k.Evolution.Guards.Any(id=>!Id(id))||k.Evolution.DefenseLosses<0||k.Evolution.DefenseLosses>1000))return false;
            if(k.Residents.Any(r=>r==null||!Id(r.Id)||r.Building< -1||r.Building>=s.Buildings.Count||!Enum.IsDefined(typeof(ResidentTask),r.Task)||
                !Finite(r.RemoteSeconds)||r.RemoteSeconds<0||r.RemoteSeconds>120||!Finite(r.WorkRemaining)||r.WorkRemaining<0||r.WorkRemaining>600||!Finite(r.Position.sqrMagnitude)||
                r.Position.sqrMagnitude>6400||r.Cargo<0||r.Cargo>100||r.Cargo>0&&(r.Building<0||r.Task!=ResidentTask.Carrying)))return false;
            if(k.Residents.Select(r=>r.Id).Distinct().Count()!=k.Residents.Count)return false;
            if(k.Training.Any(q=>q==null||!Id(q.Id)||(!SettlementRules.KnownRole(q.Role)&&catalog?.MilitaryRole(q.Role)==null)||!Finite(q.Remaining)||q.Remaining<=0||q.Remaining>3600||
                s.Army.Any(a=>a.Id==q.Id))||k.Training.Select(q=>q.Id).Distinct().Count()!=k.Training.Count)return false;
            if(s.Companions.Any(c=>(c.DisplayName??"").Length>48||c.SpecialId!=null&&c.SpecialId!=""&&c.SpecialId!=CompanionId&&c.SpecialId!=KingdomEvolutionOps.Brann)||
                s.Companions.Count(c=>c.SpecialId==CompanionId)>1||s.Companions.Count(c=>c.SpecialId==KingdomEvolutionOps.Brann)>1||s.Companions.Any(c=>c.CompanionTactic<0||c.CompanionTactic>2))return false;
            return (!s.Facts.Contains(Visited)||s.Facts.Contains(Supplies))&&(!s.Facts.Contains(Encounter)||s.Facts.Contains(Visited))&&
                (!s.Facts.Contains(Reward)||s.Facts.Contains(Encounter));
        }
    }
}
