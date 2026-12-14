using UnityEngine;
using UnityEngine.AI;
namespace Aethernia
{
    // Geometry and navigation belong to this additive scene; progress stays in the shared session.
    public sealed class WorldRegionScene : MonoBehaviour
    {
        public int Region;
        public GameObject Visuals;
        public NavMeshData Navigation;
        private NavMeshDataInstance navigationInstance;
        public void SetVisible(bool value)
        {
            if(value&&Navigation!=null&&!navigationInstance.valid)navigationInstance=NavMesh.AddNavMeshData(Navigation);
            if(!value)RemoveNavigation();
            if(Visuals!=null&&Visuals.activeSelf!=value)Visuals.SetActive(value);
        }
        private void RemoveNavigation(){if(navigationInstance.valid)navigationInstance.Remove();navigationInstance=default;}
        private void OnDisable()=>RemoveNavigation();
        private void OnDestroy()=>RemoveNavigation();
    }
}
