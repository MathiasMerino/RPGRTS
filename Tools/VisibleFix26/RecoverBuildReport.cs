using System;using System.IO;using System.Linq;using System.Reflection;using UnityEngine;using UnityEditor.Build.Reporting;
public static class V26RecoverBuildReport{
 public static object Run(){
 var method=typeof(BuildReport).GetMethod("GetLatestReport",BindingFlags.Public|BindingFlags.Static);
 if(method==null)return string.Join(";",typeof(BuildReport).GetMethods(BindingFlags.Public|BindingFlags.Static).Select(x=>x.Name));
 var r=(BuildReport)method.Invoke(null,null);var s=r.summary;
 var expected=Path.GetFullPath("../Builds/Aethernia_FullPower26/CronicasDeAethernia.exe");
 if(!string.Equals(Path.GetFullPath(s.outputPath),expected,StringComparison.OrdinalIgnoreCase)||s.result!=BuildResult.Succeeded)throw new Exception("Latest report is not successful expected build "+s.outputPath+" "+s.result);
 var data=new{result=s.result.ToString(),errors=s.totalErrors,warnings=s.totalWarnings,bytes=s.totalSize,seconds=s.totalTime.TotalSeconds,output=s.outputPath,source="Unity latest persisted BuildReport after CLI timeout; no rebuild"};
 File.WriteAllText("Logs/VisibleFix26/build.json",Newtonsoft.Json.JsonConvert.SerializeObject(data,Newtonsoft.Json.Formatting.Indented));
 File.WriteAllLines("Logs/VisibleFix26/build-messages.txt",r.steps.SelectMany(x=>x.messages).Where(x=>x.type==LogType.Error||x.type==LogType.Exception||x.type==LogType.Warning).Select(x=>x.type+"|"+x.content));
 return Newtonsoft.Json.JsonConvert.SerializeObject(data);
 }
}