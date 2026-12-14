using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Aethernia
{
    // Presentación contextual sobre las ventanas existentes. No posee estado de partida.
    [DefaultExecutionOrder(500)]
    public sealed class UxExperienceView : MonoBehaviour
    {
        public DemoFlow Flow;
        public LostCargoController Cargo;
        public PlayerCommands Commands;
        [SerializeField] private bool showClassPortrait;
        public void EnableClassPortrait() => showClassPortrait = true;
        private TMP_Text objective,prompt,marker,notice;
        private string lastNotice;private float noticeUntil;
        private RectTransform noticeRect,pages,back;
        private Button interaction,guidanceToggle;
        private RectTransform objectives,prompts,markerRect;
        private RectTransform header,dock,portraitFrame,statusSurface;
        private MedievalHudView hud;
        private WorldExploration world;
        private bool guidance=true;
        private bool contractMarker;
        private float nextRefresh;
        private Button shortRest;
        private TMP_Text shortRestLabel;
        private RectTransform shortRestFill;
        private DungeonExpedition camp;
        private DemoHeroMotor motor;private LostCargoView dialogue;
        public string ObjectiveText=>objective==null?"":objective.text;
        public string PromptText=>prompt==null?"":prompt.text;
        public Vector3 ObjectivePosition { get; private set; }
        private void Start()
        {
            world=Flow.GetComponent<WorldExploration>();
            hud=Flow.ExistingHud.CompactView;dialogue=Cargo.GetComponent<LostCargoView>();motor=Flow.GetComponent<DemoHeroMotor>();
            System.Func<bool> blocked=()=>hud.WindowOpen||hud.HelpOpen||dialogue.DialogueOpen;Commands.ModalOpen=blocked;Flow.CameraRig.ModalOpen=blocked;motor.ModalOpen=blocked;
            var canvas=Flow.ExistingHud.transform;
            var ui=Flow.Front.CreateWidgets();
            if(Flow.GetComponent<Chapter01Flow>()!=null && Flow.GetComponent<GuidedIntroduction>()==null)
                Flow.gameObject.AddComponent<GuidedIntroduction>().Configure(Flow,ui);
            objectives=DemoWidgets.Rect(canvas,"UX Current objective",16,88,360,76);
            ui.Surface(objectives,new Color(.03f,.035f,.03f,.8f)).raycastTarget=false;
            objective=ui.Text(objectives,"Objective","",12,8,336,60,17);
            prompts=DemoWidgets.Rect(canvas,"UX Nearby interaction",0,0,440,42);
            prompts.anchorMin=prompts.anchorMax=new Vector2(.5f,0);prompts.pivot=new Vector2(.5f,0);prompts.anchoredPosition=new Vector2(0,18);
            var surface=ui.Surface(prompts,new Color(.03f,.035f,.03f,.9f));
            surface.raycastTarget=false;
            interaction=prompts.gameObject.AddComponent<Button>();
            interaction.targetGraphic=surface;
            interaction.onClick.AddListener(()=>Commands.Interact());
            prompt=ui.Text(prompts,"Prompt","",12,8,416,28,18);prompt.alignment=TextAlignmentOptions.Center;
            noticeRect=DemoWidgets.Rect(canvas,"UX Notice",0,0,740,34);noticeRect.anchorMin=noticeRect.anchorMax=noticeRect.pivot=new Vector2(.5f,0);noticeRect.anchoredPosition=new Vector2(0,72);
            notice=ui.Text(noticeRect,"Notice","",0,0,740,34,17);notice.alignment=TextAlignmentOptions.Center;
            markerRect=DemoWidgets.Rect(canvas,"UX Objective marker",0,0,100,44);markerRect.anchorMin=markerRect.anchorMax=new Vector2(.5f,.5f);markerRect.pivot=new Vector2(.5f,.5f);
            marker=ui.Text(markerRect,"Destination","◆",0,0,100,44,21);marker.alignment=TextAlignmentOptions.Center;marker.color=ui.Gold;
            if(Flow.Session.Rules.CoreRefine)Flow.gameObject.AddComponent<CoreTacticalHud>().Configure(Flow,ui);
            guidanceToggle=ui.Button(canvas,"UX Toggle guidance","Guía",0,0,76,32,()=>guidance=!guidance);
            var tr=(RectTransform)guidanceToggle.transform;tr.anchorMin=tr.anchorMax=tr.pivot=new Vector2(1,1);tr.anchoredPosition=new Vector2(-236,-20);
            header=canvas.Find("Title Bar") as RectTransform;dock=canvas.Find("C02 Action Dock") as RectTransform;
            if(header!=null)
            {
                foreach(var text in header.GetComponentsInChildren<Text>(true))if(text!=hud.HeroName&&text!=hud.HealthLabel&&text!=hud.Resources&&text.GetComponentInParent<Button>()==null)text.gameObject.SetActive(false);
                var image=header.GetComponent<Image>();if(image!=null)image.enabled=false;
                if(Flow.Front.Typography!=null)
                {
                    var surfaceRect=DemoWidgets.Rect(header,"Hero status surface",-8,-2,showClassPortrait?414:366,58);
                    statusSurface=surfaceRect;ui.Surface(surfaceRect,new Color(.05f,.055f,.055f,1)).raycastTarget=false;
                    surfaceRect.SetAsFirstSibling();
                }
            }
            if(dock!=null)
            {
                pages=dock.Find("Exploration Pages") as RectTransform;back=dock.Find("Return to Exploration") as RectTransform;
                var image=dock.GetComponent<Image>();if(image!=null)image.enabled=false;
                var caption=dock.Find("Navigation Caption");if(caption!=null)caption.gameObject.SetActive(false);
            }
            hud.Portrait.transform.parent.gameObject.SetActive(false);
            if (showClassPortrait && header != null)
            {
                var frame=DemoWidgets.Rect(header,"Marco del retrato",-1,3,46,46);portraitFrame=frame;
                ui.Surface(frame,new Color(.31f,.23f,.12f,1)).raycastTarget=false;
                var portraitRect=(RectTransform)hud.Portrait.transform;
                portraitRect.SetParent(frame,false);
                portraitRect.anchorMin=Vector2.zero; portraitRect.anchorMax=Vector2.one;
                portraitRect.offsetMin=new Vector2(3,3); portraitRect.offsetMax=new Vector2(-3,-3);
                hud.Portrait.raycastTarget=false;
            }
            foreach(var label in Object.FindObjectsByType<TextMeshPro>(FindObjectsInactive.Include))
                if(label.GetComponentInParent<Canvas>()==null&&label.GetComponentInParent<CombatDiceView>()==null)label.gameObject.SetActive(false);
            foreach(var point in Object.FindObjectsByType<InteractionPoint>(FindObjectsInactive.Include))foreach(var label in point.GetComponentsInChildren<Canvas>(true))if(label.renderMode==RenderMode.WorldSpace)label.gameObject.SetActive(false);
            if(Flow.Session.RecoveryRules)
            {
                camp=FindAnyObjectByType<DungeonExpedition>();
                if(camp!=null)
                {
                    shortRest=ui.Button(canvas,"Descanso corto","Descanso corto",0,0,200,38,()=>camp.TryShortRest());
                    var restRect=(RectTransform)shortRest.transform;
                    Place(restRect,new Vector2(1,0),new Vector2(-16,16),new Vector2(218,38));
                    shortRestLabel=shortRest.GetComponentInChildren<TMP_Text>(true);
                    shortRestLabel.rectTransform.anchorMin=Vector2.zero;
                    shortRestLabel.rectTransform.anchorMax=Vector2.one;
                    shortRestLabel.rectTransform.offsetMin=new Vector2(8,5);
                    shortRestLabel.rectTransform.offsetMax=new Vector2(-8,-4);
                    shortRestLabel.textWrappingMode=TextWrappingModes.NoWrap;
                    shortRestLabel.fontSizeMax=shortRestLabel.fontSize;
                    shortRestLabel.fontSizeMin=Mathf.Min(13,shortRestLabel.fontSizeMax);
                    shortRestLabel.enableAutoSizing=true;
                    shortRestFill=DemoWidgets.Rect(restRect,"Short rest progress",0,0,0,3);
                    Place(shortRestFill,Vector2.zero,new Vector2(4,3),new Vector2(0,3));
                    var progress=shortRestFill.gameObject.AddComponent<Image>();
                    progress.color=ui.Gold;
                    progress.raycastTarget=false;
                    shortRestFill.gameObject.SetActive(false);
                }
            }
            PlaceMenu("help","Ayuda",-136,88);PlaceMenu("page-session","Menú",-16,108);
            if(Flow.Session.Rules.WorldExploration)
            {var all=Flow.ExistingHud.FindControl("select-all");if(all!=null){all.transform.SetParent(canvas,false);Place((RectTransform)all.transform,new Vector2(0,0),new Vector2(16,16),new Vector2(174,38));}}
        }
        private void PlaceMenu(string id,string caption,float x,float width)
        {
            var button=Flow.ExistingHud.FindControl(id);if(button==null)return;
            button.transform.SetParent(Flow.ExistingHud.transform,false);Place((RectTransform)button.transform,new Vector2(1,1),new Vector2(x,-20),new Vector2(width,36));
            var source=button.GetComponentInChildren<Text>(true);if(source!=null){source.gameObject.SetActive(true);source.text=caption;}
            var label=button.GetComponentInChildren<TMP_Text>(true);if(label!=null){label.transform.SetParent(button.transform,false);label.gameObject.SetActive(true);label.rectTransform.anchorMin=Vector2.zero;label.rectTransform.anchorMax=Vector2.one;label.rectTransform.offsetMin=new Vector2(6,4);label.rectTransform.offsetMax=new Vector2(-6,-4);label.text=caption;}
        }
        private static void Place(RectTransform r,Vector2 anchor,Vector2 position,Vector2 size)
        {r.anchorMin=r.anchorMax=r.pivot=anchor;r.anchoredPosition=position;r.sizeDelta=size;}
        private HudHoverHint restHint;
        private void LateUpdate()
        {
            if(hud==null)return;
            if(shortRest!=null)
            {
                shortRest.gameObject.SetActive(!Flow.Front.Refinement11&&Flow.IsPlaying&&Flow.Session.Mode==PrototypeMode.Exploration&&
                    !Flow.Session.Paused&&!Flow.Session.WorldUiOpen&&!hud.WindowOpen&&!hud.HelpOpen);
                shortRest.interactable=camp.CanShortRest;
                shortRestFill.gameObject.SetActive(camp.Resting);
                if(camp.Resting)shortRestFill.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,210*camp.ShortRestProgress);
                var uses=camp.RestUses;restHint??=HudHoverHint.Attach(shortRest,Flow);restHint.Description=(camp.RestHealing>0?"Recupera "+camp.RestHealing+" PV del héroe.":"Tu salud está completa.")+"\nCoste: "+camp.RestCost+" alimento · "+Mathf.Max(.1f,camp.Rules.ShortRestSeconds).ToString("0.#")+" s.\n"+uses+" descansos según tus raciones. Solo en campamento.";
                shortRestLabel.text=camp.Resting?"Descansando…":!camp.Party.AtCamp?
                    "Solo en campamento":camp.RestHealing==0?"Salud completa":$"Descansar · +{camp.RestHealing} PV";
            }
            var session=Flow.Session;var visible=Flow.IsPlaying&&!session.Paused&&!hud.WindowOpen&&!hud.HelpOpen&&!session.WorldUiOpen&&!dialogue.DialogueOpen;
            var mode=session.Mode;var exploration=mode==PrototypeMode.Exploration;
            if(session.Rules.CoreRefine)guidanceToggle.gameObject.SetActive(visible&&exploration);
            // Existing renderers refresh these rectangles; this is the single opt-in final layout.
            if(header!=null)
            {
                Place(header,new Vector2(0,1),new Vector2(16,-12),new Vector2(1248,64));
                if(session.Rules.CoreRefine)header.gameObject.SetActive(mode!=PrototypeMode.TurnCombat);
            }
            var headPortrait=ProductionUiSkin.Head(session.State.RaceId,session.State.ClassId);
            var hasCleanPortrait=headPortrait!=null;
            foreach(var entry in Flow.Front.Catalog.RacialVariants)if(entry.ClassId==session.State.ClassId&&entry.RaceId==session.State.RaceId&&entry.PortraitArt!=null)hasCleanPortrait=true;
            if(headPortrait!=null){hud.Portrait.texture=headPortrait.texture;hud.Portrait.uvRect=new Rect(0,0,1,1);hud.PortraitAspect.aspectRatio=1;}
            if(portraitFrame!=null)portraitFrame.gameObject.SetActive(showClassPortrait&&hasCleanPortrait);
            if(statusSurface!=null)statusSurface.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,showClassPortrait&&hasCleanPortrait?414:366);
            var portraitPadding=showClassPortrait&&hasCleanPortrait?55:0;
            Place(hud.HeroName.rectTransform,new Vector2(0,1),new Vector2(portraitPadding,-4),new Vector2(350,26));
            var track=(RectTransform)hud.HealthFill.transform.parent;Place(track,new Vector2(0,1),new Vector2(portraitPadding,-36),new Vector2(184,10));
            Place(hud.HealthLabel.rectTransform,new Vector2(0,1),new Vector2(194+portraitPadding,-28),new Vector2(112,26));
            hud.Resources.transform.parent.gameObject.SetActive((session.Chapter01!=null&&(exploration||mode==PrototypeMode.Rts||mode==PrototypeMode.Construction))||(mode==PrototypeMode.Construction&&!session.Rules.CoreRefine)||(exploration&&session.State.Demo!=null&&session.State.Demo.Chapter>=DemoChapter.Settlement));
            if(dock!=null)Place(dock,new Vector2(0,0),new Vector2(16,10),new Vector2(1248,58));
            if(pages!=null)Place(pages,new Vector2(0,0),Vector2.zero,new Vector2(276,40));
            if(back!=null){Place(back,new Vector2(0,0),Vector2.zero,new Vector2(180,38));back.gameObject.SetActive(mode==PrototypeMode.Construction&&!session.Rules.CoreRefine);}
            if(session.LastMessage!=lastNotice){lastNotice=session.LastMessage;notice.text=lastNotice;noticeUntil=Time.unscaledTime+4;}
            noticeRect.anchoredPosition=new Vector2(0,mode==PrototypeMode.Rts?(Flow.Director.Rts.TacticalBattle?178:112):72);
            noticeRect.gameObject.SetActive(visible&&Time.unscaledTime<noticeUntil&&(!session.Rules.CoreRefine||mode==PrototypeMode.Exploration));
            hud.Context.gameObject.SetActive(mode==PrototypeMode.Construction&&!session.Rules.CoreRefine);
            hud.Hint.gameObject.SetActive(false);
            if(!hud.WindowOpen)
            {Place(hud.ActionGrid,new Vector2(.5f,0),new Vector2(0,14),new Vector2(810,40));hud.ActionLayout.cellSize=new Vector2(126,38);}
            hud.Feedback.transform.parent.gameObject.SetActive(false); // Objective/help owns one bounded notice surface.
            var alpha=session.Rules.IntegratedAlpha;
            objectives.gameObject.SetActive(visible&&guidance&&!(session.Rules.CoreRefine&&mode!=PrototypeMode.Exploration)&&!(alpha&&mode==PrototypeMode.TurnCombat&&Flow.Director.Encounter.InGroup));
            if(Time.unscaledTime>=nextRefresh)
            {
                nextRefresh=Time.unscaledTime+.12f;
                var point=visible&&exploration?(alpha?Commands.CurrentInteraction:Commands.RefreshNearby()):null;
                interaction.interactable=point!=null;
                interaction.targetGraphic.raycastTarget=point!=null;
                prompt.text=point==null?"WASD · caminar     Rueda · acercar":
                    (Flow.Front.Typography!=null?"E · "+point.ContextAction+" — ":alpha?"E — "+AlphaVerb(point)+" · ":"E · "+Verb(point)+" — ")+point.DisplayName;
                SetObjective();
            }
            prompts.gameObject.SetActive(visible&&exploration&&(!alpha||Commands.CurrentInteraction!=null));
            markerRect.gameObject.SetActive(visible&&guidance&&((exploration&&(session.Chapter01!=null ? CampaignGuidance.Active(session.State) : session.Rules.FrontierCampaign?contractMarker||FrontierChapter.Step(session.State)!=FrontierStep.Free:
                session.State.Demo==null||session.State.Demo.Chapter<DemoChapter.FreeExploration))||(mode==PrototypeMode.Rts&&Flow.Director.Rts.Preparing&&Flow.Director.Rts.PreparationStep<3)));
            if(markerRect.gameObject.activeSelf)
            {
                var camera=Flow.CameraRig.GetComponent<Camera>();var screen=camera.WorldToScreenPoint(ObjectivePosition+Vector3.up*2.1f);
                var canvas=(Canvas)Flow.ExistingHud.GetComponent<Canvas>();var cr=(RectTransform)canvas.transform;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(cr,screen,canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera,out var local);
                local.x=Mathf.Clamp(local.x,-cr.rect.width*.5f+48,cr.rect.width*.5f-48);local.y=Mathf.Clamp(local.y,-cr.rect.height*.5f+100,cr.rect.height*.5f-190);
                markerRect.anchoredPosition=local;marker.text="+ "+Vector3.Distance(Flow.Director.Hero.transform.position,ObjectivePosition).ToString("0")+" m";
            }
        }
        private void OnDisable(){if(Commands!=null)Commands.ModalOpen=null;if(Flow!=null&&Flow.CameraRig!=null)Flow.CameraRig.ModalOpen=null;if(motor!=null)motor.ModalOpen=null;}
        private static string Verb(InteractionPoint point)=>point.TryGetComponent<WorldInteractable>(out var world)?world.Action:point.FactId==LostCargoQuest.NpcId?"Hablar":point.FactId==LostCargoQuest.CargoId?"Recuperar":point.FactId=="demo-patrol"?"Hablar":point.FactId=="umbral-entry"?"Entrar":point.FactId=="umbral-exit"?"Regresar":point.FactId.StartsWith("portal-")?"Viajar":"Examinar";
        private void SetObjective()
        {
            contractMarker=false;
            var state=Flow.Session.State;var mode=Flow.Session.Mode;var quest=LostCargoQuest.Stage(state);
            ObjectivePosition=quest==CargoQuestStage.Accepted?Cargo.Cargo.transform.position:Cargo.Npc.transform.position;
            if(mode==PrototypeMode.Exploration && Flow.Session.Chapter01 is Chapter01Flow chapter)
            {
                ObjectivePosition=CampaignGuidance.Target(Flow);
                objective.enableAutoSizing=true;objective.fontSizeMin=14;objective.fontSizeMax=17;
                objective.text=CampaignGuidance.CompactObjective(state);
                return;
            }
            if(mode==PrototypeMode.TurnCombat)
            {
                var battle=Flow.Director.Encounter.Battle;
                objective.text=battle==null?"Selecciona tu objetivo.":battle.Phase==TurnPhase.Enemy?"El rival actúa. Observa el resultado.":
                    Flow.Session.Rules.IntegratedAlpha&&state.ClassId=="mage"?
                        (!battle.ActionAvailable?"Tras actuar puedes retroceder.\nClic derecho para moverte · Fin de turno.":"Ataca desde lejos y conserva distancia.\nClic izquierdo para seleccionar al rival."):
                    !battle.ActionAvailable?"Acción realizada · Fin de turno.":!Flow.Director.Encounter.TargetSelected?"Selecciona al rival con clic izquierdo.":"Acércate si hace falta; Atacar o Guardia.\nUna acción por turno.";
            }
            else if(mode==PrototypeMode.Rts)
            {
                var war=Flow.Director.Rts;ObjectivePosition=war.PreparationTarget;
                if(war.TacticalBattle)
                    objective.text=war.TacticalDeployment
                        ? "DEFENSA DEL PASO FRONTERIZO\nReconoce el terreno y despliega tropas.\nConfirma la ofensiva cuando estés listo."
                        : "DEFENSA DEL PASO FRONTERIZO\nDerrota a los defensores para conquistar.\nAlt + clic derecho: avance ofensivo.";
                else objective.text=!war.Preparing?"Combate RTS · Selección y clic derecho.\nSelecciona al héroe para sus acciones.":war.PreparationStep==0?"Preparación segura · Selecciona una o varias tropas.":war.PreparationStep==1?"Shift o arrastre: selecciona varios.\nClic derecho al primer hito; espera llegada.":war.PreparationStep==2?"Reagrupa varias unidades en el segundo hito.\nLas órdenes requieren llegada real.":"Rivales al este · Coloca tus tropas.\nClic derecho sobre un rival inicia el ataque.";
                
            }
            else if(mode==PrototypeMode.Construction)objective.text="Elige un edificio. Clic izq. coloca.\nEsc cancela la colocación.";
            else if(Flow.Session.Rules.FrontierCampaign)
            {
                var step=FrontierChapter.Step(state);
                var inside=Flow.Director.Hero.transform.position.x>65;
                if(step==FrontierStep.Free&&Flow.Session.Rules.IntegratedAlpha&&world.TryContractGuidance(inside,out var contractText,out var contractPosition))
                {
                    objective.text=contractText;
                    ObjectivePosition=contractPosition;
                    contractMarker=true;
                    return;
                }
                ObjectivePosition=world.CampaignTarget(step,inside,ObjectivePosition);
                objective.text=FrontierChapter.Heading(step)+"\n"+(step==FrontierStep.Free&&Flow.Session.Rules.LivingWorld
                    ?"Tablón de la aldea · "+FrontierContracts.OpenCount(state)+" encargos activos"
                    :FrontierChapter.Objective(state,inside));
            }
            else if(quest!=CargoQuestStage.Completed&&(state.Demo==null||state.Demo.Chapter<DemoChapter.Settlement))objective.text="EL CARGAMENTO PERDIDO\n"+LostCargoQuest.Objective(state);
            else if(state.Demo!=null&&state.Demo.Chapter<DemoChapter.Settlement)
            {ObjectivePosition=Flow.Patrol.transform.position;objective.text="LA PATRULLA\nRevisa salud y raciones en Inventario.\nDespués, habla con el capitán.";}
            else
            {ObjectivePosition=new Vector3(9,0,-10);objective.text="CAMPAMENTO\nMenú → Construir: centro, taller y producción.\nDespués: compañeros, mazmorra y culturas.";if(state.Demo!=null&&state.Demo.Chapter==DemoChapter.FreeExploration){markerRect.gameObject.SetActive(false);if(Flow.Session.Rules.WorldExploration)objective.text="EXPLORACIÓN LIBRE\nSendero y ruinas al sur del cruce.\nGrupo, comercio y culturas disponibles.";}}
        }
        private static string AlphaVerb(InteractionPoint point)
        {
            if(point.FactId=="demo-patrol")return "Hablar";
            if(point.FactId=="umbral-cache"||point.FactId==FrontierContracts.Materials)return "Abrir";
            if(point.TryGetComponent<WorldInteractable>(out var item))
            {
                if(item.Kind==WorldInteractionKind.Merchant)return "Comerciar";
                if(item.Kind==WorldInteractionKind.Recruiter)return "Reclutar";
            }
            return Verb(point);
        }
    }
}
