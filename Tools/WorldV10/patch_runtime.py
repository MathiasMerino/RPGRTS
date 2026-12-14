import pathlib
root=pathlib.Path.cwd()
base=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'
p=base/'WorldV10/WorldV10.cs'
s=p.read_text(encoding='utf-8').replace('s.Kingdom.WorkersAssigned>0','s.Kingdom.Residents.Any(r=>r.Building>=0)').replace('MasterCampaignRules.Patrol','MasterCampaignRules.Evidence')
p.write_text(s,encoding='utf-8')
p=base/'Audio/AudioDirector.cs';s=p.read_text(encoding='utf-8')
old='private AudioZone ZoneAt(Vector3 point) { foreach (var zone in zones)'
new='private AudioZone ZoneAt(Vector3 point) { var region=WorldV10.Instance?.AudioAt(point);if(region!=null)return region; foreach (var zone in zones)'
if old in s:s=s.replace(old,new)
p.write_text(s,encoding='utf-8')
p=base/'WorldExpansion03/RegionalMiniMap.cs';s=p.read_text(encoding='utf-8')
s=s.replace('var ruins=!land&&p.x>45;','var forest=!land&&p.z>45&&Mathf.Abs(p.x)<25;var ruins=!land&&p.x>45;')
s=s.replace('var min=land?new Vector2(-226,-18):ruins?', 'var min=forest?new Vector2(-14,51):land?new Vector2(-226,-18):ruins?')
s=s.replace('var max=land?new Vector2(-174,20):ruins?', 'var max=forest?new Vector2(14,79):land?new Vector2(-174,20):ruins?')
s=s.replace('(land?"TU TERRITORIO":ruins?"RUINAS":"ALDEA")','(forest?"BOSQUE":land?"TU TERRITORIO":ruins?(WorldV10.Instance?.RegionTitle??"RUINAS"):"ALDEA")')
s=s.replace('land?"land":ruins?"ruins":"village"','forest?"forest":land?"land":ruins?"ruins":"village"')
p.write_text(s,encoding='utf-8')
p=base/'UI/ProductionJournalView.cs';s=p.read_text(encoding='utf-8')
s=s.replace('private bool showCampaign;','private bool showCampaign,showActivities;private int selectedActivity;')
s=s.replace('showCampaign=true;drawAt=0;', 'showCampaign=true;showActivities=false;drawAt=0;')
s=s.replace('"Objetivo actual",16,12,278,30','"Campaña",16,12,134,30')
needle='for(int i=0;i<entries.Length;i++){int slot=i;'
s=s.replace(needle,'ui.Button(root,"Regional activities","Actividades",158,12,136,30,()=>{showActivities=true;drawAt=0;});\n            '+needle)
s=s.replace('var list=Chapter01Log.For(Flow.Session.State);if(slot<list.Length)', 'if(showActivities){selectedActivity=slot;drawAt=0;return;}var list=Chapter01Log.For(Flow.Session.State);if(slot<list.Length)')
needle='for(int i=0;i<entries.Length;i++){var b=entries[i];'
s=s.replace(needle,'''if(showActivities&&Flow.GetComponent<WorldV10>() is WorldV10 world)
            {
                var activities=WorldV10.Activities;selectedActivity=Mathf.Clamp(selectedActivity,0,activities.Length-1);
                for(int i=0;i<entries.Length;i++){entries[i].gameObject.SetActive(i<activities.Length);if(i>=activities.Length)continue;var a=activities[i];var t=entries[i].GetComponentInChildren<TMP_Text>();t.text=(world.Has(a.Key+":done")?"HECHA · ":"")+a.Title;t.color=ProductionUiSkin.Text;entries[i].GetComponent<UnityEngine.UI.Image>().sprite=ProductionUiSkin.Art(i==selectedActivity?"Skin/SelectedSlot":"Skin/Button");}
                var chosen=activities[selectedActivity];title.text=chosen.Title;status.text="CAPÍTULO "+chosen.Chapter+" · "+(world.Has(chosen.Key+":done")?"COMPLETADA":"ACTIVIDAD OPCIONAL");
                body.text=chosen.Description;reward.text=chosen.Reward;context.text="Progreso y recompensas únicos, conservados en tu partida.";return;
            }
            '''+needle)
p.write_text(s,encoding='utf-8')
