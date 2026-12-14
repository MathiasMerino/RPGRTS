using UnityEngine;
using UnityEngine.AI;

namespace Aethernia
{
    public sealed partial class TurnEncounter
    {
        // Pick an actual firing/striking position, then spend only this turn's path budget.
        // Euclidean range alone cannot approach an enemy across a wall.
        private bool TryApproachDestination(ExplorationUnit mover, ExplorationUnit target, float range,
            float budget, out Vector3 destination)
        {
            destination = mover.transform.position;
            if (budget <= .05f || CanAttackFrom(mover, target, range)) return false;
            var plan = new NavMeshPath();
            Vector3[] best = null;
            float shortest = float.PositiveInfinity;
            var direction = Vector3.ProjectOnPlane(mover.transform.position - target.transform.position, Vector3.up).normalized;
            if (direction.sqrMagnitude < .01f) direction = Vector3.forward;
            foreach (var radius in new[] { Mathf.Max(.8f, range * .8f), Mathf.Min(1f, range * .8f) })
            for (int i = 0; i < 16; i++)
            {
                var point = target.transform.position + Quaternion.Euler(0, i * 22.5f, 0) * direction * radius;
                if (!mover.TryPlanMove(point, plan, out var length) || length >= shortest) continue;
                var end = plan.corners[^1];
                if (Occupied(mover, end) || Vector3.Distance(end, target.transform.position) > range) continue;
                bool blocked = false;
                foreach (var hit in Physics.RaycastAll(end + Vector3.up * .9f,
                             (target.transform.position - end).normalized,
                             Vector3.Distance(end, target.transform.position), ~0, QueryTriggerInteraction.Ignore))
                    if (!hit.transform.IsChildOf(target.transform) && !hit.transform.IsChildOf(mover.transform))
                    { blocked = true; break; }
                if (blocked) continue;
                shortest = length;
                best = plan.corners;
            }
            if (best == null) return false;
            var remaining = Mathf.Max(0, budget - .03f);
            var current = best[0];
            for (int i = 1; i < best.Length; i++)
            {
                float length = Vector3.Distance(current, best[i]);
                if (length > remaining)
                { current = Vector3.MoveTowards(current, best[i], remaining); break; }
                current = best[i];
                remaining -= length;
            }
            if (Occupied(mover, current) || Vector3.Distance(current, mover.transform.position) < .08f) return false;
            destination = current;
            return true;
        }
    }
}
