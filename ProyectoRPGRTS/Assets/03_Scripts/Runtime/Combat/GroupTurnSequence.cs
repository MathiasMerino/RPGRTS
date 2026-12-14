using System;
using System.Collections.Generic;
using System.Linq;

namespace Aethernia
{
    // Actor enlazado al estado existente; no almacena otra copia de salud.
    public sealed class TacticalCombatant
    {
        public string Id,Title;public ClassProfile Profile;public bool Hostile,Hero;
        public int Weapon,Armour,Initiative;
        public Func<int> ReadHealth;public Action<int> WriteHealth;
        public int Health{get=>ReadHealth();set=>WriteHealth(value);}
        internal bool Guarding,Recovered,ReactionUsed,Disengaged;
        internal int DownedRound=-1;internal bool PermanentlyDead,Stabilized,WasRescued;
        public TacticalLifeState Life=>Health>0?(WasRescued?TacticalLifeState.Recovered:TacticalLifeState.Alive):PermanentlyDead?TacticalLifeState.Dead:Stabilized?TacticalLifeState.Stabilized:TacticalLifeState.Downed;
        internal GuardianStyle GuardianStyle;
    }
    public sealed partial class GroupTurnSequence
    {
        public readonly IReadOnlyList<TacticalCombatant> Members;
        private readonly Random random;private int index,sequence;
        public int Round{get;private set;}=1;
        public bool ActionAvailable{get;private set;}=true;
        public float MovementRemaining{get;private set;}=4;
        public CombatResolution LastResolution{get;private set;}
        public TacticalCombatant Current=>Members[index];
        public bool Finished=>(RescueRules?Members.First(x=>x.Hero).PermanentlyDead||Members.All(x=>x.Hostile||x.Health<=0):Members.First(x=>x.Hero).Health<=0)||Members.All(x=>!x.Hostile||x.Health<=0);
        public bool Won=>(RescueRules?!Members.First(x=>x.Hero).PermanentlyDead&&Members.Any(x=>!x.Hostile&&x.Health>0):Members.First(x=>x.Hero).Health>0)&&Members.All(x=>!x.Hostile||x.Health<=0);
        public GroupTurnSequence(IEnumerable<TacticalCombatant> members,int seed,bool rescueRules=false)
        {
            RescueRules=rescueRules;
            random=new Random(seed);var list=members.ToList();if(list.Count<2||list.Count(x=>x.Hero)!=1||!list.Any(x=>x.Hostile)||list.Select(x=>x.Id).Distinct().Count()!=list.Count)throw new ArgumentException("Invalid tactical roster");
            foreach(var a in list)a.Initiative=random.Next(1,21)+HeroActionRules.InitiativeBonus(a.Profile);
            Members=list.OrderByDescending(x=>x.Initiative).ThenBy(x=>x.Id,StringComparer.Ordinal).ToArray();TechniqueFocus=Members.First(m=>m.Hero).Profile.Combat?.FocusCapacity??0;
            while(index<Members.Count-1&&Current.Health<=0)index++;
        }
        public bool Attack(TacticalCombatant target,float distance,bool clear,int positionalBonus=0)
        {
            if(Finished||!ActionAvailable||target==null||!Members.Contains(target)||target.Hostile==Current.Hostile||target.Health<=0||!clear||float.IsNaN(distance)||float.IsInfinity(distance)||distance<0||distance>Current.Profile.Range)return false;
            ResolveStrike(Current,target,positionalBonus,false);
            ActionAvailable=false;
            return true;
        }
        private void ResolveStrike(TacticalCombatant source,TacticalCombatant target,int positionalBonus,bool opportunity)
        {
            var roll=random.Next(1,21);
            var modifier=HeroActionRules.Accuracy(source.Profile)+positionalBonus+CampaignAccuracy(source);
            var defense=HeroActionRules.Defense(target.Profile)+target.Armour+CampaignDefense(target);
            var before=target.Health;
            var hit=roll+modifier>=defense;
            if(hit)target.Health=Math.Max(0,before-HeroActionRules.GuardedDamage(
                HeroActionRules.AttackDamage(source.Profile,source.Weapon),target.Guarding,HeroActionRules.GuardReduction(target.Profile)));
            LastResolution=new CombatResolution(++sequence,source.Hostile?CombatSide.Enemy:CombatSide.Player,CombatActionKind.Attack,
                roll,hit,before-target.Health,0,before,target.Health,target.Guarding&&hit,modifier,defense,opportunity);
            target.Guarding=false;
        }

