using System.Collections.Generic;
using UnityEngine;
using TMPro;
namespace Aethernia
{
    // Shared presentation assets. No inventory, combat or economy state lives here.
    public static class ProductionUiSkin
    {
        public static readonly Color Text=new(.91f,.88f,.80f),Muted=new(.64f,.65f,.61f),Gold=new(.77f,.64f,.40f),Health=new(.65f,.19f,.15f);
        private static readonly Dictionary<string,Sprite> sprites=new();
        public static Sprite Art(string path)
        {if(!sprites.TryGetValue(path,out var result)){result=Resources.Load<Sprite>("AetherniaRefinement112/"+path)??Resources.Load<Sprite>("AetherniaRefinement11/"+path)??Resources.Load<Sprite>("AetherniaRefinement09/"+path)??Resources.Load<Sprite>("AetherniaMasterV8/"+path)??Resources.Load<Sprite>("AetherniaMasterV5/"+path)??Resources.Load<Sprite>("AetherniaProduction06/"+path);if(result!=null)sprites[path]=result;}return result;}
        public static Sprite CommandIcon(string command)=>Item(command=="attack"?"training-sword":command=="guard"?"guard":command=="recover"?"ration":command=="technique"?"umbral-shard":command);
        public static Sprite Head(string race,string cls)=>Art("Portraits/"+race+"_"+cls+"_head");
        public static Sprite Item(string id)=>Art("Icons/"+(id=="cloth"?"reinforced-vest":id))??Art("Icons/"+(id=="novice-wraps"?"weighted-wraps":id=="frontier-shield"?"guard":id=="iron-helm"||id=="travel-gloves"||id=="traveller-boots"?"reinforced-vest":id=="bronze-ring"?"pilgrim-charm":""));
        public static Sprite Portrait(string race,string cls)=>Art("Portraits/"+race+"_"+cls);
        public static void Panel(UnityEngine.UI.Image image,bool paper=false)
        {var sprite=Art(paper?"Skin/Paper":"Skin/Panel");if(image==null||sprite==null)return;image.sprite=sprite;image.type=UnityEngine.UI.Image.Type.Sliced;image.color=Color.white;}
        public static void Button(UnityEngine.UI.Button control)
        {
            var image=control.GetComponent<UnityEngine.UI.Image>();var sprite=Art("Skin/Button");
            if(image==null||sprite==null)return;image.sprite=sprite;image.type=UnityEngine.UI.Image.Type.Sliced;image.color=Color.white;
            var c=control.colors;c.normalColor=Color.white;c.highlightedColor=new Color(1,.91f,.73f);c.selectedColor=new Color(.91f,.79f,.55f);c.pressedColor=new Color(.65f,.56f,.38f);c.disabledColor=new Color(.40f,.42f,.40f);c.fadeDuration=.12f;control.colors=c;
        }
        public static UnityEngine.UI.Image Icon(Transform parent,string name,Sprite sprite,float x,float y,float size)
        {var image=DemoWidgets.Fill(DemoWidgets.Rect(parent,name,x,y,size,size),Color.white,false);image.sprite=sprite;image.preserveAspect=true;image.enabled=sprite!=null;return image;}
        public static void ActionIcon(UnityEngine.UI.Button button,string id)
        {
            var sprite=Item(id);if(sprite==null)return;
            var existing=button.transform.Find("Production action icon");
            if(existing!=null){existing.GetComponent<UnityEngine.UI.Image>().sprite=sprite;return;}
            var rect=(RectTransform)button.transform;Icon(button.transform,"Production action icon",sprite,8,(rect.rect.height-27)*.5f,27);
            var label=button.GetComponentInChildren<TMP_Text>();label.rectTransform.offsetMin=new Vector2(39,3);label.rectTransform.offsetMax=new Vector2(-5,-3);
        }
    }
}
