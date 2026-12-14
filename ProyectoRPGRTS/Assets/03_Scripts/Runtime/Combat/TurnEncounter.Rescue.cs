using System.Linq;
using UnityEngine;
namespace Aethernia
{
    public sealed partial class TurnEncounter
    {
        public TacticalCombatant HelpTarget
        {
            get
            {
                if(!InGroup||!GroupReady()||!Group.RescueRules)return null;
                var source=GroupUnit(Group.Current.Id);
                return Group.Members.Where(a=>!a.Hostile&&a.Health<=0&&GroupUnit(a.Id)!=null)
                    .OrderBy(a=>Vector3.Distance(source.transform.position,GroupUnit(a.Id).transform.position))
                    .FirstOrDefault(a=>Group.CanHelp(a,Vector3.Distance(source.transform.position,GroupUnit(a.Id).transform.position),HasClearAttackLine(source,GroupUnit(a.Id))));
            }
        }
        public bool HelpAlly()
        {
            var target=HelpTarget;if(target==null)return false;
            var source=GroupUnit(Group.Current.Id);var at=GroupUnit(target.Id);
            if(!Group.Help(target,Vector3.Distance(source.transform.position,at.transform.position),HasClearAttackLine(source,at)))return false;
            CancelMovementSelection();source.GetComponentInChildren<HumanoidAnimationDriver>()?.TryPlay(CharacterMotion.Defend);
            at.GetComponentInChildren<HumanoidAnimationDriver>()?.SetDefeated(false);
            if(Group.Current.Hero)session.NotifyLearning("bonus");GroupPresent(Group.Current,target);GroupRefresh();session.Say(target.Title+" se incorpora con 1 PV · acción adicional gastada.");return true;
        }
        private void PreserveRescueOutcome()
        {
            if(!Group.RescueRules||!Group.Won)return;
            foreach(var actor in Group.Members.Where(a=>!a.Hostile&&a.Health<=0))
            {
                if(actor.Hero){actor.Health=1;continue;}
                var fact=(actor.PermanentlyDead?"v11:dead:":"v11:stabilized:")+actor.Id;
                if(!session.State.Facts.Contains(fact))session.State.Facts.Add(fact);
                if(!actor.PermanentlyDead)actor.Stabilized=true;
            }
        }
    }
}
