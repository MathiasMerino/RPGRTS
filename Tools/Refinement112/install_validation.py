from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
source=(root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Diagnostics/Refinement111PlayerSmoke.cs').read_text(encoding='utf-8-sig')
talk=source[source.index('        private async System.Threading.Tasks.Task Talk(string id)'):source.index('        private async System.Threading.Tasks.Task ValidateArchive()')]
earn=source[source.index('        private async System.Threading.Tasks.Task EarnLevel(string cls)'):source.index('        private async System.Threading.Tasks.Task MineDelivery()')]
extra='''
public sealed class Refinement112PlayerSmoke:MonoBehaviour{
const string Flag="-aetherniaV112Smoke";private DemoFlow flow;private string folder;private readonly List<string> checks=new();
[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]private static void Install(){if(!Application.isEditor&&Array.IndexOf(Environment.GetCommandLineArgs(),Flag)>=0)new GameObject("Explicit V11.2 Windows validation").AddComponent<Refinement112PlayerSmoke>();}
private void Check(bool ok,string name){if(!ok)throw new Exception(name+" / "+flow?.Session.LastMessage);checks.Add(name);}
private async Task Wait(Func<bool> p,int seconds=35){float end=Time.realtimeSinceStartup+seconds;while(!p()&&Time.realtimeSinceStartup<end)await Task.Delay(60);Check(p(),"native transition");}
private static string Digest(string p){using(var sha=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(p)));}
private async void Start(){if(Application.isEditor)return;var args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,Flag);if(at<0)return;try{if(at+1>=args.Length)throw new Exception("QA folder required");folder=Path.GetFullPath(args[at+1]);if(!Directory.Exists(folder))throw new Exception("Existing QA folder required");R112ValidationPaths.Root=folder;Application.runInBackground=true;await Wait(()=>Object.FindAnyObjectByType<DemoFlow>()!=null&&Object.FindAnyObjectByType<WorldV10>()?.Ready==true,60);flow=Object.FindAnyObjectByType<DemoFlow>();Check(Application.version=="0.4.3","actual binary version0.4.3");Check(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path==Chapter01Flow.ScenePath,"actual MAIN entry scene");var inputs=new[]{"blocked-input.json","advanced-gameplay.json"}.ToDictionary(n=>n,n=>Digest(Path.Combine(folder,n)));
var clue=await R112ClueRoute.Run();var ui=await R112UiQA.Run();var walls=await R112WallsQA.Run();foreach(var cls in new[]{"warrior","mage","monk"})await EarnLevel(cls);foreach(var pair in inputs)Check(Digest(Path.Combine(folder,pair.Key))==pair.Value,"supplied input unchanged "+pair.Key);
var result=new{success=true,checks,passed=checks.Count,clue,ui,walls,version=Application.version,graphics=SystemInfo.graphicsDeviceName,limits="Real Windows process with graphics, scripted native commands. Current save: actual combat/victory/reward/exit/reload/ChapterIII; native camp sale if full. Earlier authentic save: Town Hall preparation. Navigation has one pre-combat staging Warp; no combat teleport. Three new classes genuinely finish first mission/gain level2. Not full fresh I-V or human keyboard/FPS certification."};File.WriteAllText(Path.Combine(folder,"player-v112-result.json"),Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));Application.Quit(0);
}catch(Exception error){if(folder!=null)File.WriteAllText(Path.Combine(folder,"player-v112-failure.json"),Newtonsoft.Json.JsonConvert.SerializeObject(new{checks,error=error.ToString()},Newtonsoft.Json.Formatting.Indented));Debug.LogException(error);Application.Quit(1);}}
private async Task Capture(string name,int width,int height){bool done=false;IEnumerator Shot(){yield return DemoPlayerCapture.Save(Path.Combine(folder,name+".png"),width,height);done=true;}StartCoroutine(Shot());await Wait(()=>done);}
'''+talk+earn+'}\n'
(root/'Tools/Refinement112/Staging/Refinement112Driver.cs').write_text('using System;using System.IO;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using Aethernia;using Object=UnityEngine.Object;\n'+extra,encoding='utf-8')
for name in ['Refinement112Checks','Refinement112Driver']:
    target=root/f'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Diagnostics/{name}.cs'
    assert not target.exists(),'Preserve existing QA source'
    target.write_text((root/f'Tools/Refinement112/Staging/{name}.cs').read_text(encoding='utf-8'),encoding='utf-8')
print('Installed explicit-flag Windows diagnostics; dormant during normal game.')
