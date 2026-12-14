using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

namespace Aethernia
{
    public sealed class Chapter01Flow : MonoBehaviour
    {
        public const string ScenePath = "Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity";
        public const string Slot = "chapter01-frontier-v1.json";
        [SerializeField] private DemoFlow flow;
        [SerializeField] private WorldExploration world;
        [SerializeField] private InteractionPoint resident, merchant, camp, commander, wagon, mill;
        [SerializeField] private Transform plaza;
        [SerializeField] private Transform wagonApproach;
        private CanvasGroup notice;
        private TMP_Text noticeTitle, noticeDetails;
        private string battleKey;
        private Vector3 returnFromDefense;
        private float noticeStarted = -100, nextCheck;
        private GameSession Session => flow.Session;
        private PrototypeState State => Session.State;
        public bool IsComplete => Chapter01Log.Current(State) == null;
        public bool OwnsEncounter => battleKey != null;
        public bool NoticeVisible => notice != null && notice.gameObject.activeSelf && notice.alpha > 0;
        public int Seed { get; set; }
        public bool MayRecruit => State.Facts.Contains("ch01:captain");
        public bool MayBuild(string id) => State.Facts.Contains("ch01:camp-brief") && (id != "barracks" || MayRecruit || State.Facts.Contains(Chapter01Log.Sequence122));
        public Vector3 TargetPosition
        {
            get
            {
                var next = Chapter01Log.Next(State);
                var travel = Session.SettlementTravel;
                if (next == null || travel == null) return Target(next?.Target);
                var campTask = Tutorial122Context.BuildingId(next.Key)!=null || next.Kind is ChapterObjectiveKind.Build or ChapterObjectiveKind.Recruit ||
                    next.Key is "ch01:camp-brief" or "ch01:resources" or "ch01:cycle";
                if (travel.InTerritory) return campTask ? PlayerSettlementTravel.Origin : PlayerSettlementTravel.Entry;
                return campTask ? travel.VillageGatePosition : Target(next.Target);
            }
        }
        public Vector3 CampPosition => camp.transform.position;
        public Vector3 DefensePosition => flow.Director.Rts.ArenaOffset + new Vector3(-.5f, 0, 12.8f);

        public void Configure(DemoFlow demo, WorldExploration conversations, InteractionPoint sourceResident,
            InteractionPoint sourceMerchant, InteractionPoint campNpc, InteractionPoint captain, InteractionPoint cache,
            InteractionPoint millSite, Transform square)
        {
            flow = demo; world = conversations; resident = sourceResident; merchant = sourceMerchant;
            camp = campNpc; commander = captain; wagon = cache; mill = millSite; plaza = square;
        }

        private void OnEnable()
        {
            if (flow == null) return;
            Session.Chapter01 = this;
            resident.Configure(Chapter01Log.Resident, "Mara · habitante");
            merchant.Configure(Chapter01Log.Merchant, "Elia · comerciante");
            flow.Started += Loaded;
            flow.Director.Encounter.Resolved += ResolvedCombat;
            flow.Director.Rts.Resolved += ResolvedDefense;
        }

        private void OnDisable()
        {
            if (flow == null) return;
            if (Session.Chapter01 == this) Session.Chapter01 = null;
            flow.Started -= Loaded;
            flow.Director.Encounter.Resolved -= ResolvedCombat;
            flow.Director.Rts.Resolved -= ResolvedDefense;
        }

        private void Start()
        {
            var actors = gameObject.AddComponent<Chapter01CampActors>();
            actors.Configure(flow, camp.GetComponentInChildren<CharacterVisualModel>().gameObject);
            var ui = flow.Front.CreateWidgets();
            var panel = DemoWidgets.Rect(flow.ExistingHud.transform, "Chapter progress notice", 0, 0, 370, 104);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(.5f, 1);
            panel.anchoredPosition = new Vector2(0, -112);
            ui.Surface(panel, new Color(.06f, .047f, .025f, .96f)).raycastTarget = false;
            noticeTitle = ui.Text(panel, "Notice title", "", 12, 9, 346, 32, 22, TypographyRole.Heading);
            noticeTitle.color = ui.Gold; noticeTitle.alignment = TextAlignmentOptions.Center;
            noticeDetails = ui.Text(panel, "Notice details", "", 12, 42, 346, 55, 17);
            noticeDetails.alignment = TextAlignmentOptions.Center;
            notice = panel.gameObject.AddComponent<CanvasGroup>();
            notice.blocksRaycasts = false; notice.interactable = false;
            panel.gameObject.SetActive(false);
        }

