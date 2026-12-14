using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Profile;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Object=UnityEngine.Object;
namespace Aethernia.Editor
{
    public static class KingdomManagement08Pipeline
    {
        public const string Root="Assets/Art/Environments/Aethernia/KingdomManagement08";
        public const string Evidence="Logs/KingdomManagement08";
        public static void Prepare()
        {
            if(AssetDatabase.IsValidFolder(Root))throw new InvalidOperationException("08 already prepared; preserve existing configuration.");
            Environment.EnvironmentMaterials.Folder(Root);Directory.CreateDirectory(Evidence);
            var scene=EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            var f=Object.FindAnyObjectByType<DemoFlow>();var old=f.Session.Rules;var oldSettlement=f.Session.Settlement;
            var oldRoles=f.Director.Rts.DemoRules;var party=Object.FindAnyObjectByType<PartyWorld>();var oldExpedition=party.Rules;
            var oldCatalog=old.Civilizations??throw new InvalidOperationException("Campaign cultural catalog missing");
            var catalog=Clone(oldCatalog,"Civilizations");
            foreach(var id in new[]{"frontier-sword","frontier-bow","stonehall-defender"})
            {
                var unit=catalog.Unit(id)??throw new InvalidOperationException(id);
                if(catalog.Culture(unit.CultureId)?.Pilot!=true)throw new InvalidOperationException("Culture not implemented");
                unit.Enabled=true;
            }
            var roles=Clone(oldRoles,"RtsRoles");roles.Civilizations=catalog;
            var growth=Clone(old.Progression,"Progression");growth.Units=roles;
            var settlement=Clone(oldSettlement,"Settlement");settlement.Management08=true;settlement.Civilizations=catalog;settlement.Units=roles;
            var rules=Clone(old,"Rules");rules.Civilizations=catalog;rules.Progression=growth;
            var expedition=Clone(oldExpedition,"Expedition");expedition.Units=roles;
            foreach(var faction in expedition.Factions)
                faction.Roles=new[]{"swordsman","archer","brawler"}.Concat(catalog.Units.Where(u=>u.Enabled&&(faction.Id=="player-company"||catalog.Culture(u.CultureId).Faction==faction.Id)).Select(u=>u.Profile.Id)).Distinct().ToArray();
            var replacements=new Dictionary<Object,Object>{{old,rules},{oldSettlement,settlement},{oldRoles,roles},{old.Progression,growth},{oldCatalog,catalog},{oldExpedition,expedition}};
            var changes=0;
            foreach(var root in scene.GetRootGameObjects())
            foreach(var component in root.GetComponentsInChildren<MonoBehaviour>(true).Where(c=>c!=null))
            {
                var serialized=new SerializedObject(component);var it=serialized.GetIterator();
                while(it.Next(true))
                {
                    if(it.propertyType!=SerializedPropertyType.ObjectReference)continue;
                    var reference=it.objectReferenceValue;if(reference!=null&&replacements.TryGetValue(reference,out var target)){it.objectReferenceValue=target;changes++;}
                }
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            foreach(var asset in new Object[]{catalog,roles,growth,settlement,rules,expedition})EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            var available=roles.Roles.Concat(catalog.Units.Where(u=>u.Enabled).Select(u=>u.Profile)).GroupBy(r=>r.Id).Select(g=>g.First()).ToArray();
            if(available.Length!=8)throw new InvalidOperationException("Expected 8 existing profiles after enabling 3 prepared cultural profiles; got "+available.Length);
            File.WriteAllLines(Evidence+"/configuration.txt",new[]{"scene="+scene.path,"old_catalog="+AssetDatabase.GetAssetPath(oldCatalog),
                "new_catalog="+AssetDatabase.GetAssetPath(catalog),"reference_changes="+changes,"available="+available.Length,
                "Original catalog had "+(oldRoles.Roles.Length+oldCatalog.Units.Count(u=>u.Enabled))+" enabled profiles; eight was the army capacity, not eight wired types."}
                .Concat(available.Select(r=>$"{r.Id}|{r.Title}|hp {r.Health}|damage {r.Damage}|range {r.Range}|speed {r.Speed}|gold {r.RecruitGold}|food {r.RecruitFood}")));
            Debug.Log("P2_KM08_PREPARED 8 existing unit profiles, scoped rules, original art unchanged.");
        }
        static T Clone<T>(T source,string name)where T:ScriptableObject
        {if(source==null)throw new InvalidOperationException(name);var copy=Object.Instantiate(source);copy.name="Kingdom08 "+name;AssetDatabase.CreateAsset(copy,Root+"/"+name+".asset");return copy;}
        public static void Build()=>BuildAt("Aethernia_Kingdom_08");
        public static void BuildInputR2()=>BuildAt("Aethernia_Kingdom_08_R2");
        public static void BuildInputR3()=>BuildAt("Aethernia_Kingdom_08_R3");
        public static void BuildQaR4()=>BuildAt("Aethernia_Kingdom_08_R4");
        static void BuildAt(string folder)
        {
            Directory.CreateDirectory(Evidence);
            var profile=BuildProfile.GetAllBuildProfiles().Single(p=>p.name==WindowsPlayableBuild01.ProfileName);
            var scenes=profile.GetScenesForBuild().Where(s=>s.enabled).Select(s=>s.path).ToArray();
            if(!scenes.SequenceEqual(new[]{Chapter01Flow.ScenePath,PlayerSettlementTravel.ScenePath}))throw new InvalidOperationException("Windows profile scenes changed");
            var output=Path.GetFullPath("../Builds/"+folder+"/CronicasDeAethernia.exe");
            if(File.Exists(output))throw new InvalidOperationException("Build already exists; do not overwrite");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var report=BuildPipeline.BuildPlayer(new BuildPlayerWithProfileOptions{buildProfile=profile,locationPathName=output,options=BuildOptions.None});
            var s=report.summary;File.WriteAllText(Evidence+"/build.txt",$"result={s.result}\nerrors={s.totalErrors}\nwarnings={s.totalWarnings}\nbytes={s.totalSize}\nseconds={s.totalTime.TotalSeconds}\noutput={output}");
            if(s.result!=BuildResult.Succeeded)throw new InvalidOperationException("Windows build failed");
            Debug.Log("P2_KM08_BUILD_PASS "+output);
        }
    }
}
