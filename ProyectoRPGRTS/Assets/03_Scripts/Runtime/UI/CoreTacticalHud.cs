using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Aethernia
{
    // One presentation surface for both encounter types. The encounter owns all actions and state.
    [DefaultExecutionOrder(520)]
    public sealed class CoreTacticalHud : MonoBehaviour
    {
        private static readonly string[] commands={"attack","guard","recover","approach","technique","end"};
        private static readonly string[] captions={"Atacar","Guardia","Recuperar","Acercarse","Técnica","Fin de turno"};
        private readonly Button[] actors=new Button[6];
        private readonly Image[] portraits=new Image[6];
        private readonly Image[] teamBars=new Image[6];
        private readonly TacticalInitiativeHint[] initiativeHints=new TacticalInitiativeHint[6];
        private readonly TMP_Text[] actorText=new TMP_Text[6];
        private readonly Button[] actions=new Button[6];
        private readonly TacticalCommandBadge[] badges=new TacticalCommandBadge[6];
        private readonly string[] targetIds=new string[6];
        private DemoFlow flow;
        private RectTransform timeline,dock;
        private TMP_Text state,notice,techniqueLabel,movementSummary;
        private Button exit,gridButton,disengageButton,helpButton;
        private ExplorationUnit lastActive;
        private TMP_Text gridInstruction;
        private TacticalGridView gridView;
        private TacticalCommandBadge disengageHint;
        private float refreshAt,movementNoticeUntil,resultUntil;
        private string movementNotice;
        private bool shown;
        private readonly Queue<string> history=new();
        private bool expanded,aimTechnique,aimAttack;
        public bool Visible=>shown;
        public Button AttackButton=>actions[0];
        public Button EndButton=>actions[5];
        public int VisibleActors { get; private set; }

        public void Configure(DemoFlow owner,DemoWidgets ui)
        {
            flow=owner;
            var parent=flow.ExistingHud.transform;
            timeline=Band(parent,"CORE Iniciativa",792,flow.Session.RecoveryRules?64:52,true,76);
            timeline.anchorMin=timeline.anchorMax=timeline.pivot=new Vector2(0,1);timeline.anchoredPosition=new Vector2(16,-76);
            dock=Band(parent,"CORE Acciones",768,132,false,14);
            ui.Surface(timeline,new Color(.06f,.066f,.065f,.95f)).raycastTarget=false;
            ui.Surface(dock,new Color(.06f,.066f,.065f,.95f)).raycastTarget=false;
            state=ui.Text(dock,"CORE Estado","",12,10,744,23,17);
            state.alignment=TextAlignmentOptions.Center;
            notice=ui.Text(dock,"CORE Resultado","",12,39,622,42,15);
            notice.alignment=TextAlignmentOptions.Center;
            var log=ui.Button(dock,"CORE Registro","Registro",640,43,116,32,()=>{expanded=!expanded;Render();});
            log.GetComponentInChildren<TMP_Text>().fontSize=15;
            for(var i=0;i<actors.Length;i++)
            {
                var slot=i;
                actors[i]=ui.Button(timeline,"CORE Actor "+i,"",8+i*130,5,126,flow.Session.RecoveryRules?54:42,()=>Choose(targetIds[slot]));
                actorText[i]=actors[i].GetComponentInChildren<TMP_Text>();
                actorText[i].fontSize=13;
                if(flow.Front.Typography!=null)
                {
                    var label=actorText[i].rectTransform;
                    label.offsetMin=new Vector2(label.offsetMin.x,1);
                    label.offsetMax=new Vector2(label.offsetMax.x,-1);
                    if(flow.Session.RecoveryRules)
                    {
                        label.offsetMin=new Vector2(38,2);
                        label.offsetMax=new Vector2(-3,-2);
                        actorText[i].alignment=TextAlignmentOptions.MidlineLeft;
                        actorText[i].fontSize=12.5f;
                        portraits[i]=DemoWidgets.Fill(DemoWidgets.Rect(actors[i].transform,"Retrato",5,8,29,38),Color.white,false);
                        portraits[i].preserveAspect=true;
                        teamBars[i]=DemoWidgets.Fill(DemoWidgets.Rect(actors[i].transform,"Equipo",2,1,122,3),Color.white,false);
                        initiativeHints[i]=actors[i].gameObject.AddComponent<TacticalInitiativeHint>();
                    }
                }
            }
            for(var i=0;i<actions.Length;i++)
            {
                var id=commands[i];
                actions[i]=ui.Button(dock,"CORE "+id,captions[i],216+i*110,64,104,56,()=>Execute(id));
                actions[i].GetComponentInChildren<TMP_Text>().fontSize=15;
                if(flow.Front.Typography!=null)badges[i]=TacticalCommandBadge.Attach(actions[i],id);
            }
            techniqueLabel=actions[4].GetComponentInChildren<TMP_Text>();
            exit=ui.Button(dock,"CORE Retirada","Retirada",210,84,344,38,LeaveDefeat);
            if(flow.Front.Typography!=null)
            {
                var encounter=flow.Director.Encounter;
                gridButton=ui.Button(dock,"Cuadrícula","Activar cuadrícula",12,-44,168,36,()=>{encounter.EnableGrid();Render();});
                disengageButton=ui.Button(dock,"Destrabarse","Destrabarse",186,-44,146,36,()=>{encounter.GridDisengage();Render();});
                disengageHint=TacticalCommandBadge.Attach(disengageButton,"approach");
                gridInstruction=ui.Text(dock,"Ruta táctica","",344,-42,412,32,16);
                if(flow.Session.RecoveryRules)
                {
                    ui.Surface(DemoWidgets.Rect(dock,"Banda de movimiento",337,-45,421,35),new Color(.1f,.085f,.065f,.95f)).raycastTarget=false;
                    gridInstruction.transform.SetAsLastSibling();
                    for(var i=0;i<actions.Length;i++)
                    {
                        var accent=DemoWidgets.Fill(DemoWidgets.Rect(actions[i].transform,"Borde de acción",5,34,94,2),
                            i==5?new Color(.83f,.65f,.35f):i==2?new Color(.42f,.66f,.52f):new Color(.51f,.46f,.37f),false);
                        accent.transform.SetAsLastSibling();
                    }
                }
                foreach(var b in new[]{gridButton,disengageButton}){var t=b.GetComponentInChildren<TMP_Text>();t.enableAutoSizing=true;t.fontSizeMin=13;t.fontSizeMax=16;}
                gridView=DemoWidgets.Stretch(parent,"Casillas de movimiento").gameObject.AddComponent<TacticalGridView>();
                gridView.transform.SetAsFirstSibling();
                gridView.Configure(encounter,flow.CameraRig.GetComponent<Camera>(),gridInstruction);
                gridView.gameObject.SetActive(false);
            }
            dock.sizeDelta=new Vector2(900,132);
            state.rectTransform.anchoredPosition=new Vector2(16,-12);state.rectTransform.sizeDelta=new Vector2(182,50);state.alignment=TextAlignmentOptions.MidlineLeft;
            notice.rectTransform.anchoredPosition=new Vector2(216,-8);notice.rectTransform.sizeDelta=new Vector2(532,44);notice.alignment=TextAlignmentOptions.MidlineLeft;
            var logRect=(RectTransform)log.transform;logRect.anchoredPosition=new Vector2(770,-12);logRect.sizeDelta=new Vector2(112,32);
            movementSummary=ui.Text(dock,"Movement and action budget","",16,72,182,48,16);
            DemoWidgets.Fill(DemoWidgets.Rect(dock,"Budget divider",202,12,1,108),new Color(.55f,.45f,.27f,.6f),false);
            foreach(var a in actions){var t=a.GetComponentInChildren<TMP_Text>();t.enableAutoSizing=true;t.fontSizeMin=13;t.fontSizeMax=15;}
            if(gridButton!=null){((RectTransform)gridButton.transform).anchoredPosition=new Vector2(216,44);((RectTransform)disengageButton.transform).anchoredPosition=new Vector2(394,44);gridInstruction.rectTransform.anchoredPosition=new Vector2(552,42);gridInstruction.rectTransform.sizeDelta=new Vector2(330,32);var band=dock.Find("Banda de movimiento") as RectTransform;if(band!=null){band.anchoredPosition=new Vector2(546,45);band.sizeDelta=new Vector2(338,35);}}
            if(flow.Front.Refinement11){helpButton=ui.Button(dock,"Auxiliar","Auxiliar",216,-44,168,36,()=>{flow.Director.Encounter.HelpAlly();Render();});HudHoverHint.Attach(helpButton,flow).Description="Acción adicional · 2 m · levanta a un aliado con 1 PV. Una ayuda por aliado y encuentro; tres rondas para auxiliar.";}
            flow.Director.Encounter.ActionResolved+=Record;
            flow.Director.Encounter.GroupActionResolved+=Record;
            flow.Session.Message+=RefreshMessage;
            timeline.gameObject.SetActive(false);
            dock.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if(flow==null)return;
            flow.Director.Encounter.ActionResolved-=Record;
            flow.Director.Encounter.GroupActionResolved-=Record;
            flow.Session.Message-=RefreshMessage;
        }

        private static RectTransform Band(Transform parent,string name,int width,int height,bool top,int inset)
        {
            var rect=DemoWidgets.Rect(parent,name,0,0,width,height);
            rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,top?1:0);
            rect.anchoredPosition=new Vector2(0,top?-inset:inset);
            return rect;
        }

        private void LateUpdate()
        {
            if(flow==null)return;
            var view=flow.ExistingHud.CompactView;
            var active=flow.IsPlaying&&flow.Session.Mode==PrototypeMode.TurnCombat&&!flow.Session.Paused&&
                !flow.Session.WorldUiOpen&&!view.WindowOpen&&!view.HelpOpen;
            if(active!=shown)
            {
                shown=active;
                timeline.gameObject.SetActive(shown);
                dock.gameObject.SetActive(shown);
                if(!shown&&flow.Session.Mode!=PrototypeMode.TurnCombat){history.Clear();expanded=false;aimTechnique=false;aimAttack=false;movementNoticeUntil=0;resultUntil=0;}
                refreshAt=0;
            }
            if(shown&&flow.Front.Refinement11&&lastActive!=flow.Director.Encounter.ActiveTacticalUnit){lastActive=flow.Director.Encounter.ActiveTacticalUnit;flow.Director.Encounter.CancelMovementSelection();aimAttack=aimTechnique=false;}
            if(helpButton!=null){helpButton.gameObject.SetActive(shown&&flow.Director.Encounter.InGroup);helpButton.interactable=flow.Director.Encounter.HelpTarget!=null;}
            if(shown&&UiEscapeRouter.LegacyPressed)
            {
                if(flow.Front.Refinement11&&!flow.Director.Encounter.GridEnabled&&!aimAttack&&!aimTechnique){flow.Front.ShowPause();return;}flow.Director.Encounter.CancelMovementSelection();flow.Director.Encounter.ClearCoreTarget();
                aimTechnique=false;aimAttack=false;
                refreshAt=0;
            }
            if(gridView!=null)
                {
                gridView.AimTechnique=aimTechnique;
                gridView.AimAttack=aimAttack;
                gridView.gameObject.SetActive(shown&&(flow.Session.RecoveryRules||flow.Director.Encounter.GridEnabled));
            }
            if(shown&&Time.unscaledTime>=refreshAt){refreshAt=Time.unscaledTime+.10f;Render();}
        }

        private void Execute(string id)
        {
            if(!shown||flow.Session.Mode!=PrototypeMode.TurnCombat||flow.Session.Paused||flow.Session.WorldUiOpen)return;
            if(flow.Front.Refinement11){if(id=="approach"){aimTechnique=aimAttack=false;flow.Director.Encounter.EnableGrid();Render();return;}flow.Director.Encounter.CancelMovementSelection();}
            if(id=="attack"&&flow.Session.RecoveryRules&&!aimAttack&&!flow.Director.Encounter.HasCoreTarget)
            {
                aimTechnique=false;aimAttack=true;
                Render();
                return;
            }
            if(id=="technique"&&!aimTechnique)
            {
                aimAttack=false;aimTechnique=true;
                Render();
                return;
            }
            aimTechnique=false;aimAttack=false;
            flow.Director.Execute(id);
            if(shown&&flow.Session.Mode==PrototypeMode.TurnCombat)Render();
        }

        private void LeaveDefeat()
        {
            if(flow.Director.Encounter.InGroup)
                FindAnyObjectByType<DungeonExpedition>()?.Retreat();
            else if(!flow.Continue(flow.SlotPath))
                flow.Session.Say("El último guardado no se pudo abrir.");
        }

        private void Choose(string id)
        {
            if(!shown||flow.Session.Mode!=PrototypeMode.TurnCombat||flow.Session.WorldUiOpen||id==null)return;
            var encounter=flow.Director.Encounter;
            if(id=="active-unit"){if(encounter.SelectActiveUnit())flow.CameraRig.FocusOn(encounter.ActiveTacticalUnit.transform.position);}
            else if(encounter.InGroup)encounter.SelectGroupTarget(id);
            else if(encounter.Enemy!=null)encounter.TrySelect(encounter.Enemy.GetComponentInChildren<Collider>());
            Render();
        }

        private void RefreshMessage(string message)
        {
            refreshAt=0;
            if(flow.Session.Mode!=PrototypeMode.TurnCombat||!message.StartsWith("Destino inaccesible"))return;
            movementNotice=message;
            movementNoticeUntil=Time.unscaledTime+3;
        }

        private void Record(CombatFeedback feedback)
        {
            var result=feedback.Result;
            var who=result.IsOpportunity?"Oportunidad":result.Actor==CombatSide.Player?"Aliado":"Rival";
            string entry;
            if(result.Roll>0)
            {
                var roll=result.Defense>0?$"{result.Roll} {result.Modifier:+0;-0;+0} = {result.Roll+result.Modifier} contra {result.Defense}":result.Roll.ToString();
                entry=who+" · "+roll+" · "+(result.Hit?"Impacto -"+result.Damage+" PV":"Fallo");
            }
            else entry=who+" · "+(result.Healing>0?"Recupera "+result.Healing+" PV":result.Kind==CombatActionKind.Guard?"Guardia":"Espera");
            while(history.Count>=4)history.Dequeue();
            history.Enqueue(entry);
            movementNoticeUntil=0;
            resultUntil=Time.unscaledTime+2.5f;
        }

        private void Render()
        {
            var encounter=flow.Director.Encounter;
            var battle=encounter.Battle;
            var group=encounter.Group;
            if(group==null&&battle==null)return;
            var finished=group?.Finished??battle.Finished;
            var allied=group!=null?!group.Current.Hostile:battle.Phase==TurnPhase.Player;
            var ready=encounter.CanUseCoreCommands;
            var action=group?.ActionAvailable??battle.ActionAvailable;
            var movement=group?.MovementRemaining??battle.MovementRemaining;
            var round=group?.Round??battle.Round;
            var profile=group?.Current.Profile??flow.Session.HeroProfile;
            var skill=profile.Combat;
            var recover=group!=null?!group.Current.Recovered&&group.Current.Health<profile.Health:!battle.RecoveryUsed&&battle.HeroHealth<profile.Health;
            var attackReason=encounter.CoreTargetStatus(false);
            var techniqueReason=encounter.CoreTargetStatus(true);
            var techniqueAvailable=ready&&action&&(group==null||group.Current.Hero)&&
                skill?.TechniqueUnlocked==true&&encounter.TechniqueFocus>=skill.TechniqueCost;
            if(!techniqueAvailable)aimTechnique=false;
            var activeName=group?.Current.Title??(allied?flow.Session.State.Name:"Merodeador");
            var won=group?.Won??battle.Won;
            if(gridButton!=null)
            {
                gridButton.gameObject.SetActive(!finished);
                gridButton.interactable=ready&&!encounter.GridEnabled;
                gridButton.GetComponentInChildren<TMP_Text>().text=encounter.GridEnabled?"Cuadrícula activa":"Activar cuadrícula";
                disengageButton.gameObject.SetActive(!finished&&encounter.GridEnabled);
                disengageButton.interactable=ready&&encounter.GridActionAvailable;
                disengageButton.GetComponentInChildren<TMP_Text>().text=encounter.GridDisengaged?"Retirada segura":"Destrabarse";
                gridInstruction.gameObject.SetActive(!finished&&(flow.Session.RecoveryRules||encounter.GridEnabled));if(flow.Front.Refinement11&&dock.Find("Banda de movimiento")!=null)dock.Find("Banda de movimiento").gameObject.SetActive(!finished&&encounter.GridEnabled);
            }
            if(!ready||!action)aimAttack=false;
            if(activeName.Length>21)activeName=activeName.Substring(0,19)+"…";
            var health=group?.Current.Health??(allied?battle.HeroHealth:battle.EnemyHealth);
            var resource=allied&&skill?.TechniqueUnlocked==true?$" · Foco {encounter.TechniqueFocus}/{skill.FocusCapacity}":"";
            var healthInfo=allied?$" · {health}/{profile.Health} PV":$" · {health} PV";
            var guarding=allied&&(group?.Current.Guarding??battle.Guarding)?" · Guardia":"";
            state.text=finished?(won?"Victoria":"Derrota"):
                $"Ronda {round} · {activeName} · {(action?"1 acción":"sin acción")} · {movement:0.#} m"+
                (badges[0]!=null?healthInfo+resource+guarding:"");
            if(flow.Session.RecoveryRules&&!finished)
                state.text=$"{round} · {activeName} · {health} PV · {(action?"1 acción":"Sin acción")} · {TurnEncounter.TacticalTurnMovement-movement:0.#}/{TurnEncounter.TacticalTurnMovement} m usados · {movement:0.#} m libres";
            if(movementSummary!=null){state.text=finished?(won?"VICTORIA":"DERROTA"):activeName+"\n"+health+"/"+profile.Health+" PV · Ronda "+round;movementSummary.text=finished?"Encuentro resuelto":movement.ToString("0.#")+" m disponibles\n"+(action?"Acción disponible":"Acción gastada");}
            var last=history.Count==0?"":history.Last();
            TacticalInitiativeHint hovered=null;
            foreach(var hint in initiativeHints)
                if(hint!=null&&hint.Focused){hovered=hint;break;}
            if(hovered!=null)notice.text=hovered.Description;
            else if(expanded)notice.text=string.Join("\n",history.TakeLast(2));
            else if(finished)notice.text=!won&&group==null?"Puedes volver al último guardado y reintentar.":flow.Session.LastMessage;
            else if(aimTechnique)
            {
                var requirement=techniqueReason??"Objetivo válido. Pulsa Confirmar.";
                notice.text=$"{skill.TechniqueTitle} · 1 acción · {skill.TechniqueCost} foco · {skill.TechniqueRange:0.#} m\n{requirement}";
            }
            else if(aimAttack)notice.text=$"Ataque básico · 1 acción · {profile.Range:0.#} m\n"+(attackReason??"Objetivo válido. Pulsa Atacar para confirmar.");
            else if(encounter.GridDisengaged&&allied&&Time.unscaledTime>=resultUntil)notice.text="Retirada segura · puedes moverte sin ataques de oportunidad este turno.";
            else if(Time.unscaledTime<movementNoticeUntil)notice.text=movementNotice;
            else if(!allied)notice.text="Turno rival · "+last;
            else if(!action||Time.unscaledTime<resultUntil)notice.text=last;
            else if(attackReason!=null)notice.text=attackReason;
            else notice.text=encounter.CoreTargetSummary;
            actions[0].interactable=ready&&action&&(attackReason==null||(flow.Session.RecoveryRules&&!aimAttack&&!encounter.HasCoreTarget));
            actions[1].interactable=ready&&action;
            actions[2].interactable=ready&&action&&recover;
            actions[3].interactable=ready&&movement>.05f&&(flow.Front.Refinement11||encounter.HasCoreTarget);if(flow.Front.Refinement11){actions[3].GetComponentInChildren<TMP_Text>().text="Mover";gridButton.gameObject.SetActive(false);}
            actions[4].interactable=techniqueAvailable&&(!aimTechnique||techniqueReason==null);
            actions[5].interactable=ready;
            if(badges[0]!=null&&!finished)
            {
                var wait=!allied?"Turno del rival":!ready?"Espera a que termine el movimiento":!action?"Ya usaste la acción":null;
                string Hint(string details,string reason=null)=>details+(reason==null?"":"\n"+reason);
                badges[0].Hint=Hint($"Ataque · 1 acción · {profile.Range:0.#} m",wait??attackReason);
                badges[1].Hint=Hint($"Guardia · 1 acción · reduce {HeroActionRules.GuardReduction(profile)} de daño",wait);
                badges[2].Hint=Hint("Recupera hasta 4 PV · 1 acción · una vez por combate",wait??(!recover?"Salud completa o recuperación ya usada":null));
                badges[3].Hint=Hint($"Mover · usa movimiento (quedan {movement:0.#} m)",!allied||!ready?wait:movement<=.05f?"Sin movimiento":!encounter.HasCoreTarget?"Selecciona un objetivo":null);
                badges[4].Hint=Hint(skill?.TechniqueUnlocked==true?$"{skill.TechniqueTitle} · 1 acción · {skill.TechniqueCost} foco · {skill.TechniqueRange:0.#} m":"Técnica del héroe · disponible desde nivel 2",
                    wait??(group!=null&&!group.Current.Hero?"Solo el héroe":skill?.TechniqueUnlocked!=true?"Técnica bloqueada":encounter.TechniqueFocus<skill.TechniqueCost?"Foco insuficiente":techniqueReason));
                badges[5].Hint=Hint("Finaliza el turno y cede el control al siguiente combatiente",!ready?wait:null);
                var badge=System.Array.Find(badges,b=>b!=null&&b.Focused);
                if(badge!=null&&!expanded)notice.text=badge.Hint;
                if(disengageHint!=null&&disengageHint.Focused&&!expanded)
                    notice.text="Destrabarse · 1 acción · evita reacciones al moverte este turno."+
                        (!disengageButton.interactable?"\n"+(wait??"Retirada segura ya activa"):"");
            }
            if(aimTechnique)techniqueLabel.text="Confirmar";
            else if(group!=null&&!group.Current.Hero)techniqueLabel.text="Solo héroe";
            else techniqueLabel.text=skill?.TechniqueUnlocked==true?(flow.Front.Refinement11?skill.TechniqueTitle:"Técnica "+encounter.TechniqueFocus):"Técnica Nv2";
            foreach(var button in actions)button.gameObject.SetActive(!finished);
            exit.gameObject.SetActive(finished&&!won);
            if(finished&&!won)exit.GetComponentInChildren<TMP_Text>().text=group==null?"Volver al último guardado":"Retirada al campamento";
            if(group!=null)
            {
                for(var i=0;i<group.Members.Count;i++)
                {
                    var actor=group.Members[i];
                    var title=actor.Hostile?actor.Title.Replace(" del Umbral",""):actor.Title;if(group.RescueRules&&actor.Health<=0&&!actor.Hostile)title+=" · "+(actor.Life==TacticalLifeState.Dead?"MUERTO":"DERRIBADO");
                    Row(i,title,actor.Initiative,actor.Health,actor.Profile.Health,actor.Hostile,actor==group.Current,actor.Id==encounter.GroupTarget,actor.Id,actor.Profile.Id,actor.Guarding);
                }
                VisibleActors=group.Members.Count;
            }
            else
            {
                var heroFirst=battle.HeroInitiative>=battle.EnemyInitiative;
                Row(heroFirst?0:1,flow.Session.State.Name,battle.HeroInitiative,battle.HeroHealth,flow.Session.HeroProfile.Health,false,allied,false,"active-unit",flow.Session.State.ClassId,battle.Guarding);
                Row(heroFirst?1:0,"Merodeador",battle.EnemyInitiative,battle.EnemyHealth,18,true,!allied,encounter.TargetSelected,"solo",null,false);
                VisibleActors=2;
            }
            for(var i=VisibleActors;i<actors.Length;i++)actors[i].gameObject.SetActive(false);
            timeline.sizeDelta=new Vector2(12+130*VisibleActors,flow.Session.RecoveryRules?64:52);
        }

        private void Row(int index,string title,int initiative,int health,int maxHealth,bool hostile,bool active,bool selected,string id,string classId,bool guarding)
        {
            var button=actors[index];button.gameObject.SetActive(true);
            targetIds[index]=hostile?id:null;
            button.interactable=hostile&&health>0;
            var caption=title.Length>13?title.Substring(0,10)+"...":title;
            var valid=aimTechnique&&hostile&&health>0&&flow.Director.Encounter.CoreTargetStatus(true,id)==null;
            var marker=active?"> ":selected?"* ":valid?"+ ":"";
            actorText[index].text=marker+caption+"\n"+(hostile?"R":"A")+" · "+health+" PV · I"+initiative;
            if(initiativeHints[index]!=null)
            {
                var team=hostile?new Color(.70f,.30f,.24f):new Color(.32f,.59f,.55f);
                var companion=flow.Session.State.Companions.FirstOrDefault(c=>c.Id==id);
                var party=flow.GetComponent<PartyWorld>();
                var portraitClass=companion!=null?party?.Roles.Find(companion.Role)?.VisualClass:classId;
                var portraitRace=companion!=null?companion.RaceId:flow.Session.State.RaceId;
                var art=hostile||portraitClass==null?null:ProductionUiSkin.Head(portraitRace,portraitClass)??flow.Front.Presentation?.Find(portraitClass)?.Portrait;
                portraits[index].sprite=art??TacticalCommandBadge.Icon(hostile?"attack":"guard");
                portraits[index].color=health<=0?new Color(.52f,.51f,.50f):art!=null?Color.white:team;
                teamBars[index].color=active?new Color(.95f,.71f,.36f):health<=0?new Color(.35f,.34f,.33f):team;
                actorText[index].text=$"{index+1}. {caption}\n"+(health<=0?"Fuera de combate":$"{health}/{maxHealth} PV");
                initiativeHints[index].Description=$"{title} · {(hostile?"Rival":"Aliado")} · Iniciativa {initiative}\n"+
                    (health<=0?"Fuera de combate":$"{health}/{maxHealth} PV"+(active?" · Turno activo":"")+(guarding?" · Guardia":""));
            }
            actorText[index].color=active?new Color(1,.81f,.44f):valid?new Color(.7f,.91f,1):hostile?new Color(.98f,.74f,.66f):new Color(.79f,.89f,.84f);
        }
    }
}
