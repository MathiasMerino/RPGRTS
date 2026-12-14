from pathlib import Path
assert str(Path.cwd()).lower()==r"C:\Users\Mathy\Desktop\PROYECTO GAME".lower()
p=Path("Tools/Refinement11/CampQA.cs");s=p.read_text();s=s.replace('Check(!e.GridEnabled,"grid initially hidden");','limit=Time.realtimeSinceStartup+8;while(!e.CanUseCoreCommands&&Time.realtimeSinceStartup<limit)await Task.Delay(60);Check(e.CanUseCoreCommands,"allied turn actually ready");Check(!e.GridEnabled,"grid initially hidden");')
s=s.replace('public static async Task<object> Run(){','public static async Task<object> Run(){try{return await RunInternal();}catch(Exception ex){File.WriteAllText("Logs/Refinement11/camp-failure-"+DateTime.UtcNow.ToString("HHmmss")+".json",Newtonsoft.Json.JsonConvert.SerializeObject(new{passed=checks.Count,checks,error=ex.ToString()},Newtonsoft.Json.Formatting.Indented));throw;}}\nstatic async Task<object> RunInternal(){')
p.write_text(s,encoding="utf-8")
