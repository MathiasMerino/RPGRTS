using UnityEngine;
namespace Aethernia
{
    internal static class Aethernia21Skin
    {
        internal static void Apply(Transform target)
        {
            var image=target.GetComponent<UnityEngine.UI.Image>();
            if(ProductionUiSkin.Art("Skin/Panel")!=null){var control=target.GetComponent<UnityEngine.UI.Button>();if(control!=null)ProductionUiSkin.Button(control);else ProductionUiSkin.Panel(image);return;}
            var sprite=Resources.Load<Sprite>("Aethernia21/WoodBronzePanel");
            if(image==null||sprite==null)return;
            image.sprite=sprite;image.type=UnityEngine.UI.Image.Type.Sliced;image.color=Color.white;
        }
    }
}