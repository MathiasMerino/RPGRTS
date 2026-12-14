from pathlib import Path
r=Path.cwd();assert str(r).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
base=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'
p=base/'Presentation/CharacterVisualCatalog.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('public Entry[] Entries = Array.Empty<Entry>();','''[Serializable] public sealed class RacialEntry { public string RaceId,ClassId; public GameObject Prefab; }
        public RacialEntry[] RacialVariants=Array.Empty<RacialEntry>();
        public GameObject RaceCandidate(string id,string race)
        {foreach(var entry in RacialVariants)if(entry.ClassId==id&&entry.RaceId==race&&CharacterVisualContract.CanUse(entry.Prefab,true,out _))return entry.Prefab;return null;}
        public GameObject Find(string id,string race)=>RaceCandidate(id,race)??Find(id);
        public Entry[] Entries = Array.Empty<Entry>();''');p.write_text(s,encoding='utf-8')
p=base/'Presentation/CharacterVisualFactory.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('out GameObject source,out string failure)','out GameObject source,out string failure,string raceId=null)')
a='GameObject previous=null;';s=s.replace(a,'''var racial=catalog.RaceCandidate(id,raceId);
            if(racial!=null&&TryCreate(racial,parent,true,out model,out failure)){source=racial;return true;}
            GameObject previous=null;''');p.write_text(s,encoding='utf-8')
p=base/'Presentation/CharacterVisualPresenter.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('public string DisplayedClass { get; private set; }','public string DisplayedClass { get; private set; }\n        public string DisplayedRace {get;private set;}')
s=s.replace('catalog.Find(session.State.ClassId)','catalog.Find(session.State.ClassId,session.State.RaceId)')
s=s.replace('out var source,out var failure))','out var source,out var failure,session.State.RaceId))')
s=s.replace('DisplayedClass = session.State.ClassId;','DisplayedClass = session.State.ClassId;DisplayedRace=session.State.RaceId;');p.write_text(s,encoding='utf-8')
p=base/'Civilizations/RaceVisualVariant.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('view.expected=Vector3.Scale(view.baseline,catalog.Race(race)?.VisualScale??Vector3.one);','view.expected=model.GetComponent<RacialVisualIdentity>()?.RaceId==race?view.baseline:Vector3.Scale(view.baseline,catalog.Race(race)?.VisualScale??Vector3.one);')
p.write_text(s,encoding='utf-8')
p=base/'Presentation/SupportVisualFactory.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('unit.transform,out model,out _,out _))','unit.transform,out model,out _,out _,raceId))')
p.write_text(s,encoding='utf-8')
print('Optional racial prefabs integrated with existing factory; old fallbacks/IDs retained, scale applied once')
