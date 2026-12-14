using System.Linq;
using UnityEngine;
namespace Aethernia
{
    // One read-only view of existing progress, shared by HUD, journal and wayfinding.
    public static class CampaignGuidance
    {
        public static int Phase(PrototypeState s)=>Chapter01Log.Current(s)!=null?1:!s.Facts.Contains(KingdomEvolutionOps.FinalReward)?2:
            !s.Facts.Contains(WorldCampaignOperations.Done)?3:!s.Facts.Contains(MasterCampaignRules.FourDone)?4:5;
        public static bool Active(PrototypeState s)=>!s.Facts.Contains(MasterCampaignRules.Victory);
        public static string ChapterTitle(PrototypeState s)=>Phase(s) switch{1=>"CAPÍTULO I · LA FRONTERA OLVIDADA",2=>"CAPÍTULO II · ECOS DEL UMBRAL",
            3=>"CAPÍTULO III · LAS CENIZAS DE LA FRONTERA",4=>"CAPÍTULO IV · SOMBRAS SOBRE EL REINO",_=>"CAPÍTULO V · EL DESTINO DE AETHERNIA"};
        public static string Objective(PrototypeState s)
        {
            var next=Chapter01Log.Next(s);if(next!=null)return Chapter01Log.Current(s).Title.ToUpperInvariant()+"\n"+next.Text;
            if(!KingdomOperations.Enabled(s))return "CAPÍTULO I COMPLETADO\nHabla con Tarek en la aldea para continuar.";
            if(s.Facts.Contains(KingdomEvolutionOps.FinalReward))return WorldCampaignOperations.Objective(s);
            if(s.Facts.Contains(KingdomOperations.Reward))return KingdomEvolutionOps.Objective(s);
            if(!s.Companions.Any(c=>c.SpecialId==KingdomOperations.CompanionId))return "CAPÍTULO II · ECOS DEL UMBRAL\nHabla con Tarek en la aldea para incorporar a Ilan.";
            if(!s.Facts.Contains(KingdomOperations.Supplies))return "LA PRIMERA EXPEDICIÓN\nCentro del campamento → Preparar expedición; selecciona a Ilan y reserva 2 alimentos.";
            return "LA PRIMERA EXPEDICIÓN\n"+(s.Facts.Contains(KingdomOperations.Encounter)?"Vuelve a la Tierra Prometida para recibir la recompensa.":
                s.Facts.Contains(KingdomOperations.Visited)?"Resuelve una guardianía en las ruinas con Ilan en tu grupo.":"Viaja a las Ruinas del Umbral con Ilan en tu grupo.");
        }
        public static string CompactObjective(PrototypeState s)
        {
            if(WorldV10.Instance?.Region==1)return WorldV10.Instance.ForestObjective;
            if(s.Facts.Contains(MasterCampaignRules.Four)&&!s.Facts.Contains(MasterCampaignRules.Prepared)&&s.Kingdom.Level<3)
                return "FORTALECE EL REINO\nAbre Reino (K) en tu territorio y asciende a nivel 3.";
            if(s.Facts.Contains(MasterCampaignRules.Four)&&!s.Facts.Contains(MasterCampaignRules.Prepared)&&s.Kingdom.Level>=3)
                return ProductionAutomation.Enabled(s)?"SOMBRAS SOBRE EL REINO\nGranja o Taller con trabajadores, 3 guardias y 5 madera/3 alimento para el enlace.":$"SOMBRAS SOBRE EL REINO\nProduce {Mathf.Max(0,MasterCampaignRules.ProductionTarget(s)-(s.Demo?.Produced??0))} más, asigna 3 guardias y entrega 5 madera/3 alimento al enlace.";
            return Objective(s);
        }
        static Vector3 Point(string id,Vector3 fallback)
        {foreach(var p in Object.FindObjectsByType<InteractionPoint>())if(p.FactId==id)return p.transform.position;return fallback;}
        public static Vector3 Target(DemoFlow f)
        {
            if(Tutorial122Context.TryTarget(f,out var contextual))return contextual;
            if(f.GetComponent<WorldV10>() is WorldV10 world&&world.Region==1)return world.ForestTarget;
            var s=f.Session.State;var chapter=f.Session.Chapter01;if(chapter==null)return f.Director.Hero.transform.position;
            if(!chapter.IsComplete)return chapter.TargetPosition;
            var origin=PlayerSettlementTravel.Origin;var link=origin+new Vector3(-18,0,-5);var town=s.Buildings.Find(b=>b.Id=="townhall");var centre=town==null?origin:origin+town.Position;Vector3 destination;
            bool Has(string fact)=>s.Facts.Contains(fact);
            if(Has(MasterCampaignRules.Four)&&!Has(MasterCampaignRules.Prepared)&&s.Kingdom.Level<3)destination=origin;
            else if(Has(KingdomEvolutionOps.FinalReward))destination=f.GetComponent<WorldExpansionChapter>()?.TargetPosition??chapter.CampPosition;
            else if(Has(KingdomOperations.Reward))
            {
                if(!Has(KingdomEvolutionOps.Brief))destination=chapter.CampPosition;
                else if(!Has(KingdomEvolutionOps.Consult)||!Has(KingdomEvolutionOps.Supplies))destination=centre;
                else if(!Has(KingdomEvolutionOps.Signals))destination=Point(KingdomEvolutionChapter.SignalsId,origin+new Vector3(20,0,8));
                else if(!Has(KingdomEvolutionOps.DefenseWon))destination=origin;
                else if(!Has(KingdomEvolutionOps.DefenseReported))destination=link;
                else if(!Has(KingdomEvolutionOps.EchoSupplies))destination=centre;
                else if(!Has(KingdomEvolutionOps.Clue))destination=Point(KingdomEvolutionChapter.ClueId,new Vector3(72,0,2));
                else if(!Has(KingdomEvolutionOps.Fight))destination=Point(KingdomEvolutionChapter.ClueId,new Vector3(72,0,2));
                else destination=link;
            }
            else if(!Has(KingdomOperations.Supplies))destination=!s.Companions.Any(c=>c.SpecialId==KingdomOperations.CompanionId)?chapter.CampPosition:centre;
            else destination=Has(KingdomOperations.Encounter)?origin:Point("umbral-battle-1",new Vector3(78,0,0));
            // Lead through actual gateways, not straight across disconnected regions.
            var travel=f.Session.SettlementTravel;var dungeon=Object.FindAnyObjectByType<DungeonExpedition>();
            bool destinationLand=Vector3.Distance(destination,origin)<55,destinationRuins=destination.x>65;
            if(travel!=null)
            {
                if(s.InPlayerSettlement&&!destinationLand)return Point(PlayerSettlementTravel.ExitGate,PlayerSettlementTravel.Entry);
                if(!s.InPlayerSettlement&&destinationLand)return dungeon?.Inside==true?Point("umbral-exit",new Vector3(70,0,-4)):travel.VillageGatePosition;
            }
            if(dungeon!=null){if(dungeon.Inside&&!destinationRuins)return Point("umbral-exit",new Vector3(70,0,-4));if(!dungeon.Inside&&destinationRuins)return Point("umbral-entry",dungeon.SurfaceReturn);}
            return destination;
        }
    }
}
