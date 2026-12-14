using System;
namespace Aethernia
{
    public enum CampaignEncounterKind { Melee,Mixed,Resistant,Boss }
    [Serializable]public sealed class CampaignEnemyDefinition
    {
        public string Id,Title;public int Health,Damage,Armour;public float Range,Speed;
        public CampaignEnemyDefinition(string id,string title,int health,int damage,int armour,float range,float speed)
        {Id=id;Title=title;Health=health;Damage=damage;Armour=armour;Range=range;Speed=speed;}
        public static CampaignEnemyDefinition[] Defaults()=>new[]{
            new CampaignEnemyDefinition("melee","Esqueleto de frontera",16,3,0,1.5f,2.5f),
            new CampaignEnemyDefinition("ranged","Vigía esquelético",14,3,0,6,2.5f),
            new CampaignEnemyDefinition("resistant","Guerrero acorazado",26,5,2,1.6f,1.7f)};
    }
    public enum FrontierThreatState { Idle,Patrol,Investigate,Pursue,Attack,Return,Dead }
    public readonly struct FrontierThreatSituation
    {
        public readonly bool Alive,Enabled,Visible,InDetection,InAttack,OutsideLeash,LostRecently,AtHome;
        public FrontierThreatSituation(bool alive,bool enabled,bool visible,bool detect,bool attack,bool outside,bool lost,bool home)
        {Alive=alive;Enabled=enabled;Visible=visible;InDetection=detect;InAttack=attack;OutsideLeash=outside;LostRecently=lost;AtHome=home;}
    }
    public static class FrontierThreatPolicy
    {
        public static FrontierThreatState Decide(FrontierThreatSituation s)
        {
            if(!s.Alive)return FrontierThreatState.Dead;
            if(!s.Enabled)return FrontierThreatState.Idle;
            if(s.OutsideLeash)return FrontierThreatState.Return;
            if(s.Visible&&s.InDetection)return s.InAttack?FrontierThreatState.Attack:FrontierThreatState.Pursue;
            if(s.LostRecently)return FrontierThreatState.Investigate;
            return s.AtHome?FrontierThreatState.Patrol:FrontierThreatState.Return;
        }
    }
}
