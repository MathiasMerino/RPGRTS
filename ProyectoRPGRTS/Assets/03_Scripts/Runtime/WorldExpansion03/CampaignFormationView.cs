using TMPro;
using UnityEngine;
namespace Aethernia
{
    public sealed class CampaignFormationView:MonoBehaviour
    {
        private DemoFlow flow;private GameObject panel;private TMP_Text text;
        private UnityEngine.UI.Button compact,line,patrol;
        public void Configure(DemoFlow value){flow=value;}
        private void Start()
        {
            var ui=flow.Front.CreateWidgets();
            var r=DemoWidgets.Rect(flow.ExistingHud.transform,"Campaign formation",0,0,354,74);
            r.anchorMin=r.anchorMax=r.pivot=Vector2.zero;
            r.anchoredPosition=new Vector2(16,66);
            panel=r.gameObject;ui.Surface(r,new Color(.03f,.035f,.03f,.97f));Aethernia21Skin.Apply(r);
            text=ui.Text(r,"Formation state","",10,5,334,20,14);text.fontSize=14;text.color=ui.Gold;
            compact=ui.Button(r,"Compact formation","Compacta",10,32,106,32,()=>flow.Director.Rts.SetCampaignFormation(0));
            line=ui.Button(r,"Line formation","Línea",124,32,106,32,()=>flow.Director.Rts.SetCampaignFormation(1));
            patrol=ui.Button(r,"Guard patrol","Patrullar",238,32,106,32,()=>flow.Director.Rts.KingdomOrder("patrol"));
            foreach(var b in new[]{compact,line,patrol})b.GetComponentInChildren<TMP_Text>().fontSize=14;
            panel.SetActive(false);
        }
        private static void SetSelected(UnityEngine.UI.Button button,bool selected)
        {
            var colors=button.colors;
            colors.normalColor=selected?new Color(.40f,.30f,.13f):Color.white;
            colors.highlightedColor=new Color(.65f,.51f,.29f);
            colors.pressedColor=new Color(.31f,.25f,.14f);
            button.colors=colors;
            button.GetComponentInChildren<TMP_Text>().color=selected?new Color(1,.86f,.57f):new Color(.91f,.87f,.76f);
        }
        private void Update()
        {
            if(panel==null)return;
            var r=flow.Director.Rts;
            panel.SetActive(flow.IsPlaying&&r.Active&&!flow.Session.Paused&&!flow.Session.WorldUiOpen&&KingdomOperations.Enabled(flow.Session.State));
            if(!panel.activeSelf)return;
            text.text=$"FORMACIÓN · {r.SelectedAllies} tropas"+(r.FrontierAssault?$" · {r.FrontierWave}/2":"");
            compact.interactable=line.interactable=r.SelectedAllies>0;
            patrol.interactable=r.SelectedAllies>0&&!r.Preparing;
            SetSelected(compact,flow.Session.State.Campaign03.Formation==0);
            SetSelected(line,flow.Session.State.Campaign03.Formation==1);
        }
    }
}