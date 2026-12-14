using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Aethernia
{
    public sealed partial class RtsBattleController
    {
        private readonly HashSet<Soldier> frontierReserve=new();
        public bool FrontierAssault=>IncludesHero&&ContextId=="frontier-assault";
        public int FrontierWave {get;private set;}
        public bool SetCampaignFormation(int value)
        {
            if(!Active||session.Paused||session.WorldUiOpen||!KingdomOperations.Enabled(session.State)||value<0||value>1)return false;
            WorldCampaignState.Ensure(session.State);session.State.Campaign03.Formation=value;session.NotifyLearning("rts-formation");
            session.Say(value==0?"Formación compacta: se aplica a la siguiente orden.":"Formación en línea: se aplica a la siguiente orden.");
            return true;
        }
        private void TickFrontierWaves()
        {
            if(!FrontierAssault||Preparing||FrontierWave!=1||soldiers.Any(s=>s.Team==1&&!frontierReserve.Contains(s)&&Health(s)>0))return;
            FrontierWave=2;
            foreach(var s in frontierReserve)if(Health(s)>0)s.Unit.gameObject.SetActive(true);
            frontierReserve.Clear();session.Say("¡Segunda oleada! Reagrupa la guardia junto al Centro.");
        }
    }
}
