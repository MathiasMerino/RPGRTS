using System;using System.Linq;using UnityEngine;using UnityEngine.AI;
namespace Aethernia
{
    // Continuation of the native chapter flow, not another scene or combat implementation.
    public sealed class MasterCampaignArc:MonoBehaviour
    {
        public const string PatrolId="master-v8-patrol",SanctumId="master-v8-sanctum";
        DemoFlow flow;WorldExploration world;DungeonExpedition dungeon;PartyWorld party;
        InteractionPoint patrol,sanctum;Vector3 defenseReturn;float next;
        PrototypeState State=>flow.Session.State;
        public InteractionPoint Patrol=>patrol;public InteractionPoint Sanctum=>sanctum;
        public bool Enabled=>flow!=null&&MasterCampaignRules.Has(State,WorldCampaignOperations.Done);
        bool Ready=>flow.IsPlaying&&!flow.Session.Paused&&!flow.Director.IsBusy&&flow.Session.Mode==PrototypeMode.Exploration;
        public Vector3 TargetPosition=>!MasterCampaignRules.Has(State,MasterCampaignRules.Prepared)||
            (MasterCampaignRules.Has(State,MasterCampaignRules.Evidence)&&!MasterCampaignRules.Has(State,MasterCampaignRules.FinalSupplies))||
            MasterCampaignRules.Has(State,MasterCampaignRules.FinalFight)?PlayerSettlementTravel.Origin+new Vector3(-18,0,-5):
            MasterCampaignRules.Has(State,MasterCampaignRules.Wardens)?new Vector3(90,0,4):new Vector3(76,0,-4);
        public void Configure(DemoFlow source)
        {flow=source;world=GetComponent<WorldExploration>();dungeon=FindAnyObjectByType<DungeonExpedition>();party=FindAnyObjectByType<PartyWorld>();
            flow.Session.AdditionalInteraction+=Interact;flow.Director.Rts.Resolved+=DefenseResolved;}
        void OnDestroy(){if(flow==null)return;flow.Session.AdditionalInteraction-=Interact;flow.Director.Rts.Resolved-=DefenseResolved;}
        void Update()
        {
            if(flow==null||Time.unscaledTime<next)return;next=Time.unscaledTime+.35f;
            if(!flow.IsPlaying||!Enabled){if(patrol!=null)patrol.gameObject.SetActive(false);if(sanctum!=null)sanctum.gameObject.SetActive(false);return;}
            if(patrol==null)patrol=Create(PatrolId,"Hito del paso · E",new Vector3(76,0,-4));
            if(sanctum==null)sanctum=Create(SanctumId,"Santuario del paso · E",new Vector3(90,0,4));
            if(patrol!=null)patrol.gameObject.SetActive(dungeon.Inside&&MasterCampaignRules.Has(State,MasterCampaignRules.Prepared));
            if(sanctum!=null)sanctum.gameObject.SetActive(dungeon.Inside&&MasterCampaignRules.Has(State,MasterCampaignRules.Wardens));
        }
        InteractionPoint Create(string id,string title,Vector3 requested)
        {
            if(!NavMesh.SamplePosition(requested,out var hit,.8f,NavMesh.AllAreas))return null;
            var root=new GameObject(title);root.transform.SetParent(transform,false);root.transform.position=hit.position;
            if(KingdomVisualLibrary.Shared?.Clue!=null){var view=Instantiate(KingdomVisualLibrary.Shared.Clue,root.transform,false);foreach(var c in view.GetComponentsInChildren<Collider>())c.enabled=false;}
            var trigger=root.AddComponent<SphereCollider>();trigger.isTrigger=true;trigger.center=Vector3.up*.6f;trigger.radius=.4f;
            var point=root.AddComponent<InteractionPoint>();point.Configure(id,title);return point;
        }
        bool Show(InteractionPoint p,string title,string message,string action=null,Action callback=null,string alternative=null,Action other=null)
            =>world.Show(p,title,message,action,callback,"",alternative,other);
        void Apply(Func<bool> action,string reward=null)
        {
            if(!Ready)return;
            if(!action()){flow.Session.Say(MasterCampaignRules.Objective(State));return;}
            if(reward!=null)flow.Session.AwardForFact(reward);
            flow.Director.Save(flow.SlotPath);flow.Session.Say(MasterCampaignRules.Objective(State));
        }
        public bool TalkLink(InteractionPoint p)
        {
            if(!Enabled||!Ready)return false;
            if(!MasterCampaignRules.Has(State,MasterCampaignRules.Four))return Show(p,"Capítulo IV · Sombras sobre el reino",
                "Las incursiones no han cesado. Refuerza los suministros, investiga el paso con tus compañeros y organiza la defensa del Centro.",
                "Recibir el informe",()=>Apply(()=>MasterCampaignRules.StartFour(State)));
            if(!MasterCampaignRules.Has(State,MasterCampaignRules.Prepared))return Show(p,"Suministros para la defensa",MasterCampaignRules.Objective(State)+
                "\nLa producción debe llegar a tus reservas después del informe. Recluta y asigna guardias desde el Cuartel.",
                "Entregar suministros",()=>Apply(()=>MasterCampaignRules.Prepare(State)));
            if(!MasterCampaignRules.Has(State,MasterCampaignRules.Evidence))return Show(p,"La patrulla del Umbral",MasterCampaignRules.Objective(State));
            if(!MasterCampaignRules.Has(State,MasterCampaignRules.Defense))return Show(p,"Defender el reino",
                "Tres guardias vivos y el héroe defenderán el Centro. Las órdenes, salud y bajas son reales. Puedes retirarte y reorganizarte si pierdes.",
                "Desplegar la defensa",()=>BeginDefense());
            if(!MasterCampaignRules.Has(State,MasterCampaignRules.FourDone))return Show(p,"El reino resiste","El Centro sigue en pie. La última amenaza se concentra en el santuario. Recompensa única: 25 oro y experiencia.",
                "Informar de la victoria",()=>Apply(()=>MasterCampaignRules.ClaimFour(State),MasterCampaignRules.FourDone));
            if(!MasterCampaignRules.Has(State,MasterCampaignRules.Five))return Show(p,"Capítulo V · El destino de Aethernia",
                "Prepara a tus compañeros. Despejad a los vigías y enfrentad al guardián del paso. Después decidiremos cómo proteger la frontera.",
                "Preparar el último viaje",()=>Apply(()=>MasterCampaignRules.StartFive(State)));
            if(!MasterCampaignRules.Has(State,MasterCampaignRules.FinalSupplies))return Show(p,"La última expedición",
                "Entrega 4 alimentos y selecciona al menos un compañero vivo. Descansa antes de viajar a las Ruinas.",
                "Reservar 4 alimentos",()=>Apply(()=>MasterCampaignRules.PrepareFinal(State)));
            if(!MasterCampaignRules.Has(State,MasterCampaignRules.FinalFight))return Show(p,"El destino de Aethernia",MasterCampaignRules.Objective(State));
            if(!MasterCampaignRules.Has(State,MasterCampaignRules.Victory))return Show(p,"La decisión del reino",
                "El guardián ha caído. Puedes sellar el paso (+4 reputación) o custodiar las ruinas (+2). Ambas decisiones cierran este arco, otorgan 40 oro y experiencia y permiten seguir explorando.",
                "Sellar el paso",()=>Finish(p,true),"Custodiar las ruinas",()=>Finish(p,false));
            return Summary(p);
        }
        void Finish(InteractionPoint p,bool seal)
        {Apply(()=>MasterCampaignRules.Finish(State,seal),MasterCampaignRules.Victory);if(MasterCampaignRules.Has(State,MasterCampaignRules.Victory))Summary(p);}
        bool Summary(InteractionPoint p)=>Show(p,"CRÓNICAS DE AETHERNIA",
            MasterCampaignRules.Objective(State)+$"\n{flow.Session.Rules.Civilizations.Race(State.RaceId).Title} · {flow.Session.HeroProfile.Title} · Nivel {State.HeroLevel}\nCompañeros: {State.Companions.Count} · Edificios: {State.Buildings.Count} · Oro: {State.Gold}\nEl progreso y tu decisión se han guardado.",
            "Explorar",()=>{},"Volver al título",flow.ShowMain);
        bool? Interact(string id,string title)
        {
            if(id!=PatrolId&&id!=SanctumId)return null;
            var p=id==PatrolId?patrol:sanctum;
            if(!Enabled||!Ready||!dungeon.Inside||p==null||Vector3.Distance(flow.Director.Hero.transform.position,p.transform.position)>p.Reach)return false;
            string fact=id==SanctumId?MasterCampaignRules.FinalFight:MasterCampaignRules.Has(State,MasterCampaignRules.FinalSupplies)?MasterCampaignRules.Wardens:MasterCampaignRules.Evidence;
            if(!MasterCampaignRules.CanFight(State,fact))return Show(p,"El paso del Umbral",MasterCampaignRules.Objective(State));
            return Show(p,id==SanctumId?"El guardián del paso":"La patrulla del paso",
                id==SanctumId?"El guardián anuncia sus descargas. Conserva movimiento y utiliza las habilidades de tu grupo.":"Un resistente y un arquero vigilan el paso. Organiza a tus compañeros antes de combatir.",
                "Entrar en combate",()=>{if(Ready&&MasterCampaignRules.CanFight(State,fact)&&State.Companions.Any(c=>c.InParty&&c.Health>0))
                    dungeon.BeginCampaignEncounter(fact,id==SanctumId?new Vector3(88,0,0):new Vector3(80,0,0),id==SanctumId?CampaignEncounterKind.Boss:CampaignEncounterKind.Mixed);
                    else flow.Session.Say("Selecciona al menos un compañero vivo y vuelve al hito.");});
        }
        public bool BeginDefense()
        {
            if(!Ready||!MasterCampaignRules.DefenseReady(State))return false;
            defenseReturn=flow.Director.Hero.transform.position;
            if(!flow.Director.Save(flow.SlotPath)||!flow.Director.Rts.BeginMasterDefense(flow.Director.Hero))return false;
            flow.ExistingHud.ClosePanels();flow.CameraRig.SetRegion(PlayerSettlementTravel.Origin);flow.CameraRig.FocusOn(flow.Director.Rts.DefensePost);flow.CameraRig.SetZoom(10);return true;
        }
        void DefenseResolved(bool won)
        {
            if(!flow.Director.Rts.MasterDefense)return;
            KingdomEvolutionOps.Prune(State);
            if(won&&!MasterCampaignRules.Has(State,MasterCampaignRules.Defense))State.Facts.Add(MasterCampaignRules.Defense);
            if(!won){State.Wood=Mathf.Max(0,State.Wood-5);State.Food=Mathf.Max(0,State.Food-2);}
            if(State.Health<=0)return;
            flow.Director.Execute("explore");flow.Director.Hero.Warp(defenseReturn);party.Regroup(flow.Director.Hero.transform.position);
            flow.Session.Say(won?"Defensa completada. Informa en el enlace del reino.":"La defensa ha fallado. Reorganiza guardias y descansa; puedes volver a intentarlo.");
            flow.Director.Save(flow.SlotPath);
        }
    }
}
