from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/WorldV10/WorldV10.cs';s=p.read_text(encoding='utf-8')
s=s.replace('public sealed class WorldV10 : MonoBehaviour','[DefaultExecutionOrder(250)]\n    public sealed class WorldV10 : MonoBehaviour')
s=s.replace('bool oldFog;','bool oldFog;').replace('float oldDensity,next;','float oldDensity,next,discoverAt;')
s=s.replace('if(!Ready||!Flow.IsPlaying||Time.unscaledTime<next)return;next=Time.unscaledTime+.2f;','''if(!Ready||!Flow.IsPlaying)return;
            if(Region>=3&&Time.unscaledTime>=discoverAt){DiscoverLegacy();discoverAt=Time.unscaledTime+2;}
            foreach(var renderer in hiddenLegacy)if(renderer!=null)renderer.forceRenderingOff=Region>=3;
            if(Time.unscaledTime<next)return;next=Time.unscaledTime+.2f;''')
start=s.index('            var legacy=GameObject.Find(')
end=s.index('            RenderSettings.fog=',start)
s=s[:start]+'''            DiscoverLegacy();
            foreach(var r in hiddenLegacy)if(r!=null)r.forceRenderingOff=Region>=3;
'''+s[end:]
needle='public void PrepareAdventure()'
s=s.replace(needle,'''void DiscoverLegacy()
        {
            foreach(var r in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include))
            {
                if(r.gameObject.scene.path!=Chapter01Flow.ScenePath||r.gameObject.layer==31||r is SkinnedMeshRenderer||r is ParticleSystemRenderer||
                    r.GetComponentInParent<ExplorationUnit>()!=null||r.GetComponentInParent<CharacterVisualModel>()!=null||r.GetComponentInParent<Animator>()!=null)continue;
                var b=r.bounds;if(b.center.x<=65||b.center.x>=96||b.size.x>60||b.size.z>60)continue;
                if(!r.forceRenderingOff&&!hiddenLegacy.Contains(r))hiddenLegacy.Add(r);
            }
        }
        '''+needle)
p.write_text(s,encoding='utf-8')
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/UI/ProductionJournalView.cs';s=p.read_text(encoding='utf-8').replace('public void SelectMission(string id){showCampaign=false;','public void SelectMission(string id){showCampaign=false;showActivities=false;showCatalogue=false;')
p.write_text(s,encoding='utf-8')
print('Legacy remote art now hidden reversibly after occlusion; actors, physics and preview studios preserved.')
