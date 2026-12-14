using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Aethernia
{
    public static class PrototypeSaveStore
    {
        public static string LastWriteFailure { get; private set; } = "";
        public static int LastWriteRetries { get; private set; }
        public static bool Valid(PrototypeState s, PrototypeRules rules)
        {
            if (s == null || s.Version != 1 || rules.Find(s.ClassId) == null || string.IsNullOrWhiteSpace(s.Name) || s.Name.Length > 32) return false;
            if (!string.IsNullOrEmpty(s.RaceId) && !CivilizationOperations.KnownRace(rules,s.RaceId)) return false;
            if (s.Demo != null && (!Enum.IsDefined(typeof(DemoChapter),s.Demo.Chapter) || s.Demo.Produced<0 || s.Demo.Produced>1000000)) return false;
            if(s.Demo!=null&&(s.Demo.UxRevision<0||s.Demo.UxRevision>1||s.Demo.UxPreparationStep<0||s.Demo.UxPreparationStep>3||
                (s.Demo.UxFormation!=null&&(s.Demo.UxFormation.Length>13||s.Demo.UxFormation.Any(v=>!Finite(v.x)||!Finite(v.y)||!Finite(v.z)||v.sqrMagnitude>1000000)))||
                (s.Demo.UxSelected!=null&&(s.Demo.UxFormation==null||s.Demo.UxSelected.Length!=s.Demo.UxFormation.Length))))return false;
            if (s.Gold < 0 || s.Wood < 0 || s.Food < 0 || s.Gold > 1000000 || s.Wood > 1000000 || s.Food > 1000000 || s.Health < 0 || s.Health > ProgressionOperations.ResolveProfile(s,rules).Health) return false;
            if (!Finite(s.HeroPosition.x) || !Finite(s.HeroPosition.y) || !Finite(s.HeroPosition.z) || s.HeroPosition.sqrMagnitude > 1000000) return false;
            if (!Finite(s.WorldSeconds) || s.WorldSeconds < 0 || s.WorldSeconds / 10 >= int.MaxValue || s.ProductionCycle != Mathf.FloorToInt(s.WorldSeconds / 10)) return false;
            if (s.Facts == null || s.Items == null || s.Buildings == null || s.Facts.Count != s.Facts.Distinct().Count()) return false;
            if (s.InPlayerSettlement && (s.Demo == null || !s.Facts.Contains(PlayerSettlementTravel.Campaign) ||
                !s.Facts.Contains(PlayerSettlementTravel.Arrived) || Mathf.Abs(s.HeroPosition.x - PlayerSettlementTravel.Origin.x) > 45 ||
                Mathf.Abs(s.HeroPosition.z) > 40)) return false;
            if (s.Facts.Any(f => string.IsNullOrWhiteSpace(f) || f.Length > 128)) return false;
            if(!ProgressionOperations.Valid(s,rules)||!CivilizationOperations.Valid(s,rules)||!FrontierChapter.Valid(s)||!FrontierContracts.Valid(s))return false;
            if (!WorldOperations.ValidInventory(s)) return false;
            if(!EquipmentOperations.Valid(s,rules)||!EnemyLootOperations.Valid(s))return false;
            if(s.Army==null||s.Army.Count>KingdomEvolutionOps.SavedMilitaryLimit(s)||s.Army.Any(r=>r==null||string.IsNullOrEmpty(r.Id)||r.Id.Length!=32||!r.Id.All(Uri.IsHexDigit)||(!SettlementRules.KnownRole(r.Role)&&rules.Civilizations?.MilitaryRole(r.Role)==null)||!TroopProgression.Valid(s,r,rules.Progression,true))||s.Army.Select(r=>r.Id).Distinct().Count()!=s.Army.Count)return false;
            if(!ExpeditionOperations.Valid(s,rules.Progression)||!KingdomOperations.Valid(s,rules.Civilizations)||!KingdomManagementOperations.Valid(s)||!WorldCampaignState.Valid(s))return false;
            return s.Buildings.Count <= (KingdomOperations.Enabled(s)&&s.Kingdom.Level>=3?48:32) && s.Buildings.All(b => b != null && SettlementRules.KnownBuilding(b.Id) && (s.Demo!=null||b.Id=="workshop") && b.Level>=1&&b.Level<=2 && Finite(b.Position.x) && Finite(b.Position.y) && Finite(b.Position.z) && Mathf.Abs(b.Position.y) <= 0.2f && Mathf.Abs(b.Position.x) <= 16 && Mathf.Abs(b.Position.z) <= 16);
        }
        private static bool Finite(float f) => !float.IsNaN(f) && !float.IsInfinity(f);
        public static bool Save(string path, PrototypeState state, PrototypeRules rules)
        {
            LastWriteFailure = "";
            LastWriteRetries=0;
            if (!Valid(state, rules)) { LastWriteFailure = "Invalid state"; return false; }
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
                var temp = path + ".tmp";
                state.HasDemoProgress=state.Demo!=null;
                File.WriteAllText(temp, JsonUtility.ToJson(state, true));
                if (File.Exists(path)) AtomicFileReplacement.Replace(temp,path,count=>LastWriteRetries=count); else File.Move(temp, path);
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException)
            { LastWriteFailure = e.GetType().Name + " 0x" + e.HResult.ToString("X8") + ": " + e.Message; return false; }
        }
        public static string LastMigrationBackup { get; private set; } = "";
        public static bool Load(string path, PrototypeRules rules, out PrototypeState state, bool automaticProduction=false)
        {
            state = null;
            try
            {
                if (!File.Exists(path)) return false;
                var json = File.ReadAllText(path);
                if (!json.Contains("\"Version\"") || !json.Contains("\"ClassId\"")) return false;
                var candidate = JsonUtility.FromJson<PrototypeState>(json);
                if (candidate != null && string.IsNullOrEmpty(candidate.RaceId)) candidate.RaceId="human";
                if(candidate!=null)
                {
                    // Unity puede fabricar DemoProgress aunque el objeto original fuese null.
                    // Sin marcador, solo reconocer campañas intermedias con el hecho inicial real.
                    if(!json.Contains("\"HasDemoProgress\""))candidate.HasDemoProgress=candidate.Facts!=null&&candidate.Facts.Contains("demo-starter-kit");
                    if(!candidate.HasDemoProgress)candidate.Demo=null;
                    else if(!json.Contains("\"Demo\"")||System.Text.RegularExpressions.Regex.IsMatch(json,"\"Demo\"\\s*:\\s*null"))return false;
                    if(!json.Contains("\"HeroLevel\""))candidate.HeroLevel=1;
                    if(candidate.Skills==null)candidate.Skills=new System.Collections.Generic.List<SkillRank>();
                    if(candidate.Accessory==null)candidate.Accessory="";
                    if(candidate.EnemyLoot==null)candidate.EnemyLoot=new System.Collections.Generic.List<EnemyLootRecord>();
                    if(candidate.Army==null)candidate.Army=new System.Collections.Generic.List<RecruitRecord>();
                    if(candidate.Companions==null)candidate.Companions=new System.Collections.Generic.List<RecruitRecord>();
                    foreach(var r in candidate.Army.Concat(candidate.Companions))if(r!=null&&r.Level==0&&r.Experience==0)r.Level=1;
                    if(candidate.ArmySelection==null)candidate.ArmySelection=new System.Collections.Generic.List<string>();
                    if(candidate.Territories==null)candidate.Territories=new System.Collections.Generic.List<TerritoryRecord>();
                    if(string.IsNullOrEmpty(candidate.FactionId))candidate.FactionId="player-company";
                    if(candidate.CultureId==null)candidate.CultureId="";if(candidate.KingdomId==null)candidate.KingdomId="";
                    if(KingdomOperations.Enabled(candidate)){KingdomEvolutionOps.Ensure(candidate);WorldCampaignState.Ensure(candidate);}
                    // The initial local foundation preview used a generic Level key.
                    // New files use KingdomLevel so they cannot mask legacy BuildingRecord.Level migration.
                    if(candidate.Kingdom?.Revision==1&&candidate.Kingdom.KingdomLevel==0)
                    {
                        var oldKingdom=System.Text.RegularExpressions.Regex.Match(json,
                            @"""Kingdom""\s*:\s*\{\s*""Revision""\s*:\s*1\s*,\s*""Level""\s*:\s*([12])\s*[,}]");
                        if(oldKingdom.Success)candidate.Kingdom.KingdomLevel=int.Parse(oldKingdom.Groups[1].Value);
                    }
                    if(!json.Contains("\"Level\"")&&candidate.Buildings!=null)foreach(var b in candidate.Buildings)if(b!=null)b.Level=1;
                }
                if (!Valid(candidate, rules)) return false;
                // Read-only save menus never migrate. A real MAIN load must secure the exact source first.
                if(automaticProduction&&!ProductionAutomation.Enabled(candidate))
                {
                    var folder=Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path)),"Backups","BeforeV12");
                    Directory.CreateDirectory(folder);
                    var backup=Path.Combine(folder,Path.GetFileName(path)+"."+DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfffffff")+".bak");
                    File.Copy(path,backup,false);LastMigrationBackup=backup;
                    ProductionAutomation.Enable(candidate);
                }
                state = candidate; return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException) { return false; }
        }
    }
}
