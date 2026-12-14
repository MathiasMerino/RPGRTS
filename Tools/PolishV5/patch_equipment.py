from pathlib import Path
r=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime')
p=r/'UI/MedievalHudView.cs';s=p.read_text(encoding='utf8').replace('Reference.Refresh(show&&page==ExplorationPage.Character,p);','Reference.Refresh(show&&page==ExplorationPage.Character&&session.Chapter01==null,p);');p.write_text(s,encoding='utf8')
p=r/'Presentation/CharacterVisualModel.cs';s=p.read_text(encoding='utf8')
needle='''foreach(var binding in bindings)if(Owned(binding.Visual))
                binding.Visual.SetActive(!string.IsNullOrEmpty(binding.ItemId)&&binding.ItemId==(binding.Source==EquipmentStateSource.Weapon?shownWeapon:shownArmour)&&(binding.Source!=EquipmentStateSource.Weapon||armed));'''
assert needle in s
s=s.replace(needle,'''foreach(var binding in bindings)if(Owned(binding.Visual))
            {
                var visible=false;
                foreach(var alternative in bindings)
                    if(alternative.Visual==binding.Visual&&!string.IsNullOrEmpty(alternative.ItemId)&&
                        alternative.ItemId==(alternative.Source==EquipmentStateSource.Weapon?shownWeapon:shownArmour)&&
                        (alternative.Source!=EquipmentStateSource.Weapon||armed)){visible=true;break;}
                binding.Visual.SetActive(visible);
            }''')
s=s.replace('public bool SwordVisible =>','''public bool AnyWeaponVisible
        {get{if(trainingSword!=null&&trainingSword.activeInHierarchy)return true;foreach(var b in bindings)if(b.Source==EquipmentStateSource.Weapon&&Owned(b.Visual)&&b.Visual.activeInHierarchy)return true;return false;}}
        public bool SwordVisible =>''')
p.write_text(s,encoding='utf8')
p=r/'World/ItemCatalog.cs';s=p.read_text(encoding='utf8').replace('public static string Visual(string id)=>Find(id)?.VisualId??(id??"");','public static string Visual(string id){var visual=Find(id)?.VisualId;return string.IsNullOrEmpty(visual)?id??"":visual;}');p.write_text(s,encoding='utf8')
