from pathlib import Path
p=Path('Tools/PolishV5/PostPropsQA.cs');s=p.read_text();s=s.replace('var b=rr[0].bounds;foreach(var r in rr)b.Encapsulate(r.bounds);','var points=rr.SelectMany(r=>r.GetComponent<MeshFilter>().sharedMesh.vertices.Select(r.transform.TransformPoint)).ToArray();var b=new Bounds(points[0],Vector3.zero);foreach(var p0 in points)b.Encapsulate(p0);Check(points.All(p=>{var local=c.transform.InverseTransformPoint(p)-c.center;return Mathf.Abs(local.x)<=c.size.x*.5f+.01f&&Mathf.Abs(local.z)<=c.size.z*.5f+.01f;}),"mesh inside actual oriented solid");')
p.write_text(s)
