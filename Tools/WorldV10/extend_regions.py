from pathlib import Path
import shutil
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
base=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'
shutil.copy2(root/'Tools/WorldV10/CampaignMissionCatalog.cs',base/'WorldV10/CampaignMissionCatalog.cs')
p=base/'WorldV10/WorldV10.cs';s=p.read_text(encoding='utf-8')
s=s.replace('if(p.x>65){int phase=', 'if(p.x>65){var choice=Flow.Session.State.Facts.FirstOrDefault(f=>f!=null&&f.StartsWith("v10:region:"));if(choice!=null&&int.TryParse(choice.Substring(11),out var selected)&&selected>=3&&selected<=5)return selected;int phase=')
needle='public bool Has(string key)'
insert='''public void PrepareAdventure(){Flow.Session.State.Facts.RemoveAll(f=>f!=null&&f.StartsWith("v10:region:"));}
        public bool TravelAdventure(int region)
        {
            if(!Ready||region<3||region>5||CampaignGuidance.Phase(Flow.Session.State)<region){Flow.Session.Say("Este destino se abre al avanzar su capítulo.");return false;}
            var dungeon=UnityEngine.Object.FindAnyObjectByType<DungeonExpedition>();if(dungeon==null||!dungeon.Travel(true))return false;
            PrepareAdventure();Flow.Session.State.Facts.Add("v10:region:"+region);RefreshRegion(true);Persist(RegionTitle+" · conserva el acceso de regreso.");return true;
        }
        public string ForestObjective=>Has("forest:done")?"BOSQUE RECONOCIDO\\nVuelve por el arco del sur para continuar tu aventura.":!Has("forest:tracks")?"EL SENDERO DEL BOSQUE\\nExamina las huellas junto al camino.":!Has("forest:herbs")?"EL SENDERO DEL BOSQUE\\nRecoge las hierbas del claro.":"EL SENDERO DEL BOSQUE\\nExamina el mojón del norte.";
        public Vector3 ForestTarget=>Has("forest:done")?new Vector3(0,0,54):!Has("forest:tracks")?new Vector3(1,0,59):!Has("forest:herbs")?new Vector3(2,0,65):new Vector3(4,0,70);
        '''
s=s.replace(needle,insert+needle)
s=s.replace('if(id=="v10:forest-entry")','if(id=="v10:crypt-entry")return TravelAdventure(3);if(id=="v10:fort-entry")return TravelAdventure(4);if(id=="v10:sanctum-entry")return TravelAdventure(5);\n            if(id=="v10:forest-entry")')
p.write_text(s,encoding='utf-8')
p=base/'Expeditions/DungeonExpedition.cs';s=p.read_text(encoding='utf-8')
s=s.replace('Flow.Director.Encounter.Clear();Flow.Director.Hero.Stop();if(!Flow.Director.Hero.Warp(at.position))return false;','if(enter)WorldV10.Instance?.PrepareAdventure();\n            Flow.Director.Encounter.Clear();Flow.Director.Hero.Stop();if(!Flow.Director.Hero.Warp(at.position))return false;')
p.write_text(s,encoding='utf-8')
p=base/'CampaignMasterV8/CampaignGuidance.cs';s=p.read_text(encoding='utf-8')
s=s.replace('public static string CompactObjective(PrototypeState s)\n        {','public static string CompactObjective(PrototypeState s)\n        {\n            if(WorldV10.Instance?.Region==1)return WorldV10.Instance.ForestObjective;')
s=s.replace('public static Vector3 Target(DemoFlow f)\n        {','public static Vector3 Target(DemoFlow f)\n        {\n            if(f.GetComponent<WorldV10>() is WorldV10 world&&world.Region==1)return world.ForestTarget;')
p.write_text(s,encoding='utf-8')
p=base/'UI/ProductionJournalView.cs';s=p.read_text(encoding='utf-8')
s=s.replace('private int selectedActivity;','private int selectedActivity;private bool showCatalogue;private int catalogueChapter=1,catalogueIndex;')
s=s.replace('showCampaign=true;showActivities=false;','showCampaign=true;showActivities=false;showCatalogue=false;')
s=s.replace('showActivities=true;drawAt=0;','showActivities=true;showCatalogue=false;drawAt=0;')
s=s.replace('for(int i=0;i<entries.Length;i++){int slot=i;', 'ui.Button(root,"Browse chapters","Consultar capítulos I–V",16,342,278,24,()=>{showCatalogue=true;showActivities=false;showCampaign=false;catalogueChapter=catalogueChapter%5+1;catalogueIndex=0;drawAt=0;});\n            for(int i=0;i<entries.Length;i++){int slot=i;')
s=s.replace('()=>{if(showActivities)', '()=>{if(showCatalogue){catalogueIndex=slot;drawAt=0;return;}if(showActivities)')
needle='if(showActivities&&Flow.GetComponent<WorldV10>() is WorldV10 world)'
block='''if(showCatalogue)
            {
                var missions=CampaignMissionCatalog.For(state).Where(m=>m.Chapter==catalogueChapter&&!m.Optional).ToArray();catalogueIndex=Mathf.Clamp(catalogueIndex,0,missions.Length-1);
                for(int i=0;i<entries.Length;i++){entries[i].gameObject.SetActive(i<missions.Length);if(i>=missions.Length)continue;var m=missions[i];entries[i].GetComponentInChildren<TMP_Text>().text=(state.Facts.Contains(m.Completion)?"HECHA · ":"")+m.Title;entries[i].GetComponent<UnityEngine.UI.Image>().sprite=ProductionUiSkin.Art(i==catalogueIndex?"Skin/SelectedSlot":"Skin/Button");}
                var chosen=missions[catalogueIndex];title.text=chosen.Title;status.text="CAPÍTULO "+catalogueChapter+" · "+CampaignMissionCatalog.Status(state,chosen);
                body.text=chosen.Chapter>CampaignGuidance.Phase(state)?"Continúa la campaña actual para descubrir este encargo.":chosen.Description;reward.text=chosen.Reward;context.text="18 encargos de campaña y 5 actividades. Consulta otro capítulo con el botón inferior.";return;
            }
            '''
s=s.replace(needle,block+needle)
p.write_text(s,encoding='utf-8')
print('Prepared catalogue, archived region access, forest guidance and journal browsing applied.')
