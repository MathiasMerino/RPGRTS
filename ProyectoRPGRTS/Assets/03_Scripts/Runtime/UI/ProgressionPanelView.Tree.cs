using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
namespace Aethernia
{
    public sealed partial class ProgressionPanelView
    {
        private GameObject talentTree;private TMP_Text talentDetail;private readonly Button[,] nodes=new Button[3,3];private readonly TMP_Text[] branchTitles=new TMP_Text[3];
        private int sheetTab,pendingBranch=-1,pendingRank,pendingActive=-1;private Button confirmTalent;private readonly Button[] activeNodes=new Button[3];
        private static readonly string[] branches={"impact","discipline","mastery"};
        private void SetupTree(RectTransform root,DemoWidgets ui)
        {
            if(!Flow.Front.Refinement11)return;
            for(int i=0;i<3;i++){int tab=i;ui.Button(root,"Character tab "+i,new[]{"Atributos","Habilidades","Especialización"}[i],18+i*276,48,264,34,()=>{sheetTab=tab;pendingBranch=-1;pendingActive=-1;});}
            var tree=DemoWidgets.Rect(root,"Class talent tree",18,92,816,244);talentTree=tree.gameObject;
            for(int b=0;b<3;b++)
            {
                int active=b;branchTitles[b]=ui.Text(tree,"Branch "+b,"",b*272,0,260,27,19,TypographyRole.Heading);branchTitles[b].color=ui.Gold;
                activeNodes[b]=ui.Button(tree,"Active talent "+b,"",b*272,32,260,57,()=>{pendingActive=active;pendingBranch=-1;});
                var label=activeNodes[b].GetComponentInChildren<TMP_Text>();label.enableAutoSizing=true;label.fontSizeMin=12;label.fontSizeMax=17;
                for(int n=0;n<3;n++){int branch=b,rank=n+1;nodes[b,n]=ui.Button(tree,"Talent "+b+" "+(n+1),"",b*272,98+n*33,260,28,()=>{pendingBranch=branch;pendingRank=rank;pendingActive=-1;});}
            }
            talentDetail=ui.Text(tree,"Talent details","Elige una técnica o mejora.",0,202,524,42,14);talentDetail.enableAutoSizing=true;talentDetail.fontSizeMin=11;talentDetail.fontSizeMax=14;
            confirmTalent=ui.Button(tree,"Confirm talent","Aprender",544,204,260,38,()=>{if(pendingActive>=0)TryLearnActiveTalent(pendingActive);else TryLearnTalent(pendingBranch,pendingRank);});
        }
        private CampaignSkillDefinition BranchActive(int branch)
        {
            if(branch<1||branch>2)return null;var list=WorldExpansionRules.Shared.Skills.Where(x=>x.ClassId==Flow.Session.State.ClassId).ToArray();int index=branch-1;if(Flow.Session.State.ClassId=="mage")index=1-index;return list[index];
        }
        public bool TryLearnActiveTalent(int branch)
        {
            var skill=BranchActive(branch);if(!ProgressionOperations.CanLearnCampaignTalent(Flow.Session.State,skill)||!Flow.Session.LearnSkill(ProgressionOperations.ActiveTalentId(skill)))return false;
            Flow.Director.Save(Flow.SlotPath);Flow.Front.Audio?.Play(FeedbackSound.Select,Vector3.zero,true);pendingActive=-1;return true;
        }
        public bool TryLearnTalent(int branch,int rank)
        {
            if(branch<0||branch>2||rank!=ProgressionOperations.Rank(Flow.Session.State,branches[branch])+1||rank>3||Flow.Session.State.HeroLevel<rank+1)return false;
            if(!Flow.Session.LearnSkill(Flow.Session.State.ClassId+"-"+branches[branch]))return false;
            pendingBranch=-1;Flow.Front.Audio?.Play(FeedbackSound.Select,Vector3.zero,true);Flow.Director.Save(Flow.SlotPath);return true;
        }
        private void DrawTree()
        {
            if(talentTree==null)return;
            impact.gameObject.SetActive(false);discipline.gameObject.SetActive(false);choices.gameObject.SetActive(false);
            stats.gameObject.SetActive(sheetTab==0);equipment.gameObject.SetActive(sheetTab==0);technique.gameObject.SetActive(sheetTab!=1);
            talentTree.SetActive(sheetTab==1);
            stats.rectTransform.anchoredPosition=new Vector2(18,-104);technique.rectTransform.anchoredPosition=new Vector2(sheetTab==2?18:438,-104);technique.rectTransform.sizeDelta=new Vector2(sheetTab==2?808:392,200);
            if(sheetTab==2)technique.text+="\n\n"+ProgressionOperations.BranchTitle(Flow.Session.State.ClassId,2)+" · "+ProgressionOperations.BranchEffect(Flow.Session.State.ClassId,2)+"\nRango actual: "+ProgressionOperations.Rank(Flow.Session.State,"mastery");
            var s=Flow.Session.State;
            for(int b=0;b<3;b++)
            {
                branchTitles[b].text=ProgressionOperations.BranchTitle(s.ClassId,b);int learned=ProgressionOperations.Rank(s,branches[b]);
                var skill=BranchActive(b);bool known=b==0?s.HeroLevel>=2:ProgressionOperations.HasCampaignTalent(s,skill.Id);
                var activeLabel=activeNodes[b].GetComponentInChildren<TMP_Text>();activeLabel.text=(b==0?Flow.Session.HeroProfile.Combat.TechniqueTitle:skill.Title)+"\n"+(known?"Aprendida":b==0?"Nivel 2":"Nivel "+skill.MinimumLevel+" · 1 punto");activeLabel.color=known?ProductionUiSkin.Gold:ProductionUiSkin.Text;
                for(int n=0;n<3;n++){var button=nodes[b,n];var label=button.GetComponentInChildren<TMP_Text>();label.fontSize=13;label.text=(learned>n?"• ":"")+new[]{"Impacto","Disciplina","Maestría"}[b]+" "+(n+1)+" · Nv "+(n+2);label.color=learned>n?ProductionUiSkin.Gold:ProductionUiSkin.Text;}
            }
            bool selected=pendingBranch>=0;confirmTalent.interactable=selected&&pendingRank==ProgressionOperations.Rank(s,branches[pendingBranch])+1&&s.HeroLevel>=pendingRank+1&&ProgressionOperations.AvailablePoints(s)>0;
            confirmTalent.GetComponentInChildren<TMP_Text>().text="Aprender";
            talentDetail.text=selected?ProgressionOperations.BranchTitle(s.ClassId,pendingBranch)+" · "+ProgressionOperations.BranchEffect(s.ClassId,pendingBranch)+"\n1 punto · Nivel "+(pendingRank+1)+" · Requiere el rango anterior.":"Técnicas activas arriba · mejoras pasivas debajo\nElige un nodo para consultar su efecto, requisitos y coste.";
            if(pendingActive>=0)
            {
                var skill=BranchActive(pendingActive);bool known=pendingActive==0?s.HeroLevel>=2:ProgressionOperations.HasCampaignTalent(s,skill.Id);
                confirmTalent.interactable=pendingActive>0&&ProgressionOperations.CanLearnCampaignTalent(s,skill);confirmTalent.GetComponentInChildren<TMP_Text>().text=known?"Aprendida":"Aprender técnica";
                talentDetail.text=pendingActive==0?Flow.Session.HeroProfile.Combat.TechniqueTitle+" · acción principal · foco "+Flow.Session.HeroProfile.Combat.TechniqueCost+"\nDisponible desde nivel 2.":ProgressionOperations.ActiveEffectDescription(skill)+" · acción · foco "+skill.Focus+" · recarga "+skill.CooldownRounds+" rondas\nNivel "+skill.MinimumLevel+" · "+(known?"Ya la conoces; no consume puntos otra vez.":"1 punto de talento; se guarda con tu personaje.");
            }
        }
    }
}
