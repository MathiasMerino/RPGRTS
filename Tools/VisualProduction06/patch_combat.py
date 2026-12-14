from pathlib import Path
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/UI/ProductionUiSkin.cs');s=p.read_text();s=s.replace('public static Sprite Item(string id)', 'public static Sprite CommandIcon(string command)=>Item(command=="attack"?"training-sword":command=="guard"?"guard":command=="recover"?"ration":command=="technique"?"umbral-shard":command);\n        public static Sprite Head(string race,string cls)=>Art("Portraits/"+race+"_"+cls+"_head");\n        public static Sprite Item(string id)');p.write_text(s)
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/UI/TacticalCommandBadge.cs');s=p.read_text();s=s.replace('private bool hover, selected;', 'private bool hover, selected,colored;')
s=s.replace('badge.icon.sprite=Icon(kind);', 'badge.icon.sprite=Icon(kind);badge.colored=ProductionUiSkin.CommandIcon(kind)!=null;\n            if(badge.colored){rect.sizeDelta=new Vector2(26,26);badge.icon.preserveAspect=true;}')
s=s.replace('caption.offsetMax=new Vector2(-5,caption.offsetMax.y);', '''caption.offsetMax=new Vector2(-5,caption.offsetMax.y);
            if(((RectTransform)parent.transform).rect.height>=50){rect.anchorMin=rect.anchorMax=new Vector2(.5f,1);rect.pivot=new Vector2(.5f,1);rect.anchoredPosition=new Vector2(0,-4);rect.sizeDelta=new Vector2(26,26);caption.offsetMin=new Vector2(3,2);caption.offsetMax=new Vector2(-3,-31);}
            else if(badge.colored)caption.offsetMin=new Vector2(36,caption.offsetMin.y);''')
s=s.replace('button.interactable?new Color(.96f,.78f,.46f)', 'button.interactable?(colored?Color.white:new Color(.96f,.78f,.46f))')
s=s.replace('if(icons.TryGetValue(kind,', 'var art=ProductionUiSkin.CommandIcon(kind);if(art!=null)return art;\n            if(icons.TryGetValue(kind,');p.write_text(s)
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/UI/CoreTacticalHud.cs');s=p.read_text();s=s.replace('private TMP_Text state,notice,techniqueLabel;', 'private TMP_Text state,notice,techniqueLabel,movementSummary;')
# Make space before badges attach so their existing hover behaviour can style the vertical action tiles.
s=s.replace('12+i*124,84,120,38,()=>Execute(id)', '216+i*110,64,104,56,()=>Execute(id)')
s=s.replace('flow.Director.Encounter.ActionResolved+=Record;', '''dock.sizeDelta=new Vector2(900,132);
            state.rectTransform.anchoredPosition=new Vector2(16,-12);state.rectTransform.sizeDelta=new Vector2(182,50);state.alignment=TextAlignmentOptions.MidlineLeft;
            notice.rectTransform.anchoredPosition=new Vector2(216,-8);notice.rectTransform.sizeDelta=new Vector2(532,44);notice.alignment=TextAlignmentOptions.MidlineLeft;
            var logRect=(RectTransform)log.transform;logRect.anchoredPosition=new Vector2(770,-12);logRect.sizeDelta=new Vector2(112,32);
            movementSummary=ui.Text(dock,"Movement and action budget","",16,72,182,48,16);
            DemoWidgets.Fill(DemoWidgets.Rect(dock,"Budget divider",202,12,1,108),new Color(.55f,.45f,.27f,.6f),false);
            foreach(var a in actions){var t=a.GetComponentInChildren<TMP_Text>();t.enableAutoSizing=true;t.fontSizeMin=13;t.fontSizeMax=15;}
            if(gridButton!=null){((RectTransform)gridButton.transform).anchoredPosition=new Vector2(216,44);((RectTransform)disengageButton.transform).anchoredPosition=new Vector2(394,44);gridInstruction.rectTransform.anchoredPosition=new Vector2(552,42);gridInstruction.rectTransform.sizeDelta=new Vector2(330,32);var band=dock.Find("Banda de movimiento") as RectTransform;if(band!=null){band.anchoredPosition=new Vector2(546,45);band.sizeDelta=new Vector2(338,35);}}
            flow.Director.Encounter.ActionResolved+=Record;''')
needle='var last=history.Count==0?'
s=s.replace(needle,'''if(movementSummary!=null){state.text=finished?(won?"VICTORIA":"DERROTA"):activeName+"\\\\n"+health+"/"+profile.Health+" PV · Ronda "+round;movementSummary.text=finished?"Encuentro resuelto":movement.ToString("0.#")+" m disponibles\\\\n"+(action?"Acción disponible":"Acción gastada");}
            '''+needle)
s=s.replace('var art=hostile||classId==null?null:flow.Front.Presentation?.Find(classId)?.Portrait;', 'var art=hostile||classId==null?null:(title==flow.Session.State.Name?ProductionUiSkin.Head(flow.Session.State.RaceId,classId):null)??flow.Front.Presentation?.Find(classId)?.Portrait;')
p.write_text(s)
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/Demo/DemoSettlementPanel.Catalog.cs');s=p.read_text();s=s.replace('preview.sprite=Resources.Load<Sprite>("Aethernia21/BuildingCards/"+id);','preview.sprite=ProductionUiSkin.Art("Buildings/"+id)??Resources.Load<Sprite>("Aethernia21/BuildingCards/"+id);');p.write_text(s)
