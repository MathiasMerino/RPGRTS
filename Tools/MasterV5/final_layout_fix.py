from pathlib import Path
root=Path.cwd();assert str(root).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/UI/ProgressionInventoryView.cs';s=p.read_text(encoding='utf-8');assert '260,247,288,38' in s;s=s.replace('260,247,288,38','260,242,288,44');p.write_text(s,encoding='utf-8')
p=root/'Tools/MasterV5/LootQA.cs';s=p.read_text(encoding='utf-8')
s=s.replace('int count=s.Items.Sum(i=>i.Count);','hero.Warp(s.EnemyLoot[0].Position+Vector3.back*.6f);hero.Stop();await Task.Delay(150);var commands=Object.FindAnyObjectByType<PlayerCommands>();Check(commands.RefreshNearby()!=null&&commands.RefreshNearby().Id=="masterv5-loot:wagon","physical bag selected by existing E interaction");int count=s.Items.Sum(i=>i.Count);')
# Native E uses the same session interaction; verify it for rejection and successful pickup.
s=s.replace('f.Session.CompleteInteraction("masterv5-loot:wagon","Botín")','commands.Interact()')
s=s.replace('var ration=s.Items.Find(x=>x.Id=="ration");','hero.Warp(s.EnemyLoot[0].Position+Vector3.back*.6f);hero.Stop();await Task.Delay(250);commands.RefreshNearby();var ration=s.Items.Find(x=>x.Id=="ration");')
# Claimed bag can remain nearest until the next frame: repeat is still rejected by ownership.
p.write_text(s,encoding='utf-8')
print('Verified clipped help text gets six pixels more height; native E loot QA strengthened')
