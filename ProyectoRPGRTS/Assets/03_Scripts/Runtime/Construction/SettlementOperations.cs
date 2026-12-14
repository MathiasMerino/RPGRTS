using System;
using System.Linq;
using UnityEngine;

namespace Aethernia
{
    // Transacciones puras; geometría y presentación permanecen en WorldConstruction/UI.
    public static class SettlementOperations
    {
        public static bool Has(PrototypeState state,string id)=>state.Buildings.Any(b=>b.Id==id);
        public static int Capacity(PrototypeState state,SettlementRules rules)=>rules.BaseStorage+state.Buildings.Sum(b=>((rules.Find(b.Id)?.Storage??0)+(b.Id==rules.Civilizations?.Culture(b.CultureId)?.Building?rules.Civilizations.Culture(b.CultureId).StorageBonus:0))*b.Level);
        internal static bool InBuildArea(Vector3 point) =>
            float.IsFinite(point.sqrMagnitude) && Mathf.Abs(point.x) <= 16 &&
            Mathf.Abs(point.z) <= 16 && Mathf.Abs(point.y) <= .2f;

        internal static string BuildError(PrototypeState state, SettlementRules rules, string id)
        {
            var blueprint = rules.Find(id);
            if (blueprint == null) return "El plano no está disponible.";
            if (state.Demo == null || state.Demo.Chapter < DemoChapter.Settlement ||
                !state.Facts.Contains("demo-camp-secured")) return "El campamento todavía no está habilitado.";
            if(id=="palisade"&&(!KingdomOperations.Enabled(state)||state.Kingdom.Level<3))return "Requiere reino nivel 3.";
            if (state.Buildings.Count >= (KingdomOperations.Enabled(state)&&state.Kingdom.Level>=3?48:32)) return "Se alcanzó el límite de edificios.";
            if (id == "townhall" && Has(state, id)) return "Ya existe un Centro del campamento.";
            if (blueprint.RequiresCenter && !Has(state, "townhall")) return "Construye primero el Centro del campamento.";
            if (state.Gold < blueprint.Gold || state.Wood < blueprint.Wood)
                return rules.Management08?KingdomManagementOperations.Missing(state,blueprint.Gold,blueprint.Wood):$"Se necesitan {blueprint.Gold} de oro y {blueprint.Wood} de madera.";
            return null;
        }

        public static bool Build(PrototypeState state, SettlementRules rules, string id, Vector3 point)
        {
            if(id=="goldmine"&&GoldMineOperations.PlacementError(state,point)!=null)return false;
            if (!InBuildArea(point) || BuildError(state, rules, id) != null) return false;
            var blueprint = rules.Find(id);
            state.Gold -= blueprint.Gold;
            state.Wood -= blueprint.Wood;
            state.Buildings.Add(new BuildingRecord(id, point)
            {
                CultureId = rules.Civilizations?.Culture(state.CultureId)?.Pilot == true ? state.CultureId : "",
                ProductionPaused = !ProductionAutomation.Enabled(state) && (blueprint.FoodPerCycle > 0 || blueprint.WoodPerCycle > 0 || blueprint.GoldPerCycle>0)
            });
            if(KingdomOperations.Enabled(state))KingdomOperations.Reconcile(state,rules);
            return true;
        }
        public static bool SetProduction(PrototypeState state,SettlementRules rules,BuildingRecord building,bool enabled)
        {
            if(ProductionAutomation.Enabled(state))return false; // Production follows real workers, inputs and capacity.
            if(building==null||!state.Buildings.Contains(building))return false;var profile=rules.Find(building.Id);
            if(profile==null||(profile.FoodPerCycle==0&&profile.WoodPerCycle==0&&profile.GoldPerCycle==0))return false;building.ProductionPaused=!enabled;
            if(KingdomOperations.Enabled(state))
            {
                KingdomOperations.Reconcile(state,rules);
                var index=state.Buildings.IndexOf(building);
                if(enabled&&KingdomOperations.Assigned(state,index)==0)KingdomOperations.Assign(state,rules,index);
            }
            return true;
        }
        public static bool Upgrade(PrototypeState state,SettlementRules rules,BuildingRecord building)
        {
            if(KingdomOperations.Enabled(state))return KingdomOperations.Upgrade(state,rules,building);
            if(building==null||!state.Buildings.Contains(building)||rules.Find(building.Id)?.Upgradeable!=true||building.Level!=1||state.Gold<rules.UpgradeGold||state.Wood<rules.UpgradeWood)return false;
            state.Gold-=rules.UpgradeGold;state.Wood-=rules.UpgradeWood;building.Level=2;return true;
        }
        public static int Population(PrototypeState state, SettlementRules rules) =>
            state.Army.Where(unit => unit.Health > 0).Sum(unit => rules.PopulationCost(unit.Role)) +
            (KingdomOperations.Enabled(state) ? state.Kingdom.Residents.Count + state.Kingdom.Training.Sum(q=>rules.PopulationCost(q.Role)) : 0);

