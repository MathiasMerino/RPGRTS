using System.Linq;
namespace Aethernia
{
    public static partial class EquipmentOperations
    {
        // Append-only kinds keep serialized item catalog values and old save fields compatible.
        public static readonly ItemKind[] Slots={ItemKind.Weapon,ItemKind.Armour,ItemKind.Trinket,ItemKind.Accessory,ItemKind.Shield,ItemKind.Helmet,ItemKind.Gloves,ItemKind.Boots};
        public static string Equipped(PrototypeState s,ItemKind kind)=>kind switch
        {
            ItemKind.Weapon=>s.Weapon??"",ItemKind.Armour=>s.Armour??"",ItemKind.Accessory=>s.Accessory??"",
            ItemKind.Shield=>s.Offhand??"",ItemKind.Helmet=>s.Helmet??"",ItemKind.Gloves=>s.Gloves??"",
            ItemKind.Boots=>s.Boots??"",ItemKind.Trinket=>s.Trinket??"",_=>""
        };
        public static bool IsEquipped(PrototypeState s,string id)=>!string.IsNullOrEmpty(id)&&Slots.Any(k=>Equipped(s,k)==id);
        public static int HealthBonus(PrototypeState s,ItemCatalog catalog=null)=>Slots.Sum(k=>ItemCatalog.Find(Equipped(s,k),catalog)?.MaximumHealth??0);
        public static bool AssignSlot(PrototypeState s,ItemKind kind,string id)
        {
            switch(kind)
            {
                case ItemKind.Weapon:s.Weapon=id;break;case ItemKind.Armour:s.Armour=id;break;case ItemKind.Accessory:s.Accessory=id;break;
                case ItemKind.Shield:s.Offhand=id;break;case ItemKind.Helmet:s.Helmet=id;break;case ItemKind.Gloves:s.Gloves=id;break;
                case ItemKind.Boots:s.Boots=id;break;case ItemKind.Trinket:s.Trinket=id;break;default:return false;
            }
            return true;
        }
        public static string SlotTitle(ItemKind kind)=>kind switch
        {
            ItemKind.Weapon=>"Arma",ItemKind.Armour=>"Armadura",ItemKind.Accessory=>"Talismán",
            ItemKind.Shield=>"Escudo",ItemKind.Helmet=>"Casco",ItemKind.Gloves=>"Guantes",ItemKind.Boots=>"Botas",ItemKind.Trinket=>"Accesorio",_=>"Objeto"
        };
    }
}
