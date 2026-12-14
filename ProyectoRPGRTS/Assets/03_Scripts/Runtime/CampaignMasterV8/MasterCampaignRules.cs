using System;using System.Linq;
namespace Aethernia
{
    // Facts use the existing save. Claims never run during loading.
    public static class MasterCampaignRules
    {
        public const string Prefix="wge03:v8:",Four=Prefix+"iv-intro",Prepared=Prefix+"iv-supplies",Evidence=Prefix+"iv-evidence",
            Defense=Prefix+"iv-defense",FourDone=Prefix+"iv-complete",Five=Prefix+"v-intro",FinalSupplies=Prefix+"v-supplies",
            Wardens=Prefix+"v-wardens",FinalFight=Prefix+"v-final-fight",Victory=Prefix+"v-complete";
        const string Baseline=Prefix+"production:";
        public static bool Has(PrototypeState s,string fact)=>s.Facts.Contains(fact);
        static bool Add(PrototypeState s,string fact){if(Has(s,fact))return false;s.Facts.Add(fact);return true;}
        public static int ProductionTarget(PrototypeState s)
        {var key=s.Facts.FirstOrDefault(f=>f.StartsWith(Baseline,StringComparison.Ordinal));return key!=null&&int.TryParse(key.Substring(Baseline.Length),out var n)?n:Math.Min(1000000,(s.Demo?.Produced??0)+2);}
        public static bool StartFour(PrototypeState s)
        {if(!Has(s,WorldCampaignOperations.Done)||Has(s,Four))return false;Add(s,Four);s.Facts.Add(Baseline+Math.Min(1000000,(s.Demo?.Produced??0)+2));return true;}
        public static bool CanPrepare(PrototypeState s)=>Has(s,Four)&&!Has(s,Prepared)&&s.InPlayerSettlement&&s.Kingdom.Level>=3&&
            s.Wood>=5&&s.Food>=3&&(ProductionAutomation.Enabled(s)?ProductionAutomation.Organized(s):(s.Demo?.Produced??0)>=ProductionTarget(s))&&KingdomEvolutionOps.Guards(s).Count>=3;
        public static bool Prepare(PrototypeState s)
        {if(!CanPrepare(s))return false;s.Wood-=5;s.Food-=3;return Add(s,Prepared);}
        public static bool DefenseReady(PrototypeState s)=>Has(s,Prepared)&&Has(s,Evidence)&&!Has(s,Defense)&&
            s.InPlayerSettlement&&KingdomEvolutionOps.Guards(s).Count>=3&&s.Buildings.Any(b=>b.Id=="townhall")&&s.Buildings.Any(b=>b.Id=="barracks");
        public static bool ClaimFour(PrototypeState s)
        {if(!Has(s,Defense)||!s.InPlayerSettlement||!Add(s,FourDone))return false;s.Gold=Math.Min(1000000,s.Gold+25);return true;}
        public static bool StartFive(PrototypeState s)=>Has(s,FourDone)&&Add(s,Five);
        public static bool PrepareFinal(PrototypeState s)
        {if(!Has(s,Five)||Has(s,FinalSupplies)||!s.InPlayerSettlement||s.Food<4||!s.Companions.Any(c=>c.InParty&&c.Health>0))return false;s.Food-=4;return Add(s,FinalSupplies);}
        public static bool CanFight(PrototypeState s,string fact)=>fact==Evidence?Has(s,Prepared)&&!Has(s,Evidence):
            fact==Wardens?Has(s,FinalSupplies)&&!Has(s,Wardens):fact==FinalFight&&Has(s,Wardens)&&!Has(s,FinalFight);
        public static bool Finish(PrototypeState s,bool seal)
        {if(!Has(s,FinalFight)||!s.InPlayerSettlement||Has(s,Victory))return false;Add(s,Victory);Add(s,Prefix+(seal?"seal":"watch"));
            s.Gold=Math.Min(1000000,s.Gold+40);s.ReputationA=Math.Clamp(s.ReputationA+(seal?4:2),-100,100);return true;}
        public static string Objective(PrototypeState s)
        {
            if(!Has(s,Four))return "CAPÍTULO IV · SOMBRAS SOBRE EL REINO\nHabla con el enlace de tu reino para recibir el informe.";
            if(!Has(s,Prepared)&&s.Kingdom.Level<3)return "FORTALECE EL REINO\nEn tu territorio, abre Reino (K): "+(s.Kingdom.Level<2?"asciende a nivel 2 y mejora Centro, Cuartel y edificios.":"mejora Centro, Cuartel y los edificios requeridos.")+" Consulta los costes en K y asciende a nivel 3 antes de preparar la defensa.";
            if(!Has(s,Prepared)&&ProductionAutomation.Enabled(s))return "SUMINISTROS PARA LA DEFENSA\nOrganiza una Granja o Taller con trabajadores; asigna tres guardias y entrega 5 madera y 3 alimento al enlace. No necesitas esperar entregas adicionales.";
            if(!Has(s,Prepared))return $"SUMINISTROS PARA LA DEFENSA\nProduce {Math.Max(0,ProductionTarget(s)-(s.Demo?.Produced??0))} recursos más. Activa una Granja o Taller y asigna trabajadores desde el edificio. Asigna tres guardias y entrega 5 madera y 3 alimento en el enlace.";
            if(!Has(s,Evidence))return "LA PATRULLA DEL UMBRAL\nRevisa el hito de las Ruinas con tus compañeros y despeja la patrulla.";
            if(!Has(s,Defense))return "SOMBRAS SOBRE EL REINO\nRegresa al enlace, organiza tres guardias y defiende el Centro.";
            if(!Has(s,FourDone))return "EL REINO RESISTE\nInforma al enlace para recibir 25 oro y cerrar el Capítulo IV.";
            if(!Has(s,Five))return "CAPÍTULO V · EL DESTINO DE AETHERNIA\nEscucha el último informe en el enlace.";
            if(!Has(s,FinalSupplies))return "LA ÚLTIMA EXPEDICIÓN\nSelecciona compañeros vivos y entrega 4 alimentos en el enlace.";
            if(!Has(s,Wardens))return "LOS VIGÍAS DEL PASO\nDespeja la entrada del santuario en las Ruinas.";
            if(!Has(s,FinalFight))return "EL DESTINO DE AETHERNIA\nEnfrenta al guardián del santuario con tu grupo. Evita sus señales de ataque.";
            if(!Has(s,Victory))return "EL ÚLTIMO INFORME\nRegresa al enlace del reino y decide cómo proteger el paso.";
            return "ARCO COMPLETADO · CRÓNICAS DE AETHERNIA\n"+(Has(s,Prefix+"seal")?"El paso queda sellado.":"Tus vigías custodiarán las ruinas.")+"\nPuedes seguir explorando o regresar al título.";
        }
    }
}
