using TMPro;
using UnityEngine;
namespace Aethernia
{
    public sealed partial class KingdomPanel
    {
        private GameObject tradeWindow;private TMP_InputField tradeAmount;private TMP_Text tradeQuote;private bool tradeWood=true,tradeBuy;
        public bool TradeOpen=>tradeWindow!=null&&tradeWindow.activeSelf;
        public void OpenManualTrade()
        {
            Close();if(tradeWindow==null)
            {
                var ui=flow.Front.CreateWidgets();var rect=DemoWidgets.Rect(flow.ExistingHud.transform,"Kingdom market",350,170,580,380);tradeWindow=rect.gameObject;ui.Surface(rect,new Color(.055f,.065f,.06f));
                ui.Text(rect,"Trade heading","MERCADO DEL REINO",24,20,532,42,28,TypographyRole.Heading).color=ui.Gold;
                ui.Button(rect,"Wood trade","Madera",24,82,258,42,()=>{tradeWood=true;QuoteTrade();});
                ui.Button(rect,"Food trade","Alimentos",298,82,258,42,()=>{tradeWood=false;QuoteTrade();});
                ui.Button(rect,"Sell mode","Vender",24,136,166,42,()=>{tradeBuy=false;QuoteTrade();});
                ui.Button(rect,"Buy mode","Comprar",202,136,166,42,()=>{tradeBuy=true;QuoteTrade();});
                tradeAmount=ui.Input(rect,"Trade quantity","1",382,136,174);tradeAmount.contentType=TMP_InputField.ContentType.IntegerNumber;tradeAmount.onValueChanged.AddListener(_=>QuoteTrade());
                ui.Button(rect,"One unit","1",24,192,80,34,()=>tradeAmount.text="1");ui.Button(rect,"Ten units","10",114,192,80,34,()=>tradeAmount.text="10");
                ui.Button(rect,"All stock","Todo",204,192,164,34,()=>tradeAmount.text=(tradeWood?State.Wood:State.Food).ToString());
                tradeQuote=ui.Text(rect,"Trade quotation","",24,236,532,64,19);
                ui.Button(rect,"Confirm trade","Confirmar intercambio",24,308,338,46,()=>ConfirmManualTrade());
                ui.Button(rect,"Cancel trade","Volver",378,308,178,46,CloseManualTrade);
            }
            flow.Session.WorldUiOpen=true;tradeWindow.SetActive(true);QuoteTrade();
        }
        private void QuoteTrade()
        {
            if(tradeQuote==null)return;
            int.TryParse(tradeAmount.text,out var n);long price=(long)n*(tradeBuy?2:1);
            tradeQuote.text=(tradeBuy?"Comprar ":"Vender ")+n+" "+(tradeWood?"madera":"alimentos")+" · "+(tradeBuy?"−":"+")+price+" oro\nTesoro compartido: "+State.Gold+" oro";
        }
        public bool ConfirmManualTrade()
        {
            if(!TradeOpen||!flow.IsPlaying||flow.Session.Paused||flow.Director.IsBusy||!int.TryParse(tradeAmount.text,out var amount))return false;
            bool ok=ManualResourceTrade.Execute(State,Rules,tradeWood,tradeBuy,amount);
            if(ok){flow.Director.Save(flow.SlotPath);QuoteTrade();}else tradeQuote.text="Comprueba cantidad, recursos y capacidad del almacén.";
            return ok;
        }
        public void CloseManualTrade(){if(tradeWindow!=null)tradeWindow.SetActive(false);flow.Session.WorldUiOpen=false;}
    }
}
