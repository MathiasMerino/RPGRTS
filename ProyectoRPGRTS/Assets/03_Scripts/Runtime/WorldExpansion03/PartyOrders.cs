using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
namespace Aethernia
{
    public sealed partial class PartyWorld
    {
        private readonly Dictionary<string,string> equipmentSeen=new();
        public static string OrderTitle(CompanionOrder order)=>order==CompanionOrder.Hold?"Mantener":order==CompanionOrder.Attack?"Atacar objetivo":order==CompanionOrder.Defend?"Defender héroe":"Seguir";
        public bool OrderCompanions(CompanionOrder order)
        {
            var session=Flow.Session;var e=Flow.Director.Encounter;
            if(!KingdomOperations.Enabled(session.State)||!Flow.IsPlaying||session.Paused||session.WorldUiOpen||
                session.Mode!=PrototypeMode.Exploration&&session.Mode!=PrototypeMode.TurnCombat)return false;
            if(order==CompanionOrder.Attack&&(!e.GroupActive||!e.Group.Members.Any(m=>m.Id==e.GroupTarget&&m.Hostile&&m.Health>0)))
            {session.Say("Selecciona un enemigo del encuentro para ordenar el ataque.");return false;}
            var active=session.State.Companions.Where(c=>c.InParty&&c.Health>0).ToArray();if(active.Length==0)return false;
            foreach(var c in active)
            {
                c.Order=order==CompanionOrder.Regroup?CompanionOrder.Follow:order;
                c.OrderTarget=order==CompanionOrder.Attack?e.GroupTarget:"";
                if(units.TryGetValue(c.Id,out var u)){c.LogicalPosition=u.transform.position;if(order==CompanionOrder.Hold)u.Stop();}
                if(session.Mode==PrototypeMode.TurnCombat)c.Automatic=true;
            }
            session.Say(order==CompanionOrder.Regroup?"Grupo: regresar a formación.":"Grupo: "+OrderTitle(order));
            return true;
        }
        public bool EquipCompanion(int index,string id)
        {
            var s=Flow.Session.State;if(index<0||index>=s.Companions.Count)return false;
            var ok=CompanionEquipment.Equip(s,s.Companions[index],id,Flow.Session.Rules,AtCamp);
            if(ok){Reconcile();Flow.Director.Save(Flow.SlotPath);}return ok;
        }
        public bool UnequipCompanion(int index)
        {
            var s=Flow.Session.State;if(index<0||index>=s.Companions.Count)return false;var c=s.Companions[index];
            var ok=CompanionEquipment.Unequip(s,c,!string.IsNullOrEmpty(c.MainWeapon),AtCamp);
            if(ok){Reconcile();Flow.Director.Save(Flow.SlotPath);}return ok;
        }
        private void ApplyCompanionGear(RecruitRecord c,ExplorationUnit u)
        {
            var signature=(c.MainWeapon??"")+"|"+(c.BodyArmour??"");
            if(equipmentSeen.TryGetValue(c.Id,out var seen)&&seen==signature)return;
            equipmentSeen[c.Id]=signature;
            if(signature=="|"&&seen==null)return;
            var model=u.GetComponentInChildren<CharacterVisualModel>();
            if(model!=null)model.ApplyEquipment(new PrototypeState{
                Weapon=string.IsNullOrEmpty(c.MainWeapon)?(c.Role=="swordsman"?"training-sword":""):c.MainWeapon,
                Armour=string.IsNullOrEmpty(c.BodyArmour)?"cloth":c.BodyArmour});
        }
        private bool HoldCompanion(RecruitRecord c,ExplorationUnit unit)
        {
            if(c==null)return false;
            if(c.Order!=CompanionOrder.Hold){c.LogicalPosition=unit.transform.position;return false;}
            if(Vector3.Distance(unit.transform.position,c.LogicalPosition)>.4f&&!unit.IsMoving&&
                NavMesh.SamplePosition(c.LogicalPosition,out var at,.5f,NavMesh.AllAreas))unit.TryMoveTo(at.position);
            return true;
        }
    }
}
