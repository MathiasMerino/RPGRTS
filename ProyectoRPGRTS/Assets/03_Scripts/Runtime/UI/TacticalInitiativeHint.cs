using UnityEngine;
using UnityEngine.EventSystems;

namespace Aethernia
{
    internal sealed class TacticalInitiativeHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public string Description { get; set; }
        public bool Focused { get; private set; }
        public void OnPointerEnter(PointerEventData _) { Focused=true; }
        public void OnPointerExit(PointerEventData _) { Focused=false; }
        private void OnDisable() { Focused=false; }
    }
}
