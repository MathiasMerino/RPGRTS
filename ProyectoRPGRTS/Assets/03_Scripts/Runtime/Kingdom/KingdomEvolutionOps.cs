using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Aethernia
{
    [Serializable] public sealed class KingdomEvolutionProgress
    {
        public int Revision;
        public List<string> Guards=new();
        public int DefenseLosses;
    }
    public static class KingdomEvolutionOps
    {
        public const string LevelThree="ke02:level-three", Brann="kingdom-brann";
        public const string Brief="ke02:brief", Consult="ke02:consult", Supplies="ke02:supplies",
            Signals="ke02:signals", FirstReward="ke02:first-reward", DefenseWon="ke02:defense-won",
            DefenseReported="ke02:defense-reported", EchoSupplies="ke02:echo-supplies",
            RuinsVisit="ke02:ruins-visit", Clue="ke02:clue", Fight="ke02:ruin-battle",
            Returned="ke02:returned", FinalReward="ke02:final-reward", Failed="ke02:defense-failed";
        public static int MilitaryLimit(PrototypeState s,SettlementRules rules)=>
            KingdomOperations.Enabled(s)&&s.Kingdom.Level>=3?Mathf.Clamp(rules.Foundation.FortressMilitaryLimit,rules.MaximumRecruits,8):rules.MaximumRecruits;
        public static int SavedMilitaryLimit(PrototypeState s)=>KingdomOperations.Enabled(s)&&s.Kingdom.Level>=3?8:6;
        public static void Ensure(PrototypeState s)
        {if(KingdomOperations.Enabled(s)){s.Kingdom.Evolution??=new();s.Kingdom.Evolution.Guards??=new();if(s.Kingdom.Evolution.Revision==0){s.Kingdom.Evolution.Revision=1;foreach(var c in s.Companions)if(c.SpecialId==KingdomOperations.CompanionId)c.CompanionTactic=1;}}}
        public static bool CanFortify(PrototypeState s,SettlementRules r)=>KingdomOperations.Enabled(s)&&s.Kingdom.Level==2&&
            s.Facts.Contains(DefenseReported)&&s.Buildings.Any(b=>b.Id=="townhall"&&b.Level==2)&&
            s.Buildings.Any(b=>b.Id=="barracks"&&b.Level==2)&&s.Buildings.Count(b=>b.Level>=2)>=r.Foundation.FortressImprovedBuildings&&
            s.Gold>=r.Foundation.LevelThreeGold&&s.Wood>=r.Foundation.LevelThreeWood&&s.Food>=r.Foundation.LevelThreeFood;
        public static bool Fortify(PrototypeState s,SettlementRules r)
        {
            if(!CanFortify(s,r))return false;
            s.Gold-=r.Foundation.LevelThreeGold;s.Wood-=r.Foundation.LevelThreeWood;s.Food-=r.Foundation.LevelThreeFood;
            s.Kingdom.Level=3;s.Facts.Add(LevelThree);return true;
        }
        public static bool AssignGuards(PrototypeState s,SettlementRules rules)
        {
            Ensure(s);
            if(!KingdomOperations.Enabled(s)||!s.InPlayerSettlement||!SettlementOperations.Has(s,"barracks"))return false;
            var chosen=s.Army.Where(a=>a.Health>0&&(s.ArmySelection.Count==0||s.ArmySelection.Contains(a.Id))).Select(a=>a.Id).ToList();
            if(chosen.Count<2||chosen.Count>MilitaryLimit(s,rules))return false;
            s.Kingdom.Evolution.Guards=chosen;return true;
        }
        public static List<RecruitRecord> Guards(PrototypeState s)
        {Ensure(s);return s.Army.Where(a=>a.Health>0&&s.Kingdom.Evolution.Guards.Contains(a.Id)).ToList();}
        public static void Prune(PrototypeState s)
        {Ensure(s);s.Kingdom.Evolution.Guards.RemoveAll(id=>s.Army.All(a=>a.Id!=id||a.Health<=0));}

        public static bool Start(PrototypeState s)
        {
            if(!s.Facts.Contains(KingdomOperations.Reward)||s.Facts.Contains(Brief))return false;
            s.Facts.Add(Brief);return true;
        }
        public static bool Prepare(PrototypeState s,SettlementRules r,bool echo)
        {
            var key=echo?EchoSupplies:Supplies;
            if(PreparationError(s,r,echo)!=null)return false;
            s.Food-=r.Foundation.ChapterSupplies;s.Facts.Add(key);return true;
        }
        public static string PreparationError(PrototypeState s,SettlementRules r,bool echo)
        {
            if(!KingdomOperations.Enabled(s))return "Completa la fundación del asentamiento.";
            if(s.Facts.Contains(echo?EchoSupplies:Supplies))return "Los suministros de esta expedición ya están preparados.";
            if(!s.Facts.Contains(echo?DefenseReported:Consult))return echo?"Informa de la defensa al enlace de frontera.":"Selecciona el Centro del campamento para consultar el reino.";
            if(echo&&!s.Companions.Any(c=>c.InParty&&c.Health>0))return "Selecciona al menos un compañero vivo en Compañeros.";
            if(s.Food<r.Foundation.ChapterSupplies)return "Faltan alimentos: necesitas "+r.Foundation.ChapterSupplies+" y tienes "+s.Food+".";
            return null;
        }
        public static bool Investigate(PrototypeState s,SettlementRules r)
        {
            if(!s.InPlayerSettlement||!s.Facts.Contains(Supplies)||Guards(s).Count<2||s.Facts.Contains(Signals))return false;
            s.Facts.Add(Signals);return Reward(s,r,FirstReward,20,10,5);
        }
        public static bool ReportDefense(PrototypeState s,SettlementRules r)=>
            s.InPlayerSettlement&&s.Facts.Contains(DefenseWon)&&Reward(s,r,DefenseReported,30,20,10);
        public static bool ReportEcho(PrototypeState s,SettlementRules r)=>
            s.InPlayerSettlement&&s.Facts.Contains(Returned)&&s.Facts.Contains(Fight)&&Reward(s,r,FinalReward,40,40,10);
        private static bool Reward(PrototypeState s,SettlementRules r,string fact,int gold,int wood,int food)
        {
            if(s.Facts.Contains(fact))return false;
            s.Gold=Math.Min(1000000,s.Gold+gold);
            var capacity=SettlementOperations.Capacity(s,r);
            s.Wood+=Math.Min(wood,Math.Max(0,capacity-s.Wood));s.Food+=Math.Min(food,Math.Max(0,capacity-s.Food));
            s.Facts.Add(fact);return true;
        }
        public static bool RecruitDefender(PrototypeState s,SettlementRules rules,RtsDemoRules roles)
        {
            if(!s.Facts.Contains(Brief)||s.Companions.Any(c=>c.SpecialId==Brann))return false;
            var p=roles.Find("swordsman");if(p==null)return false;
            var c=s.Companions.FirstOrDefault(c=>c.Role=="swordsman");
            if(c==null)
            {
                if(s.Companions.Count>=3)return false;
                c=new RecruitRecord{Id=Guid.NewGuid().ToString("N"),Role=p.Id,Health=p.Health,
                    InParty=s.Companions.Count(a=>a.InParty)<rules.Foundation.ActiveCompanions};
                CivilizationOperations.IdentifyCompanion(c,roles.Civilizations);s.Companions.Add(c);
            }
            c.SpecialId=Brann;c.DisplayName="Brann";c.CompanionTactic=0;return true;
        }
        public static void AdvanceAway(PrototypeState s,SettlementRules rules,float seconds)
        {
            if(!KingdomOperations.Enabled(s)||s.InPlayerSettlement||seconds<=0||float.IsNaN(seconds)||float.IsInfinity(seconds))return;
            KingdomOperations.Reconcile(s,rules);
            var period=Mathf.Clamp(rules.Foundation.RemoteCycleSeconds,5,120);
            foreach(var resident in s.Kingdom.Residents.OrderBy(r=>r.Building>=0&&rules.Find(s.Buildings[r.Building].Id)?.FoodPerCycle>0?0:1))
            {
                if(resident.Building<0)continue;
                var b=s.Buildings[resident.Building];var p=rules.Find(b.Id);
                if(ProductionAutomation.Paused(s,b)||p==null)continue;
                resident.RemoteSeconds=Mathf.Min(period*120,resident.RemoteSeconds+seconds);
                var cycles=Mathf.Min(120,Mathf.FloorToInt(resident.RemoteSeconds/period));
                resident.RemoteSeconds-=cycles*period;
                for(var i=0;i<cycles;i++)
                {
                    var capacity=SettlementOperations.Capacity(s,rules);
                    var stock=GoldMineOperations.Stock(s,p);
                    var amount=resident.Cargo>0?resident.Cargo:CampaignKingdomOperations.Delivery(s,b,rules);
                    amount=Mathf.Min(amount,Mathf.Max(0,capacity-stock));
                    if(p.GoldPerCycle>0&&resident.Cargo==0)amount=GoldMineOperations.Extract(s,b,amount);
                    if(resident.Cargo==0&&p.FoodConsumed>0)
                    {amount=Mathf.Min(amount,s.Food/p.FoodConsumed);s.Food-=amount*p.FoodConsumed;}
                    GoldMineOperations.Deliver(s,p,amount);
                    s.Demo.Produced=Mathf.Min(1000000,s.Demo.Produced+amount);
                    resident.Cargo=0;resident.WorkRemaining=0;resident.Task=ResidentTask.GoingToWork;
                }
            }
        }
        public static string Objective(PrototypeState s)
        {
            if(!s.Facts.Contains(KingdomOperations.Reward))return "";
            if(!s.Facts.Contains(Brief))return "CAPÍTULO II · ECOS DEL UMBRAL: habla con Tarek tras la primera expedición.";
            if(!s.Facts.Contains(Consult))return "LA FRONTERA DESPIERTA · selecciona el Centro del campamento.";
            if(!s.Facts.Contains(Supplies))return "LA FRONTERA DESPIERTA · Centro del campamento → Preparar expedición.";
            if(!s.Facts.Contains(Signals))return "LA FRONTERA DESPIERTA · Centro → Defensa → Asignar guardia; investiga las huellas al este.";
            if(!s.Facts.Contains(DefenseWon))return "GUARDIANES DEL ASENTAMIENTO · Centro → Defensa → Defender Centro; posiciona tus guardias.";
            if(!s.Facts.Contains(DefenseReported))return "GUARDIANES DEL ASENTAMIENTO · informa en el puesto de enlace, junto al acceso.";
            if(!s.Facts.Contains(EchoSupplies))return "LOS ECOS DEL UMBRAL · Centro del campamento → Preparar expedición; selecciona un compañero vivo.";
            if(!s.Facts.Contains(Clue))return "LOS ECOS DEL UMBRAL · viaja a las ruinas e investiga el cajón sellado.";
            if(!s.Facts.Contains(Fight))return "LOS ECOS DEL UMBRAL · vuelve al cajón sellado y elige Resolver encuentro.";
            if(!s.Facts.Contains(FinalReward))return "LOS ECOS DEL UMBRAL · regresa e informa en el puesto de enlace.";
            return "CAPÍTULO II completado · desarrolla tu fortificación.";
        }
    }
}
