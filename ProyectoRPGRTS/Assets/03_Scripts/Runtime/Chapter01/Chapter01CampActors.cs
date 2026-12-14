using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace Aethernia
{
    // These views mirror the persistent roster and the production assignments in the settlement.
    public sealed class Chapter01CampActors : MonoBehaviour
    {
        private readonly Dictionary<string, ExplorationUnit> garrison = new();
        private DemoFlow flow;
        private GameObject workerPrefab;
        private CombatFeedbackPresenter feedback;
        private ExplorationUnit worker;
        private KingdomResidents residents;
        private BuildingRecord workstation;
        private PrototypeState observed;
        private float nextTick, nextWalk;
        private int workStop;

        public int GarrisonCount => garrison.Count;
        public bool HasWorker => residents!=null ? residents.VisibleCount>0 : worker != null && worker.gameObject.activeInHierarchy;

        internal void Configure(DemoFlow demo, GameObject villager)
        {
            flow = demo;
            workerPrefab = villager;
            feedback = FindAnyObjectByType<CombatFeedbackPresenter>();
        }

        private void Update()
        {
            if (flow == null) return;
            var session = flow.Session;
            var state = session.State;
            if (state != observed || !flow.IsPlaying)
            {
                ClearActors();
                observed = state;
            }
            var visible = flow.IsPlaying && session.SettlementTravel?.InTerritory != false &&
                session.Mode is PrototypeMode.Exploration or PrototypeMode.Construction;
            if (worker != null && worker.gameObject.activeSelf != visible) worker.gameObject.SetActive(visible);
            foreach (var recruit in garrison.Values)
                if (recruit.gameObject.activeSelf != visible) recruit.gameObject.SetActive(visible);
            if (!visible || session.Paused || Time.unscaledTime < nextTick) return;
            nextTick = Time.unscaledTime + .5f;
            ReconcileGarrison(state);
            if(KingdomOperations.Enabled(state))
            {
                if(residents==null){residents=gameObject.AddComponent<KingdomResidents>();residents.Configure(flow,workerPrefab);}
            }
            else ReconcileWorker(state, session.Settlement);
        }

        private void ReconcileGarrison(PrototypeState state)
        {
            var barracks = state.Buildings.Find(building => building.Id == "barracks");
            if (barracks == null) return;
            foreach (var id in garrison.Keys.Where(id => state.Army.All(r => r.Id != id || r.Health <= 0)).ToArray())
            {
                DestroyActor(garrison[id]);
                garrison.Remove(id);
            }

            var war = flow.Director.Rts;
            var index = 0;
            foreach (var recruit in state.Army.Where(r => r.Health > 0))
            {
                var slot = index++;
                if (garrison.ContainsKey(recruit.Id)) continue;
                var role = war.DemoRules.Find(recruit.Role);
                if (role == null || !TryCampPosition(barracks.Position + flow.Director.Construction.PlotOrigin, slot, out var position)) continue;
                var unit = CreateActor(role.Title + " de guarnición", position, role.Speed);
                if (SupportVisualFactory.Attach(unit, role, flow.Front.Catalog, feedback?.SharedEffectMaterial,
                    war.DemoRules.Civilizations, recruit.RaceId) == null) { DestroyActor(unit); continue; }
                garrison.Add(recruit.Id, unit);
            }
        }

        private void ReconcileWorker(PrototypeState state, SettlementRules rules)
        {
            var assignment = state.Buildings.Find(b =>
            {
                var blueprint = rules.Find(b.Id);
                return !ProductionAutomation.Paused(state,b) && blueprint != null && (blueprint.WoodPerCycle > 0 || blueprint.FoodPerCycle > 0);
            });
            if (assignment != workstation)
            {
                DestroyActor(worker);
                worker = null;
                workstation = assignment;
                workStop = 0;
            }
            if (assignment == null || workerPrefab == null) return;
            if (worker == null)
            {
                if (!TryCampPosition(assignment.Position + flow.Director.Construction.PlotOrigin, 0, out var point)) return;
                worker = CreateActor("Aldeano de producción", point, 1.5f);
                var model = Instantiate(workerPrefab, worker.transform, false).GetComponent<CharacterVisualModel>();
                model.BindActor(worker);
                nextWalk = Time.time + 2;
            }
            if (Time.time < nextWalk || worker.IsMoving) return;
            nextWalk = Time.time + 3;
            if (TryCampPosition(assignment.Position + flow.Director.Construction.PlotOrigin, ++workStop % 4, out var target)) worker.TryMoveTo(target);
        }

        private ExplorationUnit CreateActor(string name, Vector3 at, float speed)
        {
            var node = new GameObject(name);
            node.transform.SetParent(transform, false);
            node.transform.position = at;
            var unit = node.AddComponent<ExplorationUnit>();
            unit.Agent.speed = speed;
            unit.Agent.radius = .25f;
            unit.Agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
            return unit;
        }

        private static bool TryCampPosition(Vector3 anchor, int slot, out Vector3 position)
        {
            for (var attempt = 0; attempt < 8; attempt++)
            {
                var angle = (slot * 75 + attempt * 45) * Mathf.Deg2Rad;
                var candidate = anchor + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * 2.5f;
                if (!NavMesh.SamplePosition(candidate, out var hit, .4f, NavMesh.AllAreas)) continue;
                if (Physics.CheckSphere(hit.position + Vector3.up * .8f, .24f, ~0, QueryTriggerInteraction.Ignore)) continue;
                position = hit.position;
                return true;
            }
            position = default;
            return false;
        }

        private void ClearActors()
        {
            DestroyActor(worker);
            worker = null;
            workstation = null;
            foreach (var unit in garrison.Values) DestroyActor(unit);
            garrison.Clear();
        }

        private static void DestroyActor(ExplorationUnit actor)
        {
            if (actor == null) return;
            actor.gameObject.SetActive(false);
            Destroy(actor.gameObject);
        }
    }
}