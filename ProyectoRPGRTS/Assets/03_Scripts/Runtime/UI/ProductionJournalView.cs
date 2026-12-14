using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
namespace Aethernia
{
    // Reads existing chapter facts; selection never changes mission progress.
    public sealed class ProductionJournalView:MonoBehaviour
    {
        public DemoFlow Flow;private GameObject panel;private TMP_Text title,status,body,reward,context;private bool showCampaign,showActivities;private int selectedActivity;private bool showCatalogue;private int catalogueChapter=1,catalogueIndex;private int lastPhase;
        private readonly UnityEngine.UI.Button[] entries=new UnityEngine.UI.Button[6];
        private Chapter01Log.Mission selected;private PrototypeState previous;private float drawAt;
        public string SelectedMission=>selected?.Id;
        public void SelectMission(string id){showCampaign=false;showActivities=false;showCatalogue=false;selected=Chapter01Log.For(Flow.Session.State).FirstOrDefault(m=>m.Id==id);drawAt=0;}
        private void Start()
        {
            if(Flow.Session.Chapter01==null)return;var ui=Flow.Front.CreateWidgets();var root=DemoWidgets.Rect(Flow.ExistingHud.CompactView.Window.transform,"Chapter journal",20,72,860,378);panel=root.gameObject;ui.Surface(root,new Color(.07f,.08f,.08f));
            ui.Button(root,"Current campaign","Campaña",16,12,134,30,()=>{showCampaign=true;showActivities=false;showCatalogue=false;drawAt=0;});
            ui.Button(root,"Regional activities","Actividades",158,12,136,30,()=>{showActivities=true;showCatalogue=false;drawAt=0;});
            var browse=ui.Button(root,"Browse chapters","Consultar capítulos I–V",16,342,278,24,()=>{showCatalogue=true;showActivities=false;showCampaign=false;catalogueChapter=catalogueChapter%5+1;catalogueIndex=0;drawAt=0;});var browseText=browse.GetComponentInChildren<TMP_Text>();browseText.fontSize=15;browseText.enableAutoSizing=true;browseText.fontSizeMin=12;browseText.fontSizeMax=15;
            for(int i=0;i<entries.Length;i++){int slot=i;var b=ui.Button(root,"Journal mission "+i,"",16,48+i*48,278,42,()=>{if(showCatalogue){catalogueIndex=slot;drawAt=0;return;}if(showActivities){selectedActivity=slot;drawAt=0;return;}var list=Chapter01Log.For(Flow.Session.State);if(slot<list.Length)selected=list[slot];showCampaign=false;drawAt=0;});entries[i]=b;var t=b.GetComponentInChildren<TMP_Text>();t.fontSize=16;t.enableAutoSizing=true;t.fontSizeMin=13;t.fontSizeMax=16;t.alignment=TextAlignmentOptions.MidlineLeft;}
            DemoWidgets.Fill(DemoWidgets.Rect(root,"Journal divider",310,16,1,346),new Color(.55f,.45f,.27f,.6f),false);
            title=ui.Text(root,"Mission heading","",330,14,510,52,22,TypographyRole.Heading);title.color=ProductionUiSkin.Gold;title.enableAutoSizing=true;title.fontSizeMin=18;title.fontSizeMax=22;
            status=ui.Text(root,"Mission status","",330,70,510,24,16);status.color=ProductionUiSkin.Muted;
            body=ui.Text(root,"Mission objectives","",330,108,510,181,17);body.enableAutoSizing=true;body.fontSizeMin=14;body.fontSizeMax=17;
            reward=ui.Text(root,"Mission reward","",330,300,510,24,16);reward.color=ProductionUiSkin.Gold;
            context=ui.Text(root,"Campaign context","",330,332,510,34,14);context.color=ProductionUiSkin.Muted;context.enableAutoSizing=true;context.fontSizeMin=12;context.fontSizeMax=14;panel.SetActive(false);
        }
        private void LateUpdate()
        {
            if(panel==null)return;var view=Flow.ExistingHud.CompactView;
            bool visible=Flow.IsPlaying&&Flow.Session.Mode==PrototypeMode.Exploration&&view.WindowOpen&&Flow.ExistingHud.ActivePage==ExplorationPage.Overview;panel.SetActive(visible);if(!visible)return;
            view.Body.gameObject.SetActive(false);if(Time.unscaledTime<drawAt)return;drawAt=Time.unscaledTime+.15f;
            var state=Flow.Session.State;var list=Chapter01Log.For(state);
            int phase=CampaignGuidance.Phase(state);if(state!=previous||phase!=lastPhase){previous=state;lastPhase=phase;selected=null;showCampaign=Chapter01Log.Current(state)==null;}
            selected??=Chapter01Log.Current(state)??list.Last();
            if(showCatalogue)
            {
                var missions=CampaignMissionCatalog.For(state).Where(m=>m.Chapter==catalogueChapter&&!m.Optional).ToArray();catalogueIndex=Mathf.Clamp(catalogueIndex,0,missions.Length-1);
                for(int i=0;i<entries.Length;i++){entries[i].gameObject.SetActive(i<missions.Length);if(i>=missions.Length)continue;var m=missions[i];entries[i].GetComponentInChildren<TMP_Text>().text=(state.Facts.Contains(m.Completion)?"HECHA · ":"")+m.Title;entries[i].GetComponent<UnityEngine.UI.Image>().sprite=ProductionUiSkin.Art(i==catalogueIndex?"Skin/SelectedSlot":"Skin/Button");}
                var chosen=missions[catalogueIndex];title.text=chosen.Title;status.text="CAPÍTULO "+catalogueChapter+" · "+CampaignMissionCatalog.Status(state,chosen);
                body.text=chosen.Chapter>CampaignGuidance.Phase(state)?"Continúa la campaña actual para descubrir este encargo.":chosen.Description;reward.text=chosen.Reward;context.text="18 encargos de campaña y 5 actividades. Consulta otro capítulo con el botón inferior.";return;
            }
            if(showActivities&&Flow.GetComponent<WorldV10>() is WorldV10 world)
            {
                var activities=WorldV10.Activities;selectedActivity=Mathf.Clamp(selectedActivity,0,activities.Length-1);
                for(int i=0;i<entries.Length;i++){entries[i].gameObject.SetActive(i<activities.Length);if(i>=activities.Length)continue;var a=activities[i];var t=entries[i].GetComponentInChildren<TMP_Text>();t.text=(world.Has(a.Key+":done")?"HECHA · ":"")+a.Title;t.color=ProductionUiSkin.Text;entries[i].GetComponent<UnityEngine.UI.Image>().sprite=ProductionUiSkin.Art(i==selectedActivity?"Skin/SelectedSlot":"Skin/Button");}
                var chosen=activities[selectedActivity];title.text=chosen.Title;status.text="CAPÍTULO "+chosen.Chapter+" · "+(world.Has(chosen.Key+":done")?"COMPLETADA":"ACTIVIDAD OPCIONAL");
                body.text=chosen.Description;reward.text=chosen.Reward;context.text="Progreso y recompensas únicos, conservados en tu partida.";return;
            }
            for(int i=0;i<entries.Length;i++){var b=entries[i];b.gameObject.SetActive(i<list.Length);if(i>=list.Length)continue;var m=list[i];var s=Chapter01Log.Status(state,m);var t=b.GetComponentInChildren<TMP_Text>();t.text=(s==ChapterMissionStatus.Completed?"HECHA · ":s==ChapterMissionStatus.Locked?"":"ACTIVA · ")+m.Title;t.color=s==ChapterMissionStatus.Locked?ProductionUiSkin.Muted:ProductionUiSkin.Text;var image=b.GetComponent<UnityEngine.UI.Image>();image.sprite=ProductionUiSkin.Art(!showCampaign&&m==selected?"Skin/SelectedSlot":"Skin/Button");}
            if(showCampaign){title.text=CampaignGuidance.ChapterTitle(state);status.text=CampaignGuidance.Active(state)?"SIGUIENTE OBJETIVO":"ARCO COMPLETADO";body.text=CampaignGuidance.Objective(state);reward.text="Progreso conservado con tu partida";context.text="Sigue el marcador. Misiones anteriores a la izquierda.";return;}
            var stage=Chapter01Log.Status(state,selected);title.text=selected.Title;status.text=StatusTitle(stage)+" · "+selected.Objectives.Count(o=>state.Facts.Contains(o.Key))+" / "+selected.Objectives.Length+" objetivos";
            var text=new StringBuilder(selected.Description).Append("\n\n");
            // Future chapters remain collapsed; do not disclose every unreached objective.
            if(stage==ChapterMissionStatus.Locked)text.Append("Completa el encargo anterior para acceder a esta etapa.");
            else foreach(var objective in selected.Objectives){bool done=state.Facts.Contains(objective.Key);text.Append(done?"HECHO · ":"· ").AppendLine(objective.Text);}
            body.text=text.ToString();reward.text=selected.Experience>0?"Recompensa · "+selected.Experience+" XP":"Carta de fundación y suministros";
            if(state.Kingdom!=null&&(state.Kingdom.WorkActive||state.Kingdom.WorkCompleted>0))context.text="Suministros · "+KingdomManagementOperations.WorkStatus(state);
            else context.text=Chapter01Log.Current(state)==null?"Capítulo completado · "+(KingdomOperations.Enabled(state)?CampaignGuidance.CompactObjective(state):"El molino vuelve a abastecer el paso."):"El progreso se conserva con tu partida.";
        }
        private static string StatusTitle(ChapterMissionStatus status)=>status==ChapterMissionStatus.Completed?"COMPLETADA":status==ChapterMissionStatus.Locked?"BLOQUEADA":status==ChapterMissionStatus.Failed?"REINTENTO DISPONIBLE":status==ChapterMissionStatus.Active?"EN CURSO":"DISPONIBLE";
        private void OnDisable(){if(Flow!=null&&Flow.ExistingHud!=null&&Flow.ExistingHud.CompactView!=null)Flow.ExistingHud.CompactView.Body.gameObject.SetActive(true);}
    }
}