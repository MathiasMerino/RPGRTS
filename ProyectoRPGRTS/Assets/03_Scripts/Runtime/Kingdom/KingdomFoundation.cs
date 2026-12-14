using System.Linq;
using UnityEngine;

namespace Aethernia
{
    // Attached by the existing settlement gateway only; no production scene is reauthored.
    public sealed class KingdomFoundation : MonoBehaviour
    {
        public DemoFlow Flow { get; private set; }
        private WorldExploration world;
        private PartyWorld party;
        private DungeonExpedition dungeon;
        private float nextTick;
        private int armyCount=-1;private PrototypeState armyState;
        private bool expeditionParticipant;
        public void Configure(DemoFlow flow)
        {
            gameObject.AddComponent<RuinsGroundAlignment>().Configure();
            gameObject.AddComponent<CampaignSkillsView>().Configure(flow);
            gameObject.AddComponent<CompanionOrdersView>().Configure(flow);
            gameObject.AddComponent<CampaignFormationView>().Configure(flow);
            gameObject.AddComponent<RegionalMapView>().Configure(flow);
            gameObject.AddComponent<WorldExpansionChapter>().Configure(flow);
            Flow=flow;world=flow.GetComponent<WorldExploration>();party=FindAnyObjectByType<PartyWorld>();
            dungeon=FindAnyObjectByType<DungeonExpedition>();
            Flow.Director.Encounter.GroupResolved+=FightResolved;
            Flow.Director.Encounter.GroupActionResolved+=RecordParticipant;
            var evolution=gameObject.AddComponent<KingdomEvolutionChapter>();evolution.Configure(flow);
            if(flow.GetComponent<Chapter01Flow>()!=null)gameObject.AddComponent<MasterCampaignArc>().Configure(flow);
            var panel=gameObject.AddComponent<KingdomPanel>();panel.Configure(flow,this);
            if(flow.Session.Settlement.Management08)gameObject.AddComponent<KingdomManagementWorld>().Configure(flow);
        }
        private void OnDestroy()
        {if(Flow!=null){Flow.Director.Encounter.GroupResolved-=FightResolved;Flow.Director.Encounter.GroupActionResolved-=RecordParticipant;}}
        public bool TalkCamp(InteractionPoint npc)
        {
            var s=Flow.Session.State;var rules=Flow.Session.Settlement;
            if(s.Facts.Contains(KingdomEvolutionOps.FinalReward)&&s.Companions.Any(c=>c.SpecialId==KingdomEvolutionOps.Brann))return GetComponent<WorldExpansionChapter>().TalkScout(npc);
            if(s.Facts.Contains(KingdomOperations.Reward))return GetComponent<KingdomEvolutionChapter>().Talk(npc);
            var c=s.Companions.FirstOrDefault(x=>x.SpecialId==KingdomOperations.CompanionId);
            if(c==null)
                return world.Show(npc,"Tarek · compañía de la frontera",
                    "Ilan, un explorador del paso, se ofrece a acompañarte tras la reapertura del molino. No ocupará una plaza de tu ejército. Controlarás sus turnos; puedes activar Asistencia en Compañeros desde tu territorio.",
                    "Reclutar a "+rules.Foundation.CompanionName,()=>Recruit(), "");
            if(!s.Facts.Contains(KingdomOperations.Supplies)&&Flow.Front.Refinement11)return world.Show(npc,"La primera expedición","Viaja a tu campamento. Selecciona el Centro → Preparar expedición. Allí podrás escoger a Ilan y confirmar la reserva de 2 alimentos; cancelar no cuesta nada.","Seguir el objetivo",()=>Flow.GetComponent<GuidedIntroduction>()?.FollowObjective(),"");
            if(!s.Facts.Contains(KingdomOperations.Supplies))
                return world.Show(npc,"La primera expedición","Lleva a Ilan en tu grupo y reserva dos alimentos. Investiga las Ruinas del Umbral, resuelve una guardianía y regresa a tu territorio.",
                    "Preparar suministros",()=>Prepare(),"");
            return world.Show(npc,"La primera expedición",Journal(),"Abrir compañeros",()=>FindAnyObjectByType<ExpeditionPanel>()?.Open(),"");
        }
        public bool Recruit()
        {
            if(!Ready()||Flow.Session.Chapter01?.IsComplete!=true||Flow.Session.State.InPlayerSettlement)return false;
            var ok=KingdomOperations.RecruitCompanion(Flow.Session.State,Flow.Session.Settlement,party.Roles);
            if(ok){party.Reconcile();Flow.Director.Save(Flow.SlotPath);}
            Flow.Session.Say(ok?"Ilan se ha unido. Controla sus turnos o activa Asistencia en Compañeros desde tu territorio.":"Reclutamiento no disponible.");
            return ok;
        }
        public bool Prepare()
        {
            if(!Ready())return false;
            var ok=KingdomOperations.PrepareExpedition(Flow.Session.State,Flow.Session.Settlement);
            if(ok)Flow.Director.Save(Flow.SlotPath);
            Flow.Session.Say(ok?"LA PRIMERA EXPEDICIÓN · suministros preparados. Viaja a las ruinas con Ilan.":"Selecciona a Ilan y reúne el alimento necesario.");
            return ok;
        }
        public string Journal()=>Flow.Session.State.Facts.Contains(KingdomEvolutionOps.FinalReward)?WorldCampaignOperations.Objective(Flow.Session.State):Flow.Session.State.Facts.Contains(KingdomOperations.Reward)?KingdomEvolutionOps.Objective(Flow.Session.State):KingdomOperations.ExpeditionObjective(Flow.Session.State);
        private bool Ready()=>Flow!=null&&Flow.IsPlaying&&!Flow.Session.Paused&&!Flow.Director.IsBusy&&
            Flow.Session.Mode==PrototypeMode.Exploration&&KingdomOperations.Enabled(Flow.Session.State);
        private void RecordParticipant(CombatFeedback feedback)
        {
            var s=Flow.Session.State;
            if(Flow.Director.Encounter.Group?.Members.Any(m=>!m.Hero&&!m.Hostile&&s.Companions.Any(c=>c.Id==m.Id&&c.SpecialId==KingdomOperations.CompanionId))==true)expeditionParticipant=true;
        }
        private void FightResolved(bool won)
        {
            var s=Flow.Session.State;
            var participated=expeditionParticipant;expeditionParticipant=false;
            if(!won||!KingdomOperations.Enabled(s)||dungeon?.Inside!=true||!s.Facts.Contains(KingdomOperations.Visited)||
                !participated)return;
            if(!s.Facts.Contains(KingdomOperations.Encounter))s.Facts.Add(KingdomOperations.Encounter);
            Flow.Director.Save(Flow.SlotPath);
        }
        private void Update()
        {
            if(Flow==null||Time.unscaledTime<nextTick)return;
            nextTick=Time.unscaledTime+.5f;
            var s=Flow.Session.State;
            if(!Flow.IsPlaying||!KingdomOperations.Enabled(s))return;
            if(armyState!=s){armyState=s;armyCount=s.Army.Count;}
            if(armyCount>=0&&s.Army.Count>armyCount)Flow.Session.Say("Entrenamiento completado. Nuevas tropas disponibles en el cuartel.");
            armyCount=s.Army.Count;
            if(Ready()&&KingdomOperations.RewardExpedition(s,Flow.Session.Settlement))
            {
                var gained=Flow.Session.AwardForFact(KingdomOperations.Reward);
                Flow.Director.Save(Flow.SlotPath);
                Flow.Session.Say($"LA PRIMERA EXPEDICIÓN completada · +{Flow.Session.Settlement.Foundation.ExpeditionGoldReward} oro, hasta {Flow.Session.Settlement.Foundation.ExpeditionWoodReward} madera y +{gained} XP (límite del héroe conservado).");
            }
        }
    }
}
