using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace Aethernia
{
    // Infrequent terrain render, never a second simulation or a continuously running camera.
    public sealed class MiniMapTerrainSnapshot:MonoBehaviour
    {
        private UnityEngine.UI.RawImage image;private Camera capture;private RenderTexture texture;private string previousKey;
        private readonly List<Renderer> hidden=new();private readonly List<bool> rendering=new();
        private readonly List<Canvas> canvases=new();private readonly List<bool> enabledCanvases=new();
        public int CaptureCount{get;private set;}public RenderTexture Texture=>texture;
        public void Configure(RectTransform map)
        {
            var r=DemoWidgets.Stretch(map,"Terrain snapshot");r.SetAsFirstSibling();image=r.gameObject.AddComponent<UnityEngine.UI.RawImage>();
            image.raycastTarget=false;image.color=new Color(.90f,.96f,.90f,1);
        }
        public void Refresh(Vector2 min,Vector2 max,string key)
        {
            if(image==null||previousKey==key)return;
            int width=384,height=Mathf.Clamp(Mathf.RoundToInt(384*(max.y-min.y)/(max.x-min.x)),192,384);
            if(capture==null)
            {
                var go=new GameObject("Minimap terrain capture");go.hideFlags=HideFlags.HideAndDontSave;
                capture=go.AddComponent<Camera>();capture.enabled=false;capture.orthographic=true;capture.clearFlags=CameraClearFlags.SolidColor;capture.backgroundColor=new Color(.08f,.10f,.08f);capture.cullingMask=~(1<<5);capture.allowHDR=false;capture.allowMSAA=false;
                var data=go.AddComponent<UniversalAdditionalCameraData>();data.renderPostProcessing=false;data.renderShadows=false;data.volumeLayerMask=0;
            }
            if(texture==null||texture.width!=width||texture.height!=height)
            {
                if(texture!=null){texture.Release();Destroy(texture);}
                texture=new RenderTexture(width,height,24,RenderTextureFormat.ARGB32){name="Cached minimap terrain",filterMode=FilterMode.Bilinear};
                texture.Create();image.texture=texture;
            }
            capture.targetTexture=texture;capture.aspect=(float)width/height;capture.orthographicSize=(max.y-min.y)*.5f;
            capture.nearClipPlane=.1f;capture.farClipPlane=100;
            capture.transform.SetPositionAndRotation(new Vector3((min.x+max.x)*.5f,45,(min.y+max.y)*.5f),Quaternion.Euler(90,0,0));
            hidden.Clear();rendering.Clear();canvases.Clear();enabledCanvases.Clear();
            var unique=new HashSet<Renderer>();
            void HideRenderer(Renderer r){if(r==null||!unique.Add(r))return;hidden.Add(r);rendering.Add(r.forceRenderingOff);r.forceRenderingOff=true;}
            try
            {
                // Terrain snapshots must not reveal enemies, hidden pickups or world labels.
                foreach(var unit in Object.FindObjectsByType<ExplorationUnit>())
                {
                    foreach(var r in unit.GetComponentsInChildren<Renderer>())HideRenderer(r);
                    foreach(var canvas in unit.GetComponentsInChildren<Canvas>()){canvases.Add(canvas);enabledCanvases.Add(canvas.enabled);canvas.enabled=false;}
                }
                foreach(var p in Object.FindObjectsByType<InteractionPoint>())
                    if(p.ContextAction=="Abrir"||p.ContextAction=="Recoger")foreach(var r in p.GetComponentsInChildren<Renderer>())HideRenderer(r);
                foreach(var text in Object.FindObjectsByType<TMPro.TextMeshPro>())HideRenderer(text.GetComponent<Renderer>());
                RenderPipeline.SubmitRenderRequest(capture,new UniversalRenderPipeline.SingleCameraRequest{destination=texture});
                CaptureCount++;previousKey=key;
            }
            finally
            {
                for(int i=0;i<hidden.Count;i++)if(hidden[i]!=null)hidden[i].forceRenderingOff=rendering[i];
                for(int i=0;i<canvases.Count;i++)if(canvases[i]!=null)canvases[i].enabled=enabledCanvases[i];
            }
        }
        private void OnDestroy()
        {if(capture!=null)Destroy(capture.gameObject);if(texture!=null){texture.Release();Destroy(texture);}}
    }
}