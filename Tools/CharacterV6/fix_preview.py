from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
s=(root/'Tools/CharacterV6/RenderQualityComparison.cs').read_text(encoding='utf-8')
s=s.replace('class CharacterV6RenderComparison','class CharacterV6RenderComparisonV2').replace('go.transform.position=Vector3.zero;','go.transform.position=Vector3.zero;go.transform.Rotate(0,180,0,Space.World);').replace('c.orthographicSize=1.14f','c.orthographicSize=1.3f')
start=s.index('var old=RenderTexture.active;');end=s.index('File.WriteAllBytes',start)
s=s[:start]+'var im=p.EndStaticPreview();'+s[end:]
s=s.replace('p.Render(true);','c.ResetProjectionMatrix();c.ResetWorldToCameraMatrix();p.Render(true,false);')
s=s.replace('row[1]+"_"+v.name','row[1]+"_v2_"+v.name').replace('comparison-result.json','comparison-v2-result.json')
(root/'Tools/CharacterV6/RenderQualityComparisonV2.cs').write_text(s,encoding='utf-8')
print('Uses EndStaticPreview for full125%DPI target, no partial ReadPixels; both models face camera.')
