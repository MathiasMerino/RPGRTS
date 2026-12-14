using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace Aethernia.Tests.Editor
{
    public sealed class KingdomFoundationTests
    {
        private SettlementRules rules;
        private PrototypeState state;
        [SetUp] public void Setup()
        {
            rules=ScriptableObject.CreateInstance<SettlementRules>();
            rules.CenterPopulation=rules.HousingPopulation=4;
            rules.Blueprints=rules.Blueprints.Append(new SettlementBlueprint("house","Vivienda",9,6)).ToArray();
            state=new PrototypeState{Gold=300,Wood=150,Food=100,Demo=new DemoProgress{Chapter=DemoChapter.Settlement}};
            state.Facts.AddRange(new[]{PlayerSettlementTravel.Campaign,"demo-camp-secured","ch01:done-provisions","ch01:captain"});
            KingdomOperations.Migrate(state,rules);
        }
        [TearDown] public void Teardown(){Object.DestroyImmediate(rules);}
        private void Build(string id,Vector3 position=default)=>Assert.IsTrue(SettlementOperations.Build(state,rules,id,position),id);

        [Test] public void PromotionAndSixBuildingUpgradesChargeOnceAndDoNotAlterHero()
        {
            var heroLevel=state.HeroLevel;var heroXp=state.Experience;
            Build("townhall");Build("house");Build("farm");Build("workshop");Build("warehouse");Build("barracks");
            Assert.That(state.Kingdom.Level,Is.EqualTo(1));
            Assert.IsFalse(SettlementOperations.Upgrade(state,rules,state.Buildings[0]),"kingdom level gates improvements");
            Assert.IsFalse(KingdomOperations.Promote(state,rules),"real production is required");
            state.Demo.Produced=2;
            var gold=state.Gold;
            Assert.IsTrue(KingdomOperations.Promote(state,rules));
            Assert.That(state.Gold,Is.EqualTo(gold-rules.Foundation.PromotionGold));
            Assert.IsFalse(KingdomOperations.Promote(state,rules));
            foreach(var b in state.Buildings)
            {
                gold=state.Gold;
                Assert.IsTrue(SettlementOperations.Upgrade(state,rules,b),b.Id);
                Assert.That(state.Gold,Is.EqualTo(gold-rules.UpgradeGold));
                Assert.IsFalse(SettlementOperations.Upgrade(state,rules,b));
            }
            Assert.That(SettlementOperations.PopulationCapacity(state,rules),Is.EqualTo(12));
            Assert.That(SettlementOperations.Capacity(state,rules),Is.EqualTo(400));
            Assert.That(state.HeroLevel,Is.EqualTo(heroLevel));Assert.That(state.Experience,Is.EqualTo(heroXp));
            Assert.IsTrue(KingdomOperations.Valid(state));
        }
        [Test] public void WorkersHaveSingleAssignmentsAndNoPassiveProduction()
        {
            Build("townhall");Build("farm");Build("workshop");
            var farm=state.Buildings[1];var workshop=state.Buildings[2];
            Assert.IsTrue(SettlementOperations.SetProduction(state,rules,farm,true));
            Assert.IsTrue(SettlementOperations.SetProduction(state,rules,workshop,true));
            Assert.That(state.Kingdom.Residents.Count,Is.EqualTo(2));
            Assert.IsFalse(KingdomOperations.Assign(state,rules,1),"no unassigned resident remains");
            var food=state.Food;var wood=state.Wood;
            state.InPlayerSettlement=true; // Inside, only physical workers may deliver. Away simulation has its own tests.
            WorldOperations.Advance(state,100,rules);
            Assert.That(state.Food,Is.EqualTo(food));Assert.That(state.Wood,Is.EqualTo(wood));
            Assert.IsTrue(KingdomOperations.Unassign(state,1));
            Assert.IsTrue(KingdomOperations.Assign(state,rules,2));
            Assert.That(KingdomOperations.Assigned(state,2),Is.EqualTo(2));
            SettlementOperations.SetProduction(state,rules,workshop,false);
            Assert.IsTrue(state.Kingdom.Residents.All(r=>r.Building<0&&r.Cargo==0));
            var ids=state.Kingdom.Residents.Select(r=>r.Id).ToArray();
            KingdomOperations.Migrate(state,rules);KingdomOperations.Migrate(state,rules);
            Assert.That(state.Kingdom.Residents.Select(r=>r.Id),Is.EqualTo(ids));
        }
        [Test] public void TrainingReservesResourcesCapacityAndSurvivesRoundTrip()
        {
            Build("townhall");Build("barracks");
            var gold=state.Gold;var food=state.Food;
            Assert.IsTrue(SettlementOperations.Recruit(state,rules,"swordsman"));
            Assert.IsTrue(SettlementOperations.Recruit(state,rules,"archer"));
            Assert.IsEmpty(state.Army);
            Assert.IsFalse(SettlementOperations.Recruit(state,rules,"brawler"),"2 residents and 2 reservations fill centre capacity");
            Assert.That(state.Gold,Is.EqualTo(gold-rules.GoldCost("swordsman")-rules.GoldCost("archer")));
            Assert.That(state.Food,Is.EqualTo(food-rules.FoodCost("swordsman")-rules.FoodCost("archer")));
            KingdomOperations.AdvanceTraining(state,rules,3);
            var clone=JsonUtility.FromJson<PrototypeState>(JsonUtility.ToJson(state));
            KingdomOperations.AdvanceTraining(state,rules,17);
            KingdomOperations.AdvanceTraining(clone,rules,17);
            Assert.That(JsonUtility.ToJson(state),Is.EqualTo(JsonUtility.ToJson(clone)));
            Assert.That(state.Army.Count,Is.EqualTo(2));
            KingdomOperations.AdvanceTraining(state,rules,60);
            Assert.That(state.Army.Count,Is.EqualTo(2));
            Assert.IsTrue(KingdomOperations.Valid(state));
            state.Kingdom.Training.Add(new TrainingOrder{Id=state.Army[0].Id,Role="archer",Remaining=1});
            Assert.IsFalse(KingdomOperations.Valid(state),"a queue cannot reissue a completed identity");
        }
        [Test] public void OldFoundationLevelAndMissingCollectionsMigrateWithoutLosingHeroOrRoster()
        {
            Build("townhall");Build("house");Build("farm");Build("workshop");
            state.Demo.Produced=2;Assert.IsTrue(KingdomOperations.Promote(state,rules));
            var proto=ScriptableObject.CreateInstance<PrototypeRules>();
            var path="Logs/KingdomFoundation01/schema-"+Guid.NewGuid().ToString("N")+".json";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            try
            {
                Assert.IsTrue(PrototypeSaveStore.Save(path,state,proto),PrototypeSaveStore.LastWriteFailure);
                var old=File.ReadAllText(path).Replace("\"KingdomLevel\": 2","\"Level\": 2");
                Assert.That(old,Does.Not.Contain("\"KingdomLevel\""));
                File.WriteAllText(path,old);
                Assert.IsTrue(PrototypeSaveStore.Load(path,proto,out var restored),"earlier local foundation schema");
                Assert.That(restored.Kingdom.Level,Is.EqualTo(2));
                Assert.That(restored.Buildings.All(b=>b.Level==1),Is.True);
                var names=new[]{"Uno","Dos","Tres"};
                restored.Kingdom=new KingdomProgress{Residents=null,Training=null};
                for(var i=0;i<3;i++)restored.Companions.Add(new RecruitRecord{Id=Guid.NewGuid().ToString("N"),
                    Role=new[]{"swordsman","archer","brawler"}[i],DisplayName=names[i],Health=10,InParty=true});
                var identities=restored.Companions.Select(c=>c.Id).ToArray();
                var gold=restored.Gold;var experience=restored.Experience;
                KingdomOperations.Migrate(restored,rules);
                Assert.That(restored.Companions.Select(c=>c.Id),Is.EqualTo(identities));
                Assert.That(restored.Companions.Select(c=>c.DisplayName),Is.EqualTo(names));
                Assert.That(restored.Companions.Count(c=>c.InParty),Is.EqualTo(rules.Foundation.ActiveCompanions));
                Assert.That(restored.Gold,Is.EqualTo(gold));Assert.That(restored.Experience,Is.EqualTo(experience));
                Assert.IsNotNull(restored.Kingdom.Training);Assert.IsNotNull(restored.Kingdom.Residents);
            }
            finally{Object.DestroyImmediate(proto);}
        }
        [Test] public void WorkerYieldKeepsCulturalBonusAndUpgradeWithoutDuplicatingIt()
        {
            var catalog=ScriptableObject.CreateInstance<CivilizationCatalog>();
            try
            {
                rules.Civilizations=catalog;
                var workshop=new BuildingRecord("workshop",Vector3.zero){CultureId="stonehall"};
                Assert.That(KingdomOperations.DeliveryAmount(workshop,rules),Is.EqualTo(2));
                workshop.Level=2;
                Assert.That(KingdomOperations.DeliveryAmount(workshop,rules),Is.EqualTo(4));
                var clone=JsonUtility.FromJson<BuildingRecord>(JsonUtility.ToJson(workshop));
                Assert.That(KingdomOperations.DeliveryAmount(clone,rules),Is.EqualTo(4));
            }finally{Object.DestroyImmediate(catalog);}
        }
        [Test] public void InvalidSavedTasksAreRejectedAndOldSavesMigrateWithoutRewards()
        {
            Build("townhall");
            state.Kingdom.Residents[0].WorkRemaining=float.NaN;
            Assert.IsFalse(KingdomOperations.Valid(state));
            state.Kingdom.Residents[0].WorkRemaining=0;state.Kingdom.Residents[0].Building=30;
            Assert.IsFalse(KingdomOperations.Valid(state));
            state.Kingdom=new KingdomProgress();
            var gold=state.Gold;
            KingdomOperations.Migrate(state,rules);
            Assert.That(state.Kingdom.Level,Is.EqualTo(1));Assert.That(state.Gold,Is.EqualTo(gold));
            Assert.That(state.Kingdom.Residents.Count,Is.EqualTo(2));
        }

    }

    // Keep scene entry separate from the transient ScriptableObject fixtures above.
    public sealed class KingdomGameplayTests
    {
        [UnityTest,Timeout(240000)]
        public IEnumerator TerritoryWorkersTrainingCompanionAndRuinEncounterPersist()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            yield return new EnterPlayMode();
            // Construct the lambda capture only AFTER the domain reload.
            yield return Route();
            yield return new ExitPlayMode();
        }
        [UnityTest,Timeout(240000)]
        public IEnumerator ExistingRuinsProgressCanHostTheNewExpedition()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            yield return new EnterPlayMode();
            yield return Route(true);
            yield return new ExitPlayMode();
        }
        private static IEnumerator Route(bool legacy=false)
        {
            yield return null;yield return null;
            Assert.IsTrue(Application.isPlaying,"Unity entered Play Mode.");
            var flow=Object.FindAnyObjectByType<DemoFlow>();
            Assert.IsNotNull(flow,"Loaded Chapter I contains an active DemoFlow.");
            Assert.IsNotNull(flow.Director,"Chapter I director reference.");
            var game=flow.Session;var d=flow.Director;
            Assert.IsNotNull(game);Assert.IsNotNull(flow.Front);
            var folder="Logs/KingdomFoundation01/"+(legacy?"Legacy-":"Play-")+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
            Directory.CreateDirectory(folder);flow.SlotPath=folder+"/kingdom.json";d.SavePathOverride=flow.SlotPath;
            flow.Front.Controls["new"].onClick.Invoke();flow.Front.Controls["class-warrior"].onClick.Invoke();
            flow.Front.Controls["begin"].onClick.Invoke();flow.Front.Controls["skip"].onClick.Invoke();
            // Post-introduction fixture; actual introduction is covered by Chapter01Tests.
            foreach(var m in Chapter01Log.For(game.State))
            {
                foreach(var o in m.Objectives)if(!game.State.Facts.Contains(o.Key))game.State.Facts.Add(o.Key);
                if(!game.State.Facts.Contains(m.Completion))game.State.Facts.Add(m.Completion);
                game.AwardForFact(m.Completion);
            }
            if(!game.State.Facts.Contains("demo-camp-secured"))game.State.Facts.Add("demo-camp-secured");
            game.State.Demo.Chapter=DemoChapter.Settlement;game.State.Gold=400;game.State.Wood=180;game.State.Food=80;
            game.State.Health=game.HeroProfile.Health;
            var originalXp=game.State.Experience;
            Assert.IsNotNull(game.SettlementTravel,"Chapter I settlement gateway initialized.");
            Assert.IsTrue(game.SettlementTravel.BeginTravel(true));
            yield return Until(()=>game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,25,"territory arrival");
            Assert.That(game.State.Kingdom.Level,Is.EqualTo(1));
            Assert.That(game.State.Experience,Is.EqualTo(originalXp));
            var panel=flow.GetComponent<DemoSettlementPanel>();
            var positions=new[]{Vector3.zero,new Vector3(5,0,0),new Vector3(0,0,6),new Vector3(5,0,6),new Vector3(-5,0,0),new Vector3(-5,0,6)};
            var buildings=new[]{"townhall","house","farm","workshop","barracks","warehouse"};
            for(var i=0;i<buildings.Length;i++)
            {
                Assert.IsTrue(panel.SelectBlueprint(buildings[i]));
                Assert.IsTrue(d.Construction.Place(positions[i]+PlayerSettlementTravel.Origin),buildings[i]+" "+game.LastMessage);
            }
            Assert.That(game.State.Kingdom.Residents.Count,Is.EqualTo(4));
            Assert.IsTrue(panel.SelectBuilding(2)&&panel.ToggleProduction());
            var villagers=Object.FindAnyObjectByType<KingdomResidents>();
            yield return Until(()=>villagers!=null||(villagers=Object.FindAnyObjectByType<KingdomResidents>())!=null,4,"resident actors");
            yield return Until(()=>game.State.Demo.Produced>0,40,"walk, work, carry and deliver");
            Assert.That(game.State.Food,Is.GreaterThan(80));
            Assert.That(villagers.VisibleCount,Is.EqualTo(4));
            Assert.That(game.State.Kingdom.Residents.Any(r=>r.Position.sqrMagnitude>4),Is.True);
            // Pause releases the worker; no resources arrive from a decorative production counter.
            var farm=game.State.Buildings[2];
            Assert.IsTrue(SettlementOperations.SetProduction(game.State,game.Settlement,farm,false));
            var food=game.State.Food;
            yield return UxExperienceRoute.Wait(2);
            Assert.That(game.State.Food,Is.EqualTo(food));
            Assert.IsTrue(SettlementOperations.SetProduction(game.State,game.Settlement,farm,true));
            Assert.IsTrue(panel.SelectBuilding(3)&&panel.ToggleProduction());
            var wood=game.State.Wood;
            yield return Until(()=>game.State.Wood>wood,40,"workshop delivery");
            Assert.IsTrue(KingdomOperations.Promote(game.State,game.Settlement));
            foreach(var b in game.State.Buildings)Assert.IsTrue(SettlementOperations.Upgrade(game.State,game.Settlement,b));
            Assert.That(game.State.Kingdom.Level,Is.EqualTo(2));
            Assert.IsTrue(panel.Recruit("swordsman")&&panel.Recruit("archer"));
            Assert.IsEmpty(game.State.Army);
            Assert.That(game.State.Kingdom.Training.Count,Is.EqualTo(2));
            Assert.IsTrue(d.Execute("explore"));
            Assert.IsTrue(d.Save(flow.SlotPath));
            Assert.IsTrue(flow.Continue());
            Assert.That(game.State.Kingdom.Training.Count,Is.EqualTo(2));
            yield return Until(()=>game.State.Army.Count==2,22,"training completion");
            var ids=game.State.Army.Select(a=>a.Id).ToArray();
            yield return Until(()=>flow.GetComponent<Chapter01CampActors>().GarrisonCount==2,4,"soldiers physically present");
            Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(-4,0,-5)));
            flow.CameraRig.FocusOn(d.Hero.transform.position);flow.CameraRig.SetZoom(9);
            yield return UxExperienceRoute.Wait(1.3f);
            yield return DemoCapture.Save(folder+"/Comunidad-1920x1080.png",1920,1080);
            var manage=flow.GetComponent<KingdomPanel>();
            // Selection uses the actual building collider and existing construction pointer route.
            d.Execute("construct");
            var selectedPoint=Camera.main.WorldToScreenPoint(PlayerSettlementTravel.Origin+Vector3.up*.7f);
            Assert.IsTrue(d.Construction.TrySelectBuilt(Camera.main,selectedPoint));
            Assert.IsTrue(manage.IsOpen,"clicking the built centre opens its real administration");

            yield return DemoCapture.Save(folder+"/Kingdom-1920x1080.png",1920,1080);
            manage.Close();
            Assert.IsTrue(game.SettlementTravel.BeginTravel(false));
            yield return Until(()=>!game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,20,"village return");
            var foundation=flow.GetComponent<KingdomFoundation>();
            Assert.IsTrue(d.Hero.Warp(game.Chapter01.CampPosition+Vector3.back*1.6f));
            var dialogue=flow.GetComponent<WorldExploration>();
            Assert.IsTrue(game.CompleteInteraction(Chapter01Log.Camp,"Tarek"));
            Assert.That(dialogue.DialogueText,Does.Contain("Ilan"));
            dialogue.ConfirmButton.onClick.Invoke();
            var companion=game.State.Companions.Single(c=>c.SpecialId==KingdomOperations.CompanionId);
            var party=Object.FindAnyObjectByType<PartyWorld>();
            yield return Until(()=>party.Units.ContainsKey(companion.Id),4,"named companion in world");
            Assert.IsFalse(d.Execute("construct"),"narrative village cannot be built on");
            Assert.IsTrue(game.CompleteInteraction(Chapter01Log.Camp,"Tarek"));
            dialogue.ConfirmButton.onClick.Invoke();
            Assert.IsTrue(game.State.Facts.Contains(KingdomOperations.Supplies));
            var dungeon=Object.FindAnyObjectByType<DungeonExpedition>();
            if(legacy)
            {
                foreach(var oldFact in new[]{"umbral-battle-1","umbral-battle-2"})
                {game.State.Facts.Add(oldFact);game.AwardForFact(oldFact);}
            }
            dungeon.TestSeed=42;
            Assert.IsTrue(dungeon.Travel(true));
            Assert.IsTrue(game.State.Facts.Contains(KingdomOperations.Visited));
            if(legacy)Assert.IsTrue(KingdomOperations.NeedsReplay(game.State),"old ruin victories remain valid and a quest patrol can still be faced");
            yield return null;
            var unit=party.Units[companion.Id];
            var hero=d.Hero;
            Assert.IsTrue(hero.TryMoveTo(new Vector3(75,0,-2)));
            yield return UxExperienceRoute.Arrive(hero);
            yield return Until(()=>Vector3.Distance(unit.transform.position,hero.transform.position)<4,10,"follower reached moving hero");
            yield return DemoCapture.Save(folder+"/Ilan-en-Ruinas.png",1920,1080);
            var point=Object.FindObjectsByType<InteractionPoint>().First(p=>p.FactId=="umbral-battle-1");
            Assert.IsTrue(game.CompleteInteraction(point.FactId,point.DisplayName));
            Assert.That(d.Encounter.Group.Members.Any(m=>m.Id==companion.Id),Is.True,"companion participates in real turn battle");
            var end=Time.realtimeSinceStartup+80;
            while(d.Encounter.GroupActive&&Time.realtimeSinceStartup<end)
            {
                var g=d.Encounter.Group;
                if(!g.Current.Hostile)
                {
                    var target=g.Members.Where(m=>m.Hostile&&m.Health>0).OrderBy(m=>m.Health).FirstOrDefault();
                    if(target!=null)
                    {
                        d.Encounter.SelectGroupTarget(target.Id);
                        if(!d.Encounter.GroupAttack())
                        {
                            d.Encounter.GroupApproach();
                            yield return UxExperienceRoute.Wait(.7f);
                            d.Encounter.GroupAttack();
                        }
                    }
                    d.Encounter.GroupEnd();
                }
                yield return UxExperienceRoute.Wait(.12f);
            }
            Assert.IsTrue(game.State.Facts.Contains(KingdomOperations.Encounter),"victory with named companion recorded");
            Assert.IsTrue(dungeon.Travel(false));
            Assert.IsTrue(game.SettlementTravel.BeginTravel(true));
            yield return Until(()=>game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,20,"base return after encounter");
            yield return Until(()=>game.State.Facts.Contains(KingdomOperations.Reward),4,"quest pays on base return");
            companion=game.State.Companions.Single(c=>c.SpecialId==KingdomOperations.CompanionId);
            if(companion.Health<=0)
            {
                Assert.IsTrue(dungeon.Rest());
                yield return Until(()=>companion.Health>0,15,"knocked-out companion recovers with existing camp rest");
            }
            Assert.IsTrue(party.SetParty(companion.Id,false));
            Assert.IsTrue(party.SetParty(companion.Id,true));
            foreach(var b in game.State.Buildings.Where(b=>b.Id=="farm"||b.Id=="workshop"))
                SettlementOperations.SetProduction(game.State,game.Settlement,b,false);
            game.Paused=true;
            Assert.IsTrue(d.Save(flow.SlotPath));
            var gold=game.State.Gold;var xp=game.State.Experience;
            var residents=game.State.Kingdom.Residents.Select(r=>r.Id).ToArray();
            Assert.IsTrue(flow.Continue());game.Paused=true;
            Assert.That(game.State.Gold,Is.EqualTo(gold));Assert.That(game.State.Experience,Is.EqualTo(xp));
            Assert.That(game.State.Army.Select(a=>a.Id),Is.EqualTo(ids));
            Assert.That(game.State.Kingdom.Residents.Select(r=>r.Id),Is.EqualTo(residents));
            Assert.That(game.State.Companions.Single(c=>c.SpecialId==KingdomOperations.CompanionId).Id,Is.EqualTo(companion.Id));
            Assert.IsFalse(KingdomOperations.RewardExpedition(game.State,game.Settlement));
            game.Paused=false;manage.Open();
            Assert.IsTrue(manage.IsOpen);
            yield return DemoCapture.Save(folder+"/Kingdom-return-1366x768.png",1366,768);
            game.Paused=false;
            LogAssert.NoUnexpectedReceived();
        }
        private static IEnumerator Until(Func<bool> done,float seconds,string message)
        {
            var deadline=Time.realtimeSinceStartup+seconds;
            while(!done()&&Time.realtimeSinceStartup<deadline)yield return null;
            Assert.IsTrue(done(),message);
        }
    }
}
