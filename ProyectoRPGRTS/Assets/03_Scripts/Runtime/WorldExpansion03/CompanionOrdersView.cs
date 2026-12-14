using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Aethernia
{
    public sealed class CompanionOrdersView:MonoBehaviour
    {
        private DemoFlow flow;private PartyWorld party;private GameObject panel;private Button toggle;private bool expanded;
        private readonly Dictionary<CompanionOrder,Button> controls=new();
        public IReadOnlyDictionary<CompanionOrder,Button> Controls=>controls;
        public Button Toggle=>toggle;
        public void Configure(DemoFlow demo){flow=demo;party=FindAnyObjectByType<PartyWorld>();}
        private void Start()
        {
            var ui=flow.Front.CreateWidgets();var root=flow.ExistingHud.transform;
            var rect=DemoWidgets.Rect(root,"Companion quick orders",0,0,360,112);
            rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(0,0);rect.anchoredPosition=new Vector2(16,124);
            ui.Surface(rect,new Color(.03f,.04f,.04f,.96f));panel=rect.gameObject;
            var orders=new[]{CompanionOrder.Follow,CompanionOrder.Hold,CompanionOrder.Attack,CompanionOrder.Defend,CompanionOrder.Regroup};
            for(var i=0;i<orders.Length;i++)
            {
                var order=orders[i];var b=ui.Button(rect,"Party order "+order,order==CompanionOrder.Regroup?"Formación":PartyWorld.OrderTitle(order),8+(i%3)*116,8+(i/3)*48,110,40,
                    ()=>{party?.OrderCompanions(order);expanded=false;});
                b.GetComponentInChildren<TMP_Text>().fontSize=13;controls.Add(order,b);
            }
            var button=DemoWidgets.Rect(root,"Companion order toggle",0,0,174,38);
            button.anchorMin=button.anchorMax=button.pivot=new Vector2(0,0);button.anchoredPosition=new Vector2(16,78);
            toggle=ui.Button(button,"Toggle party orders","Órdenes del grupo",0,0,174,38,()=>expanded=!expanded);
            toggle.GetComponentInChildren<TMP_Text>().fontSize=15;
            panel.SetActive(false);
        }
        private void Update()
        {
            if(panel==null)return;
            var s=flow.Session;var allowed=!(flow.GetComponent<KingdomPanel>()?.ContextualOpen??false)&&flow.IsPlaying&&!s.Paused&&!s.WorldUiOpen&&KingdomOperations.Enabled(s.State)&&
                (s.Mode==PrototypeMode.Exploration||s.Mode==PrototypeMode.TurnCombat)&&s.State.Companions.Exists(c=>c.InParty&&c.Health>0);
            ((RectTransform)toggle.transform.parent).anchoredPosition=new Vector2(16,s.Mode==PrototypeMode.TurnCombat?254:78);
            ((RectTransform)panel.transform).anchoredPosition=new Vector2(16,s.Mode==PrototypeMode.TurnCombat?300:124);
            toggle.transform.parent.gameObject.SetActive(allowed);
            panel.SetActive(allowed&&expanded);if(!allowed)expanded=false;
        }
    }
}
