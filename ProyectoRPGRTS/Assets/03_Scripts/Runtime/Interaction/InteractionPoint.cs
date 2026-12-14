using UnityEngine;

namespace Aethernia
{
    public sealed class InteractionPoint : MonoBehaviour
    {
        [SerializeField] private string factId = "reference-chest";
        [SerializeField] private string displayName = "Cofre de prueba";
        [SerializeField] private float reach = 2.2f;
        public float Reach=>reach;
        public bool Available(GameSession game)
        {
            if(factId=="umbral-battle-1"&&KingdomOperations.NeedsReplay(game.State))return true;
            if (game.SettlementTravel?.Availability(factId) is bool entryAvailable) return entryAvailable;
            if (game.Chapter01?.Availability(factId) is bool available) return available;
            if(!game.Rules.UxExperience)return true;
            if(factId==FrontierContracts.Watch)return game.Rules.LivingWorld&&FrontierContracts.WatchAvailable(game.State);
            var world=GetComponent<WorldInteractable>();if(world!=null&&world.Consumed(game))return false;
            if(factId==LostCargoQuest.CargoId)return LostCargoQuest.Stage(game.State)==CargoQuestStage.Accepted;
            if(factId=="demo-patrol")return DemoFlow.CanVisitPatrol(game);
            if(factId==LostCargoQuest.NpcId)return true;
            if(factId=="reference-chest"||factId=="dungeon-objective"||factId=="umbral-cache"||factId=="umbral-objective"||factId.StartsWith("umbral-battle-"))return !game.HasFact(factId);
            return true; // Repeatable trade/travel/recruitment is decided by its existing controller.
        }
        public string DisplayName => displayName;
        [SerializeField] private InteractionPoint preferredInteraction;
        public InteractionPoint PreferredInteraction => preferredInteraction;
        public void PreferInteraction(InteractionPoint point) => preferredInteraction = point;
        [SerializeField] private string contextActionOverride="";
        public void ConfigureContextAction(string action)=>contextActionOverride=action??"";
        public string ContextAction
        {
            get
            {
                if(!string.IsNullOrEmpty(contextActionOverride))return contextActionOverride;
                if(TryGetComponent<WorldInteractable>(out var item))
                    return item.Kind switch
                    {
                        WorldInteractionKind.Guard=>"Hablar",WorldInteractionKind.Merchant=>"Comerciar",
                        WorldInteractionKind.Recruiter=>"Reclutar",WorldInteractionKind.Chest=>"Abrir",
                        WorldInteractionKind.Door=>"Abrir",WorldInteractionKind.Materials=>"Recoger",_=>item.Action
                    };
                if(factId==LostCargoQuest.NpcId||factId=="demo-patrol")return "Hablar";
                if(factId==LostCargoQuest.CargoId)return "Recoger";
                if(factId=="reference-chest"||factId=="umbral-cache")return "Abrir";
                if(factId=="umbral-entry")return "Entrar";
                if(factId=="umbral-exit")return "Regresar";
                return factId.StartsWith("portal-")?"Viajar":"Examinar";
            }
        }
        public string FactId => factId;
        public void Configure(string id, string title) { factId = id; displayName = title; }
        public bool TryInteract(ExplorationUnit actor, GameSession session)
        {
            if (!isActiveAndEnabled || actor == null || session == null) return false;
            if (Vector3.Distance(actor.transform.position, transform.position) > reach)
            { session.Say("Acércate al objeto para interactuar."); return false; }
            if(session.Rules.WorldExploration)
            {var commands=FindAnyObjectByType<PlayerCommands>();if(session.Paused||session.WorldUiOpen||!Available(session)||commands==null||(commands.ModalOpen?.Invoke()??false)||!commands.HasInteractionSight(this))return false;}
            return session.CompleteInteraction(factId, displayName);
        }
    }
}
