from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
p=root/'Tools/Refinement10/CampaignRoute.cs';s=p.read_text(encoding='utf-8')
extra=r'''
public static async Task<object> ChapterTwo(){f=Object.FindAnyObjectByType<DemoFlow>();checks=new();stages=new();try{
var s=f.Session.State;Check(s.Facts.Contains(KingdomEvolutionOps.Signals),"actual signals checkpoint retained");var dungeon=Object.FindAnyObjectByType<DungeonExpedition>();var arc=f.GetComponent<KingdomEvolutionChapter>();var war=f.Director.Rts;
Check(f.Director.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(-4,0,-5)),"native camp rest area");
for(int n=0;n<5&&s.Army.Any(a=>a.Health<f.Director.Rts.DemoRules.Find(a.Role).Health);n++){Check(dungeon.Rest(),"native camp group recovery");await Until(()=>!dungeon.Resting,16,"camp recovery completes");}
Record("chapter2-defense-ready");Check(arc.BeginDefense(),"native Chapter II defense");war.SelectAll();Check(war.Command(war.DefensePost,null,false),"real guard formation order");await Until(()=>!war.Preparing,25,"guard formation arrives");await Shot("chapter2-defense");
var statuses=new List<RtsUnitStatus>();float end=Time.realtimeSinceStartup+80;
while(war.Active&&Time.realtimeSinceStartup<end){war.CopyStatus(statuses);var enemy=statuses.Where(u=>u.Team==1&&u.Health>0&&u.Unit!=null).OrderBy(u=>Vector3.Distance(u.Unit.transform.position,war.DefensePost)).FirstOrDefault();if(enemy.Unit!=null){war.SelectAll();war.Command(enemy.Unit.transform.position,enemy.Unit.GetComponentInChildren<Collider>(),false);war.HeroAction(s.Health<12?"recover":"technique");}await Task.Delay(350);}
Check(!war.Active&&war.LastResolvedVictory==true&&s.Facts.Contains(KingdomEvolutionOps.DefenseWon),"real two-guard defense won");await Talk(KingdomEvolutionChapter.LinkId);Check(s.Facts.Contains(KingdomEvolutionOps.DefenseReported),"report defense through native NPC");Record("chapter2-defense-reward");
Check(arc.PrepareNext(),"paid second expedition supplies");while(dungeon.RestHealing>0){Check(dungeon.TryShortRest(),"paid recovery before echo expedition");await Until(()=>!dungeon.Resting,12,"recovery completes");}
await Travel(false);dungeon.TestSeed=42;Check(dungeon.Travel(true),"echo expedition enters ruins");await Talk(KingdomEvolutionChapter.ClueId);Check(s.Facts.Contains(KingdomEvolutionOps.Clue),"native sealed-crate clue");await Talk(KingdomEvolutionChapter.ClueId);await Fight();Check(s.Facts.Contains(KingdomEvolutionOps.Fight),"echo group victory recorded");
Check(dungeon.Travel(false),"leave echo ruins");await Travel(true);await Talk(KingdomEvolutionChapter.LinkId);Check(s.Facts.Contains(KingdomEvolutionOps.FinalReward),"native Chapter II final reward");Check(CampaignGuidance.Phase(s)==3,"guide advances into Chapter III");Record("chapter2-complete");await Shot("chapter2-complete");
await Travel(false);await Talk(WorldExpansionChapter.ScoutId);Check(s.Facts.Contains(WorldCampaignOperations.Intro),"actual Chapter III starts");f.GetComponent<RegionalMapView>().Open();Check(s.Facts.Contains(WorldCampaignOperations.Map),"map objective");f.GetComponent<RegionalMapView>().Close();await Talk(WorldExpansionChapter.ScoutId);Check(s.Facts.Contains(WorldCampaignOperations.Supplies),"paid Chapter III supplies");await Talk(WorldExpansionChapter.CampId);await Talk(WorldExpansionChapter.ScoutId);Check(s.Facts.Contains(WorldCampaignOperations.ScoutReward),"actual first Chapter III mission rewarded");Record("chapter3-first-mission");await Shot("chapter3-first-mission");
var gold=s.Gold;Check(f.Director.Save(f.SlotPath)&&f.Continue(),"continuous II to III native save/load");await Task.Delay(900);Check(f.Session.State.Gold==gold&&f.Session.State.Facts.Contains(WorldCampaignOperations.ScoutReward),"no duplicate reward on load");Write(null);return new{passed=checks.Count,stage,next=CampaignGuidance.Objective(f.Session.State)};
}catch(Exception ex){Write(ex);throw;}}
'''
s=s[:s.rfind('}')]+extra+s[s.rfind('}'):]
p.write_text(s,encoding='utf-8')
