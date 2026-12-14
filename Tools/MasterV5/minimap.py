from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd()==root
r=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'
p=r/'WorldExpansion03/RegionalMiniMap.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('RectTransform[] tacticalDots;','MiniMapTerrainSnapshot terrain;RectTransform[] buildingDots;\n        RectTransform[] tacticalDots;')
s=s.replace('view.landmarks=Object.FindObjectsByType<InteractionPoint>();','view.terrain=existing.gameObject.AddComponent<MiniMapTerrainSnapshot>();view.terrain.Configure(view.map);\n            view.buildingDots=new RectTransform[32];for(int n=0;n<32;n++){view.buildingDots[n]=Dot(view.map,"Owned building "+n,7,new Color(.92f,.71f,.36f));view.buildingDots[n].gameObject.SetActive(false);}\n            view.landmarks=Object.FindObjectsByType<InteractionPoint>();')
s=s.replace('foreach(var dot in tacticalDots)dot.gameObject.SetActive(false);','foreach(var dot in tacticalDots)dot.gameObject.SetActive(false);\n            foreach(var dot in buildingDots)dot.gameObject.SetActive(false);')
s=s.replace('label.text="N · CAMPO DE BATALLA";','RenderTerrain(min,max,"rts");label.text="N · CAMPO DE BATALLA";')
s=s.replace('            for(int i=0;i<landmarks.Length;i++)','            RenderTerrain(min,max,land?"land":ruins?"ruins":"village");\n            for(int i=0;i<flow.Session.State.Buildings.Count&&i<buildingDots.Length;i++)Plot(buildingDots[i],flow.Session.State.Buildings[i].Position+flow.Director.Construction.PlotOrigin,min,max);\n            for(int i=0;i<landmarks.Length;i++)')
s=s.replace('        void LateUpdate()','        void RenderTerrain(Vector2 min,Vector2 max,string region){int levels=0;foreach(var b in flow.Session.State.Buildings)levels+=b.Level;terrain.Refresh(min,max,region+":"+flow.Session.State.Buildings.Count+":"+levels+":"+flow.Session.State.Kingdom.Level);}\n        void LateUpdate()')
p.write_text(s,encoding='utf-8')
p=r/'UI/CoreTacticalHud.cs';s=p.read_text(encoding='utf-8-sig')
old='timeline=Band(parent,"CORE Iniciativa",792,flow.Session.RecoveryRules?64:52,true,76);'
s=s.replace(old,old+'\n            timeline.anchorMin=timeline.anchorMax=timeline.pivot=new Vector2(0,1);timeline.anchoredPosition=new Vector2(16,-76);')
p.write_text(s,encoding='utf-8')
print('Cached terrain map and own building markers; initiative avoids minimap')
