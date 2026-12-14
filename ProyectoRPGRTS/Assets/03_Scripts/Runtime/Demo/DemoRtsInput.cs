using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aethernia
{
    [DefaultExecutionOrder(-10)]
    public sealed class DemoRtsInput : MonoBehaviour
    {
        public DemoFlow Flow;
        private Vector2 start;
        public bool DefendArmed { get; private set; }
        public void ArmDefend() => DefendArmed = !DefendArmed;
        private PlayerCommands pointer;
        private System.Func<Vector2,bool> rightOrder;
        public bool Dragging { get; private set; }
        public Rect Selection { get; private set; }
        private readonly List<ExplorationUnit>[] groups={new List<ExplorationUnit>(),new List<ExplorationUnit>(),new List<ExplorationUnit>()};
        private void Start(){pointer=Object.FindAnyObjectByType<PlayerCommands>();rightOrder=IssueRightOrder;}
        private void OnDisable()
        {
            if(pointer==null)return;
            pointer.ExternalRtsPointer=false;
            pointer.RtsPointerOrder=null;
        }
        public bool IssueRightOrder(Vector2 at)
        {
            var rts=Flow.Director.Rts;
            if(!rts.Active||!rts.IncludesHero||Flow.Session.Mode!=PrototypeMode.Rts||Flow.Session.Paused||
                !Flow.Session.HeroCanAct||Flow.Session.WorldUiOpen||
                Flow.ExistingHud.CompactView.WindowOpen||Flow.ExistingHud.CompactView.HelpOpen)return false;
            if(!PlayerCommands.TryGroundHit(Camera.main,at,out var hit))return false;
            if(rts.TacticalBattle&&DefendArmed)
            {
                if(hit.collider.GetComponentInParent<ExplorationUnit>()!=null||!rts.DefendTactical(hit.point))return false;
                DefendArmed=false;
                return true;
            }
            var key=Keyboard.current;
            return rts.TacticalBattle&&key!=null&&(key.leftAltKey.isPressed||key.rightAltKey.isPressed)
                ? rts.TacticalCommand(hit.point,hit.collider,true) : rts.Command(hit.point,hit.collider,false);
        }
        private void Update()
        {
            var rts=Flow.Director.Rts;var active=rts.Active&&rts.IncludesHero&&!Flow.Session.Paused;if(pointer!=null){pointer.ExternalRtsPointer=rts.IncludesHero;pointer.RtsPointerOrder=rightOrder;}
            if(Flow.Session.Rules.WorldExploration&&(Flow.Session.WorldUiOpen||Flow.ExistingHud.CompactView.WindowOpen||Flow.ExistingHud.CompactView.HelpOpen))active=false;
            if(!active){Dragging=false;DefendArmed=false;if(!rts.IncludesHero)foreach(var group in groups)group.Clear();return;}
            if(rts.TacticalBattle)
                foreach(var group in groups)group.RemoveAll(unit=>unit==null||!unit.isActiveAndEnabled);
            var mouse=Mouse.current;var key=Keyboard.current;var additive=key!=null&&(key.leftShiftKey.isPressed||key.rightShiftKey.isPressed);
            if(key!=null&&!UiInputGuard.IsTyping)
            {
                if(rts.TacticalBattle&&key.fKey.wasPressedThisFrame)rts.FocusSelection(Flow.CameraRig);
                var number=key.digit1Key.wasPressedThisFrame?0:key.digit2Key.wasPressedThisFrame?1:key.digit3Key.wasPressedThisFrame?2:-1;
                if(number>=0){if(key.leftCtrlKey.isPressed||key.rightCtrlKey.isPressed)rts.RememberGroup(groups[number]);else rts.SelectGroup(groups[number],additive);}
            }
            var camera=Camera.main;if(mouse==null||camera==null)return;var at=mouse.position.ReadValue();var blocked=UiInputGuard.HasUiAt(at)||UiInputGuard.IsTyping;
            if(mouse.leftButton.wasPressedThisFrame&&!blocked){start=at;Dragging=true;}
            if(Dragging)Selection=Rect.MinMaxRect(Mathf.Min(start.x,at.x),Mathf.Min(start.y,at.y),Mathf.Max(start.x,at.x),Mathf.Max(start.y,at.y));
            if(mouse.leftButton.wasReleasedThisFrame&&Dragging)
            {
                Dragging=false;if(blocked)return;
                if((at-start).magnitude>8*Screen.width/1280f)rts.SelectArea(camera,Selection,additive);
                else if(Physics.Raycast(camera.ScreenPointToRay(at),out var hit,150))rts.SelectUnit(hit.collider,additive);
                else if(rts.TacticalBattle)rts.SelectUnit(null,additive);
            }
            if(pointer==null&&mouse.rightButton.wasPressedThisFrame&&!blocked)IssueRightOrder(at);
        }
    }
}
