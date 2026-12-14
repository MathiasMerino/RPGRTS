using TMPro;
using UnityEngine;
namespace Aethernia
{
    public sealed class ProductionResourceView:MonoBehaviour
    {
        public DemoFlow Flow;private GameObject panel;private TMP_Text[] values;
        private void Start()
        {
            var ui=Flow.Front.CreateWidgets();var header=Flow.ExistingHud.transform.Find("Title Bar");if(header==null)return;
            var rect=DemoWidgets.Rect(header,"Settlement resource strip",430,2,520,54);panel=rect.gameObject;values=new TMP_Text[5];
            // Shared medieval panel skin: one plate, five aligned counters, no new textures/materials.
            ui.Surface(rect,new Color(.045f,.055f,.055f,.96f)).raycastTarget=false;
            var ids=new[]{"gold","wood","ration","population","military"};var names=new[]{"ORO","MADERA","ALIMENTO","POBLACIÓN","EJÉRCITO"};
            for(int i=0;i<5;i++)
            {
                float x=9+i*100;
                if(i>0)DemoWidgets.Fill(DemoWidgets.Rect(rect,"Resource divider "+i,x-4,9,1,36),new Color(.46f,.37f,.22f,.72f),false);
                ProductionUiSkin.Icon(rect,"Resource "+ids[i],i==3?ProductionUiSkin.Head("human","warrior"):i==4?ProductionUiSkin.Item("guard"):ProductionUiSkin.Item(ids[i]),x,8,27);
                values[i]=ui.Text(rect,"Amount "+ids[i],"",x+32,5,62,25,19);
                values[i].color=ProductionUiSkin.Text;values[i].enableAutoSizing=true;values[i].fontSizeMin=14;values[i].fontSizeMax=19;
                var label=ui.Text(rect,"Resource label "+ids[i],names[i],x,33,94,14,10);label.color=ProductionUiSkin.Text;label.alignment=TextAlignmentOptions.Center;
            }
            Flow.ExistingHud.CompactView.Resources.gameObject.SetActive(false);
        }
        private void LateUpdate()
        {
            if(panel==null)return;var mode=Flow.Session.Mode;bool visible=Flow.IsPlaying&&!Flow.Session.Paused&&(mode==PrototypeMode.Exploration||mode==PrototypeMode.Rts||mode==PrototypeMode.Construction);
            panel.SetActive(visible);if(!visible)return;var s=Flow.Session.State;values[0].text=s.Gold.ToString();values[1].text=s.Wood.ToString();values[2].text=s.Food.ToString();var rules=Flow.Session.Settlement;values[3].text=SettlementOperations.Population(s,rules)+"/"+SettlementOperations.PopulationCapacity(s,rules);values[4].text=s.Army.Count+"/"+KingdomEvolutionOps.MilitaryLimit(s,rules);
        }
    }
}
