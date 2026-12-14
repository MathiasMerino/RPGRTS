using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Aethernia
{
    public sealed partial class TurnEncounter
    {
        private readonly TacticalBoard board = new();
        private readonly List<ExplorationUnit> boardOccupants = new();
        private readonly List<Vector3> gridPreviewPath = new();
        private ExplorationUnit boardActor;
        private Vector3 boardOrigin;
        private float boardBudget = -1;
        private Coroutine gridWalk;
        private ExplorationUnit gridWalker;

        public bool GridEnabled { get; private set; }
        public bool GridMoving => gridWalker != null;
        public bool GridDisengaged => InGroup ? Group.Current.Disengaged : Battle != null && Battle.HeroDisengaged;
        public bool GridActionAvailable => (InGroup ? Group.ActionAvailable : Battle?.ActionAvailable) == true;

        public void CancelMovementSelection(){if(!GridMoving){GridEnabled=false;InvalidateGrid();}}

        public bool EnableGrid()
        {
            if (!CanUseCoreCommands || session.Mode != PrototypeMode.TurnCombat) return false;
            GridEnabled = true;session.NotifyLearning("grid-open");
            session.Say("Cuadrícula activa. Clic derecho para avanzar por casillas.");
            return true;
        }

        public bool GridDisengage()
        {
            if (!GridEnabled || !CanUseCoreCommands) return false;
            if (!(InGroup ? Group.Disengage() : Battle.Disengage())) return false;
            session.Say("Destrabarse: gastas una acción. Puedes moverte sin provocar reacciones este turno.");
            return true;
        }

        internal bool GridPreview(out IEnumerable<Vector3> destinations)
        {
            destinations = null;
            if (!GridEnabled || !CanUseCoreCommands || session.Mode != PrototypeMode.TurnCombat) return false;
            var mover = InGroup ? GroupUnit(Group.Current.Id) : hero;
            var budget = InGroup ? Group.MovementRemaining : Battle.MovementRemaining;
            if (mover == null || budget <= .05f) return false;
            var start = mover.transform.position;
            if (mover != boardActor || (boardOrigin - start).sqrMagnitude > .01f || !Mathf.Approximately(boardBudget, budget))
            {
                boardActor = mover;
                boardOrigin = start;
                boardBudget = budget;
                boardOccupants.Clear();
                if (InGroup)
                {
                    foreach (var actor in Group.Members)
                        if (actor.Health > 0) boardOccupants.Add(GroupUnit(actor.Id));
                }
                else boardOccupants.Add(enemy);
                board.Build(mover, boardOccupants, budget);
            }
            destinations = board.Destinations;
            return true;
        }

        internal IEnumerable<(Vector3 Point,bool Occupied)> GridUnavailable=>board.Unavailable;

        internal bool GridRoute(Vector3 destination, List<Vector3> steps, out float cost, out bool danger)
        {
            steps.Clear();
            cost = 0;
            danger = false;
            if (!GridPreview(out _) || !board.Path(destination, steps, out cost)) return false;
            var mover = boardActor;
            var last = mover.transform.position;
            foreach (var step in steps)
            {
                if (ExitsThreat(mover, last, step, false)) { danger = true; break; }
                last = step;
            }
            return true;
        }

        private void ApproachOnGrid()
        {
            if (!GridPreview(out var destinations) || !CoreTarget(out var mover,out var target,out _)) return;
            var profile=InGroup?Group.Current.Profile:session.HeroProfile;
            if (Vector3.Distance(mover.transform.position,target.transform.position)<=profile.Range&&HasClearAttackLine(mover,target)) return;
            if(!TryApproachDestination(mover,target,profile.Range,10000,out var goal))return;
            var route=new UnityEngine.AI.NavMeshPath();
            var best=float.PositiveInfinity;
            Vector3? choice=null;
            foreach(var cell in destinations)
            {
                if (!GridRoute(cell,gridPreviewPath,out var cost,out var danger)||danger) continue;
                if(!UnityEngine.AI.NavMesh.CalculatePath(cell,goal,mover.Agent.areaMask,route)||route.status!=UnityEngine.AI.NavMeshPathStatus.PathComplete)continue;
                float remaining=0;var corners=route.corners;
                for(int i=1;i<corners.Length;i++)remaining+=Vector3.Distance(corners[i-1],corners[i]);
                var score=remaining+cost*.001f;
                if(score>=best)continue;
                best=score;
                choice=cell;
            }
            if(choice.HasValue)MoveOnGrid(choice.Value);
            else session.Say("Destino inaccesible: elige una ruta libre o usa Destrabarse.");
        }

        private bool MoveOnGrid(Vector3 point)
        {
            if (!GridRoute(point, gridPreviewPath, out _, out _))
            {
                session.Say("Destino inaccesible: elige una casilla libre dentro de tu movimiento.");
                return false;
            }
            gridWalker = boardActor;
            gridWalk = StartCoroutine(WalkGrid(gridWalker, gridPreviewPath.ToArray()));
            return true;
        }

        private IEnumerator WalkGrid(ExplorationUnit unit, Vector3[] steps)
        {
            yield return null;
            var lastCell=unit.transform.position;var tutorialStart=lastCell;
            foreach (var step in steps)
            {
                if (unit == null || session.Mode != PrototypeMode.TurnCombat) break;
                while (session.Paused) yield return null;
                var start = unit.transform.position;
                var cost = Vector3.Distance(lastCell, step);
                var budget = InGroup ? Group.MovementRemaining : Battle.MovementRemaining;
                if (cost > budget + .01f || !unit.TryMoveTo(step, cost + .30f))
                {
                    session.Say("Destino inaccesible: se interrumpió el recorrido.");
                    break;
                }
                ExitsThreat(unit, start, step, true);
                if (InGroup ? Group.Finished || Group.Current.Health <= 0 : Battle == null || Battle.Finished)
                {
                    unit.Stop();
                    if(InGroup && !Group.Finished && Group.Current.Health<=0)
                    {
                        Group.EndTurn();
                        GroupRefresh();
                    }
                    break;
                }
                var paid = InGroup ? Group.Move(cost) : Battle.Move(cost);
                if (!paid) { unit.Stop(); break; }
                var limit = Time.time + 4;
                yield return null;
                while (unit.IsMoving && Time.time < limit) yield return null;
                if (TacticalBoard.HorizontalDistance(unit.transform.position, step) > .27f)
                {
                    unit.Stop();
                    session.Say("Destino inaccesible: un obstáculo interrumpió el paso.");
                    break;
                }
                lastCell=step;
            }
            ReportTutorialMovement(unit,tutorialStart);
            gridWalk = null;
            gridWalker = null;
            if(WorldV10.Instance!=null)GridEnabled=false;
            boardBudget = -1;
        }

        private void InvalidateGrid() => boardBudget=-1;

        private void ClearGrid()
        {
            if (gridWalk != null) StopCoroutine(gridWalk);
            if (gridWalker != null) gridWalker.Stop();
            gridWalk = null;
            gridWalker = null;
            boardActor = null;
            boardBudget = -1;
            GridEnabled = false;
        }

        private static bool CrossesReach(Vector3 from, Vector3 to, Vector3 enemyAt, float reach)
        {
            return Mathf.Abs(from.y-enemyAt.y) < .7f &&
                TacticalBoard.HorizontalDistance(from, enemyAt) <= reach + .01f &&
                TacticalBoard.HorizontalDistance(to, enemyAt) > reach + .01f;
        }

        private bool ExitsThreat(ExplorationUnit mover, Vector3 from, Vector3 to, bool resolve)
        {
            if (!GridEnabled) return false;
            if (!InGroup)
            {
                var reactor = mover == hero ? enemy : hero;
                var side = reactor == hero ? CombatSide.Player : CombatSide.Enemy;
                var reach = reactor == hero ? MeleeThreat(session.HeroProfile) : 1.5f;
                if (reactor == null || reach <= 0 || Battle == null || !Battle.CanReact(side) ||
                    !CrossesReach(from,to,reactor.transform.position,reach) || !HasThreatSight(reactor,mover,from)) return false;
                if (resolve && Battle.Opportunity(side, out var result))
                {
                    Publish(result);
                    if (side == CombatSide.Player) Show(EncounterCue.Attack,result);
                    else if (result.Hit) Show(Battle.Finished?EncounterCue.Defeat:EncounterCue.Hit,result);
                    Sync();
                    if (!resolutionSent) session.Say(result.Hit ? $"Ataque de oportunidad · {result.Damage} PV." : "Ataque de oportunidad · falló.");
                }
                return true;
            }

            var members = Group.Members;
            TacticalCombatant victim = null;
            foreach (var member in members)
                if (GroupUnit(member.Id) == mover) { victim=member; break; }
            if (victim == null || victim.Disengaged || victim.Health <= 0) return false;
            var found = false;
            foreach (var reactor in members)
            {
                if (reactor.Hostile == victim.Hostile || reactor.Health <= 0 || reactor.ReactionUsed) continue;
                var reach = reactor.GuardianStyle == GuardianStyle.None ? MeleeThreat(reactor.Profile) : 0;
                var actor = GroupUnit(reactor.Id);
                if (actor == null || reach <= 0 || !CrossesReach(from,to,actor.transform.position,reach) ||
                    !HasThreatSight(actor,mover,from)) continue;
                if (!resolve) return true;
                if (!Group.Opportunity(reactor,victim)) continue;
                found = true;
                GroupPresent(reactor,victim);
                var result=Group.LastResolution;
                session.Say(result.Hit ? $"Ataque de oportunidad · {result.Damage} PV." : "Ataque de oportunidad · falló.");
                if (victim.Health <= 0) { mover.Stop(); GroupRefresh(); break; }
            }
            return found;
        }

        private static bool HasThreatSight(ExplorationUnit reactor,ExplorationUnit mover,Vector3 from)
        {
            var eye=Vector3.up*.9f;
            return !Physics.Linecast(reactor.transform.position+eye,from+eye,out var hit,~0,QueryTriggerInteraction.Ignore) ||
                hit.transform.IsChildOf(mover.transform);
        }

        private static float MeleeThreat(ClassProfile profile) => profile.Range <= 2.2f ? Mathf.Min(profile.Range,1.5f) : 0;
    }
}