        public static int PopulationCapacity(PrototypeState state, SettlementRules rules) =>
            KingdomOperations.Enabled(state) ? KingdomOperations.CivilianCapacity(state,rules) :
            (Has(state, "townhall") ? rules.CenterPopulation : 0) +
            state.Buildings.Count(building => building.Id == "house") * rules.HousingPopulation;

        public static bool HasPopulationRoom(PrototypeState state, SettlementRules rules, string role) =>
            rules.CenterPopulation <= 0 || Population(state, rules) + rules.PopulationCost(role) <= PopulationCapacity(state, rules);

        public static bool Recruit(PrototypeState state,SettlementRules rules,string role)
        {
            if(KingdomOperations.Enabled(state))return KingdomOperations.Queue(state,rules,role);
            if (state.Army == null || !HasPopulationRoom(state, rules, role)) return false;
            if(rules.Civilizations?.MilitaryRole(role)!=null)return CivilizationOperations.Recruit(state,rules,role);
            if(!SettlementRules.KnownRole(role)||!Has(state,"barracks")||state.Army==null||state.Army.Count>=rules.MaximumRecruits||state.Gold<rules.GoldCost(role)||state.Food<rules.FoodCost(role))return false;
            state.Gold-=rules.GoldCost(role);state.Food-=rules.FoodCost(role);state.Army.Add(new RecruitRecord{Id=Guid.NewGuid().ToString("N"),Role=role,Health=rules.Units?.Find(role)?.Health??10});CivilizationOperations.IdentifyCompanion(state.Army[state.Army.Count-1],rules.Civilizations);return true;
        }
        public static void Produce(PrototypeState state,SettlementRules rules,int cycles)
        {
            if(KingdomOperations.Enabled(state))return; // New campaign production is delivered by real workers.
            var capacity=Capacity(state,rules);
            for(var cycle=0;cycle<cycles;cycle++)
            {
                // Orden estable: alimento y después madera, independiente del orden de colocación/carga.
                foreach(var building in state.Buildings)
                {
                    var p=rules.Find(building.Id);if(p==null||ProductionAutomation.Paused(state,building)||p.FoodPerCycle<=0)continue;
                    var amount=Math.Min(p.FoodPerCycle*building.Level,Math.Max(0,capacity-state.Food));state.Food+=amount;Count(state,amount);
                }
                foreach(var building in state.Buildings)
                {
                    var p=rules.Find(building.Id);if(p==null||ProductionAutomation.Paused(state,building)||p.WoodPerCycle<=0)continue;
                    var extra=building.Id==rules.Civilizations?.Culture(building.CultureId)?.Building?rules.Civilizations.Culture(building.CultureId).WoodBonus:0;
                    var amount=Math.Min((p.WoodPerCycle+extra)*building.Level,Math.Max(0,capacity-state.Wood));
                    if(p.FoodConsumed>0)amount=Math.Min(amount,state.Food/p.FoodConsumed);
                    state.Food-=amount*p.FoodConsumed;state.Wood+=amount;Count(state,amount);
                }
            }
        }
        private static void Count(PrototypeState state,int amount){if(state.Demo!=null)state.Demo.Produced=Math.Min(1000000,state.Demo.Produced+amount);}
    }
}
