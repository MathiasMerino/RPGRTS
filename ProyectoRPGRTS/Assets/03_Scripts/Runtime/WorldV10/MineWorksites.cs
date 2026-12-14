using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Aethernia
{
    public sealed class MineWorksites:MonoBehaviour
    {
        public DemoFlow Flow;public GameObject OrePrefab;
        private GameObject deposits;private float next;
        private void OnEnable(){if(Flow!=null)Flow.Session.AdditionalInteraction+=Interact;}
        private void OnDisable(){if(Flow!=null)Flow.Session.AdditionalInteraction-=Interact;}
        private void Update()
        {
            if(Time.unscaledTime<next||Flow==null)return;next=Time.unscaledTime+.5f;
            var land=SceneManager.GetSceneByPath(PlayerSettlementTravel.ScenePath);if(!land.isLoaded||OrePrefab==null)return;
            if(deposits==null)
            {
                deposits=new GameObject("V11 Yacimientos finitos");SceneManager.MoveGameObjectToScene(deposits,land);
                for(int i=0;i<GoldMineOperations.Veins.Length;i++)
                {
                    var rock=Instantiate(OrePrefab,deposits.transform,false);rock.name="Yacimiento "+i;rock.transform.position=PlayerSettlementTravel.Origin+GoldMineOperations.Veins[i];
                    var point=new GameObject("Examinar oro");point.transform.SetParent(rock.transform,false);point.transform.localPosition=new Vector3(0,0,-1.3f);
                    var c=point.AddComponent<SphereCollider>();c.isTrigger=true;c.radius=.5f;point.AddComponent<InteractionPoint>().Configure("v11:mine-site:"+i,"Yacimiento de oro");
                }
            }
            for(int i=0;i<GoldMineOperations.Veins.Length;i++)deposits.transform.GetChild(i).gameObject.SetActive(!Flow.Session.State.Buildings.Any(b=>b.Id=="goldmine"&&GoldMineOperations.Site(b.Position)==i));
        }
        private bool? Interact(string id,string title)
        {
            if(id==null||!id.StartsWith("v11:mine-site:")||!int.TryParse(id.Substring(14),out var site))return null;
            if(!Flow.IsPlaying||Flow.Session.Paused||Flow.Director.IsBusy||!Flow.Session.State.InPlayerSettlement)return false;
            var point=deposits.transform.GetChild(site).GetComponentInChildren<InteractionPoint>();var remaining=GoldMineOperations.Remaining(Flow.Session.State,site);
            return Flow.GetComponent<WorldExploration>().Show(point,"YACIMIENTO DE ORO",remaining+(ProductionAutomation.Enabled(Flow.Session.State)?" oro recuperable. Construye una mina aquí y asigna un trabajador: producción automática y entregas reales al Centro.":" oro recuperable. Construye una mina, activa producción y asigna trabajadores. El oro llega al Centro mediante entregas."),remaining>0?"Preparar mina":null,()=>{Flow.Director.Execute("construct");Flow.Director.Construction.SelectBlueprint("goldmine");},"");
        }
    }
}
