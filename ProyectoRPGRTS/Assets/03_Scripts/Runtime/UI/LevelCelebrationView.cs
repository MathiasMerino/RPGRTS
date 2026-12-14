using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
namespace Aethernia
{
    // Presentation of earned levels only. Never grants XP, health, talents or loot.
    public sealed class LevelCelebrationView:MonoBehaviour
    {
        private DemoFlow flow;private GameObject root;private RectTransform card,medal;
        private CanvasGroup fade;private readonly CanvasGroup[] rewards=new CanvasGroup[3];
        private readonly TMP_Text[] values=new TMP_Text[3],labels=new TMP_Text[3];
        private TMP_Text heading,level,nameText,classText,footer;private UnityEngine.UI.Image portrait;private FantasyOrnamentGraphic emblem;
        private FantasyOrnamentGraphic sparks;private FantasyOrnamentGraphic[] metal;
        private Button proceed,skills;private float began,previousTimeScale;private PrototypeState owner;
        private RecruitRecord companion;private bool ownsPause;
        public bool Visible=>root!=null&&root.activeSelf;
        public bool ReadyToConfirm=>Visible&&Time.unscaledTime-began>.85f;
        public Button ContinueButton=>proceed;public Button SkillsButton=>skills;
        public void Configure(DemoFlow f)
        {
            flow=f;var ui=f.Front.CreateWidgets();var layer=DemoWidgets.Stretch(f.ExistingHud.transform,"Level celebration");root=layer.gameObject;
            DemoWidgets.Fill(DemoWidgets.Stretch(layer,"World dim"),new Color(.008f,.014f,.022f,.70f));
            fade=root.AddComponent<CanvasGroup>();card=DemoWidgets.Rect(layer,"Ascension frame",0,0,900,530);card.anchorMin=card.anchorMax=card.pivot=new Vector2(.5f,.5f);card.anchoredPosition=Vector2.zero;
            Ornament(DemoWidgets.Stretch(card,"Forged frame"),FantasyOrnamentGraphic.Shape.Frame);
            sparks=Ornament(DemoWidgets.Stretch(card,"Embers"),FantasyOrnamentGraphic.Shape.Sparks);
            heading=ui.Text(card,"Celebration title","NUEVO NIVEL",240,32,420,45,32,TypographyRole.Heading);heading.alignment=TextAlignmentOptions.Center;heading.color=new Color(.96f,.84f,.56f);
            var picture=DemoWidgets.Rect(card,"Portrait setting",52,104,210,280);Ornament(DemoWidgets.Stretch(picture,"Portrait metalwork"),FantasyOrnamentGraphic.Shape.Frame);
            portrait=ProductionUiSkin.Icon(picture,"Earned hero portrait",null,19,15,172);portrait.rectTransform.sizeDelta=new Vector2(172,247);
            classText=ui.Text(card,"Class identity","",40,398,238,28,18,TypographyRole.Heading);classText.alignment=TextAlignmentOptions.Center;classText.color=ProductionUiSkin.Gold;
            medal=DemoWidgets.Rect(card,"Level medallion",320,94,260,260);Ornament(DemoWidgets.Stretch(medal,"Engraved ring"),FantasyOrnamentGraphic.Shape.Medallion);
            emblem=Ornament(DemoWidgets.Rect(medal,"Class emblem",106,33,48,48),FantasyOrnamentGraphic.Shape.WarriorCrest);
            level=ui.Text(medal,"Earned level","",36,83,188,114,92,TypographyRole.Title);level.alignment=TextAlignmentOptions.Center;level.color=new Color(.98f,.89f,.64f);level.enableAutoSizing=true;level.fontSizeMin=62;level.fontSizeMax=92;
            var word=ui.Text(medal,"Level caption","NIVEL",54,198,152,28,16,TypographyRole.Heading);word.alignment=TextAlignmentOptions.Center;word.color=ProductionUiSkin.Gold;
            nameText=ui.Text(card,"Hero identity","",280,366,340,36,25,TypographyRole.Heading);nameText.alignment=TextAlignmentOptions.Center;
            footer=ui.Text(card,"Earned progress","",282,405,336,25,16);footer.alignment=TextAlignmentOptions.Center;footer.color=ProductionUiSkin.Muted;
            for(int i=0;i<3;i++)
            {
                var tile=DemoWidgets.Rect(card,"Reward "+i,632,114+i*94,216,80);Ornament(DemoWidgets.Stretch(tile,"Inset metal"),FantasyOrnamentGraphic.Shape.Reward);rewards[i]=tile.gameObject.AddComponent<CanvasGroup>();
                values[i]=ui.Text(tile,"Reward value","",14,8,188,31,25,TypographyRole.Heading);values[i].color=new Color(.97f,.84f,.52f);values[i].enableAutoSizing=true;values[i].fontSizeMin=14;values[i].fontSizeMax=25;
                labels[i]=ui.Text(tile,"Reward label","",14,42,188,30,16);labels[i].enableAutoSizing=true;labels[i].fontSizeMin=13;labels[i].fontSizeMax=16;
            }
            proceed=ui.Button(card,"Continue earned level","Continuar",178,456,260,44,()=>Dismiss(false));
            skills=ui.Button(card,"Open earned skills","Abrir habilidades",460,456,260,44,()=>Dismiss(true));ui.Primary(skills);
            metal=card.GetComponentsInChildren<FantasyOrnamentGraphic>();root.SetActive(false);
        }
        private static FantasyOrnamentGraphic Ornament(RectTransform r,FantasyOrnamentGraphic.Shape shape){var g=r.gameObject.AddComponent<FantasyOrnamentGraphic>();g.Form=shape;g.raycastTarget=false;return g;}
        public bool Present(int before,int after,RecruitRecord member=null)
        {
            if(Visible||!flow.IsPlaying||flow.Session.Paused||flow.Session.WorldUiOpen||flow.Session.Mode!=PrototypeMode.Exploration||after<=before)return false;
            companion=member;owner=flow.Session.State;int delta=after-before;var party=FindAnyObjectByType<PartyWorld>();
            var cls=member==null?owner.ClassId:party?.Roles.Find(member.Role)?.VisualClass??"warrior";var race=member?.RaceId??owner.RaceId;
            Color accent=cls=="mage"?new Color(.53f,.75f,.84f):cls=="monk"?new Color(.66f,.77f,.49f):new Color(.85f,.65f,.33f);
            foreach(var g in metal){g.Accent=accent;g.SetAllDirty();}heading.color=Color.Lerp(accent,Color.white,.40f);
            portrait.sprite=ProductionUiSkin.Portrait(race,cls)??ProductionUiSkin.Head(race,cls)??flow.Front.Presentation?.Find(cls)?.Portrait;portrait.enabled=portrait.sprite!=null;
            emblem.Form=cls=="mage"?FantasyOrnamentGraphic.Shape.MageCrest:cls=="monk"?FantasyOrnamentGraphic.Shape.MonkCrest:FantasyOrnamentGraphic.Shape.WarriorCrest;emblem.SetAllDirty();
            level.text=after.ToString();nameText.text=member==null?owner.Name:string.IsNullOrEmpty(member.DisplayName)?party?.Roles.Find(member.Role)?.Title:member.DisplayName;
            classText.text=member!=null?(party?.Roles.Find(member.Role)?.Title??"COMPAÑERO").ToUpperInvariant():cls=="mage"?"MAGO":cls=="monk"?"MONJE":"GUERRERO";
            footer.text="NIVEL "+before+"  →  "+after;
            values[0].text="+"+(member==null?flow.Session.Rules.Progression.Find(cls).HealthPerLevel:2)*delta;labels[0].text="PV máximos";
            values[1].text="+"+(member==null?delta:delta);labels[1].text=member==null?"Punto"+(delta==1?"":"s")+" de talento":"Daño de su clase";
            bool unlocked=member==null&&before<2&&after>=2;
            values[2].text=member==null?(unlocked?"DESBLOQUEADA":"TALENTOS"):"COMPAÑERO";
            labels[2].text=member==null?(unlocked?flow.Session.HeroProfile.Combat.TechniqueTitle:ProgressionOperations.AvailablePoints(owner)+" puntos disponibles"):"Consulta su rol y equipo";
            skills.GetComponentInChildren<TMP_Text>().text=member==null?"Abrir habilidades":"Ver compañero";
            root.SetActive(true);root.transform.SetAsLastSibling();began=Time.unscaledTime;fade.alpha=0;proceed.interactable=skills.interactable=false;
            previousTimeScale=Time.timeScale;flow.Director.Hero.Stop();flow.Session.WorldUiOpen=true;flow.Session.Paused=true;Time.timeScale=0;ownsPause=true;
            flow.Front.Audio?.Play(FeedbackSound.Quest,Vector3.zero,true);return true;
        }
        private void Update()
        {
            if(!Visible)return;if(!flow.IsPlaying||!ReferenceEquals(owner,flow.Session.State)){Clear();return;}
            float age=Time.unscaledTime-began;fade.alpha=Mathf.SmoothStep(0,1,age/.38f);
            var bounds=((RectTransform)root.transform).rect;float fit=Mathf.Min(1,(bounds.width-28)/900,(bounds.height-28)/530);
            float settle=1-Mathf.Exp(-age*10);card.localScale=Vector3.one*fit*Mathf.Lerp(.94f,1,settle);card.anchoredPosition=new Vector2(0,Mathf.Lerp(-22,0,settle));
            medal.localScale=Vector3.one*(1+Mathf.Sin(Mathf.Min(age,1)*Mathf.PI)*.055f);
            for(int i=0;i<3;i++)rewards[i].alpha=Mathf.SmoothStep(0,1,(age-.25f-i*.12f)/.30f);
            sparks.Animate(age);proceed.interactable=skills.interactable=ReadyToConfirm;
        }
        private void LateUpdate(){if(ReadyToConfirm&&UiEscapeRouter.LegacyPressed)Dismiss(false);}
        public bool Dismiss(bool openSkills)
        {
            if(!ReadyToConfirm)return false;bool isCompanion=companion!=null;Release();root.SetActive(false);
            if(openSkills){if(isCompanion)FindAnyObjectByType<ExpeditionPanel>()?.Open();else{flow.ExistingHud.SelectPage(ExplorationPage.Character);flow.ExistingHud.GetComponentsInChildren<Button>(true).FirstOrDefault(b=>b.name=="Character tab 1")?.onClick.Invoke();}}return true;
        }
        public void Clear(){Release();if(root!=null)root.SetActive(false);}
        private void Release(){if(!ownsPause)return;ownsPause=false;if(flow!=null&&ReferenceEquals(owner,flow.Session.State)){flow.Session.Paused=false;flow.Session.WorldUiOpen=false;Time.timeScale=previousTimeScale;}}
        private void OnDisable(){Clear();}private void OnDestroy(){Clear();if(root!=null)Destroy(root);}
    }
}
