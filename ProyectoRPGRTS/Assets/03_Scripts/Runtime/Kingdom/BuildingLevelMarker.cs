using System.Linq;
using UnityEngine;

namespace Aethernia
{
    // Retains the original building object, colliders, GUID references and mutable record.
    public sealed class BuildingLevelMarker : MonoBehaviour
    {
        private BuildingRecord record;
        private GameSession session;
        private Transform hero;
        private Renderer[] original;
        private GameObject variant,fortification;
        private int seenLevel=-1,seenRealm=-1;
        private float nextTick;
        public int VisualTier=>record?.Id=="townhall"?Mathf.Max(seenLevel,Mathf.Clamp(seenRealm,1,3)):
            record?.Id=="barracks"&&seenLevel>=2&&seenRealm>=3?3:seenLevel;
        public GameObject ImprovedVisual=>variant;
        public void Configure(BuildingRecord building,GameSession game,Transform actor)
        {record=building;session=game;hero=actor;original=GetComponentsInChildren<Renderer>();Apply();}
        private void Update()
        {
            if(Time.time<nextTick||record==null)return;nextTick=Time.time+.5f;
            if(record.Level!=seenLevel||session.State.Kingdom.Level!=seenRealm)Apply();
        }
        private void Apply()
        {
            var library=KingdomVisualLibrary.Shared;
            seenLevel=record.Level;seenRealm=session.State.Kingdom.Level;
            var improved=record.Id=="townhall"?Mathf.Max(seenLevel,seenRealm)>=2:seenLevel>=2;
            if(variant==null&&improved&&library?.Find(record.Id)!=null)
                variant=Instantiate(library.Find(record.Id),transform,false);
            if(variant!=null)
            {
                variant.SetActive(improved);
                foreach(var renderer in original)if(renderer!=null)renderer.enabled=!improved;
            }
            // Tier three follows the existing kingdom level; no new persisted building level.
            var thirdTier=seenRealm>=3&&(record.Id=="townhall"||record.Id=="barracks"&&seenLevel>=2);
            if(thirdTier&&fortification==null&&library?.FortressDetails!=null)
            {
                fortification=Instantiate(record.Id=="barracks"&&library.BarracksFortressDetails!=null?library.BarracksFortressDetails:library.FortressDetails,transform,false);
                if(record.Id=="barracks")
                {
                    if(library.BarracksFortressDetails==null)fortification.transform.localScale*=.8f;
                    foreach(var collider in fortification.GetComponentsInChildren<Collider>())collider.enabled=false;
                }
            }
            if(fortification!=null)fortification.SetActive(thirdTier);
            RefreshCutaway();
            VisualWorld06Context.DressBuilding(this,record,session);
        }
        public void RefreshCutaway()
        {
            var cut=GetComponent<RoofCutaway>();if(cut==null||hero==null)return;
            bool Roof(Renderer r)
            {
                for(var at=r.transform;at!=null&&at!=transform;at=at.parent)
                    if(at.name.ToLowerInvariant().Contains("roof")||at.name.Contains("Tejas"))return true;
                return false;
            }
            cut.Configure(Camera.main,hero,GetComponentsInChildren<Renderer>().Where(Roof).ToArray());
        }
    }
}
