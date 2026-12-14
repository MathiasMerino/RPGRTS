from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd()==root
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Presentation/ProductionPresentation.cs'
s=p.read_text(encoding='utf-8')
s=s.replace('var centre=neck!=null?neck.position-model.transform.up*(.22f*size):bone.position;\n            float forward=MeasureChestFront(model,centre,size);\n            charmAnchor.position=centre+model.transform.forward*forward;\n            charmAnchor.rotation=model.transform.rotation;','''var left=rig.GetBoneTransform(HumanBodyBones.LeftUpperArm);var right=rig.GetBoneTransform(HumanBodyBones.RightUpperArm);
            var up=neck!=null?(neck.position-bone.position).normalized:model.transform.up;
            var across=left!=null&&right!=null?(right.position-left.position).normalized:model.transform.right;
            var facing=Vector3.Cross(across,up).normalized;if(facing.sqrMagnitude<.5f)facing=model.transform.forward;
            across=Vector3.Cross(up,facing).normalized;
            var centre=neck!=null?neck.position-up*(.22f*size):bone.position;
            float depth=MeasureChestFront(model,centre,size,across,up,facing);
            charmAnchor.position=centre+facing*depth;
            charmAnchor.rotation=Quaternion.LookRotation(facing,up);''')
s=s.replace('float MeasureChestFront(CharacterVisualModel model,Vector3 centre,float size)','float MeasureChestFront(CharacterVisualModel model,Vector3 centre,float size,Vector3 across,Vector3 up,Vector3 facing)')
s=s.replace('Vector3.Dot(delta,model.transform.right)','Vector3.Dot(delta,across)').replace('Vector3.Dot(delta,model.transform.up)','Vector3.Dot(delta,up)').replace('Vector3.Dot(delta,model.transform.forward)','Vector3.Dot(delta,facing)')
p.write_text(s,encoding='utf-8')
# Targeted rendering commands must respect the normalized wrapper authored afterwards.
p=root/'Tools/VisualProduction06/AuthorAssets.cs';s=p.read_text(encoding='utf-8')
s=s.replace('charmContents.transform.localRotation=Quaternion.Euler(270,0,0);','charmContents.transform.localRotation=charmContents.transform.Find("Tripo medallion mesh")!=null?Quaternion.identity:Quaternion.Euler(270,0,0);')
s=s.replace('go.transform.localRotation=Quaternion.Euler(270,0,0);PrefabUtility.SaveAsPrefabAsset(go,path);','go.transform.localRotation=go.transform.Find("Tripo medallion mesh")!=null?Quaternion.identity:Quaternion.Euler(270,0,0);PrefabUtility.SaveAsPrefabAsset(go,path);')
p.write_text(s,encoding='utf-8')
print('Anatomical basis retained; normalized prefab respected')
