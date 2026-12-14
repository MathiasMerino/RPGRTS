using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Aethernia
{
    // Presentation only: the authoritative building, collision, navigation, economy and saves remain unchanged.
    public sealed class VisualWorld06Context:MonoBehaviour
    {
        public VisualWorld06Library Library;
        public DemoFlow Flow;
        public bool Comparison;
        private static VisualWorld06Context current;
        private float next;private Scene land;private GameObject border;
        private readonly List<GameObject> groundCover=new();
        private int observedBuildings=-1;private PrototypeState observedState;
        private Terrain terrain;private TerrainData oldTerrain;
        public static void DressBuilding(BuildingLevelMarker marker,BuildingRecord record,GameSession game)
        {
            if(current==null||current.Library==null||current.Flow==null||current.Flow.Session!=game)return;
            var details=marker.GetComponent<VisualWorld06Building>();
            if(details==null)details=marker.gameObject.AddComponent<VisualWorld06Building>();
            details.Apply(current.Library,record,game.State.Kingdom.Level);
        }
        private void OnEnable(){current=this;SceneManager.sceneLoaded+=Loaded;}
        private void Start(){FindTerritory();}
        private void Loaded(Scene scene,LoadSceneMode mode){if(scene.path==PlayerSettlementTravel.ScenePath)FindTerritory();}
        private void FindTerritory()
        {
            if(Library==null)return;
            land=SceneManager.GetSceneByPath(PlayerSettlementTravel.ScenePath);
            if(!land.isLoaded)return;
            foreach(var root in land.GetRootGameObjects())foreach(var candidate in root.GetComponentsInChildren<Terrain>(true))
                if(candidate.name=="Pradera transitable"&&candidate.terrainData!=Library.SettlementTerrain&&Library.SettlementTerrain!=null)
                {terrain=candidate;oldTerrain=terrain.terrainData;terrain.terrainData=Library.SettlementTerrain;terrain.Flush();}
            if(border!=null)return;
            groundCover.Clear();observedBuildings=-1;
            border=new GameObject("VWE06 · hierba de lindes");SceneManager.MoveGameObjectToScene(border,land);
            var random=new System.Random(6206);
            for(var i=0;i<100;i++)
            {
                var x=(float)(random.NextDouble()*39-19.5);var z=(float)(random.NextDouble()*34-17);
                if(x< -16&&Mathf.Abs(z+8)<3)continue;
                var prefab=Library.Find(i%7==0?"fern":i%3==0?"flower":"meadow");
                if(prefab==null)continue;
                var p=PlayerSettlementTravel.Origin+new Vector3(x,0,z);
                if(terrain!=null)p.y=terrain.SampleHeight(p)+terrain.transform.position.y+.04f;
                var go=Instantiate(prefab,p,Quaternion.Euler(0,random.Next(360),0),border.transform);
                go.transform.localScale*=.7f+(float)random.NextDouble()*.5f;groundCover.Add(go);
            }
        }
        private void Update()
        {
            if(Flow==null||!Flow.IsPlaying||Library==null||Time.unscaledTime<next)return;next=Time.unscaledTime+.5f;
            if(Flow.Session.State.InPlayerSettlement&&border==null)FindTerritory();
            var count=Flow.Session.State.Buildings.Count;
            if(count==observedBuildings&&observedState==Flow.Session.State)return;observedBuildings=count;observedState=Flow.Session.State;
            foreach(var go in groundCover)
            {
                if(go==null)continue;var local=go.transform.position-PlayerSettlementTravel.Origin;
                go.SetActive(!Flow.Session.State.Buildings.Any(b=>Mathf.Abs(b.Position.x-local.x)<2.15f&&Mathf.Abs(b.Position.z-local.z)<2.15f));
            }
        }
        private void OnDestroy()
        {
            SceneManager.sceneLoaded-=Loaded;if(current==this)current=null;
            if(terrain!=null&&oldTerrain!=null){terrain.terrainData=oldTerrain;terrain.Flush();}
            if(border!=null)Destroy(border);
        }
    }
    public sealed class VisualWorld06Building:MonoBehaviour
    {
        private int level=-1,realm=-1;private GameObject details;
        private readonly Dictionary<Renderer,Material[]> originals=new();
        public void Apply(VisualWorld06Library library,BuildingRecord record,int kingdom)
        {
            if(level==(record.Id=="townhall"?Mathf.Max(record.Level,Mathf.Min(kingdom,2)):record.Level)&&realm==kingdom)return;level=record.Id=="townhall"?Mathf.Max(record.Level,Mathf.Min(kingdom,2)):record.Level;realm=kingdom;
            foreach(var r in GetComponentsInChildren<Renderer>(true))
            {
                if(r is ParticleSystemRenderer||r is LineRenderer||r is TrailRenderer)continue;
                if(!originals.ContainsKey(r))originals[r]=r.sharedMaterials;
                r.sharedMaterials=originals[r].Select(library.Skin).ToArray();

            }
            if(details!=null){details.SetActive(false);Destroy(details);}
            details=new GameObject("VWE06 · detalles de nivel "+level);details.transform.SetParent(transform,false);
            Add(level==1&&library.RusticContainer==null?"sack":"barrel",new Vector3(1.08f,0,-1.05f),level==1?.9f:.55f);
            if(level>=2)Add(record.Id=="workshop"?"logpile":record.Id=="farm"&&library.RusticContainer==null?"apples":"bucket",new Vector3(-1.05f,0,-1.05f),record.Id=="workshop"?.45f:.5f);
            if(kingdom>=3&&(record.Id=="townhall"||record.Id=="barracks"))
            {Add("pillar",new Vector3(-1.22f,0,.95f),.6f);Add("pillar",new Vector3(1.22f,0,.95f),.6f);}
            void Add(string id,Vector3 at,float scale)
            {
                var prefab=id=="barrel"&&level==1&&library.RusticContainer!=null?library.RusticContainer:library.Find(id);if(prefab==null)return;
                var piece=Instantiate(prefab,details.transform,false);piece.transform.localPosition=at;piece.transform.localScale*=scale;
            }
        }
    }
}
