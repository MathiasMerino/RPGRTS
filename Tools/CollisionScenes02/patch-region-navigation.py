from pathlib import Path
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/WorldV10/WorldRegionScene.cs')
p.write_text('''using UnityEngine;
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
''',encoding='utf-8')
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/WorldV10/WorldV10.cs');s=p.read_text(encoding='utf-8-sig')
s=s.replace('        readonly List<Renderer> hiddenLegacy=new();','''        readonly List<Renderer> hiddenLegacy=new();
        readonly List<Collider> coveredLegacySolids=new();
        Unity.AI.Navigation.NavMeshSurface legacyNavigation;
        bool legacyNavigationEnabled,legacyCaptured,legacyCovered;
        void SetLegacyCollision(bool covered)
        {
            if(!legacyCaptured)
            {
                legacyCaptured=true;
                foreach(var root in gameObject.scene.GetRootGameObjects())
                {
                    if(!root.name.StartsWith("E14 Ruinas",StringComparison.Ordinal))continue;
                    legacyNavigation=root.GetComponent<Unity.AI.Navigation.NavMeshSurface>();
                    legacyNavigationEnabled=legacyNavigation!=null&&legacyNavigation.enabled;
                    foreach(var c in root.GetComponentsInChildren<Collider>(true))
                        if(c.enabled&&!c.isTrigger&&c.bounds.max.y>.12f)coveredLegacySolids.Add(c);
                }
            }
            if(legacyCovered==covered)return;
            legacyCovered=covered;
            foreach(var c in coveredLegacySolids)if(c!=null)c.enabled=!covered;
            if(legacyNavigation!=null)legacyNavigation.enabled=!covered&&legacyNavigationEnabled;
        }
        void RebindRegionalAgents()
        {
            foreach(var agent in UnityEngine.Object.FindObjectsByType<NavMeshAgent>())
            {
                var position=agent.transform.position;
                if(!agent.enabled||position.x<65||position.x>97||Mathf.Abs(position.z)>12)continue;
                var filter=new NavMeshQueryFilter{agentTypeID=agent.agentTypeID,areaMask=agent.areaMask};
                if(NavMesh.SamplePosition(position,out var hit,1,filter))agent.Warp(hit.position);
            }
        }''')
s=s.replace('            Region=value;foreach(var part in regions)part.SetVisible(part.Region==Region);','''            bool changed=value!=Region;
            Region=value;foreach(var part in regions)part.SetVisible(part.Region==Region);
            bool ownsNavigation=Region>=3&&regions.Exists(part=>part.Region==Region&&part.Navigation!=null);
            bool collisionChanged=legacyCovered!=ownsNavigation;
            SetLegacyCollision(ownsNavigation);
            if(ownsNavigation&&(changed||collisionChanged))RebindRegionalAgents();''')
s=s.replace('            // Keep native collision/navigation/interaction objects; only their old blockout rendering is covered.','            // Retain legacy interactions and floor; the visible region owns its solids and navigation.')
s=s.replace('            foreach(var r in hiddenLegacy)if(r!=null)r.forceRenderingOff=false;','            SetLegacyCollision(false);\n            foreach(var r in hiddenLegacy)if(r!=null)r.forceRenderingOff=false;')
assert 'bool ownsNavigation' in s
p.write_text(s,encoding='utf-8')
print('Region-owned navigation and reversible legacy solids switching implemented')
