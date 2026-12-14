using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
namespace Aethernia
{
    // Connects actual RPG victory events to existing ownership, interactions and save system.
    public sealed class EnemyLootPresenter:MonoBehaviour
    {
        private DemoFlow flow;private EnemyLootRules rules;private PrototypeState state;
        private HashSet<string> before;private bool inCombat,pendingVictory;private Vector3 at;
        private readonly Dictionary<string,GameObject> views=new();private float nextCheck;
        public int VisibleBags=>views.Values.Count(x=>x!=null&&x.activeInHierarchy);
        public void Configure(DemoFlow value,EnemyLootRules config)
        {
            if(flow!=null)Unsubscribe();flow=value;rules=config;if(flow==null||rules==null)return;
            flow.Session.Changed+=Observe;flow.Session.AdditionalInteraction+=Interact;flow.Director.Encounter.Resolved+=Resolved;
            flow.Director.Encounter.GroupResolved+=Resolved;Observe();
        }
        private void Unsubscribe(){flow.Session.Changed-=Observe;flow.Session.AdditionalInteraction-=Interact;flow.Director.Encounter.Resolved-=Resolved;flow.Director.Encounter.GroupResolved-=Resolved;}
        private void OnDestroy(){if(flow!=null)Unsubscribe();foreach(var view in views.Values)if(view!=null)Destroy(view);}
        private void Observe()
        {
            if(flow==null)return;
            if(state!=flow.Session.State){state=flow.Session.State;before=null;pendingVictory=false;inCombat=false;foreach(var v in views.Values)if(v!=null)Destroy(v);views.Clear();}
            bool fighting=flow.Session.Mode==PrototypeMode.TurnCombat;
            if(fighting&&!inCombat){before=new HashSet<string>(state.Facts);var enemy=flow.Director.Encounter.GroupUnit("enemy-0");at=enemy!=null?enemy.transform.position:flow.Director.Encounter.EnemyPosition;}
            inCombat=fighting;
        }
        private void Resolved(bool won){if(won&&before!=null)pendingVictory=true;}
        private bool? Interact(string id,string title)
        {
            const string prefix="masterv5-loot:";if(!id.StartsWith(prefix,StringComparison.Ordinal))return null;
            var key=id.Substring(prefix.Length);if(!EnemyLootOperations.Claim(flow.Session.State,key)){flow.Session.Say("No puedes recogerlo: libera un espacio en la bolsa.");return false;}
            flow.Session.Say("Botín recogido. Revisa tu inventario.");flow.Director.Save(flow.SlotPath);RefreshViews();return true;
        }
        private void LateUpdate()
        {
            if(flow==null||rules==null)return;
            if(pendingVictory){pendingVictory=false;bool changed=false;foreach(var entry in rules.Entries??Array.Empty<EnemyLootEntry>())
                if(entry!=null&&!before.Contains(entry.VictoryFact)&&state.Facts.Contains(entry.VictoryFact))
                {var point=at;if(NavMesh.SamplePosition(point,out var hit,2,NavMesh.AllAreas))point=hit.position;changed|=EnemyLootOperations.Roll(state,entry,point);}
                if(changed)flow.Director.Save(flow.SlotPath);
            }
            if(Time.unscaledTime>=nextCheck){nextCheck=Time.unscaledTime+.2f;RefreshViews();}
        }
        private void RefreshViews()
        {
            foreach(var record in state.EnemyLoot??Enumerable.Empty<EnemyLootRecord>())
            {
                bool visible=flow.IsPlaying&&!record.Claimed&&!string.IsNullOrEmpty(record.ItemId)&&flow.Session.Mode==PrototypeMode.Exploration&&!flow.Session.Paused&&Vector3.Distance(flow.Director.Hero.transform.position,record.Position)<45;
                if(!views.TryGetValue(record.Key,out var view)&&visible)
                {
                    var prefab=Resources.Load<GameObject>("AetherniaProduction06/Equipment/LootBag");if(prefab==null)continue;
                    view=Instantiate(prefab,record.Position+Vector3.up*.015f,Quaternion.identity);view.name="Botín · "+record.Key;views[record.Key]=view;
                    var point=view.AddComponent<InteractionPoint>();point.Configure("masterv5-loot:"+record.Key,"Botín: "+WorldOperations.ItemTitle(record.ItemId));point.ConfigureContextAction("Recoger");
                    var trigger=view.AddComponent<SphereCollider>();trigger.isTrigger=true;trigger.center=Vector3.up*.18f;trigger.radius=.22f;
                    if(flow.Front.Refinement11)view.AddComponent<LootBeacon>().Configure(flow,record.ItemId);
                }
                if(view!=null)view.SetActive(visible);
            }
        }
    }
}
