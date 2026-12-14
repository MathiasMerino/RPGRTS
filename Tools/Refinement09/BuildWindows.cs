using System;using System.IO;using System.Linq;using UnityEditor;using UnityEditor.Build.Profile;using UnityEditor.Build.Reporting;using Aethernia;
public static class Refine09BuildWindows
{
 public static object Run()
 {
    if(UnityEngine.Application.isPlaying)throw new Exception("Stop Play before building");
    if(EditorApplication.isCompiling)throw new Exception("Compilation in progress");
    var profile=BuildProfile.GetActiveBuildProfile();if(profile==null)throw new Exception("No active Windows profile");
    var expected=new[]{Chapter01Flow.ScenePath,PlayerSettlementTravel.ScenePath};
    if(!profile.GetScenesForBuild().Select(s=>s.path).SequenceEqual(expected))throw new Exception("Unexpected build scenes");
    if(!File.Exists("Logs/MasterV8/arc45-latest.json"))throw new Exception("IV/V route has not passed");
    var check=Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText("Logs/MasterV8/arc45-latest.json"));
    if((bool?)check["passed"]!=true)throw new Exception("IV/V not verified");
    foreach(var file in new[]{"publish.json","guidance-qa.json","inventory-qa.json","visibility-result.json"})if(!File.Exists("Logs/Refinement09/"+file))throw new Exception("Missing QA "+file);
    var output=Path.GetFullPath("../Builds/Refinement09WindowsR2/Aethernia.exe");
    if(Directory.Exists(Path.GetDirectoryName(output)))throw new Exception("Preserve existing output; choose a fresh build destination");
    Directory.CreateDirectory(Path.GetDirectoryName(output));
    var report=BuildPipeline.BuildPlayer(new BuildPlayerWithProfileOptions{buildProfile=profile,locationPathName=output,options=BuildOptions.None});
    var s=report.summary;var data=new{result=s.result.ToString(),errors=s.totalErrors,warnings=s.totalWarnings,bytes=s.totalSize,seconds=s.totalTime.TotalSeconds,
        output,scenes=expected,unity=UnityEngine.Application.unityVersion,limits="Windows build result only; native executable smoke and human review are separate."};
    File.WriteAllText("Logs/Refinement09/windows-build.json",Newtonsoft.Json.JsonConvert.SerializeObject(data,Newtonsoft.Json.Formatting.Indented));
    if(s.result!=BuildResult.Succeeded)throw new Exception("Windows build failed: "+s.result);return data;
 }
}