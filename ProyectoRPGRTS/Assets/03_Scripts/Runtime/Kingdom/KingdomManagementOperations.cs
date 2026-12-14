using System;
using System.Linq;
namespace Aethernia
{
    // Transactions over the existing saved KingdomProgress. No second economy or save manager.
    public static class KingdomManagementOperations
    {
        public const string Depot="km08:depot",Supplies="km08:supplies";
        public static bool Enabled(PrototypeState s,SettlementRules r)=>r!=null&&r.Management08&&KingdomOperations.Enabled(s);
        public static int Upkeep(PrototypeState s)=>(s.Army.Count(a=>a.Health>0)+1)/2;
        public static string Missing(PrototypeState s,int gold,int wood=0,int food=0)
        {
            var parts=new System.Collections.Generic.List<string>();
            if(s.Gold<gold)parts.Add($"Oro: necesitas {gold}, tienes {s.Gold}, faltan {gold-s.Gold}. Vende producción en el almacén o recoge un encargo en el depósito.");
            if(s.Wood<wood)parts.Add($"Madera: necesitas {wood}, tienes {s.Wood}, faltan {wood-s.Wood}. Activa el taller y asigna trabajadores.");
            if(s.Food<food)parts.Add($"Alimento: necesitas {food}, tienes {s.Food}, faltan {food-s.Food}. Activa la granja y asigna trabajadores.");
            return string.Join("\n",parts);
        }
        public static string RecruitmentError(PrototypeState s,SettlementRules r,string role)
        {
            if(r.Units?.Find(role)==null)return "Unidad no disponible.";
            if(!SettlementOperations.Has(s,"barracks"))return "Construye un cuartel.";
            if(!s.Facts.Contains("ch01:captain"))return "Habla con el capitán y completa su preparación.";
            var cultural=r.Civilizations?.Unit(role);
            if(cultural!=null)
            {
                var culture=r.Civilizations.Culture(cultural.CultureId);
                if(!cultural.Enabled||culture?.Pilot!=true)return "Perfil cultural aún no habilitado.";
                if(!s.Buildings.Any(b=>b.Id==cultural.Building&&b.CultureId==cultural.CultureId))
                    return "Requiere "+r.Find(cultural.Building)?.Title+" de cultura "+culture.Title+".";
                if(!string.IsNullOrEmpty(cultural.AccessTerritory)&&!s.Territories.Any(t=>t.Id==cultural.AccessTerritory&&t.Secured&&t.Owner==s.FactionId)&&
                    CivilizationOperations.Relation(s,culture.Faction,r.Civilizations)!=FactionRelation.Ally)return "Asegura el puesto o negocia un pacto.";
            }
            if(s.Kingdom.Training.Count>=r.Foundation.MaximumQueue)return "Cola completa. Espera un entrenamiento; la cola se conserva al guardar.";
            if(s.Army.Count+s.Kingdom.Training.Count>=KingdomEvolutionOps.MilitaryLimit(s,r))return "Capacidad militar alcanzada. Mejora el reino para ampliar el ejército.";
            if(!SettlementOperations.HasPopulationRoom(s,r,role))return "No hay plazas habitacionales. Construye o mejora una vivienda.";
            var deficit=Missing(s,r.GoldCost(role),0,r.FoodCost(role));return deficit.Length>0?deficit:null;
        }
        public static bool StartWork(PrototypeState s,SettlementRules r)
        {
            if(!Enabled(s,r)||!s.InPlayerSettlement||s.Kingdom.WorkCompleted>=3||s.Kingdom.WorkActive)return false;
            s.Kingdom.WorkActive=true;s.Kingdom.WorkCollected=false;return true;
        }
        public static bool CollectWork(PrototypeState s,SettlementRules r)
        {
            if(!Enabled(s,r)||!s.InPlayerSettlement||!s.Kingdom.WorkActive||s.Kingdom.WorkCollected)return false;
            s.Kingdom.WorkCollected=true;return true;
        }
        public static bool DeliverWork(PrototypeState s,SettlementRules r)
        {
            if(!Enabled(s,r)||!s.InPlayerSettlement||!s.Kingdom.WorkActive||!s.Kingdom.WorkCollected||s.Kingdom.WorkCompleted>=3||s.Gold>999988)return false;
            var key="km08:work:"+(s.Kingdom.WorkCompleted+1);if(s.Facts.Contains(key))return false;
            s.Gold+=12;var capacity=SettlementOperations.Capacity(s,r);
            s.Wood+=Math.Min(8,Math.Max(0,capacity-s.Wood));s.Food+=Math.Min(4,Math.Max(0,capacity-s.Food));
            s.Facts.Add(key);s.Kingdom.WorkCompleted++;s.Kingdom.WorkActive=s.Kingdom.WorkCollected=false;return true;
        }
        public static string TradeError(PrototypeState s,SettlementRules r,bool wood)
        {
            if(!Enabled(s,r)||!s.InPlayerSettlement)return "Comercia desde tu territorio.";
            if(!SettlementOperations.Has(s,"warehouse"))return "Construye un almacén para vender la producción.";
            if(s.WorldSeconds<s.Kingdom.NextTradeAt)return $"Próxima venta en {s.Kingdom.NextTradeAt-s.WorldSeconds:0} s de juego.";
            var missing=Missing(s,0,wood?8:0,wood?0:6+Upkeep(s));if(missing.Length>0)return missing;
            return s.Gold>999994?"El tesoro está al límite.":null;
        }
        public static bool Sell(PrototypeState s,SettlementRules r,bool wood)
        {
            if(TradeError(s,r,wood)!=null)return false;
            if(wood)s.Wood-=8;else s.Food-=6;
            s.Gold+=wood?6:4;s.Kingdom.NextTradeAt=s.WorldSeconds+15;return true;
        }
        public static void Advance(PrototypeState s,SettlementRules r,float seconds)
        {
            if(!Enabled(s,r)||seconds<=0||!float.IsFinite(seconds))return;
            var k=s.Kingdom;k.UpkeepSeconds+=Math.Min(seconds,120);
            while(k.UpkeepSeconds>=60)
            {
                k.UpkeepSeconds-=60;var due=Upkeep(s);
                if(s.Food>=due){s.Food-=due;k.ShortageCycles=0;}
                else {s.Food=0;k.ShortageCycles=Math.Min(3,k.ShortageCycles+1);}
            }
            if(k.ShortageCycles>0&&s.Food>=Upkeep(s))k.ShortageCycles=0;
        }
        public static float TrainingRate(PrototypeState s,SettlementRules r)=>!Enabled(s,r)?1:s.Kingdom.ShortageCycles>=3?0:s.Kingdom.ShortageCycles>=2?.5f:1;
        public static string SupplyStatus(PrototypeState s)=>s.Kingdom.ShortageCycles switch
        {3=>"HAMBRE: entrenamiento detenido; activa la granja. No hay muertes automáticas.",2=>"Alimento insuficiente: entrenamiento al 50 %. Recupera reservas.",1=>"Aviso: faltó alimento en el último mantenimiento.",_=>$"Mantenimiento militar: {Upkeep(s)} alimento / 60 s de reloj estratégico."};
        public static string WorkStatus(PrototypeState s)=>s.Kingdom.WorkActive?(s.Kingdom.WorkCollected?"Entrega en el depósito junto al acceso.":"Recoge suministros en el lindero oriental de tu territorio."):
            s.Kingdom.WorkCompleted>=3?"Tres encargos entregados; usa la producción y el comercio para obtener oro.":$"Depósito del acceso: encargo {s.Kingdom.WorkCompleted+1}/3 · recuperar y entregar · 12 oro, hasta 8 madera y 4 alimento.";
        public static bool Valid(PrototypeState s)
        {
            var k=s.Kingdom;if(k==null)return true;
            if(!float.IsFinite(k.UpkeepSeconds)||k.UpkeepSeconds<0||k.UpkeepSeconds>=60||!float.IsFinite(k.NextTradeAt)||k.NextTradeAt<0||k.NextTradeAt>s.WorldSeconds+15.01f||
                k.ShortageCycles<0||k.ShortageCycles>3||k.WorkCompleted<0||k.WorkCompleted>3||k.WorkCollected&&!k.WorkActive||k.WorkCompleted==3&&k.WorkActive)return false;
            for(var i=1;i<=3;i++)if(s.Facts.Contains("km08:work:"+i)!=(i<=k.WorkCompleted))return false;
            return true;
        }
    }
}
