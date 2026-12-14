using System.Linq;
using UnityEngine;
namespace Aethernia
{
    public static class CampaignKingdomOperations
    {
        public static bool AssaultReady(PrototypeState s)=>KingdomOperations.Enabled(s)&&s.InPlayerSettlement&&s.Kingdom.Level==3&&
            s.Facts.Contains("wge03:convoy-claimed")&&!s.Facts.Contains("wge03:assault-won")&&s.Buildings.Any(b=>b.Id=="palisade")&&
            s.Buildings.Any(b=>b.Id=="townhall")&&s.Buildings.Any(b=>b.Id=="barracks")&&KingdomEvolutionOps.Guards(s).Count>=3;
        public static string AssaultNextStep(PrototypeState s)
        {
            if(s.Facts.Contains(WorldCampaignOperations.AssaultWon))return "Informa de la victoria en el enlace de tu reino.";
            if(!s.Facts.Contains(WorldCampaignOperations.ConvoyClaimed))return "Resuelve el convoy y decide el destino de sus suministros.";
            if(!s.InPlayerSettlement)return "Vuelve a tu territorio y selecciona el Centro del campamento.";
            var centre=s.Buildings.Find(b=>b.Id=="townhall");
            if(centre==null)return "Construir (B) → Centro del campamento.";
            if(s.Kingdom.Level<2)return "Centro → Ascender reino a nivel 2; reúne sus requisitos.";
            if(s.Kingdom.Level<3&&centre.Level<2)return "Centro → Mejorar Centro a Nv 2; después Ascender reino.";
            if(s.Kingdom.Level<3)return "Centro → Ascender reino a nivel 3; consulta el coste y las mejoras.";
            if(!s.Buildings.Any(b=>b.Id=="barracks"))return "Construir (B) → Cuartel.";
            if(!s.Buildings.Any(b=>b.Id=="palisade"))return "Construir (B) → Empalizada; colócala sin bloquear el acceso.";
            if(KingdomEvolutionOps.Guards(s).Count<3)return "Centro → Defensa → Asignar guardia; reúne tres soldados vivos.";
            return "Centro → Defensa → Defender Centro; protege el puesto en dos oleadas.";
        }
        public static bool ChooseDoctrine(PrototypeState s,int doctrine)
        {
            if(!KingdomOperations.Enabled(s)||!s.InPlayerSettlement||s.Kingdom.Level<3||doctrine<1||doctrine>2)return false;
            WorldCampaignState.Ensure(s);
            if(s.Campaign03.Doctrine==doctrine)return false;
            var cost=s.Campaign03.Doctrine==0?0:WorldExpansionRules.Shared.DoctrineChangeGold;
            if(s.Gold<cost)return false;
            s.Gold-=cost;s.Campaign03.Doctrine=doctrine;return true;
        }
        public static int Delivery(PrototypeState s,BuildingRecord b,SettlementRules rules)
        {
            var normal=KingdomOperations.DeliveryAmount(b,rules);if(normal<=0)return 0;
            return Mathf.Max(1,normal+(s.Campaign03?.Doctrine==1?WorldExpansionRules.Shared.EconomicYield:
                s.Campaign03?.Doctrine==2?-WorldExpansionRules.Shared.MilitaryYieldPenalty:0));
        }
        public static float Training(PrototypeState s,SettlementRules rules)
        {
            var normal=s.Buildings.Any(b=>b.Id=="barracks"&&b.Level==2)?rules.Foundation.ImprovedTrainingSeconds:rules.Foundation.TrainingSeconds;
            return Mathf.Max(3,normal+(s.Campaign03?.Doctrine==1?WorldExpansionRules.Shared.EconomicTrainingPenalty:
                s.Campaign03?.Doctrine==2?-WorldExpansionRules.Shared.MilitaryTrainingBonus:0));
        }
        public static float RemotePerMinute(PrototypeState s,SettlementRules rules,string resource)=>s.Kingdom.Residents
            .Where(r=>r.Building>=0&&r.Building<s.Buildings.Count).Sum(r=>{
                var b=s.Buildings[r.Building];var p=rules.Find(b.Id);
                return ProductionAutomation.Paused(s,b)||p==null||(resource=="food"?p.FoodPerCycle<=0:p.WoodPerCycle<=0)?0:
                    Delivery(s,b,rules)*60f/rules.Foundation.RemoteCycleSeconds;
            });
        public static string DoctrineTitle(PrototypeState s)=>s.Campaign03?.Doctrine==1?"Economía":s.Campaign03?.Doctrine==2?"Militar":"Sin doctrina";
        public static Vector3 FormationOffset(int formation,int index,int count,bool defense)=>formation==1?
            new Vector3((index-(count-1)*.5f)*1.35f,0,0):new Vector3((index%3-1)*1.2f,0,index/3*1.2f*(defense?-1:1));
    }
}
