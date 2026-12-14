from pathlib import Path
root=Path.cwd();assert str(root).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
base=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'
def patch(path,old,new):
 p=base/path;s=p.read_text(encoding='utf-8');assert old in s,path;s=s.replace(old,new);p.write_text(s,encoding='utf-8')
patch(Path('World/ItemCatalog.cs'),'CollectiveResource,Quest }','CollectiveResource,Quest,Shield,Helmet,Gloves,Boots,Trinket }')
patch(Path('World/ItemCatalog.cs'),'new ItemDefinition("frontier-dispatch"', '''new ItemDefinition("frontier-shield","Escudo de frontera",ItemKind.Shield,defense:1,owner:"warrior",sell:3),
            new ItemDefinition("iron-helm","Casco de hierro",ItemKind.Helmet,hp:1,owner:"warrior",sell:2),
            new ItemDefinition("travel-gloves","Guantes de viaje",ItemKind.Gloves,hp:1,sell:2),
            new ItemDefinition("traveller-boots","Botas de caminante",ItemKind.Boots,hp:1,sell:2),
            new ItemDefinition("bronze-ring","Anillo de bronce",ItemKind.Trinket,hp:1,sell:2),
            new ItemDefinition("frontier-dispatch"''')
patch(Path('World/PrototypeState.cs'),'public string Accessory="";','public string Accessory="";\n        public string Offhand="",Helmet="",Gloves="",Boots="",Trinket="";')
patch(Path('World/EquipmentOperations.cs'),'public static int ArmourBonus(PrototypeState state,ItemCatalog catalog=null)=>(ItemCatalog.Find(state.Armour,catalog)?.Defense??0)+(ItemCatalog.Find(state.Accessory,catalog)?.Defense??0);','public static int ArmourBonus(PrototypeState state,ItemCatalog catalog=null)=>Slots.Sum(k=>ItemCatalog.Find(Equipped(state,k),catalog)?.Defense??0);')
patch(Path('World/EquipmentOperations.cs'),'if(item.Kind==ItemKind.Weapon)state.Weapon=id;else if(item.Kind==ItemKind.Armour)state.Armour=id;else if(item.Kind==ItemKind.Accessory)state.Accessory=id;else return false;','if(!AssignSlot(state,item.Kind,id))return false;')
patch(Path('World/EquipmentOperations.cs'),'if(kind==ItemKind.Weapon){if(state.Weapon=="")return false;state.Weapon="";}else if(kind==ItemKind.Armour){if(state.Armour=="")return false;state.Armour="";}else if(kind==ItemKind.Accessory){if(state.Accessory=="")return false;state.Accessory="";}else return false;','if(string.IsNullOrEmpty(Equipped(state,kind))||!AssignSlot(state,kind,""))return false;')
patch(Path('World/EquipmentOperations.cs'),'id==state.Weapon||id==state.Armour||id==state.Accessory','IsEquipped(state,id)')
patch(Path('World/EquipmentOperations.cs'),'if(!Slot(state.Weapon,ItemKind.Weapon)||!Slot(state.Armour,ItemKind.Armour)||!Slot(state.Accessory,ItemKind.Accessory))return false;','if(Slots.Any(k=>!Slot(Equipped(state,k),k)))return false;')
patch(Path('World/WorldOperations.cs'),'if(item.Kind==ItemKind.Weapon)state.Weapon=id;else if(item.Kind==ItemKind.Armour)state.Armour=id;else if(item.Kind==ItemKind.Accessory)state.Accessory=id;else return false;\n            return true;','return EquipmentOperations.AssignSlot(state,item.Kind,id);')
patch(Path('World/ProgressionOperations.cs'),'(ItemCatalog.Find(state.Accessory,rules.Progression.Items)?.MaximumHealth??0)','EquipmentOperations.HealthBonus(state,rules.Progression.Items)')
patch(Path('UI/ProductionUiSkin.cs'),'public static Sprite Item(string id)=>Art("Icons/"+id);','public static Sprite Item(string id)=>Art("Icons/"+id)??Art("Icons/"+(id=="frontier-shield"?"guard":id=="iron-helm"||id=="travel-gloves"||id=="traveller-boots"?"reinforced-vest":id=="bronze-ring"?"pilgrim-charm":""));')
p=base/'UI/ProgressionInventoryView.cs';s=p.read_text(encoding='utf-8')
s=s.replace('private static readonly ItemKind[] categories={ItemKind.Weapon,ItemKind.Armour,ItemKind.Accessory,ItemKind.Consumable,ItemKind.Material,ItemKind.Quest};','private static readonly ItemKind[] categories={ItemKind.Weapon,ItemKind.Shield,ItemKind.Armour,ItemKind.Helmet,ItemKind.Gloves,ItemKind.Boots,ItemKind.Trinket,ItemKind.Accessory,ItemKind.Consumable,ItemKind.Material,ItemKind.Quest};')
s=s.replace('kind==ItemKind.Weapon?Flow.Session.State.Weapon:kind==ItemKind.Armour?Flow.Session.State.Armour:Flow.Session.State.Accessory','EquipmentOperations.Equipped(Flow.Session.State,kind)')
s=s.replace('84,52,140','78,56,100').replace('new Vector2(140,214)','new Vector2(100,214)')
s=s.replace('new[]{ItemKind.Weapon,ItemKind.Armour,ItemKind.Accessory}','EquipmentOperations.Slots')
s=s.replace('var local=kind;var y=70+row++*70;','var local=kind;var x=row<4?18:182;var y=58+(row++%4)*55;')
s=s.replace('20,y,58,58','x,y,44,44').replace('null,4,3,50','null,3,3,38')
s=s.replace('kind==ItemKind.Weapon?"ARMA":kind==ItemKind.Armour?"ARMADURA":"TALISMÁN",18,y+58,64,15,11','EquipmentOperations.SlotTitle(kind).ToUpperInvariant(),x-7,y+44,58,12,10')
s=s.replace('title.fontSize=11','title.fontSize=10')
s=s.replace('((id==s.Weapon||id==s.Armour||id==s.Accessory)?1:0)','(EquipmentOperations.IsEquipped(s,id)?1:0)')
s=s.replace('s.Weapon==selected||s.Armour==selected||s.Accessory==selected','EquipmentOperations.IsEquipped(s,selected)')
s=s.replace('(chosen.Kind==ItemKind.Weapon||chosen.Kind==ItemKind.Armour||chosen.Kind==ItemKind.Accessory)','EquipmentOperations.Slots.Contains(chosen.Kind)')
s=s.replace('private static string KindTitle(ItemKind kind)=>kind==ItemKind.Weapon?"Arma":kind==ItemKind.Armour?"Armadura":kind==ItemKind.Accessory?"Talismán":kind==ItemKind.Consumable?"Consumible":kind==ItemKind.Material?"Material":kind==ItemKind.Quest?"Misión":"Recurso";','private static string KindTitle(ItemKind kind)=>EquipmentOperations.Slots.Contains(kind)?EquipmentOperations.SlotTitle(kind):kind==ItemKind.Consumable?"Consumible":kind==ItemKind.Material?"Material":kind==ItemKind.Quest?"Misión":"Recurso";')
p.write_text(s,encoding='utf-8')
print('Extended existing inventory and equip operations; enum values retained')
