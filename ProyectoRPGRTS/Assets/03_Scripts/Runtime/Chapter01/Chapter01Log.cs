using System;
using System.Linq;
using System.Text;

namespace Aethernia
{
    public enum ChapterMissionStatus { Locked, Available, Active, Completed, Failed }
    public enum ChapterObjectiveKind { Speak, Arrive, Investigate, Collect, Defeat, Build, Recruit, Defend }

    public static class Chapter01Log
    {
        public const string Sequence122="tutorial12:v122";
        public const string Title = "La frontera olvidada";
        public const string Camp = "ch01-camp", Commander = "ch01-commander", Wagon = "ch01-wagon", Mill = "ch01-mill";
        public const string Resident = LostCargoQuest.NpcId, Merchant = FrontierChapter.Merchant, Plaza = "ch01-plaza";
        public const string Defense = "chapter01-defense", Supplies = "ch01-negotiated", DefenseFailed = "ch01-defense-failed";

        public sealed class Objective
        {
            public readonly string Key, Target, Text;
            public readonly ChapterObjectiveKind Kind;
            public Objective(string key, ChapterObjectiveKind kind, string target, string text)
            { Key = "ch01:" + key; Kind = kind; Target = target; Text = text; }
        }

        public sealed class Mission
        {
            public readonly string Id, Title, Description, Completion;
            public readonly int Experience;
            public readonly Objective[] Objectives;
            public Mission(string id, string title, string description, int xp, params Objective[] objectives)
            {
                Id = id; Title = title; Description = description; Experience = xp;
                Objectives = objectives; Completion = "ch01:done-" + id;
            }
        }

        public static readonly Mission[] Missions = {
            new("arrival", "Un nuevo comienzo", "Los asaltos han dejado al cruce sin suministros.", 12,
                new("resident", ChapterObjectiveKind.Speak, Resident, "Escucha a Mara junto al camino."),
                new("square", ChapterObjectiveKind.Arrive, Plaza, "Visita la plaza."),
                new("camp-intro", ChapterObjectiveKind.Speak, Camp, "Habla con Tarek en el campamento.")),
            new("provisions", "Provisiones desaparecidas", "Elia perdió una carreta al oeste de la plaza.", 8,
                new("merchant", ChapterObjectiveKind.Speak, Merchant, "Habla con Elia en el mercado."),
                new("wagon-arrival", ChapterObjectiveKind.Arrive, Wagon, "Llega a la carreta abandonada."),
                new("wagon-clue", ChapterObjectiveKind.Investigate, Wagon, "Inspecciona el cargamento."),
                new("wagon-threat", ChapterObjectiveKind.Defeat, Wagon, "Enfrenta al saqueador o negocia."),
                new("wagon-goods", ChapterObjectiveKind.Collect, Wagon, "Recoge las provisiones."),
                new("merchant-return", ChapterObjectiveKind.Speak, Merchant, "Entrega la carga a Elia.")),
            new("camp", "Levantar el campamento", "Las reservas recuperadas permiten fundar el campamento.", 8,
                new("camp-brief", ChapterObjectiveKind.Speak, Camp, "Pide a Tarek autorización para construir."),
                new("resources", ChapterObjectiveKind.Investigate, Camp, "Abre Construir y consulta las reservas."),
                new("centre", ChapterObjectiveKind.Build, Camp, "Construye el Centro del campamento."),
                new("producer", ChapterObjectiveKind.Build, Camp, "Construye un taller o una granja."),
                new("cycle", ChapterObjectiveKind.Investigate, Camp, "Asigna un trabajador a la Granja o Taller y consulta su producción automática.")),
            new("defense", "Defender el paso", "Una partida enemiga marcha contra el puesto del camino.", 10,
                new("captain", ChapterObjectiveKind.Speak, Commander, "Habla con el comandante Darien."),
                new("barracks", ChapterObjectiveKind.Build, Camp, "Construye un cuartel."),
                new("recruits", ChapterObjectiveKind.Recruit, Camp, "Recluta al menos dos soldados."),
                new("formation", ChapterObjectiveKind.Defend, Commander, "Habla con Darien y reúne dos aliados en el paso."),
                new("wave", ChapterObjectiveKind.Defend, Commander, "Rechaza la oleada y conserva el puesto.")),
            new("mill", "El molino silencioso", "El molino dejó de enviar harina al asentamiento.", 10,
                new("mill-request", ChapterObjectiveKind.Speak, Camp, "Pregunta a Tarek por el molino."),
                new("mill-arrival", ChapterObjectiveKind.Arrive, Mill, "Localiza el molino de los cultivos."),
                new("mill-clue", ChapterObjectiveKind.Investigate, Mill, "Examina las marcas del molino."),
                new("mill-threat", ChapterObjectiveKind.Defeat, Mill, "Derrota al enemigo que bloquea el molino."),
                new("mill-report", ChapterObjectiveKind.Speak, Camp, "Informa a Tarek para reabrir el molino."))
        };

