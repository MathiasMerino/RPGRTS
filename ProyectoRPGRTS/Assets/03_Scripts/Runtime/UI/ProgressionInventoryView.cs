using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
namespace Aethernia
{
    public sealed class ProgressionInventoryView:MonoBehaviour
    {
        public DemoFlow Flow;
        private GameObject panel,services;private TMP_Text heading,detail,nameLabel,stats,selectedTitle,selectionKind;private DemoSettlementPanel settlement;
        private UnityEngine.UI.Image portrait,selectedIcon;private RuntimeClassPreview equipmentPreview;
        private readonly Dictionary<string,UnityEngine.UI.Button> controls=new();
        private readonly Dictionary<string,UnityEngine.UI.Button> slots=new();
        private readonly Dictionary<ItemKind,UnityEngine.UI.Button> equippedSlots=new();
        private readonly Dictionary<ItemKind,UnityEngine.UI.Image> equippedIcons=new();
        private readonly Dictionary<string,TMP_Text> amounts=new();
        private string selected="ration";private int category=-1,itemPage;private bool servicesOpen;
        private static readonly ItemKind[] categories={ItemKind.Weapon,ItemKind.Shield,ItemKind.Armour,ItemKind.Helmet,ItemKind.Gloves,ItemKind.Boots,ItemKind.Trinket,ItemKind.Accessory,ItemKind.Consumable,ItemKind.Material,ItemKind.Quest};
        public string SelectedId=>selected;
        public IReadOnlyDictionary<string,UnityEngine.UI.Button> Controls=>controls;
        public IReadOnlyDictionary<ItemKind,UnityEngine.UI.Button> EquipmentSlots=>equippedSlots;
        public void Select(string id){if(ItemCatalog.Find(id,Flow.Session.Rules.Progression.Items)!=null)selected=id;}
        public bool TryEquipToSlot(string id,ItemKind kind){var def=ItemCatalog.Find(id,Flow.Session.Rules.Progression.Items);if(def==null||def.Kind!=kind)return false;Select(id);return Flow.Session.EquipItem(id);}
        public bool ReturnToBag(ItemKind kind)=>Flow.Session.UnequipItem(kind);
        private ItemDefinition Selected=>ItemCatalog.Find(selected,Flow.Session.Rules.Progression.Items);
        private bool AtCamp=>Flow.IsPlaying&&Flow.Session.Mode==PrototypeMode.Exploration&&!Flow.Session.Paused&&(Flow.Session.State.InPlayerSettlement&&SettlementOperations.Has(Flow.Session.State,"townhall")||Vector3.Distance(Flow.Director.Hero.transform.position,new Vector3(9,0,-10))<9);
        private string Equipped(ItemKind kind)=>EquipmentOperations.Equipped(Flow.Session.State,kind);
        private void Start()
        {
            settlement=GetComponent<DemoSettlementPanel>();var ui=Flow.Front.CreateWidgets();var window=Flow.ExistingHud.CompactView.Window.transform;
            ProductionUiSkin.Panel(window.GetComponent<UnityEngine.UI.Image>());
            var root=DemoWidgets.Rect(window,"Progression inventory",20,72,860,378);panel=root.gameObject;ui.Surface(root,new Color(.035f,.043f,.045f,1));
            void Section(float x,float width){var r=DemoWidgets.Rect(root,"Inset section",x,8,width,360);DemoWidgets.Fill(r,new Color(.065f,.075f,.080f,.78f),false);}
            Section(8,270);Section(288,272);Section(570,282);
            nameLabel=ui.Text(root,"Equipped hero","",20,18,246,28,20,TypographyRole.Heading);nameLabel.color=ProductionUiSkin.Gold;nameLabel.alignment=TextAlignmentOptions.Center;nameLabel.enableAutoSizing=true;nameLabel.fontSizeMin=14;nameLabel.fontSizeMax=20;
            var figure=DemoWidgets.Rect(root,"Inventory character figure",8,46,270,270);
            portrait=ProductionUiSkin.Icon(figure,"Character portrait",null,0,0,270);portrait.rectTransform.sizeDelta=new Vector2(270,270);
            var live=DemoWidgets.Stretch(figure,"Live inventory model").gameObject.AddComponent<UnityEngine.UI.RawImage>();live.raycastTarget=true;
            equipmentPreview=figure.gameObject.AddComponent<RuntimeClassPreview>();equipmentPreview.Configure(Flow.Front.Catalog,Flow.Session.State.ClassId,live,portrait,true,panel);
            stats=ui.Text(root,"Equipment summary","",20,322,246,38,15);stats.alignment=TextAlignmentOptions.Center;stats.enableAutoSizing=true;stats.fontSizeMin=13;stats.fontSizeMax=15;
            int row=0;foreach(var kind in EquipmentOperations.Slots)
            {
                var local=kind;var x=row<4?24:214;var y=60+(row++%4)*63;
                var b=ui.Button(root,"Equipment "+kind,"",x,y,48,48,()=>{var id=Equipped(local);if(!string.IsNullOrEmpty(id))Select(id);});
                var icon=ProductionUiSkin.Icon(b.transform,"Equipped icon",null,4,4,40);equippedIcons[kind]=icon;equippedSlots[kind]=b;
                var drop=b.gameObject.AddComponent<InventoryEquipmentDrop>();drop.Owner=this;drop.Kind=kind;
                var drag=b.gameObject.AddComponent<InventoryDragHandle>();drag.Owner=this;drag.FromEquipment=true;
                var title=ui.Text(root,"Equipment slot "+kind,EquipmentOperations.SlotTitle(kind).ToUpperInvariant(),x-8,y+48,64,15,11);title.fontSize=11;title.enableAutoSizing=true;title.fontSizeMin=9;title.fontSizeMax=11;title.alignment=TextAlignmentOptions.Center;title.color=ProductionUiSkin.Muted;
            }
            heading=ui.Text(root,"Inventory capacity","",300,6,252,42,15);heading.color=ProductionUiSkin.Gold;
            Add(root,"category","Todo",300,52,122,30,()=>{category++;if(category>=categories.Length)category=-1;itemPage=0;});
            Add(root,"next-page","Página",432,52,120,30,()=>itemPage++);
            var bag=DemoWidgets.Rect(root,"Backpack drop area",300,94,252,132);bag.gameObject.AddComponent<InventoryBagDrop>().Owner=this;
            DemoWidgets.Fill(bag,Color.clear,true);
            for(int i=0;i<8;i++){var r=DemoWidgets.Rect(bag,"Empty bag cell "+i,(i%4)*64,(i/4)*64,58,58);var image=DemoWidgets.Fill(r,Color.white,false);image.sprite=ProductionUiSkin.Art("Skin/Slot");image.type=UnityEngine.UI.Image.Type.Sliced;}
            foreach(var item in ItemCatalog.Enumerate(Flow.Session.Rules.Progression.Items))
            {
                var id=item.Id;var b=ui.Button(bag,"Select "+id,"",0,0,58,58,()=>Select(id));slots[id]=b;
                ProductionUiSkin.Icon(b.transform,"Item icon",ProductionUiSkin.Item(id),4,4,50);
                var hint=HudHoverHint.Attach(b,Flow);hint.Description=item.Title+" · "+KindTitle(item.Kind);hint.AllowInInventory=true;
                var count=ui.Text(b.transform,"Stack size","",23,35,30,20,15);count.alignment=TextAlignmentOptions.BottomRight;count.fontSize=15;amounts[id]=count;
                var drag=b.gameObject.AddComponent<InventoryDragHandle>();drag.Owner=this;drag.ItemId=id;
                b.GetComponentInChildren<TMP_Text>().text="";
            }
            ui.Text(root,"Backpack help","Arrastra las piezas al equipo.\n64 objetos; misión aparte.",300,242,252,40,14).color=ProductionUiSkin.Muted;
            Add(root,"services","Servicios de campamento",300,290,252,32,()=>servicesOpen=!servicesOpen);
            Add(root,"loot","Recoger botín",300,330,252,30,()=>Flow.Session.ClaimLoot());
            selectedIcon=ProductionUiSkin.Icon(root,"Selected item icon",null,582,22,68);
            selectedTitle=ui.Text(root,"Selected item title","",660,22,178,52,21,TypographyRole.Heading);selectedTitle.enableAutoSizing=true;selectedTitle.fontSizeMin=17;selectedTitle.fontSizeMax=21;selectedTitle.color=ProductionUiSkin.Gold;
            selectionKind=ui.Text(root,"Selected item kind","",582,98,256,24,15);selectionKind.color=ProductionUiSkin.Muted;
            detail=ui.Text(root,"Selected item effects","",582,134,256,124,17);
            Add(root,"equip","Equipar",582,282,124,34,()=>Flow.Session.EquipItem(selected));
            Add(root,"unequip","Retirar",714,282,124,34,()=>Flow.Session.UnequipItem(Selected.Kind));
            Add(root,"use","Consumir",582,326,124,34,()=>{if(selected==CampRestSystem.Kit)Flow.GetComponent<CampRestSystem>()?.TryPitch();else Flow.Director.Execute("ration");});
            Add(root,"sell","Vender",714,326,124,34,()=>settlement.SellItem(selected));
            var sr=DemoWidgets.Rect(root,"Camp services",248,86,312,192);services=sr.gameObject;ui.Surface(sr,new Color(.045f,.05f,.05f,1));
            Add(sr,"forge","Forjar arma",12,10,138,36,()=>settlement.Forge());Add(sr,"vest","Chaleco",162,10,138,36,()=>settlement.BuyVest());
            Add(sr,"trade","Comprar madera",12,58,138,36,()=>{if(AtCamp)Flow.Director.Execute("trade");});Add(sr,"wood-sale","Vender madera",162,58,138,36,()=>settlement.SellWood());
            Add(sr,"sigil","Forjar sello",12,106,288,36,()=>{if(AtCamp&&EquipmentOperations.ForgeSigil(Flow.Session.State)){Flow.Session.Say("Sello forjado: equípalo desde la bolsa.");Flow.Director.Save(Flow.SlotPath);}});
            ui.Text(sr,"Service costs","Forja: mineral + 8 oro · Sello: fragmento + 6 oro",12,150,288,32,14).color=ProductionUiSkin.Muted;
            services.SetActive(false);panel.SetActive(false);
            void Add(Transform parent,string id,string text,float x,float y,float width,float height,UnityEngine.Events.UnityAction action){var b=ui.Button(parent,id,text,x,y,width,height,action);var t=b.GetComponentInChildren<TMP_Text>();t.fontSize=16;t.enableAutoSizing=true;t.fontSizeMin=14;t.fontSizeMax=16;controls.Add(id,b);}
        }
        private void LateUpdate()
        {
            if(panel==null)return;var s=Flow.Session.State;var view=Flow.ExistingHud.CompactView;var visible=Flow.IsPlaying&&Flow.Session.Mode==PrototypeMode.Exploration&&view.WindowOpen&&Flow.ExistingHud.ActivePage==ExplorationPage.Inventory;panel.SetActive(visible);if(!visible)return;
            view.Inventory.gameObject.SetActive(false);
            var catalog=Flow.Session.Rules.Progression.Items;var used=WorldOperations.InventoryUsed(s);
            heading.text="OBJETOS "+used+" / "+WorldOperations.InventoryCapacity+" · "+s.Gold+" oro\nMISIÓN "+WorldOperations.MissionUsed(s)+" · espacio independiente";
            nameLabel.text=s.Name;var p=ProductionUiSkin.Portrait(s.RaceId,s.ClassId);portrait.sprite=p;
            equipmentPreview.ShowClass(s.ClassId,s.RaceId);if(equipmentPreview.Model!=null){RaceVisualVariant.Apply(equipmentPreview.Model.transform,Flow.Session.Rules.Civilizations,s.RaceId);equipmentPreview.Model.ApplyEquipment(s);equipmentPreview.Model.SetCombatPresentation(true);}portrait.enabled=equipmentPreview.Model==null&&p!=null;
            stats.text=Flow.Session.HeroProfile.Title+" · Nivel "+s.HeroLevel+"\nPV "+s.Health+" / "+Flow.Session.HeroProfile.Health+"   Defensa "+(Flow.Session.HeroProfile.Combat.Defense+EquipmentOperations.ArmourBonus(s,catalog));
            foreach(var e in equippedSlots){string id=Equipped(e.Key);var icon=equippedIcons[e.Key];icon.sprite=ProductionUiSkin.Item(id);icon.enabled=icon.sprite!=null;var drag=e.Value.GetComponent<InventoryDragHandle>();drag.ItemId=id;}
            int BagAmount(string id){int amount=s.Items.Find(i=>i.Id==id)?.Count??0;return amount-(EquipmentOperations.IsEquipped(s,id)?1:0);}
            var filtered=slots.Where(slot=>BagAmount(slot.Key)>0&&(category<0||(categories[category]==ItemKind.Quest?WorldOperations.IsMissionItem(slot.Key):!WorldOperations.IsMissionItem(slot.Key)&&ItemCatalog.Find(slot.Key,catalog).Kind==categories[category]))).ToArray();
            int pages=System.Math.Max(1,(filtered.Length+7)/8);itemPage%=pages;
            foreach(var slot in slots.Values)slot.gameObject.SetActive(false);
            for(int i=itemPage*8;i<System.Math.Min(filtered.Length,(itemPage+1)*8);i++)
            {
                var pair=filtered[i];int at=i-itemPage*8;pair.Value.gameObject.SetActive(true);((RectTransform)pair.Value.transform).anchoredPosition=new Vector2((at%4)*64,-(at/4)*64);
                amounts[pair.Key].text=BagAmount(pair.Key)>1?BagAmount(pair.Key).ToString():"";
                var image=pair.Value.GetComponent<UnityEngine.UI.Image>();image.sprite=ProductionUiSkin.Art(pair.Key==selected?"Skin/SelectedSlot":"Skin/Slot");image.type=UnityEngine.UI.Image.Type.Sliced;
            }
            controls["category"].GetComponentInChildren<TMP_Text>().text=category<0?"Todo":KindTitle(categories[category]);
            controls["next-page"].GetComponentInChildren<TMP_Text>().text=(itemPage+1)+" / "+pages;
            services.SetActive(servicesOpen&&AtCamp);controls["services"].interactable=AtCamp;
            var chosen=Selected;bool owned=EquipmentOperations.Owns(s,selected),equipped=EquipmentOperations.IsEquipped(s,selected);
            selectedTitle.text=chosen.Title;selectionKind.text=KindTitle(chosen.Kind)+(equipped?" · EQUIPADO":"");selectedIcon.sprite=ProductionUiSkin.Item(selected);selectedIcon.enabled=selectedIcon.sprite!=null;
            var text=new StringBuilder();if(chosen.Damage>0)text.AppendLine("Daño +"+chosen.Damage);if(chosen.Defense>0)text.AppendLine("Defensa +"+chosen.Defense);if(chosen.MaximumHealth>0)text.AppendLine("PV máximos +"+chosen.MaximumHealth+" · no cura");if(chosen.Kind==ItemKind.Consumable)text.AppendLine("Recupera hasta 4 PV.");if(chosen.Kind==ItemKind.Material)text.AppendLine("Material de fabricación.");if(chosen.Kind==ItemKind.Quest)text.AppendLine("Objeto de misión.");if(chosen.CompanionRole!="")text.AppendLine("Compañero: "+chosen.CompanionRole);if(chosen.ClassId!="")text.AppendLine("Clase: "+Flow.Session.Rules.Find(chosen.ClassId).Title);text.AppendLine(owned?"En posesión: "+(s.Items.Find(i=>i.Id==selected)?.Count??0):"Sin unidades");text.Append("Valor de venta: "+chosen.SellGold+" oro");detail.text=text.ToString();
            var equipable=EquipmentOperations.Slots.Contains(chosen.Kind)&&string.IsNullOrEmpty(chosen.CompanionRole);
            controls["equip"].gameObject.SetActive(equipable&&!equipped);controls["unequip"].gameObject.SetActive(equipped);
            controls["use"].gameObject.SetActive(chosen.Kind==ItemKind.Consumable||selected==CampRestSystem.Kit);
            controls["sell"].gameObject.SetActive(owned&&!equipped&&chosen.Kind!=ItemKind.Quest&&selected!=CampRestSystem.Kit);
            controls["equip"].interactable=owned&&equipable&&(chosen.ClassId==""||chosen.ClassId==s.ClassId);
            controls["unequip"].interactable=equipped;controls["use"].GetComponentInChildren<TMP_Text>().text=selected==CampRestSystem.Kit?"Acampar":"Consumir";controls["use"].interactable=owned&&(selected==CampRestSystem.Kit||selected=="ration"&&s.Health<Flow.Session.HeroProfile.Health);if(selected==CampRestSystem.Kit)detail.text="Equipo de campamento reutilizable.\nUsa en suelo libre y seguro fuera de las ruinas.\nDescanso largo: 4 alimentos.\nRecupera al grupo superviviente. No resucita.";controls["sell"].interactable=AtCamp&&owned&&!equipped&&chosen.Kind!=ItemKind.Quest;
            controls["forge"].interactable=AtCamp&&EquipmentOperations.HasForge(s,true)&&s.Gold>=8&&EquipmentOperations.Owns(s,"forge-ore");controls["vest"].interactable=AtCamp&&EquipmentOperations.HasForge(s)&&s.Gold>=8&&s.Wood>=4&&used<8;controls["trade"].interactable=AtCamp&&s.Gold>=5;controls["wood-sale"].interactable=AtCamp&&s.Wood>=5&&s.Gold<=999995;controls["sigil"].interactable=AtCamp&&EquipmentOperations.CanForgeSigil(s);
            bool pending=s.Facts.Contains(EquipmentOperations.LootPending);controls["loot"].interactable=pending&&used<=6;controls["loot"].gameObject.SetActive(pending);controls["loot"].GetComponentInChildren<TMP_Text>().text=used<=6?"Recoger botín · 2 objetos":"Libera 2 espacios";
        }
        private static string KindTitle(ItemKind kind)=>EquipmentOperations.Slots.Contains(kind)?EquipmentOperations.SlotTitle(kind):kind==ItemKind.Consumable?"Consumible":kind==ItemKind.Material?"Material":kind==ItemKind.Quest?"Misión":"Recurso";
    }
}
