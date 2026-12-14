using UnityEngine;
namespace Aethernia
{
    // Geometry belongs to its additive scene; the existing session owns all progress.
    public sealed class WorldRegionScene : MonoBehaviour
    {
        public int Region;
        public GameObject Visuals;
        public void SetVisible(bool value){if(Visuals!=null&&Visuals.activeSelf!=value)Visuals.SetActive(value);}
    }
}