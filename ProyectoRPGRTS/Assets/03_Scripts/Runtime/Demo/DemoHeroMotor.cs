using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

namespace Aethernia
{
    // Control directo opt-in de la demo. Reutiliza agente, escala, clase y colisión; no controla unidades RTS.
    public sealed class DemoHeroMotor : MonoBehaviour
    {
        public DemoFlow Flow;
        public System.Func<bool> ModalOpen;
        public int UpdateTicks { get; private set; }
        public Vector2 LastReadInput { get; private set; }
        public bool LastBlocked { get; private set; }
        private readonly RaycastHit[] hits=new RaycastHit[24];
        private ExplorationUnit Hero=>Flow.Director.Hero;
        private void Start(){var input=Hero.GetComponent<PlayerCommands>();if(input==null)input=Object.FindAnyObjectByType<PlayerCommands>();if(input!=null)input.NearbyInteraction=!Flow.LegacyProbe;}
        public bool CanControl=>Flow.IsPlaying&&!Flow.LegacyProbe&&!Flow.Session.Paused&&Flow.Session.Mode==PrototypeMode.Exploration&&Flow.Session.State.Health>0&&Flow.Session.HeroCanAct;
        private void Update()
        {
            UpdateTicks++;
            Flow.CameraRig.ReserveWASDForHero=!Flow.LegacyProbe;
            var keys=Keyboard.current;var input=Vector2.zero;
            if(keys!=null)input=new Vector2((keys.dKey.isPressed?1:0)-(keys.aKey.isPressed?1:0),(keys.wKey.isPressed?1:0)-(keys.sKey.isPressed?1:0));
            var ui=Flow.ExistingHud.CompactView;
            LastReadInput=input;LastBlocked=UiInputGuard.IsTyping||ui.WindowOpen||ui.HelpOpen||Flow.Session.WorldUiOpen;ApplyInput(input,Time.deltaTime,LastBlocked,Flow.Session.Settlement?.Management08==true&&keys!=null&&(keys.leftShiftKey.isPressed||keys.rightShiftKey.isPressed)&&Mouse.current?.middleButton.isPressed!=true);
        }
        private void LateUpdate(){if(!Flow.UxEnabled&&CanControl&&Hero.IsMoving)Flow.CameraRig.FocusOn(Hero.transform.position);}
        public static Vector3 CameraRelative(Vector2 input,Transform camera)
        {
            input=Vector2.ClampMagnitude(input,1);var right=camera.right;right.y=0;var forward=camera.forward;forward.y=0;
            return right.normalized*input.x+forward.normalized*input.y;
        }
        public bool ApplyInput(Vector2 input,float seconds,bool blocked,bool sprint=false)
        {
            if(!CanControl||blocked||Flow.Session.WorldUiOpen||(ModalOpen?.Invoke()??false)||input.sqrMagnitude<.001f||seconds<=0||float.IsNaN(input.sqrMagnitude)||float.IsInfinity(input.sqrMagnitude)||float.IsNaN(seconds)||float.IsInfinity(seconds))
            {Hero.EndDirectControl();return false;}
            var direction=CameraRelative(input,Flow.CameraRig.transform);var speed=Flow.Session.HeroProfile.Speed*(sprint&&Flow.Session.Settlement?.Management08==true?1.45f:1);
            var displacement=direction*speed*Mathf.Min(seconds,.1f);
            return Hero.MoveDirect(ConstrainMovement(Hero.Agent.nextPosition,displacement),seconds);
        }
        // Sweep, advance to contact, then slide along the wall. The NavMesh still owns walkability.
        private Vector3 ConstrainMovement(Vector3 start,Vector3 requested)
        {
            const float skin=.025f;
            var agent=Hero.Agent;
            var radius=Mathf.Max(.05f,agent.radius-skin);
            var slope=NavMesh.GetSettingsByID(agent.agentTypeID).agentSlope;
            var groundNormal=Mathf.Cos(slope*Mathf.Deg2Rad);
            var moved=Vector3.zero;
            var remaining=requested;
            for(var pass=0;pass<3&&remaining.sqrMagnitude>.000001f;pass++)
            {
                var current=start+moved;
                var distance=remaining.magnitude;
                var direction=remaining/distance;
                var travel=distance;
                var normal=Vector3.zero;
                if(NavMesh.Raycast(current,current+remaining,out var edge,agent.areaMask))
                {
                    var planar=edge.position-current;planar.y=0;
                    travel=Mathf.Max(0,Mathf.Min(distance,planar.magnitude-skin));
                    normal=edge.normal;
                }
                var bottom=current+Vector3.up*(radius+.03f);
                var top=current+Vector3.up*Mathf.Max(radius+.03f,agent.height-radius);
                var count=Physics.CapsuleCastNonAlloc(bottom,top,radius,direction,hits,distance+skin,~0,QueryTriggerInteraction.Ignore);
                for(var i=0;i<count;i++)
                {
                    var hit=hits[i];
                    if(hit.transform.IsChildOf(Hero.transform)||hit.collider.bounds.max.y<=current.y+.08f)continue;
                    // Ground slopes are constrained by baked navigation, not mistaken for upright walls.
                    if(hit.normal.y>=groundNormal&&hit.point.y<=current.y+NavMesh.GetSettingsByID(agent.agentTypeID).agentClimb+.03f)continue;
                    var allowed=Mathf.Max(0,hit.distance-skin);
                    if(allowed>travel)continue;
                    travel=allowed;normal=hit.normal;
                }
                moved+=direction*travel;
                if(normal.sqrMagnitude<.0001f||travel>=distance)break;
                normal.y=0;
                if(normal.sqrMagnitude<.0001f)break;
                normal.Normalize();
                remaining=Vector3.ProjectOnPlane(direction*(distance-travel),normal);
                remaining.y=0;
            }
            return Vector3.ClampMagnitude(moved,requested.magnitude);
        }
        private void OnDisable(){if(Flow!=null&&Flow.Director!=null)Hero.EndDirectControl();}
    }
}
