using UnityEngine;
using UnityEngine.AI;

namespace Aethernia
{
    // Actividad local provisional, sin simulación social ni estado de campaña adicional.
    public sealed class VillageNpcActivity : MonoBehaviour
    {
        public DemoFlow Flow;
        public ExplorationUnit Actor;
        public Vector3[] Route = System.Array.Empty<Vector3>();
        public Vector3[] FreeRoute = System.Array.Empty<Vector3>();
        public bool UseVillageSchedule;
        public string Activity { get; private set; } = "Descansa";
        private int next;
        private bool checkedNavigation;
        private float wait;
        private Quaternion restingRotation;
        private bool talking;
        private void Start()
        {
            restingRotation = transform.rotation;
            Actor.Agent.avoidancePriority = 75;
            Actor.Agent.speed = 1.4f;
            Actor.GetComponentInChildren<CharacterVisualModel>()?.BindActor(Actor);
        }
        private void Update()
        {
            if (!Flow.IsPlaying || Flow.Session.Paused || Flow.Session.Mode != PrototypeMode.Exploration)
            {
                Actor.Stop();
                if(UseVillageSchedule)
                {
                    var danger=Flow.Session.Mode==PrototypeMode.TurnCombat&&
                        Vector3.Distance(transform.position,Flow.Director.Hero.transform.position)<9;
                    Activity=danger?"En alerta":"Descansa";
                }
                return;
            }
            if(UseVillageSchedule&&!checkedNavigation)
            {
                checkedNavigation=true;
                var agent=Actor.Agent;
                var filter=new NavMeshQueryFilter{agentTypeID=agent.agentTypeID,areaMask=agent.areaMask};
                if(!agent.enabled&&NavMesh.SamplePosition(transform.position,out var floor,.6f,filter))
                {transform.position=floor.position;agent.enabled=true;}
            }
            var near = Vector3.Distance(transform.position, Flow.Director.Hero.transform.position) < 3;
            if (near || Flow.Session.WorldUiOpen)
            {
                Actor.Stop(); talking = true;Activity="Atiende";
                var direction = Flow.Director.Hero.transform.position - transform.position; direction.y = 0;
                if (direction.sqrMagnitude > .01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 5 * Time.deltaTime);
                return;
            }
            if (talking) { transform.rotation = restingRotation; talking = false; wait = Time.time + 1; }
            var route = FreeRoute.Length > 0 && Flow.Session.Rules.LivingWorld && Flow.Session.HasFact(FrontierChapter.Finished) ? FreeRoute : Route;
            if (Actor.IsMoving){Activity="Camina";return;}
            Activity=TryGetComponent<WorldInteractable>(out var item)&&item.Kind==WorldInteractionKind.Merchant?"Trabaja":"Vigila";
            if (route.Length == 0 || Time.time < wait) return;
            var moved=Actor.TryMoveTo(route[next++ % route.Length]);wait=Time.time+(UseVillageSchedule&&moved?5:3);
            if(moved)Activity="Camina";
        }
    }
}
