using System;using System.Linq;using TMPro;using UnityEngine;using UnityEngine.InputSystem;
namespace Aethernia
{
    [DefaultExecutionOrder(700)] public sealed class AdventurerGuideView:MonoBehaviour
    {
        GuidedIntroduction guide;DemoFlow flow;DemoWidgets ui;RectTransform box,highlight,keyFrame;CanvasGroup fade;TMP_Text heading,body,progress,key,worldCue,controlCue,success;UnityEngine.UI.Button pathButton;UnityEngine.UI.Image[] borders;GameObject settings;TMP_Text settingsText;float changed,successUntil,nextFind;int review;UnityEngine.UI.Button target;
        readonly Vector3[] corners=new Vector3[4];public bool SettingsOpen=>settings!=null&&settings.activeSelf;public bool Visible=>box!=null&&box.gameObject.activeSelf;
        public void Configure(GuidedIntroduction source,DemoWidgets widgets)
        {
            guide=source;flow=guide.Flow;ui=widgets;box=DemoWidgets.Rect(flow.ExistingHud.transform,"Adventurer Guide",16,174,346,184);
            ui.Surface(box,new Color(.047f,.041f,.032f,.96f));Aethernia21Skin.Apply(box);fade=box.gameObject.AddComponent<CanvasGroup>();
            progress=ui.Text(box,"Guide progress","",14,10,310,20,12);heading=ui.Text(box,"Guide title","",14,31,318,34,18,TypographyRole.Heading);heading.color=ui.Gold;
            body=ui.Text(box,"Guide instruction","",14,69,318,62,15);body.enableAutoSizing=true;body.fontSizeMin=13;body.fontSizeMax=15;
            keyFrame=DemoWidgets.Rect(box,"Animated key",14,137,104,32);key=ui.Text(keyFrame,"Actual control","",5,4,94,25,13);key.alignment=TextAlignmentOptions.Center;key.enableAutoSizing=true;key.fontSizeMin=10;key.fontSizeMax=13;key.textWrappingMode=TextWrappingModes.NoWrap;
            pathButton=ui.Button(box,"Follow objective","Mostrar camino",104,137,114,32,guide.TogglePath);ui.Button(box,"Skip lesson","Omitir",224,137,64,32,guide.SkipCurrent);ui.Button(box,"Guide settings","···",294,137,38,32,OpenSettings);
            highlight=DemoWidgets.Rect(flow.ExistingHud.transform,"Learning control highlight",0,0,1,1);var mark=DemoWidgets.Fill(highlight,new Color(1,.74f,.23f,.07f),false);mark.raycastTarget=false;var outline=highlight.gameObject.AddComponent<UnityEngine.UI.Outline>();outline.effectColor=ui.Gold;outline.effectDistance=new Vector2(3,-3);outline.enabled=false;CreateBorders();highlight.gameObject.SetActive(false);
            var help=(RectTransform)flow.ExistingHud.CompactView.HelpPanel.transform;
            var b=ui.Button(help,"Adventurer Guide help","Guía del aventurero",0,0,218,30,OpenSettings);var rt=(RectTransform)b.transform;rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(0,0);rt.anchoredPosition=new Vector2(14,10);
            controlCue=ui.Text(flow.ExistingHud.transform,"Learning control arrow","↓",0,0,40,40,27);controlCue.color=ui.Gold;controlCue.alignment=TextAlignmentOptions.Center;controlCue.raycastTarget=false;controlCue.gameObject.SetActive(false);worldCue=ui.Text(flow.ExistingHud.transform,"Learning world indicator","↓",0,0,56,60,38,TypographyRole.Heading);worldCue.color=ui.Gold;worldCue.alignment=TextAlignmentOptions.Center;worldCue.raycastTarget=false;worldCue.gameObject.SetActive(false);success=ui.Text(flow.ExistingHud.transform,"Learning success toast","",16,380,346,25,13);success.color=ui.Gold;success.raycastTarget=false;success.gameObject.SetActive(false);
            BuildSettings();foreach(var tutorialButton in box.GetComponentsInChildren<UnityEngine.UI.Button>(true).Concat(settings.GetComponentsInChildren<UnityEngine.UI.Button>(true))){var label=tutorialButton.GetComponentInChildren<TMP_Text>();if(label==null)continue;label.fontSize=14;label.enableAutoSizing=true;label.fontSizeMin=10;label.fontSizeMax=14;label.textWrappingMode=TextWrappingModes.NoWrap;label.margin=new Vector4(2,0,2,0);}Hide();
        }
        void CreateBorders()
        {
            borders=new UnityEngine.UI.Image[4];
            for(int i=0;i<4;i++){
                var r=new GameObject("Guide border "+i,typeof(RectTransform),typeof(UnityEngine.UI.Image)).GetComponent<RectTransform>();r.SetParent(highlight,false);
                if(i<2){float y=i==0?1:0;r.anchorMin=new Vector2(0,y);r.anchorMax=new Vector2(1,y);r.pivot=new Vector2(.5f,y);r.sizeDelta=new Vector2(0,3);}
                else{float x=i==2?0:1;r.anchorMin=new Vector2(x,0);r.anchorMax=new Vector2(x,1);r.pivot=new Vector2(x,.5f);r.sizeDelta=new Vector2(3,0);}
                r.anchoredPosition=Vector2.zero;var image=r.GetComponent<UnityEngine.UI.Image>();image.color=ui.Gold;image.raycastTarget=false;borders[i]=image;
            }
        }
        void BuildSettings()
        {
            var r=DemoWidgets.Rect(flow.ExistingHud.transform,"Learning settings",0,0,560,414);r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=Vector2.zero;settings=r.gameObject;ui.Surface(r,new Color(.04f,.038f,.03f,.99f));Aethernia21Skin.Apply(r);
            ui.Text(r,"Title","GUÍA DEL AVENTURERO",18,14,490,36,25,TypographyRole.Heading).color=ui.Gold;
            ui.Button(r,"Close guide settings","×",510,14,32,30,CloseSettings);
            settingsText=ui.Text(r,"Lessons and options","",18,62,524,146,17);
            ui.Button(r,"Review previous","←",18,214,48,34,()=>{review=(review+TutorialLessons.All.Length-1)%TutorialLessons.All.Length;RefreshSettings();});
            ui.Button(r,"Review lesson","Repasar lección",74,214,294,34,()=>{flow.ExistingHud.ClosePanels();guide.Review(TutorialLessons.All[review].Id);});
            ui.Button(r,"Review next","→",376,214,48,34,()=>{review=(review+1)%TutorialLessons.All.Length;RefreshSettings();});
            ui.Button(r,"Replay all lessons","Repasar todo",432,214,110,34,()=>{flow.ExistingHud.ClosePanels();guide.Replay();});
            ui.Button(r,"Tutorial mode","Cambiar modo",18,260,252,36,()=>{guide.SetPreference("mode",(guide.Mode+1)%3);RefreshSettings();});
            ui.Button(r,"Trail preference","Sendero sí/no",288,260,252,36,()=>{guide.SetPreference("trail",guide.TrailEnabled?0:1);RefreshSettings();});
            ui.Button(r,"Trail brightness","Brillo del sendero",18,306,252,36,()=>{guide.SetPreference("glow",guide.Glow>=.99f?25:guide.Glow>=.49f?100:50);RefreshSettings();});
            ui.Button(r,"Dice speed","Dados rápidos/detallados",288,306,252,36,()=>{guide.SetPreference("dice",guide.FastDice?0:1);RefreshSettings();});
            ui.Button(r,"Skip entire tutorial","Desactivar tutorial",18,354,252,36,()=>{guide.Skip();CloseSettings();});
            ui.Button(r,"Follow active objective","Seguir objetivo actual",288,354,252,36,()=>{guide.FollowObjective();CloseSettings();});settings.SetActive(false);
        }
        void RefreshSettings(){var l=TutorialLessons.All[review];settingsText.text=$"Modo: {(guide.Mode==2?"desactivado":guide.Mode==1?"reducido":"completo")} · Sendero: {(guide.TrailEnabled?"sí":"no")} · Brillo: {guide.Glow:P0}\nDados: {(guide.FastDice?"rápidos":"detallados")}\n\n{review+1}/{TutorialLessons.All.Length} · {l.Title}\n{l.Instruction}";}
        public void OpenSettings(){flow.ExistingHud.ClosePanels();flow.GetComponent<WorldExploration>()?.Close();settings.SetActive(true);flow.Session.WorldUiOpen=true;RefreshSettings();}
        public void CloseSettings(){if(settings==null||!settings.activeSelf)return;settings.SetActive(false);flow.Session.WorldUiOpen=false;}
        public void ChangeLesson(){changed=Time.unscaledTime;target=null;nextFind=0;}
        public void Success(){success.text="Listo · "+(guide.CurrentLesson?.Title??"Acción")+" · completado";successUntil=Time.unscaledTime+1;flow.Front.Audio?.Play(FeedbackSound.Select,Vector3.zero,true);}
        public void Hide(){if(box!=null)box.gameObject.SetActive(false);if(highlight!=null)highlight.gameObject.SetActive(false);if(worldCue!=null)worldCue.gameObject.SetActive(false);if(controlCue!=null)controlCue.gameObject.SetActive(false);}
        public void Draw(TutorialLesson lesson,int completed,int total,bool reduced,bool stuck)
        {
            if(settings.activeSelf){Hide();return;}box.gameObject.SetActive(true);bool construction=flow.Session.Mode==PrototypeMode.Construction;bool modal=flow.ExistingHud.CompactView.WindowOpen&&!construction;
            box.anchorMin=box.anchorMax=box.pivot=modal?new Vector2(1,0):new Vector2(0,1);box.anchoredPosition=modal?new Vector2(-16,8):new Vector2(16,-174);box.sizeDelta=modal?new Vector2(880,112):new Vector2(346,184);
            progress.rectTransform.anchoredPosition=new Vector2(14,-(modal?8:10));heading.rectTransform.anchoredPosition=new Vector2(14,-(modal?28:31));
            body.rectTransform.anchoredPosition=modal?new Vector2(348,-12):new Vector2(14,-69);body.rectTransform.sizeDelta=modal?new Vector2(516,80):new Vector2(318,62);
            keyFrame.anchoredPosition=new Vector2(14,-(modal?72:137));foreach(var name in new[]{"Follow objective","Skip lesson","Guide settings"}){var child=(RectTransform)box.Find(name);child.anchoredPosition=new Vector2(child.anchoredPosition.x,-(modal?72:137));}
            fade.alpha=Mathf.Clamp01((Time.unscaledTime-changed)*5);heading.text=lesson.Title;pathButton.GetComponentInChildren<TMP_Text>().text=guide.TrailEnabled?"Ocultar camino":"Mostrar camino";body.text=lesson.Instruction;if(lesson.Id=="technique")body.text="Usa "+flow.Session.HeroProfile.Combat.TechniqueTitle+" desde tu barra; revisa alcance y foco.";
            progress.text=$"GUÍA DEL AVENTURERO · {completed}/{total}"+(guide.Replaying?" · REPASO":"")+(stuck?" · ¿Necesitas el sendero?":"");
            key.text=Hint(lesson.Control);keyFrame.localScale=Vector3.one*(1+.035f*Mathf.Sin(Time.unscaledTime*3));body.gameObject.SetActive(!reduced||stuck);
            if(Time.unscaledTime>=nextFind){nextFind=Time.unscaledTime+.2f;target=FindControl(lesson.Control);}
            if(target!=null&&target.gameObject.activeInHierarchy&&target.interactable){var rect=(RectTransform)target.transform;rect.GetWorldCorners(corners);var parent=(RectTransform)highlight.parent;var a=parent.InverseTransformPoint(corners[0]);var b=parent.InverseTransformPoint(corners[2]);highlight.anchorMin=highlight.anchorMax=highlight.pivot=Vector2.zero;highlight.anchoredPosition=(Vector2)a-parent.rect.min-Vector2.one*3;highlight.sizeDelta=(Vector2)(b-a)+Vector2.one*6;highlight.gameObject.SetActive(true);highlight.SetAsLastSibling();foreach(var border in borders)border.color=new Color(ui.Gold.r,ui.Gold.g,ui.Gold.b,.65f+.3f*Mathf.Sin(Time.unscaledTime*4));var arrow=controlCue.rectTransform;arrow.anchorMin=arrow.anchorMax=arrow.pivot=Vector2.zero;arrow.anchoredPosition=highlight.anchoredPosition+new Vector2(highlight.sizeDelta.x*.5f-20,highlight.sizeDelta.y+4+4*Mathf.Sin(Time.unscaledTime*3));controlCue.gameObject.SetActive(true);arrow.SetAsLastSibling();}else{highlight.gameObject.SetActive(false);controlCue.gameObject.SetActive(false);}

        }
        string Hint(string control)
        {
            if(control=="interact")return UnityEngine.Object.FindAnyObjectByType<PlayerCommands>()?.InteractInput?.GetBindingDisplayString()??"Interactuar";
            if(control=="move")return "W A S D";if(control=="camera")return "Rueda";if(control=="place")return "Clic izq. / Esc";
            return control switch{"ration"=>"Consumir","unit-select"=>"Tu retrato","enemy-select"=>"Elegir rival","building-select"=>"Seleccionar","build-category"=>"Categoría","blueprint"=>"Plano","build"=>"B · Construir","economy"=>"Automática","bonus"=>"Auxiliar","dice"=>"D20 real","log"=>"Registro","inventory"=>"I · Inventario","journal"=>"Registro","map"=>"M · Mapa","move-grid"=>"Mover + clic der.","attack"=>"Atacar","guard"=>"Guardia","technique"=>"Técnica","end-turn"=>"Fin de turno","party"=>"Compañeros","workers"=>"+ Trabajador","rts-select"=>"Arrastra / Grupo","rts-move"=>"Clic derecho","rts-attack"=>"Clic en enemigo",_=>"Control real"};
        }
        UnityEngine.UI.Button FindControl(string control)
        {
            var all=flow.ExistingHud.GetComponentsInChildren<UnityEngine.UI.Button>(true).Where(b=>b.gameObject.activeInHierarchy&&!b.transform.IsChildOf(box)&&!b.transform.IsChildOf(settings.transform));
            UnityEngine.UI.Button Named(string name)=>all.FirstOrDefault(b=>b.name==name);
            var bag=flow.GetComponent<ProgressionInventoryView>();var kingdom=flow.GetComponent<KingdomPanel>();
            if(control=="ration")return bag!=null&&bag.SelectedId=="ration"&&bag.Controls.TryGetValue("use",out var use)?use:Named("Select ration")??Named("page-inventory");
            if(control=="workers")return kingdom!=null&&kingdom.ContextControls.TryGetValue("assign",out var assign)?assign:null;
            if(control=="supplies-confirm")return kingdom?.PreparationConfirm;
            if(control=="supplies-open"||control=="recruitment")return kingdom!=null&&kingdom.ContextControls.TryGetValue(control=="supplies-open"?"expedition":"recruitment",out var contextual)?contextual:null;
            if(control=="contracts")return Named("Building economy");
            if(control=="party-close"){var group=UnityEngine.Object.FindAnyObjectByType<ExpeditionPanel>();return group!=null&&group.Controls.TryGetValue("close",out var close)?close:null;}
            if(control=="companion-toggle"){var party=UnityEngine.Object.FindAnyObjectByType<ExpeditionPanel>();int i=flow.Session.State.Companions.FindIndex(c=>c.SpecialId==KingdomOperations.CompanionId);return party!=null&&party.Controls.TryGetValue("toggle-party-"+i,out var toggle)?toggle:null;}
            if(control=="equip"&&bag!=null)return bag.Controls.TryGetValue(string.IsNullOrEmpty(flow.Session.State.Weapon)?"equip":"unequip",out var equip)?equip:null;
            if(control=="build-category")return Named("Category "+Tutorial122Context.Category(Tutorial122Context.NeededBuilding(flow)??(flow.Session.State.Buildings.Any(b=>b.Id=="townhall")?"farm":"townhall")));
            if(control=="blueprint")return Named("Build "+(Tutorial122Context.NeededBuilding(flow)??(flow.Session.State.Buildings.Any(b=>b.Id=="townhall")?"farm":"townhall")));
            string native=control switch{"attack"=>"CORE attack","guard"=>"CORE guard","move-grid"=>"CORE approach","end-turn"=>"CORE end","technique"=>"CORE technique","recover"=>"CORE recover","build"=>"Manage camp",_=>null};
            if(native!=null)return Named(native);
            if(control=="unit-select"){var actor=all.Where(b=>b.name.StartsWith("CORE Actor ")).FirstOrDefault(b=>b.GetComponentsInChildren<TMP_Text>().Any(t=>t.text.Contains(flow.Session.State.Name)));return actor;}
            if(control=="enemy-select")return all.FirstOrDefault(b=>b.name.StartsWith("CORE Actor ")&&!b.GetComponentsInChildren<TMP_Text>().Any(t=>t.text.Contains(flow.Session.State.Name)));
            string term=control switch{"inventory"=>"Inventario","journal"=>"Registro","map"=>"Mapa","party"=>"Compañeros","rts-select"=>"Todo el grupo","formation"=>"Compacta","bonus"=>"Auxiliar",_=>""};
            if(term.Length==0)return null;return all.FirstOrDefault(b=>(b.GetComponentInChildren<TMP_Text>()?.text??b.GetComponentInChildren<UnityEngine.UI.Text>()?.text??"").IndexOf(term,StringComparison.OrdinalIgnoreCase)>=0);
        }
        public void DrawWorldTarget(TutorialLesson lesson)
        {
            bool active=flow.IsPlaying&&guide.TrailEnabled&&!flow.Session.Paused&&!flow.Session.WorldUiOpen&&flow.Front.Screen==DemoScreen.None;
            Vector3 point=CampaignGuidance.Target(flow)+Vector3.up*2;
            int index=Tutorial122Context.BuildingIndex(flow);
            if(index>=0&&flow.Director.Construction.TryGetPlacedBounds(index,out var bounds))point=bounds.center+Vector3.up*(bounds.extents.y+.65f);
            if(lesson?.Control=="enemy-select"&&flow.Director.Encounter.Enemy!=null)point=flow.Director.Encounter.EnemyPosition+Vector3.up*2;
            if(lesson?.Control=="unit-select")point=flow.Director.Hero.transform.position+Vector3.up*2;
            if(!active||Camera.main==null){worldCue.gameObject.SetActive(false);return;}
            worldCue.transform.SetAsLastSibling();var screen=Camera.main.WorldToScreenPoint(point);worldCue.gameObject.SetActive(screen.z>0&&screen.x>0&&screen.x<Camera.main.pixelWidth&&screen.y>0&&screen.y<Camera.main.pixelHeight);
            var parent=(RectTransform)worldCue.transform.parent;var canvas=worldCue.canvas.rootCanvas;RectTransformUtility.ScreenPointToLocalPointInRectangle(parent,screen,canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera,out var local);var rt=worldCue.rectTransform;rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(.5f,.5f);rt.anchoredPosition=local+Vector2.up*(12+5*Mathf.Sin(Time.unscaledTime*3));
        }
        void LateUpdate(){if(flow!=null)DrawWorldTarget(guide.CurrentLesson);}
        void Update(){if(success!=null)success.gameObject.SetActive(Time.unscaledTime<successUntil);if(settings!=null&&settings.activeSelf&&UiEscapeRouter.LegacyPressed)CloseSettings();}
    }
}
