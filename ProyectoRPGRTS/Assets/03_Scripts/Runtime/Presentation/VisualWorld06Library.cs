using System;
using UnityEngine;
namespace Aethernia
{
    [Serializable]public sealed class VisualArt06Entry {public string Id;public GameObject Prefab;public Vector3 Size;}
    [Serializable]public sealed class VisualMaterial06Swap {public Material Source,Replacement;}
    [CreateAssetMenu(menuName="Aethernia/Visual World 06")]
    public sealed class VisualWorld06Library:ScriptableObject
    {
        public VisualArt06Entry[] Pieces=Array.Empty<VisualArt06Entry>();
        public VisualMaterial06Swap[] MaterialSkins=Array.Empty<VisualMaterial06Swap>();
        public Material Timber,Stone,Grass,Dirt;
        public TerrainData SettlementTerrain;
        public GameObject RusticContainer;
        public GameObject Find(string id)=>Array.Find(Pieces,p=>p.Id==id)?.Prefab;
        public Material Skin(Material source)=>Array.Find(MaterialSkins,p=>p.Source==source)?.Replacement??source;
    }
}
