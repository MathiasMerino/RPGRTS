using System;
using UnityEngine;
using UnityEngine.AI;

namespace Aethernia
{
    public sealed partial class RtsBattleController
    {
        // Deployment anchors describe X/Z. Resolve the physical floor before the
        // existing short NavMesh sample, so raised terrain doesn't become a false obstruction.
        private string deploymentFailure="No hay una ruta entre las posiciones de despliegue.";
        public string DeploymentFailure=>deploymentFailure;
        private bool TryDeploymentPoint(Vector3 anchor, float radius, out Vector3 position)
        {
            position = default;
            if (!float.IsFinite(anchor.sqrMagnitude)) return false;
            var hits = Physics.RaycastAll(anchor + Vector3.up * 4f, Vector3.down, 8f,
                ~0, QueryTriggerInteraction.Ignore);
            Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (var floor in hits)
            {
                if (floor.collider.GetComponentInParent<ExplorationUnit>() != null) continue;
                // Do not look through a roof or prop to deploy inside it.
                if (!NavMesh.SamplePosition(floor.point, out var hit, radius, NavMesh.AllAreas)) {deploymentFailure="Falta suelo navegable en el despliegue.";return false;}
                foreach (var blocker in Physics.OverlapCapsule(hit.position + Vector3.up * .35f,
                    hit.position + Vector3.up * 1.45f, .29f, ~0, QueryTriggerInteraction.Ignore))
                    if (blocker.GetComponentInParent<ExplorationUnit>() == null) {deploymentFailure="Un obstáculo ocupa el despliegue.";return false;}
                position = hit.position;
                return true;
            }
            deploymentFailure="No se encuentra suelo físico para desplegar.";
            return false;
        }
    }
}