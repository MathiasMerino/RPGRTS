from pathlib import Path
root=Path.cwd(); assert str(root).lower()==r"C:\Users\Mathy\Desktop\PROYECTO GAME".lower()
base=root/"ProyectoRPGRTS/Assets/03_Scripts/Runtime"
def patch(p,a,b):
 p=base/p;s=p.read_text(encoding="utf-8-sig");assert a in s,(str(p),a[:50]);p.write_text(s.replace(a,b,1),encoding="utf-8")
patch(Path("World/ItemCatalog.cs"),'new ItemDefinition("frontier-dispatch"','new ItemDefinition("camp-kit","Equipo de campamento",ItemKind.Quest,sell:0),\n            new ItemDefinition("frontier-dispatch"')
patch(Path("UI/ProgressionInventoryView.cs"),'()=>Flow.Director.Execute("ration")','()=>{if(selected==CampRestSystem.Kit)Flow.GetComponent<CampRestSystem>()?.TryPitch();else Flow.Director.Execute("ration");}')
patch(Path("UI/ProgressionInventoryView.cs"),'controls["use"].interactable=selected=="ration"&&owned&&s.Health<Flow.Session.HeroProfile.Health;','controls["use"].GetComponentInChildren<TMP_Text>().text=selected==CampRestSystem.Kit?"Acampar":"Consumir";controls["use"].interactable=owned&&(selected==CampRestSystem.Kit||selected=="ration"&&s.Health<Flow.Session.HeroProfile.Health);if(selected==CampRestSystem.Kit)detail.text="Equipo de campamento reutilizable.\\nUsa en suelo libre y seguro fuera de las ruinas.\\nDescanso largo: 4 alimentos.\\nRecupera al grupo superviviente. No resucita.";')
patch(Path("Demo/UxExperienceView.cs"),'shortRest.gameObject.SetActive(Flow.IsPlaying&&','shortRest.gameObject.SetActive(!Flow.Front.Refinement11&&Flow.IsPlaying&&')
patch(Path("Combat/TurnEncounter.Grid.cs"),'public bool EnableGrid()','public void CancelMovementSelection(){if(!GridMoving){GridEnabled=false;InvalidateGrid();}}\n\n        public bool EnableGrid()')
patch(Path("Combat/TurnEncounter.Grid.cs"),'gridWalker = null;\n            boardBudget = -1;','gridWalker = null;\n            if(WorldV10.Instance!=null)GridEnabled=false;\n            boardBudget = -1;')
patch(Path("Combat/TurnEncounter.Group.cs"),'foreach(var pair in groupUnits){pair.Value.Agent.avoidancePriority','foreach(var pair in groupUnits){if(WorldV10.Instance!=null)pair.Value.Select(pair.Key==Group.Current.Id&&!Group.Current.Hostile);pair.Value.Agent.avoidancePriority')
print("Camp inventory patched")
