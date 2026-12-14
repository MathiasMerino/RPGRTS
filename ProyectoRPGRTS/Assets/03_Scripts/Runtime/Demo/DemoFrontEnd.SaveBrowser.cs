using System;using System.Linq;using TMPro;using UnityEngine;using UnityEngine.UI;
namespace Aethernia
{
    public sealed partial class DemoFrontEnd
    {
        private readonly Button[] saveRows=new Button[6];private readonly UnityEngine.UI.Image[] saveFaces=new UnityEngine.UI.Image[6];private TMP_Text savePage,saveHint;
        private bool savingAdventure;private TMP_Text saveHeading;private int savePageIndex;private AdventureSaveEntry[] adventures=Array.Empty<AdventureSaveEntry>();
        private void BuildSaveBrowser()
        {
            var page=Panel(DemoScreen.Saves,"Adventure saves");var card=DemoWidgets.Rect(page,"Saved adventures frame",140,52,1000,616);
            var frame=DemoWidgets.Stretch(card,"Save archive metalwork").gameObject.AddComponent<FantasyOrnamentGraphic>();frame.raycastTarget=false;
            saveHeading=ui.Text(card,"Saved adventures title","TUS AVENTURAS",32,24,900,44,30,TypographyRole.Heading);saveHeading.color=ui.Gold;
            saveHint=ui.Text(card,"Archive guidance","Los respaldos se abrirán como una copia nueva. Tus archivos anteriores se conservan.",32,75,936,32,17);
            for(int i=0;i<saveRows.Length;i++)
            {
                int index=i;saveRows[i]=ui.Button(card,"Saved adventure "+i,"",32,120+i*65,936,57,()=>SelectAdventure(index));
                saveFaces[i]=ProductionUiSkin.Icon(saveRows[i].transform,"Saved portrait",null,8,4,48);
                var text=saveRows[i].GetComponentInChildren<TMP_Text>();text.rectTransform.offsetMin=new Vector2(74,3);text.rectTransform.offsetMax=new Vector2(-12,-3);text.alignment=TextAlignmentOptions.MidlineLeft;text.fontSize=19;text.enableAutoSizing=true;text.fontSizeMin=14;text.fontSizeMax=19;
            }
            Add(card,"saves-new","Nueva ranura",32,76,240,()=>Confirm("¿Guardar en una nueva ranura?",()=>FinishSave(null)));
            Add(card,"saves-back","Volver",32,544,240,()=>{if(Flow.IsPlaying)ShowPause();else ShowMain();});
            Add(card,"saves-previous","Anterior",550,544,192,()=>{savePageIndex=Math.Max(0,savePageIndex-1);RefreshSaves();});
            Add(card,"saves-next","Siguiente",756,544,212,()=>{savePageIndex++;RefreshSaves();});savePage=ui.Text(card,"Save page","",290,552,244,30,17);savePage.alignment=TextAlignmentOptions.Center;
        }
        public void ShowSaveBrowser(){OpenSaveBrowser(false);}
        public void ShowSaveWriter(){OpenSaveBrowser(true);}
        private void OpenSaveBrowser(bool writing)
        {
            if(!Refinement11){Flow.Continue();return;}savingAdventure=writing;if(Flow.Director.IsBusy){Notify("Termina el encuentro antes de cambiar de aventura.");return;}
            if(Flow.IsPlaying&&!Flow.Session.Paused)Flow.Pause();savePageIndex=0;adventures=Flow.Adventures.ToArray();RefreshSaves();Show(DemoScreen.Saves);
        }
        private static string RaceTitle(string id)=>id=="elf"?"Elfo":id=="dwarf"?"Enano":id=="orc"?"Orco":"Humano";
        private void RefreshSaves()
        {
            int pages=Math.Max(1,(adventures.Length+5)/6);savePageIndex=Math.Clamp(savePageIndex,0,pages-1);savePage.text=(savePageIndex+1)+" / "+pages;
            Controls["saves-previous"].interactable=savePageIndex>0;Controls["saves-next"].interactable=savePageIndex<pages-1;
            saveHeading.text=savingAdventure?"GUARDAR AVENTURA":"CARGAR AVENTURA";Controls["saves-new"].gameObject.SetActive(savingAdventure);saveHint.gameObject.SetActive(!savingAdventure);saveHint.text=adventures.Length==0?"No hay partidas compatibles en esta carpeta.":"Los respaldos se abrirán como una copia nueva. Tus archivos anteriores se conservan.";
            for(int i=0;i<saveRows.Length;i++)
            {
                int at=savePageIndex*6+i;bool exists=at<adventures.Length;saveRows[i].gameObject.SetActive(exists);if(!exists)continue;var entry=adventures[at];saveRows[i].interactable=!savingAdventure||!entry.Backup;
                saveRows[i].GetComponentInChildren<TMP_Text>().text=entry.Name+" · "+RaceTitle(entry.RaceId)+" · "+Flow.Session.Rules.Find(entry.ClassId).Title+" · Nivel "+entry.Level+" · Capítulo "+entry.Chapter+"\n"+entry.Modified.ToLocalTime().ToString("dd/MM/yyyy HH:mm")+(entry.Backup?" · Respaldo":" · "+System.IO.Path.GetFileNameWithoutExtension(entry.Path));
                saveFaces[i].sprite=ProductionUiSkin.Head(entry.RaceId,entry.ClassId);saveFaces[i].enabled=saveFaces[i].sprite!=null;
            }
        }
        private void FinishSave(string path){if(Flow.SaveAdventure(path)){Notify("Partida guardada.");ShowPause();}else Notify("No se pudo guardar; la sesión permanece intacta.");}
        private void SelectAdventure(int index)
        {
            int at=savePageIndex*6+index;if(at>=adventures.Length)return;var entry=adventures[at];
            if(savingAdventure){Confirm("¿Sobrescribir la ranura de "+entry.Name+", nivel "+entry.Level+"?\nSe conservará una copia de respaldo.",()=>FinishSave(entry.Path));return;}
            void Load(){if(!Flow.LoadAdventureCopy(entry.Path))Notify("No se pudo abrir la copia. La partida anterior sigue intacta.");}
            if(Flow.IsPlaying)Confirm("¿Cargar a "+entry.Name+", nivel "+entry.Level+"?\nSe conserva el archivo elegido. El progreso actual sin guardar no se incluirá.",Load);else Load();
        }
    }
}
