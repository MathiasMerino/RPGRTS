using UnityEngine;
namespace Aethernia
{
    // Per-instance presentation tint; shared materials, actor, rig and gameplay remain intact.
    public sealed class VillagerAppearance : MonoBehaviour
    {
        [SerializeField] private Color tint=Color.white;
        public void Configure(Color value){tint=value;Apply();}
        void OnEnable()=>Apply();
        void Apply()
        {
            var block=new MaterialPropertyBlock();
            foreach(var r in GetComponentsInChildren<Renderer>())
            {
                if(r.sharedMaterial==null||!r.sharedMaterial.HasProperty("_BaseColor"))continue;
                r.GetPropertyBlock(block);block.SetColor("_BaseColor",r.sharedMaterial.GetColor("_BaseColor")*tint);r.SetPropertyBlock(block);block.Clear();
            }
        }
    }
}