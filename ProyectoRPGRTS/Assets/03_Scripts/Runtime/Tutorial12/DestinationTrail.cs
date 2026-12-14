using System.Collections.Generic;using UnityEngine;using UnityEngine.AI;
namespace Aethernia
{
    // One pooled particle system. Only complete native routes are presented; no agents or obstacles added.
    [DefaultExecutionOrder(750)] public sealed class DestinationTrail:MonoBehaviour
    {
        GuidedIntroduction guide;DemoFlow flow;ParticleSystem motes;Material material;Transform oldMarker;float nextRoute,arrivalAt=-100;Vector3 target,from,endpoint;bool arrived,completeRoute;string objectiveKey;public bool RouteAvailable=>completeRoute;public string UnavailableHint=>completeRoute?"":"Sin ruta segura: consulta el Mapa y el marcador del objetivo.";
        NavMeshPath route;readonly List<Vector3> surface=new();readonly ParticleSystem.Particle[] particles=new ParticleSystem.Particle[128];readonly RaycastHit[] groundHits=new RaycastHit[12];
        public IReadOnlyList<Vector3> SurfacePoints=>surface;public int RenderedCount{get;private set;}public NavMeshPathStatus Status=>route.status;public Vector3 Destination=>target;public int Recalculations{get;private set;}
        public void Configure(GuidedIntroduction value)
        {
            guide=value;flow=guide.Flow;route=new NavMeshPath();var shader=Resources.Load<Shader>("Tutorial12/GoldenMotes");if(shader==null)return;material=new Material(shader){name="Pooled golden guide motes"};
            var root=new GameObject("Sendero del Destino · pooled");root.transform.SetParent(transform,false);motes=root.AddComponent<ParticleSystem>();motes.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=motes.main;main.playOnAwake=false;main.loop=true;main.maxParticles=128;main.simulationSpace=ParticleSystemSimulationSpace.World;main.simulationSpeed=0;var emission=motes.emission;emission.enabled=false;var renderer=root.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=material;renderer.renderMode=ParticleSystemRenderMode.Billboard;renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;motes.Play();oldMarker=flow.ExistingHud.transform.Find("UX Objective marker");
        }
        public void FollowFor(float seconds){nextRoute=0;arrived=false;}
        void Hide(){RenderedCount=0;if(motes!=null)motes.SetParticles(particles,0);}
        public bool RefreshRoute()
        {
            surface.Clear();completeRoute=false;if(flow==null||flow.Director.Hero.Agent==null||!flow.Director.Hero.Agent.isOnNavMesh)return false;
            var agent=flow.Director.Hero.Agent;var filter=new NavMeshQueryFilter{agentTypeID=agent.agentTypeID,areaMask=agent.areaMask};from=agent.nextPosition;target=CampaignGuidance.Target(flow);surface.Clear();Recalculations++;
            bool found=false;float shortest=float.PositiveInfinity;Vector3 best=from;var candidate=new NavMeshPath();
            for(int n=0;n<17;n++)
            {
                var point=n==0?target:target+Quaternion.Euler(0,(n-1)*45,0)*Vector3.forward*(n<=8?1.3f:2.6f);
                if(!NavMesh.SamplePosition(point,out var sample,.65f,filter)||!NavMesh.CalculatePath(from,sample.position,filter,candidate)||candidate.status!=NavMeshPathStatus.PathComplete)continue;
                float score=Vector3.Distance(sample.position,target)*4;var corners=candidate.corners;for(int i=1;i<corners.Length;i++)score+=Vector3.Distance(corners[i-1],corners[i]);if(score>=shortest)continue;found=true;shortest=score;best=sample.position;
            }
            if(!found||!NavMesh.CalculatePath(from,best,filter,route)||route.status!=NavMeshPathStatus.PathComplete)return false;
            endpoint=best;completeRoute=true;var points=route.corners;float length=0;
            for(int i=1;i<points.Length&&length<30;i++)
            {
                float distance=Vector3.Distance(points[i-1],points[i]);int count=Mathf.Max(1,Mathf.CeilToInt(distance/.45f));
                for(int j=0;j<count&&length<30&&surface.Count<96;j++){var p=Vector3.Lerp(points[i-1],points[i],(float)j/count);if(NavMesh.SamplePosition(p,out var nav,.2f,filter))p=nav.position;surface.Add(Surface(p));length+=distance/count;}
            }
            if(surface.Count>0&&length<30)surface.Add(Surface(best));if(surface.Count>1){var bounds=new Bounds(surface[0],Vector3.one*.4f);foreach(var point in surface)bounds.Encapsulate(point);bounds.Expand(.5f);motes.GetComponent<ParticleSystemRenderer>().bounds=bounds;}return surface.Count>1;
        }
        Vector3 Surface(Vector3 p)
        {
            int count=Physics.RaycastNonAlloc(p+Vector3.up*.65f,Vector3.down,groundHits,1.2f,~0,QueryTriggerInteraction.Ignore);float y=p.y;
            for(int i=0;i<count;i++)if(groundHits[i].normal.y>.6f&&Mathf.Abs(groundHits[i].point.y-p.y)<.2f)y=Mathf.Max(y,groundHits[i].point.y);
            p.y=y+.09f;return p;
        }
        void LateUpdate()
        {
            if(motes==null)return;if(oldMarker==null)oldMarker=flow.ExistingHud.transform.Find("UX Objective marker");
            bool active=flow.IsPlaying&&guide.TrailEnabled&&!flow.Session.Paused&&flow.Session.Mode==PrototypeMode.Exploration&&CampaignGuidance.Active(flow.Session.State);
            if(!active){Hide();return;}var destination=CampaignGuidance.Target(flow);string key=CampaignGuidance.CompactObjective(flow.Session.State)+"/"+flow.Session.State.InPlayerSettlement+"/"+UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;bool changed=key!=objectiveKey||(destination-target).sqrMagnitude>.49f;if(changed)objectiveKey=key;
            if(changed){arrived=false;nextRoute=0;}
            if(Time.unscaledTime>=nextRoute){nextRoute=Time.unscaledTime+1.2f;RefreshRoute();}if(oldMarker!=null)oldMarker.gameObject.SetActive(!completeRoute&&!arrived);
            if(arrived||completeRoute&&Vector3.Distance(flow.Director.Hero.transform.position,endpoint)<1.2f){if(!arrived){arrived=true;arrivalAt=Time.unscaledTime;}if(Time.unscaledTime-arrivalAt>1.3f){Hide();return;}for(int i=0;i<18;i++){float a=i*Mathf.PI*2/18;Set(i,Surface(endpoint)+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*.55f,.07f,1-(Time.unscaledTime-arrivalAt)/1.3f);}RenderedCount=18;}
            else
            {
                if(surface.Count<2){Hide();return;}int count=Mathf.Min(96,surface.Count-1);float phase=Mathf.Repeat(Time.unscaledTime*1.2f,1);
                for(int i=0;i<count;i++){var p=Vector3.Lerp(surface[i],surface[i+1],phase);p.y+=Mathf.Sin(Time.unscaledTime*2+i)*.02f;Set(i,p,.095f+.045f*(.5f+.5f*Mathf.Sin(i+Time.unscaledTime*2)),.45f+.15f*Mathf.Sin(i*.7f-Time.unscaledTime*2));}RenderedCount=count;
            }
            motes.SetParticles(particles,RenderedCount);if(RenderedCount>0&&oldMarker!=null)oldMarker.gameObject.SetActive(false);
        }
        void Set(int index,Vector3 position,float size,float alpha){particles[index]=new ParticleSystem.Particle{position=position,startSize=size,startColor=new Color(1,.68f,.21f,Mathf.Clamp01(alpha)*guide.Glow),startLifetime=1,remainingLifetime=1};}
        void OnDestroy(){if(material!=null)Destroy(material);if(motes!=null)Destroy(motes.gameObject);}
    }
}
