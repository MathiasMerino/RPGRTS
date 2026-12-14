using System;
using System.Linq;
using UnityEngine;

namespace Aethernia
{
    public static class WorldOperations
    {
        public static bool KnownItem(string id) => ItemCatalog.Known(id);
        public static string ItemTitle(string id) => id=="training-sword"?"espada":id=="cloth"?"túnica":id=="ration"?"ración":ItemCatalog.Find(id)?.Title??id;
        public const int InventoryCapacity=64, MissionCapacity=64, MaximumItemStack=64;
        // Keep the existing item/save representation; mission cargo has its own allowance.
        public static bool IsMissionItem(string id)=>id=="umbral-shard"||ItemCatalog.Find(id)?.Kind==ItemKind.Quest;
        public static long InventoryUsed(PrototypeState s)=>s.Items.Where(i=>!IsMissionItem(i.Id)).Sum(i=>(long)i.Count);
        public static long MissionUsed(PrototypeState s)=>s.Items.Where(i=>IsMissionItem(i.Id)).Sum(i=>(long)i.Count);
        public static bool ValidInventory(PrototypeState s)=>s.Items!=null&&s.Items.All(i=>i!=null&&KnownItem(i.Id)&&i.Count>0&&i.Count<=MaximumItemStack)&&
            s.Items.Select(i=>i.Id).Distinct().Count()==s.Items.Count&&InventoryUsed(s)<=InventoryCapacity&&MissionUsed(s)<=MissionCapacity;
        public static bool CanAdd(PrototypeState state,int count)=>count>0&&count<=InventoryCapacity&&InventoryUsed(state)+count<=InventoryCapacity;
        public static bool CanAdd(PrototypeState state,string id,int count)=>CanAdd(state,new[]{new ItemStack(id,count)});
        public static bool CanAdd(PrototypeState state,System.Collections.Generic.IEnumerable<ItemStack> items)
        {
            if(items==null||!ValidInventory(state))return false;
            var added=items.ToArray();
            if(added.Length==0||added.Any(i=>i==null||!KnownItem(i.Id)||i.Count<=0||i.Count>MaximumItemStack))return false;
            if(InventoryUsed(state)+added.Where(i=>!IsMissionItem(i.Id)).Sum(i=>(long)i.Count)>InventoryCapacity||
                MissionUsed(state)+added.Where(i=>IsMissionItem(i.Id)).Sum(i=>(long)i.Count)>MissionCapacity)return false;
            return added.GroupBy(i=>i.Id).All(g=>(state.Items.Find(i=>i.Id==g.Key)?.Count??0)+g.Sum(i=>(long)i.Count)<=MaximumItemStack);
        }
        public static bool AddItem(PrototypeState state, string id, int count)
        {
            if (!KnownItem(id) || !CanAdd(state, id, count)) return false;
            var item = state.Items.Find(i => i.Id == id);
            if (item == null) state.Items.Add(new ItemStack(id, count)); else item.Count += count;
            return true;
        }
        public static bool Equip(PrototypeState state, string id)
        {
            if (!state.Items.Any(i => i.Id == id && i.Count > 0)) return false;
            var item=ItemCatalog.Find(id);if(item==null||!string.IsNullOrEmpty(item.CompanionRole)||(!string.IsNullOrEmpty(item.ClassId)&&item.ClassId!=state.ClassId))return false;
            return EquipmentOperations.AssignSlot(state,item.Kind,id);
        }
        public static bool UseRation(PrototypeState state, int maxHealth)
        {
            var item = state.Items.Find(i => i.Id == "ration" && i.Count > 0);
            if (item == null || state.Health >= maxHealth) return false;
            state.Health = Math.Min(maxHealth, state.Health + 4);
            if (--item.Count == 0) state.Items.Remove(item);
            return true;
        }
        public static bool Trade(PrototypeState state)
        { if (state.Gold < 5 || state.Wood > 999998) return false; state.Gold -= 5; state.Wood += 2; return true; }

        public const int RationPrice = 3;
        public static bool BuyRation(PrototypeState state)
        {
            if (state.Gold < RationPrice || !AddItem(state, "ration", 1)) return false;
            state.Gold -= RationPrice;
            return true;
        }
        public static bool BuildWorkshop(PrototypeState state, Vector3 position)
        {
            if (state.Gold < 10 || state.Wood < 5 || state.Buildings.Count >= 32) return false;
            state.Gold -= 10; state.Wood -= 5;
            state.Buildings.Add(new BuildingRecord("workshop", position)); return true;
        }
        public static void Advance(PrototypeState state, float seconds,SettlementRules settlement=null)
        {
            if (seconds <= 0 || float.IsNaN(seconds) || float.IsInfinity(seconds)) return;
            if(settlement!=null&&KingdomOperations.Enabled(state)){KingdomManagementOperations.Advance(state,settlement,seconds);KingdomOperations.AdvanceTraining(state,settlement,seconds);KingdomEvolutionOps.AdvanceAway(state,settlement,seconds);}
            state.WorldSeconds += seconds;
            var next = Mathf.FloorToInt(state.WorldSeconds / 10);
            var cycles = Mathf.Clamp(next - state.ProductionCycle, 0, 1000);
            if(state.Demo!=null&&settlement!=null)SettlementOperations.Produce(state,settlement,cycles);
            else{var produced = Math.Min(state.Food, cycles * state.Buildings.Count);state.Food -= produced; state.Wood += produced;}
            state.ProductionCycle = next;
            if(state.Demo!=null&&settlement!=null)ExpeditionOperations.ProduceTerritories(state,settlement,cycles);
        }
        public static bool CompleteQuest(PrototypeState state)
        {
            if (state.Facts.Contains("dungeon-objective")) return false;
            state.Facts.Add("dungeon-objective"); state.ReputationA += 10; state.ReputationB -= 5;
            state.Gold += 15; return true;
        }
    }
}