        internal bool Opportunity(TacticalCombatant reactor,TacticalCombatant mover)
        {
            if(Finished||mover!=Current||mover.Disengaged||mover.Health<=0||reactor==null||
                reactor.Hostile==mover.Hostile||reactor.Health<=0||reactor.ReactionUsed||!Members.Contains(reactor))return false;
            reactor.ReactionUsed=true;
            ResolveStrike(reactor,mover,0,true);
            return true;
        }

        internal bool Disengage()
        {
            if(Finished||!ActionAvailable)return false;
            Current.Disengaged=true;
            ActionAvailable=false;
            return true;
        }

        internal bool GuardianSplash(TacticalCombatant target)
        {
            if(Finished||ActionAvailable||Current.GuardianStyle!=GuardianStyle.Arcane||LastResolution.Kind!=CombatActionKind.Attack||!LastResolution.Hit||LastResolution.Roll==0||target==null||!Contains(target)||target.Hostile==Current.Hostile||target.Health<=0)return false;
            var before=target.Health;
            var damage=Math.Max(1,HeroActionRules.AttackDamage(Current.Profile,Current.Weapon)/2);
            target.Health=Math.Max(0,before-HeroActionRules.GuardedDamage(damage,target.Guarding,HeroActionRules.GuardReduction(target.Profile)));
            LastResolution=new CombatResolution(++sequence,CombatSide.Enemy,CombatActionKind.Attack,hit:true,
                damage:before-target.Health,before:before,after:target.Health,guarded:target.Guarding);
            target.Guarding=false;
            return true;
        }

        public bool Guard()
        {if(Finished||!ActionAvailable)return false;Current.Guarding=true;ActionAvailable=false;LastResolution=new CombatResolution(++sequence,Current.Hostile?CombatSide.Enemy:CombatSide.Player,CombatActionKind.Guard);return true;}
        public bool TryEnemyRecovery(bool enabled)=>enabled&&Current.Hostile&&Current.Health*2<=Current.Profile.Health&&Recover();
        public bool Recover()
        {
            if(Finished||!ActionAvailable||Current.Recovered)return false;var amount=HeroActionRules.Recovery(Current.Health,Current.Profile.Health);if(amount<=0)return false;
            var before=Current.Health;Current.Health+=amount;Current.Recovered=true;ActionAvailable=false;LastResolution=new CombatResolution(++sequence,Current.Hostile?CombatSide.Enemy:CombatSide.Player,CombatActionKind.Recover,healing:amount,before:before,after:Current.Health);return true;
        }
        public bool Move(float metres)
        {if(Finished||CampaignRooted(Current)||float.IsNaN(metres)||float.IsInfinity(metres)||metres<0||metres>MovementRemaining+.01f)return false;MovementRemaining-=metres;return true;}
        public bool EndTurn()
        {
            if(Finished)return false;campaignRoots.Remove(Current.Id);do{index++;if(index>=Members.Count){index=0;Round++;}}while(Current.Health<=0);
            ObserveDowned();BonusActionAvailable=true;if(Finished)return false;
            Current.Guarding=false;Current.ReactionUsed=false;Current.Disengaged=false;ActionAvailable=true;MovementRemaining=4;CampaignStartTurn();return true;
        }
    }
}
