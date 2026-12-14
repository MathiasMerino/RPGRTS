using System.Linq;
namespace Aethernia
{
    // MAIN opts in when creating/loading a campaign; old auxiliary scenes retain manual compatibility.
    public static class ProductionAutomation
    {
        public const string Flag="economy12:auto";
        public static bool Enabled(PrototypeState s)=>s?.Facts?.Contains(Flag)==true;
        public static void Enable(PrototypeState s)
        {
            if(!Enabled(s))s.Facts.Add(Flag);
            foreach(var b in s.Buildings)b.ProductionPaused=false;
            // Never assign workers, grant resources, advance clocks or manufacture deliveries in migration.
        }
        public static bool Paused(PrototypeState s,BuildingRecord b)=>!Enabled(s)&&b.ProductionPaused;
        public static bool Organized(PrototypeState s)=>KingdomOperations.Enabled(s)&&s.Kingdom.Residents.Any(r=>
            r.Building>=0&&r.Building<s.Buildings.Count&&(s.Buildings[r.Building].Id is "farm" or "workshop")&&!Paused(s,s.Buildings[r.Building]));
        public static string PromotionRequirement(PrototypeState s,int legacy)=>Enabled(s)?"Granja o Taller con trabajador":legacy+" recursos entregados";
        public static string Status(PrototypeState s,BuildingRecord b,SettlementRules rules)
        {
            var p=rules.Find(b.Id);
            if(p==null)return "Plano no disponible";
            if(p.FoodPerCycle<=0&&p.WoodPerCycle<=0&&p.GoldPerCycle<=0)return "Operativo";
            if(Paused(s,b))return "Producción pausada";
            if(!SettlementOperations.Has(s,"townhall"))return "Falta Centro para entregar";
            int index=s.Buildings.IndexOf(b);
            if(KingdomOperations.Enabled(s)&&KingdomOperations.Assigned(s,index)==0)return "Sin trabajadores · asigna uno";
            if(s.Kingdom?.Residents.Any(r=>r.Building==index&&r.Task==ResidentTask.Carrying&&r.Cargo>0)==true)return "Entrega en camino";
            if(GoldMineOperations.Stock(s,p)>=SettlementOperations.Capacity(s,rules))return "Almacén lleno";
            if(p.FoodConsumed>0&&s.Food<p.FoodConsumed)return "Falta alimento";
            if(p.GoldPerCycle>0&&GoldMineOperations.Remaining(s,GoldMineOperations.Site(b.Position))<=0)return "Yacimiento agotado";
            return Enabled(s)?"Producción automática · trabajo y trayecto":"Producción activa";
        }
    }
}
