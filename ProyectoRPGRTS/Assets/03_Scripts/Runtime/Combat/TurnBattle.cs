using System;

namespace Aethernia
{
    public sealed partial class TurnBattle
    {
        public GroupTurnSequence Group { get; private set; }
        public static TurnBattle CreateGroup(System.Collections.Generic.IReadOnlyList<TacticalCombatant> members,int seed,bool rescueRules=false)
        {
            var hero=System.Linq.Enumerable.First(members,m=>m.Hero);
            var result=new TurnBattle(hero.Profile,hero.Health,hero.Weapon,hero.Armour,seed,false);
            result.Group=new GroupTurnSequence(members,seed,rescueRules);return result;
        }
        private readonly Random random;
        private readonly ClassProfile profile;
        private readonly int weaponBonus;
        private readonly int armourBonus;
        private bool guarding;
        private bool recovered;
        private int sequence;
        private bool enemyActionAvailable;
        private bool enemyFirst;
        private bool heroReacted, enemyReacted;
        internal bool HeroDisengaged { get; private set; }
        public TurnPhase Phase { get; private set; } = TurnPhase.Player;
        public int Round { get; private set; } = 1;
        public CombatResolution LastHeroResolution { get; private set; }
        public CombatResolution LastEnemyResolution { get; private set; }
        public int HeroHealth { get; private set; }
        public int EnemyHealth { get; private set; }
        public int EnemyMaximum { get; }
        private readonly int enemyDamage;
        public bool ActionAvailable { get; private set; } = true;
        public bool Guarding => guarding;
        public bool RecoveryUsed => recovered;
        public float MovementRemaining { get; private set; } = 4;
        public int HeroInitiative { get; }
        public int EnemyInitiative { get; }
        public bool Finished => HeroHealth <= 0 || EnemyHealth <= 0;
        public bool Won => EnemyHealth <= 0 && HeroHealth > 0;
        public string Message { get; private set; } = "Tu turno: moverte, atacar o defender; después Finalizar turno.";
        public TurnBattle(ClassProfile hero, int health, int weapon, int armour, int seed, bool enemyOpeningInReach = true, int enemyHealth = 18, int enemyDamage = 3)
        {
            EnemyMaximum = EnemyHealth = Math.Max(1, enemyHealth); this.enemyDamage = Math.Max(1, enemyDamage);
            profile = hero; HeroHealth = health; weaponBonus = weapon; armourBonus = armour; random = new Random(seed);TechniqueFocus=hero.Combat?.FocusCapacity??0;
            HeroInitiative = random.Next(1, 21) + HeroActionRules.InitiativeBonus(hero);
            EnemyInitiative = random.Next(1, 21);
            if (EnemyInitiative > HeroInitiative && enemyOpeningInReach) ResolveEnemyAttack(true);
            if (Finished) Phase = TurnPhase.Finished;
            Message = "Iniciativa " + HeroInitiative + " / " + EnemyInitiative + ". " + (EnemyInitiative > HeroInitiative ? "El rival actúa primero; ahora es tu turno." : "Actúas primero.");
        }
        public bool Attack(float distance)
        {
            if (Phase != TurnPhase.Player || Finished || !ActionAvailable || distance > profile.Range || distance < 0 || float.IsNaN(distance) || float.IsInfinity(distance)) { Message = "Sin acción o fuera de alcance."; return false; }
            ResolveHeroAttack(false);
            ActionAvailable = false;
            return true;
        }
        private void ResolveHeroAttack(bool opportunity)
        {
            var roll = random.Next(1, 21);
            var modifier=HeroActionRules.Accuracy(profile)+CampaignAccuracy;
            var hit = roll + modifier >= 12;
            var before = EnemyHealth;
            if (hit) EnemyHealth = Math.Max(0, EnemyHealth - HeroActionRules.AttackDamage(profile,weaponBonus));
            LastHeroResolution = new CombatResolution(++sequence, CombatSide.Player, CombatActionKind.Attack, roll, hit, before-EnemyHealth, 0, before, EnemyHealth,modifier:modifier,defense:12,opportunity:opportunity);
            if (Finished) Phase = TurnPhase.Finished;
            Message = "d20=" + roll + (hit ? "; impacto. Enemigo: " + EnemyHealth : "; fallo.");
        }
        internal bool Disengage()
        {
            if (Phase != TurnPhase.Player || Finished || !ActionAvailable) return false;
            HeroDisengaged = true;
            ActionAvailable = false;
            return true;
        }
        internal bool CanReact(CombatSide side) => !Finished &&
            (side == CombatSide.Player ? Phase == TurnPhase.Enemy && !heroReacted :
                Phase == TurnPhase.Player && !enemyReacted && !HeroDisengaged);
        internal bool Opportunity(CombatSide side, out CombatResolution result)
        {
            result = default;
            if (!CanReact(side)) return false;
            if (side == CombatSide.Player)
            {
                heroReacted = true;
                ResolveHeroAttack(true);
                result = LastHeroResolution;
            }
            else
            {
                enemyReacted = true;
                ResolveEnemyAttack(true,true);
                result = LastEnemyResolution;
                if(Finished) Phase = TurnPhase.Finished;
            }
            return true;
        }
        public bool Guard()
        {
            if (Phase != TurnPhase.Player || Finished || !ActionAvailable) return false;
            guarding = true; ActionAvailable = false;
            LastHeroResolution = new CombatResolution(++sequence, CombatSide.Player, CombatActionKind.Guard);
            Message = "Guardia: reduce el siguiente daño."; return true;
        }
        public bool Recover()
        {
            if (Phase != TurnPhase.Player || Finished || !ActionAvailable || recovered || HeroHealth >= profile.Health) return false;
            var before = HeroHealth;
            HeroHealth = Math.Min(profile.Health, HeroHealth + 4);
            LastHeroResolution = new CombatResolution(++sequence, CombatSide.Player, CombatActionKind.Recover, healing:HeroHealth-before, before:before, after:HeroHealth);
            recovered = true; ActionAvailable = false; Message = "Recuperas hasta 4 puntos."; return true;
        }
        public bool Move(float distance)
        { if (Phase != TurnPhase.Player || Finished || float.IsNaN(distance) || float.IsInfinity(distance) || distance < 0 || distance > MovementRemaining + 0.01f) return false; MovementRemaining -= distance; LastHeroResolution = new CombatResolution(++sequence, CombatSide.Player, CombatActionKind.Move); return true; }
        public bool BeginOpeningEnemyTurn()
        {
            if(Finished||Phase!=TurnPhase.Player||Round!=1||sequence!=0||EnemyInitiative<=HeroInitiative)return false;
            enemyFirst=true;Phase=TurnPhase.Enemy;enemyActionAvailable=true;Message="El rival gana la iniciativa.";return true;
        }
        public bool BeginEnemyTurn()
        {
            if (Phase != TurnPhase.Player || Finished) return false;
            if(enemyFirst)Round++;
            Phase = TurnPhase.Enemy; enemyActionAvailable = true; enemyReacted=false; Message = "Turno del enemigo."; return true;
        }
        public bool ResolveEnemyAction(bool inReach)
        {
            if (Phase != TurnPhase.Enemy || !enemyActionAvailable || Finished) return false;
            enemyActionAvailable = false; ResolveEnemyAttack(inReach); return true;
        }
        private void ResolveEnemyAttack(bool inReach,bool opportunity=false)
        {
            var before = HeroHealth; var roll = inReach ? random.Next(1, 21) : 0;
            var defense=HeroActionRules.Defense(profile)+armourBonus+campaignShield;
            var hit = inReach && roll + 2 >= defense;
            if (hit) HeroHealth = Math.Max(0, HeroHealth - HeroActionRules.GuardedDamage(enemyDamage,guarding,HeroActionRules.GuardReduction(profile)));
            LastEnemyResolution = new CombatResolution(++sequence, CombatSide.Enemy,
                inReach ? CombatActionKind.Attack : CombatActionKind.Wait, roll, hit, before-HeroHealth, 0, before, HeroHealth, guarding && hit,modifier:2,defense:defense,opportunity:opportunity);
        }
        public bool FinishEnemyTurn()
        {
            if (Phase != TurnPhase.Enemy || enemyActionAvailable) return false;
            guarding = false; campaignShield=0;CampaignEnemyRooted=false; ActionAvailable = true; MovementRemaining = 4; heroReacted=false; HeroDisengaged=false;
            Phase = Finished ? TurnPhase.Finished : TurnPhase.Player; if(!enemyFirst)Round++;
            Message = Finished ? "Has sido derrotado. Reinicia el encuentro para probar de nuevo." : "Tu turno. Salud: " + HeroHealth;
            return true;
        }
        // API síncrona previa: misma tirada y daño. La UI puede avanzar las tres fases por separado.
        public void EndTurn(bool enemyInReach)
        { if (BeginEnemyTurn()) { ResolveEnemyAction(enemyInReach); FinishEnemyTurn(); } }
    }
}
