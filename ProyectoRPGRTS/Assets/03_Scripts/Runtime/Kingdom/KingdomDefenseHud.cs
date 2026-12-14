using TMPro;
using UnityEngine;
namespace Aethernia
{
    public sealed class KingdomDefenseHud : MonoBehaviour
    {
        private DemoFlow flow;
        private GameObject panel;
        private TMP_Text status;
        private float nextDraw;
        public void Configure(DemoFlow value){flow=value;}
        private void Start()
        {
            var ui=flow.Front.CreateWidgets();
            var rect=DemoWidgets.Rect(flow.ExistingHud.transform,"Kingdom military orders",350,98,650,92);
            panel=rect.gameObject;ui.Surface(rect,new Color(.03f,.035f,.03f,.97f));
            status=ui.Text(rect,"Defended centre","",12,6,626,30,18);
            var ids=new[]{"select","move","follow","defend","attack","regroup"};
            var titles=new[]{"Seleccionar","Al punto","Seguir","Defender","Atacar","Reagrupar"};
            for(var i=0;i<ids.Length;i++)
            {
                var id=ids[i];
                ui.Button(rect,"Kingdom order "+id,titles[i],12+i*105,44,101,36,()=>{
                    var rts=flow.Director.Rts;
                    if(id=="select")rts.SelectAll();else rts.KingdomOrder(id);
                }).GetComponentInChildren<TMP_Text>().fontSize=15;
            }
            panel.SetActive(false);
        }
        private void Update()
        {
            if(panel==null||Time.unscaledTime<nextDraw)return;nextDraw=Time.unscaledTime+.2f;
            var rts=flow.Director.Rts;
            var visible=flow.IsPlaying&&!flow.Session.Paused&&rts.Active&&rts.KingdomDefense;
            panel.SetActive(visible);
            if(visible)status.text=$"Centro {rts.DefenseIntegrity}/{RtsBattleController.MaximumDefenseIntegrity} · "+
                (rts.Preparing?"Mueve dos aliados al punto para iniciar.":"Protege el Centro · clic derecho: mover o atacar.");
        }
    }
}
