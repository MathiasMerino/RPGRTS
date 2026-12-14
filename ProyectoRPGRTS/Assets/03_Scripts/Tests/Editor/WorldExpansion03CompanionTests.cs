using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
namespace Aethernia.Tests.Editor
{
    public sealed class WorldExpansion03CompanionTests
    {
        private PrototypeRules rules;private ProgressionRules progress;private RtsDemoRules roles;private ItemCatalog items;private PrototypeState s;private RecruitRecord c;
        [SetUp]public void Setup()
        {
            rules=ScriptableObject.CreateInstance<PrototypeRules>();progress=ScriptableObject.CreateInstance<ProgressionRules>();
            roles=ScriptableObject.CreateInstance<RtsDemoRules>();items=ScriptableObject.CreateInstance<ItemCatalog>();
            rules.Progression=progress;progress.Units=roles;progress.Items=items;
            s=new PrototypeState{Health=rules.Find("warrior").Health};ProgressionOperations.Activate(s,progress);s.Items.Clear();
            c=new RecruitRecord{Id=Guid.NewGuid().ToString("N"),Role="swordsman",Health=10,InParty=true};s.Companions.Add(c);
        }
        [TearDown]public void Cleanup(){Object.DestroyImmediate(rules);Object.DestroyImmediate(progress);Object.DestroyImmediate(roles);Object.DestroyImmediate(items);}
        [Test]public void CompanionTransfersReserveTheHeroItemAndChangeRealCombatStats()
        {
            WorldOperations.AddItem(s,"training-sword",1);s.Weapon="training-sword";
            Assert.IsFalse(CompanionEquipment.Equip(s,c,"training-sword",rules,true));
            WorldOperations.AddItem(s,"training-sword",1);
            Assert.IsTrue(CompanionEquipment.Equip(s,c,"training-sword",rules,true));
            Assert.That(s.Items.Single(i=>i.Id=="training-sword").Count,Is.EqualTo(1));
            Assert.That(TroopProgression.Profile(c,roles.Find(c.Role)).Damage,Is.EqualTo(3));
            Assert.IsFalse(CompanionEquipment.Equip(s,c,"training-sword",rules,true));
            WorldOperations.AddItem(s,"reinforced-vest",1);Assert.IsTrue(CompanionEquipment.Equip(s,c,"reinforced-vest",rules,true));
            Assert.That(CompanionEquipment.Protection(c),Is.EqualTo(2));
            var copy=JsonUtility.FromJson<PrototypeState>(JsonUtility.ToJson(s));
            Assert.That(copy.Companions[0].MainWeapon,Is.EqualTo("training-sword"));Assert.IsTrue(EquipmentOperations.Owns(copy,"training-sword"));
            Assert.IsTrue(CompanionEquipment.Unequip(s,c,true,true));Assert.That(s.Items.Single(i=>i.Id=="training-sword").Count,Is.EqualTo(2));
            Assert.IsTrue(CompanionEquipment.Unequip(s,c,false,true));Assert.IsFalse(CompanionEquipment.Unequip(s,c,false,true));
            Assert.That(TroopProgression.Profile(c,roles.Find(c.Role)).Damage,Is.EqualTo(2));
        }
        [Test]public void ArcherRoleAndFullBagAreValidatedWithoutDuplicatingObjects()
        {
            c.Role="archer";WorldOperations.AddItem(s,"field-bow",1);WorldOperations.AddItem(s,"tempered-blade",1);
            Assert.IsFalse(EquipmentOperations.Equip(s,"field-bow",rules));Assert.IsFalse(CompanionEquipment.Equip(s,c,"tempered-blade",rules,true));
            Assert.IsTrue(CompanionEquipment.Equip(s,c,"field-bow",rules,true));Assert.That(TroopProgression.Profile(c,roles.Find(c.Role)).Damage,Is.EqualTo(4));
            s.Items.Clear();WorldOperations.AddItem(s,"ration",WorldOperations.InventoryCapacity);
            Assert.IsFalse(CompanionEquipment.Unequip(s,c,true,true));Assert.That(s.Items.Sum(i=>i.Count),Is.EqualTo(WorldOperations.InventoryCapacity));
            Assert.That(c.MainWeapon,Is.EqualTo("field-bow"));Assert.IsTrue(CompanionEquipment.Valid(c,roles,false));
            c.MainWeapon="fake";Assert.IsFalse(CompanionEquipment.Valid(c,roles,false));
        }
        [Test]public void QuestObjectsCannotBeSoldAndTheSigilHasRealEquipmentEffects()
        {
            WorldOperations.AddItem(s,"frontier-dispatch",1);var gold=s.Gold;
            Assert.IsFalse(EquipmentOperations.Sell(s,"frontier-dispatch",rules));Assert.That(s.Gold,Is.EqualTo(gold));
            s.Buildings.Add(new BuildingRecord("workshop",Vector3.zero){Level=2});WorldOperations.AddItem(s,"umbral-shard",1);
            Assert.IsTrue(EquipmentOperations.ForgeSigil(s));Assert.IsFalse(EquipmentOperations.ForgeSigil(s));
            var health=ProgressionOperations.ResolveProfile(s,rules).Health;
            Assert.IsTrue(EquipmentOperations.Equip(s,"warden-sigil",rules));
            Assert.That(ProgressionOperations.ResolveProfile(s,rules).Health,Is.EqualTo(health+3));
            Assert.That(EquipmentOperations.ArmourBonus(s,items),Is.EqualTo(1));Assert.IsFalse(EquipmentOperations.Owns(s,"umbral-shard"));
        }
        [Test]public void CompanionExperienceUsesTheSameLedgerAndDoesNotReplayOnLoad()
        {
            var actor=new TacticalCombatant{Id=c.Id};
            foreach(var fact in new[]{"umbral-battle-1","umbral-battle-2"})
            {s.Facts.Add(fact);Assert.That(TroopProgression.AwardCompanions(s,fact,new[]{actor}),Is.EqualTo(1));}
            Assert.That(c.Level,Is.EqualTo(2));Assert.That(c.Experience,Is.EqualTo(8));
            s.Facts.Add(WorldCampaignState.Intro);Assert.IsTrue(ProgressionOperations.ReconcileExtendedCap(s,progress));
            foreach(var fact in new[]{"wge03:convoy-fight","wge03:boss-fight"})
            {s.Facts.Add(fact);Assert.That(TroopProgression.AwardCompanions(s,fact,new[]{actor}),Is.EqualTo(1));Assert.That(TroopProgression.AwardCompanions(s,fact,new[]{actor}),Is.Zero);}
            Assert.That(c.Level,Is.EqualTo(3));Assert.That(c.Experience,Is.EqualTo(16));Assert.IsTrue(TroopProgression.Valid(s,c,progress,false));
            var copy=JsonUtility.FromJson<PrototypeState>(JsonUtility.ToJson(s));TroopProgression.ReconcileLedger(copy);
            Assert.That(copy.Companions[0].Experience,Is.EqualTo(16));Assert.That(copy.Companions[0].Level,Is.EqualTo(3));
        }
        [Test]public void OldStateDefaultsAndFutureCampaignFieldsAreBounded()
        {
            var old=JsonUtility.FromJson<PrototypeState>("{\"Version\":1,\"Name\":\"Old\",\"ClassId\":\"warrior\"}");
            Assert.IsTrue(WorldCampaignState.Valid(old));old.Campaign03=new WorldCampaignProgress{Revision=1,Formation=1,Doctrine=2};
            Assert.IsTrue(WorldCampaignState.Valid(old));old.Campaign03.ThreatRuns=4;Assert.IsFalse(WorldCampaignState.Valid(old));
            c.Order=(CompanionOrder)99;Assert.IsFalse(CompanionEquipment.Valid(c,roles,false));
            Assert.That(ItemCatalog.Enumerate(items).Select(i=>i.Id).Distinct().Count(),Is.EqualTo(ItemCatalog.Enumerate(items).Count()));
        }
    }
    public sealed class WorldExpansion03CompanionPlayTests
    {
        [UnityTest,Timeout(360000)]public IEnumerator EquipmentOrdersTravelCombatAndReloadUseTheRealParty()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();
            yield return Route();yield return new ExitPlayMode();
        }
        private static IEnumerator Route()
        {
            yield return null;yield return null;var flow=Object.FindAnyObjectByType<DemoFlow>();var game=flow.Session;var d=flow.Director;
            Directory.CreateDirectory("Logs/WorldExpansion03");flow.SlotPath="Logs/WorldExpansion03/companions.json";d.SavePathOverride=flow.SlotPath;
            Assert.IsTrue(flow.StartNew("Prueba de compañía","warrior","human"));flow.CompleteIntro();
            foreach(var m in Chapter01Log.For(game.State))
            {foreach(var o in m.Objectives)Add(o.Key);Add(m.Completion);game.AwardForFact(m.Completion);}
            Add("demo-camp-secured");game.State.Demo.Chapter=DemoChapter.Settlement;game.State.Gold=180;game.State.Wood=120;game.State.Food=80;
            var party=Object.FindAnyObjectByType<PartyWorld>();
            Assert.IsTrue(game.SettlementTravel.BeginTravel(true));yield return Until(()=>game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,25,"base loaded");
            var building=flow.GetComponent<DemoSettlementPanel>();
            Assert.IsTrue(building.SelectBlueprint("townhall"));Assert.IsTrue(d.Construction.Place(PlayerSettlementTravel.Origin));d.Execute("explore");
            Assert.IsTrue(KingdomOperations.RecruitCompanion(game.State,game.Settlement,party.Roles));
            foreach(var f in new[]{KingdomOperations.Supplies,KingdomOperations.Visited,KingdomOperations.Encounter,KingdomOperations.Reward,KingdomEvolutionOps.Brief})Add(f);
            Assert.IsTrue(KingdomEvolutionOps.RecruitDefender(game.State,game.Settlement,party.Roles));
            Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(-4,0,-5)));Assert.IsTrue(party.Regroup(d.Hero.transform.position));
            Assert.That(party.Units.Count,Is.EqualTo(2));
            WorldOperations.AddItem(game.State,"field-bow",1);WorldOperations.AddItem(game.State,"reinforced-vest",1);
            var inventory=flow.GetComponent<ProgressionInventoryView>();var panel=Object.FindAnyObjectByType<ExpeditionPanel>();
            inventory.Select("field-bow");panel.Open();yield return UxExperienceRoute.Wait(.4f);
            Assert.IsTrue(panel.Controls["gear-0"].interactable);panel.Controls["gear-0"].onClick.Invoke();yield return null;
            var ilan=game.State.Companions[0];Assert.That(ilan.MainWeapon,Is.EqualTo("field-bow"));Assert.IsFalse(EquipmentOperations.Owns(game.State,"field-bow"));
            inventory.Select("reinforced-vest");yield return UxExperienceRoute.Wait(.3f);
            Assert.IsTrue(panel.Controls["gear-0"].interactable);panel.Controls["gear-0"].onClick.Invoke();yield return null;
            Assert.That(ilan.BodyArmour,Is.EqualTo("reinforced-vest"));
            yield return DemoCapture.Save("Logs/WorldExpansion03/companions-equipped.png",1366,768);panel.Close();
            var orders=Object.FindAnyObjectByType<CompanionOrdersView>();yield return null;
            orders.Toggle.onClick.Invoke();yield return null;orders.Controls[CompanionOrder.Hold].onClick.Invoke();
            var held=party.Units.ToDictionary(p=>p.Key,p=>p.Value.transform.position);
            Assert.IsTrue(d.Hero.TryMoveTo(PlayerSettlementTravel.Origin+new Vector3(-8,0,-8)));yield return UxExperienceRoute.Arrive(d.Hero);
            yield return UxExperienceRoute.Wait(.5f);
            foreach(var pair in held)Assert.That(Vector3.Distance(pair.Value,party.Units[pair.Key].transform.position),Is.LessThan(.35f),"hold position");
            Assert.IsTrue(party.OrderCompanions(CompanionOrder.Follow));
            yield return Until(()=>party.Units.Values.All(u=>Vector3.Distance(u.transform.position,d.Hero.transform.position)<4),12,"follow formation");
            Assert.IsTrue(party.OrderCompanions(CompanionOrder.Defend));Assert.IsTrue(party.OrderCompanions(CompanionOrder.Regroup));
            Assert.IsTrue(d.Save(flow.SlotPath));var ids=game.State.Companions.Select(c=>c.Id).ToArray();
            Assert.IsTrue(flow.Continue());yield return UxExperienceRoute.Wait(1);
            Assert.That(game.State.Companions.Select(c=>c.Id),Is.EqualTo(ids));Assert.That(game.State.Companions[0].MainWeapon,Is.EqualTo("field-bow"));
            Assert.That(game.State.Companions[0].BodyArmour,Is.EqualTo("reinforced-vest"));
            var dungeon=Object.FindAnyObjectByType<DungeonExpedition>();
            if(dungeon.CanShortRest)
            {
                var food=game.State.Food;var cost=dungeon.RestCost;Assert.IsTrue(dungeon.TryShortRest());
                yield return Until(()=>!dungeon.Resting,15,"short rest completed");
                Assert.That(game.State.Food,Is.EqualTo(food-cost));
            }
            Assert.IsTrue(game.SettlementTravel.BeginTravel(false));yield return Until(()=>!game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,20,"village returned");
            Assert.IsTrue(game.State.Companions.All(c=>c.Order==CompanionOrder.Follow));
            Assert.IsTrue(dungeon.Travel(true));Add(KingdomEvolutionOps.Clue);
            Assert.IsTrue(d.Hero.TryMoveTo(new Vector3(75,0,-2)));yield return UxExperienceRoute.Arrive(d.Hero);
            yield return Until(()=>party.Units.Values.All(u=>Vector3.Distance(u.transform.position,d.Hero.transform.position)<6),15,"party approached the encounter");
            dungeon.TestSeed=42;Assert.IsTrue(dungeon.BeginEvolutionEncounter());
            var group=d.Encounter.Group;var fighter=group.Members.Single(m=>m.Id==ids[0]);
            Assert.That(fighter.Armour,Is.EqualTo(2));Assert.That(fighter.Profile.Damage,Is.EqualTo(party.Roles.Find("archer").Damage+2));
            var target=group.Members.First(m=>m.Hostile);d.Encounter.SelectGroupTarget(target.Id);
            Assert.IsTrue(party.OrderCompanions(CompanionOrder.Attack));var companionActions=0;
            void Observe(CombatFeedback f){var g=d.Encounter.Group;if(g!=null&&!g.Current.Hero&&!g.Current.Hostile)companionActions++;}
            d.Encounter.GroupActionResolved+=Observe;
            var end=Time.realtimeSinceStartup+100;
            while(d.Encounter.GroupActive&&Time.realtimeSinceStartup<end)
            {
                var g=d.Encounter.Group;
                if(g.Current.Hero)
                {
                    var foe=g.Members.Where(m=>m.Hostile&&m.Health>0).OrderBy(m=>m.Health).FirstOrDefault();
                    if(foe!=null)d.Encounter.SelectGroupTarget(foe.Id);
                    yield return WorldExpansion03CombatDriver.HeroTurn(d);
                }
                yield return UxExperienceRoute.Wait(.15f);
            }
            d.Encounter.GroupActionResolved-=Observe;
            File.WriteAllText("Logs/WorldExpansion03/companion-combat-state.txt","mode="+game.Mode+" hero="+game.State.Health+" group="+d.Encounter.GroupActive+
                " round="+d.Encounter.Group?.Round+" current="+d.Encounter.Group?.Current.Id+" actions="+companionActions+
                "\n"+(d.Encounter.Group==null?"resolved":string.Join("\n",d.Encounter.Group.Members.Select(m=>m.Id+" hp="+m.Health+" "+d.Encounter.GroupUnit(m.Id)?.transform.position))));
            yield return DemoCapture.Save("Logs/WorldExpansion03/companion-combat.png",1920,1080);
            Assert.That(companionActions,Is.GreaterThan(0));Assert.IsTrue(game.State.Facts.Contains(KingdomEvolutionOps.Fight),"see companion-combat-state.txt");
            Assert.That(game.State.Companions[0].MainWeapon,Is.EqualTo("field-bow"));Assert.IsTrue(d.Save(flow.SlotPath));
            LogAssert.NoUnexpectedReceived();
            void Add(string fact){if(!game.State.Facts.Contains(fact))game.State.Facts.Add(fact);}
        }
        private static IEnumerator Until(Func<bool> predicate,float seconds,string label)
        {var until=Time.realtimeSinceStartup+seconds;while(!predicate()&&Time.realtimeSinceStartup<until)yield return null;Assert.IsTrue(predicate(),label);}
    }
}
