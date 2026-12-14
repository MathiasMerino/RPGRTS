using System;using System.Collections.Generic;using TMPro;using UnityEngine;
namespace Aethernia
{
    // The combat has already rolled. This is a deterministic presentation of its immutable resolution.
    public sealed class CombatDiceView:MonoBehaviour
    {
        const int Layer=30;GuidedIntroduction guide;DemoFlow flow;RectTransform panel;CanvasGroup panelFade;TMP_Text equation;Camera camera;RenderTexture texture;GameObject stage,die;Material metal,floorMaterial;Mesh geometry;Quaternion end;Vector3 home;float started=-100;bool settled;readonly Queue<CombatResolution> pending=new();readonly Vector3[] normals=new Vector3[20];
        public CombatResolution LastResult{get;private set;}public int FacingValue{get;private set;}public int PresentedRolls{get;private set;}public bool Animating=>panel!=null&&panel.gameObject.activeSelf&&!settled;public Mesh DieGeometry=>geometry;
        public void Configure(GuidedIntroduction source,DemoWidgets ui)
        {
            guide=source;flow=guide.Flow;panel=DemoWidgets.Rect(flow.ExistingHud.transform,"Native D20 presentation",0,0,252,154);panel.anchorMin=panel.anchorMax=panel.pivot=new Vector2(1,1);panel.anchoredPosition=new Vector2(-16,-346);ui.Surface(panel,new Color(.035f,.028f,.018f,.95f));Aethernia21Skin.Apply(panel);panelFade=panel.gameObject.AddComponent<CanvasGroup>();
            foreach(var image in panel.GetComponentsInChildren<UnityEngine.UI.Graphic>())image.raycastTarget=false;
            ui.Text(panel,"Dice title","TIRADA REAL · D20",12,8,228,22,15,TypographyRole.Heading).color=ui.Gold;
            var picture=DemoWidgets.Rect(panel,"Real D20 render",6,34,94,100).gameObject.AddComponent<UnityEngine.UI.RawImage>();picture.raycastTarget=false;
            equation=ui.Text(panel,"Native roll equation","",106,34,138,98,13);equation.enableAutoSizing=true;equation.fontSizeMin=11;equation.fontSizeMax=13;equation.raycastTarget=false;
            var speed=ui.Button(panel,"Accelerate dice","Acelerar",110,124,126,24,()=>guide.SetPreference("dice",1));var caption=speed.GetComponentInChildren<TMP_Text>();caption.fontSize=12;caption.enableAutoSizing=true;caption.fontSizeMin=10;caption.fontSizeMax=12;
            stage=new GameObject("Pooled D20 studio");stage.transform.SetParent(transform,false);stage.transform.position=new Vector3(6000,5000,6000);
            die=new GameObject("Twenty-sided numbered die");die.layer=Layer;die.transform.SetParent(stage.transform,false);home=new Vector3(0,.85f,0);die.transform.localPosition=home;
            metal=new Material(Shader.Find("Universal Render Pipeline/Lit"));metal.SetColor("_BaseColor",new Color(.39f,.24f,.095f));metal.SetFloat("_Metallic",.55f);metal.SetFloat("_Smoothness",.32f);
            geometry=CreateDie(out var centres,out var faceNormals);Array.Copy(faceNormals,normals,20);die.AddComponent<MeshFilter>().sharedMesh=geometry;die.AddComponent<MeshRenderer>().sharedMaterial=metal;
            for(int i=0;i<20;i++){var label=new GameObject("Face "+(i+1));label.layer=Layer;label.transform.SetParent(die.transform,false);label.transform.localPosition=centres[i]+normals[i]*.012f;label.transform.localRotation=Quaternion.LookRotation(-normals[i],Vector3.ProjectOnPlane(Vector3.up,normals[i]).normalized);label.transform.localScale=Vector3.one*.65f;var text=label.AddComponent<TextMeshPro>();text.font=TMP_Settings.defaultFontAsset;text.text=(i+1).ToString();text.color=new Color(1,.91f,.66f);text.fontSize=4;text.alignment=TextAlignmentOptions.Center;text.rectTransform.sizeDelta=new Vector2(6,3);text.ForceMeshUpdate();text.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;}
            var ground=GameObject.CreatePrimitive(PrimitiveType.Cube);ground.name="Dice landing surface";ground.layer=Layer;ground.transform.SetParent(stage.transform,false);ground.transform.localPosition=new Vector3(0,-.08f,0);ground.transform.localScale=new Vector3(4,.1f,4);Destroy(ground.GetComponent<Collider>());floorMaterial=new Material(metal);floorMaterial.SetColor("_BaseColor",new Color(.055f,.042f,.027f));floorMaterial.SetFloat("_Metallic",0);ground.GetComponent<MeshRenderer>().sharedMaterial=floorMaterial;
            Light("Warm key",new Vector3(-2,3,-2),1.8f,new Color(1,.84f,.6f));Light("Cool fill",new Vector3(2,1,-1),.8f,new Color(.68f,.78f,1));
            var cam=new GameObject("D20 only camera");cam.transform.SetParent(stage.transform,false);cam.transform.localPosition=new Vector3(0,2.2f,-3.9f);camera=cam.AddComponent<Camera>();camera.enabled=false;camera.cullingMask=1<<Layer;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(0,0,0,0);camera.nearClipPlane=.1f;camera.farClipPlane=12;camera.fieldOfView=32;camera.transform.LookAt(stage.transform.position+home);texture=new RenderTexture(384,384,24,RenderTextureFormat.ARGB32){name="D20 pooled render"};texture.Create();camera.targetTexture=texture;picture.texture=texture;
            flow.Director.Encounter.ActionResolved+=Rolled;flow.Director.Encounter.GroupActionResolved+=Rolled;panel.gameObject.SetActive(false);
        }
        void Light(string name,Vector3 local,float power,Color color){var o=new GameObject(name);o.transform.SetParent(stage.transform,false);o.transform.localPosition=local;var l=o.AddComponent<Light>();l.type=LightType.Point;l.intensity=power;l.range=7;l.color=color;l.cullingMask=1<<Layer;l.shadows=LightShadows.Soft;}
        void Rolled(CombatFeedback feedback){var r=feedback.Result;if(!r.Accepted||r.Roll<1||r.Roll>20)return;if(pending.Count>=6)pending.Dequeue();pending.Enqueue(r);}
        void Begin(CombatResolution result)
        {
            LastResult=result;FacingValue=0;settled=false;started=Time.unscaledTime;panel.gameObject.SetActive(true);flow.Front.Audio?.Play(FeedbackSound.Select,Vector3.zero,true);panel.Find("Dice title").GetComponent<TMP_Text>().text=result.Actor==CombatSide.Player?"TU TIRADA · D20":"TIRADA RIVAL · D20";var facing=(camera.transform.position-(stage.transform.position+home)).normalized;end=Quaternion.FromToRotation(normals[result.Roll-1],facing);var up=end*Vector3.ProjectOnPlane(Vector3.up,normals[result.Roll-1]).normalized;var desired=Vector3.ProjectOnPlane(camera.transform.up,facing).normalized;end=Quaternion.AngleAxis(Vector3.SignedAngle(up,desired,facing),facing)*end;equation.text="El combate ya ha calculado la tirada…";PresentedRolls++;
        }
        void Update()
        {
            if(flow==null)return;if(!flow.IsPlaying){pending.Clear();panel.gameObject.SetActive(false);return;}
            bool covered=flow.ExistingHud.CompactView.WindowOpen||flow.Session.WorldUiOpen||flow.Front.Screen!=DemoScreen.None;
            panelFade.alpha=covered?0:1;panelFade.interactable=!covered;panelFade.blocksRaycasts=!covered;
            // Preserve the immutable roll and pause only its presentation while a modal covers it.
            if(covered){if(panel.gameObject.activeSelf)started+=Time.unscaledDeltaTime;return;}
            if(!panel.gameObject.activeSelf){if(pending.Count==0)return;Begin(pending.Dequeue());}
            float duration=guide.FastDice ? .25f : .9f;float t=Mathf.Clamp01((Time.unscaledTime-started)/duration);
            if(!settled)
            {
                var spin=Quaternion.Euler((1-t)*760,(1-t)*510,(1-t)*620);die.transform.rotation=end*spin;die.transform.localPosition=home+Vector3.up*(Mathf.Sin(t*Mathf.PI)*.7f+(1-t)*.45f);
                if(t>=1){settled=true;FacingValue=LastResult.Roll;die.transform.rotation=end;die.transform.localPosition=home;equation.text=$"D20 = {LastResult.Roll}\nBonificación = {LastResult.Modifier:+0;-0;0}\nTotal = {LastResult.Roll+LastResult.Modifier}\nDefensa = {LastResult.Defense}\n<b>{(LastResult.Hit?"IMPACTO":"FALLO")}</b>";guide.ObservePresentedDie(LastResult);flow.Front.Audio?.Play(FeedbackSound.Block,Vector3.zero,true);}
                camera.Render();
            }
            if(settled&&Time.unscaledTime-started>duration+(guide.FastDice ? .6f : 1.65f)){panel.gameObject.SetActive(false);}
        }
        public static Mesh CreateDie(out Vector3[] centres,out Vector3[] normals)
        {
            float t=(1+Mathf.Sqrt(5))/2;var v=new[]{new Vector3(-1,t,0),new Vector3(1,t,0),new Vector3(-1,-t,0),new Vector3(1,-t,0),new Vector3(0,-1,t),new Vector3(0,1,t),new Vector3(0,-1,-t),new Vector3(0,1,-t),new Vector3(t,0,-1),new Vector3(t,0,1),new Vector3(-t,0,-1),new Vector3(-t,0,1)};
            int[] faces={0,11,5,0,5,1,0,1,7,0,7,10,0,10,11,1,5,9,5,11,4,11,10,2,10,7,6,7,1,8,3,9,4,3,4,2,3,2,6,3,6,8,3,8,9,4,9,5,2,4,11,6,2,10,8,6,7,9,8,1};
            var vertices=new Vector3[60];var indices=new int[60];centres=new Vector3[20];normals=new Vector3[20];
            for(int i=0;i<20;i++){var a=v[faces[i*3]].normalized*.78f;var b=v[faces[i*3+1]].normalized*.78f;var c=v[faces[i*3+2]].normalized*.78f;var n=Vector3.Cross(b-a,c-a).normalized;if(Vector3.Dot(n,a)<0){(b,c)=(c,b);n=-n;}vertices[i*3]=a;vertices[i*3+1]=b;vertices[i*3+2]=c;for(int j=0;j<3;j++)indices[i*3+j]=i*3+j;centres[i]=(a+b+c)/3;normals[i]=n;}
            var mesh=new Mesh{name="Original numbered icosahedron D20"};mesh.vertices=vertices;mesh.triangles=indices;mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
        }
        void OnDestroy(){if(flow!=null){flow.Director.Encounter.ActionResolved-=Rolled;flow.Director.Encounter.GroupActionResolved-=Rolled;}if(camera!=null)camera.targetTexture=null;if(texture!=null){texture.Release();Destroy(texture);}if(geometry!=null)Destroy(geometry);if(metal!=null)Destroy(metal);if(floorMaterial!=null)Destroy(floorMaterial);if(stage!=null)Destroy(stage);}
    }
}
