using UnityEngine;
namespace Aethernia
{
    public sealed class KingdomVisualLibrary : ScriptableObject
    {
        public BuildingPrefabBinding[] Improved;
        public GameObject FortressDetails,Palisade,Clue;
        public GameObject Smithy,BarracksFortressDetails;
        private static KingdomVisualLibrary cached;
        public static KingdomVisualLibrary Shared=>cached!=null?cached:(cached=Resources.Load<KingdomVisualLibrary>("AetherniaKingdomEvolution"));
        public GameObject Find(string id)
        {if(Improved==null)return null;foreach(var b in Improved)if(b.Id==id)return b.Prefab;return null;}
    }
}
