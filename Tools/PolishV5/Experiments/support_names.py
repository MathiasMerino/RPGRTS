from pathlib import Path
p=Path('Tools/PolishV5/FixMageCape.cs');s=p.read_text();s=s.replace('bn[i].z<-.25f&&(m.boneWeights[i].boneIndex0<=3)','(src.bones[m.boneWeights[i].boneIndex0].name.Contains("Chest")||src.bones[m.boneWeights[i].boneIndex0].name.Contains("Spine")||src.bones[m.boneWeights[i].boneIndex0].name=="Hips")')
s=s.replace('.Where(i=>{var c=tex.GetPixelBilinear(u[i].x,u[i].y);return c.r>.025f&&c.r<.32f&&c.b>c.r*.99f&&c.g>c.r*.96f;})','')
p.write_text(s)
