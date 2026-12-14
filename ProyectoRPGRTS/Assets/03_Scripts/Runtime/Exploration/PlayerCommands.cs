using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Aethernia
{
    public sealed class PlayerCommands : MonoBehaviour
    {
        [SerializeField] private Camera view;
        [SerializeField] private ExplorationUnit hero;
        [SerializeField] private GameSession session;
        public InteractionPoint Target { get; private set; }
        public ExplorationUnit Hero => hero;
        public System.Func<bool> ModalOpen;
        public bool NearbyInteraction { get; set; }
        public bool ExternalRtsPointer { get; set; }
        public System.Func<Vector2,bool> RtsPointerOrder;
        public int InteractKeyPresses { get; private set; }
        public bool LastInteractBlocked { get; private set; }
        private readonly Collider[] nearby=new Collider[24];
        private float nextNearby;
        public InteractionPoint CurrentInteraction { get; private set; }
        public InteractionPoint RefreshNearby()
        {
            if(session==null||hero==null||session.Mode!=PrototypeMode.Exploration||session.Paused||session.WorldUiOpen||(ModalOpen?.Invoke()??false)){CurrentInteraction=null;return null;}
            var count=Physics.OverlapSphereNonAlloc(hero.transform.position,2.2f,nearby,~0,QueryTriggerInteraction.Collide);
            InteractionPoint best=null;var score=float.MaxValue;
            for(var i=0;i<count;i++)
            {var candidate=nearby[i].GetComponentInParent<InteractionPoint>();if(candidate==null||!candidate.isActiveAndEnabled||!candidate.Available(session))continue;
             // A decorative counter may delegate its nearby prompt to its actual merchant.
             var preferred=candidate.PreferredInteraction;
             if(preferred!=null&&preferred.isActiveAndEnabled&&preferred.Available(session)&&
                 Vector3.Distance(hero.transform.position,preferred.transform.position)<=preferred.Reach&&HasInteractionSight(preferred))candidate=preferred;
             var d=Vector3.Distance(hero.transform.position,candidate.transform.position);if(d>candidate.Reach)continue;
             if(session.Rules.WorldExploration&&!HasInteractionSight(candidate))continue;
             var direction=candidate.transform.position-hero.transform.position;direction.y=0;
             var focus=session.Rules.WorldExploration?Vector3.Dot(hero.transform.forward,direction.normalized)*.18f:0;
             var rank=d-(candidate==CurrentInteraction ? .25f : 0)-focus-(candidate==Target ? .1f : 0);if(rank<score){best=candidate;score=rank;}}
            CurrentInteraction=best;return best;
        }
        public void Configure(Camera camera, ExplorationUnit unit, GameSession game)
        { view = camera; hero = unit; session = game; }
        private readonly RaycastHit[] sightHits=new RaycastHit[32];
        public bool HasInteractionSight(InteractionPoint point)
        {
            if(point==null||hero==null)return false;
            var start=hero.transform.position+Vector3.up;var end=point.transform.position+Vector3.up;
            var direction=end-start;var distance=direction.magnitude;if(distance<.01f)return true;
            var count=Physics.RaycastNonAlloc(start,direction/distance,sightHits,distance,~0,QueryTriggerInteraction.Ignore);
            if(count==sightHits.Length)return false; // Una consulta saturada no autoriza atravesar geometría no examinada.
            var party=FindAnyObjectByType<PartyWorld>();
            for(var i=0;i<count;i++)
            {
                var t=sightHits[i].transform;
                if(t.IsChildOf(hero.transform)||t.IsChildOf(point.transform)||point.transform.IsChildOf(t))continue;
                // A following ally must not cancel a conversation by walking between its participants.
                var actor=t.GetComponentInParent<ExplorationUnit>();
                bool companion=false;
                if(actor!=null&&party!=null)foreach(var member in party.Units.Values)
                    if(member==actor){companion=true;break;}
                if(companion)continue;
                return false;
            }
            return true;
        }
        public InputAction InteractInput=>interactAction;
        private InputAction primaryAction, secondaryAction, cancelPlacementAction, interactAction;
        private Vector2? primaryPointer, secondaryPointer;

        private void OnEnable()
        {
            primaryAction = new InputAction(type:InputActionType.Button,binding:"<Mouse>/leftButton");
            secondaryAction = new InputAction(type:InputActionType.Button,binding:"<Mouse>/rightButton");
            primaryAction.performed += OnPrimaryPointer;
            secondaryAction.performed += OnSecondaryPointer;
            cancelPlacementAction = new InputAction(type: InputActionType.Button, binding: "<Keyboard>/escape");
            cancelPlacementAction.performed += OnCancelPlacement;
            cancelPlacementAction.Enable();
            interactAction = new InputAction(type: InputActionType.Button, binding: "<Keyboard>/e");
            interactAction.performed += OnInteract;
            interactAction.Enable();
            primaryAction.Enable();
            secondaryAction.Enable();
        }

        private void OnDisable()
        {
            primaryAction?.Dispose();
            secondaryAction?.Dispose();
            cancelPlacementAction?.Dispose();
            interactAction?.Dispose();
            primaryAction=secondaryAction=cancelPlacementAction=interactAction=null;
            primaryPointer=secondaryPointer=null;
        }

        private void OnPrimaryPointer(InputAction.CallbackContext context)
        {
            if(context.control.device is Mouse device)primaryPointer=device.position.ReadValue();
        }

        private void OnSecondaryPointer(InputAction.CallbackContext context)
        {
            if(context.control.device is Mouse device)
            {
                secondaryPointer=device.position.ReadValue();
            }
        }

        private void OnInteract(InputAction.CallbackContext context)
        {
            InteractKeyPresses++;
            LastInteractBlocked = UiInputGuard.IsTyping || (ModalOpen?.Invoke() ?? false) ||
                session == null || session.Paused || session.WorldUiOpen || session.Mode != PrototypeMode.Exploration;
            if (!LastInteractBlocked) Interact();
        }

        private void OnCancelPlacement(InputAction.CallbackContext context)
        {
            if(UiEscapeRouter.Active!=null){UiEscapeRouter.Active.Handle();primaryPointer=secondaryPointer=null;return;}
            if (session == null || session.Mode != PrototypeMode.Construction || session.Paused ||
                session.WorldUiOpen || UiInputGuard.IsTyping || (ModalOpen?.Invoke() ?? false)) return;
            if (session.Construction?.CancelPlacement() != true)
            {
                session.ExitConstruction?.Invoke();
                return;
            }
            primaryPointer = secondaryPointer = null;
            session.Say("Colocación cancelada.");
        }

        private void Update()
        {
            var primary=primaryPointer;
            var secondary=secondaryPointer;
            primaryPointer=secondaryPointer=null;
            var mouse=Mouse.current;
            if(mouse!=null)
            {
                if(!primary.HasValue&&mouse.leftButton.wasPressedThisFrame)primary=mouse.position.ReadValue();
                if(!secondary.HasValue&&mouse.rightButton.wasPressedThisFrame)secondary=mouse.position.ReadValue();
            }
            var modal = ModalOpen?.Invoke() ?? false;
            if (session.Construction is WorldConstruction construction && construction.IsPlacing)
            {
                if (session.Mode != PrototypeMode.Construction) construction.CancelPlacement();
                else if (view != null && mouse != null)
                {
                    var cursor = mouse.position.ReadValue();
                    var blocked = modal || UiInputGuard.IsTyping || UiInputGuard.HasUiAt(cursor);
                    construction.UpdatePlacementPointer(view, cursor, blocked);
                }
            }
            if(modal||session.Paused||session.WorldUiOpen||session.Mode==PrototypeMode.MainMenu||session.Mode==PrototypeMode.CharacterCreation||session.Mode==PrototypeMode.Intro)return;
            if(ExternalRtsPointer&&session.Mode==PrototypeMode.Rts)
            {
                if(secondary.HasValue)RtsPointerOrder?.Invoke(secondary.Value);
                return;
            }
            if(session.Rules.UxExperience&&Time.unscaledTime>=nextNearby){nextNearby=Time.unscaledTime+.1f;RefreshNearby();}
            if(view!=null&&primary.HasValue)
                IssuePointer(primary.Value,true,UiInputGuard.IsTyping||UiInputGuard.HasUiAt(primary.Value));
            if(view!=null&&secondary.HasValue)
                IssuePointer(secondary.Value,false,UiInputGuard.IsTyping||UiInputGuard.HasUiAt(secondary.Value));
        }
        public static bool TryGroundHit(Camera camera,Vector2 point,out RaycastHit hit)
        {
            hit=default;
            return camera!=null&&camera.pixelRect.Contains(point)&&!UiInputGuard.IsTyping&&!UiInputGuard.HasUiAt(point)&&
                Physics.Raycast(camera.ScreenPointToRay(point),out hit,150,~0,QueryTriggerInteraction.Ignore);
        }

        public bool IssuePointer(Vector2 screenPoint, bool primary, bool blockedByUi)
        {
            if (blockedByUi || (!session.HeroCanAct&&!(session.Mode==PrototypeMode.TurnCombat&&WorldV10.Instance?.Flow.Director.Encounter.Group?.RescueRules==true)) || session.Paused || session.WorldUiOpen || (ModalOpen?.Invoke()??false)) return false;
            var mode = session.Mode;
            if (mode == PrototypeMode.MainMenu || mode == PrototypeMode.CharacterCreation || mode == PrototypeMode.Intro) return false;
            if (mode == PrototypeMode.Construction)
                return primary && session.Construction!=null && (session.Construction.IsPlacing?session.Construction.ConfirmPlacement(view,screenPoint):session.Construction.TrySelectBuilt(view,screenPoint));
            RaycastHit hit;
            var found=primary?Physics.Raycast(view.ScreenPointToRay(screenPoint),out hit,150,~0,QueryTriggerInteraction.Collide):
                TryGroundHit(view,screenPoint,out hit);
            if (!found)
            {
                if (!primary) session.Say("No hay terreno visible para esa orden.");
                return false;
            }
            if(session.Mode==PrototypeMode.TurnCombat&&WorldV10.Instance!=null)
            {
                var encounter=WorldV10.Instance.Flow.Director.Encounter;
                if(encounter.GridEnabled)return encounter.Move(hit.point);
                if(!primary)return false;
            }
            if (session.Mode != PrototypeMode.Exploration) return session.RouteWorldClick(hit.point, hit.collider, primary);
            if (primary)
            {
                if(session.Construction!=null&&session.Construction.TrySelectBuilt(view,screenPoint,!(session.State.InPlayerSettlement&&session.Construction.Settlement?.Management08==true)))return true;
                var unit = hit.collider.GetComponentInParent<ExplorationUnit>();
                if (unit != null) { hero.Select(true); session.Say("Personaje seleccionado. Clic derecho para caminar."); return true; }
                Target = hit.collider.GetComponentInParent<InteractionPoint>();
                if (Target != null && Target.Available(session))
                {
                    var close=Vector3.Distance(hero.transform.position,Target.transform.position)<=Target.Reach;
                    var accessible=close&&(!session.Rules.WorldExploration||HasInteractionSight(Target));
                    session.Say(accessible?"E · "+Target.ContextAction+" — "+Target.DisplayName:
                        (close?"Busca acceso para ":"Acércate para ")+Target.ContextAction.ToLowerInvariant()+" · "+Target.DisplayName);
                    return true;
                }
                if (!session.Rules.UxExperience) hero.Select(false);
                return false;
            }
            if (!hero.IsSelected && !session.Rules.UxExperience) { session.Say("Selecciona primero tu personaje con clic izquierdo."); return false; }
            var accepted = hero.TryMoveTo(hit.point);
            if (!accepted) session.Say("No hay un camino accesible hasta ese punto.");
            return accepted;
        }
        public bool Interact()
        {
            if(!session.HeroCanAct||session.Paused||session.WorldUiOpen||(ModalOpen?.Invoke()??false)||session.Mode!=PrototypeMode.Exploration)return false;
            if(session.Rules.UxExperience){var selected=RefreshNearby();return selected!=null?selected.TryInteract(hero,session):session.Construction!=null&&session.Construction.TrySelectNearest();}
            if(Target!=null&&(!NearbyInteraction||Vector3.Distance(Target.transform.position,hero.transform.position)<=2.2f))return Target.TryInteract(hero,session);
            if(!NearbyInteraction)return false;
            var count=Physics.OverlapSphereNonAlloc(hero.transform.position,2.2f,nearby,~0,QueryTriggerInteraction.Collide);InteractionPoint closest=null;var distance=float.MaxValue;
            for(var i=0;i<count;i++)
            {var point=nearby[i].GetComponentInParent<InteractionPoint>();if(point==null)continue;var d=Vector3.Distance(point.transform.position,hero.transform.position);if(d<=2.2f&&d<distance){closest=point;distance=d;}}
            if(closest==null)return false;Target=closest;return Target.TryInteract(hero,session);
        }
    }
}
