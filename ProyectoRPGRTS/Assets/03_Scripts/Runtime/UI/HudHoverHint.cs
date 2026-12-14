using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
namespace Aethernia
{
    // One cached tooltip per HUD, shared by contextual actions and general controls.
    public sealed class HudHoverHint:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
    {
        public DemoFlow Flow;public string Description;public bool AllowInInventory;
        private HudTooltipView view;
        public static HudHoverHint Attach(UnityEngine.UI.Button button,DemoFlow flow)
        {var hint=button.GetComponent<HudHoverHint>()??button.gameObject.AddComponent<HudHoverHint>();hint.Flow=flow;return hint;}
        public void OnPointerEnter(PointerEventData e)
        {
            if(Flow==null)return;view=Flow.ExistingHud.GetComponent<HudTooltipView>()??Flow.ExistingHud.gameObject.AddComponent<HudTooltipView>();view.Show(this);
        }
        public void OnPointerExit(PointerEventData e)=>view?.Hide(this);
        private void OnDisable()=>view?.Hide(this);
    }
    public sealed class HudTooltipView:MonoBehaviour
    {
        private HudHoverHint owner;private GameObject panel;private TMP_Text text;
        public void Show(HudHoverHint source)
        {
            owner=source;
            if(panel==null){var ui=source.Flow.Front.CreateWidgets();var rect=DemoWidgets.Rect(transform,"HUD contextual tooltip",0,0,460,104);rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,0);rect.anchoredPosition=new Vector2(0,248);panel=rect.gameObject;ui.Surface(rect,new Color(.06f,.08f,.09f)).raycastTarget=false;rect.gameObject.AddComponent<CanvasGroup>().blocksRaycasts=false;text=ui.Text(rect,"Tooltip description","",12,10,436,84,16);text.enableAutoSizing=true;text.fontSizeMin=12;text.fontSizeMax=16;}
            Draw();
        }
        public void Hide(HudHoverHint source){if(source!=owner)return;owner=null;if(panel!=null)panel.SetActive(false);}
        private void LateUpdate(){if(panel!=null)Draw();}
        private void Draw()
        {
            bool visible=owner!=null&&owner.isActiveAndEnabled&&owner.Flow.IsPlaying&&!owner.Flow.Session.Paused&&!owner.Flow.Session.WorldUiOpen&&(!owner.Flow.ExistingHud.CompactView.WindowOpen||owner.AllowInInventory&&owner.Flow.ExistingHud.ActivePage==ExplorationPage.Inventory)&&!string.IsNullOrEmpty(owner.Description);
            panel.SetActive(visible);if(visible){text.text=owner.Description;float height=Mathf.Clamp(text.GetPreferredValues(owner.Description,436,200).y+20,44,104);((RectTransform)panel.transform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,height);text.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,height-20);panel.transform.SetAsLastSibling();}
        }
    }
}
