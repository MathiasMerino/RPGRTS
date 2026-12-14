using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.Build.Profile;using UnityEditor.Build.Reporting;using Aethernia;
public static class V10BuildWindows
{
 public static object Run()
 {
  if(Application.isPlaying||EditorApplication.isCompiling)throw new Exception("Clean Edit Mode required");
  var gate=Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText("Logs/WorldV10/continuous-final.json"));if((bool?)gate["success"]!=true)throw new Exception("Continuous I–V verification required");
  if(new DriveInfo(Path.GetPathRoot(Application.dataPath)).AvailableFreeSpace<2L*1024*1024*1024)throw new Exception("Insufficient build space; preserve existing outputs");
  var profile=BuildProfile.GetActiveBuildProfile();if(profile==null)throw new Exception("Windows profile missing");
  var expected=new[]{Chapter01Flow.ScenePath,PlayerSettlementTravel.ScenePath}.Concat(Enumerable.Range(0,5).Select(WorldV10.ScenePath)).ToArray();
  if(!profile.GetScenesForBuild().Where(s=>s.enabled).Select(s=>s.path).SequenceEqual(expected))throw new Exception("Unexpected active Windows scene list");
  var output=Path.GetFullPath("../Builds/AetherniaAlpha03Windows/Aethernia.exe");if(Directory.Exists(Path.GetDirectoryName(output)))
  {
   var backup=Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText("Logs/WorldV10/release-package-r1.json"));
   using(var hash=System.Security.Cryptography.SHA256.Create())using(var input=File.OpenRead((string)backup["zip"]))
   {var actual=BitConverter.ToString(hash.ComputeHash(input)).Replace("-","").ToLowerInvariant();if(actual!=(string)backup["sha256"])throw new Exception("Verified R1 backup required before incremental update");}
  }
  Directory.CreateDirectory(Path.GetDirectoryName(output));var report=BuildPipeline.BuildPlayer(new BuildPlayerWithProfileOptions{buildProfile=profile,locationPathName=output,options=BuildOptions.None});
  var s=report.summary;var data=new{revision=2,result=s.result.ToString(),errors=s.totalErrors,warnings=s.totalWarnings,bytes=s.totalSize,seconds=s.totalTime.TotalSeconds,output,scenes=expected,unity=Application.unityVersion,limits="Build only. Native executable smoke and visual/performance acceptance are separate."};
  File.WriteAllText("Logs/WorldV10/windows-build.json",Newtonsoft.Json.JsonConvert.SerializeObject(data,Newtonsoft.Json.Formatting.Indented));
  File.WriteAllLines("Logs/WorldV10/build-messages.txt",report.steps.SelectMany(step=>step.messages).Where(m=>m.type==LogType.Error||m.type==LogType.Exception||m.type==LogType.Warning).Select(m=>m.type+"|"+m.content));
  if(s.result!=BuildResult.Succeeded)throw new Exception("Build failed "+s.result);return data;
 }
}