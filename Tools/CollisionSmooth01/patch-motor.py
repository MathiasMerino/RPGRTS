from pathlib import Path
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/Demo/DemoHeroMotor.cs')
s=p.read_text(encoding='utf-8-sig')
a=s.index('            var displacement=direction*speed*')
b=s.index('        private void OnDisable()',a)
s=s[:a]+'''            var displacement=direction*speed*Mathf.Min(seconds,.1f);
            return Hero.MoveDirect(ConstrainMovement(Hero.Agent.nextPosition,displacement),seconds);
        }
        // Sweep, advance to contact, then slide along the wall. The NavMesh still owns walkability.
        private Vector3 ConstrainMovement(Vector3 start,Vector3 requested)
        {
            const float skin=.025f;
            var agent=Hero.Agent;
            var radius=Mathf.Max(.05f,agent.radius-skin);
            var slope=NavMesh.GetSettingsByID(agent.agentTypeID).agentSlope;
            var groundNormal=Mathf.Cos(slope*Mathf.Deg2Rad);
            var moved=Vector3.zero;
            var remaining=requested;
            for(var pass=0;pass<3&&remaining.sqrMagnitude>.000001f;pass++)
            {
                var current=start+moved;
                var distance=remaining.magnitude;
                var direction=remaining/distance;
                var travel=distance;
                var normal=Vector3.zero;
                if(NavMesh.Raycast(current,current+remaining,out var edge,agent.areaMask))
                {
                    var planar=edge.position-current;planar.y=0;
                    travel=Mathf.Max(0,Mathf.Min(distance,planar.magnitude-skin));
                    normal=edge.normal;
                }
                var bottom=current+Vector3.up*(radius+.03f);
                var top=current+Vector3.up*Mathf.Max(radius+.03f,agent.height-radius);
                var count=Physics.CapsuleCastNonAlloc(bottom,top,radius,direction,hits,distance+skin,~0,QueryTriggerInteraction.Ignore);
                for(var i=0;i<count;i++)
                {
                    var hit=hits[i];
                    if(hit.transform.IsChildOf(Hero.transform)||hit.collider.bounds.max.y<=current.y+.08f)continue;
                    // Ground slopes are constrained by baked navigation, not mistaken for upright walls.
                    if(hit.normal.y>=groundNormal&&hit.point.y<=current.y+NavMesh.GetSettingsByID(agent.agentTypeID).agentClimb+.03f)continue;
                    var allowed=Mathf.Max(0,hit.distance-skin);
                    if(allowed>travel)continue;
                    travel=allowed;normal=hit.normal;
                }
                moved+=direction*travel;
                if(normal.sqrMagnitude<.0001f||travel>=distance)break;
                normal.y=0;
                if(normal.sqrMagnitude<.0001f)break;
                normal.Normalize();
                remaining=Vector3.ProjectOnPlane(direction*(distance-travel),normal);
                remaining.y=0;
            }
            return Vector3.ClampMagnitude(moved,requested.magnitude);
        }
''' +s[b:]
p.write_text(s,encoding='utf-8')
print('Updated DemoHeroMotor: bounded wall sliding + ground slope filtering')
