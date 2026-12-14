using System.IO;using UnityEngine;using UnityEditor.TestTools.TestRunner.Api;
public static class V11ObserveTests{
static TestRunnerApi api;static Listener listener;
public static object Attach(){api=ScriptableObject.CreateInstance<TestRunnerApi>();listener=new Listener();api.RegisterCallbacks(listener);return "Observing existing run; no test restarted.";}
sealed class Listener:ICallbacks{
public void RunStarted(ITestAdaptor tests){}public void TestStarted(ITestAdaptor test){}public void TestFinished(ITestResultAdaptor result){}
public void RunFinished(ITestResultAdaptor r){File.WriteAllText("Logs/Refinement11/arc45-observed.json",Newtonsoft.Json.JsonConvert.SerializeObject(new {r.PassCount,r.FailCount,r.SkipCount,r.InconclusiveCount,r.ResultState,r.Message,r.StackTrace},Newtonsoft.Json.Formatting.Indented));api.UnregisterCallbacks(this);}
}
}
