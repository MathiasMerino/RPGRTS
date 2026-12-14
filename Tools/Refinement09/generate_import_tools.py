from pathlib import Path
r=Path.cwd();assert str(r).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
p=r/'Tools/MasterV8/ImportCharacters.cs';s=p.read_text(encoding='utf-8-sig').replace('MasterV8ImportCharacters','Refine09ImportCharacters')
s=s.replace('Assets/LocalOnly/Tripo/MasterV8/Characters/','Assets/LocalOnly/Tripo/Refinement09/Characters/').replace('new[]{"DWARF_Warrior","DWARF_Monk","DWARF_Mage","ORC_Mage","ORC_Monk"}','new[]{"ELF_Warrior","ELF_Mage","ELF_Monk"}')
s=s.replace('race=name.StartsWith("DWARF")?"dwarf":"orc";float height=race=="dwarf"?1.35f:1.98f;','race="elf";float height=1.88f;')
s=s.replace('ItemId="training-sword",Source=EquipmentStateSource.Weapon,Slot=VisualEquipmentSlot.Accessory,Visual=shield','ItemId="frontier-shield",Source=EquipmentStateSource.Offhand,Slot=VisualEquipmentSlot.Accessory,Visual=shield')
marker=' var imp=(ModelImporter)AssetImporter.GetAtPath(path);'
assert marker in s
s=s.replace(marker,'''
 foreach(var file in new[]{"BaseColor","Normal","MetallicSmoothness","AO"}){
 var ti=(TextureImporter)AssetImporter.GetAtPath(folder+"/Textures/"+file+".png");if(ti==null)throw new Exception("Missing texture "+file);
 ti.textureType=file=="Normal"?TextureImporterType.NormalMap:TextureImporterType.Default;ti.sRGBTexture=file=="BaseColor";ti.mipmapEnabled=true;ti.isReadable=false;ti.maxTextureSize=file=="AO"?2048:4096;ti.textureCompression=TextureImporterCompression.CompressedHQ;ti.crunchedCompression=false;
 var setting=ti.GetPlatformTextureSettings("Standalone");setting.name="Standalone";setting.overridden=true;setting.maxTextureSize=ti.maxTextureSize;setting.format=file=="Normal"?TextureImporterFormat.BC5:TextureImporterFormat.BC7;setting.compressionQuality=100;ti.SetPlatformTextureSettings(setting);ti.SaveAndReimport();
 }
'''+marker)
s=s.replace('Logs/MasterV8/import-latest.json','Logs/Refinement09/import-latest.json').replace('"MASTER_V8","QA_CANDIDATE"','"REFINEMENT09","QA_CANDIDATE"')
(r/'Tools/Refinement09/ImportCharacters.cs').write_text(s,encoding='utf-8')
s=(r/'Tools/MasterV8/CharacterPoseQA.cs').read_text(encoding='utf-8-sig').replace('MasterV8CharacterPoseQA','Refine09CharacterPoseQA')
s=s.replace('new[]{"DWARF_Warrior","DWARF_Monk","DWARF_Mage","ORC_Mage","ORC_Monk","HUMAN_Mage","HUMAN_MageV2","HUMAN_MageV3","HUMAN_Warrior","HUMAN_Monk","ELF_Warrior","ELF_Mage","ELF_Monk","ORC_Warrior"}','new[]{"ELF_Warrior","ELF_Mage","ELF_Monk"}')
s=s.replace('Assets/LocalOnly/Tripo/MasterV8/Characters/','Assets/LocalOnly/Tripo/Refinement09/Characters/').replace('Logs/MasterV8/','Logs/Refinement09/')
s=s.replace('((name.StartsWith("HUMAN")||name.StartsWith("ELF"))?identity.DerivedFromExisting:!identity.DerivedFromExisting)','!identity.DerivedFromExisting')
(r/'Tools/Refinement09/CharacterPoseQA.cs').write_text(s,encoding='utf-8')
print('Existing import/pose validators adapted to three new elves; existing assets untouched')
