using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
namespace Aethernia
{
    public enum ItemKind { Weapon,Armour,Accessory,Consumable,Material,CollectiveResource,Quest,Shield,Helmet,Gloves,Boots,Trinket }
    [Serializable]public sealed class ItemDefinition
    {
        public string Id,Title,ClassId="",VisualId="",CompanionRole="";
        public ItemKind Kind;
        public int Damage,Defense,MaximumHealth,SellGold;
        public ItemDefinition(string id,string title,ItemKind kind,int damage=0,int defense=0,int hp=0,string owner="",string visual="",int sell=1)
        {Id=id;Title=title;Kind=kind;Damage=damage;Defense=defense;MaximumHealth=hp;ClassId=owner;VisualId=visual;SellGold=sell;}
    }
    [CreateAssetMenu(menuName="Aethernia/Item Catalog")]
    public sealed class ItemCatalog:ScriptableObject
    {
        public ItemDefinition[] Entries=Defaults();
        private static readonly ItemDefinition[] standard=Defaults();
        private static ItemDefinition[] Defaults()=>new[]{
            new ItemDefinition("training-sword","Espada de entrenamiento",ItemKind.Weapon,1,visual:"training-sword"),
            new ItemDefinition("cloth","Túnica de tela",ItemKind.Armour,defense:1,visual:"cloth"),
            new ItemDefinition("ration","Ración",ItemKind.Consumable),
            new ItemDefinition("tempered-blade","Hoja templada",ItemKind.Weapon,2,owner:"warrior",visual:"training-sword",sell:4),
            new ItemDefinition("weighted-wraps","Vendas lastradas",ItemKind.Weapon,2,owner:"monk",sell:4),
            new ItemDefinition("runic-focus","Foco rúnico",ItemKind.Weapon,2,owner:"mage",sell:4),
            new ItemDefinition("reinforced-vest","Chaleco reforzado",ItemKind.Armour,defense:2,visual:"cloth",sell:3),
            new ItemDefinition("pilgrim-charm","Talismán del peregrino",ItemKind.Accessory,hp:2,sell:3),
            new ItemDefinition("forge-ore","Mineral de forja",ItemKind.Material,sell:2),
            new ItemDefinition("field-bow","Arco de campaña",ItemKind.Weapon,damage:2,sell:4){CompanionRole="archer"},
            new ItemDefinition("umbral-shard","Fragmento del Umbral",ItemKind.Material,sell:5),
            new ItemDefinition("warden-sigil","Sello del guardián",ItemKind.Accessory,defense:1,hp:3,sell:5),
            new ItemDefinition("apprentice-staff","Bastón de aprendiz",ItemKind.Weapon,1,owner:"mage",visual:"training-sword"),
            new ItemDefinition("novice-wraps","Vendas de entrenamiento",ItemKind.Weapon,1,owner:"monk"),
            new ItemDefinition("frontier-shield","Escudo de frontera",ItemKind.Shield,defense:1,owner:"warrior",sell:3),
            new ItemDefinition("iron-helm","Casco de hierro",ItemKind.Helmet,hp:1,owner:"warrior",sell:2),
            new ItemDefinition("travel-gloves","Guantes de viaje",ItemKind.Gloves,hp:1,sell:2),
            new ItemDefinition("traveller-boots","Botas de caminante",ItemKind.Boots,hp:1,sell:2),
            new ItemDefinition("bronze-ring","Anillo de bronce",ItemKind.Trinket,hp:1,sell:2),
            new ItemDefinition("camp-kit","Equipo de campamento",ItemKind.Quest,sell:0),
            new ItemDefinition("frontier-dispatch","Mensaje de frontera",ItemKind.Quest,sell:0)};
        public static ItemDefinition Find(string id,ItemCatalog catalog=null)=>Array.Find(catalog?.Entries??Array.Empty<ItemDefinition>(),e=>e.Id==id)??Array.Find(standard,e=>e.Id==id);
        public static IEnumerable<ItemDefinition> Enumerate(ItemCatalog catalog=null)=>(catalog?.Entries??Array.Empty<ItemDefinition>()).Concat(standard).GroupBy(e=>e.Id).Select(g=>g.First());
        public static bool Known(string id)=>Array.Exists(standard,e=>e.Id==id);
        public static string Visual(string id){var visual=Find(id)?.VisualId;return string.IsNullOrEmpty(visual)?id??"":visual;}
    }
}