        private void Loaded()
        {
            battleKey = null;
            noticeStarted = -100;
        }

        private Vector3 Target(string id) => id switch
        {
            Chapter01Log.Resident => resident.transform.position,
            Chapter01Log.Merchant => merchant.transform.position,
            Chapter01Log.Camp => camp.transform.position,
            Chapter01Log.Commander => commander.transform.position,
            Chapter01Log.Wagon => wagonApproach != null ? wagonApproach.position : wagon.transform.position,
            Chapter01Log.Mill => mill.transform.position,
            Chapter01Log.Plaza => plaza.position,
            PlayerSettlementTravel.Gate => Session.SettlementTravel.VillageGatePosition,
            _ => Vector3.zero
        };

        public bool? Availability(string id)
        {
            if (id == "demo-patrol" && !IsComplete) return false;
            if (id == LostCargoQuest.CargoId) return false;
            if (id == Chapter01Log.Wagon || id == Chapter01Log.Mill)
                return Chapter01Log.Next(State)?.Target == id;
            return null;
        }

        private void Update()
        {
            if (!flow.IsPlaying || Session.Paused || !Session.HeroCanAct || Time.unscaledTime < nextCheck) return;
            nextCheck = Time.unscaledTime + .15f;
            var next = Chapter01Log.Next(State);
            if (next == null) return;
            if (next.Kind == ChapterObjectiveKind.Arrive && Session.Mode == PrototypeMode.Exploration && Session.SettlementTravel?.InTerritory != true &&
                Vector3.Distance(flow.Director.Hero.transform.position, Target(next.Target)) <= 2.8f)
                Record(next.Key);
            else if (Session.SettlementTravel?.InTerritory != false && (Session.Mode == PrototypeMode.Exploration || Session.Mode == PrototypeMode.Construction))
            {
                switch (next.Key)
                {
                    case "ch01:centre" when SettlementOperations.Has(State, "townhall"):
                    case "ch01:producer" when State.Buildings.Any(b => b.Id == "workshop" || b.Id == "farm"):
                    case "ch01:farm" when SettlementOperations.Has(State,"farm"):
                    case "ch01:workshop" when SettlementOperations.Has(State,"workshop"):
                    case "ch01:workshop-worker" when Chapter01Log.Organized(State,"workshop"):
                    case "ch01:housing" when State.Kingdom.Residents.Count>=3:
                    case "ch01:goldmine" when State.Buildings.Any(b=>b.Id=="goldmine"&&GoldMineOperations.Site(b.Position)>=0):
                    case "ch01:mine-worker" when Chapter01Log.Organized(State,"goldmine"):
                    case "ch01:cycle" when State.Facts.Contains(Chapter01Log.Sequence122)?Chapter01Log.Organized(State,"farm"):ProductionAutomation.Enabled(State)?ProductionAutomation.Organized(State):State.Demo.Produced > 0:
                    case "ch01:barracks" when SettlementOperations.Has(State, "barracks"):
                    case "ch01:recruits" when State.Army.Count(r => r.Health > 0) >= 2:
                        Record(next.Key);
                        break;
                }
            }
        }

        private void LateUpdate()
        {
            if (notice == null) return;
            var elapsed = Time.unscaledTime - noticeStarted;
            var visible = elapsed < 5 && flow.IsPlaying && !Session.Paused;
            notice.gameObject.SetActive(visible);
            if (!visible) return;
            notice.alpha = Mathf.SmoothStep(0, 1, Mathf.Min(elapsed / .3f, (5 - elapsed) / .7f));
        }

        public void TerritoryEntered()
        {
            Record(PlayerSettlementTravel.Arrived);
            Record("ch01:camp-brief");
        }

        public void NotifyKingdom(string title,string detail)
        {
            if(notice==null)return;noticeTitle.text=title;noticeDetails.text=detail;noticeStarted=Time.unscaledTime;
        }

        public void ResourcesOpened() => Record("ch01:resources");

