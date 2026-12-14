using System.Collections.Generic;
using UnityEngine;

namespace Aethernia
{
    public sealed class WorldConstruction : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private ExplorationUnit hero;
        [SerializeField] private GameObject prefab;
        [SerializeField] private SettlementRules settlement;
        [SerializeField] private BuildingPrefabBinding[] blueprints = System.Array.Empty<BuildingPrefabBinding>();
        private readonly List<GameObject> placed = new();
        private readonly Collider[] overlaps = new Collider[48];
        private static readonly Vector3[] GroundSamples = {
            new(-1.45f, 0, -1.45f), new(-1.45f, 0, 1.45f), new(1.45f, 0, -1.45f), new(1.45f, 0, 1.45f)
        };
        private ConstructionPreview preview;

        public event System.Action<int> BuildingSelected;
        public bool TrySelectBuilt(Camera camera,Vector2 cursor,bool nearbyOnly=false)
        {
            if(IsPlacing||camera==null||nearbyOnly&&settlement?.Management08!=true)return false;
            var ray=camera.ScreenPointToRay(cursor);var found=Physics.Raycast(ray,out var hit,150,~0,QueryTriggerInteraction.Ignore);
            var index=-1;var nearest=found?hit.distance+.01f:150;
            for(var i=0;i<placed.Count;i++)
            {
                if(placed[i]==null)continue;
                if(found&&hit.transform.IsChildOf(placed[i].transform)){index=i;nearest=hit.distance;break;}
            }
            for(var i=0;i<placed.Count;i++)
            {
                if(placed[i]==null)continue;
                foreach(var renderer in placed[i].GetComponentsInChildren<Renderer>())
                    if(renderer.enabled&&!renderer.forceRenderingOff&&renderer.bounds.IntersectRay(ray,out var distance)&&distance<nearest)
                    {index=i;nearest=distance;}
            }
            if(index<0||nearbyOnly&&DistanceTo(placed[index])>1.5f)return false;
            BuildingSelected?.Invoke(index);return true;
        }
        private float DistanceTo(GameObject building)
        {
            var point=hero.transform.position+Vector3.up*.5f;var best=float.MaxValue;
            foreach(var c in building.GetComponentsInChildren<Collider>())
                if(c.enabled&&!c.isTrigger)best=Mathf.Min(best,Vector3.Distance(point,c.ClosestPoint(point)));
            if(best<float.MaxValue)return best;
            var obstacle=building.GetComponentInChildren<UnityEngine.AI.NavMeshObstacle>();
            if(obstacle!=null){var bounds=new Bounds(obstacle.transform.TransformPoint(obstacle.center),Vector3.Scale(obstacle.size,obstacle.transform.lossyScale));return Vector3.Distance(point,bounds.ClosestPoint(point));}
            return float.MaxValue;
        }
        public bool TrySelectNearest()
        {if(settlement?.Management08!=true||session.Mode!=PrototypeMode.Exploration||session.WorldUiOpen)return false;var best=-1;var distance=1.5f;for(var i=0;i<placed.Count;i++){if(placed[i]==null)continue;var d=DistanceTo(placed[i]);if(d<distance){distance=d;best=i;}}if(best<0)return false;BuildingSelected?.Invoke(best);return true;}
        public BuildingPrefabBinding[] VisualBindings=>blueprints;
        public bool TryGetPlacedBounds(int index,out Bounds bounds)
        {
            bounds=default;if(index<0||index>=placed.Count||placed[index]==null)return false;
            bool found=false;
            foreach(var collider in placed[index].GetComponentsInChildren<Collider>())
                if(collider.enabled&&!collider.isTrigger){if(!found){bounds=collider.bounds;found=true;}else bounds.Encapsulate(collider.bounds);}
            return found;
        }
        public SettlementRules Settlement => settlement;
        public Vector3 PlotOrigin => session.SettlementTravel != null ? PlayerSettlementTravel.Origin : Vector3.zero;
        public string SelectedBlueprint { get; private set; } = "workshop";
        public bool IsPlacing => preview != null;
        public string PlacementStatus { get; private set; } = "";
        public string PlacementTitle => settlement?.Find(SelectedBlueprint)?.Title ?? "Taller";

        public void ConfigureSettlement(SettlementRules rules, BuildingPrefabBinding[] visuals)
        { settlement = rules; blueprints = visuals; }

        public void Configure(GameSession game, ExplorationUnit actor, GameObject workshop)
        { session = game; hero = actor; prefab = workshop; }

        public bool SelectBlueprint(string id)
        {
            if (settlement == null || settlement.Find(id) == null) return false;
            if (session.Chapter01?.MayBuild(id) == false)
            {
                session.Say("El objetivo del capítulo aún no autoriza ese edificio.");
                return false;
            }
            var model = Template(id, session.State.CultureId);
            if (model == null)
            {
                session.Say("Falta el prefab del edificio " + settlement.Find(id).Title + ".");
                return false;
            }
            CancelPlacement();
            SelectedBlueprint = id;
            preview = new ConstructionPreview(model);
            return true;
        }

