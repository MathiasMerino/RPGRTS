using System;
using UnityEngine;
namespace Aethernia
{
    public enum CompanionOrder { Follow,Hold,Attack,Defend,Regroup }
    [Serializable]public sealed class WorldCampaignProgress
    {
        public int Revision,Formation,Doctrine,SupplyRuns,ThreatRuns,AssaultLosses;
        public float NextDeliveryAt,NextThreatAt;
        public string ConvoyChoice="";
    }
    public static class WorldCampaignState
    {
        public const string Intro="wge03:intro";
        public static void Ensure(PrototypeState s)
        {s.Campaign03??=new();s.Campaign03.ConvoyChoice??="";if(KingdomOperations.Enabled(s))s.Campaign03.Revision=1;}
        public static bool Growth(PrototypeState s)=>s.Facts.Contains(Intro);
        public static bool Valid(PrototypeState s)
        {
            var p=s.Campaign03;if(p==null)return true;
            bool Finite(float n)=>!float.IsNaN(n)&&!float.IsInfinity(n)&&n>=0;
            if(p.Revision<0||p.Revision>1||p.Formation<0||p.Formation>1||p.Doctrine<0||p.Doctrine>2||
                p.SupplyRuns<0||p.SupplyRuns>3||p.ThreatRuns<0||p.ThreatRuns>3||p.AssaultLosses<0||p.AssaultLosses>1000||
                !Finite(p.NextDeliveryAt)||!Finite(p.NextThreatAt))return false;
            if(p.ConvoyChoice!=null&&p.ConvoyChoice!=""&&p.ConvoyChoice!="aid"&&p.ConvoyChoice!="keep")return false;
            if(p.Revision==0&&(p.Formation!=0||p.Doctrine!=0||p.SupplyRuns!=0||p.ThreatRuns!=0||p.AssaultLosses!=0||
                p.NextDeliveryAt!=0||p.NextThreatAt!=0||!string.IsNullOrEmpty(p.ConvoyChoice)))return false;
            return true;
        }
    }
}
