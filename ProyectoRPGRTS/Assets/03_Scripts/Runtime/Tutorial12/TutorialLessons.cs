using System;using System.Linq;using UnityEngine;
namespace Aethernia
{
 public enum LessonContext { Explore, Combat, Rts, Building }
 public enum LessonStatus { Pending, Available, Active, Completed, Omitted, NotApplicable, TemporarilyBlocked }
 public sealed class TutorialLesson
 {
  public readonly string Id,Title,Instruction,Control,Signal;public readonly LessonContext Context;public readonly Func<DemoFlow,bool> Gate;public readonly int Chapter=1;public string Category=>Context.ToString();public string[] PrerequisiteIds=>Id switch{"equipment"=>new[]{"inventory"},"unit-select"=>new[]{"initiative"},"build-category"=>new[]{"build-menu"},"blueprint"=>new[]{"build-menu"},"workers"=>new[]{"building-select"},"economy"=>new[]{"workers"},_=>Array.Empty<string>()};public string ElementId=>Control;public bool Automatic=>Id is not ("walk" or "recover" or "rest");
  public TutorialLesson(string id,string title,string text,string control,string signal,LessonContext context,Func<DemoFlow,bool> gate=null){Id=id;Title=title;Instruction=text;Control=control;Signal=signal;Context=context;Gate=gate??(_=>true);}
 }
 public static class TutorialLessons
 {
  public const string Prefix="tutorial12:";
  public static bool Done(PrototypeState s,string id)=>s.Facts.Contains(Prefix+"done:"+id);
  public static bool Omitted(PrototypeState s,string id)=>s.Facts.Contains(Prefix+"omit:"+id);
  public static bool Record(PrototypeState s,string kind,string id){string key=Prefix+kind+":"+id;if(s.Facts.Contains(key))return false;s.Facts.Add(key);return true;}
  public static bool ChapterOne(DemoFlow f)=>f.Session.Chapter01!=null&&!f.Session.Chapter01.IsComplete;
  public static bool HealthLearned(PrototypeState s)=>Done(s,"ration");
  public static bool CanTeachRation(PrototypeState s,int maximum,PrototypeMode mode,bool restricted)=>!restricted&&mode==PrototypeMode.Exploration&&s.Health>0&&s.Health<maximum&&s.Items.Any(i=>i.Id=="ration"&&i.Count>0)&&!HealthLearned(s);
  static bool Has(DemoFlow f,string key)=>f.Session.State.Facts.Contains(key);
  static bool Land(DemoFlow f)=>f.Session.State.InPlayerSettlement;
  static bool Act(DemoFlow f)=>f.Director.Encounter.CanUseCoreCommands;
  static bool Action(DemoFlow f)=>Act(f)&&f.Director.Encounter.GridActionAvailable;
  static bool Selected(DemoFlow f)=>f.Director.Encounter.HasCoreTarget;
  static bool Producer(DemoFlow f)=>f.Session.State.Buildings.Any(b=>b.Id is "farm" or "workshop");
  static bool SelectedProducer(DemoFlow f){int i=f.GetComponent<KingdomPanel>()?.SelectedBuildingIndex??-1;return f.GetComponent<KingdomPanel>()?.ContextualOpen==true&&i>=0&&i<f.Session.State.Buildings.Count&&(f.Session.State.Buildings[i].Id is "farm" or "workshop");}
  public static readonly TutorialLesson[] All={
   new("walk","MOVIMIENTO","WASD o clic derecho para caminar hacia Mara.","move","walk",LessonContext.Explore),
   new("talk","HABLA CON MARA","Camina hacia Mara con WASD o clic derecho. Acércate y pulsa la tecla indicada.","interact","talk",LessonContext.Explore),
   new("camera","OBSERVA LA ALDEA","Usa la rueda para acercar o alejar la cámara.","camera","camera",LessonContext.Explore,f=>Has(f,"ch01:resident")),
   new("map","ENCUENTRA TU RUTA","Abre Mapa. Los accesos conocidos conectan las zonas.","map","map",LessonContext.Explore,f=>Has(f,"ch01:resident")),
   new("inventory","TU EQUIPO","Abre Inventario para ver tu personaje y sus objetos.","inventory","inventory",LessonContext.Explore,f=>Has(f,"ch01:resident")),
   new("equipment","EQUIPA UN OBJETO","Selecciona el arma equipada y pulsa Retirar. Elige la pieza en la bolsa y pulsa Equipar.","equip","equipment",LessonContext.Explore,f=>Done(f.Session.State,"inventory")),
   new("journal","CONSULTA TU MISIÓN","Abre Registro para consultar el siguiente objetivo.","journal","journal",LessonContext.Explore,f=>Has(f,"ch01:camp-intro")),
   new("initiative","¿QUIÉN ACTÚA PRIMERO?","La barra superior muestra la iniciativa. En tu turno, pulsa el retrato de tu personaje.","unit-select","initiative",LessonContext.Combat),
   new("unit-select","TU PERSONAJE ACTIVO","Pulsa tu retrato en iniciativa para enfocar la unidad que actúa.","unit-select","unit-select",LessonContext.Combat,f=>Act(f)),
   new("combat-move","MUEVE TU PERSONAJE","Pulsa Mover una vez. Elige una casilla válida con clic derecho.","move-grid","combat-move",LessonContext.Combat,f=>Act(f)&&f.Director.Encounter.TacticalMovementLeft>.05f&&!Selected(f)),
   new("enemy-select","SELECCIONA TU OBJETIVO","Haz clic sobre el rival o su retrato en iniciativa.","enemy-select","enemy-select",LessonContext.Combat,f=>Act(f)&&!Selected(f)),
   new("attack","REALIZA TU PRIMER ATAQUE","Con el rival seleccionado y a alcance, pulsa Atacar.","attack","attack",LessonContext.Combat,f=>Action(f)&&Selected(f)&&f.Director.Encounter.CoreTargetStatus(false)==null),
   new("dice","TU TIRADA REAL","D20 + bonificación se compara con la defensa. El widget lateral muestra el resultado real.","dice","dice",LessonContext.Combat,f=>f.GetComponent<CombatDiceView>()?.Animating==true),
   new("damage","IMPACTO Y DAÑO","El registro indica impacto o fallo y los PV que perdió el objetivo.","log","damage",LessonContext.Combat,f=>!f.Director.Encounter.GridActionAvailable),
   new("end-turn","FINALIZA TU TURNO","Pulsa Fin de turno cuando termines tus decisiones.","end-turn","end-turn",LessonContext.Combat,f=>Act(f)),
   new("guard","PROTÉGETE","Guardia consume tu acción y reduce el daño recibido.","guard","guard",LessonContext.Combat,f=>Action(f)&&Done(f.Session.State,"end-turn")),
   new("technique","TU TÉCNICA DE CLASE","Usa la técnica indicada en tu barra. Revisa su alcance y coste de foco.","technique","technique",LessonContext.Combat,f=>Action(f)&&Done(f.Session.State,"end-turn")&&f.Session.State.HeroLevel>=2&&f.Director.Encounter.TechniqueFocus>0&&f.Director.Encounter.CoreTargetStatus(true)==null),
   new("bonus","AYUDA A UN ALIADO","Si un aliado cae y Auxiliar está disponible, acércate y usa esa acción adicional.","bonus","bonus",LessonContext.Combat,f=>Act(f)&&f.Director.Encounter.InGroup&&f.Director.Encounter.HelpTarget!=null),
   new("recover","RECUPERACIÓN TÁCTICA","Recuperar usa una acción; no es consumir una ración.","recover","recover",LessonContext.Combat,f=>Action(f)&&f.Session.State.Health<f.Session.HeroProfile.Health),
   new("ration","RECUPERA TU SALUD","Abre Inventario, selecciona una ración y pulsa Consumir.","ration","ration-used",LessonContext.Explore,f=>CanTeachRation(f.Session.State,f.Session.HeroProfile.Health,f.Session.Mode,f.Session.Paused||(f.Session.WorldUiOpen&&!(f.ExistingHud.CompactView.WindowOpen&&f.ExistingHud.ActivePage==ExplorationPage.Inventory)))),
   new("party","TU COMPAÑERO","Abre Compañeros para ver salud, equipo y miembros del grupo.","party","party",LessonContext.Explore,f=>f.Session.State.Companions.Any(c=>c.Health>0)),
   new("party-member","REÚNE A ILAN","En Compañeros, incorpora a Ilan vivo al grupo. Si ya está activo, este paso se reconoce automáticamente.","companion-toggle","party-member",LessonContext.Explore,f=>Has(f,"ch01:wave")&&f.Session.State.Companions.Any(c=>c.SpecialId==KingdomOperations.CompanionId&&c.Health>0&&!c.InParty)),
   new("rest","DESCANSO EN CASA","Descansar en una casa cuesta dos alimentos y recupera al grupo superviviente.","rest","rest",LessonContext.Explore,f=>Land(f)&&f.Session.State.Buildings.Any(b=>b.Id=="house")&&f.Session.State.Health<f.Session.HeroProfile.Health),
   new("build-menu","ABRE CONSTRUIR","En tu territorio, pulsa Construir o B.","build","build-menu",LessonContext.Building,f=>Land(f)&&Has(f,"ch01:camp-brief")),
   new("build-category","ELIGE UNA CATEGORÍA","Sin Centro: Administración. Después: Producción para Granja o Taller.","build-category","build-category",LessonContext.Building,f=>Land(f)&&Has(f,"ch01:camp-brief")&&f.Session.Mode==PrototypeMode.Construction&&!f.Director.Construction.IsPlacing),
   new("blueprint","ELIGE EL PLANO","Selecciona Centro; después, Granja o Taller. Verás su coste y una vista previa 3D.","blueprint","blueprint",LessonContext.Building,f=>Land(f)&&f.Session.Mode==PrototypeMode.Construction&&!f.Director.Construction.IsPlacing),
   new("build","COLOCA EL EDIFICIO","Verde: válido. Rojo: ocupado o fuera de zona. Clic izquierdo confirma; Esc cancela sin coste.","place","build",LessonContext.Building,f=>Land(f)&&f.Director.Construction.IsPlacing),
   new("building-select","SELECCIONA EL EDIFICIO","Haz clic en la Granja o Taller señalado. También puedes acercarte y pulsar E.","building-select","building-select",LessonContext.Building,f=>Land(f)&&Producer(f)&&!SelectedProducer(f)&&f.Session.Mode==PrototypeMode.Exploration),
   new("workers","ASIGNA UN TRABAJADOR","Pulsa + Trabajador en el panel real del edificio seleccionado.","workers","workers",LessonContext.Building,f=>Land(f)&&SelectedProducer(f)&&f.Session.State.Kingdom.Residents.Any(r=>r.Building<0)),
   new("economy","PRODUCCIÓN AUTOMÁTICA","El edificio trabaja con habitantes, insumos y espacio. Puedes seguir explorando; no necesitas esperar un ciclo.","economy","economy",LessonContext.Building,f=>Land(f)&&SelectedProducer(f)&&f.Session.State.Kingdom.Residents.Any(r=>r.Building>=0)),
   new("recruit","RECLUTA DESDE EL CUARTEL","Selecciona el Cuartel y encarga un soldado con sus costes y población reales.","recruit","recruit",LessonContext.Building,f=>Land(f)&&Has(f,"ch01:captain")&&f.Session.State.Buildings.Any(b=>b.Id=="barracks")),
   new("rts-one","COMANDA TU EJÉRCITO","Haz clic en un soldado aliado para seleccionarlo.","rts-select","rts-one",LessonContext.Rts),
   new("rts-select","SELECCIONA VARIAS UNIDADES","Arrastra un recuadro o usa Todo el grupo.","rts-select","rts-select",LessonContext.Rts),
   new("rts-order","POSICIONA TUS TROPAS","Con aliados seleccionados, clic derecho junto al hito de defensa.","rts-move","rts-order",LessonContext.Rts),
   new("rts-formation","ORGANIZA LA FORMACIÓN","Elige Compacta o Línea; se aplicará a la siguiente orden.","formation","rts-formation",LessonContext.Rts),
   new("rts-attack","ORDENA ATACAR","Con tropas seleccionadas, clic derecho sobre un enemigo.","rts-attack","rts-attack",LessonContext.Rts),
   new("rts-defend","DEFIENDE EL HITO","Posiciona los aliados cerca del hito y rechaza la oleada.","rts-move","rts-defend",LessonContext.Rts),
   new("chapter-end","INFORMA A TAREK","Entrega el informe del molino. La guía seguirá disponible en Ayuda.","interact","chapter-end",LessonContext.Explore,f=>Has(f,"ch01:mill-threat"))
  };
  public static bool InContext(DemoFlow f,TutorialLesson l)=>l.Context switch{LessonContext.Combat=>f.Session.Mode==PrototypeMode.TurnCombat,LessonContext.Rts=>f.Session.Mode==PrototypeMode.Rts,LessonContext.Building=>f.Session.Mode is PrototypeMode.Exploration or PrototypeMode.Construction,_=>f.Session.Mode==PrototypeMode.Exploration};
  public static bool Available(DemoFlow f,TutorialLesson l)=>InContext(f,l)&&l.Gate(f);
 }
}
