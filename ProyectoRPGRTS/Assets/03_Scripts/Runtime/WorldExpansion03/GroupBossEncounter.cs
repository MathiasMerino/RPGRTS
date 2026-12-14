using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Aethernia
{
    public enum CampaignEnemyTurn { Normal,Windup,Detonate }
    public sealed partial class GroupTurnSequence
    {
        private readonly HashSet<string> heavyActors=new(),heavyCharging=new();
        private int nextBossWarning=2,bossWarnedRound;private int bossBaseDamage;private float bossBaseRadius;
        public TacticalCombatant CampaignBoss{get;private set;}
        public int BossPhase{get;private set;}=1;
        public bool BossTelegraphed{get;private set;}
        public Vector3 BossTarget{get;private set;}
        public float BossRadius=>bossBaseRadius+(BossPhase==2?.4f:0);
        public string BossMessage{get;private set;}="";
        public bool IsHeavy(TacticalCombatant actor)=>heavyActors.Contains(actor.Id);
        public void ConfigureHeavy(TacticalCombatant actor){if(actor!=null&&actor.Hostile)heavyActors.Add(actor.Id);}
        public void ConfigureBoss(TacticalCombatant boss,int health,int damage,int armour,float radius)
        {
            if(boss==null||!boss.Hostile||health<1||damage<1)throw new ArgumentException("Invalid guardian");
            CampaignBoss=boss;bossBaseDamage=damage;bossBaseRadius=Mathf.Clamp(radius,.5f,5);
            boss.Profile.Health=health;boss.Profile.Damage=damage;boss.Armour=armour;boss.Health=health;
        }
        public CampaignEnemyTurn PrepareCampaignEnemyTurn(Vector3 heroAt)
        {
            if(Finished||!Current.Hostile||!ActionAvailable)return CampaignEnemyTurn.Normal;
            if(Current==CampaignBoss)
            {
                if(BossPhase==1&&Current.Health*2<=Current.Profile.Health)
                {BossPhase=2;Current.Profile.Damage=bossBaseDamage+1;BossMessage="Guardián · fase II: rituales más frecuentes.";}
                if(BossTelegraphed&&Round>bossWarnedRound)return CampaignEnemyTurn.Detonate;
                if(Round>=nextBossWarning&&!BossTelegraphed)
                {
                    BossTelegraphed=true;BossTarget=heroAt;bossWarnedRound=Round;
                    Current.Guarding=true;ActionAvailable=false;
                    LastResolution=new CombatResolution(++sequence,CombatSide.Enemy,CombatActionKind.Guard);
                    BossMessage="¡Ritual anunciado! Sal de la señal antes del próximo turno del guardián.";
                    return CampaignEnemyTurn.Windup;
                }
            }
            if(heavyActors.Contains(Current.Id))
            {
                if(heavyCharging.Remove(Current.Id))return CampaignEnemyTurn.Normal;
                heavyCharging.Add(Current.Id);Current.Guarding=true;ActionAvailable=false;
                LastResolution=new CombatResolution(++sequence,CombatSide.Enemy,CombatActionKind.Guard);
                BossMessage="El acorazado prepara un golpe lento y peligroso.";
                return CampaignEnemyTurn.Windup;
            }
            return CampaignEnemyTurn.Normal;
        }
        public bool DetonateBoss(Func<TacticalCombatant,Vector3> position)
        {
            if(Finished||Current!=CampaignBoss||!BossTelegraphed||Round<=bossWarnedRound||!ActionAvailable||position==null)return false;
            campaignHits.Clear();
            foreach(var actor in Members.Where(m=>!m.Hostile&&m.Health>0))
            {
                var distance=Vector3.ProjectOnPlane(position(actor)-BossTarget,Vector3.up).magnitude;
                if(distance>BossRadius)continue;
                var before=actor.Health;
                var guarded=actor.Guarding;
                var damage=HeroActionRules.GuardedDamage(Current.Profile.Damage+1,guarded,HeroActionRules.GuardReduction(actor.Profile));
                actor.Health=Math.Max(0,before-damage);actor.Guarding=false;
                Add(actor,new CombatResolution(++sequence,CombatSide.Enemy,CombatActionKind.Attack,hit:true,damage:before-actor.Health,before:before,after:actor.Health,guarded:guarded));
            }
            if(campaignHits.Count==0)LastResolution=new CombatResolution(++sequence,CombatSide.Enemy,CombatActionKind.Wait);
            BossTelegraphed=false;ActionAvailable=false;nextBossWarning=Round+(BossPhase==2?1:2);
            BossMessage=campaignHits.Count==0?"El ritual golpea una zona vacía.":"El ritual estalla en la zona anunciada.";
            return true;
        }
    }
}
