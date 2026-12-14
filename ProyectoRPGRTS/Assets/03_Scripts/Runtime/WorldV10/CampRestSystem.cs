using System;
using System.Globalization;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

namespace Aethernia
{
    // A portable entrance to recovery. Inventory, food, companions and saves remain native.
    public sealed class CampRestSystem : MonoBehaviour
    {
        public DemoFlow Flow;
        public GameObject TentPrefab;
        public const string Kit="camp-kit";
        private const string Location="v11:camp:";
        private GameObject camp,window;
        private TMP_Text summary;
        private bool atBase;
        public bool IsOpen=>window!=null&&window.activeSelf;
        public bool HasCamp=>camp!=null;
        public Vector3 CampPosition=>camp!=null?camp.transform.position:Vector3.zero;
        private void OnEnable(){if(Flow!=null){Flow.Started+=Loaded;Flow.Session.AdditionalInteraction+=Interact;}}
        private void OnDisable(){if(Flow!=null){Flow.Started-=Loaded;Flow.Session.AdditionalInteraction-=Interact;if(IsOpen)Close();}if(camp!=null)Destroy(camp);}
        private void Start()
        {
            var ui=Flow.Front.CreateWidgets();var r=DemoWidgets.Rect(Flow.ExistingHud.transform,"Camp rest",350,182,580,356);
            window=r.gameObject;ui.Surface(r,new Color(.055f,.065f,.06f));
            ui.Text(r,"Camp heading","AL ABRIGO DEL CAMINO",24,20,532,44,28,TypographyRole.Heading).color=ui.Gold;
            summary=ui.Text(r,"Rest summary","",24,86,532,112,20);
            ui.Button(r,"Long rest","Descanso largo",24,214,258,46,()=>TryLongRest());
            ui.Button(r,"Leave camp","Recoger campamento",298,214,258,46,Pack);
            ui.Button(r,"Close rest","Volver",24,286,532,42,Close);window.SetActive(false);
        }
        private void Loaded()
        {
            Close();if(camp!=null)Destroy(camp);camp=null;
            var s=Flow.Session.State;
            if(!s.Facts.Contains("v11:features"))s.Facts.Add("v11:features");
            ProgressionOperations.MigrateActiveTalents(s);
            if(!s.Facts.Contains("v111:companion-life"))
            {
                foreach(var member in s.Companions.Where(c=>c.Health<=0&&!s.Facts.Contains("v11:dead:"+c.Id)))if(!s.Facts.Contains("v11:stabilized:"+member.Id))s.Facts.Add("v11:stabilized:"+member.Id);
                s.Facts.Add("v111:companion-life");
            }
            if(!s.Facts.Contains("v11:camp-issued")&&!s.Items.Any(i=>i.Id==Kit&&i.Count>0)&&WorldOperations.AddItem(s,Kit,1))s.Facts.Add("v11:camp-issued");
            var fact=s.Facts.FirstOrDefault(x=>x.StartsWith(Location));
            if(fact==null)return;
            var p=fact.Substring(Location.Length).Split(',');
            if(p.Length==3&&float.TryParse(p[0],NumberStyles.Float,CultureInfo.InvariantCulture,out var x)&&float.TryParse(p[1],NumberStyles.Float,CultureInfo.InvariantCulture,out var y)&&float.TryParse(p[2],NumberStyles.Float,CultureInfo.InvariantCulture,out var z))CreateCamp(new Vector3(x,y,z));
        }
        public string SafetyError()
        {
            if(!Flow.IsPlaying||Flow.Session.Paused||Flow.Director.IsBusy||Flow.Session.Mode!=PrototypeMode.Exploration||Flow.Session.State.Health<=0||Flow.Session.Resting)return "No puedes acampar durante un encuentro ni mientras descansas.";
            if(WorldV10.Instance.At(Flow.Director.Hero.transform.position)>=3)return "Busca un lugar seguro fuera de las ruinas o fortalezas.";
            return null;
        }
        public bool TryPitch()
        {
            var error=SafetyError();if(error!=null){Flow.Session.Say(error);return false;}
            if(!Flow.Session.State.Items.Any(i=>i.Id==Kit&&i.Count>0))return false;
            if(camp!=null&&Vector3.Distance(CampPosition,Flow.Director.Hero.transform.position)<5){Open(false);return true;}
            if(TentPrefab==null){Flow.Session.Say("No está disponible el equipo visual de campamento.");return false;}
            Vector3? place=null;var hero=Flow.Director.Hero.transform.position;
            for(int i=0;i<8;i++)
            {
                var candidate=hero+Quaternion.Euler(0,i*45,0)*Vector3.forward*3;
                if(!NavMesh.SamplePosition(candidate,out var hit,.5f,NavMesh.AllAreas))continue;
                var blocked=Physics.OverlapBox(hit.position+Vector3.up, new Vector3(1.2f,.7f,1.2f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore)
                    .Any(c=>c.GetComponentInParent<ExplorationUnit>()==null&&(camp==null||!c.transform.IsChildOf(camp.transform)));
                if(!blocked){place=hit.position;break;}
            }
            if(!place.HasValue){Flow.Session.Say("Necesitas suelo llano y libre para la tienda.");return false;}
            if(camp!=null)Destroy(camp);CreateCamp(place.Value);
            var s=Flow.Session.State;s.Facts.RemoveAll(f=>f.StartsWith(Location));s.Facts.Add(Location+string.Join(",",new[]{place.Value.x,place.Value.y,place.Value.z}.Select(n=>n.ToString("R",CultureInfo.InvariantCulture))));
            Open(false);return true;
        }
        private void CreateCamp(Vector3 position)
        {
            if(TentPrefab==null)return;
            camp=new GameObject("Campamento del grupo");camp.transform.position=position;
            var tent=Instantiate(TentPrefab,camp.transform,false);tent.name="Tienda de viaje";
            var point=new GameObject("Descansar");point.transform.SetParent(camp.transform,false);point.transform.localPosition=Vector3.back*1.7f;
            var trigger=point.AddComponent<SphereCollider>();trigger.isTrigger=true;trigger.radius=.5f;point.AddComponent<InteractionPoint>().Configure("v11:camp-rest","Campamento del grupo");
        }
        private bool? Interact(string id,string title){if(id!="v11:camp-rest")return null;if(SafetyError()!=null)return false;Open(false);return true;}
        public bool OpenBase()
        {
            if(SafetyError()!=null||!Flow.Session.State.InPlayerSettlement||!SettlementOperations.Has(Flow.Session.State,"house"))return false;
            Open(true);return true;
        }
        private void Open(bool baseRest)
        {
            Flow.ExistingHud.ClosePanels();Flow.Director.Hero.Stop();atBase=baseRest;window.transform.Find("Leave camp").gameObject.SetActive(!atBase);Flow.Session.WorldUiOpen=true;window.SetActive(true);Refresh();
        }
        private void Refresh(){summary.text=(atBase?"DESCANSO EN TU HOGAR":"CAMPAMENTO PORTÁTIL")+"\nRecupera todos los PV del grupo superviviente.\nCoste: "+(atBase?2:4)+" alimentos · Disponibles: "+Flow.Session.State.Food+"\nEl equipo es reutilizable. No revive a los muertos.";}
        public bool TryLongRest()
        {
            // Validate again at confirmation. Merely opening/closing the window never pays.
            if(!IsOpen||SafetyError()!=null)return false;
            var s=Flow.Session.State;var cost=atBase?2:4;
            if(atBase? !s.InPlayerSettlement||!SettlementOperations.Has(s,"house") : camp==null||Vector3.Distance(CampPosition,Flow.Director.Hero.transform.position)>5)return false;
            bool needs=s.Health<Flow.Session.HeroProfile.Health||s.Companions.Any(c=>(c.Health>0||s.Facts.Contains("v11:stabilized:"+c.Id))&&!s.Facts.Contains("v11:dead:"+c.Id)&&c.Health<TroopProgression.Profile(c,FindAnyObjectByType<PartyWorld>().Roles.Find(c.Role)).Health);
            if(!needs){Flow.Session.Say("El grupo ya está recuperado.");return false;}
            if(s.Food<cost){Flow.Session.Say("No hay suficientes suministros.");return false;}
            s.Food-=cost;s.Health=Flow.Session.HeroProfile.Health;
            foreach(var c in s.Companions.Where(c=>(c.Health>0||s.Facts.Contains("v11:stabilized:"+c.Id))&&!s.Facts.Contains("v11:dead:"+c.Id))){c.Health=TroopProgression.Profile(c,FindAnyObjectByType<PartyWorld>().Roles.Find(c.Role)).Health;s.Facts.Remove("v11:stabilized:"+c.Id);}
            if(!s.Facts.Contains("v11:rested"))s.Facts.Add("v11:rested");
            // Focus and cooldowns belong to each encounter; the next native encounter resets them.
            Close();FindAnyObjectByType<PartyWorld>().Reconcile();Flow.Front.Audio?.Play(FeedbackSound.Quest,Flow.Director.Hero.transform.position,true);
            Flow.Director.Save(Flow.SlotPath);Flow.Session.Say("Descanso largo completado · grupo recuperado · −"+cost+" alimentos.");return true;
        }
        public void Pack(){if(camp!=null)Destroy(camp);camp=null;Flow.Session.State.Facts.RemoveAll(f=>f.StartsWith(Location));Close();Flow.Director.Save(Flow.SlotPath);}
        public void Close(){if(window!=null)window.SetActive(false);if(Flow!=null)Flow.Session.WorldUiOpen=false;}
        private void Update(){if(IsOpen&&UiEscapeRouter.LegacyPressed)Close();}
    }
}
