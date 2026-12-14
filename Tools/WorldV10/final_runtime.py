from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/UI/ProductionJournalView.cs';s=p.read_text(encoding='utf-8')
s=s.replace('ui.Button(root,"Browse chapters"','var browse=ui.Button(root,"Browse chapters"')
s=s.replace('catalogueIndex=0;drawAt=0;});','catalogueIndex=0;drawAt=0;});var browseText=browse.GetComponentInChildren<TMP_Text>();browseText.fontSize=15;browseText.enableAutoSizing=true;browseText.fontSizeMin=12;browseText.fontSizeMax=15;')
p.write_text(s,encoding='utf-8')
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/WorldV10/WorldV10.cs';s=p.read_text(encoding='utf-8')
s=s.replace('part.SetVisible(false);regions.Add(part);','''part.SetVisible(false);regions.Add(part);
                        if(part.Visuals!=null)foreach(var t in part.Visuals.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("Wall")||t.name.StartsWith("Pillar")||t.name.StartsWith("Sello")))
                        {var cut=t.GetComponent<RoofCutaway>()??t.gameObject.AddComponent<RoofCutaway>();cut.Configure(Flow.CameraRig.GetComponent<Camera>(),Flow.Director.Hero.transform,t.GetComponentsInChildren<Renderer>(true));}''')
p.write_text(s,encoding='utf-8')
