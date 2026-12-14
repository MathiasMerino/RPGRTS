using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
namespace Aethernia
{
    // Presentation derived from existing building records. Never changes saves, physics or navigation.
    public sealed class SettlementApproachPaths:MonoBehaviour
    {
        const float Cell=.35f;
        DemoFlow flow;GameObject root;Mesh mesh;MeshRenderer view;
        int signature=int.MinValue;float nextCheck;
        readonly List<Bounds> blockers=new();readonly HashSet<Vector2Int> cells=new();
        readonly Dictionary<Vector2Int,Vector3> heights=new();
        readonly List<Vector2> segmentStarts=new(),segmentEnds=new();readonly List<Color> colors=new();
        readonly List<Vector3> vertices=new();readonly List<Vector2> uv=new();readonly List<int> triangles=new();
        public int RouteCount{get;private set;}
        public int CellCount=>cells.Count;
        public int TriangleCount=>mesh!=null?mesh.triangles.Length/3:0;
        public GameObject VisualRoot=>root;
        public void Configure(DemoFlow value)
        {
            if(flow!=null)return;flow=value;flow.Started+=Reloaded;
            var material=Resources.Load<Material>("AetherniaRefinement112R3/SettlementPath");
            if(material==null)return;
            root=new GameObject("Settlement approach paths · visual only");root.transform.SetParent(transform,false);root.transform.position=PlayerSettlementTravel.Origin;
            mesh=new Mesh{name="Settlement paths from native routes"};root.AddComponent<MeshFilter>().sharedMesh=mesh;
            view=root.AddComponent<MeshRenderer>();view.sharedMaterial=material;view.shadowCastingMode=ShadowCastingMode.Off;view.receiveShadows=true;
            root.SetActive(false);
        }
        void Reloaded(){signature=int.MinValue;nextCheck=Time.unscaledTime+.5f;}
        void Update()
        {
            if(root==null||flow==null)return;
            bool visible=flow.IsPlaying&&flow.Session.State.InPlayerSettlement;
            if(root.activeSelf!=visible)root.SetActive(visible);
            if(!visible||Time.unscaledTime<nextCheck||flow.Director.IsBusy)return;
            nextCheck=Time.unscaledTime+1.5f;
            int key=17;unchecked{foreach(var b in flow.Session.State.Buildings){key=key*31+b.Id.GetHashCode();key=key*31+b.Position.GetHashCode();key=key*31+b.Level;}}
            if(key==signature)return;
            if(Rebuild())signature=key;
        }
        bool Rebuild()
        {
            var state=flow.Session.State;int centre=state.Buildings.FindIndex(b=>b.Id=="townhall");
            if(centre<0){mesh.Clear();cells.Clear();RouteCount=0;return true;}
            var filter=new NavMeshQueryFilter{agentTypeID=flow.Director.Hero.Agent.agentTypeID,areaMask=flow.Director.Hero.Agent.areaMask};
            blockers.Clear();foreach(var b in state.Buildings){var index=blockers.Count;if(!flow.Director.Construction.TryGetPlacedBounds(index,out var bounds))return false;blockers.Add(bounds);}
            var entrance=PlayerSettlementTravel.Origin+new Vector3(-18,0,-8);
            foreach(var point in FindObjectsByType<InteractionPoint>())if(point.FactId==PlayerSettlementTravel.ExitGate){entrance=point.transform.position;break;}
            if(!NavMesh.SamplePosition(entrance,out var entry,1.5f,filter))return false;
            var path=new NavMeshPath();cells.Clear();heights.Clear();segmentStarts.Clear();segmentEnds.Clear();RouteCount=0;
            if(!Route(entry.position,blockers[centre],filter,path,out var hub))return false;
            Raster(path.corners);RouteCount++;
            for(int i=0;i<state.Buildings.Count;i++)
            {
                if(i==centre||state.Buildings[i].Id=="palisade")continue;
                if(!Route(hub,blockers[i],filter,path,out _))continue;
                Raster(path.corners);RouteCount++;
            }
            vertices.Clear();uv.Clear();triangles.Clear();colors.Clear();
            foreach(var cell in cells)
            {
                var point=PlayerSettlementTravel.Origin+new Vector3((cell.x+.5f)*Cell,.1f,(cell.y+.5f)*Cell);
                if(Blocked(point)||!NavMesh.SamplePosition(point,out _,.18f,filter))continue;
                var a=Vertex(cell,filter);var b=Vertex(cell+Vector2Int.up,filter);var c=Vertex(cell+Vector2Int.one,filter);var d=Vertex(cell+Vector2Int.right,filter);
                int start=vertices.Count;vertices.Add(a);vertices.Add(b);vertices.Add(c);vertices.Add(d);
                uv.Add(new Vector2(a.x,a.z)*.7f);uv.Add(new Vector2(b.x,b.z)*.7f);uv.Add(new Vector2(c.x,c.z)*.7f);uv.Add(new Vector2(d.x,d.z)*.7f);
                colors.Add(Coverage(a));colors.Add(Coverage(b));colors.Add(Coverage(c));colors.Add(Coverage(d));
                triangles.Add(start);triangles.Add(start+1);triangles.Add(start+2);triangles.Add(start);triangles.Add(start+2);triangles.Add(start+3);
            }
            mesh.Clear();mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetColors(colors);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
            return true;
        }
        bool Blocked(Vector3 p)
        {
            foreach(var b in blockers)if(p.x>b.min.x-.35f&&p.x<b.max.x+.35f&&p.z>b.min.z-.35f&&p.z<b.max.z+.35f)return true;
            return false;
        }
        static bool Route(Vector3 start,Bounds bounds,NavMeshQueryFilter filter,NavMeshPath result,out Vector3 end)
        {
            end=start;Vector3[] best=null;float shortest=float.PositiveInfinity;var probe=new NavMeshPath();
            foreach(var direction in new[]{Vector3.back,Vector3.left,Vector3.forward,Vector3.right})
            {
                float radius=(direction.x!=0?bounds.extents.x:bounds.extents.z)+.85f;
                var at=bounds.center+direction*radius;at.y=start.y;
                if(!NavMesh.SamplePosition(at,out var hit,.8f,filter)||!NavMesh.CalculatePath(start,hit.position,filter,probe)||probe.status!=NavMeshPathStatus.PathComplete)continue;
                var corners=probe.corners;float distance=0;for(int i=1;i<corners.Length;i++)distance+=Vector3.Distance(corners[i-1],corners[i]);
                if(distance>=shortest)continue;shortest=distance;best=corners;end=hit.position;
            }
            return best!=null&&NavMesh.CalculatePath(start,end,filter,result)&&result.status==NavMeshPathStatus.PathComplete;
        }
        void Raster(Vector3[] corners)
        {
            for(int i=1;i<corners.Length;i++)
            {
                var offset=PlayerSettlementTravel.Origin;segmentStarts.Add(new Vector2(corners[i-1].x-offset.x,corners[i-1].z-offset.z));segmentEnds.Add(new Vector2(corners[i].x-offset.x,corners[i].z-offset.z));
                int samples=Mathf.CeilToInt(Vector3.Distance(corners[i-1],corners[i])/.3f);
                for(int n=0;n<=samples;n++)
                {
                    var p=Vector3.Lerp(corners[i-1],corners[i],samples==0?0:(float)n/samples)-PlayerSettlementTravel.Origin;
                    var grid=new Vector2Int(Mathf.FloorToInt(p.x/Cell),Mathf.FloorToInt(p.z/Cell));
                    for(int x=-4;x<=4;x++)for(int z=-4;z<=4;z++)if(cells.Count<4096)cells.Add(grid+new Vector2Int(x,z));
                }
            }
        }
        Color Coverage(Vector3 p)
        {
            var point=new Vector2(p.x,p.z);float closest=float.PositiveInfinity;
            for(int i=0;i<segmentStarts.Count;i++){var a=segmentStarts[i];var delta=segmentEnds[i]-a;float t=Mathf.Clamp01(Vector2.Dot(point-a,delta)/Mathf.Max(.0001f,delta.sqrMagnitude));closest=Mathf.Min(closest,Vector2.Distance(point,a+delta*t));}
            float noise=Mathf.PerlinNoise(p.x*2.3f+71,p.z*2.3f+43)*.18f;
            return new Color(1,1,1,1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.5f,1.25f,closest+noise)));
        }
        Vector3 Vertex(Vector2Int cell,NavMeshQueryFilter filter)
        {
            if(heights.TryGetValue(cell,out var cached))return cached;
            var origin=PlayerSettlementTravel.Origin;
            var p=origin+new Vector3(cell.x*Cell+Mathf.Sin(cell.x*1.71f+cell.y*.63f)*.025f,.1f,cell.y*Cell+Mathf.Cos(cell.y*1.37f+cell.x*.81f)*.025f);
            if(NavMesh.SamplePosition(p,out var nav,.6f,filter))p.y=nav.position.y;
            float ground=p.y;
            foreach(var hit in Physics.RaycastAll(p+Vector3.up*1.5f,Vector3.down,3,~0,QueryTriggerInteraction.Ignore))
                if(hit.normal.y>.8f&&Mathf.Abs(hit.point.y-p.y)<.45f&&(hit.collider is TerrainCollider||hit.collider.bounds.size.x>4&&hit.collider.bounds.size.z>4))ground=Mathf.Max(ground,hit.point.y);
            p.y=ground+.035f;p-=origin;heights[cell]=p;return p;
        }
        void OnDestroy(){if(flow!=null)flow.Started-=Reloaded;if(mesh!=null)Destroy(mesh);if(root!=null)Destroy(root);}
    }
}
