from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
p=root/'Tools/WorldV10/BuildWindows.cs';s=p.read_text(encoding='utf-8')
s=s.replace('AvailableFreeSpace<4L*1024*1024*1024','AvailableFreeSpace<2L*1024*1024*1024')
s=s.replace('../Builds/AetherniaAlpha03WindowsR2/Aethernia.exe','../Builds/AetherniaAlpha03Windows/Aethernia.exe')
s=s.replace('if(Directory.Exists(Path.GetDirectoryName(output)))throw new Exception("Preserve existing build");','''if(Directory.Exists(Path.GetDirectoryName(output)))
  {
   var backup=Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText("Logs/WorldV10/release-package-r1.json"));
   using(var hash=System.Security.Cryptography.SHA256.Create())using(var input=File.OpenRead((string)backup["zip"]))
   {var actual=BitConverter.ToString(hash.ComputeHash(input)).Replace("-","").ToLowerInvariant();if(actual!=(string)backup["sha256"])throw new Exception("Verified R1 backup required before incremental update");}
  }''')
s=s.replace('result=s.result.ToString(),errors=', 'revision=2,result=s.result.ToString(),errors=')
p.write_text(s,encoding='utf-8')
