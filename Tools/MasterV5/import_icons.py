from pathlib import Path
import shutil
root=Path.cwd();assert str(root).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
dest=root/'ProyectoRPGRTS/Assets/LocalOnly/Tripo/MasterV5/Resources/AetherniaMasterV5/Icons';dest.mkdir(parents=True,exist_ok=True)
for id in ['iron-helm','travel-gloves','traveller-boots','bronze-ring']:
 p=dest/(id+'.png');assert not p.exists();shutil.copy2(root/'LocalProduction/MasterV5/InventoryIcons'/(id+'.png'),p)
print('Four original Blender icons staged, source blend files kept outside Assets')
