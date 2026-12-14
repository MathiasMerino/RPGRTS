using UnityEngine;
namespace Aethernia
{
    // The eastern visual backdrop overlaps an existing dungeon floor. Never offset actors or physics.
    public sealed class RuinsGroundAlignment:MonoBehaviour
    {
        private Terrain tile;private TerrainData original;
        private Renderer underlay;private bool wasEnabled,wasForcedOff,wasActive;private Vector3 originalPosition;
        public bool Applied=>tile!=null&&tile.terrainData==WorldExpansionRules.Shared?.RuinsOpeningTerrain;
        public bool ContinuousFloor=>underlay!=null&&underlay.enabled&&underlay.gameObject.activeInHierarchy;
        public void Configure()
        {
            var rules=WorldExpansionRules.Shared;
            if(rules?.EasternTerrain==null||rules.RuinsOpeningTerrain==null)return;
            foreach(var candidate in Terrain.activeTerrains)
            {
                if(candidate.name!="Tripo 03 · reserva oriental"||candidate.terrainData!=rules.EasternTerrain)continue;
                var collider=candidate.GetComponent<TerrainCollider>();
                if(collider!=null&&collider.enabled)continue;
                tile=candidate;original=tile.terrainData;tile.terrainData=rules.RuinsOpeningTerrain;tile.Flush();break;
            }
            if(tile==null)return;
            var dungeon=GameObject.Find("E14 Ruinas del Umbral · provisional");
            var floor=dungeon==null?null:dungeon.transform.Find("Stone floor surface");
            if(floor==null||(underlay=floor.GetComponent<Renderer>())==null)return;
            wasActive=floor.gameObject.activeSelf;wasEnabled=underlay.enabled;wasForcedOff=underlay.forceRenderingOff;
            originalPosition=floor.position;floor.gameObject.SetActive(true);underlay.enabled=true;underlay.forceRenderingOff=false;
            // Decorative slabs have gaps. Reuse their original solid visual floor a few cm below them.
            floor.position=new Vector3(originalPosition.x,-.04f,originalPosition.z);
        }
        private void OnDestroy()
        {
            if(tile!=null&&original!=null){tile.terrainData=original;tile.Flush();}
            if(underlay!=null){underlay.transform.position=originalPosition;underlay.enabled=wasEnabled;underlay.forceRenderingOff=wasForcedOff;underlay.gameObject.SetActive(wasActive);}
        }
    }
}
