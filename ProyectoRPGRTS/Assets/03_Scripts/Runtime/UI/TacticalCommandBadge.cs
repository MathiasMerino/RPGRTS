using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Aethernia
{
    public sealed class TacticalCommandBadge : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        private static readonly Dictionary<string,Sprite> icons=new();
        private Button button;
        private Image icon;
        private bool hover, selected,colored;
        public bool Focused => isActiveAndEnabled && (hover || selected);
        public string Hint { get; set; }

        public static TacticalCommandBadge Attach(Button parent,string kind)
        {
            var badge=parent.gameObject.AddComponent<TacticalCommandBadge>();
            badge.button=parent;
            var rect=DemoWidgets.Rect(parent.transform,"Order glyph",8,0,16,16);
            rect.anchorMin=rect.anchorMax=new Vector2(0,.5f);
            rect.pivot=new Vector2(0,.5f);
            rect.anchoredPosition=new Vector2(8,0);
            badge.icon=DemoWidgets.Fill(rect,Color.white,false);
            badge.icon.sprite=Icon(kind);badge.colored=ProductionUiSkin.CommandIcon(kind)!=null;
            if(badge.colored){rect.sizeDelta=new Vector2(26,26);badge.icon.preserveAspect=true;}
            var caption=parent.GetComponentInChildren<TMP_Text>().rectTransform;
            caption.offsetMin=new Vector2(26,caption.offsetMin.y);
            caption.offsetMax=new Vector2(-5,caption.offsetMax.y);
            if(((RectTransform)parent.transform).rect.height>=50){rect.anchorMin=rect.anchorMax=new Vector2(.5f,1);rect.pivot=new Vector2(.5f,1);rect.anchoredPosition=new Vector2(0,-4);rect.sizeDelta=new Vector2(26,26);caption.offsetMin=new Vector2(3,2);caption.offsetMax=new Vector2(-3,-31);}
            else if(badge.colored)caption.offsetMin=new Vector2(36,caption.offsetMin.y);
            return badge;
        }

        public void OnPointerEnter(PointerEventData _) => hover=true;
        public void OnPointerExit(PointerEventData _) => hover=false;
        public void OnSelect(BaseEventData _) => selected=true;
        public void OnDeselect(BaseEventData _) => selected=false;
        private void OnDisable(){hover=selected=false;}
        private void LateUpdate()
        {
            if(button!=null&&icon!=null)
                icon.color=button.interactable?(colored?Color.white:new Color(.96f,.78f,.46f)):new Color(.57f,.53f,.46f);
        }

        internal static Sprite Icon(string kind)
        {
            var art=ProductionUiSkin.CommandIcon(kind);if(art!=null)return art;
            if(icons.TryGetValue(kind,out var existing)&&existing!=null)return existing;
            const int size=32;
            var pixels=new Color32[size*size];
            void Path(params float[] xy)
            {
                for(var i=0;i+3<xy.Length;i+=2)
                {
                    var a=new Vector2(xy[i],xy[i+1])*size;
                    var b=new Vector2(xy[i+2],xy[i+3])*size;
                    var delta=b-a;
                    for(var y=0;y<size;y++)
                        for(var x=0;x<size;x++)
                        {
                            var point=new Vector2(x+.5f,y+.5f);
                            var t=Mathf.Clamp01(Vector2.Dot(point-a,delta)/delta.sqrMagnitude);
                            var alpha=(byte)Mathf.RoundToInt(255*Mathf.Clamp01(2.2f-Vector2.Distance(point,a+delta*t)));
                            var index=y*size+x;
                            if(alpha>pixels[index].a)pixels[index]=new Color32(255,255,255,alpha);
                        }
                }
            }
            switch(kind)
            {
                case "attack":
                    Path(.21f,.16f,.82f,.82f,.77f,.54f,.45f,.29f);
                    Path(.20f,.42f,.44f,.19f);
                    break;
                case "guard":
                    Path(.5f,.12f,.2f,.41f,.15f,.76f,.5f,.86f,.85f,.76f,.8f,.41f,.5f,.12f);
                    Path(.5f,.7f,.5f,.33f);
                    break;
                case "recover":
                    Path(.5f,.19f,.5f,.82f);Path(.19f,.5f,.81f,.5f);
                    break;
                case "approach":
                    Path(.1f,.5f,.88f,.5f,.57f,.79f);Path(.88f,.5f,.57f,.21f);
                    break;
                case "technique":
                    Path(.5f,.91f,.62f,.62f,.91f,.5f,.62f,.38f,.5f,.09f,.38f,.38f,.09f,.5f,.38f,.62f,.5f,.91f);
                    break;
                case "end":
                    Path(.18f,.2f,.68f,.5f,.18f,.8f,.18f,.2f);Path(.84f,.8f,.84f,.2f);
                    break;
            }
            var texture=new Texture2D(size,size,TextureFormat.RGBA32,false){name="Orden "+kind,hideFlags=HideFlags.HideAndDontSave};
            texture.SetPixels32(pixels);texture.Apply(false,true);
            var sprite=Sprite.Create(texture,new Rect(0,0,size,size),Vector2.one*.5f,100,0,SpriteMeshType.FullRect);
            sprite.hideFlags=HideFlags.HideAndDontSave;
            icons[kind]=sprite;
            return sprite;
        }
    }
}
