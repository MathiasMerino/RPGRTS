using System;
using UnityEngine;
namespace Aethernia
{
    [Serializable] public sealed class EnemyLootWeight
    {
        public string ItemId; [Min(1)] public int Weight=1;
        public EnemyLootWeight(string id,int weight){ItemId=id;Weight=weight;}
    }
    [Serializable] public sealed class EnemyLootEntry
    {
        public string Key,VictoryFact; [Range(0,1)] public float Chance=.75f;
        public EnemyLootWeight[] Items;
    }
    [CreateAssetMenu(menuName="Aethernia/Enemy loot rules")]
    public sealed class EnemyLootRules:ScriptableObject
    {
        public EnemyLootEntry[] Entries={
            new(){Key="wagon",VictoryFact="ch01:wagon-threat:combat",Chance=.75f,Items=new[]{new EnemyLootWeight("training-sword",1),new("cloth",1),new("ration",2),new("forge-ore",2),new("frontier-shield",1)}},
            new(){Key="mill",VictoryFact="ch01:mill-threat:combat",Chance=.85f,Items=new[]{new EnemyLootWeight("iron-helm",1),new("travel-gloves",2),new("traveller-boots",2),new("bronze-ring",1)}},
            new(){Key="guardian-one",VictoryFact="umbral-battle-1",Chance=.75f,Items=new[]{new EnemyLootWeight("forge-ore",2),new("frontier-shield",1),new("travel-gloves",2),new("ration",2)}},
            new(){Key="guardian-two",VictoryFact="umbral-battle-2",Chance=.85f,Items=new[]{new EnemyLootWeight("bronze-ring",2),new("reinforced-vest",1),new("pilgrim-charm",1),new("traveller-boots",2)}}
        };
        public static EnemyLootRules Shared=>Resources.Load<EnemyLootRules>("AetherniaMasterV5Loot");
    }
}
