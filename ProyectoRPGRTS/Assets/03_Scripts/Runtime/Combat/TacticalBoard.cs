using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Aethernia
{
    // A metre per cell. Graph edges are straight, walkable and use the original movement budget.
    internal sealed class TacticalBoard
    {
        private sealed class Step
        {
            public Vector3 Point;
            public float Cost;
            public Vector2Int Previous;
        }
        private static readonly Vector2Int[] Directions = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
        private readonly Dictionary<Vector2Int, Step> steps = new();
        private readonly HashSet<Vector2Int> occupied = new();
        private readonly List<(Vector3 Point,bool Occupied)> unavailable=new();
        public IEnumerable<(Vector3 Point,bool Occupied)> Unavailable=>unavailable;
        private Vector2Int origin;
        private float remaining;

        public IEnumerable<Vector3> Destinations
        {
            get
            {
                foreach (var entry in steps)
                    if (entry.Key != origin) yield return entry.Value.Point;
            }
        }
        public static Vector2Int Cell(Vector3 point) => new(Mathf.RoundToInt(point.x), Mathf.RoundToInt(point.z));

        public void Build(ExplorationUnit mover, IReadOnlyList<ExplorationUnit> others, float budget)
        {
            unavailable.Clear();
            steps.Clear();
            occupied.Clear();
            var start = mover.transform.position;
            origin = Cell(start);
            remaining = budget;
            foreach (var actor in others)
                if (actor != null && actor != mover) occupied.Add(Cell(actor.transform.position));
            var agent = mover.Agent;
            if (!agent.isOnNavMesh || budget <= .05f) return;
            var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
            var open = new Queue<Vector2Int>();
            steps.Add(origin, new Step { Point = start, Previous = origin });
            open.Enqueue(origin);
            while (open.Count > 0)
            {
                var from = open.Dequeue();
                var current = steps[from];
                foreach (var direction in Directions)
                {
                    var next = from + direction;
                    if (next == origin || occupied.Contains(next)) continue;
                    var nominal = new Vector3(next.x, current.Point.y, next.y);
                    if (!NavMesh.SamplePosition(nominal, out var floor, .22f, filter) ||
                        HorizontalDistance(nominal, floor.position) > .10f ||
                        NavMesh.Raycast(current.Point, floor.position, out _, filter)) continue;
                    var cost = current.Cost + Vector3.Distance(current.Point, floor.position);
                    if (cost > remaining + .01f ||
                        (steps.TryGetValue(next, out var known) && cost >= known.Cost - .01f)) continue;
                    steps[next] = new Step { Point = floor.position, Cost = cost, Previous = from };
                    open.Enqueue(next);
                }
            }
            // Only paint sampled walkable floor: never advertise walls as destinations.
            int radius=Mathf.Min(7,Mathf.CeilToInt(budget)+1);
            for(int z=-radius;z<=radius;z++)for(int x=-radius;x<=radius;x++){
                var cell=origin+new Vector2Int(x,z);if(cell==origin||steps.ContainsKey(cell))continue;
                var nominal=new Vector3(cell.x,start.y,cell.y);
                if(NavMesh.SamplePosition(nominal,out var floor,.22f,filter)&&HorizontalDistance(nominal,floor.position)<.1f&&Mathf.Abs(floor.position.y-start.y)<1.2f)unavailable.Add((floor.position,occupied.Contains(cell)));
            }
        }

        public bool Path(Vector3 destination, List<Vector3> points, out float cost)
        {
            points.Clear();
            var cell = Cell(destination);
            cost = 0;
            if (cell == origin || !steps.TryGetValue(cell, out var end)) return false;
            cost = end.Cost;
            while (cell != origin)
            {
                var step = steps[cell];
                points.Add(step.Point);
                cell = step.Previous;
            }
            points.Reverse();
            return true;
        }

        internal static float HorizontalDistance(Vector3 a, Vector3 b)
        {
            var delta = a - b;
            return Mathf.Sqrt(delta.x * delta.x + delta.z * delta.z);
        }
    }
}
