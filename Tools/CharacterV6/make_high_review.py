from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
s=(root/'Tools/CharacterV6/render_pbr.py').read_text(encoding='utf-8')
s=s.replace("scene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.samples=24","(out/(tag+'-stats.json')).write_text(json.dumps({'triangles':sum(sum(len(f.vertices)-2 for f in o.data.polygons) for o in meshes),'vertices':sum(len(o.data.vertices) for o in meshes),'uv_layers':[len(o.data.uv_layers) for o in meshes],'material_images':[{'name':n.image.name,'size':list(n.image.size)} for n in nodes if n.type=='TEX_IMAGE'],'height_m':height},indent=2),encoding='utf-8')\nscene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.samples=24")
(root/'Tools/CharacterV6/render_high_review.py').write_text(s,encoding='utf-8')