        internal void BeginMode()
        {
            CancelPlacement();
            if ((session.State.Demo == null || settlement == null) && prefab != null)
                preview = new ConstructionPreview(prefab);
        }

        public bool CancelPlacement()
        {
            if (preview == null) return false;
            preview.Dispose();
            preview = null;
            PlacementStatus = "";
            return true;
        }

        private void OnDisable() => CancelPlacement();

        private GameObject Template(string id, string culture = "")
        {
            if (session.State.Demo != null)
            {
                foreach (var binding in blueprints)
                    if (binding.Id == id && !string.IsNullOrEmpty(culture) && binding.CultureId == culture && binding.Prefab != null)
                        return binding.Prefab;
                foreach (var binding in blueprints)
                    if (binding.Id == id && string.IsNullOrEmpty(binding.CultureId) && binding.Prefab != null)
                        return binding.Prefab;
            }
            if(id=="palisade")return KingdomVisualLibrary.Shared?.Palisade;
            if(id=="smithy")return KingdomVisualLibrary.Shared?.Smithy??KingdomVisualLibrary.Shared?.Find("smithy");
            return id == "workshop" ? prefab : null;
        }

        public void UpdatePlacementPointer(Camera camera, Vector2 point, bool blockedByUi)
        {
            if (!IsPlacing) return;
            if (session.Mode != PrototypeMode.Construction)
            {
                CancelPlacement();
                return;
            }
            if (blockedByUi || session.Paused || session.WorldUiOpen || !session.HeroCanAct)
            {
                preview.Hide();
                return;
            }
            var error = Probe(camera, point, out var hit);
            PlacementStatus = error ?? "Ubicación válida";
            if (hit.collider == null) preview.Hide();
            else preview.Show(hit.point, error == null);
        }

        public bool ConfirmPlacement(Camera camera, Vector2 point)
        {
            if (!IsPlacing || session.Mode != PrototypeMode.Construction) return false;
            var error = Probe(camera, point, out var hit);
            PlacementStatus = error ?? "Ubicación válida";
            if (error != null)
            {
                session.Say(error);
                return false;
            }
            return Place(hit.point);
        }

        private string Probe(Camera camera, Vector2 point, out RaycastHit hit)
        {
            if (!PlayerCommands.TryGroundHit(camera, point, out hit)) return "Apunta a suelo libre del campamento.";
            if (!SettlementOperations.InBuildArea(hit.point - PlotOrigin)) return "Fuera de la zona de construcción del campamento.";
            if (hit.normal.y < .94f) return "La pendiente es demasiado pronunciada.";
            foreach (var offset in GroundSamples)
            {
                var corner = hit.point + offset;
                if (!Physics.Raycast(corner + Vector3.up * .22f, Vector3.down, out var ground, .44f, ~0,
                        QueryTriggerInteraction.Ignore) || ground.collider != hit.collider ||
                    ground.normal.y < .94f || Mathf.Abs(ground.point.y - hit.point.y) > .12f)
                    return "La base necesita suelo continuo y nivelado.";
            }
            return PlacementError(hit.point);
        }

        private string PlacementError(Vector3 point)
        {
            if (session.SettlementTravel?.InTerritory == false) return "Construye en tu territorio.";
            if(KingdomOperations.Enabled(session.State))
            {
                var local=point-PlotOrigin;
                if(SelectedBlueprint=="goldmine"){var mineError=GoldMineOperations.PlacementError(session.State,local);if(mineError!=null)return mineError;}
                if(local.x< -6&&Mathf.Abs(local.z+8)<3.1f||local.x< -14.5f&&Mathf.Abs(local.z+5)<2.6f)
                    return "Acceso al territorio o puesto de misión: conserva libre el camino.";
            }
            if (session.State.Demo != null && settlement != null)
            {
                if (session.Chapter01?.MayBuild(SelectedBlueprint) == false) return "La misión aún no permite este edificio.";
                var ruleError = SettlementOperations.BuildError(session.State, settlement, SelectedBlueprint);
                if (ruleError != null) return ruleError;
            }
            else if (session.State.Gold < 10 || session.State.Wood < 5) return "Se necesitan 10 de oro y 5 de madera.";
            if (!CanPlace(point)) return "Zona ocupada. Busca otro lugar y aléjate de la base.";
            return null;
        }

        public bool CanPlace(Vector3 point, bool ignorePlaced = false)
        {
            return CheckFootprint(point, PlotOrigin, ignorePlaced);
        }

