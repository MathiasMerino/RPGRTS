using System.Linq;using UnityEngine;
namespace Aethernia
{
 // Context over native objectives/buildings/party state, with no parallel quest or economy state.
 public static class Tutorial122Context
 {
  public static string BuildingId(string key)=>key switch{"ch01:centre"=>"townhall","ch01:producer" or "ch01:farm" or "ch01:cycle"=>"farm","ch01:workshop" or "ch01:workshop-worker"=>"workshop","ch01:housing"=>"house","ch01:goldmine" or "ch01:mine-worker"=>"goldmine","ch01:barracks" or "ch01:recruits"=>"barracks",_=>null};
  public static bool NeedsSupplies(DemoFlow f)=>f.Session.Chapter01?.IsComplete==true&&KingdomOperations.Enabled(f.Session.State)&&!f.Session.State.Facts.Contains(KingdomOperations.Supplies)&&!f.Session.State.Facts.Contains(KingdomOperations.Reward);
  public static string NeededBuilding(DemoFlow f)=>BuildingId(Chapter01Log.Next(f.Session.State)?.Key)??(NeedsSupplies(f)&&TutorialLessons.Done(f.Session.State,"party")&&f.Session.State.Companions.Any(c=>c.SpecialId==KingdomOperations.CompanionId&&c.InParty)?"townhall":null);
  public static int BuildingIndex(DemoFlow f)=>f.Session.State.Buildings.FindIndex(b=>b.Id==NeededBuilding(f));
  public static bool Selected(DemoFlow f,int index)=>index>=0&&f.GetComponent<KingdomPanel>()?.ContextualOpen==true&&f.GetComponent<KingdomPanel>().SelectedBuildingIndex==index;
  public static string Category(string id)=>id=="townhall"?"townhall":id=="house"?"house":id=="barracks"?"barracks":"farm";
  public static bool TryTarget(DemoFlow f,out Vector3 target){target=default;string id=NeededBuilding(f);if(id==null||!f.Session.State.InPlayerSettlement)return false;int i=BuildingIndex(f);if(i>=0&&f.Director.Construction.TryGetPlacedBounds(i,out var bounds)){target=bounds.center;return true;}var state=f.Session.State;var blueprint=f.Session.Settlement.Find(id);if(blueprint!=null&&(state.Gold<blueprint.Gold||state.Wood<blueprint.Wood)&&state.Kingdom.WorkCompleted<3){target=state.Kingdom.WorkActive&&!state.Kingdom.WorkCollected?KingdomManagementWorld.SupplyPosition:KingdomManagementWorld.DepotPosition;return true;}target=PlayerSettlementTravel.Origin;if(id=="goldmine"){var s=f.Session.State;target+=GoldMineOperations.Veins.FirstOrDefault(v=>GoldMineOperations.PlacementError(s,v)==null);return true;}if(f.Director.Construction.IsPlacing&&f.Director.Construction.SelectedBlueprint==id)foreach(float z in new[]{0f,6,-6,12,-12})foreach(float x in new[]{0f,6,-6,12,-12}){var p=PlayerSettlementTravel.Origin+new Vector3(x,0,z);if(f.Director.Construction.CanPlace(p)){target=p;return true;}}return true;}
  public static TutorialLesson Lesson(DemoFlow f)
  {
   var s=f.Session.State;var key=Chapter01Log.Next(s)?.Key;string id=NeededBuilding(f);var k=f.GetComponent<KingdomPanel>();var builder=f.Director.Construction;
   TutorialLesson Tip(string stage,string title,string text,string control)=>new("v122-"+(key??"expedition")+"-"+stage,title,text,control,"context-native",LessonContext.Building);
   if(f.Session.Mode is not (PrototypeMode.Exploration or PrototypeMode.Construction))return null;
   if(NeedsSupplies(f)&&s.Companions.Any(c=>c.SpecialId==KingdomOperations.CompanionId)){
    var party=UnityEngine.Object.FindAnyObjectByType<ExpeditionPanel>();
    if(!TutorialLessons.Done(s,"party"))return Tip("party-open","ABRE COMPAÑEROS","Abre el panel real para revisar a Ilan, su salud y si está incorporado al grupo.","party");
    if(party?.IsOpen==true&&s.Companions.Any(c=>c.SpecialId==KingdomOperations.CompanionId&&c.InParty))return Tip("party-review","ILAN ESTÁ EN TU GRUPO","Ilan ya está incorporado. Cierra Compañeros con Esc y selecciona el Centro para preparar la expedición.","party-close");
   }
   if(id!=null){if(!s.InPlayerSettlement)return Tip("travel","VE A TU CAMPAMENTO","Sigue el sendero hasta la transición de tu territorio.","interact");int index=BuildingIndex(f);var bp=f.Session.Settlement.Find(id);string title=bp?.Title??id;
    if(index<0){string error=SettlementOperations.BuildError(s,f.Session.Settlement,id);if(error!=null)return Tip("resources","PREPARA LOS RECURSOS",error+" Abre Reino (K) → Economía y contratos. El depósito ofrece hasta tres encargos; sigue el sendero para recoger y entregar el lote.","contracts");
     if(f.Session.Mode!=PrototypeMode.Construction)return Tip("open","CONSTRUYE: "+title.ToUpperInvariant(),"Abre Construir. Coste: "+bp.Gold+" oro y "+bp.Wood+" madera.","build");
     if(builder.IsPlacing)return Tip("place","COLOCA: "+title.ToUpperInvariant(),id=="goldmine"?"Coloca la mina junto al yacimiento marcado. Verde: válido; clic izquierdo confirma, Esc cancela.":"Busca suelo libre. Verde: válido; clic izquierdo confirma. Esc cancela sin coste.","place");
     var menu=f.GetComponent<DemoSettlementPanel>();if(menu.SelectedCategory!=Category(id))return Tip("category","ELIGE LA CATEGORÍA",id=="townhall"?"Abre Administración.":id=="barracks"?"Abre Militar.":id=="house"?"Abre Población.":"Abre Producción.","build-category");
     return Tip("plan","ELIGE: "+title.ToUpperInvariant(),"Selecciona el plano resaltado. Coste: "+bp.Gold+" oro y "+bp.Wood+" madera.","blueprint");
    }
    if(k.PreparationOpen)return Tip("confirm","CONFIRMA LOS SUMINISTROS",k.PreparationError??"Reserva 2 alimentos al confirmar. Cancelar no cuesta nada; no se cobrará dos veces.","supplies-confirm");
    if(!Selected(f,index))return Tip("select","SELECCIONA: "+title.ToUpperInvariant(),"Haz clic en el edificio marcado o acércate e interactúa.","building-select");
    if(key=="ch01:recruits")return Tip("recruit","PREPARA DOS SOLDADOS",s.Kingdom.Training.Count>0?"El entrenamiento está en curso; puedes explorar y consultar el Registro.":"Abre Reclutamiento en el Cuartel y encarga soldados con sus costes reales.","recruitment");
    if(key is "ch01:cycle" or "ch01:workshop-worker" or "ch01:mine-worker")return Tip("worker","ASIGNA UN TRABAJADOR",s.Kingdom.Residents.Any(r=>r.Building<0)?"Pulsa + Trabajador en el panel del edificio. La producción seguirá automáticamente con insumos y espacio.":"No hay habitantes libres. Reasigna uno o construye una Vivienda desde Población.","workers");
    if(NeedsSupplies(f))return k.PreparationOpen?Tip("confirm","CONFIRMA LOS SUMINISTROS",k.PreparationError??"Reserva 2 alimentos al confirmar. Cancelar no cuesta nada; no se cobrará dos veces.","supplies-confirm"):Tip("prepare","PREPARA TU EXPEDICIÓN","Pulsa Preparar expedición en el Centro seleccionado.","supplies-open");
   }
   if(NeedsSupplies(f)){var ilan=s.Companions.FirstOrDefault(c=>c.SpecialId==KingdomOperations.CompanionId);if(ilan==null)return Tip("ilan","REÚNE A ILAN","Habla con Tarek en la aldea tras reabrir el molino.","interact");if(!ilan.InParty&&!s.InPlayerSettlement)return Tip("party-camp","VUELVE A TU CAMPAMENTO","La incorporación al grupo se gestiona desde tu territorio. Sigue el acceso marcado.","interact");if(!ilan.InParty)return UnityEngine.Object.FindAnyObjectByType<ExpeditionPanel>()?.IsOpen==true?Tip("party-select","INCORPORA A ILAN","Pulsa Incorporar al grupo en la tarjeta de Ilan. Se conservarán su salud y equipo.","companion-toggle"):Tip("party-open","ABRE COMPAÑEROS","Abre Compañeros para incorporar a Ilan, sin duplicarlo.","party");}
   return null;
  }
 }
}
