using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace Aethernia
{
    public sealed partial class DungeonExpedition : MonoBehaviour
    {
        public DemoFlow Flow;public PartyWorld Party;public ExpeditionRules Rules;
        public Vector3 SurfaceReturn=new Vector3(4,0,-11);
        [SerializeField] private GameObject firstGuardianVisual;
        [SerializeField] private string firstGuardianTitle;
        [SerializeField] private RangedGuardian firstRangedGuardian;
        [SerializeField] private RangedGuardian secondRangedGuardian;
        private string encounterFact;
        private Coroutine rest;
        public bool Resting=>rest!=null;
        public bool Inside=>Flow.Director.Hero.transform.position.x>65;
        public int TestSeed { get; set; }
        private void OnEnable(){if(Flow!=null){Flow.Session.AdditionalInteraction+=Interact;Flow.Director.Encounter.GroupResolved+=Resolved;Flow.Started+=Loaded;}}
        private void OnDisable(){if(Flow!=null){Flow.Session.AdditionalInteraction-=Interact;Flow.Director.Encounter.GroupResolved-=Resolved;Flow.Started-=Loaded;}if(rest!=null)StopCoroutine(rest);rest=null;if(Flow!=null&&Flow.Session.Resting)Flow.Session.SetResting(false);}
        private void Loaded(){if(Inside){Flow.CameraRig.SetRegion(new Vector3(80,0,0));Flow.CameraRig.FocusOn(Flow.Director.Hero.transform.position);}Party.Reconcile();}
        private bool? Interact(string id,string title)
        {
            if(id==FrontierContracts.Watch)
            {
                var session=Flow.Session;
                if(!session.Rules.LivingWorld||!Inside||!FrontierContracts.WatchAvailable(session.State)||Flow.Director.IsBusy)return false;
                return BeginEncounter(id,new Vector3(78,0,0),true);
            }
            if(!id.StartsWith("umbral-"))return null;
            if (Flow.Session.Chapter01?.IsComplete == false)
            { Flow.Session.Say("Resuelve primero el molino para abrir la expedición a las ruinas."); return false; }
            if(!ExpeditionOperations.Ready(Flow.Session.State)){Flow.Session.Say("Asegura primero el campamento de la demo.");return false;}
            if(id=="umbral-entry")return Travel(true);
            if(id=="umbral-exit")return Travel(false);
            if(id=="umbral-objective")
            {var ok=ExpeditionOperations.RewardDungeon(Flow.Session.State,Rules);Flow.Session.Say(ok?"Ruinas completadas: +30oro, +15madera, +6alimento para tu asentamiento.":"Completa ambos encuentros; la recompensa se entrega una sola vez.");if(ok){Flow.Session.AwardForFact("umbral-reward");EquipmentOperations.RegisterDungeonLoot(Flow.Session.State);Flow.Director.Save(Flow.SlotPath);}return ok;}
            if(id=="umbral-cache")
            {if(Flow.Session.HasFact(id))return false;Flow.Session.State.Gold=Math.Min(1000000,Flow.Session.State.Gold+5);Flow.Session.State.Facts.Add(id);Flow.Session.Say("Alijo opcional:5oro, registrado una sola vez.");return true;}
            if(id=="umbral-battle-1"&&Flow.Session.HasFact(KingdomEvolutionOps.EchoSupplies)&&Flow.Session.HasFact(KingdomEvolutionOps.Clue)&&!Flow.Session.HasFact(KingdomEvolutionOps.Fight))return BeginEvolutionEncounter();
            if(id=="umbral-battle-1"&&KingdomOperations.NeedsReplay(Flow.Session.State))
                return Inside&&!Flow.Director.IsBusy&&BeginEncounter("kingdom:expedition-hostile",new Vector3(78,0,0),true);
            if(id=="umbral-battle-1"||id=="umbral-battle-2")
            {
                if(!Inside||Flow.Session.HasFact(id)||Flow.Director.IsBusy)return false;
                var centre=id.EndsWith("1")?new Vector3(78,0,0):new Vector3(86,0,0);
                return BeginEncounter(id,centre,false);
            }
            return false;
        }
        public bool BeginEvolutionEncounter()
        {
            if(!Flow.Session.HasFact(KingdomEvolutionOps.Clue)||Flow.Session.HasFact(KingdomEvolutionOps.Fight)||!Inside||Flow.Director.IsBusy||Flow.Session.Paused)return false;
            Party.Reconcile();
            if(!Flow.Session.State.Companions.Exists(c=>c.InParty&&c.Health>0&&Party.Units.TryGetValue(c.Id,out var unit)&&Vector3.Distance(unit.transform.position,Flow.Director.Hero.transform.position)<=12))
            {Flow.Session.Say("Necesitas un compañero vivo cerca. Reúne al grupo; si está herido, vuelve a descansar en tu vivienda.");return false;}
            var started=BeginEncounter(KingdomEvolutionOps.Fight,new Vector3(78,0,0),false);
            if(!started)Flow.Session.Say("No hay espacio libre para el encuentro. Aléjate del centro de la sala y vuelve al cajón sellado.");
            return started;
        }
        private bool BeginEncounter(string id,Vector3 centre,bool loneSentry,CampaignEncounterKind? campaignKind=null)
        {
            var useFirstGuardian=id=="umbral-battle-1";
            var ranged=useFirstGuardian?firstRangedGuardian:id=="umbral-battle-2"?secondRangedGuardian:default;
            var melee=useFirstGuardian?firstGuardianVisual:null;var title=useFirstGuardian?firstGuardianTitle:null;
            if(campaignKind.HasValue)
            {
                var library=WorldExpansionRules.Shared;
                melee=campaignKind.Value==CampaignEncounterKind.Boss?library.SkeletonMage:library.SkeletonMelee;
                title=campaignKind.Value==CampaignEncounterKind.Boss?"Guardián del Umbral":"Esqueleto de frontera";
                ranged=new RangedGuardian{Visual=library.SkeletonArcher,Title="Vigía esquelético",Style=GuardianStyle.Archer};
            }
            if(!Flow.Director.Encounter.BeginGroup(centre,TestSeed,loneSentry,melee,title,ranged))return false;
            if(campaignKind.HasValue)Flow.Director.Encounter.ConfigureCampaignEnemies(campaignKind.Value);
            encounterFact=id;
            var hero=Flow.Director.Hero.transform.position;
            var enemy=Flow.Director.Encounter.GroupUnit("enemy-0");
            if(Flow.Session.Rules.IntegratedAlpha&&enemy!=null)Flow.CameraRig.FrameDungeonFight(hero,enemy.transform.position);
            else Flow.CameraRig.FocusOn(hero);
            Flow.ExistingHud.ClosePanels();
            return true;
        }
        public bool Travel(bool enter)
        {
            if((enter && Flow.Session.Chapter01?.IsComplete == false)||Flow.Director.IsBusy||Flow.Session.Mode!=PrototypeMode.Exploration||Flow.Session.State.Health<=0||rest!=null)return false;
            var destination=enter?new Vector3(71,0,-4):SurfaceReturn;
            if(!NavMesh.SamplePosition(destination,out var at,.5f,NavMesh.AllAreas))return false;
            // Validate formation slots before moving any member.
            var count=0;foreach(var c in Flow.Session.State.Companions)if(c.InParty&&c.Health>0){if(!PartyWorld.TrySlot(at.position,count++,out _))return false;}
            if(enter)WorldV10.Instance?.PrepareAdventure();
            Flow.Director.Encounter.Clear();Flow.Director.Hero.Stop();if(!Flow.Director.Hero.Warp(at.position))return false;Party.Regroup(at.position);
            Flow.CameraRig.SetRegion(enter?new Vector3(80,0,0):Vector3.zero);Flow.CameraRig.SetZoom(Flow.Session.Rules.WorldExploration?5.4f:9);Flow.CameraRig.FocusOn(at.position);
            if(KingdomOperations.Enabled(Flow.Session.State))
            {
                Flow.Session.State.InPlayerSettlement=false;
                Flow.Director.Construction.Restore();
                if(enter&&Flow.Session.State.Facts.Contains(KingdomOperations.Supplies)&&
                    Flow.Session.State.Companions.Exists(c=>c.SpecialId==KingdomOperations.CompanionId&&c.InParty&&c.Health>0)&&
                    !Flow.Session.HasFact(KingdomOperations.Visited))Flow.Session.State.Facts.Add(KingdomOperations.Visited);
            }
            if(enter&&KingdomOperations.Enabled(Flow.Session.State)&&Flow.Session.HasFact(KingdomEvolutionOps.EchoSupplies)&&
                Flow.Session.State.Companions.Exists(c=>c.InParty&&c.Health>0)&&!Flow.Session.HasFact(KingdomEvolutionOps.RuinsVisit))
                Flow.Session.State.Facts.Add(KingdomEvolutionOps.RuinsVisit);
            Flow.Session.Say(enter?"Las Ruinas del Umbral · escenario provisional. Dos guardianías, alijo opcional, objetivo y salida.":"Regreso al campamento. El grupo conserva salud, identidad y recursos.");Flow.Director.Save(Flow.SlotPath);return true;
        }
        private void Resolved(bool won)
        {
            if(AudioDirector.Instance?.HandlesOutcome(Flow.Director.Encounter,won)!=true)
                Flow.Front.Audio?.Play(won?FeedbackSound.Victory:FeedbackSound.Defeat,Vector3.zero,true);
            if(won)
            {if(!Flow.Session.HasFact(encounterFact)){Flow.Session.State.Facts.Add(encounterFact);Flow.Session.AwardForFact(encounterFact);TroopProgression.AwardCompanions(Flow.Session.State,encounterFact,Flow.Director.Encounter.Group.Members);}Flow.Director.Execute("explore");Flow.CameraRig.FocusOn(Flow.Director.Hero.transform.position);Party.Reconcile();Flow.Session.Say("Encuentro despejado. Continúa al objetivo o vuelve a descansar.");Flow.Director.Save(Flow.SlotPath);}
            else Flow.Session.Say("El héroe cayó. Retirada segura disponible; nadie del grupo se borra permanentemente.");
        }
        public bool Retreat()
        {
            if(Flow.Session.RecoveryRules&&Flow.Session.HeroLifeState==HeroLife.Dead)return Flow.Continue();
            if(!Flow.Director.Encounter.InGroup||Flow.Director.Encounter.GroupActive||Flow.Director.Encounter.Group.Won)return false;
            Flow.Director.Execute("explore");Flow.Director.Hero.Warp(new Vector3(9,0,-10));Flow.CameraRig.SetRegion(Vector3.zero);Flow.CameraRig.FocusOn(Flow.Director.Hero.transform.position);Party.Regroup(Flow.Director.Hero.transform.position);Flow.Director.Save(Flow.SlotPath);return true;
        }
        private float shortRestStarted;
        private float ShortRestDuration=>Mathf.Max(.1f,Rules.ShortRestSeconds);
        public float ShortRestProgress=>Flow.Session.Resting?Mathf.Clamp01((Time.time-shortRestStarted)/ShortRestDuration):0;
        public int RestCost=>Mathf.Max(1,Rules.ShortRestFood);
        public int RestUses=>Flow.Session.State.Food/RestCost;
        public int RestHealing=>Mathf.Clamp(Mathf.CeilToInt(Flow.Session.HeroProfile.Health*Mathf.Clamp(Rules.ShortRestFraction,.05f,1)),
            0,Mathf.Max(0,Flow.Session.HeroProfile.Health-Flow.Session.State.Health));
        private bool SafeRecovery=>Flow.Session.Mode==PrototypeMode.Exploration&&!Flow.Session.Paused&&
            Flow.Session.HeroLifeState==HeroLife.Alive;
        public bool CanCampRest=>Party.AtCamp&&!Flow.Director.IsBusy&&!Resting&&
            (!Flow.Session.RecoveryRules||SafeRecovery);
        public bool CanShortRest=>Flow.Session.RecoveryRules&&CanCampRest&&RestUses>0&&RestHealing>0;
        public bool TryShortRest()
        {
            if(!CanShortRest)return false;
            Flow.Director.Hero.Stop();
            Flow.Session.SetResting(true);
            shortRestStarted=Time.time;
            rest=StartCoroutine(ShortRest());
            return true;
        }
        public bool Rest()
        {
            if(!CanCampRest)return false;
            Flow.Director.Hero.Stop();
            rest=StartCoroutine(RestSequence());
            return true;
        }
        private IEnumerator ShortRest()
        {
            var game=Flow.Session;
            var restingState=game.State;
            game.Say("Descanso corto · recuperando salud…");
            yield return new WaitForSeconds(ShortRestDuration);
            rest=null;
            var canFinish=game.State==restingState&&Party.AtCamp&&!Flow.Director.IsBusy&&
                game.Mode==PrototypeMode.Exploration&&!game.Paused&&game.HeroLifeState==HeroLife.Recovering&&RestUses>0;
            game.SetResting(false);
            if(!canFinish)yield break;
            var healing=RestHealing;
            if(healing<=0)yield break;
            restingState.Health+=healing;
            restingState.Food-=RestCost;
            var saved=Flow.Director.Save(Flow.SlotPath);
            game.Say($"Descanso corto · +{healing} PV · quedan {RestUses} descansos."+
                (saved?"":" Guarda la partida para conservar el descanso."));
        }
        private IEnumerator RestSequence()
        {
            var restingState=Flow.Session.State;var start=restingState.WorldSeconds;var origin=Flow.Director.Hero.transform.position;Flow.Session.Say(restingState.ProgressionRevision==1?"Descanso10s: hasta4PV para héroe, grupo y ejército. Caminar lo cancela.":"Descanso10segundos en campamento: recupera hasta4PV por miembro. Caminar lo cancela.");
            while(Flow.Session.State.WorldSeconds-start<Rules.RestSeconds)
            {if(!Flow.IsPlaying||Flow.Session.State!=restingState||Flow.Session.Mode!=PrototypeMode.Exploration||Vector3.Distance(origin,Flow.Director.Hero.transform.position)>.6f||
                (Flow.Session.RecoveryRules&&Flow.Session.HeroLifeState!=HeroLife.Alive)){rest=null;yield break;}yield return null;}
            if(Flow.Session.State!=restingState||(Flow.Session.RecoveryRules&&!SafeRecovery)){rest=null;yield break;}
            var state=Flow.Session.State;state.Health+=HeroActionRules.Recovery(state.Health,Flow.Session.HeroProfile.Health);
            if(state.Health>0)Flow.Director.Hero.GetComponentInChildren<HumanoidAnimationDriver>()?.SetDefeated(false);
            foreach(var c in state.Companions)c.Health+=HeroActionRules.Recovery(c.Health,TroopProgression.Profile(c,Party.Roles.Find(c.Role)).Health);
            if(state.ProgressionRevision==1)foreach(var soldier in state.Army)soldier.Health+=HeroActionRules.Recovery(soldier.Health,TroopProgression.Profile(soldier,Party.Roles.Find(soldier.Role)).Health);
            rest=null;Party.Reconcile();Flow.Session.Say(state.ProgressionRevision==1?"Descanso completado: héroe, grupo y ejército recuperan salud.":"Descanso completado. Salud recuperada con el tiempo de juego; no hay muerte permanente de compañeros.");Flow.Director.Save(Flow.SlotPath);
        }
    }
}
