from pathlib import Path
s=Path('Tools/MasterV5/ElfGameplayQA.cs').read_text(encoding='utf-8')
s=s.replace('MasterV5ElfGameplayQA','MasterV5ThreeElfGameplayQA')
start=s.index('var candidate=AssetDatabase.LoadAssetAtPath')
end=s.index('Check(f.StartNew("Elfo piloto"',start)
replacement='''GameObject New(string cls){var n="Elf"+char.ToUpper(cls[0])+cls.Substring(1);var suffix=cls=="warrior"?"_Equipped_Candidate":cls=="mage"?"_Final_Equipped_Candidate":"_Clean_Equipped_Candidate";return AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/MasterV5/"+n+"/"+n+suffix+".prefab");}
Check(new[]{"warrior","mage","monk"}.All(c=>New(c)!=null),"all three new independent models exist");
catalog.RacialVariants=original.RacialVariants.Select(e=>new CharacterVisualCatalog.RacialEntry{RaceId=e.RaceId,ClassId=e.ClassId,Prefab=e.RaceId=="elf"?New(e.ClassId):e.Prefab,PortraitArt=e.PortraitArt}).ToArray();presenter.Configure(f.Session,catalog,presenter.VisualRoot,presenter.LegacyBody);
foreach(var cls in new[]{"warrior","mage","monk"}){
'''
s=s[:start]+replacement+s[end:]
s=s.replace('f.StartNew("Elfo piloto","warrior","elf")','f.StartNew("Elfo "+cls,cls,"elf")')
s=s.replace('Check(model.AnyWeaponVisible,"sword and shield shown only in combat");','Check(model.AnyWeaponVisible==(cls!="monk"),"class equipment policy "+cls);')
s=s.replace('Check(model.GetComponentsInChildren<MeshFilter>().Count(x=>x.name.Contains("Forged lozenge"))==1,"one real sword");Check(model.GetComponentsInChildren<MeshFilter>().Count(x=>x.name.Contains("Domed shield"))==1,"one real shield");','''if(cls=="warrior"){Check(model.GetComponentsInChildren<MeshFilter>().Count(x=>x.name.Contains("Forged lozenge"))==1,"one sword");Check(model.GetComponentsInChildren<MeshFilter>().Count(x=>x.name.Contains("Domed shield"))==1,"one shield");}
if(cls=="mage"){var grip=model.GetComponent<HumanoidStaffGrip>();Check(grip!=null&&grip.ApplyGrip(),"modular staff socket applies");Check(Vector3.Dot(grip.Socket.up,model.transform.up)>.9f,"staff held upright");Check(Vector3.Distance(grip.Socket.position,a.GetBoneTransform(HumanBodyBones.RightHand).position)<.08f,"staff held within palm");}''')
s=s.replace('"elf-pilot-gameplay-exploration"','"elf-final-gameplay-"+cls+"-exploration"').replace('"elf-pilot-gameplay-attack"','"elf-final-gameplay-"+cls+"-attack"')
s=s.replace('Check(presenter.Model.name.Contains("Equipped_Candidate"),"new candidate restored in same cloned catalog");','Check(presenter.Model.name.Contains("Equipped_Candidate"),"new candidate restored "+cls);}')
s=s.replace('elf-gameplay-result.json','elf-three-gameplay-result.json')
Path('Tools/MasterV5/ThreeElfGameplayQA.cs').write_text(s,encoding='utf-8')
