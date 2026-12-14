using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
namespace Aethernia
{
    [DefaultExecutionOrder(250)]
    public sealed class WorldV10 : MonoBehaviour
    {
        public static WorldV10 Instance {get;private set;}
        public static readonly string[] SceneNames={"Aethernia_V10_Bosque","Aethernia_V10_Frontera","Aethernia_V10_Cripta","Aethernia_V10_Fortaleza","Aethernia_V10_Santuario"};
        public static string ScenePath(int index)=>"Assets/01_Scenes/01_GAMEPLAY/WorldV10/"+SceneNames[index]+".unity";
        public DemoFlow Flow;public AudioLibrary Library;
        public NavMeshData ForestNavigation;
        NavMeshDataInstance forestData;
        void Awake(){Instance=this;if(ForestNavigation!=null)forestData=NavMesh.AddNavMeshData(ForestNavigation);}

        public bool Ready{get;private set;} public string LoadError{get;private set;}="";
        public int Region{get;private set;}=-1;
        public static readonly string[] Titles={"ALDEA DE LA FRONTERA","BOSQUE DE LAS CENIZAS","CULTIVOS DE LA FRONTERA","CRIPTA DEL UMBRAL","BASTIÓN ABANDONADO","SANTUARIO DE LA ÚLTIMA LUZ"};
        public string RegionTitle=>Titles[Mathf.Clamp(Region,0,5)];
        readonly List<WorldRegionScene> regions=new();
        readonly List<Renderer> hiddenLegacy=new();
        readonly List<Collider> coveredLegacySolids=new();
        Unity.AI.Navigation.NavMeshSurface legacyNavigation;
        bool legacyNavigationEnabled,legacyCaptured,legacyCovered;
        void SetLegacyCollision(bool covered)
        {
            if(!legacyCaptured)
            {
                legacyCaptured=true;
                foreach(var root in gameObject.scene.GetRootGameObjects())
                {
                    if(!root.name.StartsWith("E14 Ruinas",StringComparison.Ordinal))continue;
                    legacyNavigation=root.GetComponent<Unity.AI.Navigation.NavMeshSurface>();
                    legacyNavigationEnabled=legacyNavigation!=null&&legacyNavigation.enabled;
                    foreach(var c in root.GetComponentsInChildren<Collider>(true))
                        if(c.enabled&&!c.isTrigger&&c.bounds.max.y>.12f)coveredLegacySolids.Add(c);
                }
            }
            if(legacyCovered==covered)return;
            legacyCovered=covered;
            foreach(var c in coveredLegacySolids)if(c!=null)c.enabled=!covered;
            if(legacyNavigation!=null)legacyNavigation.enabled=!covered&&legacyNavigationEnabled;
        }
        void RebindRegionalAgents()
        {
            foreach(var agent in UnityEngine.Object.FindObjectsByType<NavMeshAgent>())
            {
                var position=agent.transform.position;
                if(!agent.enabled||position.x<65||position.x>97||Mathf.Abs(position.z)>12)continue;
                var filter=new NavMeshQueryFilter{agentTypeID=agent.agentTypeID,areaMask=agent.areaMask};
                if(NavMesh.SamplePosition(position,out var hit,1,filter))agent.Warp(hit.position);
            }
        }
        FogMode oldFogMode;bool oldFog;Color oldFogColor,oldAmbient;float oldDensity,next,discoverAt;
        AudioZone zone;
        private IEnumerator Start()
        {
            Instance=this;if(Flow==null)Flow=GetComponent<DemoFlow>();
            oldFogMode=RenderSettings.fogMode;oldFog=RenderSettings.fog;oldFogColor=RenderSettings.fogColor;oldDensity=RenderSettings.fogDensity;oldAmbient=RenderSettings.ambientLight;
            Flow.Session.AdditionalInteraction+=Interact;
            Flow.Started+=OnStarted;
            for(int i=0;i<SceneNames.Length;i++)
            {
                var scene=SceneManager.GetSceneByName(SceneNames[i]);
                if(!scene.isLoaded)
                {
                    var op=SceneManager.LoadSceneAsync(ScenePath(i),LoadSceneMode.Additive);
                    if(op==null){LoadError="No se pudo cargar "+SceneNames[i];yield break;}
                    yield return op;scene=SceneManager.GetSceneByName(SceneNames[i]);
                }
                foreach(var root in scene.GetRootGameObjects())
                    foreach(var part in root.GetComponentsInChildren<WorldRegionScene>(true)){part.SetVisible(false);regions.Add(part);
                        if(part.Visuals!=null)foreach(var t in part.Visuals.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("Wall")||t.name.StartsWith("Pillar")||t.name.StartsWith("Sello")))
                        {var cut=t.GetComponent<RoofCutaway>()??t.gameObject.AddComponent<RoofCutaway>();var views=t.GetComponentsInChildren<Renderer>(true);cut.Configure(Flow.CameraRig.GetComponent<Camera>(),Flow.Director.Hero.transform,views);if(views.Length>0)(t.GetComponent<CutawayFooting>()??t.gameObject.AddComponent<CutawayFooting>()).Configure(cut,views);}}
            }
            Ready=true;RefreshRegion(true);
            (GetComponent<SettlementApproachPaths>()??gameObject.AddComponent<SettlementApproachPaths>()).Configure(Flow);
        }
        void OnStarted(){if(Ready)RefreshRegion(true);}
        void LateUpdate()
        {
            if(!Ready||!Flow.IsPlaying)return;
            if(Region>=3&&Time.unscaledTime>=discoverAt){DiscoverLegacy();discoverAt=Time.unscaledTime+2;}
            foreach(var renderer in hiddenLegacy)if(renderer!=null)renderer.forceRenderingOff=Region>=3;
            if(Time.unscaledTime<next)return;next=Time.unscaledTime+.2f;
            RefreshRegion(false);
            // A once-only reward requires actual production, not merely building a marker.
            var s=Flow.Session.State;
            if(Has("water")&&!Has("fields:done")&&s.InPlayerSettlement&&SettlementOperations.Has(s,"farm")&&
                s.Demo!=null&&s.Demo.Produced>ProductionBaseline(s)&&s.Kingdom.Residents.Any(r=>r.Building>=0))Reward("fields",10,0,2);
            UpdateDoors();
        }
        int ProductionBaseline(PrototypeState s)
        {var fact=s.Facts.FirstOrDefault(f=>f!=null&&f.StartsWith("v10:production:"));return fact!=null&&int.TryParse(fact.Substring(15),out var n)?n:int.MaxValue;}
        public int At(Vector3 p)
        {
            if(p.x < -145)return 2;
            if(p.z>45&&Mathf.Abs(p.x)<25)return 1;
            if(p.x>65){var choice=Flow.Session.State.Facts.FirstOrDefault(f=>f!=null&&f.StartsWith("v10:region:"));if(choice!=null&&int.TryParse(choice.Substring(11),out var selected)&&selected>=3&&selected<=5)return selected;int phase=CampaignGuidance.Phase(Flow.Session.State);return phase<4?3:phase==4?4:5;}
            return 0;
        }
        public AudioZone AudioAt(Vector3 p)=>Ready&&At(p)>0?zone:null;
        public void RefreshRegion(bool force)
        {
            int value=At(Flow.Director.Hero.transform.position);if(value==Region&&!force)return;
            bool changed=value!=Region;
            Region=value;foreach(var part in regions)part.SetVisible(part.Region==Region);
            bool ownsNavigation=Region>=3&&regions.Exists(part=>part.Region==Region&&part.Navigation!=null);
            bool collisionChanged=legacyCovered!=ownsNavigation;
            SetLegacyCollision(ownsNavigation);
            if(ownsNavigation&&(changed||collisionChanged))RebindRegionalAgents();
            Flow.GetComponent<TacticalOcclusion>()?.Rebuild();
            // Retain legacy interactions and floor; the visible region owns its solids and navigation.
            DiscoverLegacy();
            foreach(var r in hiddenLegacy)if(r!=null)r.forceRenderingOff=Region>=3;
            RenderSettings.fog=value>=3||value==1;
            RenderSettings.fogMode=FogMode.ExponentialSquared;
            RenderSettings.fogColor=value==1?new Color(.20f,.26f,.23f):value==3?new Color(.12f,.16f,.20f):value==4?new Color(.32f,.25f,.20f):new Color(.23f,.20f,.29f);
            RenderSettings.fogDensity=value==1?.018f:value>=3?.015f:oldDensity;
            if(value==0||value==2){RenderSettings.fog=oldFog;RenderSettings.fogColor=oldFogColor;RenderSettings.ambientLight=oldAmbient;}
            if(Library!=null)zone=new AudioZone{Name=RegionTitle,Center=Flow.Director.Hero.transform.position,Radius=100,Music=value>=3?Library.Dungeon:value==1?Library.Mystery:Library.Village,Ambience=value>=3?Library.AmbienceDungeon:value==1?Library.AmbienceForest:Library.AmbienceVillage,Dungeon=value>=3};
            if(Flow.IsPlaying&&!Flow.Director.IsBusy)
            {Flow.CameraRig.SetRegion(value==1?new Vector3(0,0,65):value==2?PlayerSettlementTravel.Origin:value>=3?new Vector3(80,0,0):Vector3.zero);Flow.CameraRig.FocusOn(Flow.Director.Hero.transform.position);}
            UpdateDoors();
        }
        void DiscoverLegacy()
        {
            foreach(var r in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include))
            {
                if(r.gameObject.scene.path!=Chapter01Flow.ScenePath||r.gameObject.layer==31||r is SkinnedMeshRenderer||r is ParticleSystemRenderer||r is LineRenderer||
                    r.GetComponentInParent<ExplorationUnit>()!=null||r.GetComponentInParent<CharacterVisualModel>()!=null||r.GetComponentInParent<Animator>()!=null||r.GetComponentInParent<InteractionPoint>()!=null)continue;
                var b=r.bounds;if(b.center.x<=65||b.center.x>=96||b.size.x>60||b.size.z>60)continue;
                if(!r.forceRenderingOff&&!hiddenLegacy.Contains(r))hiddenLegacy.Add(r);
            }
        }
        public void PrepareAdventure(){Flow.Session.State.Facts.RemoveAll(f=>f!=null&&f.StartsWith("v10:region:"));}
        public bool TravelAdventure(int region)
        {
            if(!Ready||region<3||region>5||CampaignGuidance.Phase(Flow.Session.State)<region){Flow.Session.Say("Este destino se abre al avanzar su capítulo.");return false;}
            var dungeon=UnityEngine.Object.FindAnyObjectByType<DungeonExpedition>();if(dungeon==null||!dungeon.Travel(true))return false;
            PrepareAdventure();Flow.Session.State.Facts.Add("v10:region:"+region);RefreshRegion(true);Persist(RegionTitle+" · conserva el acceso de regreso.");return true;
        }
        public string ForestObjective=>Has("forest:done")?"BOSQUE RECONOCIDO\nVuelve por el arco del sur para continuar tu aventura.":!Has("forest:tracks")?"EL SENDERO DEL BOSQUE\nExamina las huellas junto al camino.":!Has("forest:herbs")?"EL SENDERO DEL BOSQUE\nRecoge las hierbas del claro.":"EL SENDERO DEL BOSQUE\nExamina el mojón del norte.";
        public Vector3 ForestTarget=>Has("forest:done")?new Vector3(0,0,54):!Has("forest:tracks")?new Vector3(1,0,59):!Has("forest:herbs")?new Vector3(2,0,65):new Vector3(4,0,70);
        public bool Has(string key)=>Flow.Session.HasFact("v10:"+key);
        bool Mark(string key){if(Has(key))return false;Flow.Session.State.Facts.Add("v10:"+key);return true;}
        void Persist(string message){Flow.Session.Say(message);Flow.Director.Save(Flow.SlotPath);}
        bool Reward(string key,int gold,int wood,int food)
        {
            if(!Mark(key+":done"))return false;var s=Flow.Session.State;
            s.Gold=Math.Min(1000000,s.Gold+gold);s.Wood=Math.Min(1000000,s.Wood+wood);s.Food=Math.Min(1000000,s.Food+food);
            Persist("Actividad completada · "+Activities.First(a=>a.Key==key).Title+$" · +{gold} oro, +{wood} madera, +{food} alimento.");return true;
        }
        public bool TravelForest(bool enter)
        {
            if(!Ready||!Flow.IsPlaying||Flow.Director.IsBusy||Flow.Session.Mode!=PrototypeMode.Exploration||!Flow.Session.HeroCanAct||Flow.Session.Resting)return false;
            var p=enter?new Vector3(0,0,55):new Vector3(17,0,13);
            if(!NavMesh.SamplePosition(p,out var hit,.7f,NavMesh.AllAreas))return false;
            var party=GetComponent<PartyWorld>();int count=0;
            foreach(var c in Flow.Session.State.Companions.Where(c=>c.InParty&&c.Health>0))if(!PartyWorld.TrySlot(hit.position,count++,out _))return false;
            Flow.Director.Hero.Stop();if(!Flow.Director.Hero.Warp(hit.position))return false;
            party?.Regroup(hit.position);Flow.Session.State.InPlayerSettlement=false;
            Flow.Director.Construction.Restore();RefreshRegion(true);
            Persist(enter?"Bosque de las Cenizas · el camino de vuelta permanece abierto.":"Regreso a la aldea. El grupo conserva recursos y salud.");return true;
        }
        bool? Interact(string id,string title)
        {
            if(id==null||!id.StartsWith("v10:"))return null;
            if(!Ready||Flow.Director.IsBusy||Flow.Session.Paused||Flow.Session.WorldUiOpen||!Flow.IsPlaying)return false;
            if(id=="v10:crypt-entry")return TravelAdventure(3);if(id=="v10:fort-entry")return TravelAdventure(4);if(id=="v10:sanctum-entry")return TravelAdventure(5);
            if(id=="v10:forest-entry")return TravelForest(true);
            if(id=="v10:forest-exit")return TravelForest(false);
            string key=id.Substring(4);if(Has(key)){Flow.Session.Say(Flow.Session.HasFact(KingdomEvolutionOps.Clue)&&!Flow.Session.HasFact(KingdomEvolutionOps.Fight)?"Este sello ya está activado. Vuelve al cajón sellado y elige Resolver encuentro; el marcador señala ese objetivo.":"Ya examinado. El progreso está guardado.");return false;}
            switch(key)
            {
                case "forest:tracks": Mark(key);Persist("Huellas recientes junto al viejo roble. Busca las hierbas del claro y el mojón del norte.");return true;
                case "forest:herbs":
                    if(!Has("forest:tracks")){Flow.Session.Say("Examina primero las huellas del sendero.");return false;}
                    Mark(key);Persist("Hierbas recogidas para el puesto. Falta comprobar el mojón.");return true;
                case "forest:watch":
                    if(!Has("forest:herbs")){Flow.Session.Say("Reconoce primero el sendero y recoge las hierbas.");return false;}
                    Mark(key);return Reward("forest",8,3,2);
                case "water":
                    Mark(key);Flow.Session.State.Facts.Add("v10:production:"+(Flow.Session.State.Demo?.Produced??0));
                    Persist("Compuerta abierta. Construye una Granja, asigna un trabajador y produce un recurso para abastecer los campos.");UpdateDoors();return true;
                case "crypt:sun":Mark(key);Persist("El sello del alba ilumina el primer símbolo. Busca el sello de la noche.");UpdateDoors();return true;
                case "crypt:moon":
                    if(!Has("crypt:sun")){Flow.Session.Say("El grabado indica: primero el alba, después la noche.");return false;}
                    Mark(key);Persist("Los dos sellos abren la cámara lateral.");UpdateDoors();return true;
                case "crypt:relic":
                    if(!Has("crypt:moon")){Flow.Session.Say("La cámara permanece sellada.");return false;}
                    Mark(key);return Reward("crypt",12,0,2);
                case "fort:evidence":Mark(key);Persist("Encontraste el registro del bastión. Reconoce el acceso y resuelve la patrulla del capítulo IV.");return true;
                case "fort:report":
                    if(!Has("fort:evidence")||!Flow.Session.HasFact(MasterCampaignRules.Evidence)){Flow.Session.Say("Necesitas el registro del bastión y resolver la patrulla del capítulo IV.");return false;}
                    Mark(key);return Reward("fort",15,4,0);
                case "sanctum:stone1":case "sanctum:stone2":case "sanctum:stone3":
                    Mark(key);Persist("Inscripción conservada: "+(new[]{1,2,3}.Count(n=>Has("sanctum:stone"+n)))+" / 3.");
                    if(new[]{1,2,3}.All(n=>Has("sanctum:stone"+n)))return Reward("sanctum",15,0,3);return true;
            }
            return false;
        }
        void UpdateDoors()
        {
            foreach(var part in regions.Where(p=>p.Region==3&&p.Visuals!=null))
            {var door=part.Visuals.transform.Find("Sello de cámara lateral");if(door!=null)door.gameObject.SetActive(!Has("crypt:moon"));}
        }
        [Serializable] public sealed class Activity
        {
            public string Key,Title,Description,Reward;public int Chapter;
            public Activity(string key,int chapter,string title,string description,string reward){Key=key;Chapter=chapter;Title=title;Description=description;Reward=reward;}
        }
        public static readonly Activity[] Activities={
            new("forest",1,"El sendero del bosque","Viaja al bosque por el mojón oriental. Examina las huellas, recoge hierbas y reconoce el mojón del norte.","8 oro · 3 madera · 2 alimento"),
            new("fields",2,"Agua para la frontera","Abre la compuerta en tu territorio. Construye una Granja, asigna trabajadores y produce recursos después de abrir el canal.","10 oro · 2 alimento"),
            new("crypt",3,"Los sellos de la cripta","Activa el sello del alba y después el de la noche. Entra en la cámara abierta y recupera la reliquia.","12 oro · 2 alimento"),
            new("fort",4,"El registro del bastión","Recupera el registro. Resuelve la patrulla del capítulo IV y examina el punto de reconocimiento.","15 oro · 4 madera"),
            new("sanctum",5,"Memoria de la última luz","Examina las tres inscripciones del santuario antes o después de resolver su combate principal.","15 oro · 3 alimento")
        };
        void OnDestroy()
        {
            if(Flow!=null){Flow.Session.AdditionalInteraction-=Interact;Flow.Started-=OnStarted;}
            if(legacyCaptured)SetLegacyCollision(false);
            foreach(var r in hiddenLegacy)if(r!=null)r.forceRenderingOff=false;
            RenderSettings.fog=oldFog;RenderSettings.fogMode=oldFogMode;RenderSettings.fogColor=oldFogColor;RenderSettings.fogDensity=oldDensity;RenderSettings.ambientLight=oldAmbient;
            if(forestData.valid)forestData.Remove();
            if(Instance==this)Instance=null;
        }
    }
}
