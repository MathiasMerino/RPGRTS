from pathlib import Path
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/Presentation/HumanoidEquipmentGrip.cs')
s=p.read_text(encoding='utf-8')
s=s.replace('private static readonly int[] Right=Indices("Right "),Left=Indices("Left ");','private int[] right,left;')
s=s.replace('handler??=new HumanPoseHandler','right??=Indices("Right ");left??=Indices("Left ");\n            handler??=new HumanPoseHandler')
s=s.replace('in Right)','in right)').replace('in Left)','in left)')
p.write_text(s,encoding='utf-8')
# Allow resuming the interrupted import; never overwrite outputs.
p=Path('Tools/PolishV5/AuthorWarriors.cs');s=p.read_text()
s=s.replace('File.Copy("../LocalProduction/PolishV5/Weapons/"+name+".fbx",path,false);','if(!File.Exists(path))File.Copy("../LocalProduction/PolishV5/Weapons/"+name+".fbx",path,false);')
s=s.replace('var p=PrefabUtility.SaveAsPrefabAsset(go,Dir+"/Weapons/"+name+".prefab");','var p=AssetDatabase.LoadAssetAtPath<GameObject>(Dir+"/Weapons/"+name+".prefab")??PrefabUtility.SaveAsPrefabAsset(go,Dir+"/Weapons/"+name+".prefab");')
p.write_text(s)
