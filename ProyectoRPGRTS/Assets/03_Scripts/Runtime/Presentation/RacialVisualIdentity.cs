using UnityEngine;
namespace Aethernia
{
    // Geometry and rest skeleton already carry racial proportions. Do not scale them twice.
    public sealed class RacialVisualIdentity : MonoBehaviour
    {
        public string RaceId,ClassId;
        public float HeightMeters;
        public bool DerivedFromExisting=true;
        public bool PreserveNativeScale;
        public bool ProvisionalFallback;
    }
}