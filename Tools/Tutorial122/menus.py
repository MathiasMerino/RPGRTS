from pathlib import Path
b=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime')
p=b/'Tutorial12/AdventurerGuideView.cs';s=p.read_text(encoding='utf-8-sig');s=s.replace('control=="supplies-open"?"prepare":"recruit"','control=="supplies-open"?"expedition":"recruitment"').replace('return kingdom!=null&&kingdom.Controls.TryGetValue("contracts",out var contracts)?contracts:null;','return Named("Building economy");');p.write_text(s,encoding='utf-8')
p=b/'World/AdventureSaveSlots.cs';s=p.read_text(encoding='utf-8-sig').replace('public int Level;','public int Level,Chapter;').replace('Level=state.HeroLevel,Modified','Level=state.HeroLevel,Chapter=CampaignGuidance.Phase(state),Modified');p.write_text(s,encoding='utf-8')
p=b/'Demo/DemoFlow.SaveSlots.cs';s=p.read_text(encoding='utf-8-sig');at=s.index('        public bool LoadAdventureCopy');s=s[:at]+'''        public bool SaveAdventure(string target=null)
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
''' + s[at:];p.write_text(s,encoding='utf-8')
p=b/'Demo/DemoFrontEnd.SaveBrowser.cs';s=p.read_text(encoding='utf-8-sig').replace('private int savePageIndex;','private bool savingAdventure;private TMP_Text saveHeading;private int savePageIndex;');s=s.replace('ui.Text(card,"Saved adventures title",','saveHeading=ui.Text(card,"Saved adventures title",').replace(').color=ui.Gold;',');saveHeading.color=ui.Gold;',1)
s=s.replace('            Add(card,"saves-back"','            Add(card,"saves-new","Nueva ranura",32,76,240,()=>Confirm("¿Guardar en una nueva ranura?",()=>FinishSave(null)));\n            Add(card,"saves-back"',1)
s=s.replace('public void ShowSaveBrowser()\n        {','public void ShowSaveBrowser(){OpenSaveBrowser(false);}\n        public void ShowSaveWriter(){OpenSaveBrowser(true);}\n        private void OpenSaveBrowser(bool writing)\n        {').replace('if(!Refinement11){Flow.Continue();return;}','if(!Refinement11){Flow.Continue();return;}savingAdventure=writing;')
s=s.replace('saveHint.text=adventures.Length==0?', 'saveHeading.text=savingAdventure?"GUARDAR AVENTURA":"CARGAR AVENTURA";Controls["saves-new"].gameObject.SetActive(savingAdventure);saveHint.gameObject.SetActive(!savingAdventure);saveHint.text=adventures.Length==0?')
s=s.replace('bool exists=at<adventures.Length;', 'bool exists=at<adventures.Length;').replace('var entry=adventures[at];\n                saveRows','var entry=adventures[at];saveRows[i].interactable=!savingAdventure||!entry.Backup;\n                saveRows')
s=s.replace('" · Nivel "+entry.Level+"\\n"','" · Nivel "+entry.Level+" · Capítulo "+entry.Chapter+"\\n"').replace('+(entry.Backup?" · Respaldo":" · Aventura");','+(entry.Backup?" · Respaldo":" · "+System.IO.Path.GetFileNameWithoutExtension(entry.Path));')
s=s.replace('            void Load(){','            if(savingAdventure){Confirm("¿Sobrescribir la ranura de "+entry.Name+", nivel "+entry.Level+"?\\nSe conservará una copia de respaldo.",()=>FinishSave(entry.Path));return;}\n            void Load(){')
s=s.replace('        private void SelectAdventure','        private void FinishSave(string path){if(Flow.SaveAdventure(path)){Notify("Partida guardada.");ShowPause();}else Notify("No se pudo guardar; la sesión permanece intacta.");}\n        private void SelectAdventure');p.write_text(s,encoding='utf-8')
p=b/'Demo/DemoFrontEnd.Refinement11.cs';s=p.read_text(encoding='utf-8-sig');s=s.replace('()=>Notify(Flow.Director.Save(Flow.SlotPath)?"Partida guardada.":"No puedes guardar durante este encuentro.")','ShowSaveWriter');p.write_text(s,encoding='utf-8')
p=b/'Interaction/WorldExploration.cs';s=p.read_text(encoding='utf-8-sig');needle='            Flow.ExistingHud.ClosePanels(); Flow.Director.Hero.Stop(); speaker = point; confirm = callback;';s=s.replace(needle,'            ResetDialogueLayout();\n'+needle)
at=s.index('        private bool? Interact(')
s=s[:at]+'''        private static void Place(RectTransform rect,float x,float y,float width,float height){rect.anchoredPosition=new Vector2(x,-y);rect.sizeDelta=new Vector2(width,height);}
        private void ResetDialogueLayout(){dialogue.sizeDelta=new Vector2(650,288);Place(title.rectTransform,120,18,510,36);Place(body.rectTransform,120,62,510,152);body.gameObject.SetActive(true);portrait.gameObject.SetActive(true);if(neutralPortrait!=null)neutralPortrait.gameObject.SetActive(true);Place((RectTransform)ConfirmButton.transform,120,230,300,40);Place((RectTransform)AlternativeButton.transform,288,230,166,40);}
        internal bool ShowConvoyChoice(InteractionPoint point,Action aid,Action keep)
        {
            if(!Show(point,"LOS SUMINISTROS DEL CONVOY","Elige el destino de la carga recuperada. La decisión se guardará una sola vez.","AYUDAR A TODOS",aid,"","GUARDAR PARTE",keep))return false;
            dialogue.sizeDelta=new Vector2(740,408);Place(title.rectTransform,24,20,692,42);Place(body.rectTransform,24,72,692,60);portrait.gameObject.SetActive(false);if(neutralPortrait!=null)neutralPortrait.gameObject.SetActive(false);
            Place((RectTransform)ConfirmButton.transform,24,146,334,172);Place((RectTransform)AlternativeButton.transform,382,146,334,172);Place((RectTransform)CloseButton.transform,24,346,692,42);
            void Card(Button button,string text){var t=button.GetComponentInChildren<TMP_Text>();t.text=text;t.fontSize=20;t.enableAutoSizing=true;t.fontSizeMin=16;t.fontSizeMax=20;t.alignment=TextAlignmentOptions.Center;}
            Card(ConfirmButton,"AYUDAR A TODOS\\n\\n20 oro · 10 madera · 8 alimento\\n+4 reputación\\n1 fragmento");Card(AlternativeButton,"GUARDAR PARTE\\n\\n30 oro · 12 madera · 2 alimento\\n−2 reputación\\n1 fragmento");return true;
        }
''' +s[at:];p.write_text(s,encoding='utf-8')
p=b/'WorldExpansion03/WorldExpansionChapter.cs';s=p.read_text(encoding='utf-8-sig');a=s.index('world.Show(point,"Los suministros del convoy",');z=s.index(';',a);s=s[:a]+'''world.ShowConvoyChoice(point,
                    ()=>Apply(()=>WorldCampaignOperations.ChooseConvoy(State,flow.Session.Settlement,"aid"),WorldCampaignOperations.ConvoyClaimed),
                    ()=>Apply(()=>WorldCampaignOperations.ChooseConvoy(State,flow.Session.Settlement,"keep"),WorldCampaignOperations.ConvoyClaimed))'''+s[z:];p.write_text(s,encoding='utf-8')

