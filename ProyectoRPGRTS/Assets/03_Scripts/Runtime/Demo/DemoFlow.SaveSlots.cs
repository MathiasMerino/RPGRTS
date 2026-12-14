using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;
namespace Aethernia
{
    public sealed partial class DemoFlow
    {
        private bool ModernSlots=>GetComponent<WorldV10>()!=null;
        private string UserSaveFolder=>Path.GetFullPath(Path.Combine(Application.persistentDataPath,"AetherniaPrototype"));
        private bool PlayerSlot=>!string.IsNullOrEmpty(SlotPath)&&string.Equals(Path.GetDirectoryName(Path.GetFullPath(SlotPath)),UserSaveFolder,StringComparison.OrdinalIgnoreCase);
        private AdventureSaveSlots LocalSlots=>new AdventureSaveSlots(Path.GetDirectoryName(Path.GetFullPath(SlotPath)),Session.Rules);
        public IReadOnlyList<AdventureSaveEntry> Adventures=>LocalSlots.Entries();
        private void RestoreRememberedSlot(){if(!ModernSlots||!PlayerSlot)return;var remembered=LocalSlots.Remembered();if(remembered!=null)SlotPath=remembered;}
        private void BeginNewAdventureSlot(){if(!ModernSlots||!PlayerSlot)return;SlotPath=LocalSlots.NewPath();Director.SavePathOverride=SlotPath;}
        private void RememberAdventure(){if(ModernSlots&&PlayerSlot)LocalSlots.Remember(SlotPath);}
        public bool SaveAdventure(string target=null)
        {
            if(!ModernSlots||!IsPlaying||Director.IsBusy)return false;
            var slots=LocalSlots;target??=slots.NewPath();
            if(!slots.Owns(target)||!target.EndsWith(".json",StringComparison.OrdinalIgnoreCase))return false;
            string previous=SlotPath,backup=null;
            try{
                if(File.Exists(target)){backup=target+".backup-"+DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");File.Copy(target,backup,false);}
                if(!Director.Save(target))return false;
                SlotPath=target;Director.SavePathOverride=target;RememberAdventure();return true;
            }catch(IOException e){Front.Notify(e.Message);return false;}catch(UnauthorizedAccessException){Front.Notify("No se pudo guardar. El respaldo anterior se conserva.");return false;}
        }
        public bool LoadAdventureCopy(string path)
        {
            if(!ModernSlots||Director.IsBusy)return false;var previous=SlotPath;
            try{SlotPath=LocalSlots.WorkingCopy(path);Director.SavePathOverride=SlotPath;if(Continue(SlotPath))return true;SlotPath=previous;Director.SavePathOverride=previous;return false;}
            catch(IOException e){SlotPath=previous;Director.SavePathOverride=previous;Front.Notify(e.Message);return false;}
            catch(UnauthorizedAccessException){SlotPath=previous;Director.SavePathOverride=previous;Front.Notify("No se pudo crear una copia. La partida original se conserva.");return false;}
        }
    }
}