        internal bool TrySafeCheckpoint(Vector3 origin, out Vector3 result)
        {
            var offset = flow.Director.Construction.PlotOrigin;
            bool Safe(Vector3 point) => Session.SettlementTravel?.InTerritory == false || State.Buildings.All(b =>
                Mathf.Abs(point.x - offset.x - b.Position.x) >= 1.9f || Mathf.Abs(point.z - offset.z - b.Position.z) >= 1.9f);
            result = origin;
            if (Safe(origin)) return true;
            var path = new NavMeshPath();
            for (var radius = 1; radius <= 7; radius++)
            for (var direction = 0; direction < 12; direction++)
            {
                var candidate = origin + Quaternion.Euler(0, direction * 30, 0) * Vector3.forward * radius;
                if (!NavMesh.SamplePosition(candidate, out var hit, .4f, NavMesh.AllAreas) ||
                    !Safe(hit.position) || !flow.Director.Hero.Agent.CalculatePath(hit.position, path) ||
                    path.status != NavMeshPathStatus.PathComplete) continue;
                result = hit.position;
                return true;
            }
            return false;
        }

        internal bool? Interact(string id)
        {
            var key = Chapter01Log.Next(State)?.Key;
            bool Talk(InteractionPoint point, string title, string text, string label = null, Action action = null,
                string alternative = null, Action second = null) =>
                world.Show(point, title, text, label, action, "", alternative, second);
            switch (id)
            {
                case Chapter01Log.Resident:
                    return Talk(resident, "Mara · habitante", "Asaltan las rutas comerciales. Apenas llegan víveres al cruce. Pasa por la plaza y busca a Tarek en el campamento.",
                        key == "ch01:resident" ? "Iré al campamento" : null, () => Record("ch01:resident"));
                case Chapter01Log.Merchant:
                    if (key == "ch01:merchant")
                        return Talk(merchant, "Elia · comerciante", "Mi carreta quedó en el camino al oeste de la plaza. Averigua quién la detuvo y recupera los sacos.", "Buscar la carreta", () => Record("ch01:merchant"));
                    if (key == "ch01:merchant-return")
                        return Talk(merchant, "Elia · comerciante", State.Facts.Contains(Chapter01Log.Supplies)
                            ? "Aceptaré el reparto. Si los carreteros vuelven, podrán comerciar aquí." : "La carga ha llegado entera. El campamento tendrá víveres para empezar.",
                            "Entregar provisiones", () => Record(key));
                    if(flow.Front.Refinement11&&flow.GetComponent<EquipmentMerchant>()!=null)return flow.GetComponent<EquipmentMerchant>().OpenAt(merchant);
                    return IsComplete ? null : Talk(merchant, "Elia · comerciante", "Mantengo abierto el mercado. Sigue el objetivo del Registro.", "Comprar madera · 5 oro", () => Session.CompleteInteraction("market", "Mercado"));
                case Chapter01Log.Camp:
                    if(IsComplete&&KingdomOperations.Enabled(State))return flow.GetComponent<KingdomFoundation>().TalkCamp(camp);
                    if(key=="ch01:captain"&&State.Facts.Contains(Chapter01Log.Sequence122))return Talk(camp,"Tarek · comandante","Tu base ya cuenta con producción y Cuartel. Selecciona el Cuartel y encarga al menos dos soldados. Mientras entrenan, puedes explorar; después busca a Darien en el paso.","Preparar el ejército",()=>Record(key));
                    if (key == "ch01:camp-intro")
                        return Talk(camp, "Tarek · responsable del campamento", "La plaza es nuestro punto de reunión. Elia perdió una carreta: si recuperamos su carga tendremos con qué construir.",
                            "Hablaré con Elia", () => Record(key));
                    if (key == PlayerSettlementTravel.Charter)
                        return Talk(camp, "Tarek · responsable del campamento",
                            "El cruce es de sus vecinos. Te entrego el derecho a fundar tu campamento en la frontera, con 12 de oro, 14 de madera y 6 de alimento. Sigue el sendero señalizado.",
                            "Recibir carta y suministros", () => Record(key));
                    if (key == "ch01:camp-brief")
                        return Talk(camp, "Tarek · responsable del campamento", "Abre Construir y levanta el Centro. Después organiza Granja, Taller y Mina junto al yacimiento; selecciona cada productor y asigna trabajadores. Una Vivienda permite ampliar la población. Termina con el Cuartel y vuelve a hablar conmigo para preparar el ejército.",
                            "Autorizar las obras", () => Record(key));
                    if (key == "ch01:mill-request")
                        return Talk(camp, "Tarek · responsable del campamento", "El molino junto a los cultivos dejó de enviar harina. Sigue el sendero oriental y comprueba qué ocurrió.", "Ir al molino", () => Record(key));
                    if (key == "ch01:mill-report")
                        return Talk(camp, "Tarek · responsable del campamento", "Avisaré a los molineros. El paso vuelve a tener harina y podremos enviar exploradores más allá de la frontera.", "Entregar informe", () => Record(key));
                    return Talk(camp, "Tarek · responsable del campamento", Chapter01Log.Next(State)?.Text ?? "El molino ya abastece al asentamiento.");
                case Chapter01Log.Commander:
                    if (key == "ch01:captain"&&!State.Facts.Contains(Chapter01Log.Sequence122))
                        return Talk(commander, "Darien · comandante", "Levanta un cuartel y recluta dos soldados. Entonces desplegaremos el ejército en el paso.", "Organizar la defensa", () => Record(key));
                    if (key == "ch01:formation" || key == "ch01:wave")
                        return Talk(commander, "Darien · comandante", $"PV {State.Health}/{flow.Session.HeroProfile.Health}. Si estás herido, usa raciones o descansa en tu territorio antes de desplegar. Reúne al menos dos aliados en el puesto y protege el hito.",
                            "Desplegar", BeginDefense);
                    return Talk(commander, "Darien · comandante", Chapter01Log.Next(State)?.Text ?? "La defensa del paso está asegurada.");
                case Chapter01Log.Wagon:
                    if (key == "ch01:wagon-clue")
                        return Talk(wagon, "Carreta abandonada", "Las ruedas se atascaron. Un saqueador vigila los sacos; dice que los carreteros también tienen hambre.",
                            "Examinar huellas", () => Record(key));
                    if (key == "ch01:wagon-threat")
                        return Talk(wagon, "Carretero armado", "Te llevarás el cargamento si nos dejas dos raciones. Si no, tendrás que quitármelo.",
                            "Combatir", () => BeginFight(key, 13, 2), "Acordar · 2 alimento", () =>
                            {
                                if (State.Food < 2) { Session.Say("Necesitas 2 unidades de alimento para negociar."); return; }
                                State.Food -= 2;
                                State.Facts.Add(Chapter01Log.Supplies);
                                Record(key);
                            });
                    if (key == "ch01:wagon-goods")
                        return Talk(wagon, "Provisiones", "Oro de la ruta, madera y sacos de alimento. Lleva la carga a Elia.", "Recoger carga", () => Record(key));
                    return false;
                case Chapter01Log.Mill:
                    if (key == "ch01:mill-clue")
                        return Talk(mill, "Molino del paso", "La harina sigue dentro. Hay huellas recientes alrededor del eje y el acceso está ocupado.", "Investigar el eje", () => Record(key));
                    if (key == "ch01:mill-threat")
                        return Talk(mill, "Molino del paso", "Un merodeador bloquea el acceso. Derrotarlo permitirá recuperar la producción.", "Despejar el molino", () => BeginFight(key, 15, 2));
                    return false;
                default: return null;
            }
        }

