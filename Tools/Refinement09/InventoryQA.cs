using System;using System.IO;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using UnityEngine.EventSystems;using Aethernia;using Object=UnityEngine.Object;
public static class Refine09InventoryQA
{
 static List<string> checks=new();static void Check(bool b,string s){if(!b)throw new Exception(s);checks.Add(s);}
 static async Task Shot(DemoFlow f,string name,int width){bool done=false;IEnumerator Take(){yield return DemoPlayerCapture.Save("Logs/Refinement09/UI/"+name+"-"+width+".png",width,width==1920?1080:768);done=true;}f.StartCoroutine(Take());float end=Time.realtimeSinceStartup+15;while(!done&&Time.realtimeSinceStartup<end)await Task.Delay(30);Check(done,name+" capture");}
 public static async Task<object> Run()
 {
    Check(Application.isPlaying,"real Play");var f=Object.FindAnyObjectByType<DemoFlow>();string dir="Logs/Refinement09/Inventory-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(dir);
    f.SlotPath=dir+"/equipment.json";f.Director.SavePathOverride=f.SlotPath;
    Check(f.StartNew("Equipo V8","warrior","orc"),"new private equipment game");f.CompleteIntro();f.Session.Paused=false;f.GetComponent<GuidedIntroduction>().Skip();await Task.Delay(400);
    f.ExistingHud.ClosePanels();f.ExistingHud.FindControl("page-inventory").onClick.Invoke();await Task.Delay(120);
    var s=f.Session.State;while(EquipmentOperations.Owns(s,"ration"))Check(EquipmentOperations.Sell(s,"ration",f.Session.Rules),"sell QA rations through existing economy");
    var inv=f.GetComponent<ProgressionInventoryView>();Check(inv!=null&&inv.EquipmentSlots.Count==8,"eight inventory targets");
    var items=new[]{"training-sword","cloth","frontier-shield","iron-helm","travel-gloves","traveller-boots","bronze-ring","pilgrim-charm"};
    foreach(var id in items)
    {
        if(!EquipmentOperations.Owns(s,id))Check(WorldOperations.AddItem(s,id,1),"isolated fixture item "+id);
        var kind=ItemCatalog.Find(id,f.Session.Rules.Progression.Items).Kind;var target=inv.EquipmentSlots[kind];
        var sourceHandle=new GameObject("QA item drag").AddComponent<InventoryDragHandle>();sourceHandle.Owner=inv;sourceHandle.ItemId=id;
        var data=new PointerEventData(EventSystem.current){pointerDrag=sourceHandle.gameObject,position=Vector2.zero};
        ExecuteEvents.Execute(target.gameObject,data,ExecuteEvents.dropHandler);Object.Destroy(sourceHandle.gameObject);
        Check(EquipmentOperations.Equipped(s,kind)==id,"real drop handler equips "+kind);
    }
    Check(f.Director.Save(f.SlotPath)&&f.Continue(),"eight slots native save/load");await Task.Delay(150);
    foreach(var id in items)Check(EquipmentOperations.IsEquipped(f.Session.State,id),"persisted "+id);
    f.ExistingHud.ClosePanels();f.ExistingHud.FindControl("page-inventory").onClick.Invoke();await Task.Delay(1000);await Shot(f,"inventory-eight",1920);await Shot(f,"inventory-eight",1366);
    var preview=Object.FindObjectsByType<RuntimeClassPreview>().Single(p=>p.name=="Inventory character figure");Check(preview.IsShowing,"inventory preview actively rendering");Check(preview.Model.GetComponent<HumanoidAnimationDriver>().Rig.Animator.isInitialized,"preview Animator initialized");
    var raw=Object.FindObjectsByType<UnityEngine.UI.RawImage>().FirstOrDefault(r=>r.name=="Live inventory model");
    Check(raw!=null&&raw.texture!=null,"native live inventory model rendered");
    Check(Mathf.Abs((float)raw.texture.width/raw.texture.height-raw.rectTransform.rect.width/raw.rectTransform.rect.height)<.015f,"figure render aspect matches panel");
    var panel=raw.transform.parent.parent;var overflow=panel.GetComponentsInChildren<TMPro.TMP_Text>().Where(t=>t.gameObject.activeInHierarchy&&t.isTextOverflowing).Select(t=>t.name+":"+t.text).ToArray();
    Check(overflow.Length==0,"no inventory text overflow: "+string.Join(",",overflow));
    var bag=Object.FindObjectsByType<InventoryBagDrop>(FindObjectsInactive.Include).Single(b=>b.Owner==inv);var eq=inv.EquipmentSlots[ItemKind.Shield].GetComponent<InventoryDragHandle>();
    var dropData=new PointerEventData(EventSystem.current){pointerDrag=eq.gameObject};
    ExecuteEvents.Execute(bag.gameObject,dropData,ExecuteEvents.dropHandler);Check(string.IsNullOrEmpty(f.Session.State.Offhand),"native bag drop unequips shield");
    f.ExistingHud.ClosePanels();var result=new{passed=checks.Count,checks,limits="Native drop handler dispatch and two render-target resolutions, not manual pointer driving or global campaign acceptance."};
    File.WriteAllText("Logs/Refinement09/inventory-qa.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));return new{passed=checks.Count};
 }
}