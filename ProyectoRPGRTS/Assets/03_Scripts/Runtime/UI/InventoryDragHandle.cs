using UnityEngine;
using UnityEngine.EventSystems;
namespace Aethernia
{
    // A drag moves ownership presentation; the existing equipment operations validate every drop.
    public sealed class InventoryDragHandle:MonoBehaviour,IBeginDragHandler,IDragHandler,IEndDragHandler
    {
        public ProgressionInventoryView Owner;public string ItemId;public bool FromEquipment;
        private GameObject ghost;private RectTransform ghostRect;
        public void OnBeginDrag(PointerEventData data)
        {
            if(Owner==null||string.IsNullOrEmpty(ItemId)||!EquipmentOperations.Owns(Owner.Flow.Session.State,ItemId))return;
            Owner.Select(ItemId);var canvas=GetComponentInParent<Canvas>().rootCanvas;
            ghostRect=DemoWidgets.Rect(canvas.transform,"Dragged equipment",0,0,62,62);ghost=ghostRect.gameObject;
            ghostRect.pivot=new Vector2(.5f,.5f);ghostRect.anchorMin=ghostRect.anchorMax=new Vector2(.5f,.5f);
            var image=ghost.AddComponent<UnityEngine.UI.Image>();image.sprite=ProductionUiSkin.Item(ItemId);image.preserveAspect=true;image.raycastTarget=false;
            ghost.AddComponent<CanvasGroup>().blocksRaycasts=false;OnDrag(data);
        }
        public void OnDrag(PointerEventData data)
        {
            if(ghost==null)return;var canvas=ghost.GetComponentInParent<Canvas>();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform,data.position,canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera,out var p);ghostRect.anchoredPosition=p;
        }
        public void OnEndDrag(PointerEventData data){if(ghost!=null)Destroy(ghost);ghost=null;}
        private void OnDisable(){if(ghost!=null)Destroy(ghost);ghost=null;}
    }
    public sealed class InventoryEquipmentDrop:MonoBehaviour,IDropHandler
    {
        public ProgressionInventoryView Owner;public ItemKind Kind;
        public void OnDrop(PointerEventData data){var source=data.pointerDrag?.GetComponent<InventoryDragHandle>();if(source!=null&&source.Owner==Owner)Owner.TryEquipToSlot(source.ItemId,Kind);}
    }
    public sealed class InventoryBagDrop:MonoBehaviour,IDropHandler
    {
        public ProgressionInventoryView Owner;
        public void OnDrop(PointerEventData data){var source=data.pointerDrag?.GetComponent<InventoryDragHandle>();if(source!=null&&source.Owner==Owner&&source.FromEquipment)Owner.ReturnToBag(ItemCatalog.Find(source.ItemId,Owner.Flow.Session.Rules.Progression.Items).Kind);}
    }
}
