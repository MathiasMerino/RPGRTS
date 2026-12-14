using System;using System.Linq;using System.Collections.Generic;using UnityEngine;
namespace Aethernia
{
    // Observes the existing gameplay; only tutorial12:* facts are authored here.
    [DefaultExecutionOrder(650)] public sealed class GuidedIntroduction:MonoBehaviour
    {
        DemoFlow flow;PrototypeState observed;AdventurerGuideView view;DestinationTrail trail;CombatDiceView dice;
        readonly HashSet<string> replayDone=new();bool replay,chapterOneAtStart;string reviewId;float lastProgress,nextObserve;int buildings,recruits,workers,food,health,rations;bool blueprint,inventory,map,party,journal;
        TutorialLesson current;public TutorialLesson CurrentLesson=>current;public int Step=>current==null?TutorialLessons.All.Length:Array.IndexOf(TutorialLessons.All,current);
        public bool Visible=>view!=null&&view.Visible;public bool Replaying=>replay;public DemoFlow Flow=>flow;public int ProducerIndex{get;private set;}=-1;
        public int Mode=>Preference("mode",observed?.Facts.Contains("tutorial21:skipped")==true?2:0);
        public bool TrailEnabled=>Preference("trail",1)>0;public float Glow=>Preference("glow",50)/100f;public bool FastDice=>Preference("dice",0)>0;
        int Preference(string name,int fallback){var key=observed?.Facts.FirstOrDefault(x=>x.StartsWith(TutorialLessons.Prefix+name+":"));return key!=null&&int.TryParse(key.Substring(key.LastIndexOf(':')+1),out var n)?n:fallback;}
        public void SetPreference(string name,int value){if(observed==null)return;observed.Facts.RemoveAll(x=>x.StartsWith(TutorialLessons.Prefix+name+":"));TutorialLessons.Record(observed,name,value.ToString());Persist();}
        void Persist(){if(flow.IsPlaying&&!flow.Director.IsBusy&&!string.IsNullOrEmpty(flow.SlotPath))flow.Director.Save(flow.SlotPath);}
        public void Configure(DemoFlow source,DemoWidgets ui)
        {
            flow=source;if(flow.GetComponent<WorldV10>()!=null)(flow.GetComponent<UiEscapeRouter>()??flow.gameObject.AddComponent<UiEscapeRouter>()).Configure(flow);view=gameObject.AddComponent<AdventurerGuideView>();view.Configure(this,ui);trail=gameObject.AddComponent<DestinationTrail>();trail.Configure(this);dice=gameObject.AddComponent<CombatDiceView>();dice.Configure(this,ui);
            flow.Session.InteractionSucceeded+=Interacted;flow.Session.LearningAction+=ObserveAction;flow.Director.Encounter.ActionResolved+=Fought;flow.Director.Encounter.GroupActionResolved+=Fought;flow.Director.Encounter.TacticalMovementCompleted+=Moved;
            flow.Director.Rts.Diagnostic+=Commanded;flow.Director.Construction.BuildingSelected+=Managed;
        }
        void OnDestroy(){if(flow==null)return;flow.Session.InteractionSucceeded-=Interacted;flow.Session.LearningAction-=ObserveAction;flow.Director.Encounter.ActionResolved-=Fought;flow.Director.Encounter.GroupActionResolved-=Fought;flow.Director.Encounter.TacticalMovementCompleted-=Moved;flow.Director.Rts.Diagnostic-=Commanded;flow.Director.Construction.BuildingSelected-=Managed;}
        void ResetObservation(){observed=flow.Session.State;chapterOneAtStart=TutorialLessons.ChapterOne(flow)||observed.Facts.Contains(TutorialLessons.Prefix+"campaign:started");buildings=observed.Buildings.Count;recruits=observed.Army.Count;workers=observed.Kingdom?.Residents.Count(x=>x.Building>=0)??0;food=observed.Food;health=observed.Health;rations=observed.Items.Where(i=>i.Id=="ration").Sum(i=>i.Count);inventory=map=party=journal=blueprint=false;current=null;ProducerIndex=observed.Buildings.FindIndex(b=>b.Id is "farm" or "workshop");lastProgress=Time.unscaledTime;}
        public void Replay(){if(flow==null)return;ResetObservation();replay=true;replayDone.Clear();reviewId=null;view.CloseSettings();}
        public void Review(string id){Replay();reviewId=id;}
        public void Skip(){if(flow==null)return;if(observed!=flow.Session.State)ResetObservation();SetPreference("mode",2);replay=false;reviewId=null;current=null;view.Hide();}
        public void SkipCurrent(){if(current==null)return;if(replay)replayDone.Add(current.Id);else TutorialLessons.Record(observed,"omit",current.Id);lastProgress=Time.unscaledTime;reviewId=null;current=null;Persist();}
        public void FollowObjective(){SetPreference("trail",1);trail.FollowFor(0);}
        public void TogglePath(){SetPreference("trail",TrailEnabled?0:1);trail.FollowFor(0);}
        bool CanObserve=>observed!=null&&observed==flow.Session.State&&flow.IsPlaying&&(replay||Mode<2&&(TutorialLessons.ChapterOne(flow)||chapterOneAtStart||Tutorial122Context.NeedsSupplies(flow)));
        void Complete(string id){if(!CanObserve)return;bool changed=replay?replayDone.Add(id):TutorialLessons.Record(observed,"done",id);if(!changed)return;lastProgress=Time.unscaledTime;if(current?.Id==id)view.Success();}
        public void ObserveAction(string signal)
        {
            if(!CanObserve||signal=="grid-request")return;
            // Accepted native events are evaluated after the mutation. Never re-test a pre-action
            // resource/action/HP gate here: consuming the final ration or action changes that gate.
            if(signal=="unit-select")Complete("initiative");
            foreach(var l in TutorialLessons.All.Where(x=>x.Signal==signal))
                if(TutorialLessons.InContext(flow,l)||signal is "ration-used" or "build" or "end-turn")Complete(l.Id);
        }
        public void ObservePresentedDie(CombatResolution result){if(result.Accepted&&result.Actor==CombatSide.Player&&result.Roll>=1&&result.Roll<=20)Complete("dice");}
        void Moved(ExplorationUnit unit,Vector3 from,Vector3 to){if(unit==flow.Director.Hero&&Vector3.Distance(from,to)>.04f){Complete("initiative");Complete("unit-select");Complete("combat-move");}}
        void Interacted(string id){if(id==Chapter01Log.Resident)ObserveAction("talk");}
        void Managed(int index){var list=flow.Session.State.Buildings;if(index<0||index>=list.Count||list[index].Id is not ("farm" or "workshop"))return;ProducerIndex=index;Complete("building-select");if(flow.Session.State.Kingdom?.Residents.Any(r=>r.Building==index)==true)Complete("economy");}
        void Fought(CombatFeedback data){var r=data.Result;if(!r.Accepted||r.Actor!=CombatSide.Player||flow.Director.Encounter.GroupActive&&!flow.Director.Encounter.Group.Current.Hero)return;Complete("initiative");Complete("unit-select");if(r.Kind==CombatActionKind.Guard)Complete("guard");if(r.Healing>0)Complete("recover");if(r.Roll>0){Complete("attack");if(r.Damage>0)Complete("damage");}}
        void Commanded(RtsTraceSample sample){if(sample.Kind=="strike"&&sample.Selected&&sample.Target>=0)Complete("rts-attack");}
        bool Finished(TutorialLesson l)=>replay?replayDone.Contains(l.Id):TutorialLessons.Done(observed,l.Id)||TutorialLessons.Omitted(observed,l.Id);
        public LessonStatus StateOf(TutorialLesson l)
        {
            if(observed==null)return LessonStatus.Pending;
            if(replay?replayDone.Contains(l.Id):TutorialLessons.Done(observed,l.Id))return LessonStatus.Completed;
            if(!replay&&TutorialLessons.Omitted(observed,l.Id))return LessonStatus.Omitted;
            if(!l.Automatic&&reviewId!=l.Id)return LessonStatus.NotApplicable;
            if(l.Id=="ration"&&TutorialLessons.HealthLearned(observed)&&!replay)return LessonStatus.NotApplicable;
            if(!TutorialLessons.InContext(flow,l)||!replay&&l.PrerequisiteIds.Any(id=>!TutorialLessons.Done(observed,id)&&!TutorialLessons.Omitted(observed,id)))return LessonStatus.Pending;
            if(!l.Gate(flow))return LessonStatus.TemporarilyBlocked;
            return l==current?LessonStatus.Active:LessonStatus.Available;
        }
        int Priority(TutorialLesson l)
        {
            if(l.Id=="ration")return -100;
            if(flow.Session.Mode==PrototypeMode.TurnCombat){if(l.Id=="end-turn"&&!flow.Director.Encounter.GridActionAvailable)return -80;return l.Context==LessonContext.Combat?-50:50;}
            if(flow.Session.Mode==PrototypeMode.Construction)return l.Context==LessonContext.Building?-30:30;
            if(flow.GetComponent<KingdomPanel>()?.ContextualOpen==true)return l.Context==LessonContext.Building?-40:40;
            if(l.Id=="building-select")return -20;return 0;
        }
        void LateUpdate()
        {
            if(flow==null||!flow.IsPlaying){view?.Hide();return;}if(observed!=flow.Session.State){replay=false;reviewId=null;ResetObservation();}
            if(Time.unscaledTime>=nextObserve){nextObserve=Time.unscaledTime+.15f;ObserveState();}
            var s=flow.Session;bool enabled=replay||Mode<2&&(TutorialLessons.ChapterOne(flow)||chapterOneAtStart||Tutorial122Context.NeedsSupplies(flow));if(!enabled||s.Paused){view.Hide();return;}
            bool inv=flow.ExistingHud.CompactView.WindowOpen&&flow.ExistingHud.ActivePage==ExplorationPage.Inventory;
            var candidates=TutorialLessons.All.Where(l=>StateOf(l) is LessonStatus.Available or LessonStatus.Active).Where(l=>!inv||(l.Id is "inventory" or "equipment" or "ration"));
            var selected=candidates.OrderBy(Priority).FirstOrDefault();var contextual=Tutorial122Context.Lesson(flow);if(!inv&&selected?.Id!="ration"&&contextual!=null&&reviewId==null)selected=TutorialLessons.Omitted(observed,contextual.Id)?null:contextual;
            if(reviewId!=null)selected=TutorialLessons.All.FirstOrDefault(l=>l.Id==reviewId&&StateOf(l) is LessonStatus.Available or LessonStatus.Active);
            if(selected!=current){current=selected;view.ChangeLesson();}
            if(current==null||flow.GetComponent<WorldExploration>()?.DialogueOpen==true||flow.Front.Screen!=DemoScreen.None){view.Hide();return;}
            view.Draw(current,TutorialLessons.All.Count(l=>l.Automatic&&Finished(l)),TutorialLessons.All.Count(l=>l.Automatic),Mode==1,Time.unscaledTime-lastProgress>45);
        }
        void ObserveState()
        {
            var s=flow.Session.State;var hud=flow.ExistingHud.CompactView;bool inv=hud.WindowOpen&&flow.ExistingHud.ActivePage==ExplorationPage.Inventory;if(inv&&!inventory)ObserveAction("inventory");inventory=inv;
            bool log=hud.WindowOpen&&hud.WindowTitle.text.Contains("REGISTRO");if(log&&!journal)ObserveAction("journal");journal=log;
            bool mapOpen=flow.GetComponent<RegionalMapView>()?.IsOpen==true;if(mapOpen&&!map)ObserveAction("map");map=mapOpen;
            var group=UnityEngine.Object.FindAnyObjectByType<ExpeditionPanel>();bool open=group?.IsOpen==true;if(open&&!party)ObserveAction("party");party=open;if(TutorialLessons.Done(s,"party")&&s.Companions.Any(c=>c.SpecialId==KingdomOperations.CompanionId&&c.Health>0&&c.InParty))Complete("party-member");
            if(s.Buildings.Count>buildings){Complete("build");for(int i=buildings;i<s.Buildings.Count;i++)if(s.Buildings[i].Id is "farm" or "workshop")ProducerIndex=i;}buildings=s.Buildings.Count;
            if(s.Army.Count>recruits)Complete("recruit");recruits=s.Army.Count;
            bool placing=flow.Director.Construction.IsPlacing;if(placing&&!blueprint)Complete("blueprint");blueprint=placing;
            int assigned=s.Kingdom?.Residents.Count(x=>x.Building>=0)??0;
            if(assigned>workers&&flow.GetComponent<KingdomPanel>()?.ContextualOpen==true){Complete("workers");Complete("economy");}workers=assigned;
            if(flow.Session.Mode==PrototypeMode.Construction)ObserveAction("build-menu");
            int count=s.Items.Where(i=>i.Id=="ration").Sum(i=>i.Count);if(count<rations&&s.Health>health)Complete("ration");if(s.Food<food&&s.Health>health&&s.Facts.Contains("v11:rested"))Complete("rest");food=s.Food;health=s.Health;rations=count;
            if(s.Facts.Contains("ch01:formation"))Complete("rts-order");
            if(flow.Director.Rts.Active){if(flow.Director.Rts.SelectedAllies>=1)Complete("rts-one");if(flow.Director.Rts.SelectedAllies>=2)Complete("rts-select");}
            if(s.Facts.Contains("ch01:wave"))Complete("rts-defend");if(s.Facts.Contains("ch01:mill-report"))Complete("chapter-end");
        }
    }
}

