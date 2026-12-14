using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Aethernia
{
    // A view inside the existing character window; it owns no window or progression state.
    public sealed partial class ProgressionPanelView:MonoBehaviour
    {
        public DemoFlow Flow;
        private GameObject panel;private TMP_Text heading,stats,technique,equipment,choices;private Button impact,discipline;private TMP_Text experience;private bool cleanSheet;
        public Button Impact=>impact;public Button Discipline=>discipline;
        private void Start()
        {
            var view=Flow.ExistingHud.CompactView;var ui=Flow.Front.CreateWidgets();var root=DemoWidgets.Rect(view.Window.transform,"Progression character sheet",242,74,626,348);panel=root.gameObject;ui.Surface(root,new Color(.04f,.045f,.045f,1));
            heading=ui.Text(root,"Progression level","",12,8,602,28,21);heading.color=ui.Gold;
            stats=ui.Text(root,"Attributes and derived values","",12,44,602,44,16);
            technique=ui.Text(root,"Technique requirements","",12,100,602,56,17);
            impact=ui.Button(root,"Learn impact","Impacto",12,164,294,48,()=>Learn("impact"));discipline=ui.Button(root,"Learn discipline","Disciplina",320,164,294,48,()=>Learn("discipline"));
            choices=ui.Text(root,"Skill upgrade rules","Impacto: +2 daño de técnica por rango.\nDisciplina: +2 PV máximos y +1 mitigación de guardia por rango.\nCada rango cuesta 1 punto; rango1 nivel2, rango2 nivel3. Máximo2.",12,224,602,66,16);
            equipment=ui.Text(root,"Progression equipment","",12,302,602,36,16);cleanSheet=Flow.Session.Chapter01!=null;
            if(cleanSheet)
            {
                root.anchoredPosition=new Vector2(24,-74);root.sizeDelta=new Vector2(852,348);
                void Box(RectTransform rect,float x,float y,float w,float h){rect.anchoredPosition=new Vector2(x,-y);rect.sizeDelta=new Vector2(w,h);}
                Box(heading.rectTransform,18,10,390,32);
                experience=ui.Text(root,"Experience and points","",438,14,392,28,18);experience.color=ui.Gold;
                Box(stats.rectTransform,18,66,390,84);Box(technique.rectTransform,18,166,390,74);
                Box(equipment.rectTransform,18,264,390,68);
                Box((RectTransform)impact.transform,438,64,190,52);Box((RectTransform)discipline.transform,640,64,190,52);
                Box(choices.rectTransform,438,136,392,186);
                DemoWidgets.Fill(DemoWidgets.Rect(root,"Character column divider",420,62,1,268),new Color(.4f,.32f,.19f,.6f),false);
                foreach(var button in new[]{impact,discipline}){var label=button.GetComponentInChildren<TMP_Text>();label.fontSize=16;label.enableAutoSizing=true;label.fontSizeMin=14;label.fontSizeMax=16;}
                foreach(var text in new[]{stats,technique,equipment,choices}){text.fontSize=18;text.enableAutoSizing=true;text.fontSizeMin=16;text.fontSizeMax=18;}
            }
            SetupTree(root,ui);panel.SetActive(false);
        }
        private void Learn(string branch)
        {if(Flow.Session.LearnSkill(Flow.Session.State.ClassId+"-"+branch))Flow.Front.Audio?.Play(FeedbackSound.Select,Vector3.zero,true);}
        private void LateUpdate()
        {
            if(panel==null)return;var session=Flow.Session;var view=Flow.ExistingHud.CompactView;var show=Flow.IsPlaying&&session.Mode==PrototypeMode.Exploration&&view.WindowOpen&&Flow.ExistingHud.ActivePage==ExplorationPage.Character;
            panel.SetActive(show);if(!show)return;view.NamePanel.SetActive(false);view.Body.gameObject.SetActive(false);view.Equipment.gameObject.SetActive(false);
            var s=session.State;var profile=session.HeroProfile;var bonus=profile.Combat;var config=session.Rules.Progression;var thresholds=WorldCampaignState.Growth(s)&&WorldExpansionRules.Shared!=null?WorldExpansionRules.Shared.ExtendedExperience:config.ExperienceThresholds;var next=s.HeroLevel>=thresholds.Length?"TOPE":thresholds[s.HeroLevel].ToString();
            heading.text=profile.Title+" · NIVEL "+s.HeroLevel+" · XP "+s.Experience+" / "+next+" · Puntos "+ProgressionOperations.AvailablePoints(s);
            choices.text="Impacto: +2 daño de técnica / rango. Disciplina: +2 PV máximos y +1 guardia / rango.\n1 punto por rango; requiere nivel 2 + rango previo. Máximo "+ProgressionOperations.MaximumSkillRankFor(s,config)+" rangos.";
            var a=bonus.Attributes;var growth=config.Find(s.ClassId);var main=growth.Primary;var title=main==HeroAttribute.Strength?"Fuerza":main==HeroAttribute.Dexterity?"Destreza":"Inteligencia";stats.text=title+" "+a[main]+" · atributo de ataque · +"+growth.HealthPerLevel+" PV por nivel\nPV "+s.Health+"/"+profile.Health+" · Daño "+HeroActionRules.AttackDamage(profile,HeroActionRules.WeaponBonus(s,config.Items))+" · Ataque +"+bonus.Accuracy+" · Defensa "+(bonus.Defense+EquipmentOperations.ArmourBonus(s,config.Items));
            technique.text=bonus.TechniqueTitle+" · "+(bonus.TechniqueUnlocked?"DESBLOQUEADA":"REQUIERE NIVEL 2")+"\nAcción RPG / RTS 3s · foco "+bonus.TechniqueCost+"/"+bonus.FocusCapacity+" por encuentro · alcance "+bonus.TechniqueRange.ToString("0.#")+" m";
            if(cleanSheet)
            {
                view.Reference.gameObject.SetActive(false);
                heading.text=profile.Title+" · Nivel "+s.HeroLevel;
                experience.text="XP "+s.Experience+" / "+next+"     "+ProgressionOperations.AvailablePoints(s)+" puntos";
                stats.text="PV  "+s.Health+" / "+profile.Health+"\nDaño  "+HeroActionRules.AttackDamage(profile,HeroActionRules.WeaponBonus(s,config.Items))+"     Defensa  "+(bonus.Defense+EquipmentOperations.ArmourBonus(s,config.Items))+"\n"+title+"  "+a[main]+"     Ataque  +"+bonus.Accuracy;
                technique.text=bonus.TechniqueTitle+" · "+(bonus.TechniqueUnlocked?"Disponible":"Nivel 2")+"\nFoco "+bonus.TechniqueCost+"/"+bonus.FocusCapacity+" · Alcance "+bonus.TechniqueRange.ToString("0.#")+" m\nRPG: acción · RTS: 3 s";
                choices.text="IMPACTO\n+2 daño de técnica por rango.\n\nDISCIPLINA\n+2 PV y +1 guardia por rango.\n\n1 punto por rango · requiere el anterior.\nMáximo "+ProgressionOperations.MaximumSkillRankFor(s,config)+" rangos.";
            }
            Refresh(impact,"Impacto","impact");Refresh(discipline,"Disciplina","discipline");equipment.text="Equipo: "+(string.IsNullOrEmpty(s.Weapon)?"sin arma":WorldOperations.ItemTitle(s.Weapon))+" / "+(string.IsNullOrEmpty(s.Armour)?"sin armadura":WorldOperations.ItemTitle(s.Armour))+"\n"+(session.Rules.Civilizations!=null?CivilizationOperations.Identity(s,session.Rules.Civilizations):session.LastProgressionNotice);DrawTree();
        }
        private void Refresh(Button button,string title,string branch)
        {var s=Flow.Session.State;var rank=ProgressionOperations.Rank(s,branch);var maximum=ProgressionOperations.MaximumSkillRankFor(s,Flow.Session.Rules.Progression);button.GetComponentInChildren<TMP_Text>().text=title+" "+rank+"/"+maximum+(cleanSheet?"\n":" · ")+(rank>=maximum?"COMPLETA":"1 punto · Nv"+(2+rank));button.interactable=!Flow.Session.Paused&&rank<maximum&&s.HeroLevel>=2+rank&&ProgressionOperations.AvailablePoints(s)>0;}
    }
}
