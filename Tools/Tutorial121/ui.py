from pathlib import Path
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/Tutorial12/AdventurerGuideView.cs');s=p.read_text(encoding='utf-8-sig')
s=s.replace('TMP_Text heading,body,progress,key;', 'TMP_Text heading,body,progress,key,worldCue,success;UnityEngine.UI.Button pathButton;')
s=s.replace('ui.Surface(keyFrame,new Color(.16f,.13f,.075f,1));', '')
s=s.replace('ui.Button(box,"Follow objective","Seguir",124,137,64,32,guide.FollowObjective);', 'pathButton=ui.Button(box,"Follow objective","Mostrar camino",104,137,124,32,guide.TogglePath);')
s=s.replace('194,137,94,32','234,137,54,32').replace('"Omitir paso"','"Omitir"')
s=s.replace('BuildSettings();foreach', 'worldCue=ui.Text(flow.ExistingHud.transform,"Learning world indicator","↓",0,0,56,60,38,TypographyRole.Heading);worldCue.color=ui.Gold;worldCue.alignment=TextAlignmentOptions.Center;worldCue.raycastTarget=false;worldCue.gameObject.SetActive(false);success=ui.Text(flow.ExistingHud.transform,"Learning success toast","",16,380,346,25,13);success.color=ui.Gold;success.raycastTarget=false;success.gameObject.SetActive(false);\n            BuildSettings();foreach')
s=s.replace('public void Success(){successUntil=', 'public void Success(){success.text="✓ "+(guide.CurrentLesson?.Title??"Acción")+" · completado";successUntil=')
s=s.replace('if(highlight!=null)highlight.gameObject.SetActive(false);}', 'if(highlight!=null)highlight.gameObject.SetActive(false);if(worldCue!=null)worldCue.gameObject.SetActive(false);}')
s=s.replace('heading.text=Time.unscaledTime<successUntil?"ACCIÓN CONFIRMADA":lesson.Title;', 'heading.text=lesson.Title;pathButton.GetComponentInChildren<TMP_Text>().text=guide.TrailEnabled?"Ocultar camino":"Mostrar camino";')
s=s.replace('nextFind=Time.unscaledTime+1', 'nextFind=Time.unscaledTime+.2f')
s=s.replace('if(target!=null&&target.gameObject.activeInHierarchy)', 'if(target!=null&&target.gameObject.activeInHierarchy&&target.interactable)')
s=s.replace('else highlight.gameObject.SetActive(false);\n        }', 'else highlight.gameObject.SetActive(false);\n            DrawWorldTarget(lesson);\n        }')
# Avoid covering middle of construction catalogue; modal inventory remains a bottom strip.
s=s.replace('bool modal=flow.ExistingHud.CompactView.WindowOpen;', 'bool construction=flow.Session.Mode==PrototypeMode.Construction;bool modal=flow.ExistingHud.CompactView.WindowOpen&&!construction;')
s=s.replace('body.text=lesson.Instruction;', 'body.text=lesson.Instruction;if(lesson.Id=="technique")body.text="Usa "+flow.Session.HeroProfile.Combat.TechniqueTitle+" desde tu barra; revisa alcance y foco.";')
start=s.index('        UnityEngine.UI.Button FindControl(');end=s.index('        void Update()',start)
s=s[:start]+'''        UnityEngine.UI.Button FindControl(string control)
        {
            var all=flow.ExistingHud.GetComponentsInChildren<UnityEngine.UI.Button>(true).Where(b=>b.gameObject.activeInHierarchy&&!b.transform.IsChildOf(box)&&!b.transform.IsChildOf(settings.transform));
            UnityEngine.UI.Button Named(string name)=>all.FirstOrDefault(b=>b.name==name);
            var bag=flow.GetComponent<ProgressionInventoryView>();var kingdom=flow.GetComponent<KingdomPanel>();
            if(control=="ration")return bag!=null&&bag.SelectedId=="ration"&&bag.Controls.TryGetValue("use",out var use)?use:Named("Select ration")??Named("page-inventory");
            if(control=="workers")return kingdom!=null&&kingdom.ContextControls.TryGetValue("assign",out var assign)?assign:null;
            if(control=="equip"&&bag!=null)return bag.Controls.TryGetValue(string.IsNullOrEmpty(flow.Session.State.Weapon)?"equip":"unequip",out var equip)?equip:null;
            if(control=="build-category")return Named("Category "+(flow.Session.State.Buildings.Any(b=>b.Id=="townhall")?"farm":"townhall"));
            if(control=="blueprint")return Named("Build "+(flow.Session.State.Buildings.Any(b=>b.Id=="townhall")?"farm":"townhall"));
            string native=control switch{"attack"=>"CORE attack","guard"=>"CORE guard","move-grid"=>"CORE approach","end-turn"=>"CORE end","technique"=>"CORE technique","recover"=>"CORE recover","build"=>"Manage camp",_=>null};
            if(native!=null)return Named(native);
            if(control=="unit-select"){var actor=all.Where(b=>b.name.StartsWith("CORE Actor ")).FirstOrDefault(b=>b.GetComponentsInChildren<TMP_Text>().Any(t=>t.text.Contains(flow.Session.State.Name)));return actor;}
            if(control=="enemy-select")return all.FirstOrDefault(b=>b.name.StartsWith("CORE Actor ")&&!b.GetComponentsInChildren<TMP_Text>().Any(t=>t.text.Contains(flow.Session.State.Name)));
            string term=control switch{"inventory"=>"Inventario","journal"=>"Registro","map"=>"Mapa","party"=>"Compañeros","rts-select"=>"Todo el grupo","formation"=>"Compacta","bonus"=>"Auxiliar",_=>""};
            if(term.Length==0)return null;return all.FirstOrDefault(b=>(b.GetComponentInChildren<TMP_Text>()?.text??b.GetComponentInChildren<UnityEngine.UI.Text>()?.text??"").IndexOf(term,StringComparison.OrdinalIgnoreCase)>=0);
        }
        void DrawWorldTarget(TutorialLesson lesson)
        {
            Vector3? point=null;
            if(lesson.Control=="building-select"&&guide.ProducerIndex>=0&&flow.Director.Construction.TryGetPlacedBounds(guide.ProducerIndex,out var bounds))point=bounds.center+Vector3.up*(bounds.extents.y+.5f);
            if(lesson.Control=="enemy-select"&&flow.Director.Encounter.Enemy!=null)point=flow.Director.Encounter.EnemyPosition+Vector3.up*2;
            if(lesson.Control=="unit-select")point=flow.Director.Hero.transform.position+Vector3.up*2;
            if(lesson.Control=="interact")point=CampaignGuidance.Target(flow)+Vector3.up*2;
            if(!point.HasValue||Camera.main==null){worldCue.gameObject.SetActive(false);return;}
            var screen=Camera.main.WorldToScreenPoint(point.Value);worldCue.gameObject.SetActive(screen.z>0&&screen.x>0&&screen.x<Screen.width&&screen.y>0&&screen.y<Screen.height);
            var parent=(RectTransform)worldCue.transform.parent;RectTransformUtility.ScreenPointToLocalPointInRectangle(parent,screen,null,out var local);var rt=worldCue.rectTransform;rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(.5f,.5f);rt.anchoredPosition=local+Vector2.up*(12+5*Mathf.Sin(Time.unscaledTime*3));
        }
''' +s[end:]
s=s.replace('void Update(){if(settings', 'void Update(){if(success!=null)success.gameObject.SetActive(Time.unscaledTime<successUntil);if(settings')
p.write_text(s,encoding='utf-8')
