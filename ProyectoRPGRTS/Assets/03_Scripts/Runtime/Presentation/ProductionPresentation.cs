using UnityEngine;
using UnityEngine.AI;
namespace Aethernia
{
    // Adapts existing persistent equipment and dungeon rewards to 3D views.
    // It owns neither item statistics nor reward eligibility.
    [DefaultExecutionOrder(760)]
    public sealed class ProductionPresentation:MonoBehaviour
    {
        private DemoFlow flow;private CharacterVisualModel currentModel;private GameObject accessory,loot;
        private Transform charmAnchor;private Renderer[] accessoryRenderers;private MaterialPropertyBlock tint;
        private PrototypeState previousState;private float nextCheck;
        public GameObject AccessoryView=>accessory;
        public InteractionPoint LootPoint=>loot!=null?loot.GetComponent<InteractionPoint>():null;
        private void Start(){flow=GetComponent<DemoFlow>();flow.Session.AdditionalInteraction+=Interact;var rts=gameObject.GetComponent<ProductionRtsSelectionView>()??gameObject.AddComponent<ProductionRtsSelectionView>();rts.Flow=flow;var resources=gameObject.GetComponent<ProductionResourceView>()??gameObject.AddComponent<ProductionResourceView>();resources.Flow=flow;var journal=gameObject.GetComponent<ProductionJournalView>()??gameObject.AddComponent<ProductionJournalView>();journal.Flow=flow;if(GetComponent<Chapter01Flow>()!=null){var occlusion=GetComponent<TacticalOcclusion>()??gameObject.AddComponent<TacticalOcclusion>();occlusion.Configure(flow);var drops=gameObject.GetComponent<EnemyLootPresenter>()??gameObject.AddComponent<EnemyLootPresenter>();drops.Configure(flow,EnemyLootRules.Shared);}Refresh();}
        private void OnDestroy(){if(flow!=null){flow.Session.AdditionalInteraction-=Interact;}if(loot!=null)Destroy(loot);}
        private void LateUpdate(){if(flow!=null&&Time.unscaledTime>=nextCheck){nextCheck=Time.unscaledTime+.15f;Refresh();}}
        private bool? Interact(string id,string title)
        {
            if(id!="production06-guardian-loot")return null;
            if(!flow.Session.ClaimLoot())return false;
            if(loot!=null)loot.SetActive(false);flow.Director.Save(flow.SlotPath);return true;
        }
        private void Refresh()
        {
            if(flow.Session.State!=previousState){previousState=flow.Session.State;if(loot!=null)Destroy(loot);loot=null;}
            var model=flow.Director.Hero.GetComponent<CharacterVisualPresenter>()?.Model;
            if(model!=currentModel){if(accessory!=null)Destroy(accessory);accessory=null;charmAnchor=null;currentModel=model;}
            var state=flow.Session.State;
            bool show=flow.IsPlaying&&(state.Accessory=="pilgrim-charm"||state.Accessory=="warden-sigil");
            if(show&&model!=null&&accessory==null)CreateAccessory(model,state);
            if(accessory!=null){accessory.SetActive(show);if(show){tint??=new MaterialPropertyBlock();tint.SetColor("_BaseColor",state.Accessory=="warden-sigil"?new Color(.80f,.88f,1):Color.white);foreach(var r in accessoryRenderers)r.SetPropertyBlock(tint);}}
            bool pending=state.Facts.Contains(EquipmentOperations.LootPending)&&!state.Facts.Contains(EquipmentOperations.LootClaimed);
            if(pending&&loot==null&&flow.IsPlaying)CreateLoot();
            if(loot!=null)loot.SetActive(pending&&flow.IsPlaying&&flow.Session.Mode==PrototypeMode.Exploration&&!flow.Session.Paused);
        }
        private void CreateAccessory(CharacterVisualModel model,PrototypeState state)
        {
            var rig=model.GetComponent<HumanoidAnimationDriver>()?.Rig.Animator;if(rig==null||!rig.isInitialized||!rig.isHuman)return;
            var bone=rig.GetBoneTransform(HumanBodyBones.UpperChest)??rig.GetBoneTransform(HumanBodyBones.Chest);
            var neck=rig.GetBoneTransform(HumanBodyBones.Neck);var prefab=Resources.Load<GameObject>("AetherniaProduction06/Equipment/PilgrimCharm");if(bone==null||prefab==null)return;
            float size=state.RaceId=="dwarf"?.90f:state.RaceId=="orc"?1.1f:1;
            charmAnchor=new GameObject("Accessory socket - upper chest").transform;charmAnchor.SetParent(bone,false);
            var left=rig.GetBoneTransform(HumanBodyBones.LeftUpperArm);var right=rig.GetBoneTransform(HumanBodyBones.RightUpperArm);
            var up=neck!=null?(neck.position-bone.position).normalized:model.transform.up;
            var across=left!=null&&right!=null?(right.position-left.position).normalized:model.transform.right;
            var facing=Vector3.Cross(across,up).normalized;if(facing.sqrMagnitude<.5f)facing=model.transform.forward;
            across=Vector3.Cross(up,facing).normalized;
            var centre=neck!=null?neck.position-up*(.22f*size):bone.position;
            float depth=MeasureChestFront(model,centre,size,across,up,facing);
            charmAnchor.position=centre+facing*depth;
            charmAnchor.rotation=Quaternion.LookRotation(facing,up);
            accessory=Instantiate(prefab,charmAnchor,false);accessory.name="Equipped pilgrim talisman";
            var scale=charmAnchor.lossyScale;accessory.transform.localScale=new Vector3(size/Mathf.Max(.0001f,Mathf.Abs(scale.x)),size/Mathf.Max(.0001f,Mathf.Abs(scale.y)),size/Mathf.Max(.0001f,Mathf.Abs(scale.z)));
            accessoryRenderers=accessory.GetComponentsInChildren<Renderer>();
            var cord=new GameObject("Leather neck cord");cord.transform.SetParent(accessory.transform,false);
            var line=cord.AddComponent<LineRenderer>();line.useWorldSpace=false;line.positionCount=3;
            line.SetPositions(new[]{new Vector3(-.055f,.17f,-.035f),new Vector3(0,.050f,.01f),new Vector3(.055f,.17f,-.035f)});
            line.widthMultiplier=.003f;line.numCornerVertices=3;line.numCapVertices=3;line.sharedMaterial=Resources.Load<Material>("AetherniaProduction06/Equipment/NeckCord");line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        private static float MeasureChestFront(CharacterVisualModel model,Vector3 centre,float size,Vector3 across,Vector3 up,Vector3 facing)
        {
            float distance=.12f*size;
            var baked=new Mesh();
            try
            {
                foreach(var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>())
                {
                    if(!skin.enabled||!skin.gameObject.activeInHierarchy)continue;
                    skin.BakeMesh(baked);
                    foreach(var v in baked.vertices)
                    {
                        var delta=skin.transform.TransformPoint(v)-centre;
                        if(Mathf.Abs(Vector3.Dot(delta,across))>.075f*size||Mathf.Abs(Vector3.Dot(delta,up))>.045f*size)continue;
                        distance=Mathf.Max(distance,Vector3.Dot(delta,facing)+.018f*size);
                    }
                    baked.Clear();
                }
            }
            finally{Destroy(baked);}
            return Mathf.Clamp(distance,.12f*size,.35f*size);
        }
        private void CreateLoot()
        {
            var prefab=Resources.Load<GameObject>("AetherniaProduction06/Equipment/LootBag");if(prefab==null)return;
            var at=flow.Director.Hero.transform.position+flow.Director.Hero.transform.forward*1.3f;
            if(NavMesh.SamplePosition(at,out var point,2,NavMesh.AllAreas))at=point.position;
            loot=Instantiate(prefab,at+Vector3.up*.015f,Quaternion.identity);loot.name="Botín pendiente del guardián";
            var interaction=loot.AddComponent<InteractionPoint>();interaction.Configure("production06-guardian-loot","Botín del guardián");interaction.ConfigureContextAction("Recoger");
            var trigger=loot.AddComponent<SphereCollider>();trigger.isTrigger=true;trigger.center=Vector3.up*.18f;trigger.radius=.22f;
        }
    }
}
