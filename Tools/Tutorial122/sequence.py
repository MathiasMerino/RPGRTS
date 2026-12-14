from pathlib import Path
b=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime')
p=b/'Chapter01/Chapter01Log.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('public const string Title =', 'public const string Sequence122="tutorial12:v122";\n        public const string Title =')
needle='        public static Mission[] For(PrototypeState state) => state.Facts.Contains(PlayerSettlementTravel.Campaign) ? LandCampaign : Missions;'
replace='''        private static readonly Mission Foundation122=new("camp","Levantar el campamento","Aprende a construir y organizar producción antes de preparar el ejército.",8,
            new("camp-brief",ChapterObjectiveKind.Speak,Camp,"Pide autorización de construcción a Tarek."),
            new("resources",ChapterObjectiveKind.Investigate,Camp,"Abre Construir y consulta las reservas."),
            new("centre",ChapterObjectiveKind.Build,Camp,"Construye el Centro del campamento."),
            new("producer",ChapterObjectiveKind.Build,Camp,"Construye una Granja desde Producción."),
            new("farm",ChapterObjectiveKind.Build,Camp,"Comprueba que tienes una Granja."),
            new("cycle",ChapterObjectiveKind.Investigate,Camp,"Selecciona la Granja y asigna un trabajador; producirá automáticamente."),
            new("workshop",ChapterObjectiveKind.Build,Camp,"Construye un Taller desde Producción."),
            new("workshop-worker",ChapterObjectiveKind.Investigate,Camp,"Selecciona el Taller y asigna un trabajador para obtener madera."),
            new("housing",ChapterObjectiveKind.Build,Camp,"Necesitas tres habitantes: construye una Vivienda si faltan."),
            new("goldmine",ChapterObjectiveKind.Build,Camp,"Construye una Mina de Oro junto al yacimiento señalado."),
            new("mine-worker",ChapterObjectiveKind.Investigate,Camp,"Selecciona la Mina y asigna un trabajador; la reserva de oro es finita."),
            new("barracks",ChapterObjectiveKind.Build,Camp,"Construye el Cuartel desde Militar."));
        private static readonly Mission Defense122=new("defense","Defender el paso","Con la base organizada, Tarek solicita preparar la defensa.",10,
            new("captain",ChapterObjectiveKind.Speak,Camp,"Habla con Tarek para preparar el ejército."),
            new("recruits",ChapterObjectiveKind.Recruit,Camp,"Selecciona el Cuartel y recluta al menos dos soldados."),
            new("formation",ChapterObjectiveKind.Defend,Commander,"Habla con Darien, selecciona los soldados y ordénales ir al hito."),
            new("wave",ChapterObjectiveKind.Defend,Commander,"Defiende el paso con tus unidades y el héroe."));
        private static readonly Mission[] Campaign122=Missions.Take(2).Append(LandMission).Append(Foundation122).Append(Defense122).Append(Missions[4]).ToArray();
        public static Mission[] For(PrototypeState state)=>state.Facts.Contains(Sequence122)?Campaign122:state.Facts.Contains(PlayerSettlementTravel.Campaign)?LandCampaign:Missions;
        public static bool Organized(PrototypeState state,string id)=>state.Buildings.Select((b,i)=>(b,i)).Any(x=>x.b.Id==id&&KingdomOperations.Assigned(state,x.i)>0);
'''
assert needle in s;s=s.replace(needle,replace);p.write_text(s,encoding='utf-8')
p=b/'Demo/DemoFlow.cs';s=p.read_text(encoding='utf-8-sig').replace('ProductionAutomation.Enable(state);TutorialLessons.Record', 'ProductionAutomation.Enable(state);state.Facts.Add(Chapter01Log.Sequence122);TutorialLessons.Record');p.write_text(s,encoding='utf-8')
p=b/'Chapter01/PlayerSettlementTravel.cs';s=p.read_text(encoding='utf-8-sig').replace('KingdomOperations.Migrate(state,Session.Settlement);','KingdomOperations.Migrate(state,Session.Settlement);\n            if(!state.Facts.Contains("ch01:done-camp")&&!state.Facts.Contains(Chapter01Log.Sequence122))state.Facts.Add(Chapter01Log.Sequence122);');p.write_text(s,encoding='utf-8')
p=b/'Chapter01/Chapter01Flow.cs';s=p.read_text(encoding='utf-8-sig').replace('(id != "barracks" || MayRecruit)','(id != "barracks" || MayRecruit || State.Facts.Contains(Chapter01Log.Sequence122))')
s=s.replace('var campTask = next.Kind', 'var campTask = Tutorial122Context.BuildingId(next.Key)!=null || next.Kind')
s=s.replace('case "ch01:cycle" when ProductionAutomation.Enabled(State)?ProductionAutomation.Organized(State):State.Demo.Produced > 0:', 'case "ch01:farm" when SettlementOperations.Has(State,"farm"):\n                    case "ch01:workshop" when SettlementOperations.Has(State,"workshop"):\n                    case "ch01:workshop-worker" when Chapter01Log.Organized(State,"workshop"):\n                    case "ch01:housing" when State.Kingdom.Residents.Count>=3:\n                    case "ch01:goldmine" when State.Buildings.Any(b=>b.Id=="goldmine"&&GoldMineOperations.Site(b.Position)>=0):\n                    case "ch01:mine-worker" when Chapter01Log.Organized(State,"goldmine"):\n                    case "ch01:cycle" when State.Facts.Contains(Chapter01Log.Sequence122)?Chapter01Log.Organized(State,"farm"):ProductionAutomation.Enabled(State)?ProductionAutomation.Organized(State):State.Demo.Produced > 0:')
s=s.replace('if (key == "ch01:camp-intro")','if(key=="ch01:captain"&&State.Facts.Contains(Chapter01Log.Sequence122))return Talk(camp,"Tarek · comandante","Tu base ya cuenta con producción y Cuartel. Selecciona el Cuartel y encarga al menos dos soldados. Mientras entrenan, puedes explorar; después busca a Darien en el paso.","Preparar el ejército",()=>Record(key));\n                    if (key == "ch01:camp-intro")')
s=s.replace('if (key == "ch01:captain")\n', 'if (key == "ch01:captain"&&!State.Facts.Contains(Chapter01Log.Sequence122))\n')
p.write_text(s,encoding='utf-8')
