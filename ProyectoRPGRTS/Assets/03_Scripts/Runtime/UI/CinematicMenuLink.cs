using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace Aethernia
{
    // Presentation only. Button callbacks, navigation and save availability stay native.
    public sealed class CinematicMenuLink:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,ISelectHandler,IDeselectHandler
    {
        public TMP_Text Caption;public Image Accent;private Button button;private bool hovered,selected;private float amount;
        private void Awake(){button=GetComponent<Button>();}
        private void OnDisable(){hovered=selected=false;amount=0;}
        public void OnPointerEnter(PointerEventData data){hovered=true;}
        public void OnPointerExit(PointerEventData data){hovered=false;}
        public void OnSelect(BaseEventData data){selected=true;}
        public void OnDeselect(BaseEventData data){selected=false;}
        private void Update()
        {
            bool enabled=button.IsInteractable();amount=Mathf.Lerp(amount,enabled&&(hovered||selected)?1:0,1-Mathf.Exp(-14*Time.unscaledDeltaTime));
            Caption.rectTransform.anchoredPosition=new Vector2(18+12*amount,0);
            Caption.color=enabled?Color.Lerp(new Color(.82f,.78f,.67f),new Color(1,.86f,.57f),amount):new Color(.45f,.44f,.40f);
            Accent.color=new Color(.79f,.61f,.32f,amount*.9f);Accent.rectTransform.localScale=new Vector3(.25f+.75f*amount,1,1);
        }
    }
}
