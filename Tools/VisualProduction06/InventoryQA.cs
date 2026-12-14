using System;using System.IO;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using UnityEngine.EventSystems;using UnityEngine.UI;using Aethernia;using Object=UnityEngine.Object;
public static class VP6InventoryQA{
static List<string> checks=new();const string Dir="Logs/VisualProduction06/";
static void Check(bool ok,string text){File.AppendAllText(Dir+"inventory-checks.txt",(ok?"PASS ":"FAIL ")+text+"\n");if(!ok)throw new Exception(text);checks.Add(text);}
static async Task Until(Func<bool> condition,string text){float end=Time.realtimeSinceStartup+8;while(!condition()&&Time.realtimeSinceStartup<end)await Task.Delay(40);Check(condition(),text);}
static async Task Shot(DemoFlow f,string name,int width=1920,int height=1080){bool done=false;IEnumerator Capture(){yield return DemoPlayerCapture.Save(Dir+name+".png",width,height);done=true;}f.StartCoroutine(Capture());await Until(()=>done,"capture "+name);}
static async Task Drag(GameObject source,GameObject target,bool confirm=true){var rect=source.transform as RectTransform;var eventData=new PointerEventData(EventSystem.current){pointerDrag=source,position=RectTransformUtility.WorldToScreenPoint(null,rect.position),button=PointerEventData.InputButton.Left};ExecuteEvents.Execute(source,eventData,ExecuteEvents.beginDragHandler);eventData.position=RectTransformUtility.WorldToScreenPoint(null,(target.transform as RectTransform).position);ExecuteEvents.Execute(source,eventData,ExecuteEvents.dragHandler);if(confirm)ExecuteEvents.ExecuteHierarchy(target,eventData,ExecuteEvents.dropHandler);ExecuteEvents.Execute(source,eventData,ExecuteEvents.endDragHandler);await Task.Delay(200);}
static Button Named(string name)=>Object.FindObjectsByType<Button>(FindObjectsInactive.Include).Single(b=>b.name==name);
public static async Task<object> Run(){
Check(Application.isPlaying,"main Play Mode");var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath(Dir+"qa-inventory-operations.json");f.Director.SavePathOverride=f.SlotPath;
Check(f.StartNew("Viajero","warrior","human"),"real new game");f.CompleteIntro();f.Session.Paused=false;await Task.Delay(250);f.GetComponent<GuidedIntroduction>().Skip();f.ExistingHud.SelectPage(ExplorationPage.Inventory);await Task.Delay(200);
var inv=f.GetComponent<ProgressionInventoryView>();var s=f.Session.State;var bag=Object.FindObjectsByType<InventoryBagDrop>(FindObjectsInactive.Include).Single(d=>d.Owner==inv).gameObject;var weapon=inv.EquipmentSlots[ItemKind.Weapon];var armour=inv.EquipmentSlots[ItemKind.Armour];var accessory=inv.EquipmentSlots[ItemKind.Accessory];
int owned=s.Items.Sum(i=>i.Count),gold=s.Gold;Check(s.Weapon=="training-sword"&&s.Armour=="cloth","existing starter gear retained");
await Drag(weapon.gameObject,bag);Check(s.Weapon==""&&s.Items.Sum(i=>i.Count)==owned,"pointer unequip returns sword to bag without ownership duplication");
var sword=Named("Select training-sword");await Drag(sword.gameObject,armour.gameObject);Check(s.Weapon==""&&s.Armour=="cloth","wrong equipment slot rejects sword");
await Drag(sword.gameObject,weapon.gameObject,false);Check(s.Weapon==""&&s.Gold==gold,"cancelled drag has no state or resource cost");
await Drag(sword.gameObject,weapon.gameObject);Check(s.Weapon=="training-sword"&&s.Items.Sum(i=>i.Count)==owned,"pointer equip reuses original slot operation");
int baseHp=f.Session.HeroProfile.Health;Check(WorldOperations.AddItem(s,"pilgrim-charm",1),"private accessory fixture uses existing catalog");
f.Session.Say("QA equipo");await Task.Delay(200);var charm=Named("Select pilgrim-charm");await Drag(charm.gameObject,accessory.gameObject);
Check(s.Accessory=="pilgrim-charm"&&f.Session.HeroProfile.Health==baseHp+2&&s.Health<=baseHp,"accessory changes max HP and does not heal");
var pres=f.GetComponent<ProductionPresentation>();await Until(()=>pres.AccessoryView!=null&&pres.AccessoryView.activeInHierarchy,"physical Tripo accessory instantiated");
var bounds=pres.AccessoryView.GetComponentsInChildren<MeshRenderer>().Single().bounds;Check(bounds.size.magnitude>.1f&&bounds.size.magnitude<.3f,"11cm accessory retains physical scale after parenting");
inv.Select("pilgrim-charm");await Shot(f,"inventory-equipped-1920");await Shot(f,"inventory-equipped-1366",1366,768);
Check(f.Director.Save(f.SlotPath)&&f.Continue(),"private equipment save/load");await Task.Delay(250);Check(f.Session.State.Accessory=="pilgrim-charm"&&f.Session.State.Weapon=="training-sword","equipped identities restored");
f.ExistingHud.ClosePanels();f.Session.Paused=false;s=f.Session.State;var hero=f.Director.Hero;hero.Warp(new Vector3(-31,0,-12));hero.Stop();
if(!s.Facts.Contains("umbral-reward"))s.Facts.Add("umbral-reward");Check(EquipmentOperations.RegisterDungeonLoot(s),"private existing reward fixture registered");
await Until(()=>pres.LootPoint!=null&&pres.LootPoint.gameObject.activeInHierarchy,"existing pending dungeon loot materialized");
Check(pres.LootPoint.ContextAction=="Recoger","world loot has pickup action");
int beforeCount=s.Items.Sum(i=>i.Count);WorldOperations.AddItem(s,"ration",8-beforeCount);gold=s.Gold;int charmBefore=s.Items.Where(i=>i.Id=="pilgrim-charm").Sum(i=>i.Count);
Check(!pres.LootPoint.TryInteract(hero,f.Session),"full bag rejects real world pickup");Check(s.Facts.Contains(EquipmentOperations.LootPending)&&s.Gold==gold&&s.Items.Sum(i=>i.Count)==8,"rejected pickup is atomic and keeps bag");
var ration=s.Items.Find(i=>i.Id=="ration");ration.Count-=2;if(ration.Count==0)s.Items.Remove(ration);
Check(pres.LootPoint.TryInteract(hero,f.Session),"world pickup uses real interaction and reward handler");await Task.Delay(200);
Check(s.Facts.Contains(EquipmentOperations.LootClaimed)&&!s.Facts.Contains(EquipmentOperations.LootPending),"reward claimed once through existing facts");
Check(s.Items.Where(i=>i.Id=="pilgrim-charm").Sum(i=>i.Count)==charmBefore+1,"catalog reward granted exactly once");
Check(!pres.LootPoint.gameObject.activeInHierarchy&&!f.Session.ClaimLoot(),"claimed loot hidden and cannot duplicate");
Check(f.Director.Save(f.SlotPath)&&f.Continue(),"reward save/load accepted");await Task.Delay(250);
Check(f.Session.State.Facts.Contains(EquipmentOperations.LootClaimed)&&pres.LootPoint==null,"claimed reward remains gone after load");
File.WriteAllText(Dir+"inventory-result.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{passed=checks.Count,checks,fixture="Private slot; existing catalog accessory and dungeon eligibility injected only for focused integration checks. Automated pointer events, not human manual testing."},Newtonsoft.Json.Formatting.Indented));return new{passed=checks.Count};
}}