        private static readonly Mission LandMission = new("land", "La tierra prometida",
            "Tarek entrega una carta de fundación y suministros para el nuevo campamento.", 0,
            new("land-charter", ChapterObjectiveKind.Speak, Camp, "Recibe la carta y los suministros de Tarek."),
            new("land-access", ChapterObjectiveKind.Arrive, PlayerSettlementTravel.Gate, "Descubre el sendero de la frontera."),
            new("land-travel", ChapterObjectiveKind.Investigate, PlayerSettlementTravel.Gate, "Viaja a tu territorio."));
        private static readonly Mission[] LandCampaign = Missions.Take(2).Append(LandMission).Concat(Missions.Skip(2)).ToArray();
        private static readonly Mission Foundation122=new("camp","Levantar el campamento","Aprende a construir y organizar producción antes de preparar el ejército.",8,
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


        public static Mission Current(PrototypeState state) => For(state).FirstOrDefault(m => !state.Facts.Contains(m.Completion));
        public static Objective Next(PrototypeState state) => Current(state)?.Objectives.FirstOrDefault(o => !state.Facts.Contains(o.Key));

        public static ChapterMissionStatus Status(PrototypeState state, Mission mission)
        {
            if (state.Facts.Contains(mission.Completion)) return ChapterMissionStatus.Completed;
            if (Current(state) != mission) return ChapterMissionStatus.Locked;
            if (mission.Id == "defense" && state.Facts.Contains(DefenseFailed)) return ChapterMissionStatus.Failed;
            return state.Facts.Contains(mission.Objectives[0].Key) ? ChapterMissionStatus.Active : ChapterMissionStatus.Available;
        }

        public static string Journal(PrototypeState state)
        {
            var body = new StringBuilder();
            if(state.Kingdom!=null&&(state.Kingdom.WorkActive||state.Kingdom.WorkCompleted>0))
                body.AppendLine("ENCARGOS DE SUMINISTROS · "+state.Kingdom.WorkCompleted+"/3 entregados").AppendLine(KingdomManagementOperations.WorkStatus(state)).AppendLine("Recompensa por entrega única: 12 oro, hasta 8 madera y 4 alimento.").AppendLine();
            foreach (var mission in For(state))
            {
                var status = Status(state, mission);
                var name = status switch {
                    ChapterMissionStatus.Completed => "Completada",
                    ChapterMissionStatus.Active => "Activa",
                    ChapterMissionStatus.Available => "Disponible",
                    ChapterMissionStatus.Failed => "Fallida · reintento disponible",
                    _ => "Bloqueada"
                };
                body.Append(name).Append("  ·  ").Append(mission.Title).Append("  ·  ");
                body.Append(mission.Objectives.Count(o => state.Facts.Contains(o.Key))).Append('/').Append(mission.Objectives.Length).AppendLine();
            }
            var next = Next(state);
            if (next == null) return body.Append("\n").Append(CampaignGuidance.Objective(state)).ToString();
            body.Append('\n').Append(Current(state).Description).Append("\nAhora · ").Append(next.Text);
            if (state.Facts.Contains(Supplies)) body.Append("\nAcuerdo con los carreteros registrado.");
            return body.ToString();
        }
    }
}