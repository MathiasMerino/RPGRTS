from pathlib import Path
p=Path('Docs/AI_STATE.md');s=p.read_text(encoding='utf-8-sig');s=s.replace('# AI_STATE — V12.1 / Alfa0.5.1R2 candidata técnica','# AI_STATE — V12.2 en desarrollo / entrega estable V12.1');s=s.replace('Siguiente:revisiónhumana deestacandidata ycorrecciones comprobadas; no reiniciar ni producir macrofase nueva.','V12.2: nueva secuencia Granja/Taller/Mina/Cuartel/Tarek; tutorial contextual y ESC central implementados, validación pendiente.\nCuadrícula: reproducidas36 líneas ocultas por DiscoverLegacy; excluir LineRenderer, sin eliminar colisiones.\nCompañeros: observar panel real IsOpen y evento de apertura; no inferir por botón de reagrupar.\nReanudar Tools/Tutorial122; respaldos en LocalBackups; saves actuales protegidos Logs/Tutorial122/protected-inputs.json.\nSiguiente: compilar bloque V12.2, validar UI/input real, guardado/convoy/navegación, nueva build separada.');p.write_text(s,encoding='utf-8')
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/Tutorial12/AdventurerGuideView.cs');s=p.read_text(encoding='utf-8-sig');s=s.replace('            DrawWorldTarget(lesson);','')
s=s.replace('Named("Category "+(flow.Session.State.Buildings.Any(b=>b.Id=="townhall")?"farm":"townhall"))','Named("Category "+Tutorial122Context.Category(Tutorial122Context.NeededBuilding(flow)??(flow.Session.State.Buildings.Any(b=>b.Id=="townhall")?"farm":"townhall")))')
s=s.replace('Named("Build "+(flow.Session.State.Buildings.Any(b=>b.Id=="townhall")?"farm":"townhall"))','Named("Build "+(Tutorial122Context.NeededBuilding(flow)??(flow.Session.State.Buildings.Any(b=>b.Id=="townhall")?"farm":"townhall")))')
s=s.replace('            if(control=="equip"', '''            if(control=="supplies-confirm")return kingdom?.PreparationConfirm;
            if(control=="supplies-open"||control=="recruitment")return kingdom!=null&&kingdom.ContextControls.TryGetValue(control=="supplies-open"?"prepare":"recruit",out var contextual)?contextual:null;
            if(control=="contracts")return kingdom!=null&&kingdom.Controls.TryGetValue("contracts",out var contracts)?contracts:null;
            if(control=="companion-toggle"){var party=flow.GetComponent<ExpeditionPanel>();int i=flow.Session.State.Companions.FindIndex(c=>c.SpecialId==KingdomOperations.CompanionId);return party!=null&&party.Controls.TryGetValue("toggle-party-"+i,out var toggle)?toggle:null;}
            if(control=="equip"''')
a=s.index('        void DrawWorldTarget(');b=s.index('        void Update()',a)
s=s[:a]+'''        public void DrawWorldTarget(TutorialLesson lesson)
        {
            bool active=flow.IsPlaying&&guide.TrailEnabled&&!flow.Session.Paused&&!flow.Session.WorldUiOpen&&flow.Front.Screen==DemoScreen.None;
            Vector3 point=CampaignGuidance.Target(flow)+Vector3.up*2;
            int index=Tutorial122Context.BuildingIndex(flow);
            if(index>=0&&flow.Director.Construction.TryGetPlacedBounds(index,out var bounds))point=bounds.center+Vector3.up*(bounds.extents.y+.65f);
            if(lesson?.Control=="enemy-select"&&flow.Director.Encounter.Enemy!=null)point=flow.Director.Encounter.EnemyPosition+Vector3.up*2;
            if(lesson?.Control=="unit-select")point=flow.Director.Hero.transform.position+Vector3.up*2;
            if(!active||Camera.main==null){worldCue.gameObject.SetActive(false);return;}
            worldCue.transform.SetAsLastSibling();var screen=Camera.main.WorldToScreenPoint(point);worldCue.gameObject.SetActive(screen.z>0&&screen.x>0&&screen.x<Screen.width&&screen.y>0&&screen.y<Screen.height);
            var parent=(RectTransform)worldCue.transform.parent;RectTransformUtility.ScreenPointToLocalPointInRectangle(parent,screen,null,out var local);var rt=worldCue.rectTransform;rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(.5f,.5f);rt.anchoredPosition=local+Vector2.up*(12+5*Mathf.Sin(Time.unscaledTime*3));
        }
        void LateUpdate(){if(flow!=null)DrawWorldTarget(guide.CurrentLesson);}
''' +s[b:];p.write_text(s,encoding='utf-8')
