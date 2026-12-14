from pathlib import Path
p=Path('Tools/PolishV5/FixMageCape.cs');s=p.read_text()
s=s.replace('var u=m.uv;var copy=', 'var sourceUV=m.uv;var u=m.uv;var copy=')
start=s.index('foreach(int i in affected)')
end=s.index('copy.vertices=vv;',start)
s=s[:start]+'''var capeTris=new List<int[]>();var nativeTs=m.triangles;for(int n=0;n<nativeTs.Length;n+=3){var ids=new[]{nativeTs[n],nativeTs[n+1],nativeTs[n+2]};var cp=ids.Select(j=>wp[j]).Aggregate(Vector3.zero,(a,b)=>a+b)/3;if(cp.x>.04f&&cp.x<.40f&&cp.y>.85f&&cp.y<1.7f&&cp.z<-.07f&&!ids.Any(j=>head.Contains(UV(sourceUV[j]))||lower.Contains(UV(sourceUV[j]))))capeTris.Add(ids);}
foreach(int i in affected){float tx=Mathf.Min(.31f,Mathf.Max(.14f,Mathf.Abs(wp[i].x)+.045f));var target=new Vector2(tx,wp[i].y);float best=float.MaxValue;Vector2 bestUV=sourceUV[i];float depth=wp[i].z+.025f;foreach(var ids in capeTris){var a=(Vector2)wp[ids[0]];var b=(Vector2)wp[ids[1]];var cc=(Vector2)wp[ids[2]];var v0=b-a;var v1=cc-a;var v2=target-a;float den=v0.x*v1.y-v1.x*v0.y;if(Mathf.Abs(den)<.000001f)continue;float v=(v2.x*v1.y-v1.x*v2.y)/den,w=(v0.x*v2.y-v2.x*v0.y)/den;float u0=1-v-w;bool inside=u0>=0&&v>=0&&w>=0;var bary=new Vector3(Mathf.Max(0,u0),Mathf.Max(0,v),Mathf.Max(0,w));bary/=bary.x+bary.y+bary.z;var point=wp[ids[0]]*bary.x+wp[ids[1]]*bary.y+wp[ids[2]]*bary.z;float score=inside?-.1f+point.z*.001f:Vector2.SqrMagnitude((Vector2)point-target);if(score<best){best=score;depth=point.z-.001f;bestUV=sourceUV[ids[0]]*bary.x+sourceUV[ids[1]]*bary.y+sourceUV[ids[2]]*bary.z;}}var world=new Vector3(wp[i].x,wp[i].y,depth);weights[i]=new BoneWeight{boneIndex0=Array.FindIndex(src.bones,b=>b.name=="UpperChest"),weight0=1};vv[i]=Blend(src,m,weights[i]).inverse.MultiplyPoint3x4(src.transform.InverseTransformPoint(world));u[i]=bestUV;}
''' +s[end:]
s=s.replace('dst.sharedMaterials=src.sharedMaterials.Concat(new[]{cloth}).ToArray();','dst.sharedMaterials=src.sharedMaterials.Concat(new[]{src.sharedMaterials[0]}).ToArray();')
p.write_text(s)
