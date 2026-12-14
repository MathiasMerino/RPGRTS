using System.Linq;
using UnityEngine;

namespace Aethernia
{
    public sealed partial class PartyWorld
    {
        private float nextCompanionAction;
        public static string Tactic(RecruitRecord c)=>c.CompanionTactic==0?"Defensor":c.CompanionTactic==1?"Atacante":"Apoyo";
        public static string Ability(RecruitRecord c)=>c.CompanionTactic==0?"Guardia y ataque cercano":c.CompanionTactic==1?"Ataque de su rol":"Recuperación propia y cobertura";
        public bool CycleTactic(int index)
        {
            var s=Flow.Session.State;
            if(!AtCamp||index<0||index>=s.Companions.Count)return false;
            s.Companions[index].CompanionTactic=(s.Companions[index].CompanionTactic+1)%3;return true;
        }
        public bool ToggleAssistance(int index)
        {
            var s=Flow.Session.State;
            if(!AtCamp||index<0||index>=s.Companions.Count)return false;
            s.Companions[index].Automatic=!s.Companions[index].Automatic;return true;
        }
        private void TickCompanionTurn()
        {
            var e=Flow.Director.Encounter;
            if(!KingdomOperations.Enabled(Flow.Session.State)||!e.GroupActive||Flow.Session.Paused||Time.time<nextCompanionAction)return;
            var current=e.Group.Current;
            if(current.Hostile||current.Hero)return;
            var c=Flow.Session.State.Companions.Find(c=>c.Id==current.Id);
            if(c?.Automatic!=true)return;
            nextCompanionAction=Time.time+.3f;
            var unit=e.GroupUnit(c.Id);if(unit==null||unit.IsMoving||e.GridMoving)return;
            if(c.Order==CompanionOrder.Hold){e.GroupGuard();e.GroupEnd();return;}
            if(!e.Group.ActionAvailable){e.GroupEnd();return;}
            var enemies=e.Group.Members.Where(m=>m.Hostile&&m.Health>0);
            var protect=c.Order==CompanionOrder.Defend||c.CompanionTactic==0?Flow.Director.Hero.transform.position:unit.transform.position;
            var target=c.Order!=CompanionOrder.Defend&&c.CompanionTactic==1?enemies.OrderBy(m=>m.Health).FirstOrDefault():
                enemies.OrderBy(m=>(e.GroupUnit(m.Id).transform.position-protect).sqrMagnitude).FirstOrDefault();
            if(c.Order==CompanionOrder.Attack)target=enemies.FirstOrDefault(m=>m.Id==c.OrderTarget)??target;
            if(target==null){e.GroupEnd();return;}
            e.SelectGroupTarget(target.Id);
            if(c.CompanionTactic==2&&c.Health<current.Profile.Health/2&&e.GroupRecover()){e.GroupEnd();return;}
            if(e.GroupAttack()){e.GroupEnd();return;}
            if(c.CompanionTactic==2||Vector3.Distance(unit.transform.position,Flow.Director.Hero.transform.position)>9||
                e.Group.MovementRemaining<.3f){e.GroupGuard();e.GroupEnd();return;}
            var remaining=e.Group.MovementRemaining;
            e.GroupApproach();
            // A rejected path spends no movement. Yield the turn instead of retrying it forever.
            if(!unit.IsMoving&&!e.GridMoving&&Mathf.Abs(remaining-e.Group.MovementRemaining)<.01f)
            {e.GroupGuard();e.GroupEnd();}
        }
    }
}
