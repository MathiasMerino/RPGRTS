using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
namespace Aethernia
{
    // Bridges optional activities and notices to the existing interaction, chapter and save systems.
    public sealed class KingdomManagementWorld:MonoBehaviour
    {
        DemoFlow flow;GameObject markers,toast;CanvasGroup alpha;TMP_Text caption;float until,next;
        sealed class LevelNotice {public readonly string Text;public readonly RecruitRecord Companion;public readonly int Before,After;public LevelNotice(string text,RecruitRecord companion=null,int before=0,int after=0){Text=text;Companion=companion;Before=before;After=after;}}
        PrototypeState observed;readonly Dictionary<string,int> companionLevels=new();readonly Queue<LevelNotice> notices=new();
        LevelCelebrationView celebration;
        public static readonly Vector3 DepotPosition=PlayerSettlementTravel.Origin+new Vector3(-18.4f,0,-11);
        public static readonly Vector3 SupplyPosition=PlayerSettlementTravel.Origin+new Vector3(18.4f,0,-11);
        public int LevelNotices {get;private set;}
        public bool NoticeVisible=>celebration!=null?celebration.Visible:toast!=null&&toast.activeSelf;
        public void Configure(DemoFlow owner)
        {flow=owner;flow.Session.AdditionalInteraction+=Interact;flow.Session.LevelAdvanced+=Level;flow.Started+=Reset;}
        void Reset()
        {observed=flow.Session.State;until=0;companionLevels.Clear();foreach(var c in observed.Companions)companionLevels[c.Id]=c.Level;notices.Clear();celebration?.Clear();if(toast!=null)toast.SetActive(false);}
        void Start()
        {
            if(flow.Front.Refinement11){celebration=gameObject.AddComponent<LevelCelebrationView>();celebration.Configure(flow);return;}
            var ui=flow.Front.CreateWidgets();var r=DemoWidgets.Rect(flow.ExistingHud.transform,"Level milestone",0,0,480,82);
            r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,1);r.anchoredPosition=new Vector2(0,-78);
            toast=r.gameObject;ui.Surface(r,new Color(.025f,.03f,.025f,.98f)).raycastTarget=false;alpha=toast.AddComponent<CanvasGroup>();alpha.blocksRaycasts=false;alpha.interactable=false;
            caption=ui.Text(r,"Level milestone text","",14,7,452,68,17);caption.enableAutoSizing=true;caption.fontSizeMin=14;caption.fontSizeMax=17;caption.alignment=TextAlignmentOptions.Center;caption.color=ui.Gold;caption.raycastTarget=false;toast.SetActive(false);
        }
        void Level(int oldLevel,int newLevel)
        {
            if(!flow.IsPlaying)return;
            var s=flow.Session.State;var growth=flow.Session.Rules.Progression.Find(s.ClassId);
            notices.Enqueue(new LevelNotice($"NIVEL {newLevel} · {s.Experience} XP\n+{growth.HealthPerLevel*(newLevel-oldLevel)} PV máximos · {ProgressionOperations.AvailablePoints(s)} puntos · C: habilidades"+
                (oldLevel<2&&newLevel>=2?"\nTécnica de clase desbloqueada.":""),before:oldLevel,after:newLevel));
            LevelNotices++;
        }
        void Update()
        {
            if(flow==null||!flow.IsPlaying){celebration?.Clear();return;}
            if(observed!=flow.Session.State)Reset();
            if(Time.unscaledTime>=next)
            {
                next=Time.unscaledTime+.25f;
                foreach(var c in flow.Session.State.Companions)
                {if(companionLevels.TryGetValue(c.Id,out var before)&&c.Level>before)notices.Enqueue(new LevelNotice($"{c.DisplayName} · NIVEL {before} → {c.Level}\n{c.Experience} XP · +2 PV máximos / +1 daño por nivel",c,before,c.Level));companionLevels[c.Id]=c.Level;}
                var land=SceneManager.GetSceneByPath(PlayerSettlementTravel.ScenePath);
                if(land.isLoaded&&markers==null)CreateMarkers(land);
            }
            if(celebration!=null){if(!celebration.Visible&&notices.Count>0&&flow.GetComponent<KingdomPanel>()?.ContextualOpen!=true){var n=notices.Peek();if(celebration.Present(n.Before,n.After,n.Companion))notices.Dequeue();}return;}
            if(toast==null)return;
            if(flow.Session.WorldUiOpen||flow.Session.Paused||flow.Session.Mode!=PrototypeMode.Exploration||flow.GetComponent<KingdomPanel>()?.ContextualOpen==true){toast.SetActive(false);return;}
            if(Time.unscaledTime>=until&&notices.Count>0)
            {
                var notice=notices.Dequeue();caption.text=notice.Text;
                until=Time.unscaledTime+4;flow.Front.Audio?.Play(FeedbackSound.Quest,Vector3.zero,true);
            }
            toast.SetActive(Time.unscaledTime<until);
            if(toast.activeSelf){var left=until-Time.unscaledTime;alpha.alpha=Mathf.Min(1,(4-left)*4,left*2);toast.transform.localScale=Vector3.one*Mathf.Lerp(.96f,1,Mathf.Clamp01((4-left)*4));toast.transform.SetAsLastSibling();}
        }
        void CreateMarkers(Scene land)
        {
            markers=new GameObject("KM08 · abastecimiento");SceneManager.MoveGameObjectToScene(markers,land);
            Create(KingdomManagementOperations.Depot,"Depósito de suministros",DepotPosition);
            Create(KingdomManagementOperations.Supplies,"Suministros del lindero",SupplyPosition);
            void Create(string id,string title,Vector3 at)
            {
                if(NavMesh.SamplePosition(at,out var hit,2,NavMesh.AllAreas))at=hit.position;
                var node=new GameObject(title);node.transform.SetParent(markers.transform);node.transform.position=at;
                var trigger=node.AddComponent<SphereCollider>();trigger.isTrigger=true;trigger.radius=.65f;
                node.AddComponent<InteractionPoint>().Configure(id,title);
                var model=Instantiate(KingdomVisualLibrary.Shared.Clue,node.transform,false);
                foreach(var c in model.GetComponentsInChildren<Collider>())c.enabled=false;
            }
        }
        bool? Interact(string id,string title)
        {
            if(id!=KingdomManagementOperations.Depot&&id!=KingdomManagementOperations.Supplies)return null;
            if(!flow.IsPlaying||flow.Session.Paused||flow.Director.IsBusy||!flow.Session.State.InPlayerSettlement)return false;
            var point=markers.GetComponentsInChildren<InteractionPoint>().First(p=>p.FactId==id);
            var s=flow.Session.State;var r=flow.Session.Settlement;var supplies=id==KingdomManagementOperations.Supplies;
            var enabled=supplies?s.Kingdom.WorkActive&&!s.Kingdom.WorkCollected:!s.Kingdom.WorkActive&&s.Kingdom.WorkCompleted<3||s.Kingdom.WorkCollected;
            return flow.GetComponent<WorldExploration>().Show(point,title,
                KingdomManagementOperations.WorkStatus(s)+"\nTrabajo opcional: recoge el lote del lindero y tráelo al depósito. Cada encargo paga una sola vez; máximo tres.",
                enabled?(supplies?"Recoger lote":s.Kingdom.WorkCollected?"Entregar lote":"Aceptar encargo"):null,()=>{
                    var ok=supplies?KingdomManagementOperations.CollectWork(s,r):s.Kingdom.WorkCollected?KingdomManagementOperations.DeliverWork(s,r):KingdomManagementOperations.StartWork(s,r);
                    if(ok)flow.Director.Save(flow.SlotPath);flow.Session.Say(ok?KingdomManagementOperations.WorkStatus(s):"Encargo no disponible.");
                },"");
        }
        void OnDestroy()
        {if(flow!=null){flow.Session.AdditionalInteraction-=Interact;flow.Session.LevelAdvanced-=Level;flow.Started-=Reset;}if(markers!=null)Destroy(markers);}
    }
}
