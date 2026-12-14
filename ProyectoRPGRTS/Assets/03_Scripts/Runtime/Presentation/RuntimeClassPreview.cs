using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.EventSystems;
namespace Aethernia
{
    // Estudio visual aislado: no crea agentes, sesión, daño ni estado de partida.
    public sealed class RuntimeClassPreview:MonoBehaviour,IDragHandler,IScrollHandler
    {
        private CharacterVisualCatalog catalog;private RawImage image;private Image fallback;private DemoFrontEnd owner;private Canvas canvas;
        private static readonly HashSet<int> studioSlots=new();private int studioSlot=-1;
        private GameObject studio;private Camera view;private RenderTexture target;private string current;
        private bool poseReady;private bool interactive;private string currentRace;private GameObject visibilityRoot;
        private Material stageMaterial,floorMaterial;
        private float yaw,shownYaw,zoom=1.08f;
        public CharacterVisualModel Model {get;private set;}
        public bool IsShowing=>isActiveAndEnabled&&Model!=null&&studio!=null&&studio.activeSelf&&view.enabled;
        public void Configure(CharacterVisualCatalog value,string id,RawImage output,Image backup,bool allowOrbit=false,GameObject visibleWith=null)
        {
            visibilityRoot=visibleWith;catalog=value;image=output;fallback=backup;interactive=allowOrbit;owner=GetComponentInParent<DemoFrontEnd>();canvas=GetComponentInParent<Canvas>();
            while(!studioSlots.Add(++studioSlot)){}
            studio=new GameObject("Isolated character preview");studio.transform.position=new Vector3(studioSlot*40,-10000,0);studio.SetActive(false);
            var camera=new GameObject("Class preview camera");camera.transform.SetParent(studio.transform,false);view=camera.AddComponent<Camera>();view.enabled=false;view.orthographic=true;view.orthographicSize=1.08f;view.nearClipPlane=.01f;view.farClipPlane=15;view.cullingMask=1<<31;view.clearFlags=CameraClearFlags.SolidColor;view.backgroundColor=new Color(.12f,.14f,.14f);camera.transform.localPosition=new Vector3(2.2f,1.45f,4.5f);camera.transform.LookAt(studio.transform.position+Vector3.up*.92f);
            Light("Key",new Vector3(2,2.5f,3),1.15f,new Color(1,.92f,.82f));Light("Fill",new Vector3(-2,1.7f,1),.55f,new Color(.75f,.83f,1));
            Light("Rim",new Vector3(-1,2,-3),.7f,new Color(.85f,.9f,1));
            if(interactive){
                // Neutral studio presentation; old stone-stage prefab is preserved on disk.
                stageMaterial=new Material(Shader.Find("Universal Render Pipeline/Unlit"));stageMaterial.SetColor("_BaseColor",new Color(.10f,.12f,.13f));stageMaterial.SetInt("_Cull",0);
                var backdrop=GameObject.CreatePrimitive(PrimitiveType.Quad);backdrop.name="Neutral preview backdrop";backdrop.transform.SetParent(studio.transform,false);backdrop.transform.localPosition=new Vector3(0,2,-1.2f);backdrop.transform.localScale=new Vector3(10,8,1);Destroy(backdrop.GetComponent<Collider>());backdrop.GetComponent<Renderer>().sharedMaterial=stageMaterial;backdrop.layer=31;
                floorMaterial=new Material(Shader.Find("Universal Render Pipeline/Lit"));floorMaterial.SetColor("_BaseColor",new Color(.13f,.145f,.15f));floorMaterial.SetFloat("_Smoothness",.08f);
                var floor=GameObject.CreatePrimitive(PrimitiveType.Quad);floor.name="Matte studio floor";floor.transform.SetParent(studio.transform,false);floor.transform.localPosition=new Vector3(0,-.02f,0);floor.transform.localRotation=Quaternion.Euler(90,0,0);floor.transform.localScale=new Vector3(12,12,1);Destroy(floor.GetComponent<Collider>());floor.GetComponent<Renderer>().sharedMaterial=floorMaterial;floor.layer=31;
                // A soft contact cue uses nested matte discs, isolated from gameplay and model materials.
                for(int i=0;i<4;i++){
                    var disc=GameObject.CreatePrimitive(PrimitiveType.Cylinder);disc.name="Preview contact shade "+i;disc.transform.SetParent(studio.transform,false);disc.transform.localPosition=new Vector3(0,-.012f+i*.001f,0);disc.transform.localScale=new Vector3(.7f-i*.12f,.001f,.42f-i*.065f);Destroy(disc.GetComponent<Collider>());disc.layer=31;
                    var shade=new Material(stageMaterial);shade.SetColor("_BaseColor",new Color(.075f-i*.012f,.085f-i*.012f,.09f-i*.012f));disc.GetComponent<Renderer>().material=shade;
                }
            }
            ShowClass(id);EnsureTarget();
        }
        private void Light(string name,Vector3 at,float intensity,Color color)
        {
            var go=new GameObject(name);go.transform.SetParent(studio.transform,false);go.transform.localPosition=at;
            var light=go.AddComponent<Light>();light.type=LightType.Directional;light.intensity=intensity;light.color=color;
            light.shadows=LightShadows.None;light.cullingMask=1<<31;
            light.transform.LookAt(studio.transform.position+Vector3.up*.95f);
        }
        public void ShowClass(string id,string raceId=null)
        {
            if(studio==null||current==id&&currentRace==raceId&&Model!=null)return;
            if(Model!=null){Model.gameObject.SetActive(false);Destroy(Model.gameObject);Model=null;}
            var success=CharacterVisualFactory.TryCreate(catalog,id,studio.transform,out var model,out _,out _,raceId);Model=model;current=id;currentRace=raceId;poseReady=false;
            yaw=shownYaw=0;var height=Model?.GetComponent<RacialVisualIdentity>()?.HeightMeters??1.8f;
            zoom=Mathf.Clamp(height*.6f,.85f,1.2f);view.orthographicSize=zoom;
            view.transform.localPosition=new Vector3(2.2f,height*.80f,4.5f);view.transform.LookAt(studio.transform.position+Vector3.up*height*.5f);
            if(success){SetLayer(model.transform);model.BindActor(null);if(interactive)model.SetCombatPresentation(true);model.ApplyEquipment(new PrototypeState{ClassId=id,Health=1,Weapon=id=="warrior"?"training-sword":id=="mage"?"apprentice-staff":"novice-wraps",Armour="cloth"});}
            image.enabled=success;if(fallback!=null)fallback.enabled=!success;
        }
        private static void SetLayer(Transform node){node.gameObject.layer=31;foreach(Transform child in node)SetLayer(child);}
        private void EnsureTarget()
        {
            if(image==null||view==null)return;var scale=canvas==null?1:canvas.scaleFactor;var h=Mathf.Clamp(Mathf.RoundToInt(image.rectTransform.rect.height*scale),256,1536);var w=Mathf.Clamp(Mathf.RoundToInt(h*Mathf.Max(.1f,image.rectTransform.rect.width/Mathf.Max(1,image.rectTransform.rect.height))),visibilityRoot!=null?64:256,2048);
            if(target!=null&&target.width==w&&target.height==h)return;
            Release();target=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32){name="E17 class preview",useMipMap=false,antiAliasing=interactive?2:1};target.Create();view.targetTexture=target;image.texture=target;
        }
        private void LateUpdate(){if(studio==null)return;var visible=Model!=null&&(visibilityRoot!=null?visibilityRoot.activeInHierarchy:canvas!=null&&canvas.enabled&&owner!=null&&owner.Screen!=DemoScreen.None);if(studio.activeSelf!=visible)studio.SetActive(visible);view.enabled=visible;if(!visible){poseReady=false;return;}EnsureTarget();
            if(!poseReady){var driver=Model.GetComponent<HumanoidAnimationDriver>();if(driver!=null&&driver.CanAnimate){var a=driver.Rig.Animator;a.cullingMode=AnimatorCullingMode.AlwaysAnimate;a.enabled=true;a.Rebind();a.Update(0);driver.Profile.Idle.SampleAnimation(a.gameObject,.3f);if(a.HasState(0,Animator.StringToHash("Locomotion")))a.Play("Locomotion",0,0);a.Update(.01f);}poseReady=true;}
            if(!interactive)return;
            var blend=1-Mathf.Exp(-14*Time.unscaledDeltaTime);
            shownYaw=Mathf.LerpAngle(shownYaw,yaw,blend);
            view.orthographicSize=Mathf.Lerp(view.orthographicSize,zoom,blend);
            Model.transform.localRotation=Quaternion.Euler(0,shownYaw,0);
        }
        public void OnDrag(PointerEventData eventData)
        {
            if(interactive&&IsShowing&&eventData.button==PointerEventData.InputButton.Left)
                yaw=Mathf.Repeat(yaw-eventData.delta.x*.6f,360);
        }
        public void OnScroll(PointerEventData eventData)
        {
            if(interactive&&IsShowing)zoom=Mathf.Clamp(zoom-eventData.scrollDelta.y*.09f,Mathf.Clamp((Model?.GetComponent<RacialVisualIdentity>()?.HeightMeters??1.8f)*.48f,.65f,1.15f),1.8f);
        }
        private void OnEnable(){poseReady=false;}
        private void OnDisable(){if(studio!=null)studio.SetActive(false);if(view!=null)view.enabled=false;poseReady=false;}
        private void Release(){if(target==null)return;if(view!=null)view.targetTexture=null;if(image!=null)image.texture=null;target.Release();Destroy(target);target=null;}
        private void OnDestroy(){if(studio!=null)foreach(var renderer in studio.GetComponentsInChildren<Renderer>(true))if(renderer.gameObject.name.StartsWith("Preview contact shade"))Destroy(renderer.sharedMaterial);if(stageMaterial!=null)Destroy(stageMaterial);if(floorMaterial!=null)Destroy(floorMaterial);Release();if(studio!=null)Destroy(studio);if(studioSlot>=0)studioSlots.Remove(studioSlot);}
    }
}
