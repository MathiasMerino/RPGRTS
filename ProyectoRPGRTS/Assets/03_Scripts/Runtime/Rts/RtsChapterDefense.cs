using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace Aethernia
{
    public sealed partial class RtsBattleController
    {
        public bool ChapterDefense => IncludesHero && (ContextId == Chapter01Log.Defense || KingdomDefense);
        public int DefenseIntegrity { get; private set; }
        public const int MaximumDefenseIntegrity = 6;
        public Vector3 DefensePost { get; private set; }
        private float defenseHitAt;

        public bool BeginChapterDefense(ExplorationUnit hero, Vector3 post)
        {
            var recruits = session.State.Army.Where(r => r.Health > 0).ToArray();
            if (recruits.Length < 2 || !NavMesh.SamplePosition(post, out var at, .65f, NavMesh.AllAreas)) return false;
            return BeginHeroForce(hero, recruits, false, 3, true, at.position);
        }

        private void PrepareChapterDefense(Vector3 post)
        {
            DefensePost = post;
            DefenseIntegrity = MaximumDefenseIntegrity;
            defenseHitAt = 0;
            Preparing = true;
            foreach (var soldier in soldiers)
            {
                soldier.Unit.Select(false);
                if (soldier.Team == 1) soldier.Unit.gameObject.SetActive(false);
            }
            session.Say("Defensa del paso · selecciona al héroe y sus tropas y reúne a dos junto al hito.");
        }

        private void TickChapterDefensePreparation()
        {
            nextTick = Time.time + .15f;
            if (!ArrivedAt(DefensePost)) return;
            Preparing = false;
            RevealPreparedEnemies();
            if(!KingdomDefense)session.Chapter01.DefenseFormationReady();
            session.Say("¡Oleada en camino! Protege el hito. Clic derecho sobre un rival para atacar.");
        }

        private void TickChapterDefense()
        {
            foreach (var raider in soldiers)
            {
                if (raider.Team != 1 || !IsLive(raider)) continue;
                var point = raider.Unit.transform.position;
                var defender = LocalTarget(raider, raider.Range, point, raider.Range);
                if (defender != null)
                {
                    if (raider.Unit.IsMoving) raider.Unit.Stop();
                    if (Time.time >= raider.AttackAt) Strike(raider, defender);
                    continue;
                }
                if (Vector3.Distance(point, DefensePost) <= 1.45f)
                {
                    if (Time.time >= defenseHitAt)
                    {
                        DefenseIntegrity--;
                        defenseHitAt = Time.time + 1.6f;
                        session.Say($"Atacan el hito · integridad {DefenseIntegrity}/{MaximumDefenseIntegrity}.");
                        if (DefenseIntegrity == 0) return;
                    }
                }
                else if (Time.time >= raider.RepathAt)
                {
                    raider.RepathAt = Time.time + .75f;
                    raider.Unit.TryMoveTo(DefensePost);
                }
            }
        }
    }
}