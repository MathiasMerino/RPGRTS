using System;
using System.Linq;
using UnityEngine;
namespace Aethernia
{
    // Chapter facts belong to the existing save; all encounters, travel and rewards use existing services.
    public static class WorldCampaignOperations
    {
        public const string Intro=WorldCampaignState.Intro,Map="wge03:map-viewed",Supplies="wge03:scout-supplies",
            Camp="wge03:camp-investigated",ScoutReward="wge03:scout-reward",Convoy="wge03:convoy-accepted",
            Clue="wge03:convoy-clue",ConvoyFight="wge03:convoy-fight",ConvoyClaimed="wge03:convoy-claimed",
            AssaultWon="wge03:assault-won",AssaultReport="wge03:assault-report",BossSupplies="wge03:boss-supplies",
            Shrine="wge03:shrine",BossFight="wge03:boss-fight",Done="wge03:chapter-done";
        public static bool Has(PrototypeState s,string fact)=>s.Facts.Contains(fact);
        public static bool Add(PrototypeState s,string fact){if(Has(s,fact))return false;s.Facts.Add(fact);return true;}
        public static bool Start(PrototypeState s,ProgressionRules progression)
        {
            if(!KingdomOperations.Enabled(s)||!Has(s,KingdomEvolutionOps.FinalReward)||Has(s,Intro)||!WorldOperations.CanAdd(s,"frontier-dispatch",1))return false;
            WorldOperations.AddItem(s,"frontier-dispatch",1);WorldCampaignState.Ensure(s);Add(s,Intro);
            ProgressionOperations.ReconcileExtendedCap(s,progression);return true;
        }
        public static bool PrepareScout(PrototypeState s)
        {
            if(!Has(s,Intro)||!Has(s,Map)||Has(s,Supplies)||s.Food<3||!s.Companions.Any(c=>c.InParty&&c.Health>0))return false;
            s.Food-=3;Add(s,Supplies);return true;
        }
        public static bool InvestigateCamp(PrototypeState s)=>Has(s,Supplies)&&Add(s,Camp);
        public static bool ClaimScout(PrototypeState s,SettlementRules rules)
        {
            if(!Has(s,Camp)||Has(s,ScoutReward)||!WorldOperations.CanAdd(s,"field-bow",1)||!s.Items.Any(i=>i.Id=="frontier-dispatch"&&i.Count>0))return false;
            Remove(s,"frontier-dispatch");WorldOperations.AddItem(s,"field-bow",1);
            Add(s,ScoutReward);Resources(s,rules,12,6,3);return true;
        }
        public static bool AcceptConvoy(PrototypeState s)=>Has(s,ScoutReward)&&Add(s,Convoy);
        public static bool InvestigateConvoy(PrototypeState s)=>Has(s,Convoy)&&Add(s,Clue);
        public static string ConvoyChoiceError(PrototypeState s,string choice)
        {
            if(!Has(s,ConvoyFight))return "Primero debes despejar el convoy.";
            if(Has(s,ConvoyClaimed))return "La elección del convoy ya está guardada.";
            if(choice!="aid"&&choice!="keep")return "Elige uno de los dos destinos de la carga.";
            if(!WorldOperations.CanAdd(s,"umbral-shard",1))return "La bolsa de misión está llena; conserva la elección pendiente.";
            return null;
        }
        public static bool ChooseConvoy(PrototypeState s,SettlementRules rules,string choice)
        {
            if(ConvoyChoiceError(s,choice)!=null)return false;
            WorldCampaignState.Ensure(s);s.Campaign03.ConvoyChoice=choice;Add(s,ConvoyClaimed);
            WorldOperations.AddItem(s,"umbral-shard",1);
            Resources(s,rules,choice=="aid"?20:30,choice=="aid"?10:12,choice=="aid"?8:2);
            s.ReputationA=Mathf.Clamp(s.ReputationA+(choice=="aid"?4:-2),-100,100);return true;
        }
        public static bool ReportAssault(PrototypeState s,SettlementRules rules)
        {
            if(!Has(s,AssaultWon)||!s.InPlayerSettlement||Has(s,AssaultReport))return false;
            Add(s,AssaultReport);Resources(s,rules,20,15,6);return true;
        }
        public static bool PrepareGuardian(PrototypeState s)
        {
            if(!Has(s,AssaultReport)||Has(s,BossSupplies)||s.Food<4||!s.Companions.Any(c=>c.InParty&&c.Health>0))return false;
            s.Food-=4;Add(s,BossSupplies);return true;
        }
        public static bool InvestigateShrine(PrototypeState s)=>Has(s,BossSupplies)&&Add(s,Shrine);
        public static bool ClaimGuardian(PrototypeState s,SettlementRules rules)
        {
            if(!Has(s,BossFight)||!s.InPlayerSettlement||Has(s,Done)||!WorldOperations.CanAdd(s,2))return false;
            WorldOperations.AddItem(s,"warden-sigil",1);WorldOperations.AddItem(s,EquipmentOperations.AdvancedWeapon(s.ClassId),1);
            Add(s,Done);Resources(s,rules,30,20,8);return true;
        }
        public static bool Delivery(PrototypeState s,SettlementRules rules)
        {
            WorldCampaignState.Ensure(s);var p=s.Campaign03;
            if(!Has(s,ScoutReward)||p.SupplyRuns>=WorldExpansionRules.Shared.SideLimit||s.WorldSeconds<p.NextDeliveryAt||s.Food<5)return false;
            s.Food-=5;p.SupplyRuns++;p.NextDeliveryAt=s.WorldSeconds+WorldExpansionRules.Shared.SideCooldown;
            Add(s,"wge03:side-delivery:"+p.SupplyRuns);Resources(s,rules,6,0,0);s.ReputationA=Mathf.Clamp(s.ReputationA+1,-100,100);return true;
        }
        public static bool CanStartThreat(PrototypeState s)=>Has(s,ScoutReward)&&s.Campaign03.ThreatRuns<WorldExpansionRules.Shared.SideLimit&&
            s.WorldSeconds>=s.Campaign03.NextThreatAt&&!Has(s,ThreatFact(s));
        public static string ThreatFact(PrototypeState s)=>"wge03:side-threat:"+(s.Campaign03.ThreatRuns+1);
        public static bool ClaimThreat(PrototypeState s,SettlementRules rules)
        {
            WorldCampaignState.Ensure(s);var p=s.Campaign03;
            if(p.ThreatRuns>=WorldExpansionRules.Shared.SideLimit||!Has(s,ThreatFact(s)))return false;
            p.ThreatRuns++;p.NextThreatAt=s.WorldSeconds+WorldExpansionRules.Shared.SideCooldown;Resources(s,rules,5,4,0);return true;
        }
        public static bool Cache(PrototypeState s,SettlementRules rules)
        {
            if(!Has(s,Intro)||!Add(s,"wge03:resource-cache"))return false;
            Resources(s,rules,0,5,2);return true;
        }
        private static void Remove(PrototypeState s,string id)
        {var item=s.Items.Find(i=>i.Id==id);if(--item.Count<=0)s.Items.Remove(item);}
        private static void Resources(PrototypeState s,SettlementRules r,int gold,int wood,int food)
        {s.Gold=Math.Min(1000000,s.Gold+gold);var cap=SettlementOperations.Capacity(s,r);s.Wood=Math.Max(s.Wood,Math.Min(cap,s.Wood+wood));s.Food=Math.Max(s.Food,Math.Min(cap,s.Food+food));}
        public static string Objective(PrototypeState s)
        {
            if(Has(s,Done))return MasterCampaignRules.Objective(s);
            if(!Has(s,Intro))return "CAPÍTULO III · LAS CENIZAS DE LA FRONTERA\nBusca al explorador junto al acceso de las ruinas, en la aldea.";
            if(!Has(s,ScoutReward))
                return "EL MENSAJE DEL EXPLORADOR\n"+(!Has(s,Map)?"Abre el mapa regional · M.":!Has(s,Supplies)?"Selecciona un compañero y prepara 3 alimentos con el explorador.":!Has(s,Camp)?"Investiga el campamento abandonado, al este de la aldea.":"Regresa al explorador con el mensaje.");
            if(!Has(s,Convoy))return "EL CONVOY PERDIDO\nHabla con el explorador para aceptar la expedición.";
            if(!Has(s,ConvoyClaimed))return "EL CONVOY PERDIDO\n"+(!Has(s,Clue)?"Investiga los restos del convoy en Ruinas.":!Has(s,ConvoyFight)?"Despeja el convoy: resistente y arquero.":"Decide qué hacer con los suministros del convoy.");
            if(!Has(s,AssaultReport))return "EL ASALTO A LA FRONTERA\n"+CampaignKingdomOperations.AssaultNextStep(s);
            if(!Has(s,BossSupplies))return "EL GUARDIÁN DEL UMBRAL\nPrepara 4 alimentos y compañeros en el enlace de tu reino.";
            if(!Has(s,Shrine))return "EL GUARDIÁN DEL UMBRAL\nInvestiga el santuario oriental de las Ruinas.";
            if(!Has(s,BossFight))return "EL GUARDIÁN DEL UMBRAL\nDerrota al Guardián. Sal del círculo anunciado antes del siguiente turno enemigo.";
            if(!Has(s,Done))return "EL GUARDIÁN DEL UMBRAL\nRegresa al enlace de tu reino para recibir el equipo.";
            return "CAPÍTULO III COMPLETADO\nFortalece tu reino. Entregas y amenazas opcionales: tres de cada tipo, con espera de 120 s de juego.";
        }
    }
}
