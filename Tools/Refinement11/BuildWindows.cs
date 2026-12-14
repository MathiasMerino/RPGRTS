using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.Build.Profile;using UnityEditor.Build.Reporting;using Aethernia;
public static class V11BuildWindows
{
 public static object Run()
 {
  if(Application.isPlaying||EditorApplication.isCompiling)throw new Exception("Clean Edit Mode required");
  var gate=Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText("Logs/Refinement11/continuous-final.json"));if((bool?)gate["success"]!=true)throw new Exception("V11 continuous I–V verification required");
  if(new DriveInfo(Path.GetPathRoot(Application.dataPath)).AvailableFreeSpace<4L*1024*1024*1024)throw new Exception("Insufficient build space; preserve outputs");
  var profile=BuildProfile.GetActiveBuildProfile();if(profile==null)throw new Exception("Windows profile missing");
  var expected=new[]{Chapter01Flow.ScenePath,PlayerSettlementTravel.ScenePath}.Concat(Enumerable.Range(0,5).Select(WorldV10.ScenePath)).ToArray();
  if(!profile.GetScenesForBuild().Where(s=>s.enabled).Select(s=>s.path).SequenceEqual(expected))throw new Exception("Unexpected active Windows scene list");
  var output=Path.GetFullPath("../Builds/AetherniaAlpha04Windows/Aethernia.exe");
  if(Directory.Exists(Path.GetDirectoryName(output)))throw new Exception("Preserve existing Alpha04 output; choose a new revision after checking it");
  Directory.CreateDirectory(Path.GetDirectoryName(output));var report=BuildPipeline.BuildPlayer(new BuildPlayerWithProfileOptions{buildProfile=profile,locationPathName=output,options=BuildOptions.None});
  var s=report.summary;var data=new{revision=1,result=s.result.ToString(),errors=s.totalErrors,warnings=s.totalWarnings,bytes=s.totalSize,seconds=s.totalTime.TotalSeconds,output,scenes=expected,unity=Application.unityVersion,limits="Technical candidate V11. Standalone smoke, human artwork, keyboard and interactive performance acceptance separate."};
  File.WriteAllText("Logs/Refinement11/windows-build.json",Newtonsoft.Json.JsonConvert.SerializeObject(data,Newtonsoft.Json.Formatting.Indented));
  File.WriteAllLines("Logs/Refinement11/build-messages.txt",report.steps.SelectMany(step=>step.messages).Where(m=>m.type==LogType.Error||m.type==LogType.Exception||m.type==LogType.Warning).Select(m=>m.type+"|"+m.content));
  if(s.result!=BuildResult.Succeeded)throw new Exception("Build failed "+s.result);return data;
 }
}
