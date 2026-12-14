using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.Build.Profile;using UnityEditor.Build.Reporting;using Aethernia;using Aethernia.Editor;
public static class V26Build{
 public static object Run()=>Build("Aethernia_FullPower26");
 public static object R2()=>Build("Aethernia_FullPower26_R2");
 public static object R3()=>Build("Aethernia_FullPower26_R3");
 public static object R4()=>Build("Aethernia_FullPower26_R4");
 static object Build(string folder){
 if(Application.isPlaying||EditorApplication.isCompiling||EditorUtility.scriptCompilationFailed)throw new Exception("Stopped, compiled editor required");
 var profile=BuildProfile.GetAllBuildProfiles().Single(p=>p.name==WindowsPlayableBuild01.ProfileName);
 var expected=new[]{Chapter01Flow.ScenePath,PlayerSettlementTravel.ScenePath};
 if(!profile.overrideGlobalScenes||!profile.GetScenesForBuild().Select(x=>x.path).SequenceEqual(expected))throw new Exception("Profile scene dependency mismatch");
 if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,BuildTarget.StandaloneWindows64))throw new Exception("Windows target unavailable");
 var output=Path.GetFullPath("../Builds/"+folder+"/CronicasDeAethernia.exe");
 if(File.Exists(output))throw new Exception("Preserve previous build");
 Directory.CreateDirectory(Path.GetDirectoryName(output));
 var r=BuildPipeline.BuildPlayer(new BuildPlayerWithProfileOptions{buildProfile=profile,locationPathName=output,options=BuildOptions.None});var s=r.summary;
 var data=new{result=s.result.ToString(),errors=s.totalErrors,warnings=s.totalWarnings,bytes=s.totalSize,seconds=s.totalTime.TotalSeconds,output,profile=AssetDatabase.GetAssetPath(profile),scenes=expected};
 File.WriteAllText("Logs/VisibleFix26/"+(folder.Contains("_R")?"build-"+folder.Substring(folder.LastIndexOf("_")+1).ToLowerInvariant():"build")+".json",Newtonsoft.Json.JsonConvert.SerializeObject(data,Newtonsoft.Json.Formatting.Indented));
 File.WriteAllLines("Logs/VisibleFix26/"+(folder.Contains("_R")?"build-"+folder.Substring(folder.LastIndexOf("_")+1).ToLowerInvariant()+"-messages":"build-messages")+".txt",r.steps.SelectMany(x=>x.messages).Where(x=>x.type==LogType.Error||x.type==LogType.Exception||x.type==LogType.Warning).Select(x=>x.type+"|"+x.content));
 if(s.result!=BuildResult.Succeeded)throw new Exception("Build "+s.result);return Newtonsoft.Json.JsonConvert.SerializeObject(data);
 }
}