from pathlib import Path
p=Path('Tools/WorldV10/AuthorRegions.cs');s=p.read_text(encoding='utf-8')
s=s.replace('foreach(Transform t in fbx.transform)\n        {','foreach(Transform t in fbx.transform)\n        {\n            var saved=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/"+t.name+".prefab");if(saved!=null){kit[t.name]=saved;continue;}')
s=s.replace('var material=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name+" PBR"};','var material=AssetDatabase.LoadAssetAtPath<Material>(Root+"/Materials/"+name+".mat")??new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name+" PBR"};')
s=s.replace('AssetDatabase.CreateAsset(material,Root+"/Materials/"+name+".mat");','if(!AssetDatabase.Contains(material))AssetDatabase.CreateAsset(material,Root+"/Materials/"+name+".mat");else EditorUtility.SetDirty(material);')
s=s.replace('var lod=g.AddComponent<LODGroup>();','var lod=g.GetComponent<LODGroup>()??g.AddComponent<LODGroup>();')
s=s.replace('stone=Load<Material>', 'foreach(var temp in SceneManager.GetActiveScene().GetRootGameObjects().Where(g=>g.name=="V10_Portal"))UnityEngine.Object.DestroyImmediate(temp);\n        stone=Load<Material>')
p.write_text(s,encoding='utf-8')
