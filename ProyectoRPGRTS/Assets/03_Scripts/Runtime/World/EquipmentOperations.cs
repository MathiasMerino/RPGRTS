using System;
using System.Linq;
namespace Aethernia
{
    public static partial class EquipmentOperations
    {
        public const string LootPending="e18-loot-pending",LootClaimed="e18-loot-claimed";
        public static bool Owns(PrototypeState state,string id)=>state.Items.Any(i=>i.Id==id&&i.Count>0);
        public static int ArmourBonus(PrototypeState state,ItemCatalog catalog=null)=>Slots.Sum(k=>ItemCatalog.Find(Equipped(state,k),catalog)?.Defense??0);
        public static bool Equip(PrototypeState state,string id,PrototypeRules rules)
        {
            var item=ItemCatalog.Find(id,rules.Progression?.Items);if(item==null||!string.IsNullOrEmpty(item.CompanionRole)||!Owns(state,id)||(!string.IsNullOrEmpty(item.ClassId)&&item.ClassId!=state.ClassId))return false;
            if(!AssignSlot(state,item.Kind,id))return false;
            state.Health=Math.Min(state.Health,ProgressionOperations.ResolveProfile(state,rules).Health);return true;
        }
        public static bool Unequip(PrototypeState state,ItemKind kind,PrototypeRules rules)
        {
            if(string.IsNullOrEmpty(Equipped(state,kind))||!AssignSlot(state,kind,""))return false;
            state.Health=Math.Min(state.Health,ProgressionOperations.ResolveProfile(state,rules).Health);return true;
        }
        public static bool Sell(PrototypeState state,string id,PrototypeRules rules)
        {
            var item=ItemCatalog.Find(id,rules.Progression?.Items);if(item==null||item.Kind==ItemKind.Quest||!Owns(state,id)||IsEquipped(state,id)||state.Gold>1000000-item.SellGold)return false;
            Remove(state,id);state.Gold+=item.SellGold;return true;
        }
        private static void Remove(PrototypeState state,string id){var item=state.Items.Find(i=>i.Id==id);if(--item.Count==0)state.Items.Remove(item);}
        public static string AdvancedWeapon(string classId)=>classId=="warrior"?"tempered-blade":classId=="monk"?"weighted-wraps":"runic-focus";
        // Smithy reuses the existing recipes; older workshop saves retain access.
        public static bool HasForge(PrototypeState state,bool improved=false)=>state.Buildings.Any(b=>(b.Id=="workshop"||b.Id=="smithy")&&(!improved||b.Level>=2));
        public static bool Forge(PrototypeState state)
        {
            if(state.ProgressionRevision!=1||!HasForge(state,true)||state.Gold<8||!Owns(state,"forge-ore"))return false;
            var id=AdvancedWeapon(state.ClassId);if(!WorldOperations.KnownItem(id))return false;
            // Ore and output both occupy one unit: preflight before spending anything.
            if(!WorldOperations.ValidInventory(state))return false;Remove(state,"forge-ore");WorldOperations.AddItem(state,id,1);state.Gold-=8;return true;
        }
        public static bool BuyVest(PrototypeState state)
        {
            if(state.ProgressionRevision!=1||!HasForge(state)||state.Gold<8||state.Wood<4||!WorldOperations.CanAdd(state,1))return false;
            if(!WorldOperations.AddItem(state,"reinforced-vest",1))return false;state.Gold-=8;state.Wood-=4;return true;
        }
        public static bool SellWood(PrototypeState state)
        {
            if(state.ProgressionRevision!=1||state.Wood<5||state.Gold>999995)return false;state.Wood-=5;state.Gold+=5;return true;
        }
        public static bool RegisterDungeonLoot(PrototypeState state)
        {
            if(state.ProgressionRevision!=1||!state.Facts.Contains("umbral-reward")||state.Facts.Contains(LootPending)||state.Facts.Contains(LootClaimed))return false;state.Facts.Add(LootPending);return true;
        }
        public static bool ClaimDungeonLoot(PrototypeState state,ProgressionRules rules)
        {
            if(rules==null||!state.Facts.Contains(LootPending)||state.Facts.Contains(LootClaimed)||!state.Facts.Contains("umbral-reward"))return false;
            if(!WorldOperations.CanAdd(state,rules.DungeonLoot))return false;
            foreach(var item in rules.DungeonLoot)WorldOperations.AddItem(state,item.Id,item.Count);state.Facts.Remove(LootPending);state.Facts.Add(LootClaimed);return true;
        }
        public static bool Valid(PrototypeState state,PrototypeRules rules)
        {
            bool Slot(string id,ItemKind kind){if(string.IsNullOrEmpty(id))return true;var item=ItemCatalog.Find(id,rules.Progression?.Items);return item!=null&&string.IsNullOrEmpty(item.CompanionRole)&&item.Kind==kind&&Owns(state,id)&&(string.IsNullOrEmpty(item.ClassId)||item.ClassId==state.ClassId);}
            if(Slots.Any(k=>!Slot(Equipped(state,k),k)))return false;
            var pending=state.Facts.Contains(LootPending);var claimed=state.Facts.Contains(LootClaimed);return !(pending&&claimed)&&(!(pending||claimed)||(state.ProgressionRevision==1&&state.Facts.Contains("umbral-reward")));
        }
    }
}
