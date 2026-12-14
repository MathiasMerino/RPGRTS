using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Aethernia
{
    public sealed class CampaignSkillsView:MonoBehaviour
    {
        private DemoFlow flow;private GameObject window;private TMP_Text info;private readonly Button[] buttons=new Button[2];
        private CampaignSkillDefinition[] skills;private string owner;private float next;
        public Button[] Buttons=>buttons;
        public void Configure(DemoFlow demo)
        {
            flow=demo;
        }
        private void Start()
        {
            var ui=flow.Front.CreateWidgets();
            var rect=DemoWidgets.Rect(flow.ExistingHud.transform,"Campaign skill shortcuts",0,0,252,166);
            rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(1,0);rect.anchoredPosition=new Vector2(-16,flow.Front.Refinement11?156:260);
            ui.Surface(rect,new Color(.035f,.043f,.046f,.96f));window=rect.gameObject;
            info=ui.Text(rect,"Campaign skill budget","",10,8,232,52,15);
            for(var i=0;i<2;i++){var slot=i;buttons[i]=ui.Button(rect,"Campaign skill "+i,"",10,64+i*46,232,40,()=>RunAction(slot));
                var label=buttons[i].GetComponentInChildren<TMP_Text>();label.fontSize=14;label.enableAutoSizing=true;label.fontSizeMin=12;label.fontSizeMax=16;
                label.rectTransform.anchorMin=Vector2.zero;label.rectTransform.anchorMax=Vector2.one;label.rectTransform.offsetMin=new Vector2(6,2);label.rectTransform.offsetMax=new Vector2(-6,-2);}
            window.SetActive(false);
        }
        private void Update()
        {
            if(window==null||Time.unscaledTime<next)return;next=Time.unscaledTime+.15f;
            var encounter=flow.Director.Encounter;var ally=encounter.GroupActive&&!encounter.Group.Current.Hero&&!encounter.Group.Current.Hostile;
            var active=flow.IsPlaying&&!flow.Session.Paused&&!flow.Session.WorldUiOpen&&flow.Session.Mode==PrototypeMode.TurnCombat&&(flow.Session.State.HeroLevel>=3||ally)&&(!encounter.GroupActive||!encounter.Group.Current.Hostile);
            window.SetActive(active);if(!active)return;
            if(ally)
            {
                var current=encounter.Group.Current;info.text=current.Title+" · TURNO ACTIVO\n"+(encounter.Group.ActionAvailable?"Acción disponible":"Acción usada")+" · "+encounter.Group.MovementRemaining.ToString("0.#")+" m";
                bool ready=encounter.Group.ActionAvailable&&!encounter.GridMoving&&!encounter.GroupUnit(current.Id).IsMoving;
                buttons[0].interactable=buttons[1].interactable=ready;buttons[0].GetComponentInChildren<TMP_Text>().text=(current.Profile.Range>3?"Disparar flecha":"Atacar")+"\nAcción · alcance "+current.Profile.Range+" m";buttons[1].GetComponentInChildren<TMP_Text>().text="Adoptar guardia\nAcción · protección personal";return;
            }
            if(owner!=flow.Session.State.ClassId)
            {owner=flow.Session.State.ClassId;skills=WorldExpansionRules.Shared.Skills.Where(s=>s.ClassId==owner).ToArray();}
            info.text="TÉCNICAS · Foco "+encounter.TechniqueFocus+"\nUna acción · foco por encuentro";
            if(encounter.GroupActive&&encounter.Group.BossTelegraphed)info.text="¡RITUAL DEL GUARDIÁN!\nSal de la señal antes de su turno.";
            for(var i=0;i<buttons.Length;i++)
            {
                var s=skills[i];var cooldown=encounter.CampaignCooldown(s.Id);
                buttons[i].interactable=encounter.CanCampaignSkill(s);
                buttons[i].GetComponentInChildren<TMP_Text>().text=s.Title+"\n"+(!ProgressionOperations.HasCampaignTalent(flow.Session.State,s.Id)?"Aprender en C": "Nv"+s.MinimumLevel+" · F"+s.Focus+" · "+(cooldown>0?"CD "+cooldown:"lista"))+" · "+(s.Range>0?s.Range+" m":"personal");
            }
        }
        private void RunAction(int slot)
        {
            var e=flow.Director.Encounter;if(e.GroupActive&&!e.Group.Current.Hero&&!e.Group.Current.Hostile){if(slot==0)e.GroupAttack();else e.GroupGuard();return;}
            if(skills!=null&&slot<skills.Length)e.CampaignSkill(skills[slot].Id);
        }
    }
}
