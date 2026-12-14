using System.Collections.Generic;using System.Linq;
namespace Aethernia
{
 public static class CampaignMissionCatalog
 {
  public sealed class Mission
  {
   public readonly string Id,Title,Description,Completion,Reward;public readonly int Chapter;public readonly bool Optional;
   public Mission(string id,int chapter,string title,string description,string completion,string reward,bool optional=false)
   {Id=id;Chapter=chapter;Title=title;Description=description;Completion=completion;Reward=reward;Optional=optional;}
  }
  public static Mission[] For(PrototypeState state)
  {
   var list=new List<Mission>();
   foreach(var m in Chapter01Log.For(state))list.Add(new Mission("ch01:"+m.Id,1,m.Title,m.Description,m.Completion,m.Experience>0?m.Experience+" XP":"Carta y suministros"));
   list.AddRange(new[]{
    new Mission("kingdom:expedition",2,"La primera expedición","Incorpora a Ilan, reserva suministros, supera una guardianía y vuelve a tu territorio.",KingdomOperations.Reward,"Recursos y experiencia"),
    new Mission("ke02:frontier",2,"Huellas en la frontera","Recibe el informe, consulta Reino, prepara guardias y examina las señales.",KingdomEvolutionOps.FirstReward,"Recursos y experiencia"),
    new Mission("ke02:defense",2,"Defender las tierras","Despliega a tus guardias, protege el Centro e informa al enlace.",KingdomEvolutionOps.DefenseReported,"Recompensa de defensa"),
    new Mission("ke02:echoes",2,"Ecos del Umbral","Recupera la pista de las ruinas, supera el encuentro e informa al enlace.",KingdomEvolutionOps.FinalReward,"Recursos y experiencia"),
    new Mission("wge03:scouting",3,"Cartografía del paso","Consulta el mapa, prepara suministros, investiga el campamento y vuelve al explorador.",WorldCampaignOperations.ScoutReward,"Arco y suministros"),
    new Mission("wge03:convoy",3,"El convoy perdido","Recupera las pruebas, supera la emboscada y decide el destino de los suministros.",WorldCampaignOperations.ConvoyClaimed,"Consecuencia y botín según decisión"),
    new Mission("wge03:assault",3,"El asalto a la frontera","Prepara la economía y los guardias. Resiste dos oleadas e informa de la victoria.",WorldCampaignOperations.AssaultReport,"Recursos y experiencia"),
    new Mission("wge03:guardian",3,"El guardián del Umbral","Equipa al grupo, prepara la expedición y derrota al guardián de las ruinas.",WorldCampaignOperations.Done,"Arma avanzada y cierre del capítulo"),
    new Mission("v8:patrol",4,"La patrulla del bastión","Fortalece el reino a nivel 3, produce suministros y enfrenta a la patrulla del paso.",MasterCampaignRules.Evidence,"Pruebas para la defensa"),
    new Mission("v8:defense",4,"El reino resiste","Despliega tres guardias, defiende el Centro e informa al enlace.",MasterCampaignRules.FourDone,"25 oro y experiencia"),
    new Mission("v8:wardens",5,"Los vigías del santuario","Prepara al grupo y despeja a los vigías del paso.",MasterCampaignRules.Wardens,"Acceso al guardián final"),
    new Mission("v8:final",5,"El destino de la frontera","Derrota al guardián final y vuelve al enlace para decidir cómo proteger la frontera.",MasterCampaignRules.Victory,"40 oro, reputación y final")
   });
   foreach(var a in WorldV10.Activities)list.Add(new Mission("v10:"+a.Key,a.Chapter,a.Title,a.Description,"v10:"+a.Key+":done",a.Reward,true));
   return list.ToArray();
  }
  public static string Status(PrototypeState s,Mission m)=>s.Facts.Contains(m.Completion)?"COMPLETADA":m.Chapter>CampaignGuidance.Phase(s)?"CAPÍTULO PENDIENTE":"EN CURSO";
 }
}