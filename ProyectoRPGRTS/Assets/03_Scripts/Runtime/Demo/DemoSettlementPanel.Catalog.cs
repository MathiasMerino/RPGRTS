using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Aethernia
{
    public sealed partial class DemoSettlementPanel
    {
        private sealed class CatalogCard
        {
            public SettlementBlueprint Blueprint;
            public RectTransform Rect;
            public TMP_Text State;
        }
        private readonly List<CatalogCard> cards = new();
        private string category = "";public string SelectedCategory=>category==""?"":category=="ADMIN"?"townhall":category=="POBLACIÓN"?"house":category=="MILITAR"?"barracks":"farm";
        private void CreateCatalog()
        {
            string[] ids = {"", "townhall", "farm", "house", "barracks"};
            string[] names = {"Todo", "Administración", "Producción", "Población", "Militar"};
            for (var i = 0; i < ids.Length; i++)
            {
                var id = ids[i];
                var tab = ui.Button(panel, "Category "+id, names[i], 12+i*148, 72, 144, 28,
                    () => { category = id == "" ? "" : Category(id); LayoutCards(); Flow.Session.NotifyLearning("build-category"); });
                var icon = Resources.Load<Sprite>("Aethernia21/BuildingCards/"+id);
                if (icon != null)
                {
                    var r = DemoWidgets.Rect(tab.transform,"Category icon",5,4,20,20);
                    var image=r.gameObject.AddComponent<UnityEngine.UI.Image>();
                    image.sprite=icon;image.preserveAspect=true;image.raycastTarget=false;
                    var label=tab.GetComponentInChildren<TMP_Text>();
                    label.rectTransform.offsetMin=new Vector2(27,3);
                    label.fontSize=13;
                }
                else tab.GetComponentInChildren<TMP_Text>().fontSize=14;
            }
            foreach (var p in Rules.Blueprints)
            {
                var id = p.Id;
                var button=ui.Button(panel,"Build "+id,"",0,0,236,88,()=>SelectBlueprint(id));
                var rect=(RectTransform)button.transform;Aethernia21Skin.Apply(rect);
                var frame=DemoWidgets.Rect(rect,"Building preview",6,8,64,64);
                var preview=frame.gameObject.AddComponent<UnityEngine.UI.Image>();
                preview.sprite=ProductionUiSkin.Art("Buildings/"+id)??Resources.Load<Sprite>("Aethernia21/BuildingCards/"+id);
                preview.preserveAspect=true;preview.raycastTarget=false;
                if(preview.sprite==null)
                {
                    preview.enabled=false;
                    ui.Text(frame,"Missing model","Plano",0,20,64,24,15).alignment=TextAlignmentOptions.Center;
                }
                var heading=ui.Text(rect,"Building title",p.Title,76,4,152,38,16,TypographyRole.Heading);heading.color=ui.Gold;heading.fontSize=15;heading.enableAutoSizing=true;heading.fontSizeMin=12;heading.fontSizeMax=15;heading.textWrappingMode=TextWrappingModes.Normal;heading.overflowMode=TextOverflowModes.Ellipsis;
                var cost=ui.Text(rect,"Building cost",$"{p.Gold} oro · {p.Wood} madera",76,42,152,20,14);cost.fontSize=14;
                var state=ui.Text(rect,"Build action","Construir",76,64,152,20,14);state.fontSize=14;state.textWrappingMode=TextWrappingModes.NoWrap;
                cards.Add(new CatalogCard{Blueprint=p,Rect=rect,State=state});
            }
            LayoutCards();
        }
        private void LayoutCards()
        {
            var index=0;
            foreach(var c in cards)
            {
                var show=category==""||Category(c.Blueprint.Id)==category;
                c.Rect.gameObject.SetActive(show);
                if(show){c.Rect.anchoredPosition=new Vector2(12+(index%3)*248,-108-(index/3)*92);index++;}
            }
        }
        private void UpdateCatalog()
        {
            foreach(var c in cards)
            {
                var affordable=Flow.Session.State.Gold>=c.Blueprint.Gold&&Flow.Session.State.Wood>=c.Blueprint.Wood;
                c.State.text=affordable?"Construir":"Faltan recursos";
                c.State.color=affordable?ui.Gold:new Color(1,.60f,.48f);
            }
        }
    }
}