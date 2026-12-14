using System;
using System.Linq;
namespace Aethernia
{
    public static class CompanionEquipment
    {
        public static int WeaponBonus(RecruitRecord c)=>ItemCatalog.Find(c.MainWeapon)?.Damage??0;
        public static int Protection(RecruitRecord c)=>ItemCatalog.Find(c.BodyArmour)?.Defense??0;
        public static bool Accepts(RecruitRecord c,ItemDefinition item,RtsDemoRules roles)
        {
            var role=roles?.Find(c.Role);if(role==null||item==null||item.Kind!=ItemKind.Weapon&&item.Kind!=ItemKind.Armour)return false;
            if(!string.IsNullOrEmpty(item.CompanionRole)&&item.CompanionRole!=c.Role)return false;
            if(item.Kind==ItemKind.Weapon&&item.VisualId=="training-sword"&&role.VisualClass!="warrior")return false;
            if(item.Kind==ItemKind.Weapon&&c.Role=="archer"&&item.CompanionRole!="archer")return false;
            return string.IsNullOrEmpty(item.ClassId)||item.ClassId==role.VisualClass;
        }
        public static bool CanEquip(PrototypeState s,RecruitRecord c,string itemId,PrototypeRules rules,bool atCamp)
        {
            if(!atCamp||c==null||!s.Companions.Contains(c))return false;
            var item=ItemCatalog.Find(itemId,rules.Progression?.Items);var stack=s.Items.Find(i=>i.Id==itemId);
            if(!Accepts(c,item,rules.Progression?.Units)||stack==null)return false;
            var heroReserved=s.Weapon==itemId||s.Armour==itemId||s.Accessory==itemId?1:0;
            return stack.Count>heroReserved&&(item.Kind==ItemKind.Weapon?c.MainWeapon:c.BodyArmour)!=itemId;
        }
        public static bool Equip(PrototypeState s,RecruitRecord c,string id,PrototypeRules rules,bool atCamp)
        {
            if(!CanEquip(s,c,id,rules,atCamp))return false;
            var item=ItemCatalog.Find(id,rules.Progression?.Items);
            var previous=item.Kind==ItemKind.Weapon?c.MainWeapon:c.BodyArmour;
            var stack=s.Items.Single(i=>i.Id==id);if(--stack.Count==0)s.Items.Remove(stack);
            // One item leaves the bag, so returning the previous one cannot exceed its capacity.
            if(!string.IsNullOrEmpty(previous))WorldOperations.AddItem(s,previous,1);
            if(item.Kind==ItemKind.Weapon)c.MainWeapon=id;else c.BodyArmour=id;
            return true;
        }
        public static bool Unequip(PrototypeState s,RecruitRecord c,bool weapon,bool atCamp)
        {
            if(!atCamp||c==null||!s.Companions.Contains(c)||!WorldOperations.CanAdd(s,1))return false;
            var id=weapon?c.MainWeapon:c.BodyArmour;if(string.IsNullOrEmpty(id)||!WorldOperations.AddItem(s,id,1))return false;
            if(weapon)c.MainWeapon="";else c.BodyArmour="";return true;
        }
        public static bool Valid(RecruitRecord c,RtsDemoRules roles,bool army)
        {
            if(!Enum.IsDefined(typeof(CompanionOrder),c.Order)||!Finite(c.LogicalPosition.x)||!Finite(c.LogicalPosition.y)||
                !Finite(c.LogicalPosition.z)||c.LogicalPosition.sqrMagnitude>1000000||(c.OrderTarget??"").Length>64)return false;
            if(army)return string.IsNullOrEmpty(c.MainWeapon)&&string.IsNullOrEmpty(c.BodyArmour)&&c.Order==CompanionOrder.Follow;
            return Slot(c.MainWeapon,ItemKind.Weapon)&&Slot(c.BodyArmour,ItemKind.Armour);
            bool Slot(string id,ItemKind kind)=>string.IsNullOrEmpty(id)||ItemCatalog.Find(id) is ItemDefinition item&&item.Kind==kind&&Accepts(c,item,roles);
            bool Finite(float v)=>!float.IsNaN(v)&&!float.IsInfinity(v);
        }
    }
}
