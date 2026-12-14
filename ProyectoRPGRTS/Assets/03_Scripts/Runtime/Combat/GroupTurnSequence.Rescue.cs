using System;
using System.Linq;
namespace Aethernia
{
    public enum TacticalLifeState { Alive, Downed, Stabilized, Recovered, Dead }
    public sealed partial class GroupTurnSequence
    {
        public bool RescueRules {get;private set;}
        public bool BonusActionAvailable {get;private set;}=true;
        public void ObserveDowned()
        {
            if(!RescueRules)return;
            foreach(var a in Members.Where(a=>!a.Hostile&&a.Health<=0))
            {
                if(a.DownedRound<0){a.DownedRound=Round;if(a.WasRescued)a.Stabilized=false;}
                if(!a.Stabilized&&Round-a.DownedRound>=3)a.PermanentlyDead=true;
            }
        }
        public bool CanHelp(TacticalCombatant target,float distance,bool clear)
        {
            ObserveDowned();
            return RescueRules&&!Finished&&!Current.Hostile&&Current.Health>0&&BonusActionAvailable&&target!=null&&Members.Contains(target)&&!target.Hostile&&target.Health<=0&&!target.PermanentlyDead&&!target.WasRescued&&float.IsFinite(distance)&&distance>=0&&distance<=2&&clear;
        }
        public bool Help(TacticalCombatant target,float distance,bool clear)
        {
            if(!CanHelp(target,distance,clear))return false;
            BonusActionAvailable=false;target.Stabilized=true;target.WasRescued=true;target.Health=1;target.DownedRound=-1;
            LastResolution=new CombatResolution(++sequence,CombatSide.Player,CombatActionKind.Recover,healing:1,before:0,after:1);return true;
        }
    }
}
