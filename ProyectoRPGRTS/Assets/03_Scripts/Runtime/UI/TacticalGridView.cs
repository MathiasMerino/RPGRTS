using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace Aethernia
{
    [DefaultExecutionOrder(510)]
    public sealed class TacticalGridView : MonoBehaviour
    {
        private static readonly Vector3[] Corners =
        {
            new(-.47f,.045f,-.47f),new(-.47f,.045f,.47f),
            new(.47f,.045f,.47f),new(.47f,.045f,-.47f)
        };
        private readonly Vector3[] positions = new Vector3[4];
        private readonly List<Vector3> route = new();
        private readonly List<LineRenderer> outlines = new();
        private readonly List<LineRenderer> targetRings = new();
        private GameObject world;
        private TurnEncounter encounter;
        private Camera view;
        private TMPro.TMP_Text instruction;
        private Material shared;
        private LineRenderer routeLine, destination, activeRing, aimRing;
        private float nextUpdate;
        internal bool AimTechnique { get; set; }
        internal bool AimAttack { get; set; }

        internal void Configure(TurnEncounter battle, Camera camera, TMPro.TMP_Text label)
        {
            encounter=battle;
            view=camera;
            instruction=label;
            shared=FindAnyObjectByType<CombatFeedbackPresenter>(FindObjectsInactive.Include)?.SharedEffectMaterial;
        }

        private void LateUpdate()
        {
            if(encounter==null||Time.unscaledTime<nextUpdate)return;
            nextUpdate=Time.unscaledTime+.07f;
            var unit=encounter.ActiveTacticalUnit;
            if(unit==null){HideAll();return;}
            var position=unit.transform.position;
            if(shared!=null)
            {
                activeRing??=NewLine("Unidad en turno");
                Ring(activeRing,position,.49f,new Color(1,.79f,.43f),.038f);
            }
            var selecting=WorldV10.Instance==null||encounter.GridEnabled;
            var ready=encounter.TacticalPreviewEnabled;
            ShowAim(ready,position);
            var grid=encounter.GridPreview(out var cells);
            route.Clear();
            var danger=false;
            var validDestination=false;
            var drawRoute=false;
            var marker=Vector3.zero;
            var color=new Color(.87f,.78f,.56f);
            var message=!ready?"En espera":grid?"1 m · dorado: libre / rojo: ocupado / gris: fuera de alcance":"Apunta al terreno para ver la ruta";
            if(ready&&selecting&&Mouse.current!=null&&PlayerCommands.TryGroundHit(view,Mouse.current.position.ReadValue(),out var hit))
            {
                marker=hit.point;
                validDestination=true;
                if(grid)
                {
                    if(encounter.GridRoute(marker,route,out var cost,out danger))
                    {
                        marker=route[^1];
                        message=danger?$"{cost:0.0} m · ataque de oportunidad":$"{cost:0.0} m · destino libre";
                        route.Insert(0,position);
                        drawRoute=true;
                        if(danger)color=new Color(1,.48f,.25f);
                    }
                    else{message="Casilla ocupada o fuera de alcance";color=new Color(.93f,.46f,.34f);}
                }
                else
                {
                    var status=encounter.PreviewMovement(marker,out var corners,out var distance);
                    if(corners.Length>0)
                    {
                        route.AddRange(corners);
                        marker=corners[^1];
                        drawRoute=true;
                    }
                    switch(status)
                    {
                        case TacticalRouteStatus.Reachable: message=$"{distance:0.0} m · clic derecho para mover";break;
                        case TacticalRouteStatus.TooFar: message=$"{distance:0.0} m · fuera de alcance";color=new Color(.93f,.46f,.34f);break;
                        case TacticalRouteStatus.Occupied: message="Destino ocupado";color=new Color(.93f,.46f,.34f);break;
                        default: message="Terreno no navegable";color=new Color(.93f,.46f,.34f);break;
                    }
                }
            }
            instruction.text=selecting?message:"";
            instruction.color=color;
            if(shared==null)return;
            if(drawRoute)
            {
                routeLine??=NewLine("Ruta de movimiento");
                routeLine.loop=false;
                routeLine.positionCount=route.Count;
                for(var i=0;i<route.Count;i++)routeLine.SetPosition(i,route[i]+Vector3.up*.12f);
                Paint(routeLine,color,.044f);
            }
            else Hide(routeLine);
            if(validDestination)
            {
                destination??=NewLine("Destino de movimiento");
                Ring(destination,marker,.22f,color,.035f);
            }
            else Hide(destination);
            var count=0;
            if(grid)
                foreach(var cell in cells)
                {
                    var selected=route.Contains(cell);
                    if(count>=outlines.Count)outlines.Add(NewLine("Contorno de casilla"));
                    var line=outlines[count++];
                    line.loop=true;
                    line.positionCount=4;
                    for(var i=0;i<Corners.Length;i++)positions[i]=cell+Corners[i];
                    line.SetPositions(positions);
                    Paint(line,selected?color:new Color(.77f,.75f,.46f,.66f),selected ? .045f : .026f);
                }
            if(shared!=null&&grid)foreach(var cell in encounter.GridUnavailable){
                if(count>=outlines.Count)outlines.Add(NewLine("Contorno de casilla no disponible"));
                var line=outlines[count++];line.loop=true;line.positionCount=4;
                for(int i=0;i<Corners.Length;i++)positions[i]=cell.Point+Corners[i];line.SetPositions(positions);
                Paint(line,cell.Occupied?new Color(.95f,.29f,.22f,.7f):new Color(.5f,.55f,.6f,.22f),.018f);
            }
            for(var i=count;i<outlines.Count;i++)Hide(outlines[i]);
        }

        private void ShowAim(bool ready,Vector3 center)
        {
            var count=0;
            if(shared!=null&&ready&&(AimTechnique||AimAttack))
            {
                var range=encounter.AimRange(AimTechnique);
                if(range>0)
                {
                    aimRing??=NewLine("Alcance de habilidad");
                    Ring(aimRing,center,range,new Color(.69f,.84f,.91f,.64f),.025f);
                    foreach(var target in encounter.ValidAimTargets(AimTechnique))
                    {
                        if(count>=targetRings.Count)targetRings.Add(NewLine("Objetivo válido"));
                        Ring(targetRings[count++],target.transform.position,.56f,new Color(.73f,.91f,1),.049f);
                    }
                }
            }
            else Hide(aimRing);
            for(var i=count;i<targetRings.Count;i++)Hide(targetRings[i]);
        }

        private LineRenderer NewLine(string name)
        {
            if(world==null)world=new GameObject("Aethernia · trazado de combate");
            var node=new GameObject(name);
            node.transform.SetParent(world.transform,false);
            var line=node.AddComponent<LineRenderer>();
            line.useWorldSpace=true;
            line.shadowCastingMode=ShadowCastingMode.Off;
            line.receiveShadows=false;
            line.sharedMaterial=shared;
            line.alignment=LineAlignment.View;
            return line;
        }

        private static void Paint(LineRenderer line,Color color,float width)
        {
            line.startWidth=line.endWidth=width;
            line.startColor=line.endColor=color;
            line.gameObject.SetActive(true);
        }

        private static void Ring(LineRenderer line,Vector3 center,float radius,Color color,float width)
        {
            const int segments=36;
            line.loop=true;
            line.positionCount=segments;
            for(var i=0;i<segments;i++)
            {
                var angle=i*(Mathf.PI*2/segments);
                line.SetPosition(i,center+new Vector3(Mathf.Cos(angle)*radius,.095f,Mathf.Sin(angle)*radius));
            }
            Paint(line,color,width);
        }

        private static void Hide(LineRenderer line){if(line!=null)line.gameObject.SetActive(false);}
        private void HideAll()
        {
            foreach(var line in outlines)Hide(line);
            foreach(var line in targetRings)Hide(line);
            Hide(routeLine);Hide(destination);Hide(activeRing);Hide(aimRing);
        }
        private void OnDisable(){HideAll();nextUpdate=0;}
        private void OnDestroy(){if(world!=null)Destroy(world);}
    }
}

