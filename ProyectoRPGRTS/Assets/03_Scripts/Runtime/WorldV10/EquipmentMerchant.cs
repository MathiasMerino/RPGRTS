using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Aethernia
{
    public static class EquipmentMerchantOperations
    {
        public static readonly string[] Offers={"tempered-blade","runic-focus","weighted-wraps","frontier-shield","reinforced-vest","ration",CampRestSystem.Kit,"food-pack"};
        public static int Price(string id)=>id=="food-pack"?4:id=="ration"?3:id==CampRestSystem.Kit?6:id=="frontier-shield"?8:12;
        public static bool Buy(PrototypeState s,SettlementRules rules,string id,int quantity)
        {
            if(!Offers.Contains(id)||quantity<1||quantity>10||s.Gold<Price(id)*quantity)return false;
            if(id=="food-pack")
            {if(s.Food>SettlementOperations.Capacity(s,rules)-4*quantity)return false;s.Food+=4*quantity;}
            else
            {
                if(id==CampRestSystem.Kit&&(quantity!=1||EquipmentOperations.Owns(s,id)))return false;
                if(!WorldOperations.CanAdd(s,quantity)||!WorldOperations.AddItem(s,id,quantity))return false;
                if(id==CampRestSystem.Kit&&!s.Facts.Contains("v11:camp-issued"))s.Facts.Add("v11:camp-issued");
            }
            s.Gold-=Price(id)*quantity;return true;
        }
    }
    // A shop view over the native bag/treasury, reached from Elia after her mandatory dialogue.
    public sealed class EquipmentMerchant:MonoBehaviour
    {
        public DemoFlow Flow;
        private GameObject window;private TMP_Text detail,wallet;private TMP_InputField amount;
        private string offer="ration",owned="";
        private readonly Button[] bag=new Button[8];private readonly string[] bagIds=new string[8];
        public bool IsOpen=>window!=null&&window.activeSelf;
        public bool OpenAt(InteractionPoint merchant)
        {
            if(!Flow.IsPlaying||Flow.Session.Paused||Flow.Director.IsBusy||Flow.Session.Mode!=PrototypeMode.Exploration||merchant==null||Vector3.Distance(Flow.Director.Hero.transform.position,merchant.transform.position)>merchant.Reach)return false;
            Flow.GetComponent<WorldExploration>().Close();Flow.ExistingHud.ClosePanels();Flow.Director.Hero.Stop();
            if(window==null)Build();window.SetActive(true);Flow.Session.WorldUiOpen=true;Draw();return true;
        }
        private void Build()
        {
            var ui=Flow.Front.CreateWidgets();var r=DemoWidgets.Rect(Flow.ExistingHud.transform,"Elia equipment shop",190,108,900,504);window=r.gameObject;ui.Surface(r,new Color(.055f,.065f,.06f));
            ui.Text(r,"Merchant heading","ELIA · MERCADER DE LA FRONTERA",24,16,808,42,27,TypographyRole.Heading).color=ui.Gold;
            ui.Button(r,"Close merchant","×",840,16,36,34,Close);
            ui.Text(r,"Vendor inventory","MERCANCÍAS",24,74,390,28,18,TypographyRole.Heading).color=ui.Gold;
            wallet=ui.Text(r,"Personal bag heading","",470,74,280,28,18);amount=ui.Input(r,"Merchant quantity","1",776,70,100);amount.contentType=TMP_InputField.ContentType.IntegerNumber;
            for(int i=0;i<8;i++)
            {
                var id=EquipmentMerchantOperations.Offers[i];var title=id=="food-pack"?"4 suministros":WorldOperations.ItemTitle(id);
                var button=ui.Button(r,"Offer "+id,title+"\n"+EquipmentMerchantOperations.Price(id)+" oro",24+(i%2)*202,112+(i/2)*68,194,60,()=>{offer=id;Draw();});
                Decorate(button,id=="food-pack"?"ration":id);button.GetComponentInChildren<TMP_Text>().fontSize=14;
                int slot=i;bag[i]=ui.Button(r,"Bag sale "+i,"",470+(i%2)*202,112+(i/2)*68,194,60,()=>{owned=bagIds[slot];Draw();});Decorate(bag[i],"");
            }
            detail=ui.Text(r,"Trade details","",24,390,852,48,16);
            ui.Button(r,"Buy equipment","Comprar selección",24,450,396,42,()=>BuySelected());
            ui.Button(r,"Sell equipment","Vender 1 objeto",470,450,396,42,()=>SellSelected());
        }
        private static void Decorate(Button button,string id)
        {
            var icon=ProductionUiSkin.Icon(button.transform,"Trade icon",ProductionUiSkin.Item(id),6,10,34);icon.raycastTarget=false;
            var label=button.GetComponentInChildren<TMP_Text>();label.rectTransform.offsetMin=new Vector2(43,2);label.rectTransform.offsetMax=new Vector2(-5,-2);
        }
        private void Draw()
        {
            var s=Flow.Session.State;wallet.text="TU BOLSA · "+s.Gold+" oro";
            var items=s.Items.Where(i=>i.Count>0).Take(8).ToArray();
            for(int i=0;i<bag.Length;i++)
            {
                bagIds[i]=i<items.Length?items[i].Id:"";bag[i].interactable=i<items.Length;var icon=bag[i].transform.Find("Trade icon").GetComponent<Image>();icon.sprite=i<items.Length?ProductionUiSkin.Item(items[i].Id):null;icon.enabled=icon.sprite!=null;
                var label=bag[i].GetComponentInChildren<TMP_Text>();label.fontSize=14;
                label.text=i<items.Length?WorldOperations.ItemTitle(items[i].Id)+" ×"+items[i].Count+"\n"+(EquipmentOperations.IsEquipped(s,items[i].Id)?"Equipado":ItemCatalog.Find(items[i].Id,Flow.Session.Rules.Progression.Items)?.SellGold+" oro / unidad"):"Espacio libre";
            }
            var d=ItemCatalog.Find(offer,Flow.Session.Rules.Progression.Items);
            detail.text=(offer=="food-pack"?"4 alimentos para descanso por paquete":d.Title+" · Daño +"+d.Damage+" · Defensa +"+d.Defense+" · PV +"+d.MaximumHealth)+"\nVenta: "+(string.IsNullOrEmpty(owned)?"elige un objeto de tu bolsa":WorldOperations.ItemTitle(owned))+" · No se venden objetos equipados ni de misión.";
        }
        public bool BuySelected()
        {
            if(!IsOpen||Flow.Session.Paused||Flow.Director.IsBusy||!int.TryParse(amount.text,out var n)||!EquipmentMerchantOperations.Buy(Flow.Session.State,Flow.Session.Settlement,offer,n)){if(detail!=null)detail.text="Comprueba cantidad, oro y espacio disponible.";return false;}
            Flow.Director.Save(Flow.SlotPath);Draw();return true;
        }
        public bool SellSelected()
        {
            if(!IsOpen||Flow.Session.Paused||Flow.Director.IsBusy||!EquipmentOperations.Sell(Flow.Session.State,owned,Flow.Session.Rules)){detail.text="No puedes vender ese objeto: comprueba selección, equipo y categoría.";return false;}
            Flow.Director.Save(Flow.SlotPath);Draw();return true;
        }
        public void Close(){if(window!=null)window.SetActive(false);if(Flow!=null)Flow.Session.WorldUiOpen=false;}
        private void OnDisable(){if(IsOpen)Close();}
        private void Update(){if(IsOpen&&UiEscapeRouter.LegacyPressed)Close();}
    }
}
