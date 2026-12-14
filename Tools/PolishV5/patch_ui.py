from pathlib import Path
r=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime')
p=r/'WorldExpansion03/RegionalMiniMap.cs';s=p.read_text(encoding='utf8').replace('new Vector2(168,134)','new Vector2(244,206)').replace('new Vector2(10,-107)','new Vector2(12,-177)').replace('new Vector2(148,21)','new Vector2(220,23)').replace('caption.fontSize=14','caption.fontSize=16').replace('"N · ALDEA",10,7,148,20,12','"N · ALDEA",12,9,220,22,15').replace('view.label.fontSize=12','view.label.fontSize=15').replace('"Local orientation",12,32,144,70','"Local orientation",12,38,220,132')
s=s.replace('view.landmarks=Object.FindObjectsByType<InteractionPoint>();','''for(int n=1;n<5;n++){DemoWidgets.Fill(DemoWidgets.Rect(view.map,"Map grid X "+n,n*44,0,1,132),new Color(.22f,.25f,.18f,.5f),false);DemoWidgets.Fill(DemoWidgets.Rect(view.map,"Map grid Z "+n,0,n*26.4f,220,1),new Color(.22f,.25f,.18f,.5f),false);}
            view.landmarks=Object.FindObjectsByType<InteractionPoint>();''')
s=s.replace('i,4,new Color','i,6,new Color').replace('"Current objective",7','"Current objective",10').replace('"You are here",6','"You are here",9')
s=s.replace('new Vector2(x*144,-(1-z)*70)','new Vector2(Mathf.Lerp(6,map.rect.width-6,x),-Mathf.Lerp(map.rect.height-6,6,z))')
p.write_text(s,encoding='utf8')
p=r/'Demo/UxExperienceView.cs';s=p.read_text(encoding='utf8').replace('private RectTransform header,dock;','private RectTransform header,dock,portraitFrame,statusSurface;')
s=s.replace('ui.Surface(surfaceRect,new Color','statusSurface=surfaceRect;ui.Surface(surfaceRect,new Color')
s=s.replace('var frame=DemoWidgets.Rect(header,"Marco del retrato",-1,3,46,46);','var frame=DemoWidgets.Rect(header,"Marco del retrato",-1,3,46,46);portraitFrame=frame;')
s=s.replace('var portraitPadding=showClassPortrait?55:0;','''var hasCleanPortrait=false;
            foreach(var entry in Flow.Front.Catalog.RacialVariants)if(entry.ClassId==session.State.ClassId&&entry.RaceId==session.State.RaceId&&entry.PortraitArt!=null)hasCleanPortrait=true;
            if(portraitFrame!=null)portraitFrame.gameObject.SetActive(showClassPortrait&&hasCleanPortrait);
            if(statusSurface!=null)statusSurface.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,showClassPortrait&&hasCleanPortrait?414:366);
            var portraitPadding=showClassPortrait&&hasCleanPortrait?55:0;''')
p.write_text(s,encoding='utf8')
p=r/'UI/ProgressionPanelView.cs';s=p.read_text(encoding='utf8');s=s.replace('private Button impact,discipline;','private Button impact,discipline;private TMP_Text experience;private bool cleanSheet;')
s=s.replace('panel.SetActive(false);','''cleanSheet=Flow.Session.Chapter01!=null;
            if(cleanSheet)
            {
                root.anchoredPosition=new Vector2(24,-74);root.sizeDelta=new Vector2(852,348);
                void Box(RectTransform rect,float x,float y,float w,float h){rect.anchoredPosition=new Vector2(x,-y);rect.sizeDelta=new Vector2(w,h);}
                Box(heading.rectTransform,18,10,390,32);
                experience=ui.Text(root,"Experience and points","",438,14,392,28,18);experience.color=ui.Gold;
                Box(stats.rectTransform,18,66,390,84);Box(technique.rectTransform,18,166,390,74);
                Box(equipment.rectTransform,18,264,390,68);
                Box((RectTransform)impact.transform,438,64,190,44);Box((RectTransform)discipline.transform,640,64,190,44);
                Box(choices.rectTransform,438,126,392,186);
                DemoWidgets.Fill(DemoWidgets.Rect(root,"Character column divider",420,62,1,268),new Color(.4f,.32f,.19f,.6f),false);
                foreach(var text in new[]{stats,technique,equipment,choices}){text.fontSize=18;text.enableAutoSizing=true;text.fontSizeMin=16;text.fontSizeMax=18;}
            }
            panel.SetActive(false);''',1)
needle='Refresh(impact,"Impacto","impact");Refresh(discipline,"Disciplina","discipline");'
s=s.replace(needle,'''if(cleanSheet)
            {
                view.Reference.gameObject.SetActive(false);
                heading.text=profile.Title+" · Nivel "+s.HeroLevel;
                experience.text="XP "+s.Experience+" / "+next+"     "+ProgressionOperations.AvailablePoints(s)+" puntos";
                stats.text="PV  "+s.Health+" / "+profile.Health+"\\nDaño  "+HeroActionRules.AttackDamage(profile,HeroActionRules.WeaponBonus(s,config.Items))+"     Defensa  "+(bonus.Defense+EquipmentOperations.ArmourBonus(s,config.Items))+"\\n"+title+"  "+a[main]+"     Ataque  +"+bonus.Accuracy;
                technique.text=bonus.TechniqueTitle+" · "+(bonus.TechniqueUnlocked?"Disponible":"Nivel 2")+"\\nFoco "+bonus.TechniqueCost+"/"+bonus.FocusCapacity+" · Alcance "+bonus.TechniqueRange.ToString("0.#")+" m\\nRPG: acción · RTS: 3 s";
                choices.text="IMPACTO\\n+2 daño de técnica por rango.\\n\\nDISCIPLINA\\n+2 PV y +1 guardia por rango.\\n\\n1 punto por rango · requiere el anterior.\\nMáximo "+ProgressionOperations.MaximumSkillRankFor(s,config)+" rangos.";
            }
            '''+needle)
p.write_text(s,encoding='utf8')
print('Minimap enlarged; clean character sheet and portrait gating applied')
