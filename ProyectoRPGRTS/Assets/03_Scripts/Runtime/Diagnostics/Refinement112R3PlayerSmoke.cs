using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using Aethernia;using Object=UnityEngine.Object;
// Dormant in normal games; only an explicit QA command line enables this runner.
public sealed class Refinement112R3PlayerSmoke:MonoBehaviour
{
    const string Flag="-aetherniaV112R3Smoke";string folder;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Install()
    {if(!Application.isEditor&&Array.IndexOf(Environment.GetCommandLineArgs(),Flag)>=0)new GameObject("Explicit R3 Windows validation").AddComponent<Refinement112R3PlayerSmoke>();}
    async void Start()
    {
        try
        {
            var args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,Flag);
            if(at<0||at+1>=args.Length||!Directory.Exists(args[at+1]))throw new Exception("Existing QA folder required");
            folder=Path.GetFullPath(args[at+1]);R112R3Paths.Root=folder;Application.runInBackground=true;
            float end=Time.realtimeSinceStartup+60;while(Object.FindAnyObjectByType<WorldV10>()?.Ready!=true&&Time.realtimeSinceStartup<end)await Task.Delay(60);
            if(Object.FindAnyObjectByType<WorldV10>()?.Ready!=true||Application.version!="0.4.4")throw new Exception("Compiled0.4.4 MAIN required");
            var source=Path.Combine(folder,"convoy-input.json");string before=Digest(source);
            var assault=await R112R3Assault.Run();var paths=await R112R3PathChecks.Run();
            if(Digest(source)!=before)throw new Exception("Immutable convoy input changed");
            File.WriteAllText(Path.Combine(folder,"player-r3-result.json"),Newtonsoft.Json.JsonConvert.SerializeObject(new{success=true,version=Application.version,assault,paths,inputUnchanged=true,graphics=SystemInfo.graphicsDeviceName,limits="Actual Windows native upgrade/realm/palisade/recruitment/RTS/report/save-load and road walking/placement. Graphics enabled; screenshots authentic. No human keyboard/FPS or complete I-V certification."},Newtonsoft.Json.Formatting.Indented));Application.Quit(0);
        }
        catch(Exception e){if(folder!=null)File.WriteAllText(Path.Combine(folder,"player-r3-failure.json"),e.ToString());Debug.LogException(e);Application.Quit(1);}
    }
    static string Digest(string path){using(var sha=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path)));}
}
