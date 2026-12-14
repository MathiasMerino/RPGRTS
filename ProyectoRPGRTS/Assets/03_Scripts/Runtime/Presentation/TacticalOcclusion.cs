using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Aethernia
{
    // Presentation only. Never disables GameObjects/colliders, edits materials or changes sight/attack rules.
    [DefaultExecutionOrder(120)]
    public sealed class TacticalOcclusion:MonoBehaviour
    {
        sealed class Entry {public Renderer View;public bool Original;public Bounds Bounds;public float Until;}
        const int MaximumHidden=24;
        readonly List<Entry> entries=new();readonly List<Transform> targets=new();
        readonly List<RtsUnitStatus> units=new();readonly List<RoofCutaway> roofs=new();
        DemoFlow flow;Camera view;float next;bool dirty=true;
        public int HiddenCount{get;private set;}public int CandidateCount=>entries.Count;
        public void Configure(DemoFlow owner){flow=owner;view=owner.CameraRig.GetComponent<Camera>();dirty=true;}
        void OnEnable(){SceneManager.sceneLoaded+=Loaded;SceneManager.sceneUnloaded+=Unloaded;dirty=true;}
        void Loaded(Scene s,LoadSceneMode m){dirty=true;}void Unloaded(Scene s){dirty=true;}
        void OnDisable(){SceneManager.sceneLoaded-=Loaded;SceneManager.sceneUnloaded-=Unloaded;Restore();foreach(var roof in roofs)if(roof!=null)roof.SetAdditionalTargets(null);}
        static bool Candidate(Renderer r)
        {
            if(r==null||!r.enabled||r is SkinnedMeshRenderer||r is ParticleSystemRenderer||r.gameObject.layer==31||
                r.GetComponentInParent<ExplorationUnit>()!=null||r.GetComponentInParent<CharacterVisualModel>()!=null)return false;
            var b=r.bounds;if(b.size.y<.25f||b.size.y>25||b.center.y<1.3f||b.size.x>18||b.size.z>18)return false;
            var t=r.transform;
            for(int i=0;t!=null&&i<5;i++,t=t.parent)
            {
                string n=t.name.ToLowerInvariant();
                if(n.Contains("leaf")||n.Contains("leaves")||n.Contains("foliage")||n.Contains("follaje")||n.Contains("copa")||
                    n.StartsWith("tree")||n.Contains("tree_")||n.EndsWith("tree")||n.Contains("roble")||n.Contains("pine")||
                    n.Contains("arbol")||n.Contains("árbol")||n.Contains("roof")||n.Contains("techo")||n.Contains("shingle"))return true;
            }
            return false;
        }
        public void Rebuild()
        {
            Restore();entries.Clear();roofs.Clear();roofs.AddRange(FindObjectsByType<RoofCutaway>());
            var managed=new HashSet<Renderer>();foreach(var roof in roofs)foreach(var r in roof.RoofRenderers)if(r!=null)managed.Add(r);
            foreach(var r in FindObjectsByType<Renderer>())if(!managed.Contains(r)&&Candidate(r))entries.Add(new Entry{View=r,Original=r.forceRenderingOff,Bounds=r.bounds});
            dirty=false;
        }
        void Restore(){foreach(var e in entries)if(e.View!=null){e.View.forceRenderingOff=e.Original;e.Until=0;}HiddenCount=0;}
        void Add(Transform t){if(t!=null&&t.gameObject.activeInHierarchy&&!targets.Contains(t))targets.Add(t);}
        void Collect()
        {
            targets.Clear();if(flow==null||!flow.IsPlaying)return;
            var mode=flow.Session.Mode;if(mode!=PrototypeMode.TurnCombat&&mode!=PrototypeMode.Rts)return;
            Add(flow.Director.Hero.transform);
            if(mode==PrototypeMode.Rts){units.Clear();flow.Director.Rts.CopyStatus(units);foreach(var u in units)if(u.Health>0&&u.Unit!=null)Add(u.Unit.transform);}
            else
            {
                var encounter=flow.Director.Encounter;
                if(encounter.GroupActive){foreach(var m in encounter.Group.Members)if(m.Health>0){var actor=encounter.GroupUnit(m.Id);if(actor!=null)Add(actor.transform);}}
                else if(encounter.Enemy!=null)Add(encounter.Enemy.transform);
            }
        }
        bool Obstructs(Bounds bounds,Transform target)
        {
            Vector3 point=target.position+Vector3.up*.95f;var forward=view.transform.forward;
            float depth=Vector3.Dot(point-view.transform.position,forward);if(depth<=0)return false;
            var ray=view.orthographic?new Ray(point-forward*depth,forward):new Ray(view.transform.position,point-view.transform.position);
            float distance=Vector3.Dot(point-ray.origin,ray.direction);
            return bounds.IntersectRay(ray,out float hit)&&hit<distance-.12f;
        }
        public void RefreshNow()
        {
            if(flow==null||view==null)return;if(dirty)Rebuild();Collect();
            foreach(var roof in roofs)if(roof!=null)roof.SetAdditionalTargets(targets);
            if(targets.Count==0){Restore();return;}
            int hidden=0;
            foreach(var e in entries)
            {
                if(e.View==null)continue;bool hit=false;
                if(e.View.gameObject.activeInHierarchy)foreach(var t in targets)if(Obstructs(e.Bounds,t)){hit=true;break;}
                if(hit)e.Until=Time.unscaledTime+.25f;
                bool hide=hidden<MaximumHidden&&e.Until>Time.unscaledTime;
                e.View.forceRenderingOff=e.Original||hide;if(hide)hidden++;
            }
            HiddenCount=hidden;
        }
        void LateUpdate(){if(Time.unscaledTime<next)return;next=Time.unscaledTime+.10f;RefreshNow();}
    }
}
