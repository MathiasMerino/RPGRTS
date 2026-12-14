using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Aethernia
{
    [RequireComponent(typeof(Camera))]
    [DefaultExecutionOrder(100)]
    public sealed class IsometricCameraRig : MonoBehaviour
    {
        [SerializeField] private Vector3 focus;
        [SerializeField, Range(35, 50)] private float elevation = 35.26439f;
        [SerializeField] private float initialYaw = 45f;
        [SerializeField] private float explorationZoom = 5.2f;
        [SerializeField] private float explorationZoomLimit = 12f;
        public void ConfigureComposition(float angle, float heading, float explorationSize, float maximum)
        {
            elevation = Mathf.Clamp(angle, 35, 50);
            initialYaw = heading;
            explorationZoom = explorationSize;
            explorationZoomLimit = Mathf.Max(explorationSize, maximum);
        }
        [SerializeField] private float size = 12;
        [SerializeField] private float minimumSize = 7;
        [SerializeField] private float maximumSize = 25;
        [SerializeField] private float panSpeed = 12;
        [SerializeField] private Vector2 horizontalLimits = new Vector2(-18, 18);
        [SerializeField] private Vector2 verticalLimits = new Vector2(-18, 18);
        public System.Func<bool> ModalOpen;
        private Camera view;
        public ExplorationUnit FollowTarget;
        private Vector3 smoothedFocus,followVelocity,lastHero;
        private float smoothedSize,manualUntil,yaw=45,smoothedYaw=45;
        public bool CinematicControls { get; set; }
        private PrototypeMode previousMode;
        private bool smoothInitialized;
        private bool Ux=>InputSession!=null&&InputSession.Rules.UxExperience;
        private void LateUpdate()
        {
            if(!Ux)return;
            var mode=InputSession.Mode;
            if(mode!=previousMode)
            {
                ConfigureMode(mode);
            }
            if(FollowTarget!=null&&mode==PrototypeMode.Exploration&&!InputSession.Paused&&Time.unscaledTime>manualUntil)
            {
                var point=FollowTarget.transform.position;var velocity=Time.unscaledDeltaTime>0?(point-lastHero)/Time.unscaledDeltaTime:Vector3.zero;
                focus=point+Vector3.ClampMagnitude(velocity*.12f,.5f);focus.y=0;
            }
            if(FollowTarget!=null)lastHero=FollowTarget.transform.position;
            focus.x=Mathf.Clamp(focus.x,horizontalLimits.x,horizontalLimits.y);focus.z=Mathf.Clamp(focus.z,verticalLimits.x,verticalLimits.y);
            if(!smoothInitialized||Vector3.Distance(smoothedFocus,focus)>(CinematicControls?52:30)){smoothedFocus=focus;smoothedSize=size;smoothInitialized=true;followVelocity=Vector3.zero;}
            smoothedFocus=Vector3.SmoothDamp(smoothedFocus,focus,ref followVelocity,.18f,100,Time.unscaledDeltaTime);
            smoothedSize=Mathf.Lerp(smoothedSize,size,1-Mathf.Exp(-10*Time.unscaledDeltaTime));
            smoothedYaw=Mathf.LerpAngle(smoothedYaw,yaw,1-Mathf.Exp(-12*Time.unscaledDeltaTime));
            ApplyPose(smoothedFocus,smoothedSize);
        }
        private void ConfigureMode(PrototypeMode mode)
        {
            previousMode=mode;
            manualUntil=0;
            if(CinematicControls)
            {
                (minimumSize,maximumSize,size)=mode switch
                {
                    PrototypeMode.Exploration=>(2.25f,explorationZoomLimit,explorationZoom),
                    PrototypeMode.TurnCombat=>(4.5f,15f,7f),
                    PrototypeMode.Rts=>(7f,24f,11f),
                    PrototypeMode.Construction=>(6f,18f,10f),
                    _=>(6f,18f,13f)
                };
            }
            else
            {
                minimumSize=mode==PrototypeMode.Exploration?4.5f:6;
                maximumSize=mode==PrototypeMode.Exploration?11:18;
                size=mode==PrototypeMode.Exploration?(InputSession.Rules.WorldExploration?5.4f:6.2f):mode==PrototypeMode.TurnCombat?7:mode==PrototypeMode.Construction?10:mode==PrototypeMode.Rts?9:13;
            }
        }
        public Vector3 Focus => focus;
        public float Size => size;
        public float PanSpeed => panSpeed;
        public GameSession InputSession { get; set; }
        public bool ReserveWASDForHero { get; set; }
        public void SetZoom(float value)
        {
            if(float.IsNaN(value)||float.IsInfinity(value))return;
            if(CinematicControls&&Ux&&previousMode!=InputSession.Mode)ConfigureMode(InputSession.Mode);
            size=Mathf.Clamp(value,minimumSize,maximumSize);Refresh();
        }
        public void SetPanSpeed(float value) { if(!float.IsNaN(value)&&!float.IsInfinity(value))panSpeed=Mathf.Clamp(value,4,24); }

        private void Awake() { view = GetComponent<Camera>(); yaw = smoothedYaw = initialYaw; Refresh(); }
        public void Configure(Vector3 centre) { focus = centre; view = GetComponent<Camera>(); Refresh(); }
        public void FocusOn(Vector3 point) { focus = new Vector3(point.x, 0, point.z); Refresh(); }
        public void FrameDungeonFight(Vector3 hero,Vector3 enemy)
        {
            // Keep the first opponent and hero clear of the combat panel on the right.
            FocusOn(Vector3.Lerp(hero,enemy,.4f)+transform.right*1.8f);
        }
        public void SetRegion(Vector3 centre)
        { horizontalLimits = new Vector2(centre.x - 18, centre.x + 18); verticalLimits = new Vector2(centre.z - 18, centre.z + 18); if(Ux&&centre==Vector3.zero){horizontalLimits=new Vector2(-54,18);verticalLimits=new Vector2(-18,18);if(InputSession.Rules.WorldExploration){horizontalLimits=new Vector2(-56,22);verticalLimits=new Vector2(-23,22);}} FocusOn(centre); }

        private void Update()
        {
            if(InputSession!=null&&InputSession.Paused)return;
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            var pan = Vector2.zero;
            if (keyboard != null)
            {
                var direct=ReserveWASDForHero&&InputSession!=null&&InputSession.Mode==PrototypeMode.Exploration;
                pan.x = ((!direct&&keyboard.dKey.isPressed) || keyboard.rightArrowKey.isPressed ? 1 : 0) -
                        ((!direct&&keyboard.aKey.isPressed) || keyboard.leftArrowKey.isPressed ? 1 : 0);
                pan.y = ((!direct&&keyboard.wKey.isPressed) || keyboard.upArrowKey.isPressed ? 1 : 0) -
                        ((!direct&&keyboard.sKey.isPressed) || keyboard.downArrowKey.isPressed ? 1 : 0);
            }
            var blocked = UiInputGuard.BlocksWorldInput;
            if(CinematicControls)
            {
                var mode=InputSession.Mode;
                if(mode!=PrototypeMode.Exploration&&mode!=PrototypeMode.TurnCombat&&mode!=PrototypeMode.Rts&&mode!=PrototypeMode.Construction)return;
                blocked=UiInputGuard.IsTyping||(mouse!=null&&UiInputGuard.HasUiAt(mouse.position.ReadValue()));
                if(blocked||(ModalOpen?.Invoke()??false)||InputSession.WorldUiOpen)return;
                if(mouse!=null&&mouse.middleButton.isPressed)
                {
                    var delta=mouse.delta.ReadValue();
                    if(keyboard!=null&&(keyboard.leftShiftKey.isPressed||keyboard.rightShiftKey.isPressed))
                        ApplyOrbit(delta.x);
                    else if(delta.sqrMagnitude>0)
                    {
                        var basis=Quaternion.Euler(0,yaw,0);
                        var metresPerPixel=2*smoothedSize/Mathf.Max(1,Screen.height);
                        focus-=basis*new Vector3(delta.x,0,delta.y*1.4f)*metresPerPixel;
                        manualUntil=Time.unscaledTime+2;
                    }
                }
            }
            else if(mouse!=null&&mouse.middleButton.isPressed)pan-=mouse.delta.ReadValue()*.04f;
            var wheel = mouse == null ? 0 : mouse.scroll.ReadValue().y;
            ApplyInput(pan, wheel == 0 ? 0 : Mathf.Sign(wheel), Time.unscaledDeltaTime, blocked);
        }

        public void ApplyOrbit(float mouseDelta)
        {
            if(CinematicControls&&!float.IsNaN(mouseDelta)&&!float.IsInfinity(mouseDelta))
                yaw=Mathf.Repeat(yaw+mouseDelta*.24f,360f);
        }

        public void ApplyInput(Vector2 pan, float zoom, float deltaTime, bool blockedByUi)
        {
            if (blockedByUi||(ModalOpen?.Invoke()??false)||(InputSession!=null&&InputSession.Rules.WorldExploration&&InputSession.WorldUiOpen)) return;
            if(zoom!=0&&float.IsFinite(zoom))InputSession?.NotifyLearning("camera");
            var basis=Quaternion.Euler(0,CinematicControls?yaw:45,0);
            var right=basis*Vector3.right;
            var forward=basis*Vector3.forward;
            pan = Vector2.ClampMagnitude(pan, 1);
            if(pan.sqrMagnitude>.001f)manualUntil=Time.unscaledTime+2;
            focus += (right * pan.x + forward * pan.y) * (panSpeed * Mathf.Max(0, deltaTime));
            focus.x = Mathf.Clamp(focus.x, horizontalLimits.x, horizontalLimits.y);
            focus.z = Mathf.Clamp(focus.z, verticalLimits.x, verticalLimits.y);
            size = Mathf.Clamp(size - zoom*(CinematicControls?Mathf.Max(.3f,size*.14f):1), minimumSize, maximumSize);
            Refresh();
        }

        private void Refresh()
        {
            if (view == null) view = GetComponent<Camera>();
            if(Ux)return;
            ApplyPose(focus,size);
        }
        private void ApplyPose(Vector3 point,float zoom)
        {
            if(view==null)view=GetComponent<Camera>();
            view.orthographic = true;
            view.orthographicSize = zoom;
            transform.rotation = Quaternion.Euler(elevation,CinematicControls?smoothedYaw:initialYaw,0);
            if(CinematicControls&&InputSession.Mode==PrototypeMode.Exploration)
                point.y+=Mathf.Lerp(.12f,.95f,Mathf.InverseLerp(5.2f,2.25f,zoom));
            transform.position = point - transform.forward * 45;
        }
    }
}
