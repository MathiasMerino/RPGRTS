from pathlib import Path
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/Kingdom/RtsKingdomDefense.cs');s=p.read_text(encoding='utf-8')
s=s.replace('if(!KingdomPoint(anchor,i,out var at))return false;','if(!KingdomPoint(anchor,i,positions,out var at)){session.Say("No hay espacio navegable para desplegar las tropas. Despeja el entorno del Centro.");return false;}')
start=s.index('        private static bool KingdomPoint(')
end=s.index('        public bool KingdomOrder',start)
s=s[:start]+'''        private static bool KingdomPoint(Vector3 anchor,int index,IReadOnlyList<Vector3> occupied,out Vector3 point)
        {
            bool Clear(Vector3 at)=>occupied.All(p=>(p-at).sqrMagnitude>.85f*.85f)&&
                !Physics.OverlapCapsule(at+Vector3.up*.35f,at+Vector3.up*1.45f,.28f,~0,QueryTriggerInteraction.Ignore)
                    .Any(c=>c.GetComponentInParent<ExplorationUnit>()==null);
            // Prefer the intended approach. A legal edge-built Center can put its reserve anchor off the NavMesh.
            for(var i=0;i<16;i++)
            {
                var request=anchor+Quaternion.Euler(0,index*57+i*23,0)*Vector3.forward*(1.1f+i*.14f);
                if(NavMesh.SamplePosition(request,out var hit,.4f,NavMesh.AllAreas)&&Clear(hit.position)){point=hit.position;return true;}
            }
            // Project onto this settlement's existing navigation, then search a bounded ring without overlapping troops.
            if(NavMesh.SamplePosition(anchor,out var nearest,14,NavMesh.AllAreas)&&
                Vector3.Distance(nearest.position,PlayerSettlementTravel.Origin)<42)
                for(var ring=0;ring<6;ring++)for(var n=0;n<16;n++)
                {
                    var request=nearest.position+Quaternion.Euler(0,index*57+n*22.5f,0)*Vector3.forward*(.7f+ring*.75f);
                    if(NavMesh.SamplePosition(request,out var hit,.6f,NavMesh.AllAreas)&&Clear(hit.position)){point=hit.position;return true;}
                }
            point=default;return false;
        }
'''+s[end:]
p.write_text(s,encoding='utf-8')
