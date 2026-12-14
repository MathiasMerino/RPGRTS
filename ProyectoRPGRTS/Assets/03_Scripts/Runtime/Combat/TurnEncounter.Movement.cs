using UnityEngine;
using UnityEngine.AI;

namespace Aethernia
{
    public enum TacticalRouteStatus { Inactive, Blocked, Occupied, TooFar, Reachable }

    public sealed partial class TurnEncounter
    {
        private NavMeshPath commandPath;
        private NavMeshPath previewPath;

        public ExplorationUnit ActiveTacticalUnit => InGroup ? GroupUnit(Group.Current.Id) :
            Battle==null ? null : Battle.Phase==TurnPhase.Enemy ? enemy : hero;
        public float TacticalMovementLeft => InGroup ? Group.MovementRemaining : Battle?.MovementRemaining??0;
        public const float TacticalTurnMovement=4;
        public bool TacticalPreviewEnabled => session.Mode==PrototypeMode.TurnCombat && CanUseCoreCommands;

        public TacticalRouteStatus PreviewMovement(Vector3 requested,out Vector3[] corners,out float distance)
        {
            corners=System.Array.Empty<Vector3>();
            distance=0;
            if(!TacticalPreviewEnabled||GridEnabled)return TacticalRouteStatus.Inactive;
            var result=PlanContinuousMovement(ActiveTacticalUnit,requested,previewPath??=new NavMeshPath(),out distance);
            if(result==TacticalRouteStatus.Reachable||result==TacticalRouteStatus.TooFar)corners=previewPath.corners;
            return result;
        }

        private TacticalRouteStatus PlanContinuousMovement(ExplorationUnit mover,Vector3 requested,NavMeshPath path,out float distance)
        {
            distance=0;
            if(mover==null||!mover.TryPlanMove(requested,path,out distance))return TacticalRouteStatus.Blocked;
            var last=path.corners[^1];
            if(Occupied(mover,last))
            {
                // Preserve the picked position when free; for a clipped edge, try nearby standing room.
                var step=Vector3.ProjectOnPlane(mover.transform.position-last,Vector3.up).normalized;
                if(step.sqrMagnitude<.01f)step=Vector3.right;
                bool found=false;
                for(var i=0;i<8;i++)
                {
                    var offset=Quaternion.Euler(0,i*45,0)*step*.76f;
                    if(!mover.TryPlanMove(last+offset,path,out distance))continue;
                    var corners=path.corners;
                    var endpoint=corners[corners.Length-1];
                    if(Occupied(mover,endpoint)||Vector3.Distance(last,endpoint)>1.1f)continue;
                    if(distance>TacticalMovementLeft+.01f)continue;
                    found=true;
                    break;
                }
                if(!found){distance=0;return TacticalRouteStatus.Occupied;}
            }
            return distance<=TacticalMovementLeft+.01f ? TacticalRouteStatus.Reachable : TacticalRouteStatus.TooFar;
        }

        private bool Occupied(ExplorationUnit mover,Vector3 point)
        {
            if(!InGroup)return Battle.EnemyHealth>0&&OverlapsUnit(mover,enemy,point);
            foreach(var member in Group.Members)
                if(member.Health>0&&OverlapsUnit(mover,GroupUnit(member.Id),point))return true;
            return false;
        }

        private static bool OverlapsUnit(ExplorationUnit mover,ExplorationUnit other,Vector3 point)
        {
            if(other==null||other==mover)return false;
            var delta=point-other.transform.position;
            if(Mathf.Abs(delta.y)>.7f)return false;
            var clearance=mover.Agent.radius+other.Agent.radius+.06f;
            return delta.x*delta.x+delta.z*delta.z<clearance*clearance;
        }

        private bool CommitContinuousMovement(ExplorationUnit mover,Vector3 requested)
        {
            var route=PlanContinuousMovement(mover,requested,commandPath??=new NavMeshPath(),out var distance);
            if(route!=TacticalRouteStatus.Reachable||distance<=.04f||!mover.ApplyPlannedMove(commandPath,distance))
            {
                session.Say(route==TacticalRouteStatus.TooFar?$"Destino inaccesible · {distance:0.0} m; quedan {TacticalMovementLeft:0.0} m.":
                    route==TacticalRouteStatus.Occupied?"Destino inaccesible · ocupado por otra unidad.":"Destino inaccesible · elige terreno navegable.");
                return false;
            }
            if(InGroup)
            {
                if(!Group.Move(distance)){mover.Stop();return false;}
                groupMovement=StartCoroutine(WatchGroupMovement(mover));
                return true;
            }
            if(!Battle.Move(distance)){mover.Stop();return false;}
            StartCoroutine(ObserveSoloMovement(mover.transform.position));
            Sync();
            return true;
        }
    }
}

