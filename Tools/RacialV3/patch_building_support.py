from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r
def patch(rel,old,new):
 p=r/rel;s=p.read_text(encoding='utf8');assert s.count(old)==1,(rel,'Expected unique source');p.write_text(s.replace(old,new),encoding='utf8')
base='ProyectoRPGRTS/Assets/03_Scripts/Runtime/'
patch(base+'Construction/SettlementRules.cs','||id=="warehouse";','||id=="warehouse"||id=="smithy";')
patch(base+'Construction/WorldConstruction.cs','if(id=="palisade")return KingdomVisualLibrary.Shared?.Palisade;','if(id=="palisade")return KingdomVisualLibrary.Shared?.Palisade;\n            if(id=="smithy")return KingdomVisualLibrary.Shared?.Find("smithy");')
patch(base+'World/EquipmentOperations.cs','public static bool Forge(PrototypeState state)','// Smithy reuses the existing recipes; older workshop saves retain access.\n        public static bool HasForge(PrototypeState state,bool improved=false)=>state.Buildings.Any(b=>(b.Id=="workshop"||b.Id=="smithy")&&(!improved||b.Level>=2));\n        public static bool Forge(PrototypeState state)')
patch(base+'World/EquipmentOperations.cs','!state.Buildings.Any(b=>b.Id=="workshop"&&b.Level==2)','!HasForge(state,true)')
patch(base+'World/EquipmentOperations.cs','!SettlementOperations.Has(state,"workshop")','!HasForge(state)')
patch(base+'Kingdom/BuildingLevelMarker.cs','public int VisualTier=>record?.Id=="townhall"?Mathf.Max(seenLevel,Mathf.Clamp(seenRealm,1,3)):seenLevel;','public int VisualTier=>record?.Id=="townhall"?Mathf.Max(seenLevel,Mathf.Clamp(seenRealm,1,3)):\n            record?.Id=="barracks"&&seenLevel>=2&&seenRealm>=3?3:seenLevel;')
patch(base+'Kingdom/BuildingLevelMarker.cs','''            if(record.Id=="townhall"&&seenRealm>=3&&fortification==null&&library?.FortressDetails!=null)
                fortification=Instantiate(library.FortressDetails,transform,false);''','''            // Tier three follows the existing kingdom level; no new persisted building level.
            var thirdTier=seenRealm>=3&&(record.Id=="townhall"||record.Id=="barracks"&&seenLevel>=2);
            if(thirdTier&&fortification==null&&library?.FortressDetails!=null)
            {
                fortification=Instantiate(library.FortressDetails,transform,false);
                if(record.Id=="barracks")
                {
                    fortification.transform.localScale*=.8f;
                    foreach(var collider in fortification.GetComponentsInChildren<Collider>())collider.enabled=false;
                }
            }
            if(fortification!=null)fortification.SetActive(thirdTier);''')
patch(base+'Kingdom/KingdomPanel.Management08.cs','"barracks"=>"Convierte recursos y población en soldados entrenados.",','"barracks"=>"Convierte recursos y población en soldados entrenados.","smithy"=>"Permite comprar protección y, al mejorarla, usar las recetas de forja existentes.",')
patch(base+'Kingdom/KingdomPanel.Management08.cs','(b.Id=="townhall"?$" · visual/reino {State.Kingdom.Level}":"")','(b.Id=="townhall"?$" · visual/reino {State.Kingdom.Level}":b.Id=="barracks"?$" · reino {State.Kingdom.Level}":"")')
print('Five existing components extended: smithy, legacy recipes, barracks visual tier3; no save-schema or scene rewrite')
