using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Security.Cryptography;
namespace Aethernia
{
    public sealed class AdventureSaveEntry
    {
        public string Path,Name,ClassId,RaceId;public int Level,Chapter;public DateTime Modified;public bool Backup;
    }
    // Slot selection metadata only. The native v1 state and validation stay authoritative.
    public sealed class AdventureSaveSlots
    {
        public readonly string Folder;private readonly PrototypeRules rules;
        private string Pointer=>System.IO.Path.Combine(Folder,".last-adventure");
        public AdventureSaveSlots(string folder,PrototypeRules gameRules){Folder=System.IO.Path.GetFullPath(folder);rules=gameRules;}
        public bool Owns(string path)=>!string.IsNullOrEmpty(path)&&string.Equals(System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(path)),Folder,StringComparison.OrdinalIgnoreCase);
        public IReadOnlyList<AdventureSaveEntry> Entries()
        {
            if(!Directory.Exists(Folder))return Array.Empty<AdventureSaveEntry>();var list=new List<AdventureSaveEntry>();
            foreach(var path in Directory.EnumerateFiles(Folder,"*.json*",SearchOption.TopDirectoryOnly))
            {
                var file=System.IO.Path.GetFileName(path);if(!file.EndsWith(".json",StringComparison.OrdinalIgnoreCase)&&file.IndexOf(".json.backup-",StringComparison.OrdinalIgnoreCase)<0)continue;
                if(!PrototypeSaveStore.Load(path,rules,out var state)||state.Health<=0)continue;
                list.Add(new AdventureSaveEntry{Path=path,Name=state.Name,ClassId=state.ClassId,RaceId=state.RaceId,Level=state.HeroLevel,Chapter=CampaignGuidance.Phase(state),Modified=File.GetLastWriteTimeUtc(path),Backup=file.Contains(".backup-")});
            }
            return list.OrderByDescending(s=>s.Modified).ToArray();
        }
        public string Remembered()
        {
            if(!File.Exists(Pointer))return null;try{var name=File.ReadAllText(Pointer).Trim();if(name!=System.IO.Path.GetFileName(name))return null;var path=System.IO.Path.Combine(Folder,name);return Owns(path)&&PrototypeSaveStore.Load(path,rules,out var state)&&state.Health>0?path:null;}catch(IOException){return null;}
        }
        public string NewPath(string prefix="adventure")
        {Directory.CreateDirectory(Folder);return System.IO.Path.Combine(Folder,prefix+"-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff")+"-"+Guid.NewGuid().ToString("N").Substring(0,6)+".json");}
        public string WorkingCopy(string source)
        {
            if(!Owns(source)||!PrototypeSaveStore.Load(source,rules,out var state)||state.Health<=0)throw new IOException("La partida seleccionada ya no es válida.");
            var target=NewPath("recovered");File.Copy(source,target,false);
            using(var hash=SHA256.Create()){var original=hash.ComputeHash(File.ReadAllBytes(source));var copied=hash.ComputeHash(File.ReadAllBytes(target));if(!original.SequenceEqual(copied))throw new IOException("El archivo cambió durante la copia. Conservamos el original.");}
            return target;
        }
        public bool Remember(string path)
        {
            if(!Owns(path)||!PrototypeSaveStore.Load(path,rules,out var state)||state.Health<=0)return false;
            try{Directory.CreateDirectory(Folder);var temporary=Pointer+"."+Guid.NewGuid().ToString("N")+".tmp";File.WriteAllText(temporary,System.IO.Path.GetFileName(path));if(File.Exists(Pointer))File.Replace(temporary,Pointer,null);else File.Move(temporary,Pointer);return true;}catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
        }
    }
}
