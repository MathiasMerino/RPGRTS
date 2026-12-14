using System.Collections.Generic;
using UnityEngine;
namespace Aethernia
{
    // Keep a low, textured footprint when the camera hides a solid wall or column.
    // This changes presentation only: colliders, navigation and line of sight remain intact.
    [DefaultExecutionOrder(115)]
    public sealed class CutawayFooting:MonoBehaviour
    {
        private RoofCutaway owner;private readonly List<Renderer> footings=new();
        public void Configure(RoofCutaway cutaway,Renderer[] sources)
        {
            if(owner!=null)return;owner=cutaway;
            foreach(var source in sources)
            {
                var filter=source.GetComponent<MeshFilter>();if(filter==null||filter.sharedMesh==null)continue;
                var node=new GameObject("Visible wall footing");node.transform.SetParent(source.transform,false);
                float height=Mathf.Max(.01f,filter.sharedMesh.bounds.size.y),scale=Mathf.Min(1,.28f/height);
                node.transform.localScale=new Vector3(1,scale,1);node.transform.localPosition=Vector3.up*(filter.sharedMesh.bounds.min.y*(1-scale)+.025f);
                node.AddComponent<MeshFilter>().sharedMesh=filter.sharedMesh;var renderer=node.AddComponent<MeshRenderer>();renderer.sharedMaterials=source.sharedMaterials;renderer.enabled=false;footings.Add(renderer);
            }
        }
        private void LateUpdate(){if(owner!=null)foreach(var view in footings)if(view!=null)view.enabled=owner.IsCutAway;}
    }
}
