from pathlib import Path
root=Path.cwd();assert str(root).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
base=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'
p=base/'World/ItemCatalog.cs';s=p.read_text(encoding='utf-8')
needle='new ItemDefinition("frontier-shield"'
assert needle in s
s=s.replace(needle,'''new ItemDefinition("apprentice-staff","Bastón de aprendiz",ItemKind.Weapon,1,owner:"mage",visual:"training-sword"),
            new ItemDefinition("novice-wraps","Vendas de entrenamiento",ItemKind.Weapon,1,owner:"monk"),
            new ItemDefinition("frontier-shield"''')
p.write_text(s,encoding='utf-8')
p=base/'Demo/DemoFlow.cs';s=p.read_text(encoding='utf-8')
needle='WorldOperations.AddItem(state,"training-sword",1);WorldOperations.AddItem(state,"cloth",1);\n            WorldOperations.Equip(state,"training-sword");'
assert needle in s
s=s.replace(needle,'''// Chapter I uses class-appropriate starting gear with the same +1 bonus.
            // Old scenes and saved item IDs retain their existing behavior.
            var startingWeapon=GetComponent<Chapter01Flow>()!=null?(classId=="mage"?"apprentice-staff":classId=="monk"?"novice-wraps":"training-sword"):"training-sword";
            WorldOperations.AddItem(state,startingWeapon,1);WorldOperations.AddItem(state,"cloth",1);
            WorldOperations.Equip(state,startingWeapon);''')
p.write_text(s,encoding='utf-8')
p=base/'UI/ProductionUiSkin.cs';s=p.read_text(encoding='utf-8')
s=s.replace('id=="frontier-shield"?"guard":','id=="novice-wraps"?"weighted-wraps":id=="frontier-shield"?"guard":')
p.write_text(s,encoding='utf-8')
print('Chapter I starting items now match class; old IDs and +1 damage preserved')
