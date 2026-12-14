using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Aethernia
{
    [Serializable] public sealed class EnemyLootRecord
    {
        public string Key="",ItemId="";
        public Vector3 Position;
        public bool Claimed;
    }
    // One deterministic roll per configured finite encounter; persisted even when nothing drops.
    public static class EnemyLootOperations
    {
        private static uint Seed(string value){uint hash=2166136261;foreach(char c in value){hash^=c;hash*=16777619;}return hash;}
        public static bool Roll(PrototypeState s,EnemyLootEntry entry,Vector3 at)
        {
            if(s.EnemyLoot==null)s.EnemyLoot=new List<EnemyLootRecord>();
            if(entry==null||s.EnemyLoot.Count>=16||s.EnemyLoot.Any(x=>x.Key==entry.Key)||!s.Facts.Contains(entry.VictoryFact)||
                string.IsNullOrEmpty(entry.Key)||entry.Key.Length>40||entry.Items==null||entry.Items.Length==0)return false;
            var choices=entry.Items.Where(x=>x!=null&&x.Weight>0&&x.Weight<=1000&&WorldOperations.KnownItem(x.ItemId)).ToArray();
            if(choices.Length==0)return false;
            var rng=new System.Random((int)(Seed(s.ClassId+"|"+s.RaceId+"|"+entry.Key)&0x7fffffff));
            string item="";
            if(rng.NextDouble()<Mathf.Clamp01(entry.Chance)){int pick=rng.Next(choices.Sum(x=>x.Weight));foreach(var choice in choices){pick-=choice.Weight;if(pick<0){item=choice.ItemId;break;}}}
            s.EnemyLoot.Add(new EnemyLootRecord{Key=entry.Key,ItemId=item,Position=at,Claimed=item==""});return true;
        }
        public static bool Claim(PrototypeState s,string key)
        {
            var record=s.EnemyLoot?.FirstOrDefault(x=>x.Key==key);
            if(record==null||record.Claimed||string.IsNullOrEmpty(record.ItemId)||!WorldOperations.AddItem(s,record.ItemId,1))return false;
            record.Claimed=true;return true;
        }
        public static bool Valid(PrototypeState s)
        {
            if(s.EnemyLoot==null)return true; // Older save files have no new records.
            return s.EnemyLoot.Count<=16&&s.EnemyLoot.All(x=>x!=null&&!string.IsNullOrWhiteSpace(x.Key)&&x.Key.Length<=40&&
                x.ItemId!=null&&(x.ItemId==""?x.Claimed:WorldOperations.KnownItem(x.ItemId))&&
                float.IsFinite(x.Position.x)&&float.IsFinite(x.Position.y)&&float.IsFinite(x.Position.z)&&x.Position.sqrMagnitude<1000000)&&
                s.EnemyLoot.Select(x=>x.Key).Distinct().Count()==s.EnemyLoot.Count;
        }
    }
}