        private void BeginFight(string key, int health, int damage)
        {
            var here = flow.Director.Hero.transform.position;
            var direction = key == "ch01:mill-threat" ? Vector3.back : Vector3.left;
            if (!flow.Director.Save(flow.SlotPath)) return;
            battleKey = key;
            if (!flow.Director.Encounter.BeginAt(here + direction * 3.4f, Seed, health, damage))
            {
                battleKey = null;
                Session.Say("Busca terreno libre para iniciar el encuentro.");
            }
        }

        private void ResolvedCombat(bool won)
        {
            if (battleKey == null) return;
            var key = battleKey;
            battleKey = null;
            if (!won) { flow.ShowDefeat(); return; }
            flow.Director.Execute("explore");
            State.Facts.Add(key + ":combat");
            var level = State.HeroLevel;
            var experience = Session.AwardForFact(key + ":combat");
            Record(key);
            if (experience > 0) ShowNotice(experience, level, "Encuentro resuelto");
        }

        private void BeginDefense()
        {
            if (State.Army.Count(r => r.Health > 0) < 2) { Session.Say("Recluta dos soldados vivos para volver a desplegar."); return; }
            returnFromDefense = flow.Director.Hero.transform.position;
            if (!flow.Director.Save(flow.SlotPath)) return;
            if (!flow.Director.Rts.BeginChapterDefense(flow.Director.Hero, DefensePosition)) return;
            flow.CameraRig.SetRegion(Vector3.zero);
            flow.CameraRig.FocusOn(DefensePosition);
            flow.CameraRig.SetZoom(11);
        }

