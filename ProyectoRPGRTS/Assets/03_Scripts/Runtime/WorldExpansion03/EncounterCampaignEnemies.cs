using System.Linq;
using UnityEngine;
namespace Aethernia
{
    public sealed partial class TurnEncounter
    {
        private LineRenderer bossSignal;
        public void ConfigureCampaignEnemies(CampaignEncounterKind kind)
        {
            var rules=WorldExpansionRules.Shared;if(Group==null||rules==null)return;
            var first=Group.Members.First(m=>m.Id=="enemy-0");
            if(kind==CampaignEncounterKind.Boss)
            {
                first.Profile=new ClassProfile("mage","Guardián del Umbral",rules.BossHealth,rules.BossDamage,6,2);
                first.GuardianStyle=GuardianStyle.Arcane;Group.ConfigureBoss(first,rules.BossHealth,rules.BossDamage,rules.BossArmour,rules.BossRadius);
                GroupUnit(first.Id).Agent.speed=2;
            }
            else
            {
                var definition=rules.Enemy(kind==CampaignEncounterKind.Resistant?"resistant":"melee");
                Apply(first,definition);if(kind==CampaignEncounterKind.Resistant)Group.ConfigureHeavy(first);
                var ranged=Group.Members.FirstOrDefault(m=>m.Id=="enemy-1");if(ranged!=null){Apply(ranged,rules.Enemy("ranged"));ranged.GuardianStyle=GuardianStyle.Archer;}
            }
            GroupRefresh();
            void Apply(TacticalCombatant actor,CampaignEnemyDefinition d)
            {actor.Title=d.Title;actor.Profile=new ClassProfile(actor.Id,d.Title,d.Health,d.Damage,d.Range,d.Speed);actor.Armour=d.Armour;actor.Health=d.Health;GroupUnit(actor.Id).Agent.speed=d.Speed;}
        }
        private bool HandleCampaignEnemyTurn()
        {
            var decision=Group.PrepareCampaignEnemyTurn(hero.transform.position);
            if(decision==CampaignEnemyTurn.Normal)return false;
            var source=Group.Current;
            if(decision==CampaignEnemyTurn.Detonate)
            {
                Group.DetonateBoss(actor=>GroupUnit(actor.Id).transform.position);
                for(var i=0;i<Group.CampaignHits.Count;i++){Group.SelectCampaignResolution(i);GroupPresent(source,Group.CampaignHits[i].Target);}
            }
            else GroupPresent(source,source);
            session.Say(Group.BossMessage);UpdateBossSignal();return true;
        }
        private void UpdateBossSignal()
        {
            var active=GroupActive&&Group.CampaignBoss!=null&&Group.BossTelegraphed;
            if(!active){if(bossSignal!=null)bossSignal.enabled=false;return;}
            if(bossSignal==null)
            {
                var node=new GameObject("Señal del ritual · salida segura");node.transform.SetParent(transform,false);
                bossSignal=node.AddComponent<LineRenderer>();bossSignal.useWorldSpace=true;bossSignal.loop=true;bossSignal.positionCount=64;
                bossSignal.sharedMaterial=groupFeedback.SharedEffectMaterial;bossSignal.startWidth=bossSignal.endWidth=.065f;
            }
            bossSignal.enabled=true;
            bossSignal.startColor=bossSignal.endColor=Group.BossPhase==2?new Color(1,.23f,.1f,.95f):new Color(1,.64f,.18f,.95f);
            var centre=Group.BossTarget+Vector3.up*.08f;
            for(var i=0;i<64;i++){var angle=i*Mathf.PI*2/64;bossSignal.SetPosition(i,centre+new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*Group.BossRadius);}
        }
    }
}