        private bool CheckFootprint(Vector3 point, Vector3 origin, bool ignorePlaced)
        {
            if (!SettlementOperations.InBuildArea(point - origin)) return false;
            if(!ignorePlaced&&KingdomOperations.Enabled(session.State))
            {
                var local=point-origin;
                if(local.x< -6&&Mathf.Abs(local.z+8)<3.1f||local.x< -14.5f&&Mathf.Abs(local.z+5)<2.6f)return false;
            }
            if (!ignorePlaced && (Vector3.Distance(point, hero.transform.position) < 2 ||
                session.State.Buildings.Exists(building => Overlap(point - origin, building.Position)))) return false;
            var count = Physics.OverlapBoxNonAlloc(point + Vector3.up * 1.1f, new Vector3(1.55f, 1.05f, 1.55f),
                overlaps, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
            if (count == overlaps.Length) return false;
            for (var i = 0; i < count; i++)
            {
                var hit = overlaps[i];
                if (ignorePlaced && hit.GetComponentInParent<ExplorationUnit>() != null) continue;
                if (ignorePlaced && placed.Exists(item => item != null && hit.transform.IsChildOf(item.transform))) continue;
                return false;
            }
            return true;
        }

        public bool Place(Vector3 point)
        {
            var error = PlacementError(point);
            if (error != null)
            {
                session.Say(error);
                return false;
            }
            var integrated = session.State.Demo != null && settlement != null;
            var model = integrated ? Template(SelectedBlueprint, session.State.CultureId) : prefab;
            if (model == null)
            {
                session.Say("Falta el prefab del edificio.");
                return false;
            }
            var built = integrated
                ? SettlementOperations.Build(session.State, settlement, SelectedBlueprint, point - PlotOrigin)
                : WorldOperations.BuildWorkshop(session.State, point);
            if (!built) return false;
            placed.Add(Spawn(model, point, session.State.Buildings[session.State.Buildings.Count-1]));
            CancelPlacement();
            var audio = AudioDirector.Instance;
            audio?.Play(audio.Library?.Build, point);
            var blueprint = integrated ? settlement.Find(SelectedBlueprint) : null;
            var production = blueprint != null && (blueprint.FoodPerCycle > 0 || blueprint.WoodPerCycle > 0);
            session.Say(blueprint == null ? "Taller construido. Cada ciclo consume 1 alimento y produce 1 madera." :
                blueprint.Title + " construido." + (production ? (ProductionAutomation.Enabled(session.State)?" Asigna trabajadores: producirá automáticamente con insumos y espacio.":" Usa Activar para iniciar la producción.") : ""));
            return true;
        }

        private static bool Overlap(Vector3 a, Vector3 b) =>
            Mathf.Abs(a.x - b.x) < 3.1f && Mathf.Abs(a.z - b.z) < 3.1f;

        public bool CanRestore(List<BuildingRecord> buildings, Vector3 origin = default)
        {
            for (var i = 0; i < buildings.Count; i++)
            {
                if (!CheckFootprint(buildings[i].Position + origin, origin, true)) return false;
                for (var j = 0; j < i; j++)
                    if (Overlap(buildings[i].Position, buildings[j].Position)) return false;
            }
            return true;
        }

        public void Restore()
        {
            CancelPlacement();
            foreach (var item in placed)
                if (item != null) { item.SetActive(false); Destroy(item); }
            placed.Clear();
            if (session.SettlementTravel?.InTerritory == false) return;
            foreach (var record in session.State.Buildings)
                placed.Add(Spawn(Template(record.Id, record.CultureId) ?? prefab, record.Position + PlotOrigin, record));
        }

        private GameObject Spawn(GameObject model, Vector3 position, BuildingRecord record)
        {
            var instance = Instantiate(model, position, Quaternion.identity);
            if(KingdomOperations.Enabled(session.State))
            {
                if(record.Id=="palisade")
                {
                    var block=instance.AddComponent<BoxCollider>();block.center=new Vector3(0,1.1f,0);block.size=new Vector3(2.9f,2.2f,.45f);
                }
                instance.AddComponent<BuildingLevelMarker>().Configure(record,session,hero.transform);
                // Existing building colliders do not carve the static terrain NavMesh.
                if(instance.GetComponentInChildren<UnityEngine.AI.NavMeshObstacle>()==null)
                {
                    var obstacle=instance.AddComponent<UnityEngine.AI.NavMeshObstacle>();
                    obstacle.shape=UnityEngine.AI.NavMeshObstacleShape.Box;
                    obstacle.center=new Vector3(0,1.1f,0);obstacle.size=new Vector3(3.1f,2.2f,3.1f);
                    obstacle.carving=true;obstacle.carveOnlyStationary=true;
                }
            }
            if (session.State.Demo == null) return instance;
            var roofs = instance.GetComponentsInChildren<Renderer>();
            if (roofs.Length > 0) instance.AddComponent<RoofCutaway>().Configure(Camera.main, hero.transform, roofs);
            instance.GetComponent<BuildingLevelMarker>()?.RefreshCutaway();
            return instance;
        }
    }
}
