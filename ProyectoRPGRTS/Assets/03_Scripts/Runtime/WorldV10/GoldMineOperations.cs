using System;
using System.Globalization;
using System.Linq;
using UnityEngine;
namespace Aethernia
{
    public static class GoldMineOperations
    {
        public const int ReservePerVein=200;
        public static readonly Vector3[] Veins={new(-12,0,12),new(12,0,12)};
        public static int Site(Vector3 local)
        {for(int i=0;i<Veins.Length;i++)if(Vector3.Distance(local,Veins[i])<=2.5f)return i;return -1;}
        public static string PlacementError(PrototypeState s,Vector3 local)
        {
            int site=Site(local);if(site<0)return "Coloca la mina junto a un yacimiento del lindero norte.";
            if(s.Buildings.Any(b=>b.Id=="goldmine"&&Site(b.Position)==site))return "Ese yacimiento ya tiene una mina.";
            return Remaining(s,site)<=0?"Yacimiento agotado.":null;
        }
        public static int Remaining(PrototypeState s,int site)
        {
            if(site<0||site>=Veins.Length)return 0;
            string prefix="v11:ore:"+site+":";var fact=s.Facts.FirstOrDefault(f=>f.StartsWith(prefix));
            return fact==null?ReservePerVein:int.TryParse(fact.Substring(prefix.Length),NumberStyles.None,CultureInfo.InvariantCulture,out var n)?Math.Clamp(n,0,ReservePerVein):0;
        }
        public static int Extract(PrototypeState s,BuildingRecord b,int requested)
        {
            if(requested<=0)return 0;int site=Site(b.Position),amount=Math.Min(requested,Remaining(s,site));if(amount<=0)return 0;
            var prefix="v11:ore:"+site+":";int remaining=Remaining(s,site)-amount;s.Facts.RemoveAll(f=>f.StartsWith(prefix));s.Facts.Add(prefix+remaining);return amount;
        }
        public static int Stock(PrototypeState s,SettlementBlueprint p)=>p.GoldPerCycle>0?s.Gold:p.FoodPerCycle>0?s.Food:s.Wood;
        public static void Deliver(PrototypeState s,SettlementBlueprint p,int amount)
        {if(amount<=0)return;if(p.GoldPerCycle>0)s.Gold+=amount;else if(p.FoodPerCycle>0)s.Food+=amount;else s.Wood+=amount;}
    }
}
