from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
s=(root/'Tools/CharacterV6/prepare_rigged_orc_v3.py').read_text(encoding='utf-8').replace("ORC_Warrior_Rigged_ReviewedV3'","ORC_Warrior_Rigged_ReviewedV4'")
s=s.replace("from mathutils import Vector,Matrix","from mathutils import Vector,Matrix\nfrom mathutils.kdtree import KDTree\nfrom itertools import permutations")
s=s.replace("source_points=[native.matrix_world@v.co for v in native.data.vertices]","source_all=[entry for items in source_faces.values() for entry in items]\nsource_tree=KDTree(len(source_all))\nfor idx,entry in enumerate(source_all):source_tree.insert(sum(entry[1],Vector())/len(entry[1]),idx)\nsource_tree.balance()\nsource_points=[native.matrix_world@v.co for v in native.data.vertices]")
s=s.replace("if not choices:unmatched+=1;continue","""if not choices:
   centre=sum((aligned[i] for i in face.vertices),Vector())/len(face.vertices)
   best=None
   for _,idx,_ in source_tree.find_n(centre,8):
    vals,coords=source_all[idx]
    for order in permutations(range(3)):
     errors=[(coords[order[k]]-aligned[vi]).length for k,vi in enumerate(face.vertices)]
     score=sum(e*e for e in errors)
     if best is None or score<best[0]:best=(score,vals,order,errors)
   score,vals,order,errors=best
   if max(errors)>.0005:unmatched+=1;continue
   for k,li in enumerate(face.loop_indices):
    old=vals[order[k]];max_error=max(max_error,(uv.data[li].uv-old).length);uv.data[li].uv=old
   max_position_error=max(max_position_error,max(errors))
   continue""")
(root/'Tools/CharacterV6/prepare_rigged_orc_final.py').write_text(s,encoding='utf-8')
