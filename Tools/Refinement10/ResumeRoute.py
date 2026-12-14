from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
p=root/'Tools/Refinement10/CampaignRoute.cs';s=p.read_text(encoding='utf-8')
s=s.replace('if(g.Current.Hero){','if(!g.Current.Hostile){')
s=s.replace('await Until(()=>!f.Director.Hero.IsMoving,12,"native tactical approach");','var mover=e.GroupUnit(g.Current.Id);await Until(()=>mover==null||!mover.IsMoving,12,"native tactical approach");')
# Resume the still-live native encounter; no reload, no altered facts.
tail=s[s.index('await Fight();Check(f.Session.State.Facts.Contains(KingdomOperations.Encounter)'):s.index('Write(null);return new{passed=checks.Count')]
resume='''public static async Task<object> Resume(){f=Object.FindAnyObjectByType<DemoFlow>();checks=new();stages=new();try{Check(f.Director.Encounter.GroupActive,"resume native active encounter with manual Ilan turn");var dungeon=Object.FindAnyObjectByType<DungeonExpedition>();'''+tail+'''Write(null);return new{passed=checks.Count,stage,next=CampaignGuidance.Objective(f.Session.State)};}catch(Exception ex){Write(ex);throw;}}\n'''
s=s[:s.rfind('}')]+resume+s[s.rfind('}'):]
p.write_text(s,encoding='utf-8')
print('Resume acts on manual companion turns through native actions; no automatic-flag mutation.')
