using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace Aethernia.Editor
{
    public static class WindowsPlayableBuild01
    {
        public const string ProfileName="Aethernia_Windows_Test_01";
        public static void Configure()
        {
            Directory.CreateDirectory("Logs/WindowsPlayable01");
            var profile=BuildProfile.GetAllBuildProfiles().FirstOrDefault(p=>p.name==ProfileName);
            if(profile==null)
            {
                var platform=BuildProfile.GetInstalledPlatformModules().First(p=>p.displayName=="Windows");
                profile=BuildProfile.CreateBuildProfile(platform.platformGuid,ProfileName);
            }
            profile.overrideGlobalScenes=true;
            profile.scenes=new[]{new EditorBuildSettingsScene(Chapter01Flow.ScenePath,true),new EditorBuildSettingsScene(PlayerSettlementTravel.ScenePath,true)};
            var previous=BuildProfile.GetActiveBuildProfile();
            try
            {
                BuildProfile.SetActiveBuildProfile(profile);
                if(profile.GetComponent<PlayerSettings>()==null)throw new InvalidOperationException("Missing profile PlayerSettings");
                PlayerSettings.productName="Crónicas de Aethernia";
                PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;
                PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
                EditorUtility.SetDirty(profile);AssetDatabase.SaveAssetIfDirty(profile);AssetDatabase.SaveAssets();
                File.WriteAllText("Logs/WindowsPlayable01/profile.txt","profile="+AssetDatabase.GetAssetPath(profile)+"\nproduct="+PlayerSettings.productName+
                    "\nunity="+Application.unityVersion+"\nbackend="+PlayerSettings.GetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone)+
                    "\nscenes="+string.Join("\n",profile.GetScenesForBuild().Select(s=>s.path)));
            }
            finally{BuildProfile.SetActiveBuildProfile(previous);}
            Debug.Log("P2_WINDOWS01_CONFIGURED "+AssetDatabase.GetAssetPath(profile));
        }
        public static void Build()
        {
            var profile=BuildProfile.GetAllBuildProfiles().Single(p=>p.name==ProfileName);
            if(!profile.overrideGlobalScenes||!profile.GetScenesForBuild().Select(s=>s.path).SequenceEqual(new[]{Chapter01Flow.ScenePath,PlayerSettlementTravel.ScenePath}))throw new InvalidOperationException("Persisted Windows scene list is incorrect");
            var output=Path.GetFullPath("../Builds/Aethernia_Windows_Test_01/CronicasDeAethernia.exe");
            if(File.Exists(output))throw new InvalidOperationException("Build already exists; preserve before rebuilding.");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var report=BuildPipeline.BuildPlayer(new BuildPlayerWithProfileOptions{buildProfile=profile,locationPathName=output,options=BuildOptions.None});
            var summary=report.summary;
            File.WriteAllText("Logs/WindowsPlayable01/build.txt",$"result={summary.result}\nplatform={summary.platform}\nbytes={summary.totalSize}\nseconds={summary.totalTime.TotalSeconds}\nerrors={summary.totalErrors}\nwarnings={summary.totalWarnings}\noutput={output}\nprofile={AssetDatabase.GetAssetPath(profile)}");
            File.WriteAllLines("Logs/WindowsPlayable01/build-messages.txt",report.steps.SelectMany(s=>s.messages).Where(m=>m.type==LogType.Warning||m.type==LogType.Error||m.type==LogType.Exception).Select(m=>m.type+"|"+m.content));
            if(summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Windows build failed: "+summary.result);
            Debug.Log("P2_WINDOWS01_BUILD_PASS bytes="+summary.totalSize+" seconds="+summary.totalTime.TotalSeconds);
        }
    }
}
