using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
namespace Aethernia
{
    // Local avoidance can deadlock on a carved corner although the complete path is clear.
    // Briefly follow that same NavMesh path only when no other unit needs yielding space.
    // Never warp, change the task/cargo, pay income, or bypass a missing/partial path.
    internal sealed class ResidentNavigationRecovery
    {
        private sealed class Sample
        {public Vector3 Position;public float ProgressAt,RecoveryUntil;public ObstacleAvoidanceType Avoidance;}
        private readonly Dictionary<ExplorationUnit,Sample> samples=new();
        public void Tick(ExplorationUnit unit,IEnumerable<ExplorationUnit> residents)
        {
            var agent=unit.Agent;var now=Time.time;
            if(!samples.TryGetValue(unit,out var sample))samples.Add(unit,sample=new Sample{Position=unit.transform.position,ProgressAt=now,Avoidance=agent.obstacleAvoidanceType});
            if(!unit.IsMoving||agent.pathPending||agent.pathStatus!=NavMeshPathStatus.PathComplete){Reset(unit);return;}
            if(sample.RecoveryUntil>0)
            {
                if(now>=sample.RecoveryUntil||Occupied(unit,residents)){agent.obstacleAvoidanceType=sample.Avoidance;sample.RecoveryUntil=0;sample.ProgressAt=now;sample.Position=unit.transform.position;}
                return;
            }
            if((unit.transform.position-sample.Position).sqrMagnitude>.0025f){sample.Position=unit.transform.position;sample.ProgressAt=now;return;}
            if(now-sample.ProgressAt<2||Occupied(unit,residents))return;
            // A live complete path still obeys the carved building footprint. The diagnostic
            // reproduced this failure at a barracks corner; 0.8 s clears it without teleporting.
            sample.Avoidance=agent.obstacleAvoidanceType;agent.obstacleAvoidanceType=ObstacleAvoidanceType.NoObstacleAvoidance;sample.RecoveryUntil=now+.8f;
        }
        private static bool Occupied(ExplorationUnit unit,IEnumerable<ExplorationUnit> residents)
        {
            foreach(var other in residents)if(other!=null&&other!=unit&&other.gameObject.activeInHierarchy&&(other.transform.position-unit.transform.position).sqrMagnitude<1)return true;
            foreach(var hit in Physics.OverlapSphere(unit.transform.position+Vector3.up*.75f,1,~0,QueryTriggerInteraction.Ignore))
            {var other=hit.GetComponentInParent<ExplorationUnit>();if(other!=null&&other!=unit)return true;}
            return false;
        }
        public void Reset(ExplorationUnit unit)
        {if(samples.TryGetValue(unit,out var sample)){if(sample.RecoveryUntil>0&&unit!=null)unit.Agent.obstacleAvoidanceType=sample.Avoidance;samples.Remove(unit);}}
        public void Clear(){foreach(var pair in samples)if(pair.Key!=null&&pair.Value.RecoveryUntil>0)pair.Key.Agent.obstacleAvoidanceType=pair.Value.Avoidance;samples.Clear();}
    }
}
