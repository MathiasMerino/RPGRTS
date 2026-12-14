from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
s=(root/'Tools/CharacterV6/optimize_orc.py').read_text(encoding='utf-8')
s=s.replace("ORC_Warrior_Optimized'","ORC_Warrior_Optimized_Decimate'")
a=s.index("before=len(low.data.polygons)");b=s.index("for f in low.data.polygons:f.use_smooth=True")
s=s[:a]+"""before=len(low.data.polygons)
reduce=low.modifiers.new('UV-preserving game reduction','DECIMATE');reduce.ratio=70000/before;reduce.use_collapse_triangulate=True;bpy.ops.object.modifier_apply(modifier=reduce.name)
quad_faces=0
""" +s[b:]
s=s.replace("bpy.ops.object.mode_set(mode='EDIT');bpy.ops.mesh.select_all(action='SELECT');bpy.ops.uv.smart_project(angle_limit=math.radians(66),island_margin=.008,area_weight=0,correct_aspect=True,scale_to_bounds=False);bpy.ops.object.mode_set(mode='OBJECT')","# Native source UV loops retained through reduction, not an unverified new unwrap.")
s=s.replace("Quadriflow -> shrinkwrap -> new UV -> triangulate -> selected-to-active PBR/normal bake","UV-preserving triangle reduction -> shrinkwrap -> selected-to-active PBR/normal bake; quad retopology not completed")
(root/'Tools/CharacterV6/optimize_orc_fallback.py').write_text(s,encoding='utf-8')
print('Fallback prepared, NOT executed; preserve QuadriFlow checkpoint.')
