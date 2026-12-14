using TMPro;
using UnityEngine;
namespace Aethernia
{
    public sealed class LootBeacon:MonoBehaviour
    {
        private DemoFlow flow;private LineRenderer halo;private Transform label;private Color tint;private float phase;
        public void Configure(DemoFlow owner,string item)
        {
            flow=owner;tint=item=="warden-sigil"?new Color(.75f,.48f,1):item=="tempered-blade"||item=="runic-focus"?new Color(.4f,.7f,1):new Color(.84f,.78f,.57f);
            var ring=new GameObject("Loot halo");ring.transform.SetParent(transform,false);halo=ring.AddComponent<LineRenderer>();halo.sharedMaterial=FindAnyObjectByType<CombatFeedbackPresenter>()?.SharedEffectMaterial;halo.useWorldSpace=false;halo.loop=true;halo.widthMultiplier=.025f;halo.positionCount=24;
            for(int i=0;i<24;i++){float a=i*Mathf.PI*2/24;halo.SetPosition(i,new Vector3(Mathf.Cos(a)*.4f,.04f,Mathf.Sin(a)*.4f));}
            var go=new GameObject("Nearby loot name");go.transform.SetParent(transform,false);go.transform.localPosition=Vector3.up*.85f;
            var text=go.AddComponent<TextMeshPro>();text.font=flow.Front.Font;flow.Front.Typography?.Apply(text,TypographyRole.Hud);text.text=WorldOperations.ItemTitle(item);text.fontSize=2.5f;text.alignment=TextAlignmentOptions.Center;text.color=tint;text.rectTransform.sizeDelta=new Vector2(4,.6f);label=go.transform;
        }
        private void LateUpdate()
        {
            if(flow==null||halo==null)return;phase+=Time.unscaledDeltaTime*2;var c=tint;c.a=.5f+Mathf.Sin(phase)*.16f;halo.startColor=halo.endColor=c;
            bool near=Vector3.Distance(flow.Director.Hero.transform.position,transform.position)<4;label.gameObject.SetActive(near);if(near)label.rotation=flow.CameraRig.transform.rotation;
        }
    }
}