        public void DefenseFormationReady() => Record("ch01:formation", false);

        private void ResolvedDefense(bool won)
        {
            if (flow.Director.Rts.ContextId != Chapter01Log.Defense) return;
            if (!won && Session.State.Health <= 0) { flow.ShowDefeat(); return; }
            flow.Director.Execute("explore");
            flow.Director.Hero.Warp(returnFromDefense);
            flow.CameraRig.FocusOn(returnFromDefense);
            if (won)
            {
                State.Facts.Remove(Chapter01Log.DefenseFailed);
                Record("ch01:wave");
            }
            else
            {
                if (!State.Facts.Contains(Chapter01Log.DefenseFailed)) State.Facts.Add(Chapter01Log.DefenseFailed);
                State.Facts.Remove("ch01:formation");
                Checkpoint("El puesto cayó. Puedes reponer la tropa o cargar el guardado previo al despliegue.");
            }
        }

        private bool Record(string key, bool checkpoint = true)
        {
            var mission = Chapter01Log.Current(State);
            if (Chapter01Log.Next(State)?.Key != key) return false;
            State.Facts.Add(key);
            if (key == PlayerSettlementTravel.Charter) GrantResources(12, 14, 6);
            if (key == "ch01:camp-brief")
            {
                State.Demo.Chapter = DemoChapter.Settlement;
                if (!State.Facts.Contains("demo-camp-secured")) State.Facts.Add("demo-camp-secured");
            }
            if (mission.Objectives.All(o => State.Facts.Contains(o.Key)))
            {
                State.Facts.Add(mission.Completion);
                var before = State.HeroLevel;
                var xp = Session.AwardForFact(mission.Completion);
                ApplyWorldReward(mission.Id);
                var message = IsComplete ? "Capítulo I completado. Habla con Tarek en la aldea." : "Misión completada · " + mission.Title;
                ShowNotice(xp, before, message);
                if (checkpoint) Checkpoint(message);
            }
            else if (checkpoint) Checkpoint(Chapter01Log.Next(State)?.Text ?? "");
            if(key==PlayerSettlementTravel.Charter)NotifyKingdom("NUEVO TERRITORIO DESBLOQUEADO","Has obtenido el derecho de fundar tu propio asentamiento. Sigue el sendero de la frontera.");
            return true;
        }

        private void ApplyWorldReward(string id)
        {
            if (id == "provisions")
            {
                var negotiated = State.Facts.Contains(Chapter01Log.Supplies);
                State.ReputationA += negotiated ? 8 : 3;
                GrantResources(negotiated ? 10 : 16, 10, 8);
            }
            if (id == "camp")
            {
                State.Demo.Chapter = DemoChapter.FreeExploration;
                GrantResources(6, 4, 3);
            }
            if (id == "defense") GrantResources(8, 0, 4);
            if (id == "mill") GrantResources(0, 0, 12);
        }

        private void GrantResources(int gold, int wood, int food)
        {
            State.Gold = Math.Min(1000000, State.Gold + gold);
            State.Wood = Math.Min(1000000, State.Wood + wood);
            State.Food = Math.Min(1000000, State.Food + food);
        }

        private void ShowNotice(int xp, int oldLevel, string message)
        {
            var levels = State.HeroLevel - oldLevel;
            // Kingdom milestone already presents this level event; retain its existing banner and sound.
            if(levels>0&&flow.GetComponent<KingdomManagementWorld>()!=null)
            {noticeStarted=-100;if(notice!=null)notice.gameObject.SetActive(false);return;}
            noticeStarted = Time.unscaledTime;
            noticeTitle.text = levels > 0 ? "¡NIVEL ALCANZADO!" : IsComplete ? "CAPÍTULO COMPLETADO" : "PROGRESO DE MISIÓN";
            noticeDetails.text = levels > 0 ? $"NIVEL {State.HeroLevel} · +{levels} {(levels == 1 ? "PUNTO" : "PUNTOS")} DE HABILIDAD\n+{xp} XP · Personaje → Habilidades" : xp > 0 ? $"+{xp} XP · {message}" : message;
            flow.Front.Audio?.Play(FeedbackSound.Quest, Vector3.zero, true);
        }

        private void Checkpoint(string message)
        {
            if (flow.Director.Save(flow.SlotPath)) Session.Say(message);
            else Session.Say(message + " El guardado automático no se pudo escribir. Usa F5 en una zona segura.");
        }
    }
}