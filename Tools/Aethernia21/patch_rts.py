from pathlib import Path
root=Path.cwd()
assert str(root).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Rts/RtsBattleController.cs'
s=p.read_text(encoding='utf-8-sig')
a='''                if (!NavMesh.SamplePosition(requested, out var hit, 0.35f, NavMesh.AllAreas)) return RejectDeployment();
                positions[team * 6 + i] = hit.position;
                foreach (var blocker in Physics.OverlapCapsule(hit.position + Vector3.up * 0.35f, hit.position + Vector3.up * 1.45f, 0.29f, ~0, QueryTriggerInteraction.Ignore))
                    if (blocker.GetComponentInParent<ExplorationUnit>() == null) return RejectDeployment();
                if (!NavMesh.CalculatePath(positions[0], hit.position, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete) return RejectDeployment();'''
b='''                if (!TryDeploymentPoint(requested, .35f, out var position)) return RejectDeployment();
                positions[team * 6 + i] = position;
                if (!NavMesh.CalculatePath(positions[0], position, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete) return RejectDeployment();'''
assert s.count(a)==1
s=s.replace(a,b)
a='''                if(!NavMesh.SamplePosition(ArenaOffset+new Vector3(-10.5f,0,11+i*.9f),out var point,.35f,NavMesh.AllAreas))return RejectDeployment();
                foreach(var block in Physics.OverlapCapsule(point.position+Vector3.up*.35f,point.position+Vector3.up*1.45f,.29f,~0,QueryTriggerInteraction.Ignore))if(block.GetComponentInParent<ExplorationUnit>()==null)return RejectDeployment();
                reinforcements.Add(point.position);'''
b='''                if(!TryDeploymentPoint(ArenaOffset+new Vector3(-10.5f,0,11+i*.9f),.35f,out var point))return RejectDeployment();
                reinforcements.Add(point);'''
assert s.count(a)==1
s=s.replace(a,b)
a='''            if(!NavMesh.SamplePosition(requested,out var at, .5f,NavMesh.AllAreas))return RejectDeployment();
            foreach(var block in Physics.OverlapCapsule(at.position+Vector3.up*.35f,at.position+Vector3.up*1.45f,.29f,~0,QueryTriggerInteraction.Ignore))if(block.GetComponentInParent<ExplorationUnit>()==null)return RejectDeployment();'''
b='''            if(!TryDeploymentPoint(requested,.5f,out var at))return RejectDeployment();'''
assert s.count(a)==1
s=s.replace(a,b)
assert s.count('hero.Warp(at.position)')==1
s=s.replace('hero.Warp(at.position)','hero.Warp(at)')
p.write_text(s,encoding='utf-8')
print('RTS: projected ground; collision and complete-path checks preserved')
