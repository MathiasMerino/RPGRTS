using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aethernia
{
    public sealed class PrototypeDirector : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private ExplorationUnit hero;
        [SerializeField] private IsometricCameraRig cameraRig;
        [SerializeField] private WorldConstruction construction;
        [SerializeField] private TurnEncounter encounter;
        [SerializeField] private RtsBattleController rts;
        public GameSession Session => session;
        public TurnEncounter Encounter => encounter;
        public WorldConstruction Construction => construction;
        public RtsBattleController Rts => rts;
        public ExplorationUnit Hero => hero;
        public string SavePath => Path.Combine(Application.persistentDataPath, "AetherniaPrototype", "save-v1.json");
        public string SavePathOverride { get; set; }
        public string ActiveSavePath => string.IsNullOrEmpty(SavePathOverride)?SavePath:SavePathOverride;
        public void Configure(GameSession game, ExplorationUnit actor, IsometricCameraRig camera, WorldConstruction builder, TurnEncounter turns, RtsBattleController war)
        { session = game; hero = actor; cameraRig = camera; construction = builder; encounter = turns; rts = war; }
        private void OnEnable()
        {
            if (session == null) return;
            session.WorldCommand = Route; session.TravelRequested = Travel;
            session.Construction = construction;
            session.ExitConstruction = () => Execute("explore");
            session.Changed += RefreshHero;
        }
        private void OnDisable()
        {
            if (session == null) return;
            session.WorldCommand = null; session.TravelRequested = null;
            session.Construction = null;
            session.ExitConstruction = null; session.Changed -= RefreshHero;
        }
        private void Update()
        {
            if (Keyboard.current == null || session.Paused || session.Mode==PrototypeMode.MainMenu || session.Mode==PrototypeMode.CharacterCreation || session.Mode==PrototypeMode.Intro) return;
            if (Keyboard.current.f5Key.wasPressedThisFrame) Save(ActiveSavePath);
            if (Keyboard.current.f9Key.wasPressedThisFrame) Load(ActiveSavePath);
        }
        private void RefreshHero()
        { if (hero != null && session.Rules != null) hero.Agent.speed = session.HeroProfile.Speed; }
        public bool IsBusy => rts.Active || encounter.GroupActive || (encounter.Battle != null && !encounter.Battle.Finished);
        private void ClearEncounters(bool preserveAcceptedStrike = false) { encounter.Clear(preserveAcceptedStrike); rts.Clear(); }
        public bool Execute(string id)
        {
            if(!session.HeroCanAct&&id!="load")return false;
            if(id=="technique")return session.Mode==PrototypeMode.TurnCombat?encounter.Technique():session.Mode==PrototypeMode.Rts&&rts.HeroAction("technique");
            if (id == "attack" && session.Mode == PrototypeMode.TurnCombat) { encounter.Attack(); return true; }
            if (id == "guard" && session.Mode == PrototypeMode.TurnCombat) { encounter.Guard(); return true; }
            if (id == "recover" && session.Mode == PrototypeMode.TurnCombat) { encounter.Recover(); return true; }
            if (id == "end" && session.Mode == PrototypeMode.TurnCombat) { return encounter.RequestEndTurn(); }
            if (id == "approach" && session.Mode == PrototypeMode.TurnCombat) { encounter.Approach(); return true; }
            if (id == "select-all" && rts.Active) { rts.SelectAll(); return true; }
            if (id == "charge" && rts.Active) { rts.SelectAll(); return rts.Command(new Vector3(-7, 0, 13), null, false); }
            if (IsBusy) { session.Say("Termina el encuentro activo antes de cambiar de actividad."); return false; }
            if (session.Chapter01?.IsComplete==false && (id=="combat"||id=="rts"||id=="escalate")) return Reject("Inicia el encuentro desde el objetivo del capitulo.");
            if (id == "combat") { rts.Clear(); return encounter.Begin(); }
            if (id == "rts" || id == "escalate")
            {
                if (id == "escalate" && !session.HasFact("rpg-victory")) { session.Say("Primero gana un encuentro RPG para probar la escalada."); return false; }
                if (!rts.Begin(id == "escalate")) return false;
                encounter.Clear(); hero.Stop();
                cameraRig.SetRegion(Vector3.zero); cameraRig.FocusOn(new Vector3(-9, 0, 13));
                return true;
            }
            if (id == "explore") { construction?.CancelPlacement(); ClearEncounters(encounter.Battle != null && encounter.Battle.Won); hero.Stop(); session.SetMode(PrototypeMode.Exploration); if (session.SettlementTravel != null) session.SettlementTravel.ApplyView(); else cameraRig.SetRegion(hero.transform.position.x>65?new Vector3(80,0,0):hero.transform.position.x > 30 ? new Vector3(50, 0, 0) : Vector3.zero); return true; }
            if (id == "construct")
            {
                if (session.Paused || session.WorldUiOpen || session.State.Demo is { Chapter: < DemoChapter.Settlement })
                    return Reject("La construcción aún no está disponible.");
                if (session.SettlementTravel?.InTerritory == false)
                    return Reject("Construcción libre disponible en tu territorio. Viaja por el sendero.");
                ClearEncounters();
                hero.Stop();
                construction.BeginMode();
                session.SetMode(PrototypeMode.Construction);
                session.Chapter01?.ResourcesOpened();
                session.Say(construction.IsPlacing ? "Clic izquierdo: construir. Esc: cancelar." : "Elige un edificio en el panel.");
                return true;
            }
            if (id == "save") return Save(ActiveSavePath);
            if (id == "load") return Load(ActiveSavePath);
            if (id.StartsWith("class-")) { session.SelectClass(id.Substring(6)); return true; }
            bool result;
            if (id == "trade") result = WorldOperations.Trade(session.State);
            else if (id == "sword") result = WorldOperations.Equip(session.State, "training-sword");
            else if (id == "armour") result = WorldOperations.Equip(session.State, "cloth");
            else if (id == "ration") result = WorldOperations.UseRation(session.State, session.HeroProfile.Health);
            else return false;
            var success = id == "trade" ? "Intercambio: 5 oro por 2 madera." : id == "sword" ? "Espada equipada." : id == "armour" ? "Túnica equipada." : "Ración consumida: recuperas hasta 4 puntos.";
            if(result&&id=="ration")session.NotifyLearning("ration-used");
            session.Say(result ? success : "No puedes realizar esa acción con los recursos actuales."); return result;
        }
        private bool Route(Vector3 point, Collider collider, bool primary)
        {
            if (!session.HeroCanAct) return false;
            if (session.Mode == PrototypeMode.TurnCombat){bool accepted=primary?encounter.TrySelect(collider):encounter.Move(point);if(accepted&&!primary)session.NotifyLearning("grid-request");return accepted;}
            return session.Mode == PrototypeMode.Rts && rts.Command(point, collider, primary);
        }
        public bool Travel(string id)
        {
            if (IsBusy || session.Mode != PrototypeMode.Exploration || (id != "portal-dungeon" && id != "portal-surface")) return false;
            var dungeon = id == "portal-dungeon";
            var destination = dungeon ? new Vector3(47, 0, -2) : new Vector3(-9, 0, 5);
            if (!hero.Warp(destination)) return false;
            cameraRig.SetRegion(dungeon ? new Vector3(50, 0, 0) : Vector3.zero);
            session.Say(dungeon ? "Mazmorra de prueba: activa el hito. No hay trama definitiva." : "Asentamiento de prueba. Facción A y Facción B comparten el estado de mundo."); return true;
        }
        public bool Save(string path)
        {
            if(!session.HeroCanAct)return Reject("No puedes guardar durante el descanso o después de morir.");
            if ((IsBusy&&!rts.Preparing) || session.Mode == PrototypeMode.TurnCombat || (session.Mode == PrototypeMode.Rts&&!rts.Preparing))
                return Reject("No puedes guardar durante el modo de combate. Termina el encuentro y vuelve a Explorar.");
            if (rts.Active && rts.ChapterDefense) return Reject("Usa el guardado previo al despliegue.");
            rts.CapturePreparation();
            var position = hero.transform.position;
            if (session.Chapter01 != null && !session.Chapter01.TrySafeCheckpoint(position, out position))
                return Reject("Busca suelo libre lejos de los edificios antes de guardar.");
            session.State.HeroPosition = position;
            var result = PrototypeSaveStore.Save(path, session.State, session.Rules);
            session.Say(result ? "Partida guardada." : "No se pudo guardar; la partida actual se conserva."); return result;
        }
        public bool Load(string path)
        {
            if (IsBusy) return Reject("No puedes cargar durante un encuentro activo.");
            if (!PrototypeSaveStore.Load(path, session.Rules, out var loaded, session.Chapter01!=null))
                return Reject("No se pudo cargar: archivo ausente, ilegible o datos incompatibles. La partida actual se conserva.");
            if(session.RecoveryRules&&loaded.Health<=0)return Reject("Ese guardado contiene un héroe muerto. Elige un punto anterior válido.");
            if(loaded.Demo!=null&&construction.Settlement==null)return Reject("Esta partida pertenece a la primera demo integrada. Ábrela desde AetherniaFirstDemo.");
            if((loaded.Companions.Count>0||loaded.Territories.Count>0||loaded.HeroPosition.x>65)&&!encounter.GroupConfigured)return Reject("Esta partida incluye expediciones E14–E15. Ábrela desde AetherniaExpeditions.");
            if (KingdomOperations.Enabled(loaded) && session.SettlementTravel == null)
                return Reject("Este reino pertenece al Capítulo I. Abre esa escena para conservar sus sistemas.");
            if (loaded.InPlayerSettlement && session.SettlementTravel == null)
                return Reject("Abre esta partida desde el Capítulo I.");
            if (session.SettlementTravel?.QueueContinue(path, loaded) == true) return true;
            session.SettlementTravel?.PrepareState(loaded);
            var offset = loaded.InPlayerSettlement ? PlayerSettlementTravel.Origin : Vector3.zero;
            if ((session.SettlementTravel == null || loaded.InPlayerSettlement) &&
                !construction.CanRestore(loaded.Buildings, offset))
                return Reject("No se pudo cargar: una construcción guardada se solapa con el escenario. La partida actual se conserva.");
            foreach (var building in loaded.Buildings)
                if ((session.SettlementTravel == null || loaded.InPlayerSettlement) &&
                    Mathf.Abs(loaded.HeroPosition.x - offset.x - building.Position.x) < 1.9f &&
                    Mathf.Abs(loaded.HeroPosition.z - offset.z - building.Position.z) < 1.9f)
                    return Reject("No se pudo cargar: el personaje está dentro de un edificio guardado.");
            if (!hero.Warp(loaded.HeroPosition)) return Reject("No se pudo cargar: posición del personaje fuera de terreno navegable. La partida actual se conserva.");
            ClearEncounters(); hero.Stop();
            session.ReplaceState(loaded); session.SettlementTravel?.ApplyView(); construction.Restore();
            if (session.SettlementTravel == null) cameraRig.SetRegion(loaded.HeroPosition.x > 65 ? new Vector3(80,0,0) : loaded.HeroPosition.x > 30 ? new Vector3(50, 0, 0) : Vector3.zero);
            return true;
        }
        private bool Reject(string reason) { session.Say(reason); return false; }
    }
}
