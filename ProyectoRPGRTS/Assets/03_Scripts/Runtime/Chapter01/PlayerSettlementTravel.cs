using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace Aethernia
{
    public sealed class PlayerSettlementTravel : MonoBehaviour
    {
        public const string ScenePath = "Assets/01_Scenes/01_GAMEPLAY/Aethernia_Player_Settlement_01.unity";
        public const string Gate = "player-settlement-gate", ExitGate = "player-settlement-return";
        public const string Campaign = "player-settlement-enabled";
        public const string Charter = "ch01:land-charter", Discovered = "ch01:land-access", Arrived = "ch01:land-travel";
        public static readonly Vector3 Origin = new(-200, 0, 0);
        public static readonly Vector3 Entry = Origin + new Vector3(-21, 0, -8);
        [SerializeField] private DemoFlow flow;
        [SerializeField] private InteractionPoint villageGate;
        private WorldExploration conversations;
        private SettlementRules ownedSettlementRules;
        private void OnDestroy(){if(ownedSettlementRules!=null)Destroy(ownedSettlementRules);}
        private GameSession Session => flow.Session;
        private Scene Land => SceneManager.GetSceneByPath(ScenePath);
        public bool Pending { get; private set; }
        public bool InTerritory => Session.State.InPlayerSettlement;
        public Vector3 VillageGatePosition => villageGate.transform.position;

        public void Configure(DemoFlow demo, InteractionPoint gate) { flow = demo; villageGate = gate; }

        private void OnEnable()
        {
            if(Session.Settlement.Find("palisade")==null)
            {
                var local=Instantiate(Session.Settlement);ownedSettlementRules=local;
                local.Blueprints=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Append(local.Blueprints,new SettlementBlueprint("palisade","Empalizada",8,10)));
                Session.ConfigureSettlement(local);flow.Director.Construction.ConfigureSettlement(local,flow.Director.Construction.VisualBindings);
            }
            Session.SettlementTravel = this;
            conversations = flow.GetComponent<WorldExploration>();
            Session.AdditionalInteraction += Interact;
        }

        private void Start()
        {
            if(GetComponent<KingdomFoundation>()==null)gameObject.AddComponent<KingdomFoundation>().Configure(flow);
        }

        private void OnDisable()
        {
            Session.AdditionalInteraction -= Interact;
            if (Session.SettlementTravel == this) Session.SettlementTravel = null;
        }

        internal void PrepareState(PrototypeState state)
        {
            if (!state.Facts.Contains(Campaign)) state.Facts.Add(Campaign);
            KingdomOperations.Migrate(state,Session.Settlement);
            if(!state.Facts.Contains("ch01:done-camp")&&!state.Facts.Contains(Chapter01Log.Sequence122))state.Facts.Add(Chapter01Log.Sequence122);
            // Older Chapter I saves already granted a camp. Keep their rewards and migrate their local plots.
            if (!state.Facts.Contains("ch01:camp-brief") || state.Facts.Contains(Arrived)) return;
            foreach (var fact in new[] { Charter, Discovered, Arrived, "ch01:done-land" })
                if (!state.Facts.Contains(fact)) state.Facts.Add(fact);
        }

        internal bool? Availability(string id)
        {
            if (id == Gate) return !InTerritory && Session.HasFact(Charter);
            if (id == ExitGate) return InTerritory;
            return null;
        }

        private bool? Interact(string id, string title)
        {
            if (id != Gate && id != ExitGate) return null;
            if (Availability(id) != true || Pending) return false;
            var point = id == Gate ? villageGate : GameObject.Find("Camino a la aldea")?.GetComponent<InteractionPoint>();
            if (point == null) return false;
            var entering = id == Gate;
            return conversations.Show(point, title, entering ? "El sendero lleva a las tierras de tu campamento."
                : "Puedes volver a la aldea. Tus construcciones y tareas se conservarán. Fuera del territorio, los trabajadores producen por intervalos de tiempo de juego; no hay producción con la aplicación cerrada.",
                entering ? "Viajar al territorio" : "Regresar a la aldea", () => BeginTravel(entering), "");
        }

        public bool BeginTravel(bool entering)
        {
            if (!flow.IsPlaying || Pending || Session.Paused || flow.Director.IsBusy || Session.WorldUiOpen ||
                Session.Mode != PrototypeMode.Exploration || entering == InTerritory ||
                !Session.HasFact(entering ? Discovered : Arrived)) return false;
            StartCoroutine(Transfer(entering, null));
            return true;
        }

        internal bool QueueContinue(string path, PrototypeState state)
        {
            if (!state.InPlayerSettlement || Land.isLoaded) return false;
            if (!Pending) StartCoroutine(Transfer(true, path));
            return true;
        }

        private IEnumerator Transfer(bool entering, string loadPath)
        {
            Pending = true;
            var wasPaused = Session.Paused;
            Session.Paused = true;
            flow.Director.Hero.Stop();
            if (entering && !Land.isLoaded)
            {
#if UNITY_EDITOR
                var operation = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath,
                    new LoadSceneParameters(LoadSceneMode.Additive));
#else
                var operation = SceneManager.LoadSceneAsync(ScenePath, LoadSceneMode.Additive);
#endif
                if (operation != null) yield return operation;
            }
            Session.Paused = wasPaused;
            Pending = false;
            if (entering && !Land.isLoaded)
            {
                Session.Say("No se pudo abrir el territorio del jugador.");
                yield break;
            }
            if (loadPath != null)
            {
                flow.Continue(loadPath);
                yield break;
            }
            var destination = entering ? Entry : VillageGatePosition - Vector3.forward * 1.35f;
            var hero = flow.Director.Hero;
            if (!NavMesh.SamplePosition(destination, out var hit, 2f, NavMesh.AllAreas) || !hero.Warp(hit.position))
            {
                Session.Say("No hay un punto de llegada accesible.");
                yield break;
            }
            Session.State.InPlayerSettlement = entering;
            flow.Director.Construction.Restore();
            ApplyView();
            FindAnyObjectByType<PartyWorld>()?.Regroup(hit.position);
            if (entering) Session.Chapter01.TerritoryEntered();
            flow.Director.Save(flow.SlotPath);
            Session.Say(entering ? "Territorio propio. Pulsa B para construir." : "Has regresado a la aldea.");
        }

        internal void ApplyView()
        {
            SceneManager.SetActiveScene(InTerritory && Land.isLoaded ? Land : gameObject.scene);
            if (InTerritory) flow.CameraRig.SetRegion(Origin);
            else
            {
                var x = flow.Director.Hero.transform.position.x;
                flow.CameraRig.SetRegion(x > 65 ? new Vector3(80,0,0) : x > 30 ? new Vector3(50,0,0) : Vector3.zero);
            }
            flow.CameraRig.FocusOn(flow.Director.Hero.transform.position);
        }
    }
}